using System.Reflection;

namespace EpisodeEngine.Editor;

/// <summary>Registers an EditorWindow class, or a static parameterless method, under a main-menu path such as Window/Hierarchy.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
public sealed class MenuItemAttribute : Attribute
{
    public MenuItemAttribute(string path) => Path = path;

    public string Path { get; }
}

public abstract class EditorWindow
{
    static readonly Dictionary<Type, EditorWindow> s_windows = new();
    static int s_nextId;

    readonly int _id = ++s_nextId;
    bool _visible;

    protected EditorWindow() => Title = GetType().Name;

    public string Title { get; set; }

    public static T GetWindow<T>() where T : EditorWindow => (T)GetWindow(typeof(T));

    internal static EditorWindow GetWindow(Type type)
    {
        if (!s_windows.TryGetValue(type, out var window))
        {
            window = (EditorWindow)Activator.CreateInstance(type, nonPublic: true)!;
            s_windows[type] = window;
        }
        window.Show();
        return window;
    }

    public void Show()
    {
        if (_visible) return;
        s_windows[GetType()] = this;
        _visible = true;
        Invoke(OnEnable);
    }

    public void Close()
    {
        if (!_visible) return;
        _visible = false;
        Invoke(OnDisable);
    }

    protected virtual void OnEnable() { }
    protected virtual void OnDisable() { }
    public virtual void OnGUI() { }

    internal static void DrawAll(EditorGuiBackend gui)
    {
        foreach (var window in s_windows.Values.ToArray())
        {
            if (!window._visible) continue;
            bool open = true;
            bool expanded = gui.Begin($"{window.Title}###EpisodeWindow{window._id}", ref open);
            try
            {
                if (expanded && open) Invoke(window.OnGUI);
            }
            finally
            {
                gui.End();
                if (!open) window.Close();
            }
        }
    }

    internal static void RemoveWindows(Func<Type, bool> predicate)
    {
        foreach (var pair in s_windows.ToArray())
        {
            if (!predicate(pair.Key)) continue;
            pair.Value.Close();
            s_windows.Remove(pair.Key);
        }
    }

    internal static void Invoke(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Editor callback failed: {ex}");
        }
    }
}

internal sealed class EditorMenu
{
    sealed class Node
    {
        public readonly SortedDictionary<string, Node> Children = new(StringComparer.Ordinal);
        public Action? Action;
    }

    readonly Node _root = new();

    internal void Register(Assembly assembly)
    {
        foreach (var type in assembly.GetTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            if (!type.IsAbstract && !type.ContainsGenericParameters && typeof(EditorWindow).IsAssignableFrom(type)
                && type.GetCustomAttribute<MenuItemAttribute>() is { } windowItem)
            {
                var windowType = type;
                Add(windowItem.Path, () => EditorWindow.GetWindow(windowType));
            }

            var flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var method in type.GetMethods(flags).OrderBy(m => m.MetadataToken))
            {
                if (method.GetCustomAttribute<MenuItemAttribute>() is not { } item) continue;
                if (method.ReturnType != typeof(void) || method.GetParameters().Length != 0 || method.ContainsGenericParameters)
                    throw new InvalidOperationException($"Invalid menu method: {type.Name}.{method.Name}");
                Add(item.Path, method.CreateDelegate<Action>());
            }
        }
    }

    internal void Draw(EditorGuiBackend gui)
    {
        if (!gui.BeginMainMenuBar()) return;
        try
        {
            DrawChildren(_root, gui);
        }
        finally
        {
            gui.EndMainMenuBar();
        }
    }

    void Add(string path, Action action)
    {
        var parts = path.Split('/').Select(p => p.Trim()).ToArray();
        if (parts.Length < 2 || parts.Any(string.IsNullOrEmpty))
            throw new InvalidOperationException($"Invalid editor menu path: {path}");

        var node = _root;
        foreach (var part in parts)
        {
            if (node.Action is not null)
                throw new InvalidOperationException($"Editor menu path conflicts with: {path}");
            if (!node.Children.TryGetValue(part, out var child))
                node.Children.Add(part, child = new Node());
            node = child;
        }

        if (node.Action is not null || node.Children.Count != 0)
            throw new InvalidOperationException($"Duplicate or conflicting editor menu path: {path}");
        node.Action = action;
    }

    static void DrawChildren(Node node, EditorGuiBackend gui)
    {
        foreach (var (label, child) in node.Children)
        {
            if (child.Action is { } action)
            {
                if (gui.MenuItem(label)) EditorWindow.Invoke(action);
            }
            else if (gui.BeginMenu(label))
            {
                try
                {
                    DrawChildren(child, gui);
                }
                finally
                {
                    gui.EndMenu();
                }
            }
        }
    }
}
