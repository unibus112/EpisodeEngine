using System.Collections.Generic;

namespace EpisodeEngine;

/// <summary>Managed play-loop: lifecycle dispatch, deferred destruction.</summary>
public static class EpisodeRuntime
{
    sealed class PendingDestroy
    {
        public Object Target = null!;
        public float Remaining;
    }

    static readonly List<GameObject> s_objects = new();
    static readonly List<PendingDestroy> s_pending = new();

    public static bool IsPlaying { get; private set; }

    internal static void Register(GameObject go) => s_objects.Add(go);

    /// <summary>Snapshot of every live GameObject, including inactive ones. Used by editor tooling.</summary>
    public static GameObject[] GetSceneObjects() => s_objects.FindAll(static go => !go.IsDestroyed).ToArray();

    public static void BeginPlay()
    {
        if (IsPlaying) return;
        IsPlaying = true;
        Time.Reset();
        foreach (var go in s_objects.ToArray())
            if (!go.IsDestroyed) go.RefreshActivationRecursive();
    }

    public static void Tick(float deltaTime)
    {
        if (!IsPlaying) return;
        Time.Advance(deltaTime);

        foreach (var go in s_objects.ToArray())
        {
            if (go.IsDestroyed || !go.activeInHierarchy) continue;
            foreach (var pb in go.GetPlayBehaviours())
            {
                if (pb.IsDestroyed || !pb.isActiveAndEnabled) continue;
                pb.RunStart();
                if (!pb.IsDestroyed && pb.isActiveAndEnabled) pb.RunUpdate();
            }
        }

        foreach (var go in s_objects.ToArray())
        {
            if (go.IsDestroyed || !go.activeInHierarchy) continue;
            foreach (var pb in go.GetPlayBehaviours())
                if (!pb.IsDestroyed && pb.isActiveAndEnabled) pb.RunLateUpdate();
        }

        FlushDestroys(deltaTime);
    }

    /// <summary>Stops play: runs OnDisable/OnDestroy and removes every runtime object.</summary>
    public static void EndPlay()
    {
        foreach (var go in s_objects.ToArray()) DestroyNow(go);
        s_pending.Clear();
        s_objects.Clear();
        IsPlaying = false;
    }

    internal static void QueueDestroy(Object obj, float delay)
        => s_pending.Add(new PendingDestroy { Target = obj, Remaining = delay });

    internal static void DestroyNow(Object obj)
    {
        if (obj.IsDestroyed) return;
        switch (obj)
        {
            case GameObject go:
                DestroyGameObject(go);
                break;
            case Transform:
                Debug.LogError("Can't destroy a Transform. Destroy the GameObject instead.");
                break;
            case Component c:
                c.gameObject.DetachAndDestroy(c);
                break;
        }
    }

    static void DestroyGameObject(GameObject go)
    {
        foreach (var child in go.transform.ChildrenSnapshot()) DestroyNow(child.gameObject);
        foreach (var c in go.ComponentsSnapshot())
            if (c is not Transform) go.DetachAndDestroy(c);
        go.transform.parent = null;
        go.transform.ReleaseNative();
        go.transform.IsDestroyed = true;
        go.IsDestroyed = true;
        s_objects.Remove(go);
    }

    static void FlushDestroys(float dt)
    {
        for (int i = s_pending.Count - 1; i >= 0; i--)
        {
            if (i >= s_pending.Count) continue;
            var p = s_pending[i];
            p.Remaining -= dt;
            if (p.Remaining > 0f) continue;
            s_pending.RemoveAt(i);
            DestroyNow(p.Target);
        }
    }
}
