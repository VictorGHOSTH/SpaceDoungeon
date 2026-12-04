using UnityEngine;

/// <summary>
/// Proyectil 2D para vista superior (Pistola láser, Arma de plasma y disparos enemigos).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile2D : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 20;
    [SerializeField] private float maxRange = 12f;
    [SerializeField] private string targetTag = "Enemy";

    private Rigidbody2D rb;
    private Vector3 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Initialize(Vector2 direction, string targetTagToHit, int damageAmount = 20, float projectileSpeed = 15f, float range = 12f, Color? tint = null, float scale = 1f)
    {
        targetTag = targetTagToHit;
        damage = damageAmount;
        speed = projectileSpeed;
        maxRange = Mathf.Max(1f, range);
        startPos = transform.position;

        Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        rb.linearVelocity = dir * speed;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localScale = Vector3.one * scale;

        if (tint.HasValue && TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr.color = tint.Value;
        }

        float maxLifetime = (maxRange / Mathf.Max(0.1f, speed)) + 0.1f;
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        if (Vector3.Distance(startPos, transform.position) >= maxRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger)
        {
            // Solo impactar triggers si pertenecen al objetivo real (por ejemplo collider hitbox)
            if (!collision.CompareTag(targetTag)) return;
        }

        if (collision.CompareTag(targetTag))
        {
            if (collision.TryGetComponent<HealthSystem>(out var health))
            {
                health.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }

        int groundLayer = LayerMask.NameToLayer("Ground");
        int wallLayer = LayerMask.NameToLayer("Wall");
        if (collision.gameObject.layer == groundLayer || (wallLayer != -1 && collision.gameObject.layer == wallLayer))
        {
            Destroy(gameObject);
        }
    }
}
