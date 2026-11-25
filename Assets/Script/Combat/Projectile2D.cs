using UnityEngine;

/// <summary>
/// Proyectil 2D disparado por el jugador o enemigos.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile2D : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 20;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private string targetTag = "Enemy";

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    public void Initialize(Vector2 direction, string targetTagToHit, int damageAmount = 20, float projectileSpeed = 15f)
    {
        targetTag = targetTagToHit;
        damage = damageAmount;
        speed = projectileSpeed;

        rb.linearVelocity = direction.normalized * speed;

        // Orientar sprite hacia la dirección de avance
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            if (collision.TryGetComponent<HealthSystem>(out var health))
            {
                health.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
