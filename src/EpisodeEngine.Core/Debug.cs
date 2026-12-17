using System;

namespace EpisodeEngine;

public enum LogType { Log, Warning, Error }

public static class Debug
{
    /// <summary>The editor Console subscribes here. Without subscribers, output goes to stdout/stderr.</summary>
    public static event Action<LogType, string>? MessageLogged;

    public static void Log(object? message) => Write(LogType.Log, message);
    public static void LogWarning(object? message) => Write(LogType.Warning, message);
    public static void LogError(object? message) => Write(LogType.Error, message);

    static void Write(LogType type, object? message)
    {
        var text = message?.ToString() ?? "null";
        var handler = MessageLogged;
        if (handler is not null)
        {
            handler(type, text);
            return;
        }
        var writer = type == LogType.Error ? Console.Error : Console.Out;
        writer.WriteLine($"[{type}] {text}");
    }
}
