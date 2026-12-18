namespace EpisodeEngine;

public static class Time
{
    public static float timeScale { get; set; } = 1f;
    public static float fixedDeltaTime { get; set; } = 0.02f;
    public static float maximumDeltaTime { get; set; } = 1f / 3f;

    public static float deltaTime { get; private set; }
    public static float unscaledDeltaTime { get; private set; }
    public static float time { get; private set; }
    public static float unscaledTime { get; private set; }
    public static float fixedTime { get; private set; }
    public static int frameCount { get; private set; }

    public static float realtimeSinceStartup => unscaledTime;
    public static float smoothDeltaTime => deltaTime;

    internal static void Advance(float realDelta)
    {
        unscaledDeltaTime = Mathf.Min(Mathf.Max(realDelta, 0f), maximumDeltaTime);
        deltaTime = unscaledDeltaTime * timeScale;
        time += deltaTime;
        unscaledTime += unscaledDeltaTime;
        frameCount++;
    }

    internal static void AdvanceFixed() => fixedTime += fixedDeltaTime;

    internal static void Reset()
    {
        deltaTime = 0f;
        unscaledDeltaTime = 0f;
        time = 0f;
        unscaledTime = 0f;
        fixedTime = 0f;
        frameCount = 0;
    }
}
