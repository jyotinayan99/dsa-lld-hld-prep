namespace LoggingSystem;

public enum LogLevel { Debug, Info, Warn, Error }

public abstract class LogHandler
{
    protected readonly LogLevel _thresholdLevel;
    protected LogHandler? _nextHandler;

    private readonly List<ILogAppender> _appenders = new();

    protected LogHandler(LogLevel thresholdLevel)
    {
        _thresholdLevel = thresholdLevel;
    }

    public void SetNext(LogHandler nextHandler)
    {
        _nextHandler = nextHandler ?? throw new ArgumentNullException(nameof(nextHandler));
    }

    public void AddAppender(ILogAppender appender)
    {
        ArgumentNullException.ThrowIfNull(appender);
        _appenders.Add(appender);
    }

    public void Log(LogLevel level, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (_thresholdLevel == level)
            Handle(message);
        else
            _nextHandler?.Log(level, message);
    }

    protected abstract void Handle(string message);

    protected void Write(string message)
    {
        foreach (var appender in _appenders)
        {
            appender.Write(message);
        }
    }
}