using EduRideCode.BL.Logging;
using EduRideCode.Models;

namespace EduRideCode.BL
{
    public class ChallanService
    {
        private readonly IAppLogger _logger;
        private readonly DBHelper _db;
        private readonly NotificationService _notify;

        public ChallanService(IAppLogger logger, DBHelper db, NotificationService notify)
        {
            _logger = logger;
            _db = db;
            _notify = notify;
        }

        public async Task<Challan> IssueChallan(string offenderType, int offenderId, int busId,
           decimal amount, string violationType, string description)
        {
            var challan = new Challan
            {
                OffenderType = offenderType,
                OffenderId = offenderId,
                BusId = busId,
                Amount = amount,
                ViolationType = violationType,
                Description = description,
                Status = "Unpaid",
                IssueDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };

            var saved = await _db.AddAsync(challan);

            await _notify.SendChallanNotification(offenderId, offenderType, amount, saved.DueDate);

            _logger.Information("Challan #{Id} issued to {Type} ID {OffenderId} for PKR {Amount}",
                saved.ChallanId, offenderType, offenderId, amount);

            return saved;
        }

        public async Task<bool> PayChallan(int challanId, string paymentMethod)
        {
            var challan = await _db.GetByIdAsync<Challan>(challanId);

            if (challan == null)
            {
                _logger.Warning("Challan #{Id} not found", challanId);
                return false;
            }

            if (challan.Status == "Paid")
            {
                _logger.Warning("Challan #{Id} already paid", challanId);
                return false;
            }

            challan.Status = "Paid";
            challan.PaidDate = DateTime.Now;
            challan.PaymentMethod = paymentMethod;

            await _db.UpdateAsync(challan);

            _logger.Information("Challan #{ChallanId} paid via {Method} for PKR {Amount}",
                challanId, paymentMethod, challan.Amount);

            return true;
        }

        public async Task<List<Challan>> GetStudentChallans(int studentId)
        {
            var all = await _db.GetAllAsync<Challan>();
            var result = new List<Challan>();

            foreach (var c in all)
            {
                if (c.OffenderType == "Student" && c.OffenderId == studentId)
                {
                    result.Add(c);
                }
            }

            return result;
        }

        public async Task<List<Challan>> GetPendingStudentChallans(int studentId)
        {
            var all = await GetStudentChallans(studentId);
            var result = new List<Challan>();

            foreach (var c in all)
            {
                if (c.Status == "Unpaid")
                {
                    result.Add(c);
                }
            }

            return result;
        }

        public async Task<decimal> GetPendingAmount(int studentId)
        {
            var pending = await GetPendingStudentChallans(studentId);
            decimal total = 0;

            foreach (var c in pending)
            {
                total = total + c.Amount;
            }

            return total;
        }

        public async Task<List<Challan>> GetDriverChallans(int driverId)
        {
            var all = await _db.GetAllAsync<Challan>();
            var result = new List<Challan>();

            foreach (var c in all)
            {
                if (c.OffenderType == "Driver" && c.OffenderId == driverId)
                {
                    result.Add(c);
                }
            }

            return result;
        }

        public async Task<List<Challan>> GetAllChallans()
        {
            return await _db.GetAllAsync<Challan>();
        }

        public async Task<List<Challan>> GetUnpaidChallans()
        {
            var all = await _db.GetAllAsync<Challan>();
            var result = new List<Challan>();

            foreach (var c in all)
            {
                if (c.Status == "Unpaid")
                {
                    result.Add(c);
                }
            }

            return result;
        }

        public async Task<List<Challan>> GetChallansByDateRange(DateTime fromDate, DateTime toDate)
        {
            var all = await _db.GetAllAsync<Challan>();
            var result = new List<Challan>();

            foreach (var c in all)
            {
                if (c.IssueDate >= fromDate && c.IssueDate <= toDate)
                {
                    result.Add(c);
                }
            }

            return result;
        }
    }
}