using System.Collections;
using UnityEngine;

/// <summary>
/// Sistema de salud modular para entidades (Astronauta, Enemigos y Jefe Final).
/// Incluye invulnerabilidad temporal (dash/daño) y parpadeo visual al recibir impacto.
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [Header("Configuración de Salud")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private bool isPlayer = false;
    [SerializeField] private float hitInvulnerabilityDuration = 0.35f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private float invulnerableUntil;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    public event System.Action<int, int> OnHealthChanged;
    public event System.Action OnDamaged;
    public event System.Action OnDeath;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        CurrentHealth = maxHealth;
    }

    private void Start()
    {
        if (isPlayer && GameManager.Instance != null)
        {
            maxHealth = GameManager.Instance.PlayerMaxHealth;
            CurrentHealth = Mathf.Clamp(GameManager.Instance.PlayerCurrentHealth, 1, maxHealth);
        }
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ConfigureHealth(int newMaxHealth, bool playerFlag)
    {
        maxHealth = Mathf.Max(1, newMaxHealth);
        isPlayer = playerFlag;
        CurrentHealth = maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void SetInvulnerable(float duration)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + duration);
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0) return;
        if (isPlayer && IsInvulnerable) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        OnDamaged?.Invoke();
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (isPlayer)
        {
            SetInvulnerable(hitInvulnerabilityDuration);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerHealth(CurrentHealth);
            }
        }

        if (gameObject.activeInHierarchy && spriteRenderer != null)
        {
            StopCoroutine(nameof(FlashDamageCoroutine));
            StartCoroutine(nameof(FlashDamageCoroutine));
        }

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        if (isPlayer && GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerHealth(CurrentHealth);
        }
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        OnDeath?.Invoke();

        if (isPlayer)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.TriggerGameOver();
        }
        else
        {
            Destroy(gameObject, 0.08f);
        }
    }

    private IEnumerator FlashDamageCoroutine()
    {
        spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }
}
