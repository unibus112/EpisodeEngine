using EpisodeEngine;

public sealed class Rotate : PlayBehaviour
{
    [SerializeField] private float degreesPerSecond = 90f;

    protected override void Start()
    {
        Debug.Log(gameObject.name + ": rotating at " + degreesPerSecond + " deg/s");
    }

    protected override void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
