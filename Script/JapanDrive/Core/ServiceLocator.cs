using System.Collections.Concurrent;

namespace JapanDrive.Core;

/// <summary>
/// A small service registry. Keep it boring: one instance per contract, explicit
/// registration, and no reflection-based discovery.
/// </summary>
public interface IServiceLocator
{
    void Register<T>(T service, bool replaceExisting = false) where T : class;

    bool TryGet<T>(out T service) where T : class;

    T GetRequired<T>() where T : class;

    bool Unregister<T>() where T : class;

    void Clear();
}

public sealed class ServiceLocator : IServiceLocator
{
    public static ServiceLocator Global { get; } = new();

    private readonly ConcurrentDictionary<Type, object> _services = new();

    public void Register<T>(T service, bool replaceExisting = false) where T : class
    {
        ArgumentNullException.ThrowIfNull(service);

        if (replaceExisting)
        {
            _services[typeof(T)] = service;
            return;
        }

        if (!_services.TryAdd(typeof(T), service))
        {
            throw new InvalidOperationException($"Service '{typeof(T).FullName}' is already registered.");
        }
    }

    public bool TryGet<T>(out T service) where T : class
    {
        if (_services.TryGetValue(typeof(T), out object? value) && value is T typed)
        {
            service = typed;
            return true;
        }

        service = null!;
        return false;
    }

    public T GetRequired<T>() where T : class
    {
        if (TryGet<T>(out T service))
        {
            return service;
        }

        throw new InvalidOperationException($"Service '{typeof(T).FullName}' is not registered.");
    }

    public bool Unregister<T>() where T : class => _services.TryRemove(typeof(T), out _);

    public void Clear() => _services.Clear();
}
