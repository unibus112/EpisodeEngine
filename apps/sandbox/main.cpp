// Sandbox v0.1: window + GL clear + CoreCLR script host.
// Usage: sandbox [GameScripts.dll] [ScriptTypeName] [--headless] [--frames N]
//   --headless  no window/GL; only runs the managed play loop (used by CI smoke test)
//   --frames N  exit after N frames (headless default: 5)
#include <SDL3/SDL.h>
#include <SDL3/SDL_main.h>

#include <cmath>
#include <cstdlib>
#include <filesystem>
#include <string>
#include <vector>

#include "episode/DotNetHost.hpp"
#include "episode/NativeScene.hpp"

#ifdef __EMSCRIPTEN__
#include <GLES3/gl3.h>
#include <emscripten/emscripten.h>
#else
#include <SDL3/SDL_opengl.h>
#endif

struct App {
    SDL_Window* window = nullptr;
    SDL_GLContext context = nullptr;
    bool running = true;
    Uint64 lastNs = 0;
    int frame = 0;
    int maxFrames = 0;
    episode::DotNetHost host;
};

static void Shutdown(App& app) {
    app.host.EndPlay();
    app.host.Shutdown();
    if (app.context) SDL_GL_DestroyContext(app.context);
    if (app.window) SDL_DestroyWindow(app.window);
    SDL_Quit();
}

static void Frame(void* data) {
    auto& app = *static_cast<App*>(data);
    SDL_Event event;
    while (SDL_PollEvent(&event)) {
        if (event.type == SDL_EVENT_QUIT) app.running = false;
    }

    Uint64 now = SDL_GetTicksNS();
    float dt = static_cast<float>(static_cast<double>(now - app.lastNs) * 1e-9);
    app.lastNs = now;
    app.host.Tick(dt);

    float t = static_cast<float>(static_cast<double>(now) * 1e-9);
    glClearColor(0.10f, 0.25f + 0.15f * std::sin(t), 0.35f, 1.0f);
    glClear(GL_COLOR_BUFFER_BIT);
    SDL_GL_SwapWindow(app.window);

    if (app.maxFrames > 0 && ++app.frame >= app.maxFrames) app.running = false;

#ifdef __EMSCRIPTEN__
    if (!app.running) {
        emscripten_cancel_main_loop();
        Shutdown(app);
    }
#endif
}

static std::filesystem::path ManagedDir() {
    const char* basePath = SDL_GetBasePath();
    return std::filesystem::path(basePath ? basePath : "") / "managed";
}

#ifndef __EMSCRIPTEN__
// Window-less run of the managed play loop. Exit codes: 2 host init, 3 LoadScripts, 4 SpawnScript.
static int RunHeadless(const std::vector<std::string>& positional, int frames) {
    episode::DotNetHost host;
    if (!host.Initialize(ManagedDir())) {
        SDL_Log("Host init failed: %s", host.LastError().c_str());
        return 2;
    }
    if (!positional.empty() && !host.LoadScripts(positional[0])) {
        SDL_Log("LoadScripts failed: %s", positional[0].c_str());
        return 3;
    }
    if (positional.size() > 1 && !host.SpawnScript(std::filesystem::path(positional[1]).wstring())) {
        SDL_Log("SpawnScript failed: %s", positional[1].c_str());
        return 4;
    }
    host.BeginPlay();
    for (int i = 0; i < frames; ++i) host.Tick(1.0f / 60.0f);
    episode::GlobalScene().Dump();
    host.EndPlay();
    host.Shutdown();
    SDL_Log("Headless run finished (%d frames)", frames);
    return 0;
}
#endif

int main(int argc, char** argv) {
    bool headless = false;
    int frames = 0;
    std::vector<std::string> positional;
    for (int i = 1; i < argc; ++i) {
        std::string arg = argv[i];
        if (arg == "--headless") headless = true;
        else if (arg == "--frames" && i + 1 < argc) frames = std::atoi(argv[++i]);
        else positional.push_back(arg);
    }

#ifndef __EMSCRIPTEN__
    if (headless) return RunHeadless(positional, frames > 0 ? frames : 5);
#endif

    if (!SDL_Init(SDL_INIT_VIDEO)) {
        SDL_Log("SDL_Init: %s", SDL_GetError());
        return 1;
    }

#ifdef __EMSCRIPTEN__
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_PROFILE_MASK, SDL_GL_CONTEXT_PROFILE_ES);
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MINOR_VERSION, 0);
#else
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_PROFILE_MASK, SDL_GL_CONTEXT_PROFILE_CORE);
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MINOR_VERSION, 3);
#endif
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MAJOR_VERSION, 3);

    static App app;
    app.maxFrames = frames;
    app.window = SDL_CreateWindow("Episode Sandbox", 1280, 720, SDL_WINDOW_OPENGL | SDL_WINDOW_RESIZABLE);
    if (app.window) app.context = SDL_GL_CreateContext(app.window);
    if (!app.context) {
        SDL_Log("Window/GL context: %s", SDL_GetError());
        Shutdown(app);
        return 1;
    }

#ifndef __EMSCRIPTEN__
    if (app.host.Initialize(ManagedDir())) {
        if (!positional.empty() && !app.host.LoadScripts(positional[0]))
            SDL_Log("LoadScripts failed: %s", positional[0].c_str());
        if (positional.size() > 1 && !app.host.SpawnScript(std::filesystem::path(positional[1]).wstring()))
            SDL_Log("SpawnScript failed: %s", positional[1].c_str());
        app.host.BeginPlay();
    } else {
        SDL_Log("Managed scripting disabled: %s", app.host.LastError().c_str());
    }
#endif

    app.lastNs = SDL_GetTicksNS();

#ifdef __EMSCRIPTEN__
    emscripten_set_main_loop_arg(Frame, &app, 0, 1);
#else
    SDL_GL_SetSwapInterval(1);
    while (app.running) Frame(&app);
    Shutdown(app);
#endif
    return 0;
}
