using UnityEngine;

/// <summary>
/// IA top-down 2D para los enemigos de SPACE DUNGEON:
/// - SmallAlien: persecución y golpe cuerpo a cuerpo.
/// - AlienCreature: desplazamiento rápido y embestida.
/// - SecurityRobot: combate a distancia con cañón láser.
/// - Drone: movimiento aéreo y disparos de proyectiles de energía.
/// - AutoTurret: sistema de defensa fijo con cañón automático.
/// </summary>
[RequireComponent(typeof(HealthSystem), typeof(Rigidbody2D))]
public class EnemyAI2D : MonoBehaviour
{
    public enum EnemyType
    {
        SmallAlien = 0,
        AlienCreature = 1,
        SecurityRobot = 2,
        Drone = 3,
        AutoTurret = 4
    }

    [Header("Tipo de Enemigo")]
    [SerializeField] private EnemyType enemyType = EnemyType.SmallAlien;
    [SerializeField] private bool startActive = false;

    [Header("Movimiento y Detección")]
    [SerializeField] private float moveSpeed = 3.2f;
    [SerializeField] private float detectionRange = 14f;
    [SerializeField] private float preferredShootDistance = 4.8f;

    [Header("Combate")]
    [SerializeField] private int contactDamage = 15;
    [SerializeField] private int projectileDamage = 15;
    [SerializeField] private float attackCooldown = 1.25f;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private Sprite projectileSprite;

    private Rigidbody2D rb;
    private HealthSystem health;
    private SpriteRenderer spriteRenderer;
    private Transform playerTarget;

    private bool isRoomActive;
    private float nextAttackTime;
    private float nextLungeTime;
    private float lungeUntil;
    private Vector2 lungeDir;
    private float strafeSign = 1f;
    private float strafeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthSystem>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        isRoomActive = startActive;
    }

    private void Start()
    {
        FindPlayer();
    }

    public void Configure(EnemyType type, float speed, int maxHp, int dmg, float cooldown, Sprite projSprite, bool activeNow = false)
    {
        enemyType = type;
        moveSpeed = speed;
        contactDamage = dmg;
        projectileDamage = dmg;
        attackCooldown = cooldown;
        projectileSprite = projSprite;
        startActive = activeNow;
        isRoomActive = activeNow;

        if (health != null)
            health.ConfigureHealth(maxHp, false);

        if (rb != null && enemyType == EnemyType.AutoTurret)
            rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void SetRoomActive(bool active)
    {
        isRoomActive = active;
        if (!active && rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
    }

    private void Update()
    {
        if (health != null && health.IsDead)
        {
            if (rb.bodyType == RigidbodyType2D.Dynamic)
                rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!isRoomActive)
        {
            if (rb.bodyType == RigidbodyType2D.Dynamic)
                rb.linearVelocity = Vector2.zero;
            return;
        }

        if (playerTarget == null)
        {
            FindPlayer();
            if (playerTarget == null) return;
        }

        Vector2 toPlayer = playerTarget.position - transform.position;
        float dist = toPlayer.magnitude;
        Vector2 dir = dist > 0.001f ? toPlayer / dist : Vector2.right;

        if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.05f)
            spriteRenderer.flipX = dir.x < 0;

        switch (enemyType)
        {
            case EnemyType.SmallAlien:
                rb.linearVelocity = dist <= detectionRange ? dir * moveSpeed : Vector2.zero;
                break;

            case EnemyType.AlienCreature:
                HandleCreatureLunge(dir, dist);
                break;

            case EnemyType.SecurityRobot:
                HandleRangedUnit(dir, dist, new Color(1f, 0.3f, 0.25f, 1f));
                break;

            case EnemyType.Drone:
                HandleDrone(dir, dist);
                break;

            case EnemyType.AutoTurret:
                HandleTurret(dir, dist);
                break;
        }
    }

    private void HandleCreatureLunge(Vector2 dir, float dist)
    {
        if (Time.time < lungeUntil)
        {
            rb.linearVelocity = lungeDir * (moveSpeed * 2.4f);
            return;
        }

        if (dist <= 4.5f && Time.time >= nextLungeTime)
        {
            lungeDir = dir;
            lungeUntil = Time.time + 0.26f;
            nextLungeTime = Time.time + 1.8f;
            rb.linearVelocity = lungeDir * (moveSpeed * 2.4f);
            return;
        }

        rb.linearVelocity = dist <= detectionRange ? dir * moveSpeed : Vector2.zero;
    }

    private void HandleRangedUnit(Vector2 dir, float dist, Color shotColor)
    {
        if (dist > detectionRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (dist > preferredShootDistance)
            rb.linearVelocity = dir * moveSpeed;
        else if (dist < preferredShootDistance * 0.55f)
            rb.linearVelocity = -dir * (moveSpeed * 0.7f);
        else
            rb.linearVelocity = Vector2.zero;

        if (Time.time >= nextAttackTime)
        {
            ShootProjectile(dir, shotColor, 1f);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void HandleDrone(Vector2 dir, float dist)
    {
        if (dist > detectionRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        strafeTimer -= Time.deltaTime;
        if (strafeTimer <= 0f)
        {
            strafeSign *= -1f;
            strafeTimer = 1.6f;
        }

        Vector2 tangent = new Vector2(-dir.y, dir.x) * strafeSign;
        Vector2 radial = dist > preferredShootDistance ? dir : (dist < 2.8f ? -dir : Vector2.zero);
        rb.linearVelocity = (radial + tangent * 0.85f).normalized * moveSpeed;

        if (Time.time >= nextAttackTime)
        {
            ShootProjectile(dir, new Color(1f, 0.75f, 0.2f, 1f), 0.9f);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void HandleTurret(Vector2 dir, float dist)
    {
        if (dist <= detectionRange && Time.time >= nextAttackTime)
        {
            ShootProjectile(dir, new Color(1f, 0.2f, 0.4f, 1f), 1.05f);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void ShootProjectile(Vector2 dir, Color color, float scale)
    {
        GameObject projGO = new GameObject("EnemyProjectile");
        projGO.transform.position = transform.position + (Vector3)(dir * 0.55f);

        var sr = projGO.AddComponent<SpriteRenderer>();
        sr.sprite = projectileSprite;
        sr.sortingOrder = 11;

        var prb = projGO.AddComponent<Rigidbody2D>();
        prb.gravityScale = 0f;

        var col = projGO.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.18f;

        var proj = projGO.AddComponent<Projectile2D>();
        proj.Initialize(dir, "Player", projectileDamage, projectileSpeed, 14f, color, scale);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!isRoomActive) return;

        if (collision.gameObject.CompareTag("Player") && Time.time >= nextAttackTime)
        {
            if (collision.gameObject.TryGetComponent<HealthSystem>(out var playerHealth))
            {
                playerHealth.TakeDamage(contactDamage);
                nextAttackTime = Time.time + 0.75f;
            }
        }
    }
}
