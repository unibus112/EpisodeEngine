using System;
using System.Collections.Generic;
using EpisodeEngine;
using EpisodeEngine.Editor;

[MenuItem("Tests/Open Probe")]
sealed class EditorProbe : EditorWindow
{
    public static readonly List<string> Calls = new();

    protected override void OnEnable() => Calls.Add("OnEnable");
    public override void OnGUI() => Calls.Add("OnGUI");
    protected override void OnDisable() => Calls.Add("OnDisable");
}

static class EditorTests
{
    sealed class Gui : EditorGuiBackend
    {
        public bool ClickMenu;
        public bool SelectObject;
        public int BeginCount;
        public int EndCount;

        public override bool Begin(string title, ref bool open)
        {
            BeginCount++;
            return true;
        }

        public override void End() => EndCount++;
        public override bool BeginMainMenuBar() => true;
        public override bool BeginMenu(string title) => title == "Tests";
        public override bool MenuItem(string title) => ClickMenu && title == "Open Probe";
        public override bool Selectable(string title, bool selected) => SelectObject;

        public override bool DragFloat3(string title, ref Vector3 value, float speed)
        {
            if (!title.StartsWith("Position###", StringComparison.Ordinal)) return false;
            value = new Vector3(1f, 2f, 3f);
            return true;
        }
    }

    public static void Run(Action<bool, string> check)
    {
        var defaultBackend = EditorGUI.Backend;
        var gui = new Gui { ClickMenu = true };
        EditorGUI.Backend = gui;
        try
        {
            EditorProbe.Calls.Clear();
            var menu = new EditorMenu();
            menu.Register(typeof(EditorProbe).Assembly);

            menu.Draw(gui);
            check(string.Join(",", EditorProbe.Calls) == "OnEnable", "[MenuItem] opens the discovered EditorWindow");

            var probe = EditorWindow.GetWindow<EditorProbe>();
            EditorWindow.DrawAll(gui);
            probe.Close();
            probe.Close();
            EditorWindow.DrawAll(gui);
            check(string.Join(",", EditorProbe.Calls) == "OnEnable,OnGUI,OnDisable",
                "EditorWindow lifecycle: OnEnable, OnGUI, OnDisable");
            check(gui.BeginCount == 1 && gui.EndCount == 1, "GUI Begin and End pair exactly once");

            var go = new GameObject("Inspector test");
            gui.SelectObject = true;
            EditorWindow.GetWindow<HierarchyWindow>();
            EditorWindow.GetWindow<InspectorWindow>();
            EditorWindow.DrawAll(gui);
            check(ReferenceEquals(Selection.ActiveGameObject, go), "Hierarchy selects a live GameObject");

            var p = go.transform.localPosition;
            check(p.x == 1f && p.y == 2f && p.z == 3f, "Inspector writes the selected GameObject's Transform");

            EpisodeEngine.Object.DestroyImmediate(go);
            check(Selection.ActiveGameObject is null, "Selection drops destroyed objects");
        }
        finally
        {
            EditorWindow.RemoveWindows(_ => true);
            Selection.ActiveGameObject = null;
            EpisodeRuntime.EndPlay();
            EditorGUI.Backend = defaultBackend;
        }
    }
}
