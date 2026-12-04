using JapanDrive.Core.Logging;
using UnrealSharp.Log;

namespace JapanDrive.Runtime;

/// <summary>
/// Bridges the engine-independent log contract to Unreal's log system. Every
/// message keeps a stable category and a structured field suffix.
/// </summary>
public sealed class UnrealJdLogger : IJdLogger
{
    private const string LogCategory = "JapanDrive";

    public void Write(
        JdLogLevel level,
        string category,
        string message,
        IReadOnlyDictionary<string, object?>? fields = null)
    {
        string formatted = JdLogFormatter.Format(category, message, fields);

        ELogVerbosity verbosity = level switch
        {
            JdLogLevel.Verbose => ELogVerbosity.Verbose,
            JdLogLevel.Information => ELogVerbosity.Display,
            JdLogLevel.Warning => ELogVerbosity.Warning,
            JdLogLevel.Error => ELogVerbosity.Error,
            JdLogLevel.Fatal => ELogVerbosity.Fatal,
            _ => ELogVerbosity.Display
        };

        UnrealLogger.Log(LogCategory, formatted, verbosity);
    }
}
