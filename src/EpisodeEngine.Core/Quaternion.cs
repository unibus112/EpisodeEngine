using System;

namespace EpisodeEngine;

public struct Quaternion : IEquatable<Quaternion>, IFormattable
{
    public float x;
    public float y;
    public float z;
    public float w;

    public Quaternion(float x, float y, float z, float w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }

    public float this[int index]
    {
        get => index switch { 0 => x, 1 => y, 2 => z, 3 => w, _ => throw new IndexOutOfRangeException("Invalid Quaternion index!") };
        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                case 2: z = value; break;
                case 3: w = value; break;
                default: throw new IndexOutOfRangeException("Invalid Quaternion index!");
            }
        }
    }

    public void Set(float newX, float newY, float newZ, float newW)
    {
        x = newX;
        y = newY;
        z = newZ;
        w = newW;
    }

    public static Quaternion identity => new(0f, 0f, 0f, 1f);

    public static Quaternion operator *(Quaternion a, Quaternion b) => new(
        a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
        a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z,
        a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x,
        a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);

    public static Vector3 operator *(Quaternion q, Vector3 v)
    {
        float x2 = q.x * 2f;
        float y2 = q.y * 2f;
        float z2 = q.z * 2f;
        float xx = q.x * x2;
        float yy = q.y * y2;
        float zz = q.z * z2;
        float xy = q.x * y2;
        float xz = q.x * z2;
        float yz = q.y * z2;
        float wx = q.w * x2;
        float wy = q.w * y2;
        float wz = q.w * z2;
        return new Vector3(
            (1f - (yy + zz)) * v.x + (xy - wz) * v.y + (xz + wy) * v.z,
            (xy + wz) * v.x + (1f - (xx + zz)) * v.y + (yz - wx) * v.z,
            (xz - wy) * v.x + (yz + wx) * v.y + (1f - (xx + yy)) * v.z);
    }

    public static bool operator ==(Quaternion lhs, Quaternion rhs) => Dot(lhs, rhs) > 0.999999f;
    public static bool operator !=(Quaternion lhs, Quaternion rhs) => !(lhs == rhs);

    public static float Dot(Quaternion a, Quaternion b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

    public static Quaternion AngleAxis(float angle, Vector3 axis)
    {
        float m = axis.magnitude;
        if (m < 1e-6f) return identity;
        axis = axis / m;
        float half = angle * Mathf.Deg2Rad * 0.5f;
        float s = MathF.Sin(half);
        return new Quaternion(axis.x * s, axis.y * s, axis.z * s, MathF.Cos(half));
    }

    public void ToAngleAxis(out float angle, out Vector3 axis)
    {
        var q = normalized;
        float cw = Mathf.Clamp(q.w, -1f, 1f);
        angle = 2f * MathF.Acos(cw) * Mathf.Rad2Deg;
        float s = MathF.Sqrt(1f - cw * cw);
        axis = s < 1e-6f ? new Vector3(1f, 0f, 0f) : new Vector3(q.x / s, q.y / s, q.z / s);
    }

    // Unity rotation order: Z, then X, then Y (degrees).
    public static Quaternion Euler(float x, float y, float z)
    {
        float hx = x * Mathf.Deg2Rad * 0.5f;
        float hy = y * Mathf.Deg2Rad * 0.5f;
        float hz = z * Mathf.Deg2Rad * 0.5f;
        var qx = new Quaternion(MathF.Sin(hx), 0f, 0f, MathF.Cos(hx));
        var qy = new Quaternion(0f, MathF.Sin(hy), 0f, MathF.Cos(hy));
        var qz = new Quaternion(0f, 0f, MathF.Sin(hz), MathF.Cos(hz));
        return qy * qx * qz;
    }

    public static Quaternion Euler(Vector3 euler) => Euler(euler.x, euler.y, euler.z);

    public Vector3 eulerAngles
    {
        get => ToEuler(this);
        set => this = Euler(value);
    }

    static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        if (angle >= 360f) angle -= 360f;
        return angle + 0f;
    }

    static Vector3 ToEuler(Quaternion q)
    {
        float m12 = 2f * (q.y * q.z - q.x * q.w);
        float m02 = 2f * (q.x * q.z + q.y * q.w);
        float m22 = 1f - 2f * (q.x * q.x + q.y * q.y);
        float m10 = 2f * (q.x * q.y + q.z * q.w);
        float m11 = 1f - 2f * (q.x * q.x + q.z * q.z);
        float m20 = 2f * (q.x * q.z - q.y * q.w);
        float m00 = 1f - 2f * (q.y * q.y + q.z * q.z);
        float ex;
        float ey;
        float ez;
        if (MathF.Abs(m12) < 0.9999f)
        {
            ex = MathF.Asin(-m12);
            ey = MathF.Atan2(m02, m22);
            ez = MathF.Atan2(m10, m11);
        }
        else
        {
            ex = m12 < 0f ? MathF.PI * 0.5f : -MathF.PI * 0.5f;
            ey = MathF.Atan2(-m20, m00);
            ez = 0f;
        }
        return new Vector3(NormalizeAngle(ex * Mathf.Rad2Deg), NormalizeAngle(ey * Mathf.Rad2Deg), NormalizeAngle(ez * Mathf.Rad2Deg));
    }

    public static Quaternion Inverse(Quaternion rotation) => new(-rotation.x, -rotation.y, -rotation.z, rotation.w);

    public Quaternion normalized => Normalize(this);

    public void Normalize() => this = Normalize(this);

    public static Quaternion Normalize(Quaternion q)
    {
        float n = MathF.Sqrt(Dot(q, q));
        if (n < 1e-12f) return identity;
        return new Quaternion(q.x / n, q.y / n, q.z / n, q.w / n);
    }

    public static Quaternion Lerp(Quaternion a, Quaternion b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Quaternion LerpUnclamped(Quaternion a, Quaternion b, float t)
    {
        float sign = Dot(a, b) < 0f ? -1f : 1f;
        return Normalize(new Quaternion(
            a.x + (b.x * sign - a.x) * t,
            a.y + (b.y * sign - a.y) * t,
            a.z + (b.z * sign - a.z) * t,
            a.w + (b.w * sign - a.w) * t));
    }

    public static Quaternion Slerp(Quaternion a, Quaternion b, float t) => SlerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t)
    {
        float dot = Dot(a, b);
        if (dot < 0f)
        {
            b = new Quaternion(-b.x, -b.y, -b.z, -b.w);
            dot = -dot;
        }
        if (dot > 0.9995f) return LerpUnclamped(a, b, t);
        float theta = MathF.Acos(dot);
        float sin = MathF.Sin(theta);
        float wa = MathF.Sin((1f - t) * theta) / sin;
        float wb = MathF.Sin(t * theta) / sin;
        return new Quaternion(a.x * wa + b.x * wb, a.y * wa + b.y * wb, a.z * wa + b.z * wb, a.w * wa + b.w * wb);
    }

    public static float Angle(Quaternion a, Quaternion b)
    {
        float dot = Mathf.Min(MathF.Abs(Dot(a, b)), 1f);
        return dot > 0.999999f ? 0f : MathF.Acos(dot) * 2f * Mathf.Rad2Deg;
    }

    public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta)
    {
        float angle = Angle(from, to);
        if (angle == 0f) return to;
        return SlerpUnclamped(from, to, Mathf.Min(1f, maxDegreesDelta / angle));
    }

    public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection)
    {
        var a = fromDirection.normalized;
        var b = toDirection.normalized;
        float d = Vector3.Dot(a, b);
        if (d > 0.999999f) return identity;
        if (d < -0.999999f)
        {
            var axis = Vector3.Cross(Vector3.right, a);
            if (axis.sqrMagnitude < 1e-6f) axis = Vector3.Cross(Vector3.up, a);
            return AngleAxis(180f, axis.normalized);
        }
        var c = Vector3.Cross(a, b);
        return Normalize(new Quaternion(c.x, c.y, c.z, 1f + d));
    }

    public void SetFromToRotation(Vector3 fromDirection, Vector3 toDirection) => this = FromToRotation(fromDirection, toDirection);

    public static Quaternion LookRotation(Vector3 forward) => LookRotation(forward, Vector3.up);

    public static Quaternion LookRotation(Vector3 forward, Vector3 upwards)
    {
        float fm = forward.magnitude;
        if (fm < 1e-6f) return identity;
        var f = forward / fm;
        var r = Vector3.Cross(upwards, f);
        if (r.sqrMagnitude < 1e-12f)
        {
            r = Vector3.Cross(Vector3.right, f);
            if (r.sqrMagnitude < 1e-12f) r = Vector3.Cross(Vector3.up, f);
        }
        r = r.normalized;
        var u = Vector3.Cross(f, r);
        return FromBasis(r, u, f);
    }

    public void SetLookRotation(Vector3 view) => this = LookRotation(view, Vector3.up);

    public void SetLookRotation(Vector3 view, Vector3 up) => this = LookRotation(view, up);

    // Rotation matrix with columns r (right), u (up), f (forward) converted to a quaternion.
    static Quaternion FromBasis(Vector3 r, Vector3 u, Vector3 f)
    {
        float m00 = r.x;
        float m10 = r.y;
        float m20 = r.z;
        float m01 = u.x;
        float m11 = u.y;
        float m21 = u.z;
        float m02 = f.x;
        float m12 = f.y;
        float m22 = f.z;
        float trace = m00 + m11 + m22;
        if (trace > 0f)
        {
            float s = MathF.Sqrt(trace + 1f) * 2f;
            return new Quaternion((m21 - m12) / s, (m02 - m20) / s, (m10 - m01) / s, 0.25f * s);
        }
        if (m00 > m11 && m00 > m22)
        {
            float s = MathF.Sqrt(1f + m00 - m11 - m22) * 2f;
            return new Quaternion(0.25f * s, (m01 + m10) / s, (m02 + m20) / s, (m21 - m12) / s);
        }
        if (m11 > m22)
        {
            float s = MathF.Sqrt(1f + m11 - m00 - m22) * 2f;
            return new Quaternion((m01 + m10) / s, 0.25f * s, (m12 + m21) / s, (m02 - m20) / s);
        }
        else
        {
            float s = MathF.Sqrt(1f + m22 - m00 - m11) * 2f;
            return new Quaternion((m02 + m20) / s, (m12 + m21) / s, 0.25f * s, (m10 - m01) / s);
        }
    }

    public bool Equals(Quaternion other) => x.Equals(other.x) && y.Equals(other.y) && z.Equals(other.z) && w.Equals(other.w);
    public override bool Equals(object? obj) => obj is Quaternion other && Equals(other);
    public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
    public override string ToString() => ToString(null, null);
    public string ToString(string? format) => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format)) format = "F5";
        return "(" + x.ToString(format, formatProvider) + ", " + y.ToString(format, formatProvider) + ", " + z.ToString(format, formatProvider) + ", " + w.ToString(format, formatProvider) + ")";
    }
}
