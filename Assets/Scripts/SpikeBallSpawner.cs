using UnityEngine;

// Spawns SpikeBall objects at a fixed rate and direction
public class SpikeBallSpawner : MonoBehaviour
{
    [Header("SpikeBall Settings")]
    public GameObject SpikeBallPrefab;      // Prefab to spawn
    public Vector2 shootDirection = Vector2.right; // Direction each spike will move
    public float spawnRate = 1f;            // Balls per second
    public float startDelay = 0f;           // Delay before first spawn

    private float timer = 0f;               // Tracks time between spawns
    private bool started = false;           // Ensures spawning begins only after delay

    void Start()
    {
        // Start spawning after startDelay seconds
        if (startDelay > 0f)
            Invoke(nameof(BeginSpawning), startDelay);
        else
            BeginSpawning();
    }

    void BeginSpawning()
    {
        started = true;

        // Reset timer to trigger first spawn
        timer = 0f;
    }

    void Update()
    {
        if (!started) return;

        // Countdown timer for spawning
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnSpikeBall();
            timer = 1f / spawnRate; // Reset timer based on spawn rate
        }
    }

    void SpawnSpikeBall()
    {
        if (SpikeBallPrefab == null)
        {
            Debug.LogWarning($"{name} has no SpikeBallPrefab assigned!");
            return;
        }

        // Instantiate the spike ball at spawner position
        GameObject spikeBall = Instantiate(SpikeBallPrefab, transform.position, Quaternion.identity);

        // Initialize the spike's movement direction
        SpikeBall spikeScript = spikeBall.GetComponent<SpikeBall>();
        if (spikeScript != null)
        {
            spikeScript.Initialize(shootDirection);
        }
    }
}