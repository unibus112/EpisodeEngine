using System.Runtime.InteropServices;
using System.Text;

namespace EpisodeEngine.Editor;

// Field order must match episode::ImGuiApi in apps/sandbox/EditorImgui.hpp.
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct ImGuiApi
{
    public delegate* unmanaged<byte*, int*, int> Begin;
    public delegate* unmanaged<void> End;
    public delegate* unmanaged<int> BeginMainMenuBar;
    public delegate* unmanaged<void> EndMainMenuBar;
    public delegate* unmanaged<byte*, int> BeginMenu;
    public delegate* unmanaged<void> EndMenu;
    public delegate* unmanaged<byte*, int> MenuItem;
    public delegate* unmanaged<byte*, void> Text;
    public delegate* unmanaged<byte*, int> Button;
    public delegate* unmanaged<byte*, int*, int> Checkbox;
    public delegate* unmanaged<byte*, float*, float, int> DragFloat;
    public delegate* unmanaged<byte*, float*, float, int> DragFloat3;
    public delegate* unmanaged<byte*, byte*, int, int> InputText;
    public delegate* unmanaged<byte*, int, int> Selectable;
    public delegate* unmanaged<void> Separator;
    public delegate* unmanaged<void> SameLine;
}

internal sealed unsafe class NativeImGui : EditorGuiBackend
{
    readonly ImGuiApi _api;

    public NativeImGui(ImGuiApi api) => _api = api;

    static byte[] Utf8(string text) => Encoding.UTF8.GetBytes(text.Replace((char)0, (char)0xFFFD) + (char)0);

    public override bool Begin(string title, ref bool open)
    {
        int state = open ? 1 : 0;
        int visible;
        fixed (byte* label = Utf8(title))
            visible = _api.Begin(label, &state);
        open = state != 0;
        return visible != 0;
    }

    public override void End() => _api.End();
    public override bool BeginMainMenuBar() => _api.BeginMainMenuBar() != 0;
    public override void EndMainMenuBar() => _api.EndMainMenuBar();
    public override void EndMenu() => _api.EndMenu();
    public override void Separator() => _api.Separator();
    public override void SameLine() => _api.SameLine();

    public override bool BeginMenu(string title)
    {
        fixed (byte* p = Utf8(title)) return _api.BeginMenu(p) != 0;
    }

    public override bool MenuItem(string title)
    {
        fixed (byte* p = Utf8(title)) return _api.MenuItem(p) != 0;
    }

    public override void Text(string value)
    {
        fixed (byte* p = Utf8(value)) _api.Text(p);
    }

    public override bool Button(string title)
    {
        fixed (byte* p = Utf8(title)) return _api.Button(p) != 0;
    }

    public override bool Selectable(string title, bool selected)
    {
        fixed (byte* p = Utf8(title)) return _api.Selectable(p, selected ? 1 : 0) != 0;
    }

    public override bool Checkbox(string title, ref bool value)
    {
        int copy = value ? 1 : 0;
        fixed (byte* p = Utf8(title))
        {
            if (_api.Checkbox(p, &copy) == 0) return false;
            value = copy != 0;
            return true;
        }
    }

    public override bool DragFloat(string title, ref float value, float speed)
    {
        float copy = value;
        fixed (byte* p = Utf8(title))
        {
            if (_api.DragFloat(p, &copy, speed) == 0) return false;
            value = copy;
            return true;
        }
    }

    public override bool DragFloat3(string title, ref Vector3 value, float speed)
    {
        float* copy = stackalloc float[3];
        copy[0] = value.x;
        copy[1] = value.y;
        copy[2] = value.z;
        fixed (byte* p = Utf8(title))
        {
            if (_api.DragFloat3(p, copy, speed) == 0) return false;
            value = new Vector3(copy[0], copy[1], copy[2]);
            return true;
        }
    }

    public override bool InputText(string title, ref string value)
    {
        byte[] initial = Utf8(value);
        byte[] buffer = new byte[Math.Max(4096, initial.Length + 256)];
        initial.CopyTo(buffer, 0);
        fixed (byte* p = Utf8(title))
        fixed (byte* b = buffer)
        {
            if (_api.InputText(p, b, buffer.Length) == 0) return false;
            value = Marshal.PtrToStringUTF8((nint)b) ?? string.Empty;
            return true;
        }
    }
}
