using System;

namespace EpisodeEngine;

public struct Color : IEquatable<Color>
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

    public static Color red => new Color(1f, 0f, 0f, 1f);
    public static Color green => new Color(0f, 1f, 0f, 1f);
    public static Color blue => new Color(0f, 0f, 1f, 1f);
    public static Color white => new Color(1f, 1f, 1f, 1f);
    public static Color black => new Color(0f, 0f, 0f, 1f);
    public static Color yellow => new Color(1f, 0.92156863f, 0.015686275f, 1f);
    public static Color cyan => new Color(0f, 1f, 1f, 1f);
    public static Color magenta => new Color(1f, 0f, 1f, 1f);
    public static Color gray => new Color(0.5f, 0.5f, 0.5f, 1f);
    public static Color grey => new Color(0.5f, 0.5f, 0.5f, 1f);
    public static Color clear => new Color(0f, 0f, 0f, 0f);

    public float grayscale => 0.299f * r + 0.587f * g + 0.114f * b;

    public float this[int index]
    {
        get
        {
            switch (index)
            {
                case 0: return r;
                case 1: return g;
                case 2: return b;
                case 3: return a;
                default: throw new IndexOutOfRangeException("Invalid Color index!");
            }
        }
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

    public static Color Lerp(Color a, Color b, float t)
    {
        t = Mathf.Clamp01(t);
        return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
    }

    public static Color LerpUnclamped(Color a, Color b, float t)
        => new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);

    public static Color operator +(Color a, Color b) => new Color(a.r + b.r, a.g + b.g, a.b + b.b, a.a + b.a);
    public static Color operator -(Color a, Color b) => new Color(a.r - b.r, a.g - b.g, a.b - b.b, a.a - b.a);
    public static Color operator *(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a * b.a);
    public static Color operator *(Color a, float b) => new Color(a.r * b, a.g * b, a.b * b, a.a * b);
    public static Color operator *(float b, Color a) => new Color(a.r * b, a.g * b, a.b * b, a.a * b);
    public static Color operator /(Color a, float b) => new Color(a.r / b, a.g / b, a.b / b, a.a / b);

    public static bool operator ==(Color lhs, Color rhs)
        => (new Vector3(lhs.r - rhs.r, lhs.g - rhs.g, lhs.b - rhs.b).sqrMagnitude + (lhs.a - rhs.a) * (lhs.a - rhs.a)) < Vector3.kEpsilon * Vector3.kEpsilon;

    public static bool operator !=(Color lhs, Color rhs) => !(lhs == rhs);

    public bool Equals(Color other) => r == other.r && g == other.g && b == other.b && a == other.a;
    public override bool Equals(object? obj) => obj is Color other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(r, g, b, a);
    public override string ToString() => $"RGBA({r:F3}, {g:F3}, {b:F3}, {a:F3})";
}
