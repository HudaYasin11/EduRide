using EduRideCode.BL.Logging;
using EduRideCode.Models;

namespace EduRideCode.BL
{
    public class NotificationService
    {
        private readonly IAppLogger _logger;
        private readonly DBHelper _db;

        public NotificationService(IAppLogger logger, DBHelper db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task SendMergeAlert(int routeId1, int routeId2, int newRouteId, DateTime effectiveDate)
        {
            // Use the new method that includes User
            var students = await _db.GetAllWithUserAsync<Student>();

            int count = 0;
            foreach (var student in students)
            {
                if (student.User != null)
                {
                    _logger.Information("To: {Email} | Routes {R1} & {R2} merged into new route. Effective: {Date}",
                        student.User.Email, routeId1, routeId2, effectiveDate.ToShortDateString());
                    count++;
                }
            }

            _logger.Information("Merge alert sent to {Count} students", count);
        }

        public async Task SendChallanNotification(int offenderId, string offenderType, decimal amount, DateTime dueDate)
        {
            if (offenderType == "Student")
            {
                var student = await _db.GetByIdWithUserAsync<Student>(offenderId);
                if (student != null && student.User != null)
                {
                    _logger.Information("Challan of PKR {Amount} issued to Student {Email}. Due: {DueDate}",
                        amount, student.User.Email, dueDate.ToShortDateString());
                }
            }
            else if (offenderType == "Driver")
            {
                var driver = await _db.GetByIdWithUserAsync<Driver>(offenderId);
                if (driver != null && driver.User != null)
                {
                    _logger.Information("Challan of PKR {Amount} issued to Driver {Email}. Due: {DueDate}",
                        amount, driver.User.Email, dueDate.ToShortDateString());
                }
            }
        }

        public async Task SendComplaintResolved(int studentId, int complaintId, string status)
        {
            var student = await _db.GetByIdWithUserAsync<Student>(studentId);
            if (student != null && student.User != null)
            {
                _logger.Information("Complaint #{CId} marked as {Status} for {Email}",
                    complaintId, status, student.User.Email);
            }
        }

        public async Task SendAttendanceReminder(int driverId, string shift)
        {
            var driver = await _db.GetByIdWithUserAsync<Driver>(driverId);
            if (driver != null && driver.User != null)
            {
                _logger.Information("Attendance reminder for {Shift} shift sent to Driver {Email}",
                    shift, driver.User.Email);
            }
        }
    }
}