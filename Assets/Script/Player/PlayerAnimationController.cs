using UnityEngine;

/// <summary>
/// Controla las animaciones del astronauta en función del movimiento, esquive y daño.
/// </summary>
[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    private static readonly int ParamSpeed = Animator.StringToHash("Speed");
    private static readonly int ParamIsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int ParamVerticalVelocity = Animator.StringToHash("VerticalVelocity");
    private static readonly int ParamIsDashing = Animator.StringToHash("IsDashing");
    private static readonly int ParamHurt = Animator.StringToHash("Hurt");
    private static readonly int ParamDeath = Animator.StringToHash("Death");

    [Header("Referencias")]
    [SerializeField] private PlayerMovement2D playerMovement;
    [SerializeField] private PlayerGroundCheck groundCheck;
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private HealthSystem healthSystem;

    private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (playerMovement == null) playerMovement = GetComponent<PlayerMovement2D>();
        if (playerDash == null) playerDash = GetComponent<PlayerDash>();
        if (healthSystem == null) healthSystem = GetComponent<HealthSystem>();
    }

    private void OnEnable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDamaged += HandleDamaged;
            healthSystem.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDamaged -= HandleDamaged;
            healthSystem.OnDeath -= HandleDeath;
        }
    }

    private void Update()
    {
        float speed = playerMovement != null ? playerMovement.MoveInput.magnitude : 0f;
        float verticalVel = (playerMovement != null && playerMovement.IsTopDown)
            ? 0f
            : (rb != null ? rb.linearVelocity.y : 0f);
        bool grounded = (playerMovement != null && playerMovement.IsTopDown)
            ? true
            : (groundCheck != null && groundCheck.IsGrounded);
        bool dashing = playerDash != null && playerDash.IsDashing;

        animator.SetFloat(ParamSpeed, speed);
        animator.SetBool(ParamIsGrounded, grounded);
        animator.SetFloat(ParamVerticalVelocity, verticalVel);
        animator.SetBool(ParamIsDashing, dashing);
    }

    private void HandleDamaged()
    {
        animator.SetTrigger(ParamHurt);
    }

    private void HandleDeath()
    {
        animator.SetTrigger(ParamDeath);
    }

    public void TriggerAnimation(string triggerName)
    {
        animator.SetTrigger(triggerName);
    }
}
