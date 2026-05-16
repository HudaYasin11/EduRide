namespace EduRideCode.BL.Logging
{
    public interface IAppLogger
    {
        void Information(string message, params object[] args);
        void Warning(string message, params object[] args);
        void Error(string message, params object[] args);
        void Error(Exception ex, string message, params object[] args);
        void Debug(string message, params object[] args);
    }
}
