using System.Runtime.InteropServices;

namespace EpisodeEngine;

/// <summary>Function table injected by the C++ host. Field order must match episode::NativeApi.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct NativeApi
{
    public delegate* unmanaged<int> createTransform;
    public delegate* unmanaged<int, void> destroyTransform;
    public delegate* unmanaged<int, Vector3*, void> setPosition;
    public delegate* unmanaged<int, Vector3*, void> getPosition;
    public delegate* unmanaged<int, Vector3*, void> setEuler;
    public delegate* unmanaged<int, Vector3*, void> getEuler;
    public delegate* unmanaged<int, Vector3*, void> setScale;
    public delegate* unmanaged<int, Vector3*, void> getScale;
}

/// <summary>Managed side of the native scene. Without a host (unit tests) Transform keeps its data in managed fields.</summary>
internal static unsafe class NativeBridge
{
    static NativeApi s_api;
    static bool s_attached;

    internal static bool IsAttached => s_attached;

    internal static void Attach(NativeApi api)
    {
        s_api = api;
        s_attached = true;
    }

    internal static int CreateTransform() => s_attached ? s_api.createTransform() : 0;

    internal static void DestroyTransform(int handle)
    {
        if (s_attached && handle != 0) s_api.destroyTransform(handle);
    }

    internal static Vector3 GetPosition(int handle) { Vector3 v = default; s_api.getPosition(handle, &v); return v; }
    internal static Vector3 GetEuler(int handle) { Vector3 v = default; s_api.getEuler(handle, &v); return v; }
    internal static Vector3 GetScale(int handle) { Vector3 v = default; s_api.getScale(handle, &v); return v; }

    internal static void SetPosition(int handle, Vector3 v) => s_api.setPosition(handle, &v);
    internal static void SetEuler(int handle, Vector3 v) => s_api.setEuler(handle, &v);
    internal static void SetScale(int handle, Vector3 v) => s_api.setScale(handle, &v);
}
