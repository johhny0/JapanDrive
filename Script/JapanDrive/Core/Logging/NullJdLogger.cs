namespace JapanDrive.Core.Logging;

public sealed class NullJdLogger : IJdLogger
{
    public static NullJdLogger Instance { get; } = new();

    private NullJdLogger()
    {
    }

    public void Write(
        JdLogLevel level,
        string category,
        string message,
        IReadOnlyDictionary<string, object?>? fields = null)
    {
    }
}
