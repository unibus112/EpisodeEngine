using System;
using System.Runtime.InteropServices;

namespace EpisodeEngine;

// Layout must stay x,y,z (three consecutive floats): it is shared with the native scene (episode::Vec3).
[StructLayout(LayoutKind.Sequential)]
public struct Vector3 : IEquatable<Vector3>, IFormattable
{
    public float x;
    public float y;
    public float z;

    public Vector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public Vector3(float x, float y)
    {
        this.x = x;
        this.y = y;
        z = 0f;
    }

    public float this[int index]
    {
        get => index switch { 0 => x, 1 => y, 2 => z, _ => throw new IndexOutOfRangeException("Invalid Vector3 index!") };
        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                case 2: z = value; break;
                default: throw new IndexOutOfRangeException("Invalid Vector3 index!");
            }
        }
    }

    public void Set(float newX, float newY, float newZ)
    {
        x = newX;
        y = newY;
        z = newZ;
    }

    public static Vector3 zero => new(0f, 0f, 0f);
    public static Vector3 one => new(1f, 1f, 1f);
    public static Vector3 up => new(0f, 1f, 0f);
    public static Vector3 down => new(0f, -1f, 0f);
    public static Vector3 left => new(-1f, 0f, 0f);
    public static Vector3 right => new(1f, 0f, 0f);
    public static Vector3 forward => new(0f, 0f, 1f);
    public static Vector3 back => new(0f, 0f, -1f);
    public static Vector3 positiveInfinity => new(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
    public static Vector3 negativeInfinity => new(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

    public float magnitude => MathF.Sqrt(x * x + y * y + z * z);
    public float sqrMagnitude => x * x + y * y + z * z;

    public Vector3 normalized
    {
        get
        {
            float m = magnitude;
            return m > 1e-5f ? new Vector3(x / m, y / m, z / m) : zero;
        }
    }

    public void Normalize()
    {
        float m = magnitude;
        if (m > 1e-5f) this = new Vector3(x / m, y / m, z / m);
        else this = zero;
    }

    public void Scale(Vector3 scale)
    {
        x *= scale.x;
        y *= scale.y;
        z *= scale.z;
    }

    public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vector3 operator -(Vector3 a) => new(-a.x, -a.y, -a.z);
    public static Vector3 operator *(Vector3 a, float d) => new(a.x * d, a.y * d, a.z * d);
    public static Vector3 operator *(float d, Vector3 a) => new(a.x * d, a.y * d, a.z * d);
    public static Vector3 operator /(Vector3 a, float d) => new(a.x / d, a.y / d, a.z / d);
    public static bool operator ==(Vector3 lhs, Vector3 rhs) => (lhs - rhs).sqrMagnitude < 9.99999944E-11f;
    public static bool operator !=(Vector3 lhs, Vector3 rhs) => !(lhs == rhs);

    public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

    public static Vector3 Cross(Vector3 a, Vector3 b)
        => new(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);

    public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude;
    public static Vector3 Normalize(Vector3 value) => value.normalized;
    public static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    public static Vector3 Min(Vector3 a, Vector3 b) => new(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Min(a.z, b.z));
    public static Vector3 Max(Vector3 a, Vector3 b) => new(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y), Mathf.Max(a.z, b.z));

    public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t)
        => new(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);

    public static Vector3 Slerp(Vector3 a, Vector3 b, float t) => SlerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Vector3 SlerpUnclamped(Vector3 a, Vector3 b, float t)
    {
        float la = a.magnitude;
        float lb = b.magnitude;
        if (la < 1e-6f || lb < 1e-6f) return LerpUnclamped(a, b, t);
        var na = a / la;
        var nb = b / lb;
        float dot = Mathf.Clamp(Dot(na, nb), -1f, 1f);
        if (dot > 0.9995f) return LerpUnclamped(a, b, t);
        float theta = MathF.Acos(dot);
        float sin = MathF.Sin(theta);
        if (sin < 1e-6f) return LerpUnclamped(a, b, t);
        var dir = (na * MathF.Sin((1f - t) * theta) + nb * MathF.Sin(t * theta)) / sin;
        return dir * Mathf.LerpUnclamped(la, lb, t);
    }

    public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
    {
        var to = target - current;
        float dist = to.magnitude;
        if (dist <= maxDistanceDelta || dist < float.Epsilon) return target;
        return current + to / dist * maxDistanceDelta;
    }

    public static Vector3 ClampMagnitude(Vector3 v, float maxLength)
    {
        float sqr = v.sqrMagnitude;
        if (sqr > maxLength * maxLength) return v / MathF.Sqrt(sqr) * maxLength;
        return v;
    }

    public static Vector3 Project(Vector3 vector, Vector3 onNormal)
    {
        float sqr = Dot(onNormal, onNormal);
        if (sqr < float.Epsilon) return zero;
        return onNormal * Dot(vector, onNormal) / sqr;
    }

    public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal)
    {
        float sqr = Dot(planeNormal, planeNormal);
        if (sqr < float.Epsilon) return vector;
        return vector - planeNormal * Dot(vector, planeNormal) / sqr;
    }

    public static Vector3 Reflect(Vector3 inDirection, Vector3 inNormal)
        => inDirection - 2f * Dot(inNormal, inDirection) * inNormal;

    public static float Angle(Vector3 from, Vector3 to)
    {
        float denom = MathF.Sqrt(from.sqrMagnitude * to.sqrMagnitude);
        if (denom < 1e-15f) return 0f;
        float dot = Mathf.Clamp(Dot(from, to) / denom, -1f, 1f);
        return MathF.Acos(dot) * Mathf.Rad2Deg;
    }

    public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis)
    {
        float unsigned = Angle(from, to);
        float sign = Mathf.Sign(Dot(axis, Cross(from, to)));
        return unsigned * sign;
    }

    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime)
        => SmoothDamp(current, target, ref currentVelocity, smoothTime, Mathf.Infinity, Time.deltaTime);

    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed)
        => SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, Time.deltaTime);

    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
    {
        smoothTime = Mathf.Max(0.0001f, smoothTime);
        float omega = 2f / smoothTime;
        float x = omega * deltaTime;
        float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
        var change = current - target;
        var originalTo = target;
        float maxChange = maxSpeed * smoothTime;
        float maxChangeSq = maxChange * maxChange;
        float sqrMag = change.sqrMagnitude;
        if (sqrMag > maxChangeSq)
        {
            float mag = MathF.Sqrt(sqrMag);
            change = change / mag * maxChange;
        }
        target = current - change;
        var temp = (currentVelocity + omega * change) * deltaTime;
        currentVelocity = (currentVelocity - omega * temp) * exp;
        var output = target + (change + temp) * exp;
        if (Dot(originalTo - current, output - originalTo) > 0f)
        {
            output = originalTo;
            currentVelocity = deltaTime > 0f ? (output - originalTo) / deltaTime : zero;
        }
        return output;
    }

    public bool Equals(Vector3 other) => x.Equals(other.x) && y.Equals(other.y) && z.Equals(other.z);
    public override bool Equals(object? obj) => obj is Vector3 other && Equals(other);
    public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
    public override string ToString() => ToString(null, null);
    public string ToString(string? format) => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format)) format = "F1";
        return "(" + x.ToString(format, formatProvider) + ", " + y.ToString(format, formatProvider) + ", " + z.ToString(format, formatProvider) + ")";
    }
}
