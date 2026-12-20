#pragma once

#include <filesystem>
#include <string>

namespace episode {

// Hosts CoreCLR inside the native process (hostfxr) and forwards to the managed
// EpisodeEngine.ScriptHost entry points. v0.1: Windows x64 only; other platforms
// get a stub whose Initialize() returns false.
class DotNetHost {
public:
    DotNetHost() = default;
    DotNetHost(const DotNetHost&) = delete;
    DotNetHost& operator=(const DotNetHost&) = delete;
    ~DotNetHost() { Shutdown(); }

    // managedDir must contain EpisodeEngine.Core.dll and EpisodeEngine.Core.runtimeconfig.json.
    // Passes the native scene function table (NativeApi) to the managed side.
    bool Initialize(const std::filesystem::path& managedDir);
    bool LoadScripts(const std::filesystem::path& scriptsDll);
    bool SpawnScript(const std::wstring& typeName);
    // Loads an assembly into the Core load context and calls its static Connect(nint nativeApi, nint moduleApi).
    bool LoadHostModule(const std::filesystem::path& assembly, const wchar_t* typeName,
                        const void* nativeApi, void* moduleApi);
    void BeginPlay();
    void Tick(float deltaSeconds);
    void EndPlay();
    void Shutdown();

    bool IsReady() const { return m_ready; }
    const std::string& LastError() const { return m_error; }

private:
    using InitFn = int (*)(const void*);
    using PathFn = int (*)(const wchar_t*);
    using ModuleFn = int (*)(const wchar_t*, const wchar_t*, const void*, void*);
    using VoidFn = void (*)();
    using TickFn = void (*)(float);

    bool m_ready = false;
    std::string m_error;
    InitFn m_initialize = nullptr;
    PathFn m_loadScripts = nullptr;
    PathFn m_spawnScript = nullptr;
    ModuleFn m_loadHostModule = nullptr;
    VoidFn m_beginPlay = nullptr;
    TickFn m_tick = nullptr;
    VoidFn m_endPlay = nullptr;
    VoidFn m_shutdown = nullptr;
};

} // namespace episode
