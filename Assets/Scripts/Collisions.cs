using UnityEngine;

public class Collision : MonoBehaviour
{
    [Header("Layers")]
    public LayerMask groundLayer;
    public LayerMask wallLayer; // assign "Wall" here

    [Header("Collision Settings")]
    public float collisionRadius = 0.25f;
    public Vector2 bottomOffset = new Vector2(0, -0.5f);
    public Vector2 rightOffset = new Vector2(0.5f, 0);
    public Vector2 leftOffset = new Vector2(-0.5f, 0);

    [HideInInspector] public bool onGround;
    [HideInInspector] public bool onWall;
    [HideInInspector] public bool onRightWall;
    [HideInInspector] public bool onLeftWall;
    [HideInInspector] public int wallSide;

    void Update()
    {
        // Ground detection
        onGround = Physics2D.OverlapCircle((Vector2)transform.position + bottomOffset, collisionRadius, groundLayer);

        // Wall detection
        onRightWall = Physics2D.OverlapCircle((Vector2)transform.position + rightOffset, collisionRadius, wallLayer);
        onLeftWall = Physics2D.OverlapCircle((Vector2)transform.position + leftOffset, collisionRadius, wallLayer);
        onWall = onRightWall || onLeftWall;

        wallSide = onRightWall ? -1 : 1;

        Debug.Log("Ground: " + onGround +
          " | LeftWall: " + onLeftWall +
          " | RightWall: " + onRightWall);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomOffset, collisionRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightOffset, collisionRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + leftOffset, collisionRadius);
    }
}