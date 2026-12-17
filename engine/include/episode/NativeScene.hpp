#pragma once

#include <unordered_map>

namespace episode {

// Layout must match EpisodeEngine.Vector3 (three consecutive floats).
struct Vec3 {
    float x = 0.0f;
    float y = 0.0f;
    float z = 0.0f;
};

struct TransformData {
    Vec3 position;
    Vec3 euler;
    Vec3 scale{1.0f, 1.0f, 1.0f};
};

// Owns the engine-side scene data. The renderer reads from here; C# scripts write through NativeApi.
class Scene {
public:
    int CreateTransform();
    void DestroyTransform(int handle);
    TransformData* Find(int handle);
    const std::unordered_map<int, TransformData>& Transforms() const { return m_transforms; }
    void Dump() const;

private:
    int m_next = 1;
    std::unordered_map<int, TransformData> m_transforms;
};

Scene& GlobalScene();

// Function table handed to EpisodeEngine.ScriptHost.Initialize. Field order must match the C# NativeApi struct.
struct NativeApi {
    int (*createTransform)();
    void (*destroyTransform)(int);
    void (*setPosition)(int, const Vec3*);
    void (*getPosition)(int, Vec3*);
    void (*setEuler)(int, const Vec3*);
    void (*getEuler)(int, Vec3*);
    void (*setScale)(int, const Vec3*);
    void (*getScale)(int, Vec3*);
};

const NativeApi* GetNativeApi();

} // namespace episode
