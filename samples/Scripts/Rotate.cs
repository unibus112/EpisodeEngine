using EpisodeEngine;

public sealed class Rotate : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 90f;

    void Start()
    {
        Debug.Log(gameObject.name + ": rotating at " + degreesPerSecond + " deg/s");
    }

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
