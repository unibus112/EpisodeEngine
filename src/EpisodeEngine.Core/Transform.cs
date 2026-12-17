using System;
using System.Collections.Generic;

namespace EpisodeEngine;

/// <summary>
/// Local-space transform. When hosted by the native engine the data lives in C++ (scene owns it);
/// without a host (unit tests) it falls back to managed fields. World-space comes next.
/// </summary>
public sealed class Transform : Component
{
    readonly List<Transform> _children = new();
    Transform? _parent;
    int _handle = NativeBridge.CreateTransform();
    Vector3 _position;
    Vector3 _euler;
    Vector3 _scale = Vector3.one;

    internal Transform() { }

    internal int NativeHandle => _handle;

    public Vector3 localPosition
    {
        get => _handle != 0 ? NativeBridge.GetPosition(_handle) : _position;
        set { if (_handle != 0) NativeBridge.SetPosition(_handle, value); else _position = value; }
    }

    public Vector3 localEulerAngles
    {
        get => _handle != 0 ? NativeBridge.GetEuler(_handle) : _euler;
        set { if (_handle != 0) NativeBridge.SetEuler(_handle, value); else _euler = value; }
    }

    public Vector3 localScale
    {
        get => _handle != 0 ? NativeBridge.GetScale(_handle) : _scale;
        set { if (_handle != 0) NativeBridge.SetScale(_handle, value); else _scale = value; }
    }

    public Transform? parent
    {
        get => _parent;
        set => SetParent(value);
    }

    public int childCount => _children.Count;

    public Transform GetChild(int index) => _children[index];

    public void SetParent(Transform? newParent)
    {
        if (ReferenceEquals(newParent, _parent)) return;
        for (var t = newParent; t is not null; t = t._parent)
            if (ReferenceEquals(t, this))
                throw new InvalidOperationException("Cannot parent a Transform to itself or its descendant.");

        _parent?._children.Remove(this);
        _parent = newParent;
        newParent?._children.Add(this);
        gameObject.RefreshActivationRecursive();
    }

    public void Rotate(float x, float y, float z) => localEulerAngles += new Vector3(x, y, z);

    public void Rotate(Vector3 eulers) => localEulerAngles += eulers;

    public void Translate(Vector3 translation) => localPosition += translation;

    internal Transform[] ChildrenSnapshot() => _children.ToArray();

    internal void ReleaseNative()
    {
        if (_handle == 0) return;
        NativeBridge.DestroyTransform(_handle);
        _handle = 0;
    }
}
