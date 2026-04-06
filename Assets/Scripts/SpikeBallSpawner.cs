using UnityEngine;

public class SpikeBallSpawner : MonoBehaviour
{
    [Header("SpikeBall Settings")]
    public GameObject SpikeBallPrefab;
    public Vector2 shootDirection = Vector2.right;
    public float spawnRate = 1f;    // balls per second
    public float startDelay = 0f;   // configurable delay per spawner

    private float timer = 0f;
    private bool started = false;

    void Start()
    {
        // Begin spawning after startDelay
        if (startDelay > 0f)
            Invoke(nameof(BeginSpawning), startDelay);
        else
            BeginSpawning();
    }

    void BeginSpawning()
    {
        started = true;

        // Randomize first spawn slightly to prevent simultaneous-frame collisions
        timer = 0f;
    }

    void Update()
    {
        if (!started) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnSpikeBall();
            timer = 1f / spawnRate;
        }
    }

    void SpawnSpikeBall()
    {
        if (SpikeBallPrefab == null)
        {
            Debug.LogWarning($"{name} has no SpikeBallPrefab assigned!");
            return;
        }

        GameObject spikeBall = Instantiate(SpikeBallPrefab, transform.position, Quaternion.identity);

        SpikeBall spikeScript = spikeBall.GetComponent<SpikeBall>();
        if (spikeScript != null)
        {
            spikeScript.Initialize(shootDirection);
        }
    }
}