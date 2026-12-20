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
        static readonly Assembly s_engine = typeof(ScriptHost).Assembly;
        readonly AssemblyDependencyResolver _resolver;

        public ScriptLoadContext(string mainAssemblyPath) : base("EpisodeScripts", isCollectible: true)
            => _resolver = new AssemblyDependencyResolver(mainAssemblyPath);

        protected override Assembly? Load(AssemblyName name)
        {
            // hostfxr loads EpisodeEngine.Core into its own isolated context, not the default one.
            // Hand that exact instance to scripts so MonoBehaviour and friends are the same types.
            if (name.Name == s_engine.GetName().Name) return s_engine;
            var path = _resolver.ResolveAssemblyToPath(name);
            return path is null ? null : LoadFromAssemblyPath(path);
        }
    }

    static ScriptLoadContext? s_context;
    static Assembly? s_scripts;

    /// <param name="nativeApi">Pointer to the host's episode::NativeApi function table (may be null).</param>
    [UnmanagedCallersOnly]
    public static unsafe int Initialize(IntPtr nativeApi)
    {
        try
        {
            if (nativeApi != IntPtr.Zero) NativeBridge.Attach(*(NativeApi*)nativeApi);
            return 0;
        }
        catch (Exception e)
        {
            Debug.LogError($"Initialize failed: {e}");
            return -1;
        }
    }

    [UnmanagedCallersOnly]
    public static int LoadScripts(IntPtr pathUtf16)
    {
        try
        {
            var path = Marshal.PtrToStringUni(pathUtf16);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Debug.LogError("LoadScripts: file not found: " + path);
                return 1;
            }

            EpisodeRuntime.EndPlay();
            UnloadScripts();

            var context = new ScriptLoadContext(Path.GetFullPath(path));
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
            if (string.IsNullOrEmpty(typeName) || s_scripts is null)
            {
                Debug.LogError("SpawnScript: no type name or no scripts loaded.");
                return -1;
            }

            var type = s_scripts.GetType(typeName, throwOnError: true)!;
            if (!typeof(MonoBehaviour).IsAssignableFrom(type) || type.IsAbstract)
            {
                Debug.LogError($"SpawnScript: {typeName} is not a concrete MonoBehaviour.");
                return -2;
            }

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

    /// <summary>
    /// Loads a host module (for example EpisodeEngine.Editor) into the same load context as EpisodeEngine.Core and
    /// calls its static Connect(nint nativeApi, nint moduleApi). The module only depends on Core, never the reverse.
    /// </summary>
    [UnmanagedCallersOnly]
    public static int LoadHostModule(IntPtr assemblyPathUtf16, IntPtr typeNameUtf16, IntPtr nativeApi, IntPtr moduleApi)
    {
        try
        {
            var path = Marshal.PtrToStringUni(assemblyPathUtf16);
            var typeName = Marshal.PtrToStringUni(typeNameUtf16);
            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(typeName) || !File.Exists(path) || moduleApi == IntPtr.Zero)
            {
                Debug.LogError("LoadHostModule: invalid arguments or file not found: " + path);
                return -1;
            }

            var context = AssemblyLoadContext.GetLoadContext(typeof(ScriptHost).Assembly)
                ?? throw new InvalidOperationException("The EpisodeEngine.Core load context is unavailable.");
            var assembly = context.LoadFromAssemblyPath(Path.GetFullPath(path));
            var type = assembly.GetType(typeName, throwOnError: true)!;
            var connect = type.GetMethod("Connect", BindingFlags.Public | BindingFlags.Static, null,
                new[] { typeof(nint), typeof(nint) }, null)
                ?? throw new MissingMethodException(typeName, "Connect");
            connect.CreateDelegate<Action<nint, nint>>()(nativeApi, moduleApi);
            return 0;
        }
        catch (Exception e)
        {
            Debug.LogError($"LoadHostModule failed: {e}");
            return -2;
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
