using System;

namespace EpisodeEngine;

/// <summary>
/// Base class for gameplay scripts (the MonoBehaviour equivalent).
/// Callbacks run only in Play mode / the shipped player.
/// </summary>
public class PlayBehaviour : Behaviour
{
    bool _awoken;
    bool _started;

    protected virtual void Awake() { }
    protected virtual void OnEnable() { }
    protected virtual void Start() { }
    protected virtual void Update() { }
    protected virtual void LateUpdate() { }
    protected virtual void OnDisable() { }
    protected virtual void OnDestroy() { }

    internal override bool CanRunInCurrentMode => EpisodeRuntime.IsPlaying;

    internal override void EnsureAwake()
    {
        if (_awoken || !EpisodeRuntime.IsPlaying) return;
        _awoken = true;
        Invoke(nameof(Awake), Awake);
    }

    internal override void OnEnabledInternal() => Invoke(nameof(OnEnable), OnEnable);

    internal override void OnDisabledInternal() => Invoke(nameof(OnDisable), OnDisable);

    internal override void InvokeOnDestroy()
    {
        if (_awoken) Invoke(nameof(OnDestroy), OnDestroy);
    }

    internal void RunStart()
    {
        if (_started) return;
        _started = true;
        Invoke(nameof(Start), Start);
    }

    internal void RunUpdate() => Invoke(nameof(Update), Update);

    internal void RunLateUpdate() => Invoke(nameof(LateUpdate), LateUpdate);

    void Invoke(string callback, Action action)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            Debug.LogError($"{GetType().Name}.{callback} threw: {e}");
        }
    }
}
