using System.Threading;

namespace EpisodeEngine;

/// <summary>Root of all engine types. Same role and name as UnityEngine.Object.</summary>
public abstract class Object
{
    static int s_nextId;
    readonly int _instanceId;

    protected Object() => _instanceId = Interlocked.Increment(ref s_nextId);

    public string name { get; set; } = string.Empty;

    internal bool IsDestroyed { get; set; }

    public int GetInstanceID() => _instanceId;

    /// <summary>Destroys the object at the end of the current frame (or after t seconds).</summary>
    public static void Destroy(Object obj, float t = 0f)
    {
        if (obj is null || obj.IsDestroyed) return;
        EpisodeRuntime.QueueDestroy(obj, t);
    }

    public static void DestroyImmediate(Object obj)
    {
        if (obj is null) return;
        EpisodeRuntime.DestroyNow(obj);
    }

    static bool Alive(Object? o) => o is not null && !o.IsDestroyed;

    public static implicit operator bool(Object? exists) => Alive(exists);

    // Unity semantics: a destroyed object compares equal to null.
    public static bool operator ==(Object? a, Object? b)
    {
        bool aAlive = Alive(a);
        bool bAlive = Alive(b);
        if (!aAlive || !bAlive) return !aAlive && !bAlive;
        return ReferenceEquals(a, b);
    }

    public static bool operator !=(Object? a, Object? b) => !(a == b);

    public override bool Equals(object? obj) => obj is Object other && this == other;

    public override int GetHashCode() => _instanceId;

    public override string ToString() => name;
}
