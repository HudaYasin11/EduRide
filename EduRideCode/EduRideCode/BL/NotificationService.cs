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
           
            var students = await _db.GetAllAsync<Student>();

            foreach (var student in students)
            {
                _logger.Information("To: {Email} | Routes {R1} & {R2} merged into new route. Effective: {Date}",
                    student.Email, routeId1, routeId2, effectiveDate.ToShortDateString());
            }

            _logger.Information("Merge alert sent to {Count} students", students.Count);
        }
       
        public async Task SendChallanNotification(int offenderId, string offenderType, decimal amount, DateTime dueDate)
        {
            if (offenderType == "Student")
            {
                var student = await _db.GetByIdAsync<Student>(offenderId);
                _logger.Information(" Challan of PKR {Amount} issued to Student {Email}. Due: {DueDate}",
                    amount, student?.Email, dueDate.ToShortDateString());
            }
            else if (offenderType == "Driver")
            {
                var driver = await _db.GetByIdAsync<Driver>(offenderId);
                _logger.Information(" Challan of PKR {Amount} issued to Driver {Email}. Due: {DueDate}",
                    amount, driver?.Email, dueDate.ToShortDateString());
            }
        }
        
        public async Task SendComplaintResolved(int studentId, int complaintId, string status)
        {
            var student = await _db.GetByIdAsync<Student>(studentId);
            _logger.Information("Complaint #{CId} marked as {Status} for {Email}",
                complaintId, status, student?.Email);
        }
       
        public async Task SendAttendanceReminder(int driverId, string shift)
        {
            var driver = await _db.GetByIdAsync<Driver>(driverId);
            _logger.Information("Attendance reminder for {Shift} shift sent to Driver {Email}",
                shift, driver?.Email);
        }
    }
}
