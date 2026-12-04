using UnityEngine;

/// <summary>
/// Piezas recuperables de la nave ASTRA-07:
/// Nivel 1: Batería de energía.
/// Nivel 2: Generador de energía.
/// Nivel 3: Núcleo de navegación.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ShipPartCollectible : MonoBehaviour
{
    public enum PartType
    {
        EnergyBattery,     // Nivel 1
        EnergyGenerator,   // Nivel 2
        NavigationCore     // Nivel 3
    }

    [Header("Configuración de la Pieza")]
    [SerializeField] private PartType partType = PartType.EnergyBattery;
    [SerializeField] private string partName = "Batería de energía";
    [SerializeField] private string collectMessage = "Componente recuperado.";

    private bool collected;

    public void Configure(PartType type, string displayName, string message)
    {
        partType = type;
        partName = displayName;
        collectMessage = message;
    }

    private void Update()
    {
        // Efecto suave de flotación para resaltar el objetivo
        float pulse = 1f + Mathf.Sin(Time.time * 3.5f) * 0.08f;
        transform.localScale = new Vector3(pulse, pulse, 1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        collected = true;
        Debug.Log($"[SpaceDungeon] ¡Pieza recuperada! ({partType}) -> {partName}");

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowMessage("SISTEMA ASTRA-07", $"{partName} recuperado. {collectMessage}", 3.5f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CollectShipPart(partType);
        }

        Destroy(gameObject, 0.1f);
    }
}
