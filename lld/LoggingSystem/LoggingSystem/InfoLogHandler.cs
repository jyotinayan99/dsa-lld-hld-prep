namespace LoggingSystem;

public class InfoLogHandler : LogHandler
{
      public InfoLogHandler() : base(LogLevel.Info) { }

      protected override void Handle(string message) => Console.WriteLine($"[INFO] {message}");
}