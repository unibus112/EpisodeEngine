using System;

namespace EpisodeEngine;

public struct Color : IEquatable<Color>, IFormattable
{
    public float r;
    public float g;
    public float b;
    public float a;

    public Color(float r, float g, float b, float a)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        this.a = a;
    }

    public Color(float r, float g, float b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        a = 1f;
    }

    public float this[int index]
    {
        get => index switch { 0 => r, 1 => g, 2 => b, 3 => a, _ => throw new IndexOutOfRangeException("Invalid Color index!") };
        set
        {
            switch (index)
            {
                case 0: r = value; break;
                case 1: g = value; break;
                case 2: b = value; break;
                case 3: a = value; break;
                default: throw new IndexOutOfRangeException("Invalid Color index!");
            }
        }
    }

    public static Color red => new(1f, 0f, 0f, 1f);
    public static Color green => new(0f, 1f, 0f, 1f);
    public static Color blue => new(0f, 0f, 1f, 1f);
    public static Color white => new(1f, 1f, 1f, 1f);
    public static Color black => new(0f, 0f, 0f, 1f);
    public static Color yellow => new(1f, 0.92156863f, 0.015686275f, 1f);
    public static Color cyan => new(0f, 1f, 1f, 1f);
    public static Color magenta => new(1f, 0f, 1f, 1f);
    public static Color gray => new(0.5f, 0.5f, 0.5f, 1f);
    public static Color grey => new(0.5f, 0.5f, 0.5f, 1f);
    public static Color clear => new(0f, 0f, 0f, 0f);

    public float grayscale => 0.299f * r + 0.587f * g + 0.114f * b;

    public static Color operator +(Color x, Color y) => new(x.r + y.r, x.g + y.g, x.b + y.b, x.a + y.a);
    public static Color operator -(Color x, Color y) => new(x.r - y.r, x.g - y.g, x.b - y.b, x.a - y.a);
    public static Color operator *(Color x, Color y) => new(x.r * y.r, x.g * y.g, x.b * y.b, x.a * y.a);
    public static Color operator *(Color x, float f) => new(x.r * f, x.g * f, x.b * f, x.a * f);
    public static Color operator *(float f, Color x) => new(x.r * f, x.g * f, x.b * f, x.a * f);
    public static Color operator /(Color x, float f) => new(x.r / f, x.g / f, x.b / f, x.a / f);
    public static bool operator ==(Color lhs, Color rhs) => ((Vector4)lhs - (Vector4)rhs).sqrMagnitude < 9.99999944E-11f;
    public static bool operator !=(Color lhs, Color rhs) => !(lhs == rhs);

    public static implicit operator Vector4(Color c) => new(c.r, c.g, c.b, c.a);
    public static implicit operator Color(Vector4 v) => new(v.x, v.y, v.z, v.w);

    public static Color Lerp(Color a, Color b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Color LerpUnclamped(Color a, Color b, float t)
        => new(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);

    public bool Equals(Color other) => r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a);
    public override bool Equals(object? obj) => obj is Color other && Equals(other);
    public override int GetHashCode() => ((Vector4)this).GetHashCode();
    public override string ToString() => ToString(null, null);
    public string ToString(string? format) => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format)) format = "F3";
        return "RGBA(" + r.ToString(format, formatProvider) + ", " + g.ToString(format, formatProvider) + ", " + b.ToString(format, formatProvider) + ", " + a.ToString(format, formatProvider) + ")";
    }
}
