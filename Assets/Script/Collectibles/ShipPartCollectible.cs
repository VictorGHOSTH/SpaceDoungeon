using UnityEngine;

/// <summary>
/// Coleccionable para las piezas de la nave ASTRA-07:
/// Nivel 1: Batería de energía.
/// Nivel 2: Generador de energía.
/// Nivel 3: Núcleo de navegación.
/// </summary>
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        Debug.Log($"[SpaceDungeon] ¡Pieza recuperada! -> {partName}");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerLevelComplete();
        }

        Destroy(gameObject);
    }
}
