using Microsoft.EntityFrameworkCore;
using EduRideCode.Models;

namespace EduRideCode
{
    public class EduRideDbContext : DbContext
    {
        public EduRideDbContext(DbContextOptions<EduRideDbContext> options)
            : base(options)
        {
        }

        // ALL your tables from ERD
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<EduRideCode.Models.Route> Routes { get; set; }
        public DbSet<BusStop> BusStops { get; set; }
        public DbSet<RouteStop> RouteStops { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Challan> Challans { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<BusSchedule> BusSchedules { get; set; }
        public DbSet<BusLocationLog> BusLocationLogs { get; set; }
        public DbSet<RouteMergeHistory> RouteMergeHistories { get; set; }

        public DbSet<LogEntry> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ADD THIS LINE - Tell EF to ignore ASP.NET Route class
            modelBuilder.Ignore<Microsoft.AspNetCore.Routing.Route>();

            base.OnModelCreating(modelBuilder);

            // Configure primary keys
            modelBuilder.Entity<Student>().HasKey(s => s.StudentId);
            modelBuilder.Entity<Driver>().HasKey(d => d.DriverId);
            modelBuilder.Entity<Admin>().HasKey(a => a.AdminId);
            modelBuilder.Entity<Bus>().HasKey(b => b.BusId);
            modelBuilder.Entity<EduRideCode.Models.Route>().HasKey(r => r.RouteId);
            modelBuilder.Entity<Attendance>().HasKey(a => a.AttendanceId);
            modelBuilder.Entity<Challan>().HasKey(c => c.ChallanId);
            modelBuilder.Entity<Complaint>().HasKey(c => c.ComplaintId);
            modelBuilder.Entity<Trip>().HasKey(t => t.TripId);
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<Salary>().HasKey(s => s.SalaryId);
            modelBuilder.Entity<BusSchedule>().HasKey(bs => bs.ScheduleId);
            modelBuilder.Entity<BusLocationLog>().HasKey(bll => bll.LogId);
            modelBuilder.Entity<RouteStop>().HasKey(rs => rs.RouteStopId);
            modelBuilder.Entity<BusStop>().HasKey(bs => bs.StopId);
            modelBuilder.Entity<RouteMergeHistory>().HasKey(rm => rm.MergeId);
            modelBuilder.Entity<Admin>()
        .HasOne(a => a.User) // An Admin has one User
        .WithOne() // A User has one Admin (or .WithMany(u => u.Admins) if one user can be multiple admins)
        .HasForeignKey<Admin>(a => a.UserId); // The foreign key is in the Admin table

            // Configure the relationship for the admin who approved the user
            modelBuilder.Entity<User>()
                .HasOne(u => u.ApprovedByAdmin) // A User was approved by one Admin
                .WithMany() // An Admin can approve many Users
                .HasForeignKey(u => u.ApprovedByAdminId);
        }
    }
}