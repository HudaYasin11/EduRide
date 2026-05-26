using EduRideCode.Models;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode
{
    public static class DbSeeder
    {
        public static void Seed(EduRideDbContext db)
        {
            if (db.Users.Any()) return; // Already seeded

            // 1. Users
            var users = new List<User>
            {
                new User { UserId = 1, Email = "admin@eduride.pk", Password = "admin123", Role = "Admin", CreatedAt = DateTime.Now },
                new User { UserId = 2, Email = "admin2@eduride.pk", Password = "admin123", Role = "Admin", CreatedAt = DateTime.Now },
                new User { UserId = 3, Email = "driver1@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now },
                new User { UserId = 4, Email = "driver2@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now },
                new User { UserId = 5, Email = "driver3@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now },
                new User { UserId = 6, Email = "student1@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now },
                new User { UserId = 7, Email = "student2@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now },
                new User { UserId = 8, Email = "student3@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now },
                new User { UserId = 9, Email = "student4@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now },
                new User { UserId = 10, Email = "student5@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now },
            };
            db.Users.AddRange(users);
            db.SaveChanges();

            // 2. Routes
            var routes = new List<Models.Route>
            {
                new Models.Route { RouteId = 1, RouteNumber = "R1", RouteName = "Saddar - FAST", Shift = "Morning", TotalTime = 45, NumberOfStops = 5, Status = "Active" },
                new Models.Route { RouteId = 2, RouteNumber = "R2", RouteName = "DHA - FAST", Shift = "Morning", TotalTime = 35, NumberOfStops = 4, Status = "Active" },
                new Models.Route { RouteId = 3, RouteNumber = "R3", RouteName = "Gulshan - FAST", Shift = "Morning", TotalTime = 50, NumberOfStops = 6, Status = "Active" },
                new Models.Route { RouteId = 4, RouteNumber = "R4", RouteName = "North Nazimabad - FAST", Shift = "Evening", TotalTime = 40, NumberOfStops = 5, Status = "Active" },
                new Models.Route { RouteId = 5, RouteNumber = "R5", RouteName = "Korangi - FAST", Shift = "Evening", TotalTime = 55, NumberOfStops = 7, Status = "Inactive" },
            };
            db.Routes.AddRange(routes);
            db.SaveChanges();

            // 3. BusStops
            var stops = new List<BusStop>
            {
                new BusStop { StopId = 1, StopName = "Saddar", Location = "Saddar, Karachi", Latitude = 24.8607, Longitude = 67.0100 },
                new BusStop { StopId = 2, StopName = "Bahadurabad", Location = "Bahadurabad Chowrangi", Latitude = 24.8750, Longitude = 67.0650 },
                new BusStop { StopId = 3, StopName = "Gulshan Chowrangi", Location = "Gulshan-e-Iqbal", Latitude = 24.9200, Longitude = 67.0900 },
                new BusStop { StopId = 4, StopName = "Hassan Square", Location = "Hassan Square", Latitude = 24.9300, Longitude = 67.0800 },
                new BusStop { StopId = 5, StopName = "FAST University", Location = "FAST-NUCES Main Campus", Latitude = 24.9400, Longitude = 67.1100 },
                new BusStop { StopId = 6, StopName = "DHA Phase 6", Location = "DHA Phase 6, Karachi", Latitude = 24.8050, Longitude = 67.0650 },
                new BusStop { StopId = 7, StopName = "Karsaz", Location = "Karsaz Road", Latitude = 24.8700, Longitude = 67.0750 },
                new BusStop { StopId = 8, StopName = "Nursery", Location = "Nursery, Shahrah-e-Faisal", Latitude = 24.8650, Longitude = 67.0700 },
                new BusStop { StopId = 9, StopName = "North Nazimabad", Location = "North Nazimabad Block H", Latitude = 24.9500, Longitude = 67.0300 },
                new BusStop { StopId = 10, StopName = "Korangi Crossing", Location = "Korangi Industrial Area", Latitude = 24.8300, Longitude = 67.1300 },
            };
            db.BusStops.AddRange(stops);
            db.SaveChanges();

            // 4. Buses
            var buses = new List<Bus>
            {
                new Bus { BusId = 1, BusNumber = "BUS-001", Capacity = 50, CurrentOccupancy = 32, Status = "Active", RouteId = 1, TotalRouteTime = 45, CreatedAt = DateTime.Now },
                new Bus { BusId = 2, BusNumber = "BUS-002", Capacity = 50, CurrentOccupancy = 28, Status = "Active", RouteId = 2, TotalRouteTime = 35, CreatedAt = DateTime.Now },
                new Bus { BusId = 3, BusNumber = "BUS-003", Capacity = 45, CurrentOccupancy = 40, Status = "Active", RouteId = 3, TotalRouteTime = 50, CreatedAt = DateTime.Now },
                new Bus { BusId = 4, BusNumber = "BUS-004", Capacity = 50, CurrentOccupancy = 20, Status = "Active", RouteId = 4, TotalRouteTime = 40, CreatedAt = DateTime.Now },
                new Bus { BusId = 5, BusNumber = "BUS-005", Capacity = 45, CurrentOccupancy = 0, Status = "Maintenance", RouteId = 5, TotalRouteTime = 55, CreatedAt = DateTime.Now },
            };
            db.Buses.AddRange(buses);
            db.SaveChanges();

            // 5. Admins
            var admins = new List<Admin>
            {
                new Admin { AdminId = 1, UserId = 1, Name = "Usman Ahmed", Designation = "Transport Manager", CreatedAt = DateTime.Now },
                new Admin { AdminId = 2, UserId = 2, Name = "Ali Raza", Designation = "Assistant Manager", CreatedAt = DateTime.Now },
            };
            db.Admins.AddRange(admins);
            db.SaveChanges();

            // 6. Drivers
            var drivers = new List<Driver>
            {
                new Driver { DriverId = 1, UserId = 3, Name = "Kamran Khan", PhoneNumber = "03001234567", Address = "Gulshan Block 5", Age = 35, LicenseNumber = "KHI-DL-2020-001", Salary = 45000, CreatedAt = DateTime.Now, AssignedBusId = 1 },
                new Driver { DriverId = 2, UserId = 4, Name = "Rizwan Ali", PhoneNumber = "03009876543", Address = "DHA Phase 2", Age = 40, LicenseNumber = "KHI-DL-2019-045", Salary = 48000, CreatedAt = DateTime.Now, AssignedBusId = 2 },
                new Driver { DriverId = 3, UserId = 5, Name = "Farooq Hussain", PhoneNumber = "03211112233", Address = "North Nazimabad", Age = 38, LicenseNumber = "KHI-DL-2021-012", Salary = 45000, CreatedAt = DateTime.Now, AssignedBusId = 3 },
            };
            db.Drivers.AddRange(drivers);
            db.SaveChanges();

            // 7. Students
            var students = new List<Student>
            {
                new Student { StudentId = 1, UserId = 6, Name = "Ahmed Hassan", RegistrationNumber = "22I-0001", PhoneNumber = "03331112233", Address = "Saddar", RouteId = 1, CreatedAt = DateTime.Now },
                new Student { StudentId = 2, UserId = 7, Name = "Sara Khan", RegistrationNumber = "22I-0002", PhoneNumber = "03332223344", Address = "DHA Phase 4", RouteId = 2, CreatedAt = DateTime.Now },
                new Student { StudentId = 3, UserId = 8, Name = "Bilal Ahmed", RegistrationNumber = "22I-0003", PhoneNumber = "03333334455", Address = "Gulshan Block 13", RouteId = 3, CreatedAt = DateTime.Now },
                new Student { StudentId = 4, UserId = 9, Name = "Fatima Zahra", RegistrationNumber = "22I-0004", PhoneNumber = "03334445566", Address = "North Nazimabad", RouteId = 4, CreatedAt = DateTime.Now },
                new Student { StudentId = 5, UserId = 10, Name = "Omar Farooq", RegistrationNumber = "22I-0005", PhoneNumber = "03335556677", Address = "Korangi", RouteId = 1, CreatedAt = DateTime.Now },
            };
            db.Students.AddRange(students);
            db.SaveChanges();

            // 8. RouteStops
            var routeStops = new List<RouteStop>
            {
                // Route 1: Saddar - FAST
                new RouteStop { RouteStopId = 1, RouteId = 1, StopId = 1, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteStopId = 2, RouteId = 1, StopId = 2, StopOrder = 2, DistanceFromPrevious = 3.5, EstimatedTimeMinutes = 10 },
                new RouteStop { RouteStopId = 3, RouteId = 1, StopId = 3, StopOrder = 3, DistanceFromPrevious = 4.0, EstimatedTimeMinutes = 12 },
                new RouteStop { RouteStopId = 4, RouteId = 1, StopId = 4, StopOrder = 4, DistanceFromPrevious = 2.0, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteStopId = 5, RouteId = 1, StopId = 5, StopOrder = 5, DistanceFromPrevious = 3.0, EstimatedTimeMinutes = 15 },
                // Route 2: DHA - FAST
                new RouteStop { RouteStopId = 6, RouteId = 2, StopId = 6, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteStopId = 7, RouteId = 2, StopId = 7, StopOrder = 2, DistanceFromPrevious = 5.0, EstimatedTimeMinutes = 12 },
                new RouteStop { RouteStopId = 8, RouteId = 2, StopId = 8, StopOrder = 3, DistanceFromPrevious = 2.5, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteStopId = 9, RouteId = 2, StopId = 5, StopOrder = 4, DistanceFromPrevious = 6.0, EstimatedTimeMinutes = 15 },
                // Route 3: Gulshan - FAST
                new RouteStop { RouteStopId = 10, RouteId = 3, StopId = 3, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteStopId = 11, RouteId = 3, StopId = 4, StopOrder = 2, DistanceFromPrevious = 2.0, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteStopId = 12, RouteId = 3, StopId = 5, StopOrder = 3, DistanceFromPrevious = 3.0, EstimatedTimeMinutes = 12 },
            };
            db.RouteStops.AddRange(routeStops);
            db.SaveChanges();

            // 9. BusSchedules
            var schedules = new List<BusSchedule>
            {
                new BusSchedule { ScheduleId = 1, RouteId = 1, DayOfWeek = "Monday", StopName = "Saddar", ArrivalTime = new TimeSpan(7, 0, 0), DepartureTime = new TimeSpan(7, 5, 0), Shift = "Morning" },
                new BusSchedule { ScheduleId = 2, RouteId = 1, DayOfWeek = "Monday", StopName = "Bahadurabad", ArrivalTime = new TimeSpan(7, 15, 0), DepartureTime = new TimeSpan(7, 18, 0), Shift = "Morning" },
                new BusSchedule { ScheduleId = 3, RouteId = 1, DayOfWeek = "Monday", StopName = "FAST University", ArrivalTime = new TimeSpan(7, 45, 0), DepartureTime = new TimeSpan(7, 45, 0), Shift = "Morning" },
                new BusSchedule { ScheduleId = 4, RouteId = 2, DayOfWeek = "Monday", StopName = "DHA Phase 6", ArrivalTime = new TimeSpan(7, 10, 0), DepartureTime = new TimeSpan(7, 15, 0), Shift = "Morning" },
                new BusSchedule { ScheduleId = 5, RouteId = 2, DayOfWeek = "Monday", StopName = "FAST University", ArrivalTime = new TimeSpan(7, 45, 0), DepartureTime = new TimeSpan(7, 45, 0), Shift = "Morning" },
                new BusSchedule { ScheduleId = 6, RouteId = 3, DayOfWeek = "Tuesday", StopName = "Gulshan Chowrangi", ArrivalTime = new TimeSpan(7, 0, 0), DepartureTime = new TimeSpan(7, 5, 0), Shift = "Morning" },
            };
            db.BusSchedules.AddRange(schedules);
            db.SaveChanges();

            // 10. Trips
            var trips = new List<Trip>
            {
                new Trip { TripId = 1, BusId = 1, RouteId = 1, DriverId = 1, StartTime = DateTime.Today.AddHours(7), EndTime = DateTime.Today.AddHours(7).AddMinutes(45), StartOccupancy = 0, CurrentOccupancy = 32, CurrentLatitude = 24.9400, CurrentLongitude = 67.1100, CurrentStop = "FAST University", NextStop = "", ETAMinutes = 0, Status = "Completed", Speed = 0 },
                new Trip { TripId = 2, BusId = 2, RouteId = 2, DriverId = 2, StartTime = DateTime.Today.AddHours(7).AddMinutes(10), EndTime = DateTime.Today.AddHours(7).AddMinutes(45), StartOccupancy = 0, CurrentOccupancy = 28, CurrentLatitude = 24.9400, CurrentLongitude = 67.1100, CurrentStop = "FAST University", NextStop = "", ETAMinutes = 0, Status = "Completed", Speed = 0 },
                new Trip { TripId = 3, BusId = 3, RouteId = 3, DriverId = 3, StartTime = DateTime.Today.AddHours(7), EndTime = null, StartOccupancy = 0, CurrentOccupancy = 35, CurrentLatitude = 24.9300, CurrentLongitude = 67.0800, CurrentStop = "Hassan Square", NextStop = "FAST University", ETAMinutes = 12, Status = "InProgress", Speed = 30 },
                new Trip { TripId = 4, BusId = 1, RouteId = 1, DriverId = 1, StartTime = DateTime.Today.AddHours(14), EndTime = null, StartOccupancy = 30, CurrentOccupancy = 25, CurrentLatitude = 24.8750, CurrentLongitude = 67.0650, CurrentStop = "Bahadurabad", NextStop = "Saddar", ETAMinutes = 10, Status = "InProgress", Speed = 25 },
            };
            db.Trips.AddRange(trips);
            db.SaveChanges();

            // 11. Attendance
            var attendances = new List<Attendance>
            {
                new Attendance { AttendanceId = 1, DriverId = 1, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(6).AddMinutes(45), CheckOutTime = DateTime.Today.AddHours(15), Status = "Present", Remarks = "" },
                new Attendance { AttendanceId = 2, DriverId = 2, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(6).AddMinutes(50), CheckOutTime = DateTime.Today.AddHours(15).AddMinutes(10), Status = "Present", Remarks = "" },
                new Attendance { AttendanceId = 3, DriverId = 3, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(7).AddMinutes(15), CheckOutTime = null, Status = "Late", Remarks = "Traffic jam" },
                new Attendance { AttendanceId = 4, DriverId = 1, Date = DateTime.Today.AddDays(-1), CheckInTime = DateTime.Today.AddDays(-1).AddHours(6).AddMinutes(50), CheckOutTime = DateTime.Today.AddDays(-1).AddHours(15), Status = "Present", Remarks = "" },
                new Attendance { AttendanceId = 5, DriverId = 2, Date = DateTime.Today.AddDays(-1), CheckInTime = null, CheckOutTime = null, Status = "Absent", Remarks = "Sick leave" },
            };
            db.Attendances.AddRange(attendances);
            db.SaveChanges();

            // 12. Challans
            var challans = new List<Challan>
            {
                new Challan { ChallanId = 1, OffenderType = "Driver", OffenderId = 1, BusId = 1, IssuedByAdminId = 1, Amount = 5000, ViolationType = "Speeding", Description = "Exceeded speed limit on Shahrah-e-Faisal", Status = "Paid", IssueDate = DateTime.Today.AddDays(-10), DueDate = DateTime.Today.AddDays(-3), PaidDate = DateTime.Today.AddDays(-5), PaymentMethod = "Cash" },
                new Challan { ChallanId = 2, OffenderType = "Driver", OffenderId = 2, BusId = 2, IssuedByAdminId = 1, Amount = 3000, ViolationType = "Late Arrival", Description = "Arrived 20 mins late at first stop", Status = "Pending", IssueDate = DateTime.Today.AddDays(-2), DueDate = DateTime.Today.AddDays(5), PaidDate = null, PaymentMethod = null },
                new Challan { ChallanId = 3, OffenderType = "Student", OffenderId = 3, BusId = 3, IssuedByAdminId = 2, Amount = 1000, ViolationType = "Misconduct", Description = "Damaging bus seat", Status = "Pending", IssueDate = DateTime.Today.AddDays(-1), DueDate = DateTime.Today.AddDays(7), PaidDate = null, PaymentMethod = null },
            };
            db.Challans.AddRange(challans);
            db.SaveChanges();

            // 13. Complaints
            var complaints = new List<Complaint>
            {
                new Complaint { ComplaintId = 1, StudentId = 1, RouteId = 1, BusId = 1, ComplaintType = "Late Arrival", Description = "Bus arrived 30 minutes late today", Status = "Resolved", CreatedAt = DateTime.Today.AddDays(-5), ResolvedAt = DateTime.Today.AddDays(-3), AdminResponse = "Driver has been warned. Schedule adjusted." },
                new Complaint { ComplaintId = 2, StudentId = 2, RouteId = 2, BusId = 2, ComplaintType = "Overcrowding", Description = "Bus is always overcrowded, no seats available", Status = "InProgress", CreatedAt = DateTime.Today.AddDays(-2), ResolvedAt = null, AdminResponse = "" },
                new Complaint { ComplaintId = 3, StudentId = 3, RouteId = 3, BusId = 3, ComplaintType = "Reckless Driving", Description = "Driver drives too fast on turns", Status = "Pending", CreatedAt = DateTime.Today.AddDays(-1), ResolvedAt = null, AdminResponse = "" },
            };
            db.Complaints.AddRange(complaints);
            db.SaveChanges();

            // 14. Salaries
            var salaries = new List<Salary>
            {
                new Salary { SalaryId = 1, DriverId = 1, Amount = 45000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Month = DateTime.Now.Month, Year = DateTime.Now.Year },
                new Salary { SalaryId = 2, DriverId = 2, Amount = 48000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Month = DateTime.Now.Month, Year = DateTime.Now.Year },
                new Salary { SalaryId = 3, DriverId = 3, Amount = 45000, Status = "Pending", PaymentDate = DateTime.Today, Month = DateTime.Now.Month, Year = DateTime.Now.Year },
            };
            db.Salaries.AddRange(salaries);
            db.SaveChanges();

            // 15. BusLocationLogs
            var locationLogs = new List<BusLocationLog>
            {
                new BusLocationLog { LogId = 1, BusId = 1, TripId = 1, Latitude = 24.8607, Longitude = 67.0100, Timestamp = DateTime.Today.AddHours(7), Speed = 0 },
                new BusLocationLog { LogId = 2, BusId = 1, TripId = 1, Latitude = 24.8750, Longitude = 67.0650, Timestamp = DateTime.Today.AddHours(7).AddMinutes(10), Speed = 35 },
                new BusLocationLog { LogId = 3, BusId = 1, TripId = 1, Latitude = 24.9200, Longitude = 67.0900, Timestamp = DateTime.Today.AddHours(7).AddMinutes(22), Speed = 40 },
                new BusLocationLog { LogId = 4, BusId = 1, TripId = 1, Latitude = 24.9400, Longitude = 67.1100, Timestamp = DateTime.Today.AddHours(7).AddMinutes(45), Speed = 0 },
                new BusLocationLog { LogId = 5, BusId = 3, TripId = 3, Latitude = 24.9200, Longitude = 67.0900, Timestamp = DateTime.Today.AddHours(7), Speed = 0 },
                new BusLocationLog { LogId = 6, BusId = 3, TripId = 3, Latitude = 24.9300, Longitude = 67.0800, Timestamp = DateTime.Today.AddHours(7).AddMinutes(8), Speed = 30 },
            };
            db.BusLocationLogs.AddRange(locationLogs);
            db.SaveChanges();

            // 16. RouteMergeHistory
            var mergeHistory = new List<RouteMergeHistory>
            {
                new RouteMergeHistory { MergeId = 1, OriginalRoute1Id = 4, OriginalRoute2Id = 5, NewRouteId = 4, InitiatedByAdminId = 1, MergeDate = DateTime.Today.AddDays(-30), EffectiveDate = DateTime.Today.AddDays(-25), IsNotifiedToStudents = true },
            };
            db.RouteMergeHistories.AddRange(mergeHistory);
            db.SaveChanges();
        }
    }
}
