using System;
using System.Collections.Generic;
using System.Reflection;

namespace EpisodeEngine;

/// <summary>
/// Unity-compatible script base class. Awake, OnEnable, Start, Update, LateUpdate, OnDisable and OnDestroy
/// are found by name (any visibility, no parameters), so scripts do not need an override modifier.
/// </summary>
public class MonoBehaviour : Behaviour
{
    sealed class Callbacks
    {
        public MethodInfo? Awake, OnEnable, Start, Update, LateUpdate, OnDisable, OnDestroy;
    }

    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    static readonly Dictionary<Type, Callbacks> s_cache = new();

    bool _awoken;
    bool _started;
    Callbacks? _callbacks;

    Callbacks Map => _callbacks ??= Resolve(GetType());

    static Callbacks Resolve(Type type)
    {
        lock (s_cache)
        {
            if (s_cache.TryGetValue(type, out var cached)) return cached;
            var map = new Callbacks
            {
                Awake = Find(type, "Awake"),
                OnEnable = Find(type, "OnEnable"),
                Start = Find(type, "Start"),
                Update = Find(type, "Update"),
                LateUpdate = Find(type, "LateUpdate"),
                OnDisable = Find(type, "OnDisable"),
                OnDestroy = Find(type, "OnDestroy"),
            };
            s_cache[type] = map;
            return map;
        }
    }

    // The closest declaration in the class hierarchy wins, like Unity's message lookup.
    static MethodInfo? Find(Type type, string name)
    {
        for (var t = type; t is not null && t != typeof(MonoBehaviour); t = t.BaseType)
        {
            var method = t.GetMethod(name, Flags, null, Type.EmptyTypes, null);
            if (method is null || method.IsAbstract) continue;
            if (method.ReturnType == typeof(void)) return method;
            Debug.LogError($"{type.Name}.{name} must return void (coroutine callbacks are not supported yet).");
            return null;
        }
        return null;
    }

    internal override bool CanRunInCurrentMode => EpisodeRuntime.IsPlaying;

    internal override void EnsureAwake()
    {
        if (_awoken || !EpisodeRuntime.IsPlaying) return;
        _awoken = true;
        Call("Awake", Map.Awake);
    }

    internal override void OnEnabledInternal() => Call("OnEnable", Map.OnEnable);

    internal override void OnDisabledInternal() => Call("OnDisable", Map.OnDisable);

    internal override void InvokeOnDestroy()
    {
        if (_awoken) Call("OnDestroy", Map.OnDestroy);
    }

    internal void RunStart()
    {
        if (_started) return;
        _started = true;
        Call("Start", Map.Start);
    }

    internal void RunUpdate() => Call("Update", Map.Update);

    internal void RunLateUpdate() => Call("LateUpdate", Map.LateUpdate);

    void Call(string callback, MethodInfo? method)
    {
        if (method is null) return;
        try
        {
            method.Invoke(this, null);
        }
        catch (TargetInvocationException e)
        {
            Debug.LogError($"{GetType().Name}.{callback} threw: {e.InnerException ?? e}");
        }
        catch (Exception e)
        {
            Debug.LogError($"{GetType().Name}.{callback} failed: {e}");
        }
    }
}
