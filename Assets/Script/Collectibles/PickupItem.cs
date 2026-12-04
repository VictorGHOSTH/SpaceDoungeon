using UnityEngine;

/// <summary>
/// Objetos recogibles en las habitaciones: armas nuevas, munición de granadas y botiquines.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class PickupItem : MonoBehaviour
{
    public enum ItemKind
    {
        Medkit,
        ElectricBeamWeapon,
        GrenadePack,
        PlasmaRifleWeapon
    }

    [SerializeField] private ItemKind itemKind = ItemKind.Medkit;
    [SerializeField] private int amount = 35;

    private bool pickedUp;

    public void Configure(ItemKind kind, int itemAmount)
    {
        itemKind = kind;
        amount = itemAmount;
    }

    private void Update()
    {
        float bob = Mathf.Sin(Time.time * 4f) * 0.05f;
        transform.localScale = Vector3.one * (1f + bob);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (pickedUp || !other.CompareTag("Player")) return;

        pickedUp = true;

        switch (itemKind)
        {
            case ItemKind.Medkit:
                if (other.TryGetComponent<HealthSystem>(out var health))
                    health.Heal(amount);
                ShowPickupMessage("ASTRA-07", $"Botiquín médico (+{amount} HP).");
                break;

            case ItemKind.ElectricBeamWeapon:
                if (GameManager.Instance != null)
                    GameManager.Instance.UnlockElectricBeam();
                if (other.TryGetComponent<PlayerShooting2D>(out var shooterE))
                    shooterE.SelectWeapon(PlayerShooting2D.WeaponKind.ElectricBeam);
                ShowPickupMessage("ARMAMENTO", "Rayo eléctrico desbloqueado [Tecla 2]: ataque de energía en área.");
                break;

            case ItemKind.GrenadePack:
                if (GameManager.Instance != null)
                    GameManager.Instance.AddGrenades(amount);
                if (other.TryGetComponent<PlayerShooting2D>(out var shooterG))
                    shooterG.SelectWeapon(PlayerShooting2D.WeaponKind.Grenade);
                ShowPickupMessage("ARMAMENTO", $"Granadas explosivas obtenidas (+{amount}) [Tecla 3].");
                break;

            case ItemKind.PlasmaRifleWeapon:
                if (GameManager.Instance != null)
                    GameManager.Instance.UnlockPlasmaRifle();
                if (other.TryGetComponent<PlayerShooting2D>(out var shooterP))
                    shooterP.SelectWeapon(PlayerShooting2D.WeaponKind.PlasmaRifle);
                ShowPickupMessage("ARMAMENTO", "Arma de plasma desbloqueada [Tecla 4]: daño alto y largo alcance.");
                break;
        }

        Destroy(gameObject);
    }

    private void ShowPickupMessage(string speaker, string msg)
    {
        if (GameHUD.Instance != null)
            GameHUD.Instance.ShowMessage(speaker, msg, 3f);
    }
}
