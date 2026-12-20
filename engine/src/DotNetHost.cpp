#include "episode/DotNetHost.hpp"

#include "episode/NativeScene.hpp"

#ifdef _WIN32

#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>

#include <cstring>
#include <cwchar>
#include <iterator>
#include <tuple>

namespace episode {
namespace {

using char_t = wchar_t;
using hostfxr_handle = void*;

struct hostfxr_initialize_parameters {
    size_t size;
    const char_t* host_path;
    const char_t* dotnet_root;
};

using hostfxr_init_fn = int(__cdecl*)(const char_t*, const hostfxr_initialize_parameters*, hostfxr_handle*);
using hostfxr_get_delegate_fn = int(__cdecl*)(hostfxr_handle, int, void**);
using hostfxr_close_fn = int(__cdecl*)(hostfxr_handle);
using load_assembly_fn = int(__stdcall*)(const char_t*, const char_t*, const char_t*, const char_t*, void*, void**);

constexpr int kLoadAssemblyAndGetFunctionPointer = 5; // hdt_load_assembly_and_get_function_pointer
const char_t* const kUnmanagedCallersOnly = reinterpret_cast<const char_t*>(-1);
const wchar_t* const kHostType = L"EpisodeEngine.ScriptHost, EpisodeEngine.Core";

std::wstring Env(const wchar_t* name) {
    wchar_t buffer[2048];
    DWORD n = GetEnvironmentVariableW(name, buffer, static_cast<DWORD>(std::size(buffer)));
    return (n > 0 && n < std::size(buffer)) ? std::wstring(buffer, n) : std::wstring();
}

std::tuple<int, int, int> ParseVersion(const std::wstring& text) {
    int part[3] = {0, 0, 0};
    const wchar_t* cursor = text.c_str();
    for (int i = 0; i < 3; ++i) {
        wchar_t* end = nullptr;
        part[i] = static_cast<int>(std::wcstol(cursor, &end, 10));
        if (end == cursor) break;
        cursor = end;
        if (*cursor == L'.') ++cursor;
        else break;
    }
    return {part[0], part[1], part[2]};
}

std::filesystem::path FindHostFxr() {
    std::filesystem::path root;
    std::wstring dotnetRoot = Env(L"DOTNET_ROOT");
    if (!dotnetRoot.empty()) {
        root = dotnetRoot;
    } else {
        std::wstring programFiles = Env(L"ProgramFiles");
        root = std::filesystem::path(programFiles.empty() ? L"C:/Program Files" : programFiles) / L"dotnet";
    }

    std::filesystem::path best;
    std::tuple<int, int, int> bestVersion{-1, -1, -1};
    std::error_code ec;
    for (const auto& entry : std::filesystem::directory_iterator(root / L"host" / L"fxr", ec)) {
        if (!entry.is_directory()) continue;
        auto candidate = entry.path() / L"hostfxr.dll";
        if (!std::filesystem::exists(candidate)) continue;
        auto version = ParseVersion(entry.path().filename().wstring());
        if (version > bestVersion) {
            bestVersion = version;
            best = candidate;
        }
    }
    return best;
}

template <class Fn>
bool Resolve(load_assembly_fn load, const std::wstring& assemblyPath, const char* method, Fn& out, std::string& error) {
    std::wstring wideMethod(method, method + std::strlen(method));
    void* pointer = nullptr;
    int rc = load(assemblyPath.c_str(), kHostType, wideMethod.c_str(), kUnmanagedCallersOnly, nullptr, &pointer);
    if (rc < 0 || pointer == nullptr) {
        error = std::string("Could not resolve managed entry point: ") + method;
        return false;
    }
    out = reinterpret_cast<Fn>(pointer);
    return true;
}

} // namespace

bool DotNetHost::Initialize(const std::filesystem::path& managedDir) {
    if (m_ready) return true;

    auto hostfxrPath = FindHostFxr();
    if (hostfxrPath.empty()) {
        m_error = "hostfxr.dll not found. Install the .NET runtime or set DOTNET_ROOT.";
        return false;
    }

    HMODULE lib = LoadLibraryW(hostfxrPath.c_str());
    if (!lib) {
        m_error = "LoadLibrary(hostfxr.dll) failed.";
        return false;
    }

    auto init = reinterpret_cast<hostfxr_init_fn>(GetProcAddress(lib, "hostfxr_initialize_for_runtime_config"));
    auto getDelegate = reinterpret_cast<hostfxr_get_delegate_fn>(GetProcAddress(lib, "hostfxr_get_runtime_delegate"));
    auto close = reinterpret_cast<hostfxr_close_fn>(GetProcAddress(lib, "hostfxr_close"));
    if (!init || !getDelegate || !close) {
        m_error = "hostfxr exports not found.";
        return false;
    }

    auto runtimeConfig = (managedDir / L"EpisodeEngine.Core.runtimeconfig.json").wstring();
    auto assemblyPath = (managedDir / L"EpisodeEngine.Core.dll").wstring();

    hostfxr_handle context = nullptr;
    int rc = init(runtimeConfig.c_str(), nullptr, &context);
    if (rc < 0 || context == nullptr) {
        m_error = "hostfxr_initialize_for_runtime_config failed. Is the matching .NET runtime installed? Expected: " + managedDir.string();
        if (context) close(context);
        return false;
    }

    void* loader = nullptr;
    rc = getDelegate(context, kLoadAssemblyAndGetFunctionPointer, &loader);
    close(context);
    if (rc < 0 || loader == nullptr) {
        m_error = "hostfxr_get_runtime_delegate failed.";
        return false;
    }

    auto load = reinterpret_cast<load_assembly_fn>(loader);
    if (!Resolve(load, assemblyPath, "Initialize", m_initialize, m_error) ||
        !Resolve(load, assemblyPath, "LoadScripts", m_loadScripts, m_error) ||
        !Resolve(load, assemblyPath, "SpawnScript", m_spawnScript, m_error) ||
        !Resolve(load, assemblyPath, "LoadHostModule", m_loadHostModule, m_error) ||
        !Resolve(load, assemblyPath, "BeginPlay", m_beginPlay, m_error) ||
        !Resolve(load, assemblyPath, "Tick", m_tick, m_error) ||
        !Resolve(load, assemblyPath, "EndPlay", m_endPlay, m_error) ||
        !Resolve(load, assemblyPath, "Shutdown", m_shutdown, m_error)) {
        return false;
    }

    if (m_initialize(GetNativeApi()) != 0) {
        m_error = "Managed ScriptHost.Initialize failed.";
        return false;
    }
    m_ready = true;
    return true;
}

#else // !_WIN32

namespace episode {

bool DotNetHost::Initialize(const std::filesystem::path&) {
    m_error = "CoreCLR hosting is implemented for Windows only in v0.1.";
    return false;
}

#endif

bool DotNetHost::LoadScripts(const std::filesystem::path& scriptsDll) {
    if (!m_ready) return false;
    return m_loadScripts(scriptsDll.wstring().c_str()) == 0;
}

bool DotNetHost::SpawnScript(const std::wstring& typeName) {
    if (!m_ready) return false;
    return m_spawnScript(typeName.c_str()) >= 0;
}

bool DotNetHost::LoadHostModule(const std::filesystem::path& assembly, const wchar_t* typeName,
                                const void* nativeApi, void* moduleApi) {
    if (!m_ready || !m_loadHostModule) return false;
    return m_loadHostModule(assembly.wstring().c_str(), typeName, nativeApi, moduleApi) == 0;
}

void DotNetHost::BeginPlay() {
    if (m_ready) m_beginPlay();
}

void DotNetHost::Tick(float deltaSeconds) {
    if (m_ready) m_tick(deltaSeconds);
}

void DotNetHost::EndPlay() {
    if (m_ready) m_endPlay();
}

void DotNetHost::Shutdown() {
    if (!m_ready) return;
    m_shutdown();
    m_ready = false;
}

} // namespace episode
