namespace JapanDrive.Core.Logging;

/// <summary>
/// Static facade for gameplay code. The sink is swapped once during bootstrap so
/// callers never depend on UnrealSharp or on a concrete logger.
/// </summary>
public static class JdLog
{
    private static IJdLogger _logger = NullJdLogger.Instance;

    public static void SetLogger(IJdLogger? logger) => _logger = logger ?? NullJdLogger.Instance;

    public static void Verbose(string category, string message, params (string Key, object? Value)[] fields)
        => Write(JdLogLevel.Verbose, category, message, fields);

    public static void Info(string category, string message, params (string Key, object? Value)[] fields)
        => Write(JdLogLevel.Information, category, message, fields);

    public static void Warning(string category, string message, params (string Key, object? Value)[] fields)
        => Write(JdLogLevel.Warning, category, message, fields);

    public static void Error(string category, string message, params (string Key, object? Value)[] fields)
        => Write(JdLogLevel.Error, category, message, fields);

    public static void Fatal(string category, string message, params (string Key, object? Value)[] fields)
        => Write(JdLogLevel.Fatal, category, message, fields);

    private static void Write(
        JdLogLevel level,
        string category,
        string message,
        (string Key, object? Value)[] fields)
    {
        Dictionary<string, object?>? values = null;

        if (fields.Length > 0)
        {
            values = new Dictionary<string, object?>(fields.Length);

            foreach ((string key, object? value) in fields)
            {
                values[key] = value;
            }
        }

        _logger.Write(level, category, message, values);
    }
}
