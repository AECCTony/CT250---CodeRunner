using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 18f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask movinggroundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    private AudioManager audioManager;
    private Animator animator;
    private bool isGrounded;
    private bool ismovingGrounded;
    private Rigidbody2D rb;
    private float moveInput;

    // Dash state variables
    private bool isDashing;
    private float dashTimeLeft;
    private float lastDashTime;
    private float originalGravity;
    //Pause 
    private PauseMenu pauseMenu;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    private void Update()
    {
        HandlePause();
        if (PauseMenu.IsPaused) return; // skip everything while paused

        HandleMovement();
        HandleJump();
        UpdateAnimation();
        HandleDash();
    }
    private void HandleMovement()
    {
        moveInput = 0f;
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput = -1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput = 1f;
        }
        rb.linearVelocity = new Vector2( moveInput * moveSpeed,rb.linearVelocity.y);
       
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
    private void HandleJump()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame && (isGrounded || ismovingGrounded))
        {
            audioManager.PlayJumpSound();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpForce);
        }
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        ismovingGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, movinggroundLayer);
    }
    private void HandleDash()
    {
        // Trigger Dash on pressing 'C' (if cooldown is ready and not already dashing)
        if (Keyboard.current.zKey.wasPressedThisFrame && Time.time >= lastDashTime + dashCooldown && !isDashing)
        {
            isDashing = true;
            dashTimeLeft = dashDuration;
            lastDashTime = Time.time;

            // Turn off gravity so the player dashes straight horizontally
            originalGravity = rb.gravityScale;
            rb.gravityScale = 0f;
        }

        if (isDashing)
        {
            if (dashTimeLeft > 0)
            {
                // Dash in the direction the player is currently facing (based on localScale)
                audioManager.PlayDashSound();
                float dashDirection = Mathf.Sign(transform.localScale.x);
                rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
                dashTimeLeft -= Time.deltaTime;
            }
            else
            {
                // Dash finished, restore gravity and normal state
                isDashing = false;
                rb.gravityScale = originalGravity;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y); // Stop immediate dash momentum
            }
        }
    }
    private void HandlePause()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame ||
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (PauseMenu.Instance != null)
                PauseMenu.Instance.TogglePause();
            else
                Debug.LogWarning("No PauseMenu found in this scene. Is the script on an active object?");
        }
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isJumping = !isGrounded && !ismovingGrounded;

        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }
}