using UnityEngine;

/// <summary>
/// Sistema de salud modular para entidades (Jugador o Enemigos).
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [Header("Configuración de Salud")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private bool isPlayer = false;

    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event System.Action<int, int> OnHealthChanged; // current, max
    public event System.Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (isPlayer && GameManager.Instance != null)
        {
            GameManager.Instance.TakeDamage(damage);
        }

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        OnDeath?.Invoke();

        if (!isPlayer)
        {
            // Notificar a objetivos de nivel o destruir enemigo
            Destroy(gameObject, 0.1f);
        }
    }
}
