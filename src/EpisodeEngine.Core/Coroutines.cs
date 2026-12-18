using System;
using System.Collections;

namespace EpisodeEngine;

public class YieldInstruction { }

public sealed class Coroutine : YieldInstruction
{
    internal IEnumerator Routine = null!;
    internal object? Wait;
    internal float Remaining;
    internal bool Finished;
    internal int LastStepFrame;
    internal string? InvokeName;

    internal Coroutine() { }
}

public sealed class WaitForSeconds : YieldInstruction
{
    internal readonly float Seconds;

    public WaitForSeconds(float seconds) { Seconds = seconds; }
}

public sealed class WaitForEndOfFrame : YieldInstruction { }

public sealed class WaitForFixedUpdate : YieldInstruction { }

public abstract class CustomYieldInstruction : IEnumerator
{
    public abstract bool keepWaiting { get; }
    public object? Current => null;
    public bool MoveNext() => keepWaiting;
    public void Reset() { }
}

public sealed class WaitUntil : CustomYieldInstruction
{
    readonly Func<bool> _predicate;

    public WaitUntil(Func<bool> predicate) { _predicate = predicate; }

    public override bool keepWaiting => !_predicate();
}

public sealed class WaitWhile : CustomYieldInstruction
{
    readonly Func<bool> _predicate;

    public WaitWhile(Func<bool> predicate) { _predicate = predicate; }

    public override bool keepWaiting => _predicate();
}

public sealed class WaitForSecondsRealtime : CustomYieldInstruction
{
    float _waitUntil = -1f;

    public float waitTime { get; set; }

    public WaitForSecondsRealtime(float time) { waitTime = time; }

    public override bool keepWaiting
    {
        get
        {
            if (_waitUntil < 0f) _waitUntil = Time.unscaledTime + waitTime;
            bool wait = Time.unscaledTime < _waitUntil;
            if (!wait) _waitUntil = -1f;
            return wait;
        }
    }
}
