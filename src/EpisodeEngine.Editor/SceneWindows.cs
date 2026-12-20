using System.Reflection;

namespace EpisodeEngine.Editor;

public static class Selection
{
    static GameObject? s_active;

    /// <summary>The selected GameObject. Reads as null after the object has been destroyed.</summary>
    public static GameObject? ActiveGameObject
    {
        get
        {
            if (s_active == null) s_active = null;
            return s_active;
        }
        set => s_active = value == null ? null : value;
    }
}

[MenuItem("Window/Hierarchy")]
public sealed class HierarchyWindow : EditorWindow
{
    public HierarchyWindow() => Title = "Hierarchy";

    public override void OnGUI()
    {
        foreach (var go in EpisodeRuntime.GetSceneObjects())
        {
            if (go.transform.parent == null) DrawObject(go, 0);
        }
    }

    static void DrawObject(GameObject go, int depth)
    {
        var label = new string(' ', depth * 2) + go.name.Replace("##", "# #") + "###Object" + go.GetInstanceID();
        if (EditorGUI.Selectable(label, ReferenceEquals(go, Selection.ActiveGameObject)))
            Selection.ActiveGameObject = go;

        for (int i = 0; i < go.transform.childCount; i++)
            DrawObject(go.transform.GetChild(i).gameObject, depth + 1);
    }
}

[MenuItem("Window/Inspector")]
public sealed class InspectorWindow : EditorWindow
{
    public InspectorWindow() => Title = "Inspector";

    public override void OnGUI()
    {
        var go = Selection.ActiveGameObject;
        if (go == null)
        {
            EditorGUILayout.LabelField("No GameObject selected.");
            return;
        }

        var name = go.name;
        if (EditorGUI.TextField("Name###Name" + go.GetInstanceID(), ref name)) go.name = name;
        EditorGUI.Separator();
        EditorGUI.LabelField("Transform");

        var t = go.transform;
        var id = go.GetInstanceID();
        var position = t.localPosition;
        var rotation = t.localEulerAngles;
        var scale = t.localScale;

        if (EditorGUI.Vector3Field("Position###Position" + id, ref position)) t.localPosition = position;
        if (EditorGUI.Vector3Field("Rotation###Rotation" + id, ref rotation)) t.localEulerAngles = rotation;
        if (EditorGUI.Vector3Field("Scale###Scale" + id, ref scale)) t.localScale = scale;

        foreach (var component in go.GetComponents<Component>())
        {
            if (component == null || component is Transform) continue;
            DrawComponent(component);
            if (go == null) break;
        }
    }

    static void DrawComponent(Component component)
    {
        var id = component.GetInstanceID();
        var type = component.GetType();
        EditorGUI.Separator();
        EditorGUI.LabelField(type.Name);

        if (component is Behaviour behaviour)
        {
            var enabled = behaviour.enabled;
            if (EditorGUI.Toggle($"Enabled###Enabled{id}", ref enabled)) behaviour.enabled = enabled;
            if (component == null) return;
        }

        if (component is MonoBehaviour)
        {
            for (Type? owner = type; owner != null && owner != typeof(MonoBehaviour); owner = owner.BaseType)
            {
                foreach (var field in owner.GetFields(BindingFlags.Instance | BindingFlags.Public |
                             BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (field.IsInitOnly || field.IsDefined(typeof(NonSerializedAttribute), false) ||
                        (!field.IsPublic && !field.IsDefined(typeof(SerializeFieldAttribute), false))) continue;
                    if (field.FieldType != typeof(float)) continue;
                    var value = (float)field.GetValue(component)!;
                    if (EditorGUI.FloatField($"{field.Name}###Field{id}:{owner.FullName}:{field.Name}", ref value))
                        field.SetValue(component, value);
                }
            }
        }

        if (EditorGUI.Button($"Remove Component###Remove{id}"))
            EpisodeEngine.Object.DestroyImmediate(component);
    }
}
