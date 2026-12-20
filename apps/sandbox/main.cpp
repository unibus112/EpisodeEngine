#include <SDL3/SDL.h>
#include <SDL3/SDL_main.h>
#include <cstdlib>
#include <filesystem>
#include <string>
#include <vector>
#include "EditorImgui.hpp"
#include "episode/DotNetHost.hpp"
#include "episode/NativeScene.hpp"
#ifdef __EMSCRIPTEN__
#include <GLES3/gl3.h>
#include <emscripten/emscripten.h>
#define GLSL "#version 300 es\nprecision highp float;\nprecision highp int;\n"
#else
#include <SDL3/SDL_opengl.h>
#include <SDL3/SDL_opengl_glext.h>
#define GLSL "#version 330 core\n"
#endif

#define GL_FUNCTIONS(X) \
    X(CreateShader, CREATESHADER) X(ShaderSource, SHADERSOURCE) \
    X(CompileShader, COMPILESHADER) X(GetShaderiv, GETSHADERIV) \
    X(GetShaderInfoLog, GETSHADERINFOLOG) X(DeleteShader, DELETESHADER) \
    X(CreateProgram, CREATEPROGRAM) X(AttachShader, ATTACHSHADER) \
    X(LinkProgram, LINKPROGRAM) X(GetProgramiv, GETPROGRAMIV) \
    X(GetProgramInfoLog, GETPROGRAMINFOLOG) X(DeleteProgram, DELETEPROGRAM) \
    X(GenVertexArrays, GENVERTEXARRAYS) X(BindVertexArray, BINDVERTEXARRAY) \
    X(DeleteVertexArrays, DELETEVERTEXARRAYS) X(UseProgram, USEPROGRAM) \
    X(GetUniformLocation, GETUNIFORMLOCATION) X(Uniform1f, UNIFORM1F) X(Uniform3f, UNIFORM3F)

namespace {
class BirpRenderer {
#ifdef __EMSCRIPTEN__
#define DECLARE(name, upper) decltype(&gl##name) name = &gl##name;
#else
#define DECLARE(name, upper) PFNGL##upper##PROC name = nullptr;
#endif
    GL_FUNCTIONS(DECLARE)
#undef DECLARE
    GLuint program = 0, vao = 0;
    GLint aspect = -1, position = -1, euler = -1, scale = -1;

    GLuint Compile(GLenum stage, const char* text) {
        const GLuint shader = CreateShader(stage);
        if (!shader) return 0;
        ShaderSource(shader, 1, &text, nullptr);
        CompileShader(shader);
        GLint ok = GL_FALSE;
        GetShaderiv(shader, GL_COMPILE_STATUS, &ok);
        if (ok) return shader;
        char log[2048]{};
        GetShaderInfoLog(shader, sizeof log, nullptr, log);
        SDL_Log("BiRP shader: %s", log);
        DeleteShader(shader);
        return 0;
    }

    void Draw(const episode::TransformData& t) {
        Uniform3f(position, t.position.x, t.position.y, t.position.z);
        Uniform3f(euler, t.euler.x, t.euler.y, t.euler.z);
        Uniform3f(scale, t.scale.x, t.scale.y, t.scale.z);
        glDrawArrays(GL_TRIANGLES, 0, 36);
    }

public:
    bool Initialize() {
#ifndef __EMSCRIPTEN__
#define LOAD(name, upper) \
        name = reinterpret_cast<decltype(name)>(SDL_GL_GetProcAddress("gl" #name)); \
        if (!name) { SDL_Log("BiRP: gl%s unavailable", #name); return false; }
        GL_FUNCTIONS(LOAD)
#undef LOAD
#endif
        const GLuint vs = Compile(GL_VERTEX_SHADER, GLSL R"(
uniform float aspect;
uniform vec3 position, euler, scale;
flat out vec3 faceColor;
const vec3 corners[8] = vec3[8](
    vec3(-.5,-.5,-.5), vec3(.5,-.5,-.5), vec3(.5,.5,-.5), vec3(-.5,.5,-.5),
    vec3(-.5,-.5,.5), vec3(.5,-.5,.5), vec3(.5,.5,.5), vec3(-.5,.5,.5));
const int indices[36] = int[36](0,3,2,0,2,1, 4,5,6,4,6,7, 0,4,7,0,7,3,
    1,2,6,1,6,5, 0,1,5,0,5,4, 3,7,6,3,6,2);
const vec3 colors[6] = vec3[6](vec3(.35,.68,.96),vec3(.22,.82,.77),vec3(.28,.50,.92),
    vec3(.94,.56,.27),vec3(.59,.39,.86),vec3(.83,.90,.96));
vec2 turn(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(c*p.x-s*p.y, s*p.x+c*p.y);
}
void main() {
    vec3 p = corners[indices[gl_VertexID]] * scale;
    vec3 r = radians(euler);
    p.xy = turn(p.xy, r.z);
    p.yz = turn(p.yz, r.x);
    p.zx = turn(p.zx, r.y);
    p += position - vec3(0.,0.,4.);
    const float n = .1, f = 100., focal = 1.7320508;
    gl_Position = vec4(p.x*focal/aspect, p.y*focal,
                       -(f+n)/(f-n)*p.z - 2.*f*n/(f-n), -p.z);
    faceColor = colors[gl_VertexID/6];
}
)");
        if (!vs) return false;
        const GLuint fs = Compile(GL_FRAGMENT_SHADER, GLSL R"(
flat in vec3 faceColor;
out vec4 color;
void main() { color = vec4(faceColor, 1.); }
)");
        if (!fs) { DeleteShader(vs); return false; }
        program = CreateProgram();
        if (program) { AttachShader(program, vs); AttachShader(program, fs); LinkProgram(program); }
        DeleteShader(vs);
        DeleteShader(fs);
        if (!program) return false;
        GLint ok = GL_FALSE;
        GetProgramiv(program, GL_LINK_STATUS, &ok);
        if (!ok) {
            char log[2048]{};
            GetProgramInfoLog(program, sizeof log, nullptr, log);
            SDL_Log("BiRP link: %s", log);
            return false;
        }
        GenVertexArrays(1, &vao);
        aspect = GetUniformLocation(program, "aspect");
        position = GetUniformLocation(program, "position");
        euler = GetUniformLocation(program, "euler");
        scale = GetUniformLocation(program, "scale");
        return vao && aspect >= 0 && position >= 0 && euler >= 0 && scale >= 0;
    }

    void Render(int width, int height, float angle) {
        glViewport(0, 0, width, height);
        glEnable(GL_DEPTH_TEST);
        glDepthMask(GL_TRUE);
        glClearColor(.08f, .11f, .16f, 1.f);
        glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
        UseProgram(program);
        BindVertexArray(vao);
        Uniform1f(aspect, static_cast<float>(width) / height);
        const auto& transforms = episode::GlobalScene().Transforms();
        if (transforms.empty()) {
            episode::TransformData preview;
            preview.euler = {24.f, angle, 0.f};
            Draw(preview);
        } else {
            for (const auto& entry : transforms) Draw(entry.second);
        }
        BindVertexArray(0);
        UseProgram(0);
    }

    void Shutdown() {
        if (vao) DeleteVertexArrays(1, &vao);
        if (program) DeleteProgram(program);
        vao = program = 0;
    }
};
#undef GL_FUNCTIONS
#undef GLSL

struct App {
    SDL_Window* window = nullptr;
    SDL_GLContext context = nullptr;
    episode::DotNetHost host;
    BirpRenderer renderer;
    episode::EditorImgui imgui;
    episode::EditorModuleApi editor;
    bool running = true;
    Uint64 lastNs = 0;
    int frame = 0, maxFrames = 0;
    float angle = 0.f;
};

void Shutdown(App& app) {
    if (app.editor.shutdown) app.editor.shutdown();
    app.editor = {};
    app.host.EndPlay();
    app.host.Shutdown();
    app.imgui.Shutdown();
    app.renderer.Shutdown();
    if (app.context) SDL_GL_DestroyContext(app.context);
    if (app.window) SDL_DestroyWindow(app.window);
    SDL_Quit();
}

void Frame(void* data) {
    auto& app = *static_cast<App*>(data);
    SDL_Event event;
    while (SDL_PollEvent(&event)) {
        app.imgui.ProcessEvent(event);
        if (event.type == SDL_EVENT_QUIT || event.type == SDL_EVENT_WINDOW_CLOSE_REQUESTED)
            app.running = false;
    }
    if (app.running) {
        const Uint64 now = SDL_GetTicksNS();
        const float dt = static_cast<float>(static_cast<double>(now - app.lastNs) * 1e-9);
        app.lastNs = now;
        app.host.Tick(dt);
        app.angle += dt * 45.f;
        if (app.angle >= 360.f) app.angle -= 360.f;
        int width = 0, height = 0;
        if (SDL_GetWindowSizeInPixels(app.window, &width, &height) && width > 0 && height > 0) {
            app.renderer.Render(width, height, app.angle);
            app.imgui.Draw(app.editor);
            SDL_GL_SwapWindow(app.window);
        }
        if (app.maxFrames > 0 && ++app.frame >= app.maxFrames) app.running = false;
    }
#ifdef __EMSCRIPTEN__
    if (!app.running) { emscripten_cancel_main_loop(); Shutdown(app); }
#endif
}

#ifndef __EMSCRIPTEN__
std::filesystem::path ManagedDir() {
    const char* base = SDL_GetBasePath();
    return std::filesystem::path(base ? base : "") / "managed";
}

int StartPlay(episode::DotNetHost& host, const std::vector<std::string>& args) {
    if (!host.Initialize(ManagedDir())) {
        SDL_Log("Host init failed: %s", host.LastError().c_str());
        return 2;
    }
    if (!args.empty() && !host.LoadScripts(args[0])) {
        SDL_Log("LoadScripts failed: %s", args[0].c_str());
        return 3;
    }
    if (args.size() > 1 && !host.SpawnScript(std::filesystem::path(args[1]).wstring())) {
        SDL_Log("SpawnScript failed: %s", args[1].c_str());
        return 4;
    }
    host.BeginPlay();
    return 0;
}
#endif
} // namespace

int main(int argc, char** argv) {
    bool headless = false;
    int frames = 0;
    std::string editorScripts;
    std::vector<std::string> args;
    for (int i = 1; i < argc; ++i) {
        const std::string arg = argv[i];
        if (arg == "--headless") headless = true;
        else if (arg == "--frames" && i + 1 < argc) frames = std::atoi(argv[++i]);
        else if (arg == "--editor-scripts" && i + 1 < argc) editorScripts = argv[++i];
        else args.push_back(arg);
    }
#ifndef __EMSCRIPTEN__
    if (headless) {
        episode::DotNetHost host;
        if (const int result = StartPlay(host, args)) return result;
        const int count = frames > 0 ? frames : 5;
        for (int i = 0; i < count; ++i) host.Tick(1.f / 60.f);
        episode::GlobalScene().Dump();
        host.EndPlay();
        host.Shutdown();
        SDL_Log("Headless run finished (%d frames)", count);
        return 0;
    }
#else
    if (headless) return 1;
#endif
    if (!SDL_Init(SDL_INIT_VIDEO)) { SDL_Log("SDL_Init: %s", SDL_GetError()); return 1; }
#ifdef __EMSCRIPTEN__
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_PROFILE_MASK, SDL_GL_CONTEXT_PROFILE_ES);
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MINOR_VERSION, 0);
#else
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_PROFILE_MASK, SDL_GL_CONTEXT_PROFILE_CORE);
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MINOR_VERSION, 3);
#endif
    SDL_GL_SetAttribute(SDL_GL_CONTEXT_MAJOR_VERSION, 3);
    SDL_GL_SetAttribute(SDL_GL_DEPTH_SIZE, 24);
    static App app;
    app.maxFrames = frames;
    app.window = SDL_CreateWindow("Episode Sandbox", 1280, 720, SDL_WINDOW_OPENGL | SDL_WINDOW_RESIZABLE);
    if (app.window) app.context = SDL_GL_CreateContext(app.window);
    if (!app.context) { SDL_Log("Window/GL context: %s", SDL_GetError()); Shutdown(app); return 1; }
    if (!app.renderer.Initialize()) { SDL_Log("BiRP initialization failed"); Shutdown(app); return 5; }
    if (!app.imgui.Initialize(app.window, app.context)) { SDL_Log("Dear ImGui initialization failed"); Shutdown(app); return 6; }
#ifndef __EMSCRIPTEN__
    if (const int result = StartPlay(app.host, args); result && !args.empty()) {
        Shutdown(app);
        return result;
    }
    if (app.host.IsReady()) {
        if (!app.host.LoadHostModule(ManagedDir() / "EpisodeEngine.Editor.dll", L"EpisodeEngine.Editor.EditorHost",
                                     &episode::kImGuiApi, &app.editor)) {
            SDL_Log("Managed editor unavailable; gameplay continues");
        } else if (!editorScripts.empty()) {
            const auto path = std::filesystem::absolute(std::filesystem::path(editorScripts)).wstring();
            if (!app.editor.loadScripts || app.editor.loadScripts(path.c_str()) != 0)
                SDL_Log("Editor script load failed: %s", editorScripts.c_str());
        }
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
