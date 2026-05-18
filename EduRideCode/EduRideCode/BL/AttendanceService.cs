using EduRideCode.BL.Logging;
using EduRideCode.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace EduRideCode.BL
{
    public class AttendanceService
    {
        private readonly IAppLogger _logger;
        private readonly DBHelper _db;
        private readonly NotificationService _notify;

        public AttendanceService(IAppLogger logger, DBHelper db, NotificationService notify)
        {
            _logger = logger;
            _db = db;
            _notify = notify;
        }

        public async Task<bool> MarkCheckIn(int driverId, string shift)
        {
            var allAttendance = await _db.GetAllAsync<Attendance>();
            bool alreadyCheckedIn = false;

            foreach (var att in allAttendance)
            {
                if (att.DriverId == driverId && att.Date.Date == DateTime.Now.Date)
                {
                    alreadyCheckedIn = true;
                    break;
                }
            }

            if (alreadyCheckedIn)
            {
                _logger.Warning("Driver {DriverId} already marked attendance today", driverId);
                return false;
            }

            var now = DateTime.Now;
            bool isLate = now.TimeOfDay > new TimeSpan(9, 0, 0);

            var attendance = new Attendance
            {
                DriverId = driverId,
                Date = now.Date,
                CheckInTime = now,
                Status = isLate ? "Late" : "Present",
                Remarks = isLate ? $"Late by {(now - DateTime.Today.AddHours(9)).TotalMinutes} minutes" : "On time"
            };

            await _db.AddAsync(attendance);

            _logger.Information("Driver {DriverId} checked in at {Time} - {Status} ({Shift} shift)",
                driverId, now.ToShortTimeString(), attendance.Status, shift);

            return true;
        }

        public async Task<bool> MarkCheckOut(int driverId)
        {
            // Find today's attendance using traditional approach
            var allAttendance = await _db.GetAllAsync<Attendance>();
            Attendance attendance = null;

            foreach (var att in allAttendance)
            {
                if (att.DriverId == driverId && att.Date.Date == DateTime.Now.Date)
                {
                    attendance = att;
                    break;
                }
            }

            if (attendance == null)
            {
                _logger.Warning("Driver {DriverId} hasn't checked in today", driverId);
                return false;
            }

            if (attendance.CheckOutTime != null)
            {
                _logger.Warning("Driver {DriverId} already checked out", driverId);
                return false;
            }

            attendance.CheckOutTime = DateTime.Now;

            var hours = (attendance.CheckOutTime.Value - attendance.CheckInTime.Value).TotalHours;
            attendance.Remarks += $". Total hours: {hours:F1}";

            await _db.UpdateAsync(attendance);

            _logger.Information("Driver {DriverId} checked out at {Time}. Hours worked: {Hours:F1}",
                driverId, DateTime.Now.ToShortTimeString(), hours);

            return true;
        }

        public async Task<int> GetAttendanceCount(int driverId, int month, int year)
        {
            var allAttendance = await _db.GetAllAsync<Attendance>();
            int count = 0;

            foreach (var att in allAttendance)
            {
                if (att.DriverId == driverId &&
                    att.Date.Month == month &&
                    att.Date.Year == year &&
                    (att.Status == "Present" || att.Status == "Late"))
                {
                    count++;
                }
            }

            return count;
        }

        public async Task<List<Attendance>> GetDriverMonthlyAttendance(int driverId, int month, int year)
        {
            var allAttendance = await _db.GetAllAsync<Attendance>();
            var result = new List<Attendance>();

            foreach (var att in allAttendance)
            {
                if (att.DriverId == driverId &&
                    att.Date.Month == month &&
                    att.Date.Year == year)
                {
                    result.Add(att);
                }
            }

            return result;
        }

        public async Task<List<Attendance>> GetTodayAttendance()
        {
            var allAttendance = await _db.GetAllAsync<Attendance>();
            var result = new List<Attendance>();

            foreach (var att in allAttendance)
            {
                if (att.Date.Date == DateTime.Now.Date)
                {
                    result.Add(att);
                }
            }

            return result;
        }

        public async Task<Dictionary<string, int>> GetMonthlySummary(int month, int year)
        {
            var drivers = await _db.GetAllAsync<Driver>();
            var allAttendance = await _db.GetAllAsync<Attendance>();
            var summary = new Dictionary<string, int>();

            foreach (var driver in drivers)
            {
                int daysWorked = 0;

                foreach (var att in allAttendance)
                {
                    if (att.DriverId == driver.DriverId &&
                        att.Date.Month == month &&
                        att.Date.Year == year &&
                        (att.Status == "Present" || att.Status == "Late"))
                    {
                        daysWorked++;
                    }
                }

                summary[driver.Name] = daysWorked;
            }

            return summary;
        }

        public async Task SendReminderToAbsentDrivers(string shift)
        {
            var todayAttendance = await GetTodayAttendance();
            var allDrivers = await _db.GetAllAsync<Driver>();

            var presentDriverIds = new List<int>();
            foreach (var att in todayAttendance)
            {
                presentDriverIds.Add(att.DriverId);
            }

            var absentDrivers = new List<Driver>();
            foreach (var driver in allDrivers)
            {
                bool isPresent = false;
                foreach (var id in presentDriverIds)
                {
                    if (driver.DriverId == id)
                    {
                        isPresent = true;
                        break;
                    }
                }

                if (!isPresent)
                {
                    absentDrivers.Add(driver);
                }
            }

            foreach (var driver in absentDrivers)
            {
                await _notify.SendAttendanceReminder(driver.DriverId, shift);
            }

            _logger.Information("Reminder sent to {Count} absent drivers", absentDrivers.Count);
        }
    }
}