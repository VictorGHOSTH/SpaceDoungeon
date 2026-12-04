using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Computadoras, paneles de control y restos de la nave ASTRA-07 con los que el astronauta
/// puede interactuar presionando [E] para leer mensajes narrativos o activar mecanismos.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class InteractiveTerminal : MonoBehaviour
{
    [Header("Narrativa")]
    [SerializeField] private string speaker = "COMPUTADORA EXTRATERRESTRE";
    [SerializeField] [TextArea(2, 4)] private string message = "Intruso detectado.";
    [SerializeField] private string promptText = "Presiona [E] para revisar terminal";
    [SerializeField] private bool triggerAutomaticallyOnFirstEnter = false;

    [Header("Mecanismo opcional")]
    [SerializeField] private AutomaticDoor doorToOpen;
    [SerializeField] private SupremeAlienBoss bossToAwaken;

    private bool playerNearby;
    private bool triggeredOnce;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Configure(
        string speakerName,
        string dialogue,
        string prompt,
        bool autoTrigger,
        AutomaticDoor door = null,
        SupremeAlienBoss boss = null)
    {
        speaker = speakerName;
        message = dialogue;
        promptText = prompt;
        triggerAutomaticallyOnFirstEnter = autoTrigger;
        doorToOpen = door;
        bossToAwaken = boss;
    }

    private void Update()
    {
        if (!playerNearby) return;

        var kb = Keyboard.current;
        if (kb != null && kb.eKey.wasPressedThisFrame)
        {
            ActivateTerminal();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerNearby = true;

        if (triggerAutomaticallyOnFirstEnter && !triggeredOnce)
        {
            ActivateTerminal();
        }
        else if (GameHUD.Instance != null)
        {
            GameHUD.Instance.ShowInteractionHint(promptText);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerNearby = false;
        if (GameHUD.Instance != null)
            GameHUD.Instance.HideInteractionHint();
    }

    private void ActivateTerminal()
    {
        triggeredOnce = true;

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.HideInteractionHint();
            GameHUD.Instance.ShowMessage(speaker, message, 4f);
        }

        if (doorToOpen != null)
            doorToOpen.Open();

        if (bossToAwaken != null)
            bossToAwaken.ActivateBoss();
    }
}
