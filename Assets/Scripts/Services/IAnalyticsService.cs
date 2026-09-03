public interface IAnalyticsService
{
    void LogEvent(string eventName);
    void LogEvent(string eventName, string paramName, string paramValue);
    void LogEvent(string eventName, string paramName, long paramValue);
}