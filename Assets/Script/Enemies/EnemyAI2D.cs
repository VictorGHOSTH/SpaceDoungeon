using UnityEngine;

/// <summary>
/// Controlador de comportamiento para enemigos terrestres y voladores de los niveles.
/// Soporta patrulla horizontal o persecución hacia el jugador.
/// </summary>
[RequireComponent(typeof(HealthSystem), typeof(Rigidbody2D))]
public class EnemyAI2D : MonoBehaviour
{
    public enum EnemyType { PatrolGround, FlyingChaser, Turret }

    [Header("Tipo de Enemigo")]
    [SerializeField] private EnemyType enemyType = EnemyType.PatrolGround;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float patrolDistance = 4f;

    [Header("Ataque")]
    [SerializeField] private int contactDamage = 15;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    private Rigidbody2D rb;
    private HealthSystem health;
    private Transform playerTarget;
    private Vector2 startPos;
    private int patrolDirection = 1;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthSystem>();
        startPos = transform.position;

        if (enemyType == EnemyType.FlyingChaser || enemyType == EnemyType.Turret)
        {
            rb.gravityScale = 0f;
        }
    }

    private void Start()
    {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            playerTarget = playerGO.transform;
        }
    }

    private void Update()
    {
        if (health.IsDead) return;

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        float distanceToPlayer = playerTarget != null ? Vector2.Distance(transform.position, playerTarget.position) : 999f;

        switch (enemyType)
        {
            case EnemyType.PatrolGround:
                HandleGroundPatrol(distanceToPlayer);
                break;
            case EnemyType.FlyingChaser:
                HandleFlyingChaser(distanceToPlayer);
                break;
            case EnemyType.Turret:
                HandleTurret(distanceToPlayer);
                break;
        }
    }

    private void HandleGroundPatrol(float distanceToPlayer)
    {
        // Si el jugador está muy cerca, persigue en X; sino patrulla
        if (distanceToPlayer <= detectionRange && playerTarget != null)
        {
            float dirX = Mathf.Sign(playerTarget.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            if (Mathf.Abs(transform.position.x - startPos.x) >= patrolDistance)
            {
                patrolDirection *= -1;
            }
            rb.linearVelocity = new Vector2(patrolDirection * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void HandleFlyingChaser(float distanceToPlayer)
    {
        if (distanceToPlayer <= detectionRange && playerTarget != null)
        {
            Vector2 dir = (playerTarget.position - transform.position).normalized;
            rb.linearVelocity = dir * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void HandleTurret(float distanceToPlayer)
    {
        rb.linearVelocity = Vector2.zero;

        if (distanceToPlayer <= detectionRange && Time.time >= nextAttackTime)
        {
            ShootAtPlayer();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void ShootAtPlayer()
    {
        if (playerTarget == null || projectilePrefab == null) return;

        Vector2 dir = (playerTarget.position - transform.position).normalized;
        Vector3 spawn = firePoint != null ? firePoint.position : transform.position;

        GameObject proj = Instantiate(projectilePrefab, spawn, Quaternion.identity);
        if (proj.TryGetComponent<Projectile2D>(out var p))
        {
            p.Initialize(dir, "Player", contactDamage, 8f);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextAttackTime)
        {
            if (collision.gameObject.TryGetComponent<HealthSystem>(out var playerHealth))
            {
                playerHealth.TakeDamage(contactDamage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }
}
