using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Jefe Final del Nivel 3: Alienígena Supremo.
/// Ataques del diseño:
/// 1) Disparos de energía (ráfaga en abanico)
/// 2) Onda expansiva (ataque radial con aviso)
/// 3) Invocación de criaturas (invoca aliens en la cabina)
/// </summary>
[RequireComponent(typeof(HealthSystem), typeof(Rigidbody2D))]
public class SupremeAlienBoss : MonoBehaviour
{
    [Header("Configuración del Jefe")]
    [SerializeField] private float moveSpeed = 2.4f;
    [SerializeField] private float attackInterval = 2.2f;
    [SerializeField] private int energyShotDamage = 20;
    [SerializeField] private int shockwaveDamage = 30;
    [SerializeField] private float shockwaveRadius = 4.2f;
    [SerializeField] private int maxSummonedMinions = 3;

    [Header("Sprites")]
    [SerializeField] private Sprite projectileSprite;
    [SerializeField] private Sprite ringVfxSprite;
    [SerializeField] private Sprite minionSprite;

    [Header("Recompensa al Morir")]
    [SerializeField] private GameObject navigationCoreToReveal;

    private HealthSystem health;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform playerTarget;
    private readonly List<GameObject> activeMinions = new List<GameObject>();

    private bool bossActive;
    private float nextActionTime;
    private int attackIndex;

    private void Awake()
    {
        health = GetComponent<HealthSystem>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnHealthChanged += HandleBossHealthChanged;
            health.OnDeath += HandleBossDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthChanged -= HandleBossHealthChanged;
            health.OnDeath -= HandleBossDeath;
        }
    }

    public void Configure(Sprite projSprite, Sprite ringSprite, Sprite minionSpr, GameObject navCore)
    {
        projectileSprite = projSprite;
        ringVfxSprite = ringSprite;
        minionSprite = minionSpr;
        navigationCoreToReveal = navCore;

        if (health != null)
            health.ConfigureHealth(450, false);
    }

    public void ActivateBoss()
    {
        if (bossActive) return;
        bossActive = true;
        nextActionTime = Time.time + 1.1f;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowBossBar("ALIENÍGENA SUPREMO", health.CurrentHealth, health.MaxHealth);
            GameHUD.Instance.ShowMessage("ALIENÍGENA SUPREMO", "¡Has despertado al guardián de la señal! Nadie escapará.", 3.5f);
        }
    }

    private void Update()
    {
        if (!bossActive || health.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
            if (playerTarget == null) return;
        }

        Vector2 toPlayer = playerTarget.position - transform.position;
        float dist = toPlayer.magnitude;
        Vector2 dir = dist > 0.01f ? toPlayer / dist : Vector2.left;

        if (spriteRenderer != null)
            spriteRenderer.flipX = dir.x < 0;

        // Mantener presión moderada sobre el astronauta
        rb.linearVelocity = dist > 3.5f ? dir * moveSpeed : Vector2.zero;

        if (Time.time >= nextActionTime)
        {
            ExecuteNextAttack(dir);
            nextActionTime = Time.time + attackInterval;
        }
    }

    private void ExecuteNextAttack(Vector2 dirToPlayer)
    {
        int phaseStep = attackIndex % 3;
        attackIndex++;

        switch (phaseStep)
        {
            case 0:
                FireEnergySpread(dirToPlayer);
                break;
            case 1:
                TriggerShockwave();
                break;
            case 2:
                SummonCreatures();
                break;
        }
    }

    private void FireEnergySpread(Vector2 centerDir)
    {
        float[] angles = { -28f, -14f, 0f, 14f, 28f };
        foreach (float angle in angles)
        {
            Vector2 shotDir = Quaternion.Euler(0f, 0f, angle) * centerDir;
            GameObject projGO = new GameObject("BossEnergyShot");
            projGO.transform.position = transform.position + (Vector3)(shotDir * 0.8f);

            var sr = projGO.AddComponent<SpriteRenderer>();
            sr.sprite = projectileSprite;
            sr.sortingOrder = 12;

            var prb = projGO.AddComponent<Rigidbody2D>();
            prb.gravityScale = 0f;

            var col = projGO.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.25f;

            var proj = projGO.AddComponent<Projectile2D>();
            proj.Initialize(shotDir, "Player", energyShotDamage, 9.5f, 16f, new Color(0.8f, 0.25f, 1f, 1f), 1.4f);
        }
    }

    private void TriggerShockwave()
    {
        if (ringVfxSprite != null)
        {
            GameObject ring = new GameObject("BossShockwaveVFX");
            ring.transform.position = transform.position;
            ring.transform.localScale = Vector3.one * (shockwaveRadius * 1.15f);
            var sr = ring.AddComponent<SpriteRenderer>();
            sr.sprite = ringVfxSprite;
            sr.color = new Color(0.9f, 0.3f, 1f, 0.85f);
            sr.sortingOrder = 14;
            Destroy(ring, 0.32f);
        }

        if (playerTarget != null && Vector2.Distance(transform.position, playerTarget.position) <= shockwaveRadius)
        {
            if (playerTarget.TryGetComponent<HealthSystem>(out var playerHealth))
            {
                playerHealth.TakeDamage(shockwaveDamage);
            }
        }
    }

    private void SummonCreatures()
    {
        activeMinions.RemoveAll(m => m == null);
        if (activeMinions.Count >= maxSummonedMinions)
        {
            FireEnergySpread((playerTarget.position - transform.position).normalized);
            return;
        }

        for (int i = 0; i < 2 && activeMinions.Count < maxSummonedMinions; i++)
        {
            Vector3 offset = new Vector3(i == 0 ? -1.8f : 1.8f, -1.2f, 0f);
            GameObject minion = new GameObject("SummonedAlien");
            minion.transform.position = transform.position + offset;
            minion.tag = "Enemy";
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer != -1) minion.layer = enemyLayer;

            var sr = minion.AddComponent<SpriteRenderer>();
            sr.sprite = minionSprite;
            sr.sortingOrder = 10;
            minion.transform.localScale = new Vector3(0.65f, 0.65f, 1f);

            var mrb = minion.AddComponent<Rigidbody2D>();
            mrb.gravityScale = 0f;
            mrb.freezeRotation = true;

            var col = minion.AddComponent<CircleCollider2D>();
            col.radius = 0.38f;

            minion.AddComponent<HealthSystem>();
            var ai = minion.AddComponent<EnemyAI2D>();
            ai.Configure(EnemyAI2D.EnemyType.AlienCreature, 3.8f, 45, 12, 1.3f, projectileSprite, true);

            activeMinions.Add(minion);
        }
    }

    private void HandleBossHealthChanged(int current, int max)
    {
        if (bossActive && GameHUD.Instance != null)
            GameHUD.Instance.UpdateBossBar(current, max);
    }

    private void HandleBossDeath()
    {
        activeMinions.RemoveAll(m => m == null);
        foreach (GameObject m in activeMinions)
        {
            Destroy(m);
        }

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.HideBossBar();
            GameHUD.Instance.ShowMessage("SISTEMA ASTRA-07", "¡Alienígena Supremo derrotado! Recoge el Núcleo de navegación.", 4f);
        }

        if (navigationCoreToReveal != null)
            navigationCoreToReveal.SetActive(true);
    }
}
