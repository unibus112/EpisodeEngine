// Sandbox v0.1: window + GL clear + CoreCLR script host.
// Usage: sandbox [path/to/GameScripts.dll] [ScriptTypeName]
#include <SDL3/SDL.h>
#include <SDL3/SDL_main.h>

#include <cmath>
#include <filesystem>
#include <string>

#include "episode/DotNetHost.hpp"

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

#ifdef __EMSCRIPTEN__
    if (!app.running) {
        emscripten_cancel_main_loop();
        Shutdown(app);
        return;
    }
#endif

    Uint64 now = SDL_GetTicksNS();
    float dt = static_cast<float>(static_cast<double>(now - app.lastNs) * 1e-9);
    app.lastNs = now;
    app.host.Tick(dt);

    float t = static_cast<float>(static_cast<double>(now) * 1e-9);
    glClearColor(0.10f, 0.25f + 0.15f * std::sin(t), 0.35f, 1.0f);
    glClear(GL_COLOR_BUFFER_BIT);
    SDL_GL_SwapWindow(app.window);
}

int main(int argc, char** argv) {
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
    app.window = SDL_CreateWindow("Episode Sandbox", 1280, 720, SDL_WINDOW_OPENGL | SDL_WINDOW_RESIZABLE);
    if (app.window) app.context = SDL_GL_CreateContext(app.window);
    if (!app.context) {
        SDL_Log("Window/GL context: %s", SDL_GetError());
        Shutdown(app);
        return 1;
    }

#ifndef __EMSCRIPTEN__
    const char* basePath = SDL_GetBasePath();
    std::filesystem::path managedDir = std::filesystem::path(basePath ? basePath : "") / "managed";
    if (app.host.Initialize(managedDir)) {
        if (argc > 1 && !app.host.LoadScripts(argv[1])) SDL_Log("LoadScripts failed: %s", argv[1]);
        if (argc > 2 && !app.host.SpawnScript(std::filesystem::path(argv[2]).wstring()))
            SDL_Log("SpawnScript failed: %s", argv[2]);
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
