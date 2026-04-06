using UnityEngine;

public class SpikeBall : MonoBehaviour
{
    public float speed = 5f;
    public KillBox killBox;
    public AudioClip SpikeBallDeathSFX;

    private Vector2 moveDir;

    // Called externally by the spawner
    public void Initialize(Vector2 direction)
    {
        moveDir = direction.normalized;

        // Rotate SpikeBall so its tip points along moveDir
        float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    void Awake()
    {
        GameObject kbObj = GameObject.FindGameObjectWithTag("KillBox");
        if (kbObj != null)
            killBox = kbObj.GetComponent<KillBox>();
    }

    void Update()
    {
        transform.position += (Vector3)moveDir * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && killBox != null)
        {
            killBox.TriggerKill(other.gameObject, SpikeBallDeathSFX);
            Destroy(gameObject);
        }
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}