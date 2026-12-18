namespace EpisodeEngine;

public static class Time
{
    static float s_timeScale = 1f;

    public static float deltaTime { get; private set; }
    public static float unscaledDeltaTime { get; private set; }
    public static float time { get; private set; }
    public static float unscaledTime { get; private set; }
    public static float fixedDeltaTime { get; set; } = 0.02f;
    public static int frameCount { get; private set; }
    public static float realtimeSinceStartup => unscaledTime;

    public static float timeScale
    {
        get => s_timeScale;
        set => s_timeScale = value < 0f ? 0f : value;
    }

    internal static void Advance(float dt)
    {
        unscaledDeltaTime = dt;
        deltaTime = dt * s_timeScale;
        unscaledTime += dt;
        time += deltaTime;
        frameCount++;
    }

    internal static void Reset()
    {
        deltaTime = 0f;
        unscaledDeltaTime = 0f;
        time = 0f;
        unscaledTime = 0f;
        frameCount = 0;
    }
}
