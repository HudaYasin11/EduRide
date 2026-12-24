using EduRideCode.BL.Logging;
using EduRideCode.Models;
using System.Text.RegularExpressions;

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
            SaveLog("Information", FormatMessage(message, args), null);
        }

        public void Warning(string message, params object[] args)
        {
            SaveLog("Warning", FormatMessage(message, args), null);
        }

        public void Error(string message, params object[] args)
        {
            SaveLog("Error", FormatMessage(message, args), null);
        }

        public void Error(Exception ex, string message, params object[] args)
        {
            SaveLog("Error", FormatMessage(message, args), ex?.ToString());
        }

        public void Debug(string message, params object[] args)
        {
            SaveLog("Debug", FormatMessage(message, args), null);
        }

        /// <summary>
        /// Safely formats both composite ({0}) and structured ({Named}) message templates.
        /// </summary>
        private static string FormatMessage(string message, object[]? args)
        {
            if (string.IsNullOrEmpty(message) || args == null || args.Length == 0)
            {
                return message ?? "";
            }

            try
            {
                return string.Format(message, args);
            }
            catch (FormatException)
            {
                int index = 0;
                return Regex.Replace(message, @"\{[^}]+\}", match =>
                {
                    if (index < args.Length)
                    {
                        return args[index++]?.ToString() ?? "";
                    }
                    return match.Value;
                });
            }
        }

        private void SaveLog(string level, string message, string? exception)
        {
            try
            {
                LogEntry log = new LogEntry
                {
                    Level = level,
                    Service = _serviceName,
                    Message = message,
                    Exception = exception ?? ""
                };

                _context.Logs.Add(log);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // If database logging fails, write to stderr rather than crashing the app
                Console.Error.WriteLine($"[DatabaseLogger] Failed to persist {level} log ('{message}'): {ex.Message}");
            }
        }
    }
}