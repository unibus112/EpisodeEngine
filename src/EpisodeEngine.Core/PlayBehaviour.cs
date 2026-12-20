namespace EpisodeEngine;

/// <summary>
/// Original EpisodeEngine script base class, kept for existing scripts. New scripts should derive from
/// <see cref="MonoBehaviour"/> and declare callbacks without override. Overriding these virtuals still works.
/// </summary>
public class PlayBehaviour : MonoBehaviour
{
    protected virtual void Awake() { }
    protected virtual void OnEnable() { }
    protected virtual void Start() { }
    protected virtual void Update() { }
    protected virtual void LateUpdate() { }
    protected virtual void OnDisable() { }
    protected virtual void OnDestroy() { }
}
