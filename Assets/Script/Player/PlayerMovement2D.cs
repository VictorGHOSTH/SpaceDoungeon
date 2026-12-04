using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controla el movimiento del astronauta en SPACE DUNGEON (vista superior 2D / 4 direcciones).
/// Compatible con el nuevo Input System de Unity 6 (Keyboard / Gamepad / Mouse).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6.5f;

    [Header("Top-Down Mode")]
    [Tooltip("En vista desde arriba (Dungeon Crawler), desactiva gravedad y habilita movimiento en 4 direcciones.")]
    [SerializeField] private bool topDownMode = true;

    [Header("Side-Scroller Jump (solo si topDownMode = false)")]
    [SerializeField] private float jumpForce = 12f;

    [Header("References")]
    [SerializeField] private PlayerGroundCheck groundCheck;
    [SerializeField] private PlayerCollision2D collisionCheck;
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool jumpRequested;

    public float HorizontalInput => moveInput.x;
    public Vector2 MoveInput => moveInput;
    public Vector2 LastMoveDirection { get; private set; } = Vector2.right;
    public int FacingDirection { get; private set; } = 1;
    public bool IsTopDown => topDownMode;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (playerDash == null)
            playerDash = GetComponent<PlayerDash>();

        if (topDownMode)
        {
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
        }
    }

    private void Update()
    {
        ReadInput();
        UpdateDirection();
    }

    private void FixedUpdate()
    {
        if (playerDash != null && playerDash.IsDashing)
            return;

        if (topDownMode)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
            Jump();
        }
    }

    private void ReadInput()
    {
        Vector2 input = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;

            if (topDownMode)
            {
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
            }
            else if (kb.spaceKey.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 stick = gp.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.04f)
            {
                input = topDownMode ? stick : new Vector2(stick.x, 0f);
            }
            if (!topDownMode && gp.buttonSouth.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
        }

        moveInput = input.sqrMagnitude > 1f ? input.normalized : input;

        if (moveInput.sqrMagnitude > 0.01f)
        {
            LastMoveDirection = moveInput.normalized;
        }
    }

    private void Jump()
    {
        if (!jumpRequested) return;

        if (groundCheck != null && groundCheck.IsGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        jumpRequested = false;
    }

    private void UpdateDirection()
    {
        // Si hay cámara y ratón, orientar el sprite hacia el cursor para apuntar cómodamente
        var mouse = Mouse.current;
        if (topDownMode && mouse != null && Camera.main != null)
        {
            Vector3 mouseScreen = mouse.position.ReadValue();
            mouseScreen.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
            float dx = mouseWorld.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f)
            {
                FacingDirection = dx >= 0 ? 1 : -1;
            }
        }
        else if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            FacingDirection = moveInput.x > 0 ? 1 : -1;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = FacingDirection < 0;
        }
    }
}
