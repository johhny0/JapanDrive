using System.Text;

namespace JapanDrive.Core.Logging;

public static class JdLogFormatter
{
    public static string Format(
        string category,
        string message,
        IReadOnlyDictionary<string, object?>? fields = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentNullException.ThrowIfNull(message);

        StringBuilder builder = new();
        builder.Append('[').Append(category).Append("] ").Append(message);

        if (fields is { Count: > 0 })
        {
            builder.Append(" |");

            foreach (KeyValuePair<string, object?> field in fields)
            {
                builder.Append(' ').Append(field.Key).Append('=');
                builder.Append(field.Value?.ToString() ?? "null");
            }
        }

        return builder.ToString();
    }
}
