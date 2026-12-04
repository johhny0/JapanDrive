namespace JapanDrive.Core;

/// <summary>Process-wide access point for the small set of shared services.</summary>
public static class JdServices
{
    public static IServiceLocator Global => ServiceLocator.Global;

    public static T Require<T>() where T : class => Global.GetRequired<T>();
}
