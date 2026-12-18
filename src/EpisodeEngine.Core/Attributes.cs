using System;

namespace EpisodeEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class HideInInspector : Attribute { }

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class HeaderAttribute : Attribute
{
    public readonly string header;
    public HeaderAttribute(string header) { this.header = header; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class TooltipAttribute : Attribute
{
    public readonly string tooltip;
    public TooltipAttribute(string tooltip) { this.tooltip = tooltip; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class RangeAttribute : Attribute
{
    public readonly float min;
    public readonly float max;
    public RangeAttribute(float min, float max) { this.min = min; this.max = max; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class MinAttribute : Attribute
{
    public readonly float min;
    public MinAttribute(float min) { this.min = min; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class SpaceAttribute : Attribute
{
    public readonly float height;
    public SpaceAttribute() { height = 8f; }
    public SpaceAttribute(float height) { this.height = height; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class TextAreaAttribute : Attribute
{
    public readonly int minLines;
    public readonly int maxLines;
    public TextAreaAttribute() { minLines = 3; maxLines = 3; }
    public TextAreaAttribute(int minLines, int maxLines) { this.minLines = minLines; this.maxLines = maxLines; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public sealed class MultilineAttribute : Attribute
{
    public readonly int lines;
    public MultilineAttribute() { lines = 3; }
    public MultilineAttribute(int lines) { this.lines = lines; }
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class RequireComponent : Attribute
{
    public Type? m_Type0;
    public Type? m_Type1;
    public Type? m_Type2;

    public RequireComponent(Type requiredComponent) { m_Type0 = requiredComponent; }

    public RequireComponent(Type requiredComponent, Type requiredComponent2)
    {
        m_Type0 = requiredComponent;
        m_Type1 = requiredComponent2;
    }

    public RequireComponent(Type requiredComponent, Type requiredComponent2, Type requiredComponent3)
    {
        m_Type0 = requiredComponent;
        m_Type1 = requiredComponent2;
        m_Type2 = requiredComponent3;
    }
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class DisallowMultipleComponent : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public sealed class ExecuteInEditMode : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public sealed class ExecuteAlways : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public sealed class AddComponentMenu : Attribute
{
    public readonly string componentMenu;
    public readonly int componentOrder;
    public AddComponentMenu(string addComponentMenu) { componentMenu = addComponentMenu; }
    public AddComponentMenu(string addComponentMenu, int order) { componentMenu = addComponentMenu; componentOrder = order; }
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class ContextMenu : Attribute
{
    public readonly string menuItem;
    public ContextMenu(string itemName) { menuItem = itemName; }
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class CreateAssetMenuAttribute : Attribute
{
    public string? menuName { get; set; }
    public string? fileName { get; set; }
    public int order { get; set; }
}
