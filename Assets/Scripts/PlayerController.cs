using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 10f;
    public float wallJumpHorizontalForce = 8f;
    public float wallStickTime = 0.15f; // wall jump grace period

    [Header("Dash")]
    public float dashForce = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("Collision")]
    public Collision collisionChecker;

    [Header("Audio")]
    public AudioSource sfxAudioSource;
    public AudioSource walkAudioSource;
    public AudioClip jumpSFX;
    public AudioClip wallJumpSFX;
    public AudioClip landSFX;
    public AudioClip dashSFX;
    public AudioClip walkSFX;

    private Rigidbody2D rb;
    private bool facingRight = true;
    private bool wasGroundedLastFrame = false;
    private bool isDashing = false;
    private float dashTime = 0f;
    private float dashCooldownTimer = 0f;

    private float lastOnWallTime = -10f;
    private int jumpCount = 0;
    private int maxJumps = 1; // single jump in air

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (walkAudioSource)
        {
            walkAudioSource.clip = walkSFX;
            walkAudioSource.loop = true;
        }
    }

    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");

        // Horizontal movement (disabled during dash)
        if (!isDashing)
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        // Flip sprite
        if ((!facingRight && horizontalInput > 0) || (facingRight && horizontalInput < 0))
            Flip();

        // Walk audio
        if (walkAudioSource)
        {
            if (collisionChecker.onGround && Mathf.Abs(horizontalInput) > 0.1f)
            {
                if (!walkAudioSource.isPlaying) walkAudioSource.Play();
            }
            else if (walkAudioSource.isPlaying) walkAudioSource.Stop();
        }

        // Track last wall contact for wall jump grace period
        if (collisionChecker.onWall && !collisionChecker.onGround)
            lastOnWallTime = Time.time;

        // Reset jump counter on ground
        if (collisionChecker.onGround)
            jumpCount = 0;

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bool canWallJump = !collisionChecker.onGround &&
                               (collisionChecker.onWall || Time.time - lastOnWallTime <= wallStickTime);

            if (collisionChecker.onGround)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (sfxAudioSource && jumpSFX) sfxAudioSource.PlayOneShot(jumpSFX);
                jumpCount = 1;
            }
            else if (canWallJump)
            {
                Vector2 wallDir = collisionChecker.onRightWall ? Vector2.left : Vector2.right;
                rb.linearVelocity = new Vector2(wallDir.x * wallJumpHorizontalForce, jumpForce);
                if (sfxAudioSource && wallJumpSFX) sfxAudioSource.PlayOneShot(wallJumpSFX);
                Flip();
            }
            else if (jumpCount < maxJumps)
            {
                // Air jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (sfxAudioSource && jumpSFX) sfxAudioSource.PlayOneShot(jumpSFX);
                jumpCount++;
            }
        }

        // Dash input
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f)
        {
            isDashing = true;
            dashTime = dashDuration;
            dashCooldownTimer = dashCooldown;

            float dashDir = facingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(dashDir * dashForce, 0f);

            if (sfxAudioSource && dashSFX) sfxAudioSource.PlayOneShot(dashSFX);
        }

        // Landing sound
        if (collisionChecker.onGround && !wasGroundedLastFrame)
        {
            if (sfxAudioSource && landSFX) sfxAudioSource.PlayOneShot(landSFX);
        }

        wasGroundedLastFrame = collisionChecker.onGround;

        // Dash cooldown
        if (dashCooldownTimer > 0f) dashCooldownTimer -= Time.deltaTime;

        // Dash timer
        if (isDashing)
        {
            dashTime -= Time.deltaTime;
            if (dashTime <= 0f) isDashing = false;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}