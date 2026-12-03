namespace LoggingSystem;

public interface ILogAppender
{
      void Write(string message);
}

public class FileAppender : ILogAppender
{
      private readonly string _filePath;

      public FileAppender(string filePath)
      {
            _filePath = filePath;
      }

      public void Write(string message) => File.AppendAllText(_filePath, message + Environment.NewLine);
}

public class ConsoleAppender : ILogAppender
{
      public void Write(string message) => Console.WriteLine(message);
}