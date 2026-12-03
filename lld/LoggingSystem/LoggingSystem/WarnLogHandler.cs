namespace LoggingSystem;

public class WarnLogHandler : LogHandler
{
      public WarnLogHandler() : base(LogLevel.Warn) { }

      protected override void Handle(string message) => Console.WriteLine($"[WARN] {message}");
}