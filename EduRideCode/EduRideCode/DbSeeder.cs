using EduRideCode.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode
{
    public static class DbSeeder
    {
        public static void Seed(EduRideDbContext db)
        {
            if (db.Users.Any()) return;

            try
            {
                var hasher = new PasswordHasher<User>();

                // 1. Users (approved so seeded accounts can log in immediately)
                var adminUser = new User { Email = "admin@eduride.com", Role = "Admin", Status = "Approved", ApprovedAt = DateTime.Now };
                adminUser.Password = hasher.HashPassword(adminUser, "admin123");

                var driverUser = new User { Email = "driver1@eduride.pk", Role = "Driver", Status = "Approved", ApprovedAt = DateTime.Now };
                driverUser.Password = hasher.HashPassword(driverUser, "driver123");

                var studentUser = new User { Email = "student1@nu.edu.pk", Role = "Student", Status = "Approved", ApprovedAt = DateTime.Now };
                studentUser.Password = hasher.HashPassword(studentUser, "student123");

                db.Users.AddRange(adminUser, driverUser, studentUser);
                db.SaveChanges();

                // 2. Route
                var route = new Models.Route { RouteNumber = "R1", RouteName = "Saddar - FAST", Shift = "Morning", TotalTime = 45, NumberOfStops = 5, Status = "Active" };
                db.Routes.Add(route);
                db.SaveChanges();

                // 3. BusStop
                var stop = new BusStop { StopName = "Saddar", Location = "Saddar, Karachi", Latitude = 24.8607, Longitude = 67.0100 };
                db.BusStops.Add(stop);
                db.SaveChanges();

                // 4. Bus
                var bus = new Bus { BusNumber = "BUS-001", Capacity = 50, CurrentOccupancy = 30, Status = "Active", RouteId = route.RouteId, TotalRouteTime = 45 };
                db.Buses.Add(bus);
                db.SaveChanges();

                // 5. Admin
                var admin = new Admin { UserId = adminUser.UserId, Name = "Usman Ahmed", Designation = "Transport Manager" };
                db.Admins.Add(admin);
                db.SaveChanges();

                // 6. Driver - must null out nav properties set by constructor
                var driver = new Driver
                {
                    UserId = driverUser.UserId,
                    Name = "Kamran Khan",
                    PhoneNumber = "03001234567",
                    Address = "Gulshan Block 5",
                    Age = 35,
                    LicenseNumber = "KHI-DL-2020-001",
                    Salary = 45000,
                    AssignedBusId = bus.BusId
                };
                driver.User = null!;
                driver.AssignedBus = null!;
                db.Drivers.Add(driver);
                db.SaveChanges();

                // 7. Student
                var student = new Student { UserId = studentUser.UserId, Name = "Ahmed Hassan", RegistrationNumber = "22I-0001", PhoneNumber = "03331112233", Address = "Saddar", RouteId = route.RouteId };
                db.Students.Add(student);
                db.SaveChanges();

                // 8. RouteStop
                db.RouteStops.Add(new RouteStop { RouteId = route.RouteId, StopId = stop.StopId, StopOrder = 1, DistanceFromPrevious = 0, EstimatedTimeMinutes = 0 });
                db.SaveChanges();

                // 9. BusSchedule
                db.BusSchedules.Add(new BusSchedule { RouteId = route.RouteId, DayOfWeek = "Monday", StopName = "Saddar", ArrivalTime = new TimeSpan(7, 0, 0), DepartureTime = new TimeSpan(7, 5, 0), Shift = "Morning" });
                db.SaveChanges();

                // 10. Trip
                var trip = new Trip { BusId = bus.BusId, RouteId = route.RouteId, DriverId = driver.DriverId, StartTime = DateTime.Today.AddHours(7), EndTime = DateTime.Today.AddHours(7).AddMinutes(45), StartOccupancy = 0, CurrentOccupancy = 30, CurrentLatitude = 24.9400, CurrentLongitude = 67.1100, CurrentStop = "FAST University", NextStop = "", ETAMinutes = 0, Status = "Completed", Speed = 0 };
                db.Trips.Add(trip);
                db.SaveChanges();

                // 11. Attendance
                db.Attendances.Add(new Attendance { DriverId = driver.DriverId, Date = DateTime.Today, CheckInTime = DateTime.Today.AddHours(6).AddMinutes(45), CheckOutTime = DateTime.Today.AddHours(15), Status = "Present", Remarks = "" });
                db.SaveChanges();

                // 12. Challan
                db.Challans.Add(new Challan { OffenderType = "Driver", OffenderId = driver.DriverId, BusId = bus.BusId, IssuedByAdminId = admin.AdminId, Amount = 5000, ViolationType = "Speeding", Description = "Exceeded speed limit", Status = "Paid", IssueDate = DateTime.Today.AddDays(-10), DueDate = DateTime.Today.AddDays(-3), PaidDate = DateTime.Today.AddDays(-5), PaymentMethod = "Cash" });
                db.SaveChanges();

                // 13. Complaint
                db.Complaints.Add(new Complaint { StudentId = student.StudentId, RouteId = route.RouteId, BusId = bus.BusId, ComplaintType = "Late Arrival", Description = "Bus arrived 30 minutes late", Status = "Resolved", CreatedAt = DateTime.Today.AddDays(-5), ResolvedAt = DateTime.Today.AddDays(-3), AdminResponse = "Driver warned." });
                db.SaveChanges();

                // 14. Salary
                db.Salaries.Add(new Salary { DriverId = driver.DriverId, Amount = 45000, Status = "Paid", PaymentDate = DateTime.Today.AddDays(-5), Month = DateTime.Now.Month, Year = DateTime.Now.Year });
                db.SaveChanges();

                // 15. BusLocationLog
                db.BusLocationLogs.Add(new BusLocationLog { BusId = bus.BusId, TripId = trip.TripId, Latitude = 24.8607, Longitude = 67.0100, Timestamp = DateTime.Today.AddHours(7), Speed = 0 });
                db.SaveChanges();

                // 16. RouteMergeHistory - needs 2 routes
                var route2 = new Models.Route { RouteNumber = "R2", RouteName = "DHA - FAST", Shift = "Morning", TotalTime = 35, NumberOfStops = 4, Status = "Inactive" };
                db.Routes.Add(route2);
                db.SaveChanges();

                db.RouteMergeHistories.Add(new RouteMergeHistory { OriginalRoute1Id = route.RouteId, OriginalRoute2Id = route2.RouteId, NewRouteId = route.RouteId, InitiatedByAdminId = admin.AdminId, MergeDate = DateTime.Today.AddDays(-30), EffectiveDate = DateTime.Today.AddDays(-25), IsNotifiedToStudents = true });
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Seeding failed: {innerMsg}", ex);
            }
        }
    }
}
