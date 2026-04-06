using UnityEngine;

public class KillBox : MonoBehaviour
{
    public Transform respawnPoint;       // assign a SpawnPoint here
    public AudioSource sfxAudioSource;   // assign an AudioSource (e.g., on player or scene)
    public AudioClip lavaSFX;            // default death sound

    // Runtime reference to DeathManager
    private DeathManager deathManager;

    void Awake()
    {
        // Automatically find the DeathManager in the scene
        deathManager = FindObjectOfType<DeathManager>();
        if (deathManager == null)
            Debug.LogError("No DeathManager found in scene!");
    }

    // Called by external objects (like spikes or arrows) to trigger a death
    public void TriggerKill(GameObject player, AudioClip deathSound = null)
    {
        if (player == null) return;

        // Play death sound
        if (sfxAudioSource)
        {
            if (deathSound != null)
                sfxAudioSource.PlayOneShot(deathSound);
            else if (lavaSFX != null)
                sfxAudioSource.PlayOneShot(lavaSFX);
        }

        // Increment death counter
        if (deathManager != null)
            deathManager.AddDeath();

        // Respawn player at spawn point
        if (respawnPoint != null)
            player.transform.position = respawnPoint.position;

        // Reset velocity
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    // Keep original trigger for lava collisions
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TriggerKill(other.gameObject);
        }
    }
}