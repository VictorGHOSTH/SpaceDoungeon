using UnityEngine;

/// <summary>
/// Permite al jugador disparar proyectiles con pistola láser en la dirección que apunta/mira.
/// </summary>
public class PlayerShooting2D : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;
    [SerializeField] private int damage = 25;
    [SerializeField] private float projectileSpeed = 18f;

    [Header("Referencias")]
    [SerializeField] private PlayerMovement2D playerMovement;

    private float nextFireTime;

    private void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement2D>();
    }

    private void Update()
    {
        // Disparo con clic izquierdo del mouse o tecla J / Enter / Control
        if ((Input.GetButton("Fire1") || Input.GetKey(KeyCode.J) || Input.GetMouseButton(0)) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        Vector2 shootDirection = Vector2.right;

        // Determinar dirección por orientación del jugador o hacia el cursor si hay cámara
        if (playerMovement != null)
        {
            shootDirection = playerMovement.FacingDirection >= 0 ? Vector2.right : Vector2.left;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position + (Vector3)(shootDirection * 0.5f);

        if (projectilePrefab != null)
        {
            GameObject projGO = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
            if (projGO.TryGetComponent<Projectile2D>(out var proj))
            {
                proj.Initialize(shootDirection, "Enemy", damage, projectileSpeed);
            }
        }
        else
        {
            // Raycast alternativo si aún no hay prefab físico instanciado
            RaycastHit2D hit = Physics2D.Raycast(spawnPosition, shootDirection, 15f, LayerMask.GetMask("Enemy", "Ground"));
            if (hit.collider != null && hit.collider.CompareTag("Enemy"))
            {
                if (hit.collider.TryGetComponent<HealthSystem>(out var enemyHealth))
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }
    }
}
