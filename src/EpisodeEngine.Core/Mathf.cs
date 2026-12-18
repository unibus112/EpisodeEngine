using System;

namespace EpisodeEngine;

public static class Mathf
{
    public const float PI = MathF.PI;
    public const float Infinity = float.PositiveInfinity;
    public const float NegativeInfinity = float.NegativeInfinity;
    public const float Deg2Rad = MathF.PI / 180f;
    public const float Rad2Deg = 180f / MathF.PI;
    public static readonly float Epsilon = float.Epsilon;

    public static float Sin(float f) => MathF.Sin(f);
    public static float Cos(float f) => MathF.Cos(f);
    public static float Tan(float f) => MathF.Tan(f);
    public static float Asin(float f) => MathF.Asin(f);
    public static float Acos(float f) => MathF.Acos(f);
    public static float Atan(float f) => MathF.Atan(f);
    public static float Atan2(float y, float x) => MathF.Atan2(y, x);
    public static float Sqrt(float f) => MathF.Sqrt(f);
    public static float Abs(float f) => MathF.Abs(f);
    public static int Abs(int value) => Math.Abs(value);
    public static float Pow(float f, float p) => MathF.Pow(f, p);
    public static float Exp(float power) => MathF.Exp(power);
    public static float Log(float f) => MathF.Log(f);
    public static float Log(float f, float p) => (float)Math.Log(f, p);
    public static float Log10(float f) => MathF.Log10(f);
    public static float Ceil(float f) => MathF.Ceiling(f);
    public static float Floor(float f) => MathF.Floor(f);
    public static float Round(float f) => MathF.Round(f);
    public static int CeilToInt(float f) => (int)MathF.Ceiling(f);
    public static int FloorToInt(float f) => (int)MathF.Floor(f);
    public static int RoundToInt(float f) => (int)MathF.Round(f);
    public static float Sign(float f) => f >= 0f ? 1f : -1f;

    public static float Min(float a, float b) => a < b ? a : b;
    public static int Min(int a, int b) => a < b ? a : b;
    public static float Max(float a, float b) => a > b ? a : b;
    public static int Max(int a, int b) => a > b ? a : b;

    public static float Min(params float[] values)
    {
        if (values.Length == 0) return 0f;
        float m = values[0];
        for (int i = 1; i < values.Length; i++) if (values[i] < m) m = values[i];
        return m;
    }

    public static float Max(params float[] values)
    {
        if (values.Length == 0) return 0f;
        float m = values[0];
        for (int i = 1; i < values.Length; i++) if (values[i] > m) m = values[i];
        return m;
    }

    public static float Clamp(float value, float min, float max) => value < min ? min : (value > max ? max : value);
    public static int Clamp(int value, int min, int max) => value < min ? min : (value > max ? max : value);
    public static float Clamp01(float value) => value < 0f ? 0f : (value > 1f ? 1f : value);

    public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);
    public static float LerpUnclamped(float a, float b, float t) => a + (b - a) * t;

    public static float LerpAngle(float a, float b, float t)
    {
        float delta = Repeat(b - a, 360f);
        if (delta > 180f) delta -= 360f;
        return a + delta * Clamp01(t);
    }

    public static float InverseLerp(float a, float b, float value) => a != b ? Clamp01((value - a) / (b - a)) : 0f;

    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (Abs(target - current) <= maxDelta) return target;
        return current + Sign(target - current) * maxDelta;
    }

    public static float MoveTowardsAngle(float current, float target, float maxDelta)
    {
        float deltaAngle = DeltaAngle(current, target);
        if (-maxDelta < deltaAngle && deltaAngle < maxDelta) return target;
        target = current + deltaAngle;
        return MoveTowards(current, target, maxDelta);
    }

    public static float SmoothStep(float from, float to, float t)
    {
        t = Clamp01(t);
        t = -2f * t * t * t + 3f * t * t;
        return to * t + from * (1f - t);
    }

    public static float Repeat(float t, float length) => Clamp(t - Floor(t / length) * length, 0f, length);

    public static float PingPong(float t, float length)
    {
        t = Repeat(t, length * 2f);
        return length - Abs(t - length);
    }

    public static float DeltaAngle(float current, float target)
    {
        float delta = Repeat(target - current, 360f);
        if (delta > 180f) delta -= 360f;
        return delta;
    }

    public static bool Approximately(float a, float b)
        => Abs(b - a) < Max(0.000001f * Max(Abs(a), Abs(b)), Epsilon * 8f);

    public static bool IsPowerOfTwo(int value) => value > 0 && (value & (value - 1)) == 0;

    public static int NextPowerOfTwo(int value)
    {
        if (value <= 1) return 1;
        int p = 1;
        while (p < value) p <<= 1;
        return p;
    }

    public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime)
        => SmoothDamp(current, target, ref currentVelocity, smoothTime, Infinity, Time.deltaTime);

    public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed)
        => SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, Time.deltaTime);

    public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
    {
        smoothTime = Max(0.0001f, smoothTime);
        float omega = 2f / smoothTime;
        float x = omega * deltaTime;
        float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
        float change = current - target;
        float originalTo = target;
        float maxChange = maxSpeed * smoothTime;
        change = Clamp(change, -maxChange, maxChange);
        target = current - change;
        float temp = (currentVelocity + omega * change) * deltaTime;
        currentVelocity = (currentVelocity - omega * temp) * exp;
        float output = target + (change + temp) * exp;
        if (originalTo - current > 0f == output > originalTo)
        {
            output = originalTo;
            currentVelocity = deltaTime > 0f ? (output - originalTo) / deltaTime : 0f;
        }
        return output;
    }
}
