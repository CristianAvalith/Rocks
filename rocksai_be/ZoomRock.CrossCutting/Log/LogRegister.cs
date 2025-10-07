using Microsoft.Extensions.Logging;
namespace ZoomRock.CrossCutting.Log;

public class LogRegister : ILogRegister
{
    private readonly ILogger<LogRegister> _logger;
    private readonly bool _availableLogs;

    public LogRegister(ILogger<LogRegister> logger)
    {
        _logger = logger;
        _availableLogs = true;
    }

    #region INFOMATION 
    public void LogInformation(string className, string method)
    {
        if (_availableLogs)
        {
            _logger.LogInformation("log: {ClassName} {Method}", className, method);
        }
    }

    public void LogInformation(string className)
    {
        if (_availableLogs)
        {
            _logger.LogInformation("log: {ClassName}", className);
        }
    }

    #endregion

    #region WARNING

    public void LogWarning(string className, string method)
    {
        if (_availableLogs)
        {
            _logger.LogWarning("log: {ClassName} {Method}", className, method);
        }
    }

    public void LogWarning(string className)
    {
        if (_availableLogs)
        {
            _logger.LogWarning("log: {ClassName}", className);
        }
    }
    #endregion

    #region ERROR
    public void LogError(Exception exception, string className, string method)
    {
        if (_availableLogs)
        {
            _logger.LogError(exception, "log: {ClassName} {Method}", className, method);
        }
    }

    public void LogError(Exception exception, string className)
    {
        if (_availableLogs)
        {
            _logger.LogError(exception, "log: {ClassName}", className);
        }
    }
    #endregion
}
