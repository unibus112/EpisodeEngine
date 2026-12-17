namespace EpisodeEngine;

/// <summary>A Component that can be enabled or disabled.</summary>
public class Behaviour : Component
{
    bool _enabled = true;
    bool _enableCalled;

    public bool enabled
    {
        get => _enabled;
        set
        {
            if (_enabled == value) return;
            _enabled = value;
            if (gameObject is not null) UpdateEnabledState();
        }
    }

    /// <summary>True only if enabled, the GameObject is active in the hierarchy, and OnEnable has run.</summary>
    public bool isActiveAndEnabled => _enabled && _enableCalled && gameObject.activeInHierarchy;

    internal virtual bool CanRunInCurrentMode => true;
    internal virtual void EnsureAwake() { }
    internal virtual void OnEnabledInternal() { }
    internal virtual void OnDisabledInternal() { }
    internal virtual void InvokeOnDestroy() { }

    internal override void RefreshActivation()
    {
        if (gameObject.activeInHierarchy) EnsureAwake();
        UpdateEnabledState();
    }

    internal override void OnDestroyInternal()
    {
        if (_enableCalled)
        {
            _enableCalled = false;
            OnDisabledInternal();
        }
        InvokeOnDestroy();
    }

    void UpdateEnabledState()
    {
        bool shouldRun = _enabled && gameObject.activeInHierarchy && CanRunInCurrentMode;
        if (shouldRun && !_enableCalled)
        {
            _enableCalled = true;
            OnEnabledInternal();
        }
        else if (!shouldRun && _enableCalled)
        {
            _enableCalled = false;
            OnDisabledInternal();
        }
    }
}
