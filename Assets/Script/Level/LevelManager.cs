using UnityEngine;

/// <summary>
/// LevelManager — componente por escena que inicializa el nivel:
/// posición inicial del jugador, cámara, límites del escenario y mensaje narrativo inicial.
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Información del nivel")]
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private string levelName = "Nivel 1 — Planeta Alienígena";
    [SerializeField] private string levelObjective = "Recupera la Batería de energía";

    [Header("Mensaje narrativo de inicio")]
    [SerializeField] private string openingSpeaker = "SISTEMA ASTRA-07";
    [SerializeField] private string openingMessage = "Componente de energía perdido.";

    [Header("Spawn del jugador")]
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private GameObject playerPrefab;

    [Header("Límites de la cámara")]
    [SerializeField] private bool applyBoundsToCamera = true;
    [SerializeField] private float cameraMinX = -20f;
    [SerializeField] private float cameraMaxX = 80f;
    [SerializeField] private float cameraMinY = -10f;
    [SerializeField] private float cameraMaxY = 10f;

    [Header("Referencias de escena")]
    [SerializeField] private CameraController cameraController;

    public GameObject Player { get; private set; }

    private void Start()
    {
        InitializeLevel();
    }

    public void ConfigureLevelMetadata(int index, string nameOfLevel, string objective, string speaker, string introMsg)
    {
        levelIndex = index;
        levelName = nameOfLevel;
        levelObjective = objective;
        openingSpeaker = speaker;
        openingMessage = introMsg;
    }

    private void InitializeLevel()
    {
        SpawnOrFindPlayer();
        ConfigureCamera();
        ConfigureHud();
    }

    private void SpawnOrFindPlayer()
    {
        Vector3 spawnPosition = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;

        if (playerPrefab != null)
        {
            Player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            Player = GameObject.FindGameObjectWithTag("Player");
            if (Player != null)
            {
                Player.transform.position = spawnPosition;
            }
        }
    }

    private void ConfigureCamera()
    {
        if (cameraController == null && Camera.main != null)
            cameraController = Camera.main.GetComponent<CameraController>();

        if (cameraController == null) return;

        if (Player != null)
            cameraController.SetTarget(Player.transform);

        if (applyBoundsToCamera)
            cameraController.SetBounds(cameraMinX, cameraMaxX, cameraMinY, cameraMaxY);
    }

    private void ConfigureHud()
    {
        if (GameHUD.Instance == null)
        {
            GameObject hudGO = new GameObject("GameHUD");
            hudGO.AddComponent<GameHUD>();
        }

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetLevelInfo(levelName, levelObjective);
            if (Player != null)
                GameHUD.Instance.BindPlayer(Player);

            if (!string.IsNullOrEmpty(openingMessage))
                GameHUD.Instance.ShowMessage(openingSpeaker, openingMessage, 4f);
        }
    }

    public int GetLevelIndex() => levelIndex;
    public string GetLevelName() => levelName;
}
