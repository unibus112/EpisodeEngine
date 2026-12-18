using System;

namespace EpisodeEngine;

// Field names are mRC (row, column), same as Unity. Memory order is column-major.
public struct Matrix4x4 : IEquatable<Matrix4x4>
{
    public float m00;
    public float m10;
    public float m20;
    public float m30;
    public float m01;
    public float m11;
    public float m21;
    public float m31;
    public float m02;
    public float m12;
    public float m22;
    public float m32;
    public float m03;
    public float m13;
    public float m23;
    public float m33;

    public float this[int index]
    {
        get => index switch
        {
            0 => m00, 1 => m10, 2 => m20, 3 => m30,
            4 => m01, 5 => m11, 6 => m21, 7 => m31,
            8 => m02, 9 => m12, 10 => m22, 11 => m32,
            12 => m03, 13 => m13, 14 => m23, 15 => m33,
            _ => throw new IndexOutOfRangeException("Invalid matrix index!")
        };
        set
        {
            switch (index)
            {
                case 0: m00 = value; break;
                case 1: m10 = value; break;
                case 2: m20 = value; break;
                case 3: m30 = value; break;
                case 4: m01 = value; break;
                case 5: m11 = value; break;
                case 6: m21 = value; break;
                case 7: m31 = value; break;
                case 8: m02 = value; break;
                case 9: m12 = value; break;
                case 10: m22 = value; break;
                case 11: m32 = value; break;
                case 12: m03 = value; break;
                case 13: m13 = value; break;
                case 14: m23 = value; break;
                case 15: m33 = value; break;
                default: throw new IndexOutOfRangeException("Invalid matrix index!");
            }
        }
    }

    public float this[int row, int column]
    {
        get => this[row + column * 4];
        set => this[row + column * 4] = value;
    }

    public static Matrix4x4 zero => default;

    public static Matrix4x4 identity
    {
        get
        {
            var m = default(Matrix4x4);
            m.m00 = 1f;
            m.m11 = 1f;
            m.m22 = 1f;
            m.m33 = 1f;
            return m;
        }
    }

    public Vector4 GetColumn(int index) => new(this[0, index], this[1, index], this[2, index], this[3, index]);
    public Vector4 GetRow(int index) => new(this[index, 0], this[index, 1], this[index, 2], this[index, 3]);

    public void SetColumn(int index, Vector4 column)
    {
        this[0, index] = column.x;
        this[1, index] = column.y;
        this[2, index] = column.z;
        this[3, index] = column.w;
    }

    public void SetRow(int index, Vector4 row)
    {
        this[index, 0] = row.x;
        this[index, 1] = row.y;
        this[index, 2] = row.z;
        this[index, 3] = row.w;
    }

    public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
    {
        var r = default(Matrix4x4);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                float s = 0f;
                for (int k = 0; k < 4; k++) s += a[row, k] * b[k, col];
                r[row, col] = s;
            }
        }
        return r;
    }

    public static Vector4 operator *(Matrix4x4 m, Vector4 v) => new(
        m.m00 * v.x + m.m01 * v.y + m.m02 * v.z + m.m03 * v.w,
        m.m10 * v.x + m.m11 * v.y + m.m12 * v.z + m.m13 * v.w,
        m.m20 * v.x + m.m21 * v.y + m.m22 * v.z + m.m23 * v.w,
        m.m30 * v.x + m.m31 * v.y + m.m32 * v.z + m.m33 * v.w);

    public static bool operator ==(Matrix4x4 a, Matrix4x4 b)
    {
        for (int i = 0; i < 16; i++) if (a[i] != b[i]) return false;
        return true;
    }

    public static bool operator !=(Matrix4x4 a, Matrix4x4 b) => !(a == b);

    public Vector3 MultiplyPoint3x4(Vector3 point) => new(
        m00 * point.x + m01 * point.y + m02 * point.z + m03,
        m10 * point.x + m11 * point.y + m12 * point.z + m13,
        m20 * point.x + m21 * point.y + m22 * point.z + m23);

    public Vector3 MultiplyPoint(Vector3 point)
    {
        var r = MultiplyPoint3x4(point);
        float w = m30 * point.x + m31 * point.y + m32 * point.z + m33;
        if (Mathf.Abs(w) > 1e-7f) return r / w;
        return new Vector3(0f, 0f, 0f);
    }

    public Vector3 MultiplyVector(Vector3 vector) => new(
        m00 * vector.x + m01 * vector.y + m02 * vector.z,
        m10 * vector.x + m11 * vector.y + m12 * vector.z,
        m20 * vector.x + m21 * vector.y + m22 * vector.z);

    public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s)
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
        var m = default(Matrix4x4);
        m.m00 = (1f - (yy + zz)) * s.x;
        m.m10 = (xy + wz) * s.x;
        m.m20 = (xz - wy) * s.x;
        m.m01 = (xy - wz) * s.y;
        m.m11 = (1f - (xx + zz)) * s.y;
        m.m21 = (yz + wx) * s.y;
        m.m02 = (xz + wy) * s.z;
        m.m12 = (yz - wx) * s.z;
        m.m22 = (1f - (xx + yy)) * s.z;
        m.m03 = pos.x;
        m.m13 = pos.y;
        m.m23 = pos.z;
        m.m33 = 1f;
        return m;
    }

    public static Matrix4x4 Translate(Vector3 vector) => TRS(vector, Quaternion.identity, Vector3.one);
    public static Matrix4x4 Rotate(Quaternion q) => TRS(Vector3.zero, q, Vector3.one);
    public static Matrix4x4 Scale(Vector3 vector) => TRS(Vector3.zero, Quaternion.identity, vector);

    public Matrix4x4 transpose
    {
        get
        {
            var r = default(Matrix4x4);
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 4; col++)
                    r[row, col] = this[col, row];
            return r;
        }
    }

    public Matrix4x4 inverse
    {
        get
        {
            var a = new double[4, 8];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    a[i, j] = this[i, j];
                    a[i, 4 + j] = i == j ? 1.0 : 0.0;
                }
            }
            for (int c = 0; c < 4; c++)
            {
                int p = c;
                for (int r = c + 1; r < 4; r++)
                    if (Math.Abs(a[r, c]) > Math.Abs(a[p, c])) p = r;
                if (Math.Abs(a[p, c]) < 1e-12) return zero;
                if (p != c)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        double tmp = a[c, j];
                        a[c, j] = a[p, j];
                        a[p, j] = tmp;
                    }
                }
                double d = a[c, c];
                for (int j = 0; j < 8; j++) a[c, j] /= d;
                for (int r = 0; r < 4; r++)
                {
                    if (r == c) continue;
                    double f = a[r, c];
                    if (f == 0.0) continue;
                    for (int j = 0; j < 8; j++) a[r, j] -= f * a[c, j];
                }
            }
            var result = default(Matrix4x4);
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    result[i, j] = (float)a[i, 4 + j];
            return result;
        }
    }

    public bool isIdentity => this == identity;

    public Vector3 lossyScale => new(((Vector3)GetColumn(0)).magnitude, ((Vector3)GetColumn(1)).magnitude, ((Vector3)GetColumn(2)).magnitude);

    public Quaternion rotation => Quaternion.LookRotation((Vector3)GetColumn(2), (Vector3)GetColumn(1));

    public bool Equals(Matrix4x4 other) => this == other;
    public override bool Equals(object? obj) => obj is Matrix4x4 other && this == other;
    public override int GetHashCode() => GetColumn(0).GetHashCode() ^ (GetColumn(1).GetHashCode() << 2) ^ (GetColumn(2).GetHashCode() >> 2) ^ (GetColumn(3).GetHashCode() >> 1);

    public override string ToString()
        => GetRow(0).ToString("F5") + "\n" + GetRow(1).ToString("F5") + "\n" + GetRow(2).ToString("F5") + "\n" + GetRow(3).ToString("F5");
}
