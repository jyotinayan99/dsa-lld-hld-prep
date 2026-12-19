namespace LoggingSystem;

public class WarnLogHandler : LogHandler
{
      public WarnLogHandler() : base(LogLevel.Warn) { }

      protected override void Handle(string message) => Write($"[WARN] {message}");
}