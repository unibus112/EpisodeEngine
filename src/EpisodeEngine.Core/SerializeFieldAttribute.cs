using System;

namespace EpisodeEngine;

/// <summary>Shows a private field in the Sandbox Inspector and saves it into the scene.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class SerializeFieldAttribute : Attribute { }
