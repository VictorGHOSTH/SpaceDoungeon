using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Sistema multi-arma del astronauta según el diseño de SPACE DUNGEON:
/// 1) Pistola láser (inicial: daño bajo, disparo rápido, alcance medio)
/// 2) Rayo eléctrico (Nivel 2+: daño medio, ataque en área cercana)
/// 3) Granada (Nivel 2+: daño alto en área, uso limitado)
/// 4) Arma de plasma (Nivel 3: daño alto, mayor alcance)
/// </summary>
public class PlayerShooting2D : MonoBehaviour
{
    public enum WeaponKind
    {
        LaserPistol = 0,
        ElectricBeam = 1,
        Grenade = 2,
        PlasmaRifle = 3
    }

    [Header("Sprites de Proyectiles / VFX")]
    [SerializeField] private Sprite laserProjectileSprite;
    [SerializeField] private Sprite grenadeSprite;
    [SerializeField] private Sprite ringVfxSprite;
    [SerializeField] private Transform firePoint;

    [Header("Pistola Láser")]
    [SerializeField] private float laserFireRate = 0.22f;
    [SerializeField] private int laserDamage = 25;
    [SerializeField] private float laserSpeed = 16f;
    [SerializeField] private float laserRange = 11f;

    [Header("Rayo Eléctrico")]
    [SerializeField] private float electricFireRate = 0.45f;
    [SerializeField] private int electricDamage = 35;
    [SerializeField] private float electricRange = 4.2f;

    [Header("Granada")]
    [SerializeField] private float grenadeFireRate = 0.65f;
    [SerializeField] private int grenadeDamage = 85;
    [SerializeField] private float grenadeRadius = 2.8f;

    [Header("Arma de Plasma")]
    [SerializeField] private float plasmaFireRate = 0.4f;
    [SerializeField] private int plasmaDamage = 55;
    [SerializeField] private float plasmaSpeed = 13f;
    [SerializeField] private float plasmaRange = 16f;

    [Header("Referencias")]
    [SerializeField] private PlayerMovement2D playerMovement;

    private float nextFireTime;
    public WeaponKind CurrentWeapon { get; private set; } = WeaponKind.LaserPistol;

    public event System.Action<WeaponKind> OnWeaponChanged;

    private void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement2D>();
    }

    private void Start()
    {
        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

    private void Update()
    {
        HandleWeaponSwitchInput();
        HandleFireInput();
    }

    public void ConfigureVisuals(Sprite laserSpr, Sprite grenadeSpr, Sprite ringSpr)
    {
        laserProjectileSprite = laserSpr;
        grenadeSprite = grenadeSpr;
        ringVfxSprite = ringSpr;
    }

    public bool IsWeaponUnlocked(WeaponKind kind)
    {
        if (kind == WeaponKind.LaserPistol) return true;
        if (GameManager.Instance == null) return true;

        return kind switch
        {
            WeaponKind.ElectricBeam => GameManager.Instance.HasElectricBeam,
            WeaponKind.Grenade => GameManager.Instance.HasGrenade && GameManager.Instance.GrenadeAmmo > 0,
            WeaponKind.PlasmaRifle => GameManager.Instance.HasPlasmaRifle,
            _ => false
        };
    }

    public void SelectWeapon(WeaponKind kind)
    {
        if (!IsWeaponUnlocked(kind) && kind != WeaponKind.LaserPistol) return;
        CurrentWeapon = kind;
        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

    private void HandleWeaponSwitchInput()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.digit1Key.wasPressedThisFrame) SelectWeapon(WeaponKind.LaserPistol);
            if (kb.digit2Key.wasPressedThisFrame) SelectWeapon(WeaponKind.ElectricBeam);
            if (kb.digit3Key.wasPressedThisFrame) SelectWeapon(WeaponKind.Grenade);
            if (kb.digit4Key.wasPressedThisFrame) SelectWeapon(WeaponKind.PlasmaRifle);
            if (kb.qKey.wasPressedThisFrame) CycleWeapon(1);
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float scrollY = mouse.scroll.ReadValue().y;
            if (scrollY > 0.1f) CycleWeapon(-1);
            else if (scrollY < -0.1f) CycleWeapon(1);
        }
    }

    private void CycleWeapon(int step)
    {
        int total = 4;
        int current = (int)CurrentWeapon;
        for (int i = 1; i <= total; i++)
        {
            int candidate = (current + i * step + total) % total;
            WeaponKind kind = (WeaponKind)candidate;
            if (IsWeaponUnlocked(kind))
            {
                SelectWeapon(kind);
                return;
            }
        }
    }

    private void HandleFireInput()
    {
        bool fireHeld = false;
        var mouse = Mouse.current;
        var kb = Keyboard.current;
        var gp = Gamepad.current;

        if (mouse != null && mouse.leftButton.isPressed) fireHeld = true;
        if (kb != null && (kb.jKey.isPressed || kb.enterKey.isPressed)) fireHeld = true;
        if (gp != null && gp.buttonWest.isPressed) fireHeld = true;

        if (!fireHeld || Time.time < nextFireTime) return;

        FireCurrentWeapon();
    }

    private Vector2 GetAimDirection()
    {
        var mouse = Mouse.current;
        if (mouse != null && Camera.main != null)
        {
            Vector3 mScreen = mouse.position.ReadValue();
            mScreen.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
            Vector3 mWorld = Camera.main.ScreenToWorldPoint(mScreen);
            Vector2 delta = (Vector2)(mWorld - transform.position);
            if (delta.sqrMagnitude > 0.01f)
            {
                return delta.normalized;
            }
        }

        if (playerMovement != null)
            return playerMovement.LastMoveDirection;

        return Vector2.right;
    }

    private void FireCurrentWeapon()
    {
        Vector2 dir = GetAimDirection();
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + (Vector3)(dir * 0.55f);

        switch (CurrentWeapon)
        {
            case WeaponKind.LaserPistol:
                SpawnProjectile(spawnPos, dir, laserDamage, laserSpeed, laserRange, new Color(0.25f, 0.9f, 1f, 1f), 1f);
                nextFireTime = Time.time + laserFireRate;
                break;

            case WeaponKind.ElectricBeam:
                FireElectricBeam(dir);
                nextFireTime = Time.time + electricFireRate;
                break;

            case WeaponKind.Grenade:
                if (GameManager.Instance == null || GameManager.Instance.ConsumeGrenade())
                {
                    SpawnGrenade(spawnPos, dir);
                    nextFireTime = Time.time + grenadeFireRate;
                    if (GameManager.Instance != null && GameManager.Instance.GrenadeAmmo <= 0)
                    {
                        SelectWeapon(WeaponKind.LaserPistol);
                    }
                    else
                    {
                        OnWeaponChanged?.Invoke(CurrentWeapon);
                    }
                }
                else
                {
                    SelectWeapon(WeaponKind.LaserPistol);
                }
                break;

            case WeaponKind.PlasmaRifle:
                SpawnProjectile(spawnPos, dir, plasmaDamage, plasmaSpeed, plasmaRange, new Color(0.85f, 0.3f, 1f, 1f), 1.65f);
                nextFireTime = Time.time + plasmaFireRate;
                break;
        }
    }

    private void SpawnProjectile(Vector3 pos, Vector2 dir, int damage, float speed, float range, Color color, float scale)
    {
        GameObject go = new GameObject("PlayerProjectile");
        go.transform.position = pos;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = laserProjectileSprite;
        sr.sortingOrder = 12;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.2f;

        var proj = go.AddComponent<Projectile2D>();
        proj.Initialize(dir, "Enemy", damage, speed, range, color, scale);
    }

    private void FireElectricBeam(Vector2 dir)
    {
        Vector3 center = transform.position + (Vector3)(dir * (electricRange * 0.45f));
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, electricRange * 0.65f);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy") && hit.TryGetComponent<HealthSystem>(out var health))
            {
                health.TakeDamage(electricDamage);
            }
        }

        if (ringVfxSprite != null)
        {
            GameObject arc = new GameObject("ElectricArcVFX");
            arc.transform.position = center;
            arc.transform.localScale = Vector3.one * (electricRange * 0.85f);
            var sr = arc.AddComponent<SpriteRenderer>();
            sr.sprite = ringVfxSprite;
            sr.color = new Color(0.45f, 0.95f, 1f, 0.85f);
            sr.sortingOrder = 14;
            Destroy(arc, 0.14f);
        }
    }

    private void SpawnGrenade(Vector3 pos, Vector2 dir)
    {
        GameObject go = new GameObject("ThrownGrenade");
        go.transform.position = pos;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = grenadeSprite != null ? grenadeSprite : laserProjectileSprite;
        sr.color = new Color(0.4f, 1f, 0.5f, 1f);
        sr.sortingOrder = 12;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.22f;

        var g = go.AddComponent<Grenade2D>();
        g.Initialize(dir, grenadeDamage, grenadeRadius, 9.5f, ringVfxSprite);
    }
}
