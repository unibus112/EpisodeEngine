#include "episode/NativeScene.hpp"

#include <cstdio>

namespace episode {

int Scene::CreateTransform() {
    int handle = m_next++;
    m_transforms.emplace(handle, TransformData{});
    return handle;
}

void Scene::DestroyTransform(int handle) {
    m_transforms.erase(handle);
}

TransformData* Scene::Find(int handle) {
    auto it = m_transforms.find(handle);
    return it == m_transforms.end() ? nullptr : &it->second;
}

void Scene::Dump() const {
    for (const auto& entry : m_transforms) {
        const TransformData& t = entry.second;
        std::printf("[Native] transform=%d position=(%.2f, %.2f, %.2f) euler=(%.2f, %.2f, %.2f) scale=(%.2f, %.2f, %.2f)",
                    entry.first, t.position.x, t.position.y, t.position.z, t.euler.x, t.euler.y, t.euler.z,
                    t.scale.x, t.scale.y, t.scale.z);
        std::putchar(10);
    }
    std::fflush(stdout);
}

Scene& GlobalScene() {
    static Scene scene;
    return scene;
}

namespace {

int CreateTransformFn() { return GlobalScene().CreateTransform(); }
void DestroyTransformFn(int handle) { GlobalScene().DestroyTransform(handle); }

void SetPositionFn(int handle, const Vec3* v) { if (auto* t = GlobalScene().Find(handle)) t->position = *v; }
void GetPositionFn(int handle, Vec3* out) { auto* t = GlobalScene().Find(handle); *out = t ? t->position : Vec3{}; }
void SetEulerFn(int handle, const Vec3* v) { if (auto* t = GlobalScene().Find(handle)) t->euler = *v; }
void GetEulerFn(int handle, Vec3* out) { auto* t = GlobalScene().Find(handle); *out = t ? t->euler : Vec3{}; }
void SetScaleFn(int handle, const Vec3* v) { if (auto* t = GlobalScene().Find(handle)) t->scale = *v; }
void GetScaleFn(int handle, Vec3* out) { auto* t = GlobalScene().Find(handle); *out = t ? t->scale : Vec3{1.0f, 1.0f, 1.0f}; }

} // namespace

const NativeApi* GetNativeApi() {
    static const NativeApi api{
        &CreateTransformFn, &DestroyTransformFn, &SetPositionFn, &GetPositionFn,
        &SetEulerFn,        &GetEulerFn,         &SetScaleFn,    &GetScaleFn,
    };
    return &api;
}

} // namespace episode
