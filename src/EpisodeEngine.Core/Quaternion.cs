using System;

namespace EpisodeEngine;

public struct Quaternion : IEquatable<Quaternion>
{
    public const float kEpsilon = 0.000001F;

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
        get
        {
            switch (index)
            {
                case 0: return x;
                case 1: return y;
                case 2: return z;
                case 3: return w;
                default: throw new IndexOutOfRangeException("Invalid Quaternion index!");
            }
        }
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

    public static Quaternion identity => new Quaternion(0f, 0f, 0f, 1f);

    public void Set(float newX, float newY, float newZ, float newW)
    {
        x = newX;
        y = newY;
        z = newZ;
        w = newW;
    }

    public static Quaternion operator *(Quaternion lhs, Quaternion rhs) => new Quaternion(
        lhs.w * rhs.x + lhs.x * rhs.w + lhs.y * rhs.z - lhs.z * rhs.y,
        lhs.w * rhs.y + lhs.y * rhs.w + lhs.z * rhs.x - lhs.x * rhs.z,
        lhs.w * rhs.z + lhs.z * rhs.w + lhs.x * rhs.y - lhs.y * rhs.x,
        lhs.w * rhs.w - lhs.x * rhs.x - lhs.y * rhs.y - lhs.z * rhs.z);

    public static Vector3 operator *(Quaternion rotation, Vector3 point)
    {
        float x2 = rotation.x * 2f;
        float y2 = rotation.y * 2f;
        float z2 = rotation.z * 2f;
        float xx = rotation.x * x2;
        float yy = rotation.y * y2;
        float zz = rotation.z * z2;
        float xy = rotation.x * y2;
        float xz = rotation.x * z2;
        float yz = rotation.y * z2;
        float wx = rotation.w * x2;
        float wy = rotation.w * y2;
        float wz = rotation.w * z2;

        return new Vector3(
            (1f - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z,
            (xy + wz) * point.x + (1f - (xx + zz)) * point.y + (yz - wx) * point.z,
            (xz - wy) * point.x + (yz + wx) * point.y + (1f - (xx + yy)) * point.z);
    }

    public static bool operator ==(Quaternion lhs, Quaternion rhs) => Dot(lhs, rhs) > 1f - kEpsilon;
    public static bool operator !=(Quaternion lhs, Quaternion rhs) => !(lhs == rhs);

    public static float Dot(Quaternion a, Quaternion b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

    // Unity applies Euler rotations in Z, X, Y order: q = qY * qX * qZ.
    public static Quaternion Euler(float x, float y, float z)
    {
        float hx = x * Mathf.Deg2Rad * 0.5f;
        float hy = y * Mathf.Deg2Rad * 0.5f;
        float hz = z * Mathf.Deg2Rad * 0.5f;
        var qx = new Quaternion((float)Math.Sin(hx), 0f, 0f, (float)Math.Cos(hx));
        var qy = new Quaternion(0f, (float)Math.Sin(hy), 0f, (float)Math.Cos(hy));
        var qz = new Quaternion(0f, 0f, (float)Math.Sin(hz), (float)Math.Cos(hz));
        return qy * qx * qz;
    }

    public static Quaternion Euler(Vector3 euler) => Euler(euler.x, euler.y, euler.z);

    public Vector3 eulerAngles
    {
        get => ToEulerDegrees(this);
        set => this = Euler(value);
    }

    static Vector3 ToEulerDegrees(Quaternion input)
    {
        var q = Normalize(input);
        float m12 = 2f * (q.y * q.z - q.x * q.w);
        float ex;
        float ey;
        float ez;

        if (Mathf.Abs(m12) < 0.999999f)
        {
            ex = (float)Math.Asin(-m12);
            ey = (float)Math.Atan2(2f * (q.x * q.z + q.y * q.w), 1f - 2f * (q.x * q.x + q.y * q.y));
            ez = (float)Math.Atan2(2f * (q.x * q.y + q.z * q.w), 1f - 2f * (q.x * q.x + q.z * q.z));
        }
        else
        {
            ex = m12 < 0f ? Mathf.PI * 0.5f : -Mathf.PI * 0.5f;
            ey = (float)Math.Atan2(-2f * (q.x * q.z - q.y * q.w), 1f - 2f * (q.y * q.y + q.z * q.z));
            ez = 0f;
        }

        return new Vector3(WrapDegrees(ex * Mathf.Rad2Deg), WrapDegrees(ey * Mathf.Rad2Deg), WrapDegrees(ez * Mathf.Rad2Deg));
    }

    static float WrapDegrees(float angle)
    {
        if (angle < 0f) angle = angle > -1e-4f ? 0f : angle + 360f;
        if (angle >= 360f) angle -= 360f;
        return angle;
    }

    public static Quaternion AngleAxis(float angle, Vector3 axis)
    {
        var a = axis.normalized;
        float half = angle * Mathf.Deg2Rad * 0.5f;
        float s = (float)Math.Sin(half);
        return new Quaternion(a.x * s, a.y * s, a.z * s, (float)Math.Cos(half));
    }

    public void ToAngleAxis(out float angle, out Vector3 axis)
    {
        var q = Normalize(this);
        angle = 2f * (float)Math.Acos(Mathf.Clamp(q.w, -1f, 1f)) * Mathf.Rad2Deg;
        float s = Mathf.Sqrt(1f - q.w * q.w);
        axis = s < 1e-6f ? Vector3.right : new Vector3(q.x / s, q.y / s, q.z / s);
        if (angle > 180f)
        {
            angle = 360f - angle;
            axis = -axis;
        }
    }

    public static Quaternion Inverse(Quaternion rotation)
    {
        float n = Dot(rotation, rotation);
        if (n < Mathf.Epsilon) return identity;
        return new Quaternion(-rotation.x / n, -rotation.y / n, -rotation.z / n, rotation.w / n);
    }

    public static Quaternion Normalize(Quaternion q)
    {
        float mag = Mathf.Sqrt(Dot(q, q));
        if (mag < Mathf.Epsilon) return identity;
        return new Quaternion(q.x / mag, q.y / mag, q.z / mag, q.w / mag);
    }

    public void Normalize() => this = Normalize(this);

    public Quaternion normalized => Normalize(this);

    public static float Angle(Quaternion a, Quaternion b)
    {
        float dot = Mathf.Min(Mathf.Abs(Dot(a, b)), 1f);
        return dot > 1f - kEpsilon ? 0f : (float)Math.Acos(dot) * 2f * Mathf.Rad2Deg;
    }

    public static Quaternion Lerp(Quaternion a, Quaternion b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

    public static Quaternion LerpUnclamped(Quaternion a, Quaternion b, float t)
    {
        float sign = Dot(a, b) < 0f ? -1f : 1f;
        return Normalize(new Quaternion(
            a.x + t * (sign * b.x - a.x),
            a.y + t * (sign * b.y - a.y),
            a.z + t * (sign * b.z - a.z),
            a.w + t * (sign * b.w - a.w)));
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

        float theta0 = (float)Math.Acos(dot);
        float theta = theta0 * t;
        float sinTheta = (float)Math.Sin(theta);
        float sinTheta0 = (float)Math.Sin(theta0);
        float s0 = (float)Math.Cos(theta) - dot * sinTheta / sinTheta0;
        float s1 = sinTheta / sinTheta0;
        return new Quaternion(s0 * a.x + s1 * b.x, s0 * a.y + s1 * b.y, s0 * a.z + s1 * b.z, s0 * a.w + s1 * b.w);
    }

    public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta)
    {
        float angle = Angle(from, to);
        if (angle == 0f) return to;
        return SlerpUnclamped(from, to, Mathf.Min(1f, maxDegreesDelta / angle));
    }

    public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection)
    {
        var f = fromDirection.normalized;
        var t = toDirection.normalized;
        float dot = Vector3.Dot(f, t);
        if (dot > 0.999999f) return identity;
        if (dot < -0.999999f)
        {
            var axis = Vector3.Cross(Vector3.right, f);
            if (axis.sqrMagnitude < 1e-6f) axis = Vector3.Cross(Vector3.up, f);
            return AngleAxis(180f, axis);
        }
        var c = Vector3.Cross(f, t);
        return Normalize(new Quaternion(c.x, c.y, c.z, 1f + dot));
    }

    public static Quaternion LookRotation(Vector3 forward) => LookRotation(forward, Vector3.up);

    public static Quaternion LookRotation(Vector3 forward, Vector3 upwards)
    {
        var f = forward.normalized;
        if (f.sqrMagnitude < 0.5f) return identity;

        var r = Vector3.Cross(upwards, f);
        if (r.sqrMagnitude < 1e-12f) r = Vector3.Cross(Mathf.Abs(f.y) < 0.99f ? Vector3.up : Vector3.right, f);
        r = r.normalized;
        var u = Vector3.Cross(f, r);

        float m00 = r.x, m01 = u.x, m02 = f.x;
        float m10 = r.y, m11 = u.y, m12 = f.y;
        float m20 = r.z, m21 = u.z, m22 = f.z;
        float trace = m00 + m11 + m22;

        if (trace > 0f)
        {
            float s = Mathf.Sqrt(trace + 1f) * 2f;
            return new Quaternion((m21 - m12) / s, (m02 - m20) / s, (m10 - m01) / s, 0.25f * s);
        }
        if (m00 > m11 && m00 > m22)
        {
            float s = Mathf.Sqrt(1f + m00 - m11 - m22) * 2f;
            return new Quaternion(0.25f * s, (m01 + m10) / s, (m02 + m20) / s, (m21 - m12) / s);
        }
        if (m11 > m22)
        {
            float s = Mathf.Sqrt(1f + m11 - m00 - m22) * 2f;
            return new Quaternion((m01 + m10) / s, 0.25f * s, (m12 + m21) / s, (m02 - m20) / s);
        }
        {
            float s = Mathf.Sqrt(1f + m22 - m00 - m11) * 2f;
            return new Quaternion((m02 + m20) / s, (m12 + m21) / s, 0.25f * s, (m10 - m01) / s);
        }
    }

    public bool Equals(Quaternion other) => x == other.x && y == other.y && z == other.z && w == other.w;
    public override bool Equals(object? obj) => obj is Quaternion other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(x, y, z, w);
    public override string ToString() => $"({x:F5}, {y:F5}, {z:F5}, {w:F5})";
}
