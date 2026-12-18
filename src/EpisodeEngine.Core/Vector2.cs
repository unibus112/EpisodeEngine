using System;

namespace EpisodeEngine;

public struct Vector2 : IEquatable<Vector2>, IFormattable
{
    public float x;
    public float y;

    public Vector2(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    public float this[int index]
    {
        get => index switch { 0 => x, 1 => y, _ => throw new IndexOutOfRangeException("Invalid Vector2 index!") };
        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                default: throw new IndexOutOfRangeException("Invalid Vector2 index!");
            }
        }
    }

    public void Set(float newX, float newY)
    {
        x = newX;
        y = newY;
    }

    public static Vector2 zero => new(0f, 0f);
    public static Vector2 one => new(1f, 1f);
    public static Vector2 up => new(0f, 1f);
    public static Vector2 down => new(0f, -1f);
    public static Vector2 left => new(-1f, 0f);
    public static Vector2 right => new(1f, 0f);
    public static Vector2 positiveInfinity => new(float.PositiveInfinity, float.PositiveInfinity);
    public static Vector2 negativeInfinity => new(float.NegativeInfinity, float.NegativeInfinity);

    public float magnitude => MathF.Sqrt(x * x + y * y);
    public float sqrMagnitude => x * x + y * y;

    public Vector2 normalized
    {
        get
        {
            var v = new Vector2(x, y);
            v.Normalize();
            return v;
        }
    }

    public void Normalize()
    {
        float m = magnitude;
        if (m > 1e-5f) this = this / m;
        else this = zero;
    }

    public void Scale(Vector2 scale)
    {
        x *= scale.x;
        y *= scale.y;
    }

    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
    public static Vector2 operator -(Vector2 a) => new(-a.x, -a.y);
    public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);
    public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);
    public static Vector2 operator /(Vector2 a, float d) => new(a.x / d, a.y / d);
    public static bool operator ==(Vector2 lhs, Vector2 rhs) => (lhs - rhs).sqrMagnitude < 9.99999944E-11f;
    public static bool operator !=(Vector2 lhs, Vector2 rhs) => !(lhs == rhs);

    public static implicit operator Vector2(Vector3 v) => new(v.x, v.y);
    public static implicit operator Vector3(Vector2 v) => new(v.x, v.y, 0f);

    public static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;
    public static float Distance(Vector2 a, Vector2 b) => (a - b).magnitude;
    public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));
    public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) => new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
    public static Vector2 Scale(Vector2 a, Vector2 b) => new(a.x * b.x, a.y * b.y);
    public static Vector2 Min(Vector2 a, Vector2 b) => new(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y));
    public static Vector2 Max(Vector2 a, Vector2 b) => new(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
    public static Vector2 Perpendicular(Vector2 inDirection) => new(-inDirection.y, inDirection.x);

    public static Vector2 Reflect(Vector2 inDirection, Vector2 inNormal)
    {
        float factor = -2f * Dot(inNormal, inDirection);
        return new Vector2(factor * inNormal.x + inDirection.x, factor * inNormal.y + inDirection.y);
    }

    public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta)
    {
        var to = target - current;
        float dist = to.magnitude;
        if (dist <= maxDistanceDelta || dist < float.Epsilon) return target;
        return current + to / dist * maxDistanceDelta;
    }

    public static Vector2 ClampMagnitude(Vector2 v, float maxLength)
    {
        float sqr = v.sqrMagnitude;
        if (sqr > maxLength * maxLength)
        {
            float m = MathF.Sqrt(sqr);
            return new Vector2(v.x / m * maxLength, v.y / m * maxLength);
        }
        return v;
    }

    public static float Angle(Vector2 from, Vector2 to)
    {
        float denom = MathF.Sqrt(from.sqrMagnitude * to.sqrMagnitude);
        if (denom < 1e-15f) return 0f;
        float dot = Mathf.Clamp(Dot(from, to) / denom, -1f, 1f);
        return MathF.Acos(dot) * Mathf.Rad2Deg;
    }

    public static float SignedAngle(Vector2 from, Vector2 to)
    {
        float unsigned = Angle(from, to);
        float sign = Mathf.Sign(from.x * to.y - from.y * to.x);
        return unsigned * sign;
    }

    public bool Equals(Vector2 other) => x.Equals(other.x) && y.Equals(other.y);
    public override bool Equals(object? obj) => obj is Vector2 other && Equals(other);
    public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2);
    public override string ToString() => ToString(null, null);
    public string ToString(string? format) => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format)) format = "F1";
        return "(" + x.ToString(format, formatProvider) + ", " + y.ToString(format, formatProvider) + ")";
    }
}
