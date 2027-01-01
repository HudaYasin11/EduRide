using EduRideCode.BL.Logging;

namespace EduRideCode.Tests;

internal sealed class FakeLogger : IAppLogger
{
    public void Information(string message, params object[] args) { }
    public void Warning(string message, params object[] args) { }
    public void Error(string message, params object[] args) { }
    public void Error(Exception ex, string message, params object[] args) { }
    public void Debug(string message, params object[] args) { }
}
