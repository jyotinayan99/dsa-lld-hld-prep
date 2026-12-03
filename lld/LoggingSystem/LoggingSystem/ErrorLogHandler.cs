namespace LoggingSystem;

public class ErrorLogHandler : LogHandler
{
      public ErrorLogHandler() : base(LogLevel.Error) { }

      protected override void Handle(string message) => Console.WriteLine($"[ERROR] {message}");
}