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
            var adminUser1 = new User { Email = "admin@eduride.pk", Password = "admin123", Role = "Admin", CreatedAt = DateTime.Now };
            var adminUser2 = new User { Email = "admin2@eduride.pk", Password = "admin123", Role = "Admin", CreatedAt = DateTime.Now };
            var driverUser1 = new User { Email = "driver1@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now };
            var driverUser2 = new User { Email = "driver2@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now };
            var driverUser3 = new User { Email = "driver3@eduride.pk", Password = "driver123", Role = "Driver", CreatedAt = DateTime.Now };
            var studentUser1 = new User { Email = "student1@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now };
            var studentUser2 = new User { Email = "student2@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now };
            var studentUser3 = new User { Email = "student3@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now };
            var studentUser4 = new User { Email = "student4@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now };
            var studentUser5 = new User { Email = "student5@nu.edu.pk", Password = "student123", Role = "Student", CreatedAt = DateTime.Now };
            db.Users.AddRange(adminUser1, adminUser2, driverUser1, driverUser2, driverUser3, studentUser1, studentUser2, studentUser3, studentUser4, studentUser5);
            db.SaveChanges();

            // 2. Routes
            var route1 = new Models.Route { RouteNumber = "R1", RouteName = "Saddar - FAST", Shift = "Morning", TotalTime = 45, NumberOfStops = 5, Status = "Active" };
            var route2 = new Models.Route { RouteNumber = "R2", RouteName = "DHA - FAST", Shift = "Morning", TotalTime = 35, NumberOfStops = 4, Status = "Active" };
            var route3 = new Models.Route { RouteNumber = "R3", RouteName = "Gulshan - FAST", Shift = "Morning", TotalTime = 50, NumberOfStops = 6, Status = "Active" };
            var route4 = new Models.Route { RouteNumber = "R4", RouteName = "North Nazimabad - FAST", Shift = "Evening", TotalTime = 40, NumberOfStops = 5, Status = "Active" };
            var route5 = new Models.Route { RouteNumber = "R5", RouteName = "Korangi - FAST", Shift = "Evening", TotalTime = 55, NumberOfStops = 7, Status = "Inactive" };
            db.Routes.AddRange(route1, route2, route3, route4, route5);
            db.SaveChanges();

            // 3. BusStops
            var stop1 = new BusStop { StopName = "Saddar", Location = "Saddar, Karachi", Latitude = 24.8607, Longitude = 67.0100 };
            var stop2 = new BusStop { StopName = "Bahadurabad", Location = "Bahadurabad Chowrangi", Latitude = 24.8750, Longitude = 67.0650 };
            var stop3 = new BusStop { StopName = "Gulshan Chowrangi", Location = "Gulshan-e-Iqbal", Latitude = 24.9200, Longitude = 67.0900 };
            var stop4 = new BusStop { StopName = "Hassan Square", Location = "Hassan Square", Latitude = 24.9300, Longitude = 67.0800 };
            var stop5 = new BusStop { StopName = "FAST University", Location = "FAST-NUCES Main Campus", Latitude = 24.9400, Longitude = 67.1100 };
            var stop6 = new BusStop { StopName = "DHA Phase 6", Location = "DHA Phase 6, Karachi", Latitude = 24.8050, Longitude = 67.0650 };
            var stop7 = new BusStop { StopName = "Karsaz", Location = "Karsaz Road", Latitude = 24.8700, Longitude = 67.0750 };
            var stop8 = new BusStop { StopName = "Nursery", Location = "Nursery, Shahrah-e-Faisal", Latitude = 24.8650, Longitude = 67.0700 };
            var stop9 = new BusStop { StopName = "North Nazimabad", Location = "North Nazimabad Block H", Latitude = 24.9500, Longitude = 67.0300 };
            var stop10 = new BusStop { StopName = "Korangi Crossing", Location = "Korangi Industrial Area", Latitude = 24.8300, Longitude = 67.1300 };
            db.BusStops.AddRange(stop1, stop2, stop3, stop4, stop5, stop6, stop7, stop8, stop9, stop10);
            db.SaveChanges();

            // 4. Buses
            var bus1 = new Bus { BusNumber = "BUS-001", Capacity = 50, CurrentOccupancy = 32, Status = "Active", RouteId = route1.RouteId, TotalRouteTime = 45, CreatedAt = DateTime.Now };
            var bus2 = new Bus { BusNumber = "BUS-002", Capacity = 50, CurrentOccupancy = 28, Status = "Active", RouteId = route2.RouteId, TotalRouteTime = 35, CreatedAt = DateTime.Now };
            var bus3 = new Bus { BusNumber = "BUS-003", Capacity = 45, CurrentOccupancy = 40, Status = "Active", RouteId = route3.RouteId, TotalRouteTime = 50, CreatedAt = DateTime.Now };
            var bus4 = new Bus { BusNumber = "BUS-004", Capacity = 50, CurrentOccupancy = 20, Status = "Active", RouteId = route4.RouteId, TotalRouteTime = 40, CreatedAt = DateTime.Now };
            var bus5 = new Bus { BusNumber = "BUS-005", Capacity = 45, CurrentOccupancy = 0, Status = "Maintenance", RouteId = route5.RouteId, TotalRouteTime = 55, CreatedAt = DateTime.Now };
            db.Buses.AddRange(bus1, bus2, bus3, bus4, bus5);
            db.SaveChanges();

            // 5. Admins
            var admin1 = new Admin { UserId = adminUser1.UserId, Name = "Usman Ahmed", Designation = "Transport Manager", CreatedAt = DateTime.Now };
            var admin2 = new Admin { UserId = adminUser2.UserId, Name = "Ali Raza", Designation = "Assistant Manager", CreatedAt = DateTime.Now };
            db.Admins.AddRange(admin1, admin2);
            db.SaveChanges();

            // 6. Drivers
            var driver1 = new Driver { UserId = driverUser1.UserId, Name = "Kamran Khan", PhoneNumber = "03001234567", Address = "Gulshan Block 5", Age = 35, LicenseNumber = "KHI-DL-2020-001", Salary = 45000, CreatedAt = DateTime.Now, AssignedBusId = bus1.BusId };
            var driver2 = new Driver { UserId = driverUser2.UserId, Name = "Rizwan Ali", PhoneNumber = "03009876543", Address = "DHA Phase 2", Age = 40, LicenseNumber = "KHI-DL-2019-045", Salary = 48000, CreatedAt = DateTime.Now, AssignedBusId = bus2.BusId };
            var driver3 = new Driver { UserId = driverUser3.UserId, Name = "Farooq Hussain", PhoneNumber = "03211112233", Address = "North Nazimabad", Age = 38, LicenseNumber = "KHI-DL-2021-012", Salary = 45000, CreatedAt = DateTime.Now, AssignedBusId = bus3.BusId };
            db.Drivers.AddRange(driver1, driver2, driver3);
            db.SaveChanges();

            // 7. Students
            var student1 = new Student { UserId = studentUser1.UserId, Name = "Ahmed Hassan", RegistrationNumber = "22I-0001", PhoneNumber = "03331112233", Address = "Saddar", RouteId = route1.RouteId, CreatedAt = DateTime.Now };
            var student2 = new Student { UserId = studentUser2.UserId, Name = "Sara Khan", RegistrationNumber = "22I-0002", PhoneNumber = "03332223344", Address = "DHA Phase 4", RouteId = route2.RouteId, CreatedAt = DateTime.Now };
            var student3 = new Student { UserId = studentUser3.UserId, Name = "Bilal Ahmed", RegistrationNumber = "22I-0003", PhoneNumber = "03333334455", Address = "Gulshan Block 13", RouteId = route3.RouteId, CreatedAt = DateTime.Now };
            var student4 = new Student { UserId = studentUser4.UserId, Name = "Fatima Zahra", RegistrationNumber = "22I-0004", PhoneNumber = "03334445566", Address = "North Nazimabad", RouteId = route4.RouteId, CreatedAt = DateTime.Now };
            var student5 = new Student { UserId = studentUser5.UserId, Name = "Omar Farooq", RegistrationNumber = "22I-0005", PhoneNumber = "03335556677", Address = "Korangi", RouteId = route1.RouteId, CreatedAt = DateTime.Now };
            db.Students.AddRange(student1, student2, student3, student4, student5);
            db.SaveChanges();

            // 8. RouteStops
            db.RouteStops.AddRange(
                new RouteStop { RouteId = route1.RouteId, StopId = stop1.StopId, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteId = route1.RouteId, StopId = stop2.StopId, StopOrder = 2, DistanceFromPrevious = 3.5, EstimatedTimeMinutes = 10 },
                new RouteStop { RouteId = route1.RouteId, StopId = stop3.StopId, StopOrder = 3, DistanceFromPrevious = 4.0, EstimatedTimeMinutes = 12 },
                new RouteStop { RouteId = route1.RouteId, StopId = stop4.StopId, StopOrder = 4, DistanceFromPrevious = 2.0, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteId = route1.RouteId, StopId = stop5.StopId, StopOrder = 5, DistanceFromPrevious = 3.0, EstimatedTimeMinutes = 15 },
                new RouteStop { RouteId = route2.RouteId, StopId = stop6.StopId, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteId = route2.RouteId, StopId = stop7.StopId, StopOrder = 2, DistanceFromPrevious = 5.0, EstimatedTimeMinutes = 12 },
                new RouteStop { RouteId = route2.RouteId, StopId = stop8.StopId, StopOrder = 3, DistanceFromPrevious = 2.5, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteId = route2.RouteId, StopId = stop5.StopId, StopOrder = 4, DistanceFromPrevious = 6.0, EstimatedTimeMinutes = 15 },
                new RouteStop { RouteId = route3.RouteId, StopId = stop3.StopId, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 },
                new RouteStop { RouteId = route3.RouteId, StopId = stop4.StopId, StopOrder = 2, DistanceFromPrevious = 2.0, EstimatedTimeMinutes = 8 },
                new RouteStop { RouteId = route3.RouteId, StopId = stop5.StopId, StopOrder = 3, DistanceFromPrevious = 3.0, EstimatedTimeMinutes = 12 }
            );
            db.SaveChanges();

            // 9. BusSchedules
            db.BusSchedules.AddRange(
                new BusSchedule { RouteId = route1.RouteId, DayOfWeek = "Monday", StopName = "Saddar", ArrivalTime = new TimeSpan(7, 0, 0), DepartureTime = new TimeSpan(7, 5, 0), Shift = "Morning" },
                new BusSchedule { RouteId = route1.RouteId, DayOfWeek = "Monday", StopName = "Bahadurabad", ArrivalTime = new TimeSpan(7, 15, 0), DepartureTime = new TimeSpan(7, 18, 0), Shift = "Morning" },
                new BusSchedule { RouteId = route1.RouteId, DayOfWeek = "Monday", StopName = "FAST University", ArrivalTime = new TimeSpan(7, 45, 0), DepartureTime = new TimeSpan(7, 45, 0), Shift = "Morning" },
                new BusSchedule { RouteId = route2.RouteId, DayOfWeek = "Monday", StopName = "DHA Phase 6", ArrivalTime = new TimeSpan(7, 10, 0), DepartureTime = new TimeSpan(7, 15, 0), Shift = "Morning" },
                new BusSchedule { RouteId = route2.RouteId, DayOfWeek = "Monday", StopName = "FAST University", ArrivalTime = new TimeSpan(7, 45, 0), DepartureTime = new TimeSpan(7, 45, 0), Shift = "Morning" },
                new BusSchedule { RouteId = route3.RouteId, DayOfWeek = "Tuesday", StopName = "Gulshan Chowrangi", ArrivalTime = new TimeSpan(7, 0, 0), DepartureTime = new TimeSpan(7, 5, 0), Shift = "Morning" }
            );
            db.SaveChanges();

            // 10. Trips
            var trip1 = new Trip { BusId = bus1.BusId, RouteId = route1.RouteId, DriverId = driver1.DriverId, StartTime = DateTime.Today.AddHours(7), EndTime = DateTime.Today.AddHours(7).AddMinutes(45), StartOccupancy = 0, CurrentOccupancy = 32, CurrentLatitude = 24.9400, CurrentLongitude = 67.1100, CurrentStop = "FAST University", NextStop = "", ETAMinutes = 0, Status = "Completed", Speed = 0 };
            var trip2 = new Trip { BusId = bus2.BusId, RouteId = route2.RouteId, DriverId = driver2.DriverId, StartTime = DateTime.Today.AddHours(7).AddMinutes(10), EndTime = DateTime.Today.AddHours(7).AddMinutes(45), StartOccupancy = 0, CurrentOccupancy = 28, CurrentLatitude = 24.9400, CurrentLongitude = 67.1100, CurrentStop = "FAST University", NextStop = "", ETAMinutes = 0, Status = "Completed", Speed = 0 };
            var trip3 = new Trip { BusId = bus3.BusId, RouteId = route3.RouteId, DriverId = driver3.DriverId, StartTime = DateTime.Today.AddHours(7), EndTime = null, StartOccupancy = 0, CurrentOccupancy = 35, CurrentLatitude = 24.9300, CurrentLongitude = 67.0800, CurrentStop = "Hassan Square", NextStop = "FAST University", ETAMinutes = 12, Status = "InProgress", Speed = 30 };
            var trip4 = new Trip { BusId = bus1.BusId, RouteId = route1.RouteId, DriverId = driver1.DriverId, StartTime = DateTime.Today.AddHours(14), EndTime = null, StartOccupancy = 30, CurrentOccupancy = 25, CurrentLatitude = 24.8750, CurrentLongitude = 67.0650, CurrentStop = "Bahadurabad", NextStop = "Saddar", ETAMinutes = 10, Status = "InProgress", Speed = 25 };
            db.Trips.AddRange(trip1, trip2, trip3, trip4);
            db.SaveChanges();

            // 11. Attendance
            db.Attendances.AddRange(
                new Attendance { DriverId = driver1.DriverId, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(6).AddMinutes(45), CheckOutTime = DateTime.Today.AddHours(15), Status = "Present", Remarks = "" },
                new Attendance { DriverId = driver2.DriverId, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(6).AddMinutes(50), CheckOutTime = DateTime.Today.AddHours(15).AddMinutes(10), Status = "Present", Remarks = "" },
                new Attendance { DriverId = driver3.DriverId, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(7).AddMinutes(15), CheckOutTime = null, Status = "Late", Remarks = "Traffic jam" },
                new Attendance { DriverId = driver1.DriverId, Date = DateTime.Today.AddDays(-1), CheckInTime = DateTime.Today.AddDays(-1).AddHours(6).AddMinutes(50), CheckOutTime = DateTime.Today.AddDays(-1).AddHours(15), Status = "Present", Remarks = "" },
                new Attendance { DriverId = driver2.DriverId, Date = DateTime.Today.AddDays(-1), CheckInTime = null, CheckOutTime = null, Status = "Absent", Remarks = "Sick leave" }
            );
            db.SaveChanges();

            // 12. Challans
            db.Challans.AddRange(
                new Challan { OffenderType = "Driver", OffenderId = driver1.DriverId, BusId = bus1.BusId, IssuedByAdminId = admin1.AdminId, Amount = 5000, ViolationType = "Speeding", Description = "Exceeded speed limit on Shahrah-e-Faisal", Status = "Paid", IssueDate = DateTime.Today.AddDays(-10), DueDate = DateTime.Today.AddDays(-3), PaidDate = DateTime.Today.AddDays(-5), PaymentMethod = "Cash" },
                new Challan { OffenderType = "Driver", OffenderId = driver2.DriverId, BusId = bus2.BusId, IssuedByAdminId = admin1.AdminId, Amount = 3000, ViolationType = "Late Arrival", Description = "Arrived 20 mins late at first stop", Status = "Pending", IssueDate = DateTime.Today.AddDays(-2), DueDate = DateTime.Today.AddDays(5), PaidDate = null, PaymentMethod = null },
                new Challan { OffenderType = "Student", OffenderId = student3.StudentId, BusId = bus3.BusId, IssuedByAdminId = admin2.AdminId, Amount = 1000, ViolationType = "Misconduct", Description = "Damaging bus seat", Status = "Pending", IssueDate = DateTime.Today.AddDays(-1), DueDate = DateTime.Today.AddDays(7), PaidDate = null, PaymentMethod = null }
            );
            db.SaveChanges();

            // 13. Complaints
            db.Complaints.AddRange(
                new Complaint { StudentId = student1.StudentId, RouteId = route1.RouteId, BusId = bus1.BusId, ComplaintType = "Late Arrival", Description = "Bus arrived 30 minutes late today", Status = "Resolved", CreatedAt = DateTime.Today.AddDays(-5), ResolvedAt = DateTime.Today.AddDays(-3), AdminResponse = "Driver has been warned. Schedule adjusted." },
                new Complaint { StudentId = student2.StudentId, RouteId = route2.RouteId, BusId = bus2.BusId, ComplaintType = "Overcrowding", Description = "Bus is always overcrowded, no seats available", Status = "InProgress", CreatedAt = DateTime.Today.AddDays(-2), ResolvedAt = null, AdminResponse = "" },
                new Complaint { StudentId = student3.StudentId, RouteId = route3.RouteId, BusId = bus3.BusId, ComplaintType = "Reckless Driving", Description = "Driver drives too fast on turns", Status = "Pending", CreatedAt = DateTime.Today.AddDays(-1), ResolvedAt = null, AdminResponse = "" }
            );
            db.SaveChanges();

            // 14. Salaries
            db.Salaries.AddRange(
                new Salary { DriverId = driver1.DriverId, Amount = 45000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Month = DateTime.Now.Month, Year = DateTime.Now.Year },
                new Salary { DriverId = driver2.DriverId, Amount = 48000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Month = DateTime.Now.Month, Year = DateTime.Now.Year },
                new Salary { DriverId = driver3.DriverId, Amount = 45000, Status = "Pending", PaymentDate = DateTime.Today, Month = DateTime.Now.Month, Year = DateTime.Now.Year }
            );
            db.SaveChanges();

            // 15. BusLocationLogs
            db.BusLocationLogs.AddRange(
                new BusLocationLog { BusId = bus1.BusId, TripId = trip1.TripId, Latitude = 24.8607, Longitude = 67.0100, Timestamp = DateTime.Today.AddHours(7), Speed = 0 },
                new BusLocationLog { BusId = bus1.BusId, TripId = trip1.TripId, Latitude = 24.8750, Longitude = 67.0650, Timestamp = DateTime.Today.AddHours(7).AddMinutes(10), Speed = 35 },
                new BusLocationLog { BusId = bus1.BusId, TripId = trip1.TripId, Latitude = 24.9200, Longitude = 67.0900, Timestamp = DateTime.Today.AddHours(7).AddMinutes(22), Speed = 40 },
                new BusLocationLog { BusId = bus1.BusId, TripId = trip1.TripId, Latitude = 24.9400, Longitude = 67.1100, Timestamp = DateTime.Today.AddHours(7).AddMinutes(45), Speed = 0 },
                new BusLocationLog { BusId = bus3.BusId, TripId = trip3.TripId, Latitude = 24.9200, Longitude = 67.0900, Timestamp = DateTime.Today.AddHours(7), Speed = 0 },
                new BusLocationLog { BusId = bus3.BusId, TripId = trip3.TripId, Latitude = 24.9300, Longitude = 67.0800, Timestamp = DateTime.Today.AddHours(7).AddMinutes(8), Speed = 30 }
            );
            db.SaveChanges();

            // 16. RouteMergeHistory
            db.RouteMergeHistories.Add(
                new RouteMergeHistory { OriginalRoute1Id = route4.RouteId, OriginalRoute2Id = route5.RouteId, NewRouteId = route4.RouteId, InitiatedByAdminId = admin1.AdminId, MergeDate = DateTime.Today.AddDays(-30), EffectiveDate = DateTime.Today.AddDays(-25), IsNotifiedToStudents = true }
            );
            db.SaveChanges();
        }
    }
}
