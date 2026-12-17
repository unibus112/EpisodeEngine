using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

namespace EpisodeEngine;

/// <summary>
/// Entry points called from the native C++ host through hostfxr (UnmanagedCallersOnly).
/// Return 0 on success, non-zero on failure. Exceptions never cross the native boundary.
/// </summary>
public static class ScriptHost
{
    sealed class ScriptLoadContext : AssemblyLoadContext
    {
        readonly AssemblyDependencyResolver _resolver;

        public ScriptLoadContext(string mainAssemblyPath) : base("EpisodeScripts", isCollectible: true)
            => _resolver = new AssemblyDependencyResolver(mainAssemblyPath);

        protected override Assembly? Load(AssemblyName name)
        {
            // Share the engine assembly with the default context so types match.
            if (name.Name == "EpisodeEngine.Core") return null;
            var path = _resolver.ResolveAssemblyToPath(name);
            return path is null ? null : LoadFromAssemblyPath(path);
        }
    }

    static ScriptLoadContext? s_context;
    static Assembly? s_scripts;

    [UnmanagedCallersOnly]
    public static int Initialize() => 0;

    [UnmanagedCallersOnly]
    public static int LoadScripts(IntPtr pathUtf16)
    {
        try
        {
            var path = Marshal.PtrToStringUni(pathUtf16);
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return 1;

            EpisodeRuntime.EndPlay();
            UnloadScripts();

            var context = new ScriptLoadContext(path);
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            s_scripts = context.LoadFromStream(stream);
            s_context = context;
            return 0;
        }
        catch (Exception e)
        {
            Debug.LogError($"LoadScripts failed: {e}");
            return -1;
        }
    }

    [UnmanagedCallersOnly]
    public static int SpawnScript(IntPtr typeNameUtf16)
    {
        try
        {
            var typeName = Marshal.PtrToStringUni(typeNameUtf16);
            if (string.IsNullOrEmpty(typeName) || s_scripts is null) return -1;

            var type = s_scripts.GetType(typeName, throwOnError: false);
            if (type is null || !typeof(PlayBehaviour).IsAssignableFrom(type) || type.IsAbstract) return -2;

            var go = new GameObject(type.Name);
            go.AddComponent(type);
            return go.GetInstanceID();
        }
        catch (Exception e)
        {
            Debug.LogError($"SpawnScript failed: {e}");
            return -3;
        }
    }

    [UnmanagedCallersOnly]
    public static void BeginPlay()
    {
        try { EpisodeRuntime.BeginPlay(); }
        catch (Exception e) { Debug.LogError($"BeginPlay failed: {e}"); }
    }

    [UnmanagedCallersOnly]
    public static void Tick(float deltaTime)
    {
        try { EpisodeRuntime.Tick(deltaTime); }
        catch (Exception e) { Debug.LogError($"Tick failed: {e}"); }
    }

    [UnmanagedCallersOnly]
    public static void EndPlay()
    {
        try { EpisodeRuntime.EndPlay(); }
        catch (Exception e) { Debug.LogError($"EndPlay failed: {e}"); }
    }

    [UnmanagedCallersOnly]
    public static void Shutdown()
    {
        try
        {
            EpisodeRuntime.EndPlay();
            UnloadScripts();
        }
        catch (Exception e)
        {
            Debug.LogError($"Shutdown failed: {e}");
        }
    }

    static void UnloadScripts()
    {
        s_scripts = null;
        s_context?.Unload();
        s_context = null;
    }
}
