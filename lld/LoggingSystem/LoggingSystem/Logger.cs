namespace LoggingSystem;

public class Logger(LogHandler chainHead)
{
      private readonly LogHandler _chainHead = chainHead;

      public void Log(LogLevel level, string message) => _chainHead.Log(level, message);
}