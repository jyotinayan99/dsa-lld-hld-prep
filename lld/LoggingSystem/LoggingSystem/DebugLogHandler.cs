namespace LoggingSystem;

public class DebugLogHandler : LogHandler
{
      public DebugLogHandler() : base(LogLevel.Debug) { }

      protected override void Handle(string message) => Console.WriteLine($"[DEBUG] {message}");
}