using EduRideCode.BL.Logging;
using Serilog;  

namespace EduRideCode.BL.Logging
{
    public class SerilogLogger : IAppLogger
    {
        private readonly Serilog.ILogger _logger;  
        private readonly string _serviceName;

        public SerilogLogger(Serilog.ILogger logger, string serviceName = "EduRide")
        {
            _logger = logger;
            _serviceName = serviceName;
        }

        public void Information(string message, params object[] args)
        {
            _logger.ForContext("Service", _serviceName).Information(message, args);
        }

        public void Warning(string message, params object[] args)
        {
            _logger.ForContext("Service", _serviceName).Warning(message, args);
        }

        public void Error(string message, params object[] args)
        {
            _logger.ForContext("Service", _serviceName).Error(message, args);
        }

        public void Error(Exception ex, string message, params object[] args)
        {
            _logger.ForContext("Service", _serviceName).Error(ex, message, args);
        }

        public void Debug(string message, params object[] args)
        {
            _logger.ForContext("Service", _serviceName).Debug(message, args);
        }
    }
}