namespace EpisodeEngine;

public static class Time
{
    public static float deltaTime { get; private set; }
    public static float time { get; private set; }
    public static int frameCount { get; private set; }

    internal static void Advance(float dt)
    {
        deltaTime = dt;
        time += dt;
        frameCount++;
    }

    internal static void Reset()
    {
        deltaTime = 0f;
        time = 0f;
        frameCount = 0;
    }
}
