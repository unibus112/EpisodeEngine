using System;

namespace EpisodeEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
public class HeaderAttribute : Attribute
{
    public readonly string header;
    public HeaderAttribute(string header) { this.header = header; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public sealed class RangeAttribute : Attribute
{
    public readonly float min;
    public readonly float max;
    public RangeAttribute(float min, float max) { this.min = min; this.max = max; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public sealed class MinAttribute : Attribute
{
    public readonly float min;
    public MinAttribute(float min) { this.min = min; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class TooltipAttribute : Attribute
{
    public readonly string tooltip;
    public TooltipAttribute(string tooltip) { this.tooltip = tooltip; }
}

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public sealed class HideInInspectorAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = true)]
public sealed class RequireComponent : Attribute
{
    internal Type?[] Required { get; }

    public RequireComponent(Type requiredComponent) { Required = new[] { requiredComponent }; }
    public RequireComponent(Type requiredComponent, Type requiredComponent2) { Required = new[] { requiredComponent, requiredComponent2 }; }
    public RequireComponent(Type requiredComponent, Type requiredComponent2, Type requiredComponent3) { Required = new[] { requiredComponent, requiredComponent2, requiredComponent3 }; }
}

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class DisallowMultipleComponent : Attribute { }
