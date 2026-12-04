using JapanDrive.Core;
using JapanDrive.Core.Logging;
using JapanDrive.Runtime;

namespace JapanDrive;

/// <summary>
/// Idempotent process bootstrap, owned by UJapanDriveGameInstanceSubsystem.
/// </summary>
public static class JapanDriveBootstrap
{
    private static readonly object Gate = new();
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        lock (Gate)
        {
            if (_initialized)
            {
                return;
            }

            UnrealJdLogger logger = new();
            JdLog.SetLogger(logger);
            JdServices.Global.Register<IJdLogger>(logger, replaceExisting: true);

            JdLog.Info("Bootstrap", "JapanDrive C# services initialised", ("version", "0.1.0"));
            _initialized = true;
        }
    }
}
