using EduRideCode.BL.Logging;
using EduRideCode.Models;

namespace EduRideCode.Services
{
    /// <summary>
    /// Logger that saves logs to database table instead of text file
    /// </summary>
    public class DatabaseLogger : IAppLogger
    {
        private readonly EduRideDbContext _context;
        private readonly string _serviceName;

        public DatabaseLogger(EduRideDbContext context, string serviceName = "EduRide")
        {
            _context = context;
            _serviceName = serviceName;
        }

        public void Information(string message, params object[] args)
        {
            string formattedMessage = string.Format(message, args);
            SaveLog("Information", formattedMessage, null);
        }

        public void Warning(string message, params object[] args)
        {
            string formattedMessage = string.Format(message, args);
            SaveLog("Warning", formattedMessage, null);
        }

        public void Error(string message, params object[] args)
        {
            string formattedMessage = string.Format(message, args);
            SaveLog("Error", formattedMessage, null);
        }

        public void Error(Exception ex, string message, params object[] args)
        {
            string formattedMessage = string.Format(message, args);
            string exceptionDetails = ex.ToString();
            SaveLog("Error", formattedMessage, exceptionDetails);
        }

        public void Debug(string message, params object[] args)
        {
            string formattedMessage = string.Format(message, args);
            SaveLog("Debug", formattedMessage, null);
        }

        private void SaveLog(string level, string message, string exception)
        {
            try
            {
                LogEntry log = new LogEntry();
                log.Level = level;
                log.Service = _serviceName;
                log.Message = message;
                log.Exception = exception ?? "";

                _context.Logs.Add(log);
                _context.SaveChanges();
            }
            catch
            {
                // If database logging fails, don't crash the app
            }
        }
    }
}