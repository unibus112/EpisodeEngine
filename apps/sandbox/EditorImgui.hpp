#pragma once

#include <SDL3/SDL.h>
#include <imgui.h>
#include <imgui_impl_opengl3.h>
#include <imgui_impl_sdl3.h>

namespace episode {

// Field order must match EpisodeEngine.Editor.ImGuiApi (C#). Strings are UTF-8, booleans are int.
struct ImGuiApi {
    int (*begin)(const char*, int*);
    void (*end)();
    int (*beginMainMenuBar)();
    void (*endMainMenuBar)();
    int (*beginMenu)(const char*);
    void (*endMenu)();
    int (*menuItem)(const char*);
    void (*text)(const char*);
    int (*button)(const char*);
    int (*checkbox)(const char*, int*);
    int (*dragFloat)(const char*, float*, float);
    int (*dragFloat3)(const char*, float*, float);
    int (*inputText)(const char*, char*, int);
    int (*selectable)(const char*, int);
    void (*separator)();
    void (*sameLine)();
};

// Filled by EpisodeEngine.Editor.EditorHost.Connect.
struct EditorModuleApi {
    int (*loadScripts)(const wchar_t*) = nullptr;
    void (*draw)() = nullptr;
    void (*shutdown)() = nullptr;
};

inline const ImGuiApi kImGuiApi{
    [](const char* title, int* opened) -> int {
        bool open = *opened != 0;
        const bool visible = ImGui::Begin(title, &open);
        *opened = open ? 1 : 0;
        return visible ? 1 : 0;
    },
    [] { ImGui::End(); },
    []() -> int { return ImGui::BeginMainMenuBar() ? 1 : 0; },
    [] { ImGui::EndMainMenuBar(); },
    [](const char* label) -> int { return ImGui::BeginMenu(label) ? 1 : 0; },
    [] { ImGui::EndMenu(); },
    [](const char* label) -> int { return ImGui::MenuItem(label) ? 1 : 0; },
    [](const char* value) { ImGui::TextUnformatted(value); },
    [](const char* label) -> int { return ImGui::Button(label) ? 1 : 0; },
    [](const char* label, int* value) -> int {
        bool checked = *value != 0;
        const bool changed = ImGui::Checkbox(label, &checked);
        *value = checked ? 1 : 0;
        return changed ? 1 : 0;
    },
    [](const char* label, float* value, float speed) -> int { return ImGui::DragFloat(label, value, speed) ? 1 : 0; },
    [](const char* label, float* value, float speed) -> int { return ImGui::DragFloat3(label, value, speed) ? 1 : 0; },
    [](const char* label, char* buffer, int capacity) -> int {
        return ImGui::InputText(label, buffer, static_cast<size_t>(capacity)) ? 1 : 0;
    },
    [](const char* label, int selected) -> int { return ImGui::Selectable(label, selected != 0) ? 1 : 0; },
    [] { ImGui::Separator(); },
    [] { ImGui::SameLine(); },
};

class EditorImgui {
public:
    bool Initialize(SDL_Window* window, SDL_GLContext context) {
        IMGUI_CHECKVERSION();
        ImGui::CreateContext();
        ImGuiIO& io = ImGui::GetIO();
        io.ConfigFlags |= ImGuiConfigFlags_DockingEnable;
#ifdef __EMSCRIPTEN__
        io.IniFilename = nullptr;
        constexpr const char* glsl = "#version 300 es";
#else
        constexpr const char* glsl = "#version 330 core";
#endif
        m_platform = ImGui_ImplSDL3_InitForOpenGL(window, context);
        if (m_platform) m_renderer = ImGui_ImplOpenGL3_Init(glsl);
        if (m_renderer) return true;
        Shutdown();
        return false;
    }

    void ProcessEvent(const SDL_Event& event) {
        if (m_platform) ImGui_ImplSDL3_ProcessEvent(&event);
    }

    // NewFrame -> managed OnGUI -> Render -> RenderDrawData.
    void Draw(const EditorModuleApi& module) {
        if (!m_renderer) return;
        ImGui_ImplOpenGL3_NewFrame();
        ImGui_ImplSDL3_NewFrame();
        ImGui::NewFrame();
        ImGui::DockSpaceOverViewport(0, ImGui::GetMainViewport(), ImGuiDockNodeFlags_PassthruCentralNode);
        if (module.draw) {
            module.draw();
        } else if (ImGui::Begin("Episode Sandbox")) {
            ImGui::TextUnformatted("Managed editor is not connected.");
            ImGui::End();
        } else {
            ImGui::End();
        }
        ImGui::Render();
        ImGui_ImplOpenGL3_RenderDrawData(ImGui::GetDrawData());
    }

    void Shutdown() {
        if (m_renderer) ImGui_ImplOpenGL3_Shutdown();
        if (m_platform) ImGui_ImplSDL3_Shutdown();
        if (ImGui::GetCurrentContext()) ImGui::DestroyContext();
        m_renderer = false;
        m_platform = false;
    }

private:
    bool m_platform = false;
    bool m_renderer = false;
};

} // namespace episode
