namespace EpisodeEngine.Editor;

/// <summary>GUI backend. The default implementation draws nothing, so editor code runs headless in unit tests.</summary>
public class EditorGuiBackend
{
    public virtual bool Begin(string title, ref bool open) => true;
    public virtual void End() { }
    public virtual bool BeginMainMenuBar() => false;
    public virtual void EndMainMenuBar() { }
    public virtual bool BeginMenu(string title) => false;
    public virtual void EndMenu() { }
    public virtual bool MenuItem(string title) => false;
    public virtual void Text(string value) { }
    public virtual bool Button(string title) => false;
    public virtual bool Checkbox(string title, ref bool value) => false;
    public virtual bool DragFloat(string title, ref float value, float speed) => false;
    public virtual bool DragFloat3(string title, ref Vector3 value, float speed) => false;
    public virtual bool InputText(string title, ref string value) => false;
    public virtual bool Selectable(string title, bool selected) => false;
    public virtual void Separator() { }
    public virtual void SameLine() { }
}

public static class EditorGUI
{
    public static EditorGuiBackend Backend { get; set; } = new();

    public static void LabelField(string text) => Backend.Text(text);
    public static bool Button(string label) => Backend.Button(label);
    public static bool Selectable(string label, bool selected) => Backend.Selectable(label, selected);
    public static bool Toggle(string label, ref bool value) => Backend.Checkbox(label, ref value);
    public static bool FloatField(string label, ref float value, float speed = 0.1f) => Backend.DragFloat(label, ref value, speed);
    public static bool Vector3Field(string label, ref Vector3 value, float speed = 0.1f) => Backend.DragFloat3(label, ref value, speed);
    public static bool TextField(string label, ref string value) => Backend.InputText(label, ref value);
    public static void Separator() => Backend.Separator();
    public static void SameLine() => Backend.SameLine();
}

public static class EditorGUILayout
{
    public static void LabelField(string text) => EditorGUI.LabelField(text);
    public static bool Button(string label) => EditorGUI.Button(label);

    public static bool Toggle(string label, bool value)
    {
        EditorGUI.Toggle(label, ref value);
        return value;
    }

    public static float FloatField(string label, float value)
    {
        EditorGUI.FloatField(label, ref value);
        return value;
    }

    public static Vector3 Vector3Field(string label, Vector3 value)
    {
        EditorGUI.Vector3Field(label, ref value);
        return value;
    }

    public static string TextField(string label, string value)
    {
        EditorGUI.TextField(label, ref value);
        return value;
    }

    public static void Space() => EditorGUI.Separator();
}
