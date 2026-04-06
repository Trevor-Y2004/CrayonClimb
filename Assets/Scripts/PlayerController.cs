using UnityEngine;
using TMPro;

// Handles player movement, jumping, wall jumps, dashing, and related sounds
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    // Configurable movement parameters: speed, jump, wall jump, wall stick time
    public float speed = 5f;
    public float jumpForce = 10f;
    public float wallJumpHorizontalForce = 8f;
    public float wallStickTime = 0.15f;

    [Header("Dash")]
    // Dash parameters: force, duration, cooldown
    public float dashForce = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("Collision")]
    public Collision collisionChecker; // Reference to collision detection script

    [Header("Audio")]
    // Audio sources and clips for jump, wall jump, dash, walking, landing
    public AudioSource sfxAudioSource;
    public AudioSource walkAudioSource;
    public AudioClip jumpSFX;
    public AudioClip wallJumpSFX;
    public AudioClip landSFX;
    public AudioClip dashSFX;
    public AudioClip walkSFX;

    // --- Internal state ---
    private Rigidbody2D rb;
    private bool facingRight = true;
    private bool wasGroundedLastFrame = false;
    private bool isDashing = false;
    private float dashTime = 0f;
    private float dashCooldownTimer = 0f;
    private float lastOnWallTime = -10f;
    private int jumpCount = 0;
    private int maxJumps = 1; // single air jump

    void Start()
    {
        // Cache Rigidbody and configure walking audio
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

        // --- Horizontal movement ---
        // Disabled during dash
        if (!isDashing)
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        // --- Sprite flipping ---
        if ((!facingRight && horizontalInput > 0) || (facingRight && horizontalInput < 0))
            Flip();

        // --- Walking audio ---
        if (walkAudioSource)
        {
            if (collisionChecker.onGround && Mathf.Abs(horizontalInput) > 0.1f)
            {
                if (!walkAudioSource.isPlaying) walkAudioSource.Play();
            }
            else if (walkAudioSource.isPlaying) walkAudioSource.Stop();
        }

        // --- Wall jump tracking ---
        if (collisionChecker.onWall && !collisionChecker.onGround)
            lastOnWallTime = Time.time;

        // --- Jump counter reset ---
        if (collisionChecker.onGround)
            jumpCount = 0;

        // --- Jump input handling ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bool canWallJump = !collisionChecker.onGround &&
                               (collisionChecker.onWall || Time.time - lastOnWallTime <= wallStickTime);

            if (collisionChecker.onGround) // Normal jump
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (sfxAudioSource && jumpSFX) sfxAudioSource.PlayOneShot(jumpSFX);
                jumpCount = 1;
            }
            else if (canWallJump) // Wall jump
            {
                Vector2 wallDir = collisionChecker.onRightWall ? Vector2.left : Vector2.right;
                rb.linearVelocity = new Vector2(wallDir.x * wallJumpHorizontalForce, jumpForce);
                if (sfxAudioSource && wallJumpSFX) sfxAudioSource.PlayOneShot(wallJumpSFX);
                Flip();
            }
            else if (jumpCount < maxJumps) // Air jump
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (sfxAudioSource && jumpSFX) sfxAudioSource.PlayOneShot(jumpSFX);
                jumpCount++;
            }
        }

        // --- Dash input handling ---
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f)
        {
            isDashing = true;
            dashTime = dashDuration;
            dashCooldownTimer = dashCooldown;
            float dashDir = facingRight ? 1f : -1f;
            rb.linearVelocity = new Vector2(dashDir * dashForce, 0f);
            if (sfxAudioSource && dashSFX) sfxAudioSource.PlayOneShot(dashSFX);
        }

        // --- Landing sound ---
        if (collisionChecker.onGround && !wasGroundedLastFrame)
        {
            if (sfxAudioSource && landSFX) sfxAudioSource.PlayOneShot(landSFX);
        }
        wasGroundedLastFrame = collisionChecker.onGround;

        // --- Dash timers ---
        if (dashCooldownTimer > 0f) dashCooldownTimer -= Time.deltaTime;
        if (isDashing)
        {
            dashTime -= Time.deltaTime;
            if (dashTime <= 0f) isDashing = false;
        }
    }

    // Flip player sprite horizontally
    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
}