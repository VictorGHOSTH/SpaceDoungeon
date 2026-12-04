using UnityEngine;

/// <summary>
/// Puerta automática de las habitaciones/zonas.
/// Se cierra al iniciar el combate en una habitación y se abre cuando todos los enemigos son derrotados.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class AutomaticDoor : MonoBehaviour
{
    [SerializeField] private bool startOpen = true;
    [SerializeField] private Color openColor = new Color(0.25f, 0.95f, 0.55f, 0.22f);
    [SerializeField] private Color closedColor = new Color(1f, 0.25f, 0.3f, 0.95f);

    private BoxCollider2D doorCollider;
    private SpriteRenderer spriteRenderer;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (startOpen) Open();
        else Close();
    }

    public void ConfigureInitialState(bool openOnStart)
    {
        startOpen = openOnStart;
        if (doorCollider == null) doorCollider = GetComponent<BoxCollider2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        if (startOpen) Open();
        else Close();
    }

    public void Open()
    {
        IsOpen = true;
        if (doorCollider != null)
            doorCollider.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.color = openColor;
    }

    public void Close()
    {
        IsOpen = false;
        if (doorCollider != null)
            doorCollider.enabled = true;
        if (spriteRenderer != null)
            spriteRenderer.color = closedColor;
    }
}
