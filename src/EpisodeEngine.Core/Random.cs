using System;

namespace EpisodeEngine;

public static class Random
{
    static System.Random s_rng = new System.Random();

    public static void InitState(int seed) => s_rng = new System.Random(seed);

    public static int seed
    {
        set => s_rng = new System.Random(value);
    }

    public static float value => (float)s_rng.NextDouble();

    // Inclusive of both min and max.
    public static float Range(float minInclusive, float maxInclusive)
        => minInclusive + (maxInclusive - minInclusive) * value;

    // Max is exclusive, like Unity.
    public static int Range(int minInclusive, int maxExclusive)
        => minInclusive >= maxExclusive ? minInclusive : s_rng.Next(minInclusive, maxExclusive);

    public static Vector2 insideUnitCircle
    {
        get
        {
            while (true)
            {
                var v = new Vector2(Range(-1f, 1f), Range(-1f, 1f));
                if (v.sqrMagnitude <= 1f) return v;
            }
        }
    }

    public static Vector3 insideUnitSphere
    {
        get
        {
            while (true)
            {
                var v = new Vector3(Range(-1f, 1f), Range(-1f, 1f), Range(-1f, 1f));
                if (v.sqrMagnitude <= 1f) return v;
            }
        }
    }

    public static Vector3 onUnitSphere
    {
        get
        {
            while (true)
            {
                var v = insideUnitSphere;
                if (v.sqrMagnitude > 1e-6f) return v.normalized;
            }
        }
    }

    public static Quaternion rotation => Quaternion.Euler(Range(0f, 360f), Range(0f, 360f), Range(0f, 360f));
}
