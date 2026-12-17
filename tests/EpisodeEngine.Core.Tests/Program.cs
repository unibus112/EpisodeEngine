using System;
using System.Collections.Generic;
using EpisodeEngine;

sealed class Probe : PlayBehaviour
{
    public static readonly List<string> Calls = new();

    protected override void Awake() => Calls.Add("Awake");
    protected override void OnEnable() => Calls.Add("OnEnable");
    protected override void Start() => Calls.Add("Start");
    protected override void Update() => Calls.Add("Update");
    protected override void OnDisable() => Calls.Add("OnDisable");
    protected override void OnDestroy() => Calls.Add("OnDestroy");
}

static class Program
{
    static int s_failures;

    static void Check(bool ok, string name)
    {
        var tag = ok ? "PASS" : "FAIL";
        Console.WriteLine(tag + ": " + name);
        if (!ok) s_failures++;
    }

    static void Begin()
    {
        EpisodeRuntime.EndPlay();
        Probe.Calls.Clear();
        EpisodeRuntime.BeginPlay();
    }

    static string Calls() => string.Join(",", Probe.Calls);

    static int Main()
    {
        Begin();
        var go = new GameObject("A");
        go.AddComponent<Probe>();
        EpisodeRuntime.Tick(0.016f);
        Check(Calls() == "Awake,OnEnable,Start,Update", "lifecycle order Awake,OnEnable,Start,Update");

        Begin();
        var parent = new GameObject("Parent");
        var child = new GameObject("Child");
        child.transform.parent = parent.transform;
        var probe = child.AddComponent<Probe>();
        parent.SetActive(false);
        Check(probe.enabled && !probe.isActiveAndEnabled, "inactive parent: enabled stays true, isActiveAndEnabled false");
        Check(Probe.Calls.Contains("OnDisable"), "inactive parent triggers OnDisable");
        EpisodeRuntime.Tick(0.016f);
        Check(!Probe.Calls.Contains("Update"), "no Update while parent inactive");
        parent.SetActive(true);
        Check(probe.isActiveAndEnabled, "re-activating parent restores isActiveAndEnabled");

        Begin();
        var go2 = new GameObject("B");
        var probe2 = go2.AddComponent<Probe>();
        probe2.enabled = false;
        EpisodeRuntime.Tick(0.016f);
        Check(Calls() == "Awake,OnEnable,OnDisable", "disabled behaviour: Awake yes, Start/Update no");

        Begin();
        var go3 = new GameObject("C");
        go3.AddComponent<Probe>();
        EpisodeEngine.Object.Destroy(go3);
        Check(go3 != null, "Destroy is deferred until end of frame");
        EpisodeRuntime.Tick(0.016f);
        Check(go3 == null, "destroyed GameObject compares equal to null");
        Check(Probe.Calls.Contains("OnDestroy"), "OnDestroy called");

        EpisodeRuntime.EndPlay();
        Console.WriteLine(s_failures == 0 ? "All tests passed" : s_failures + " test(s) failed");
        return s_failures == 0 ? 0 : 1;
    }
}
