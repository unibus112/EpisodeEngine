using System.Diagnostics.CodeAnalysis;

namespace EpisodeEngine;

public abstract class Component : Object
{
    public GameObject gameObject { get; internal set; } = null!;

    public Transform transform => gameObject.transform;

    public T? GetComponent<T>() where T : class => gameObject.GetComponent<T>();

    public bool TryGetComponent<T>([NotNullWhen(true)] out T? component) where T : class
        => gameObject.TryGetComponent(out component);

    public T? GetComponentInChildren<T>(bool includeInactive = false) where T : class
        => gameObject.GetComponentInChildren<T>(includeInactive);

    internal virtual void RefreshActivation() { }

    internal virtual void OnDestroyInternal() { }
}
