using UnityEngine;

// Handles the behavior of a moving spike ball that can kill the player
public class SpikeBall : MonoBehaviour
{
    [Header("Movement & Kill")]
    public float speed = 5f;                  // How fast the spike ball moves
    public KillBox killBox;                   // Reference to the kill system
    public AudioClip SpikeBallDeathSFX;       // Sound to play when player dies

    private Vector2 moveDir;                  // Direction of movement

    // --- Initialization from spawner ---
    public void Initialize(Vector2 direction)
    {
        moveDir = direction.normalized;       // Ensure consistent speed regardless of input vector

        // Rotate spike so tip points along movement direction
        float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void Awake()
    {
        // Automatically find the KillBox in the scene
        GameObject kbObj = GameObject.FindGameObjectWithTag("KillBox");
        if (kbObj != null)
            killBox = kbObj.GetComponent<KillBox>();
    }

    void Update()
    {
        // Move the spike ball every frame along moveDir
        transform.position += (Vector3)moveDir * speed * Time.deltaTime;
    }

    // --- Collision handling ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && killBox != null)
        {
            // Kill the player and play sound
            killBox.TriggerKill(other.gameObject, SpikeBallDeathSFX);
            Destroy(gameObject);  // Remove spike ball after hitting player
        }
        else if (!other.CompareTag("Player"))
        {
            // Destroy spike ball if it hits anything else (walls, floor, etc.)
            Destroy(gameObject);
        }
    }
}