using EduRideCode.BL.Logging;

namespace EduRideCode.Services
{
    public class QRCodeService
    {
        private readonly IAppLogger _logger;

        public QRCodeService(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("QRCodeService Initialized");
        }
    }
}