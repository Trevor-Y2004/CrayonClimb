using UnityEngine;

// Detects ground and wall collisions for a 2D player
public class Collision : MonoBehaviour
{
    [Header("Layers")]
    public LayerMask groundLayer;  // Layers considered as ground
    public LayerMask wallLayer;    // Layers considered as walls

    [Header("Collision Settings")]
    public float collisionRadius = 0.25f;    // Radius for overlap checks
    public Vector2 bottomOffset = new Vector2(0, -0.5f);  // Ground check offset
    public Vector2 rightOffset = new Vector2(0.5f, 0);    // Right wall check offset
    public Vector2 leftOffset = new Vector2(-0.5f, 0);    // Left wall check offset

    [HideInInspector] public bool onGround;   // True if touching the ground
    [HideInInspector] public bool onWall;     // True if touching any wall
    [HideInInspector] public bool onRightWall;// True if touching right wall
    [HideInInspector] public bool onLeftWall; // True if touching left wall
    [HideInInspector] public int wallSide;    // Direction of wall (-1 right, 1 left)

    void Update()
    {
        // --- Ground Detection ---
        // Checks if the player is touching the ground using a small circle at bottomOffset
        onGround = Physics2D.OverlapCircle((Vector2)transform.position + bottomOffset, collisionRadius, groundLayer);

        // --- Wall Detection ---
        // Checks for walls on the left and right
        onRightWall = Physics2D.OverlapCircle((Vector2)transform.position + rightOffset, collisionRadius, wallLayer);
        onLeftWall = Physics2D.OverlapCircle((Vector2)transform.position + leftOffset, collisionRadius, wallLayer);
        onWall = onRightWall || onLeftWall;

        // Determine which side the wall is on for wall jumps or slides
        wallSide = onRightWall ? -1 : 1;

        // Optional debug output
        Debug.Log("Ground: " + onGround + " | LeftWall: " + onLeftWall + " | RightWall: " + onRightWall);
    }

    void OnDrawGizmos()
    {
        // Draw the collision check spheres in the editor for visualization
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomOffset, collisionRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightOffset, collisionRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + leftOffset, collisionRadius);
    }
}