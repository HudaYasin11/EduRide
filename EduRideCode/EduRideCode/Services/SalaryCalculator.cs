using EduRideCode.BL.Logging;

namespace EduRideCode.Services
{
    public class SalaryCalculator
    {
        private readonly IAppLogger _logger;

        public SalaryCalculator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("SalaryCalculator Initialized");
        }
    }
}