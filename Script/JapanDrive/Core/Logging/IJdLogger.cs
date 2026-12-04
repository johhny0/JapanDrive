namespace JapanDrive.Core.Logging;

/// <summary>
/// The engine-independent logging contract. The gameplay assembly supplies an
/// UnrealSharp implementation; tests can use a simple in-memory implementation.
/// </summary>
public interface IJdLogger
{
    void Write(
        JdLogLevel level,
        string category,
        string message,
        IReadOnlyDictionary<string, object?>? fields = null);
}
