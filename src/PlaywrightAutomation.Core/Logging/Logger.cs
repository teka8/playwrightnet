using Serilog;
using Serilog.Events;

namespace PlaywrightAutomation.Core.Logging;

/// <summary>
/// Centralized logging utility using Serilog.
/// Provides structured logging with console and file output.
/// </summary>
public static class Logger
{
    private static readonly Lazy<ILogger> _logger = new(CreateLogger);
    private static string _currentTestName = string.Empty;

    /// <summary>
    /// Gets the Serilog logger instance.
    /// </summary>
    public static ILogger Log => _logger.Value;

    /// <summary>
    /// Sets the current test name for log enrichment.
    /// </summary>
    /// <param name="testName">The name of the current test.</param>
    public static void SetTestContext(string testName)
    {
        _currentTestName = testName;
    }

    /// <summary>
    /// Clears the current test context.
    /// </summary>
    public static void ClearTestContext()
    {
        _currentTestName = string.Empty;
    }

    /// <summary>
    /// Logs a debug message.
    /// </summary>
    public static void Debug(string message, params object[] args)
        => Log.Debug(EnrichMessage(message), args);

    /// <summary>
    /// Logs an information message.
    /// </summary>
    public static void Info(string message, params object[] args)
        => Log.Information(EnrichMessage(message), args);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    public static void Warn(string message, params object[] args)
        => Log.Warning(EnrichMessage(message), args);

    /// <summary>
    /// Logs an error message.
    /// </summary>
    public static void Error(string message, params object[] args)
        => Log.Error(EnrichMessage(message), args);

    /// <summary>
    /// Logs an error message with exception.
    /// </summary>
    public static void Error(Exception ex, string message, params object[] args)
        => Log.Error(ex, EnrichMessage(message), args);

    /// <summary>
    /// Logs a step in a test for better traceability.
    /// </summary>
    /// <param name="stepNumber">The step number.</param>
    /// <param name="description">The step description.</param>
    public static void Step(int stepNumber, string description)
        => Info("Step {StepNumber}: {Description}", stepNumber, description);

    private static ILogger CreateLogger()
    {
        var logsDirectory = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, 
            "logs");
        
        Directory.CreateDirectory(logsDirectory);

        var logFilePath = Path.Combine(
            logsDirectory, 
            $"test-{DateTime.Now:yyyy-MM-dd}.log");

        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithThreadId()
            .Enrich.WithMachineName()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                logFilePath,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{ThreadId}] {Message:lj}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true)
            .CreateLogger();
    }

    private static string EnrichMessage(string message)
    {
        if (!string.IsNullOrEmpty(_currentTestName))
        {
            return $"[{_currentTestName}] {message}";
        }
        return message;
    }
}
