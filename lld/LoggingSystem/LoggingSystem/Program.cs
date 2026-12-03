using LoggingSystem;

var debugHandler = new DebugLogHandler();
var infoHandler = new InfoLogHandler();
var warnHandler = new WarnLogHandler();
var errorHandler = new ErrorLogHandler();

debugHandler.SetNext(infoHandler);
infoHandler.SetNext(warnHandler);
warnHandler.SetNext(errorHandler);

var consoleAppender = new ConsoleAppender();
var fileAppender = new FileAppender("application.log");

debugHandler.AddAppender(consoleAppender);
infoHandler.AddAppender(consoleAppender);
warnHandler.AddAppender(consoleAppender);
warnHandler.AddAppender(fileAppender);
errorHandler.AddAppender(consoleAppender);
errorHandler.AddAppender(fileAppender);

var logger = new Logger(debugHandler);
logger.Log(LogLevel.Debug, "Initializing application");
logger.Log(LogLevel.Info, "Application started successfully");
logger.Log(LogLevel.Warn, "Database connection is slow");
logger.Log(LogLevel.Error, "Database connection failed");