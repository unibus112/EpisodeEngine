using System;

namespace EpisodeEngine;

public struct Vector4 : IEquatable<Vector4>, IFormattable
{
    public float x;
    public float y;
    public float z;
    public float w;

    public Vector4(float x, float y, float z, float w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }

    public Vector4(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        w = 0f;
    }

    public Vector4(float x, float y)
    {
        this.x = x;
        this.y = y;
        z = 0f;
        w = 0f;
    }

    public float this[int index]
    {
        get => index switch { 0 => x, 1 => y, 2 => z, 3 => w, _ => throw new IndexOutOfRangeException("Invalid Vector4 index!") };
        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                case 2: z = value; break;
                case 3: w = value; break;
                default: throw new IndexOutOfRangeException("Invalid Vector4 index!");
            }
        }
    }

    public static Vector4 zero => new(0f, 0f, 0f, 0f);
    public static Vector4 one => new(1f, 1f, 1f, 1f);

    public float magnitude => MathF.Sqrt(x * x + y * y + z * z + w * w);
    public float sqrMagnitude => x * x + y * y + z * z + w * w;

    public Vector4 normalized
    {
        get
        {
            float m = magnitude;
            return m > 1e-5f ? new Vector4(x / m, y / m, z / m, w / m) : zero;
        }
    }

    public static Vector4 operator +(Vector4 a, Vector4 b) => new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
    public static Vector4 operator -(Vector4 a, Vector4 b) => new(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
    public static Vector4 operator -(Vector4 a) => new(-a.x, -a.y, -a.z, -a.w);
    public static Vector4 operator *(Vector4 a, float d) => new(a.x * d, a.y * d, a.z * d, a.w * d);
    public static Vector4 operator *(float d, Vector4 a) => new(a.x * d, a.y * d, a.z * d, a.w * d);
    public static Vector4 operator /(Vector4 a, float d) => new(a.x / d, a.y / d, a.z / d, a.w / d);
    public static bool operator ==(Vector4 lhs, Vector4 rhs) => (lhs - rhs).sqrMagnitude < 9.99999944E-11f;
    public static bool operator !=(Vector4 lhs, Vector4 rhs) => !(lhs == rhs);

    public static implicit operator Vector4(Vector3 v) => new(v.x, v.y, v.z, 0f);
    public static implicit operator Vector3(Vector4 v) => new(v.x, v.y, v.z);
    public static implicit operator Vector4(Vector2 v) => new(v.x, v.y, 0f, 0f);
    public static implicit operator Vector2(Vector4 v) => new(v.x, v.y);

    public static float Dot(Vector4 a, Vector4 b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
    public static float Distance(Vector4 a, Vector4 b) => (a - b).magnitude;
    public static Vector4 Lerp(Vector4 a, Vector4 b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Vector4 LerpUnclamped(Vector4 a, Vector4 b, float t)
        => new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t);

    public bool Equals(Vector4 other) => x.Equals(other.x) && y.Equals(other.y) && z.Equals(other.z) && w.Equals(other.w);
    public override bool Equals(object? obj) => obj is Vector4 other && Equals(other);
    public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
    public override string ToString() => ToString(null, null);
    public string ToString(string? format) => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format)) format = "F1";
        return "(" + x.ToString(format, formatProvider) + ", " + y.ToString(format, formatProvider) + ", " + z.ToString(format, formatProvider) + ", " + w.ToString(format, formatProvider) + ")";
    }
}
