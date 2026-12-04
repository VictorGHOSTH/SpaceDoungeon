using UnityEngine;

/// <summary>
/// Granada explosiva: avanza brevemente y detona causando daño en área a todos los enemigos cercanos.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Grenade2D : MonoBehaviour
{
    private Rigidbody2D rb;
    private int damage = 80;
    private float explosionRadius = 2.8f;
    private float fuseTime = 0.55f;
    private Sprite vfxRingSprite;
    private bool exploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearDamping = 3.5f;

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Initialize(Vector2 direction, int explosionDamage, float radius, float throwSpeed, Sprite ringSprite)
    {
        damage = explosionDamage;
        explosionRadius = radius;
        vfxRingSprite = ringSprite;

        Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        rb.linearVelocity = dir * throwSpeed;

        Invoke(nameof(Explode), fuseTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (exploded) return;

        if (collision.CompareTag("Enemy"))
        {
            Explode();
        }
        else if (!collision.isTrigger && collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy") && hit.TryGetComponent<HealthSystem>(out var health))
            {
                health.TakeDamage(damage);
            }
        }

        SpawnExplosionVfx();
        Destroy(gameObject);
    }

    private void SpawnExplosionVfx()
    {
        if (vfxRingSprite == null) return;

        GameObject vfx = new GameObject("GrenadeExplosionVFX");
        vfx.transform.position = transform.position;
        vfx.transform.localScale = Vector3.one * (explosionRadius * 0.9f);
        var sr = vfx.AddComponent<SpriteRenderer>();
        sr.sprite = vfxRingSprite;
        sr.color = new Color(1f, 0.55f, 0.15f, 0.9f);
        sr.sortingOrder = 15;
        Destroy(vfx, 0.22f);
    }
}
