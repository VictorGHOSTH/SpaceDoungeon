using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Habilidad de esquivar ataques (Dash / Dodge) del astronauta.
/// Funciona en 4/8 direcciones en vista superior o en horizontal en vista lateral.
/// Otorga invulnerabilidad breve durante el esquive.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.18f;
    [SerializeField] private float dashCooldown = 0.65f;

    [Header("Dash Restrictions")]
    [SerializeField] private bool canDashInAir = true;

    [Header("References")]
    [SerializeField] private PlayerMovement2D playerMovement;
    [SerializeField] private PlayerGroundCheck groundCheck;
    [SerializeField] private PlayerCollision2D collisionCheck;
    [SerializeField] private HealthSystem healthSystem;

    private Rigidbody2D rb;
    private float dashTimer;
    private float cooldownTimer;
    private float originalGravity;
    private Vector2 dashVector;

    public bool IsDashing { get; private set; }
    public bool CanDash => cooldownTimer <= 0f && !IsDashing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement2D>();
        if (healthSystem == null)
            healthSystem = GetComponent<HealthSystem>();
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        bool dashPressed = false;
        var kb = Keyboard.current;
        if (kb != null)
        {
            dashPressed = kb.leftShiftKey.wasPressedThisFrame ||
                          (playerMovement != null && playerMovement.IsTopDown && kb.spaceKey.wasPressedThisFrame);
        }

        var gp = Gamepad.current;
        if (gp != null && gp.buttonEast.wasPressedThisFrame)
        {
            dashPressed = true;
        }

        if (dashPressed)
        {
            TryDash();
        }
    }

    private void FixedUpdate()
    {
        if (!IsDashing) return;

        PerformDash();
    }

    private void TryDash()
    {
        if (!CanDash) return;

        bool topDown = playerMovement != null && playerMovement.IsTopDown;
        if (!topDown && !canDashInAir && (groundCheck == null || !groundCheck.IsGrounded))
            return;

        StartDash();
    }

    private void StartDash()
    {
        IsDashing = true;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;

        if (playerMovement != null && playerMovement.IsTopDown)
        {
            dashVector = playerMovement.MoveInput.sqrMagnitude > 0.01f
                ? playerMovement.MoveInput.normalized
                : playerMovement.LastMoveDirection;
        }
        else
        {
            int dir = playerMovement != null ? playerMovement.FacingDirection : 1;
            dashVector = new Vector2(dir, 0f);
        }

        originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = dashVector * dashSpeed;

        if (healthSystem != null)
            healthSystem.SetInvulnerable(dashDuration + 0.05f);
    }

    private void PerformDash()
    {
        if ((playerMovement == null || !playerMovement.IsTopDown) && collisionCheck != null)
        {
            bool hitWall = dashVector.x > 0
                ? collisionCheck.IsTouchingWallRight
                : collisionCheck.IsTouchingWallLeft;

            if (hitWall)
            {
                FinishDash();
                return;
            }
        }

        rb.linearVelocity = dashVector * dashSpeed;
        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
        {
            FinishDash();
        }
    }

    private void FinishDash()
    {
        IsDashing = false;
        rb.gravityScale = (playerMovement != null && playerMovement.IsTopDown) ? 0f : originalGravity;
        rb.linearVelocity = Vector2.zero;
    }
}
