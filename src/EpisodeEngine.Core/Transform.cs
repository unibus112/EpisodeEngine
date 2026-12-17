using System;
using System.Collections.Generic;

namespace EpisodeEngine;

/// <summary>
/// v0.1: local-space only. World-space position/rotation/scale come with the native scene backend.
/// </summary>
public sealed class Transform : Component
{
    readonly List<Transform> _children = new();
    Transform? _parent;

    internal Transform() { }

    public Vector3 localPosition { get; set; }
    public Vector3 localEulerAngles { get; set; }
    public Vector3 localScale { get; set; } = Vector3.one;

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
}
