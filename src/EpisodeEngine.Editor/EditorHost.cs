using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

namespace EpisodeEngine.Editor;

/// <summary>Native entry point of the editor. Called by EpisodeEngine.ScriptHost.LoadHostModule.</summary>
public static unsafe class EditorHost
{
    // Must match episode::EditorModuleApi in apps/sandbox/EditorImgui.hpp.
    [StructLayout(LayoutKind.Sequential)]
    struct ModuleApi
    {
        public delegate* unmanaged<nint, int> LoadScripts;
        public delegate* unmanaged<void> Draw;
        public delegate* unmanaged<void> Shutdown;
    }

    sealed class EditorScriptsContext : AssemblyLoadContext
    {
        readonly AssemblyDependencyResolver _resolver;

        public EditorScriptsContext(string path) : base("EpisodeEditorScripts", isCollectible: true)
            => _resolver = new AssemblyDependencyResolver(path);

        protected override Assembly? Load(AssemblyName name)
        {
            var editor = typeof(EditorHost).Assembly;
            var core = typeof(EpisodeRuntime).Assembly;
            if (name.Name == editor.GetName().Name) return editor;
            if (name.Name == core.GetName().Name) return core;
            var dependency = _resolver.ResolveAssemblyToPath(name);
            return dependency is null ? null : LoadFromAssemblyPath(dependency);
        }
    }

    static EditorMenu? s_menu;
    static EditorScriptsContext? s_context;

    public static void Connect(nint nativeApi, nint moduleApi)
    {
        if (nativeApi == 0 || moduleApi == 0)
            throw new ArgumentException("Both editor function tables are required.");

        s_menu = CreateMenu();
        EditorGUI.Backend = new NativeImGui(*(ImGuiApi*)nativeApi);
        EditorWindow.GetWindow<HierarchyWindow>();
        EditorWindow.GetWindow<InspectorWindow>();
        *(ModuleApi*)moduleApi = new ModuleApi
        {
            LoadScripts = &NativeLoadScripts,
            Draw = &NativeDraw,
            Shutdown = &NativeShutdown,
        };
    }

    static EditorMenu CreateMenu()
    {
        var menu = new EditorMenu();
        menu.Register(typeof(EditorHost).Assembly);
        return menu;
    }

    [UnmanagedCallersOnly]
    static int NativeLoadScripts(nint pathUtf16)
    {
        EditorScriptsContext? candidate = null;
        try
        {
            string path = Path.GetFullPath(Marshal.PtrToStringUni(pathUtf16)
                ?? throw new ArgumentException("Editor script path is required."));
            var menu = CreateMenu();
            candidate = new EditorScriptsContext(path);
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            menu.Register(candidate.LoadFromStream(stream));

            if (s_context is { } previous)
            {
                EditorWindow.RemoveWindows(t => AssemblyLoadContext.GetLoadContext(t.Assembly) == previous);
                s_menu = null;
                previous.Unload();
            }
            s_context = candidate;
            s_menu = menu;
            return 0;
        }
        catch (Exception ex)
        {
            candidate?.Unload();
            Debug.LogError($"Editor scripts failed to load: {ex}");
            return -1;
        }
    }

    [UnmanagedCallersOnly]
    static void NativeDraw()
    {
        EditorWindow.Invoke(() =>
        {
            var gui = EditorGUI.Backend;
            s_menu?.Draw(gui);
            EditorWindow.DrawAll(gui);
        });
    }

    [UnmanagedCallersOnly]
    static void NativeShutdown()
    {
        EditorWindow.Invoke(() =>
        {
            EditorWindow.RemoveWindows(_ => true);
            s_menu = null;
            s_context?.Unload();
            s_context = null;
            Selection.ActiveGameObject = null;
            EditorGUI.Backend = new EditorGuiBackend();
        });
    }
}
