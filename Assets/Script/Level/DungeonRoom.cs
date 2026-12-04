using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Habitación de Dungeon Crawler en SPACE DUNGEON.
/// Al entrar el astronauta: cierra puertas, activa los enemigos de la zona y muestra narrativa.
/// Al derrotar a todos los enemigos de la habitación: abre las puertas automáticas para avanzar.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class DungeonRoom : MonoBehaviour
{
    [Header("Identidad de la Habitación")]
    [SerializeField] private string roomName = "Zona 1";
    [SerializeField] private bool lockDoorsOnEnter = true;

    [Header("Puertas y Enemigos")]
    [SerializeField] private List<AutomaticDoor> doorsToControl = new List<AutomaticDoor>();
    [SerializeField] private List<EnemyAI2D> enemies = new List<EnemyAI2D>();
    [SerializeField] private SupremeAlienBoss bossInRoom;

    [Header("Narrativa")]
    [SerializeField] private string onEnterSpeaker = "";
    [SerializeField] private string onEnterMessage = "";
    [SerializeField] private string onClearSpeaker = "SISTEMA";
    [SerializeField] private string onClearMessage = "Zona despejada. Compuertas desbloqueadas.";

    private bool activated;
    private bool cleared;
    private int aliveCount;

    private void Awake()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    public void Configure(
        string nameOfRoom,
        bool lockDoors,
        List<AutomaticDoor> doors,
        List<EnemyAI2D> roomEnemies,
        SupremeAlienBoss boss,
        string enterSpeaker,
        string enterMsg,
        string clearMsg)
    {
        roomName = nameOfRoom;
        lockDoorsOnEnter = lockDoors;
        doorsToControl = doors ?? new List<AutomaticDoor>();
        enemies = roomEnemies ?? new List<EnemyAI2D>();
        bossInRoom = boss;
        onEnterSpeaker = enterSpeaker;
        onEnterMessage = enterMsg;
        onClearMessage = clearMsg;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player")) return;
        ActivateRoom();
    }

    private void ActivateRoom()
    {
        activated = true;

        // Limpiar referencias nulas
        enemies.RemoveAll(e => e == null);
        aliveCount = enemies.Count + (bossInRoom != null ? 1 : 0);

        if (!string.IsNullOrEmpty(onEnterMessage) && GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowMessage(string.IsNullOrEmpty(onEnterSpeaker) ? "SISTEMA" : onEnterSpeaker, onEnterMessage, 3.5f);
        }

        if (aliveCount == 0)
        {
            CompleteRoom(silent: true);
            return;
        }

        if (lockDoorsOnEnter)
        {
            foreach (AutomaticDoor door in doorsToControl)
            {
                if (door != null) door.Close();
            }
        }

        foreach (EnemyAI2D enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.SetRoomActive(true);
                if (enemy.TryGetComponent<HealthSystem>(out var hs))
                {
                    hs.OnDeath += HandleEnemyDied;
                }
            }
        }

        if (bossInRoom != null)
        {
            bossInRoom.ActivateBoss();
            if (bossInRoom.TryGetComponent<HealthSystem>(out var bhs))
            {
                bhs.OnDeath += HandleEnemyDied;
            }
        }

        UpdateHudStatus();
    }

    private void HandleEnemyDied()
    {
        if (cleared) return;

        aliveCount = Mathf.Max(0, aliveCount - 1);
        UpdateHudStatus();

        if (aliveCount <= 0)
        {
            CompleteRoom(silent: false);
        }
    }

    private void CompleteRoom(bool silent)
    {
        cleared = true;

        foreach (AutomaticDoor door in doorsToControl)
        {
            if (door != null) door.Open();
        }

        if (!silent && !string.IsNullOrEmpty(onClearMessage) && GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowMessage(onClearSpeaker, onClearMessage, 3f);
        }

        UpdateHudStatus();
    }

    private void UpdateHudStatus()
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.UpdateRoomStatus(roomName, aliveCount, cleared);
        }
    }
}
