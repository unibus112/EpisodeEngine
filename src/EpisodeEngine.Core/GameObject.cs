using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace EpisodeEngine;

public sealed class GameObject : Object
{
    readonly List<Component> _components = new();
    bool _activeSelf = true;

    public Transform transform { get; }

    public GameObject() : this("GameObject") { }

    public GameObject(string name)
    {
        this.name = name;
        transform = new Transform();
        Attach(transform);
        EpisodeRuntime.Register(this);
    }

    public bool activeSelf => _activeSelf;

    public bool activeInHierarchy
    {
        get
        {
            if (IsDestroyed || !_activeSelf) return false;
            var parent = transform.parent;
            return parent is null || parent.gameObject.activeInHierarchy;
        }
    }

    public void SetActive(bool value)
    {
        if (_activeSelf == value) return;
        _activeSelf = value;
        RefreshActivationRecursive();
    }

    public T AddComponent<T>() where T : Component, new() => (T)AddComponent(typeof(T));

    public Component AddComponent(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));
        if (!typeof(Component).IsAssignableFrom(type) || type.IsAbstract)
            throw new ArgumentException("Type must be a concrete Component.", nameof(type));
        if (typeof(Transform).IsAssignableFrom(type))
            throw new InvalidOperationException("A GameObject always has exactly one Transform.");

        var component = (Component)(Activator.CreateInstance(type, true)
            ?? throw new InvalidOperationException("Could not create " + type.Name));
        Attach(component);
        component.RefreshActivation();
        return component;
    }

    public T? GetComponent<T>() where T : class
    {
        foreach (var c in _components)
            if (!c.IsDestroyed && c is T match) return match;
        return null;
    }

    public T[] GetComponents<T>() where T : class
    {
        var result = new List<T>();
        foreach (var c in _components)
            if (!c.IsDestroyed && c is T match) result.Add(match);
        return result.ToArray();
    }

    public bool TryGetComponent<T>([NotNullWhen(true)] out T? component) where T : class
    {
        component = GetComponent<T>();
        return component is not null;
    }

    public T? GetComponentInChildren<T>(bool includeInactive = false) where T : class
    {
        if (includeInactive || activeInHierarchy)
        {
            var self = GetComponent<T>();
            if (self is not null) return self;
        }
        foreach (var child in transform.ChildrenSnapshot())
        {
            var found = child.gameObject.GetComponentInChildren<T>(includeInactive);
            if (found is not null) return found;
        }
        return null;
    }

    void Attach(Component component)
    {
        component.gameObject = this;
        _components.Add(component);
    }

    internal Component[] ComponentsSnapshot() => _components.ToArray();

    internal List<PlayBehaviour> GetPlayBehaviours()
    {
        var result = new List<PlayBehaviour>();
        foreach (var c in _components)
            if (c is PlayBehaviour pb) result.Add(pb);
        return result;
    }

    internal void DetachAndDestroy(Component component)
    {
        _components.Remove(component);
        component.OnDestroyInternal();
        component.IsDestroyed = true;
    }

    internal void RefreshActivationRecursive()
    {
        foreach (var c in _components.ToArray()) c.RefreshActivation();
        foreach (var child in transform.ChildrenSnapshot()) child.gameObject.RefreshActivationRecursive();
    }
}
