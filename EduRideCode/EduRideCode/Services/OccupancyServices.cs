using EduRideCode.BL.Logging;

namespace EduRideCode.Services
{
    public class OccupancyService
    {
        private readonly IAppLogger _logger;

        public OccupancyService(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("OccupancyService Initialized");
        }
    }
}