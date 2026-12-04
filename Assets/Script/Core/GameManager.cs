using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager — singleton persistente entre escenas de SPACE DUNGEON.
/// Administra salud, armamento desbloqueado, piezas recuperadas de la nave ASTRA-07
/// y la transición entre MainMenu y los 3 niveles.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Salud del Astronauta")]
    [SerializeField] private int playerMaxHealth = 100;

    public int PlayerMaxHealth => playerMaxHealth;
    public int PlayerCurrentHealth { get; private set; }
    public int CurrentLevelIndex { get; private set; } = 1;

    [Header("Armas Desbloqueadas")]
    public bool HasElectricBeam { get; private set; }
    public bool HasGrenade { get; private set; }
    public int GrenadeAmmo { get; private set; }
    public bool HasPlasmaRifle { get; private set; }

    [Header("Piezas de ASTRA-07")]
    public bool HasEnergyBattery { get; private set; }
    public bool HasEnergyGenerator { get; private set; }
    public bool HasNavigationCore { get; private set; }

    [Header("Nombres de Escenas")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string level1Scene = "Level1_AlienPlanet";
    [SerializeField] private string level2Scene = "Level2_ExtraterrestrialBase";
    [SerializeField] private string level3Scene = "Level3_AbandonedShip";

    public event System.Action OnStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetCampaignState();
    }

    public void ResetCampaignState()
    {
        PlayerCurrentHealth = playerMaxHealth;
        CurrentLevelIndex = 1;
        HasElectricBeam = false;
        HasGrenade = false;
        GrenadeAmmo = 0;
        HasPlasmaRifle = false;
        HasEnergyBattery = false;
        HasEnergyGenerator = false;
        HasNavigationCore = false;
        OnStateChanged?.Invoke();
    }

    public void StartNewGame()
    {
        ResetCampaignState();
        LoadLevel(1);
    }

    public void LoadLevel(int levelIndex)
    {
        Time.timeScale = 1f;
        CurrentLevelIndex = levelIndex;

        // Si el jugador inicia directo en Nivel 2 o 3 para probar, asegurar armas previas disponibles
        if (levelIndex >= 2 && !HasElectricBeam) HasElectricBeam = true;
        if (levelIndex >= 3)
        {
            HasElectricBeam = true;
            if (!HasGrenade) { HasGrenade = true; GrenadeAmmo = Mathf.Max(GrenadeAmmo, 5); }
            HasPlasmaRifle = true;
        }

        string sceneName = levelIndex switch
        {
            1 => level1Scene,
            2 => level2Scene,
            3 => level3Scene,
            _ => mainMenuScene
        };

        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextLevel()
    {
        if (CurrentLevelIndex >= 3)
        {
            TriggerVictory();
            return;
        }
        PlayerCurrentHealth = playerMaxHealth;
        LoadLevel(CurrentLevelIndex + 1);
    }

    public void RestartCurrentLevel()
    {
        Time.timeScale = 1f;
        PlayerCurrentHealth = playerMaxHealth;
        LoadLevel(CurrentLevelIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        ResetCampaignState();
        SceneManager.LoadScene(mainMenuScene);
    }

    public void SetPlayerHealth(int newHealth)
    {
        PlayerCurrentHealth = Mathf.Clamp(newHealth, 0, playerMaxHealth);
        OnStateChanged?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        SetPlayerHealth(PlayerCurrentHealth - amount);
        if (PlayerCurrentHealth <= 0)
        {
            TriggerGameOver();
        }
    }

    public void UnlockElectricBeam()
    {
        HasElectricBeam = true;
        OnStateChanged?.Invoke();
    }

    public void AddGrenades(int count)
    {
        HasGrenade = true;
        GrenadeAmmo += count;
        OnStateChanged?.Invoke();
    }

    public bool ConsumeGrenade()
    {
        if (!HasGrenade || GrenadeAmmo <= 0) return false;
        GrenadeAmmo--;
        OnStateChanged?.Invoke();
        return true;
    }

    public void UnlockPlasmaRifle()
    {
        HasPlasmaRifle = true;
        OnStateChanged?.Invoke();
    }

    public void CollectShipPart(ShipPartCollectible.PartType partType)
    {
        switch (partType)
        {
            case ShipPartCollectible.PartType.EnergyBattery:
                HasEnergyBattery = true;
                Invoke(nameof(LoadNextLevel), 2.2f);
                break;

            case ShipPartCollectible.PartType.EnergyGenerator:
                HasEnergyGenerator = true;
                Invoke(nameof(LoadNextLevel), 2.2f);
                break;

            case ShipPartCollectible.PartType.NavigationCore:
                HasNavigationCore = true;
                Invoke(nameof(TriggerVictory), 1.8f);
                break;
        }

        OnStateChanged?.Invoke();
    }

    public void TriggerGameOver()
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowEndPanel(false, "MISIÓN FALLIDA", "El traje del astronauta ha sufrido daños críticos.");
        }
        else
        {
            Invoke(nameof(RestartCurrentLevel), 2f);
        }
    }

    public void TriggerVictory()
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowEndPanel(true, "¡ASTRA-07 REPARADA!", "Has derrotado al Alienígena Supremo, recuperado los 3 componentes y escapado del planeta.");
        }
        else
        {
            Invoke(nameof(LoadMainMenu), 3f);
        }
    }

    public void TriggerLevelComplete()
    {
        LoadNextLevel();
    }
}
