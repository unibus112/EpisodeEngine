# EpisodeEngine

Private work-in-progress C++ game engine with a Unity-style C# scripting API (CoreCLR).

- `src/EpisodeEngine.Core` - managed engine API (`PlayBehaviour`, `GameObject`, `Transform`, ...) and `ScriptHost`.
- `engine/` - native runtime library (`DotNetHost`: hostfxr / CoreCLR hosting).
- `apps/sandbox` - SDL3 + OpenGL (WebGL 2 via Emscripten) window that hosts the managed runtime.
- `tests/EpisodeEngine.Core.Tests` - dependency-free console tests for lifecycle semantics.
- `samples/Scripts` - example project scripts (`Rotate.cs`).

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Build and test (Windows, .NET 10 SDK, CMake 3.21+)

```bash
dotnet run --project tests/EpisodeEngine.Core.Tests

cmake -S . -B build
cmake --build build --config Debug
dotnet build samples/Scripts -c Release -o build/scripts
build/apps/sandbox/Debug/sandbox.exe build/scripts/GameScripts.dll Rotate
```

## Web (Emscripten)

```bash
emcmake cmake -S . -B build/web -G Ninja
cmake --build build/web
```

The web build renders through WebGL 2 only; managed scripting on the web is not wired up yet.

## Status

v0.1 scaffold. The code was written without a local compiler run; the first step on a dev machine is `dotnet run --project tests/EpisodeEngine.Core.Tests`.
