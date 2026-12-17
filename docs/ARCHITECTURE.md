# EpisodeEngine architecture

EpisodeEngine is a C++ engine with a Unity-style C# scripting layer (CoreCLR).

## Processes

| Binary | Role |
|---|---|
| `Sandbox` | Authoring tool: project, scene, Inspector, Play/Stop, Build menu (v0.1: window + script host only) |
| `GamePlayer` | Shipped runtime without editor UI (planned) |

## Managed class hierarchy

```text
System.Object
  EpisodeEngine.Object          name, GetInstanceID, Destroy, DestroyImmediate, == null semantics
    GameObject                  AddComponent/GetComponent*, SetActive, activeSelf/activeInHierarchy
    Component                   gameObject, transform, GetComponent*, TryGetComponent
      Transform                 local position/euler/scale, parent/children (local space only in v0.1)
      Behaviour                 enabled, isActiveAndEnabled
        PlayBehaviour           MonoBehaviour equivalent: Awake, OnEnable, Start, Update, LateUpdate, OnDisable, OnDestroy
```

Upper layers (`Object`, `Component`, `Behaviour`) intentionally match the names and behaviour of the
Unity equivalents. `PlayBehaviour` is the engine's own name for `MonoBehaviour`.

## Native/managed boundary

The C++ host (`engine/src/DotNetHost.cpp`) starts CoreCLR with `hostfxr` and obtains function pointers to
`[UnmanagedCallersOnly]` methods on `EpisodeEngine.ScriptHost`: `Initialize`, `LoadScripts`,
`SpawnScript`, `BeginPlay`, `Tick`, `EndPlay`, `Shutdown`. Project scripts are loaded into a collectible
`AssemblyLoadContext`; `EpisodeEngine.Core` is shared with the default context.

## Roadmap

1. Native scene data + `Transform` backed by C++ (world space).
2. Scene serialization (script asset ID + `[SerializeField]` values).
3. GLB import, `MeshRenderer`, RHI with OpenGL/WebGL2 then D3D11/D3D12.
4. Sandbox editor UI (Hierarchy, Inspector, Project, Console), Play/Stop snapshot restore.
5. `GamePlayer` + Build menu (Windows, Web).
6. Web: .NET WebAssembly target for the same C# API.
