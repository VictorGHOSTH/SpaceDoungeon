using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// HUD y sistema de narrativa en pantalla para SPACE DUNGEON.
/// Se construye automáticamente en Canvas si no hay UI previa en la escena.
/// </summary>
public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    private Font uiFont;
    private Text levelTitleText;
    private Text objectiveText;
    private Text healthText;
    private Image healthFillImage;
    private Text weaponText;
    private Text roomStatusText;

    private GameObject messagePanel;
    private Text messageSpeakerText;
    private Text messageBodyText;
    private float messageHideTime;

    private GameObject hintPanel;
    private Text hintText;

    private GameObject bossPanel;
    private Text bossNameText;
    private Image bossFillImage;

    private GameObject endPanel;
    private Text endTitleText;
    private Text endDescText;

    private HealthSystem boundHealth;
    private PlayerShooting2D boundShooter;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BuildCanvasHierarchy();
    }

    private void OnDestroy()
    {
        UnbindPlayer();
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (messagePanel != null && messagePanel.activeSelf && Time.time >= messageHideTime)
        {
            messagePanel.SetActive(false);
        }
    }

    public void BindPlayer(GameObject player)
    {
        UnbindPlayer();
        if (player == null) return;

        if (player.TryGetComponent<HealthSystem>(out boundHealth))
        {
            boundHealth.OnHealthChanged += UpdateHealthBar;
            UpdateHealthBar(boundHealth.CurrentHealth, boundHealth.MaxHealth);
        }

        if (player.TryGetComponent<PlayerShooting2D>(out boundShooter))
        {
            boundShooter.OnWeaponChanged += UpdateWeaponDisplay;
            UpdateWeaponDisplay(boundShooter.CurrentWeapon);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += RefreshWeaponState;
        }
    }

    private void UnbindPlayer()
    {
        if (boundHealth != null)
            boundHealth.OnHealthChanged -= UpdateHealthBar;
        if (boundShooter != null)
            boundShooter.OnWeaponChanged -= UpdateWeaponDisplay;
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= RefreshWeaponState;
    }

    public void SetLevelInfo(string levelName, string objective)
    {
        if (levelTitleText != null) levelTitleText.text = levelName;
        if (objectiveText != null) objectiveText.text = $"Objetivo: {objective}";
    }

    public void UpdateRoomStatus(string roomName, int enemiesLeft, bool cleared)
    {
        if (roomStatusText == null) return;
        roomStatusText.text = cleared
            ? $"{roomName}: DESPEJADA"
            : $"{roomName} | Enemigos restantes: {enemiesLeft}";
        roomStatusText.color = cleared ? new Color(0.45f, 1f, 0.6f) : new Color(1f, 0.85f, 0.45f);
    }

    public void ShowMessage(string speaker, string body, float duration = 3.5f)
    {
        if (messagePanel == null) return;
        messageSpeakerText.text = speaker;
        messageBodyText.text = $"\"{body}\"";
        messagePanel.SetActive(true);
        messageHideTime = Time.time + duration;
    }

    public void ShowInteractionHint(string text)
    {
        if (hintPanel == null) return;
        hintText.text = text;
        hintPanel.SetActive(true);
    }

    public void HideInteractionHint()
    {
        if (hintPanel != null) hintPanel.SetActive(false);
    }

    public void ShowBossBar(string bossName, int current, int max)
    {
        if (bossPanel == null) return;
        bossNameText.text = bossName;
        bossPanel.SetActive(true);
        UpdateBossBar(current, max);
    }

    public void UpdateBossBar(int current, int max)
    {
        if (bossFillImage != null && max > 0)
            bossFillImage.fillAmount = Mathf.Clamp01((float)current / max);
    }

    public void HideBossBar()
    {
        if (bossPanel != null) bossPanel.SetActive(false);
    }

    public void ShowEndPanel(bool victory, string title, string description)
    {
        if (endPanel == null) return;
        endTitleText.text = title;
        endTitleText.color = victory ? new Color(0.35f, 1f, 0.65f) : new Color(1f, 0.35f, 0.35f);
        endDescText.text = description;
        endPanel.SetActive(true);
    }

    private void UpdateHealthBar(int current, int max)
    {
        if (healthText != null) healthText.text = $"TRAJE: {current}/{max}";
        if (healthFillImage != null && max > 0)
            healthFillImage.fillAmount = Mathf.Clamp01((float)current / max);
    }

    private void RefreshWeaponState()
    {
        if (boundShooter != null)
            UpdateWeaponDisplay(boundShooter.CurrentWeapon);
    }

    private void UpdateWeaponDisplay(PlayerShooting2D.WeaponKind activeWeapon)
    {
        if (weaponText == null) return;

        string activeName = activeWeapon switch
        {
            PlayerShooting2D.WeaponKind.LaserPistol => "1: Pistola Láser",
            PlayerShooting2D.WeaponKind.ElectricBeam => "2: Rayo Eléctrico",
            PlayerShooting2D.WeaponKind.Grenade => $"3: Granada ({(GameManager.Instance != null ? GameManager.Instance.GrenadeAmmo : 0)})",
            PlayerShooting2D.WeaponKind.PlasmaRifle => "4: Arma de Plasma",
            _ => "1: Pistola Láser"
        };

        string unlocked = "[1] Láser";
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.HasElectricBeam) unlocked += "  [2] Rayo";
            if (GameManager.Instance.HasGrenade) unlocked += $"  [3] Granada({GameManager.Instance.GrenadeAmmo})";
            if (GameManager.Instance.HasPlasmaRifle) unlocked += "  [4] Plasma";
        }

        weaponText.text = $"ARMA ACTIVA: {activeName}\nDisponibles: {unlocked}";
    }

    private Font GetSafeFont()
    {
        if (uiFont != null) return uiFont;
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        return uiFont;
    }

    private void BuildCanvasHierarchy()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        GameObject canvasGO = new GameObject("HUD_Canvas");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasGO.AddComponent<GraphicRaycaster>();

        // 1. Panel superior izquierdo (Nivel, Salud, Habitación)
        GameObject topLeft = CreatePanel(canvasGO.transform, "TopLeftPanel",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -18f), new Vector2(400f, 128f),
            new Color(0.05f, 0.08f, 0.14f, 0.78f));

        levelTitleText = CreateText(topLeft.transform, "LevelTitle", "SPACE DUNGEON", 18, FontStyle.Bold, Color.cyan,
            new Vector2(12f, -10f), new Vector2(376f, 26f), TextAnchor.MiddleLeft);

        objectiveText = CreateText(topLeft.transform, "Objective", "Objetivo: Explorar zona", 13, FontStyle.Normal, Color.white,
            new Vector2(12f, -34f), new Vector2(376f, 22f), TextAnchor.MiddleLeft);

        // Barra de salud
        GameObject hpBg = CreatePanel(topLeft.transform, "HP_BG",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -60f), new Vector2(260f, 20f),
            new Color(0.2f, 0.08f, 0.1f, 1f));
        GameObject hpFillGO = CreatePanel(hpBg.transform, "HP_Fill",
            new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(260f, 20f),
            new Color(0.2f, 0.9f, 0.45f, 1f));
        RectTransform hpFillRt = hpFillGO.GetComponent<RectTransform>();
        hpFillRt.anchorMin = Vector2.zero;
        hpFillRt.anchorMax = Vector2.one;
        hpFillRt.offsetMin = Vector2.zero;
        hpFillRt.offsetMax = Vector2.zero;
        healthFillImage = hpFillGO.GetComponent<Image>();
        healthFillImage.type = Image.Type.Filled;
        healthFillImage.fillMethod = Image.FillMethod.Horizontal;

        healthText = CreateText(topLeft.transform, "HP_Text", "TRAJE: 100/100", 13, FontStyle.Bold, Color.white,
            new Vector2(280f, -60f), new Vector2(115f, 22f), TextAnchor.MiddleLeft);

        roomStatusText = CreateText(topLeft.transform, "RoomStatus", "Zona de aterrizaje", 13, FontStyle.Bold, new Color(1f, 0.85f, 0.45f),
            new Vector2(12f, -90f), new Vector2(376f, 24f), TextAnchor.MiddleLeft);

        // 2. Panel inferior izquierdo (Armas y Controles)
        GameObject botLeft = CreatePanel(canvasGO.transform, "BottomLeftPanel",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 18f), new Vector2(460f, 76f),
            new Color(0.05f, 0.08f, 0.14f, 0.78f));

        weaponText = CreateText(botLeft.transform, "WeaponText", "ARMA ACTIVA: 1: Pistola Láser", 14, FontStyle.Bold, new Color(0.75f, 0.95f, 1f),
            new Vector2(12f, -8f), new Vector2(440f, 40f), TextAnchor.UpperLeft);

        CreateText(botLeft.transform, "ControlsText", "WASD Mover | Click/J Disparar | Shift/Espacio Esquivar | 1-4 Armas | E Interactuar",
            11, FontStyle.Normal, new Color(0.78f, 0.82f, 0.9f),
            new Vector2(12f, -50f), new Vector2(440f, 20f), TextAnchor.MiddleLeft);

        // 3. Panel de Narrativa (inferior centro)
        messagePanel = CreatePanel(canvasGO.transform, "NarrativePanel",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 108f), new Vector2(640f, 84f),
            new Color(0.04f, 0.07f, 0.15f, 0.92f));
        messageSpeakerText = CreateText(messagePanel.transform, "Speaker", "SISTEMA", 14, FontStyle.Bold, new Color(0.35f, 0.92f, 1f),
            new Vector2(16f, -8f), new Vector2(608f, 22f), TextAnchor.MiddleLeft);
        messageBodyText = CreateText(messagePanel.transform, "Body", "", 15, FontStyle.Normal, Color.white,
            new Vector2(16f, -32f), new Vector2(608f, 44f), TextAnchor.UpperLeft);
        messagePanel.SetActive(false);

        // 4. Hint de interacción
        hintPanel = CreatePanel(canvasGO.transform, "HintPanel",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 202f), new Vector2(360f, 34f),
            new Color(0.08f, 0.12f, 0.2f, 0.88f));
        hintText = CreateText(hintPanel.transform, "HintText", "Presiona [E] para interactuar", 13, FontStyle.Bold, Color.yellow,
            new Vector2(10f, -5f), new Vector2(340f, 24f), TextAnchor.MiddleCenter);
        hintPanel.SetActive(false);

        // 5. Barra de Jefe Final (superior centro)
        bossPanel = CreatePanel(canvasGO.transform, "BossPanel",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(440f, 54f),
            new Color(0.14f, 0.04f, 0.16f, 0.88f));
        bossNameText = CreateText(bossPanel.transform, "BossName", "ALIENÍGENA SUPREMO", 14, FontStyle.Bold, new Color(1f, 0.55f, 1f),
            new Vector2(12f, -4f), new Vector2(416f, 22f), TextAnchor.MiddleCenter);
        GameObject bossBg = CreatePanel(bossPanel.transform, "BossHP_BG",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -28f), new Vector2(400f, 16f),
            new Color(0.25f, 0.05f, 0.1f, 1f));
        GameObject bossFillGO = CreatePanel(bossBg.transform, "BossHP_Fill",
            new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(400f, 16f),
            new Color(0.85f, 0.2f, 0.95f, 1f));
        RectTransform bRt = bossFillGO.GetComponent<RectTransform>();
        bRt.anchorMin = Vector2.zero;
        bRt.anchorMax = Vector2.one;
        bRt.offsetMin = Vector2.zero;
        bRt.offsetMax = Vector2.zero;
        bossFillImage = bossFillGO.GetComponent<Image>();
        bossFillImage.type = Image.Type.Filled;
        bossFillImage.fillMethod = Image.FillMethod.Horizontal;
        bossPanel.SetActive(false);

        // 6. Panel Game Over / Victoria
        endPanel = CreatePanel(canvasGO.transform, "EndPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 240f),
            new Color(0.04f, 0.06f, 0.12f, 0.95f));
        endTitleText = CreateText(endPanel.transform, "EndTitle", "", 26, FontStyle.Bold, Color.white,
            new Vector2(20f, -24f), new Vector2(480f, 40f), TextAnchor.MiddleCenter);
        endDescText = CreateText(endPanel.transform, "EndDesc", "", 15, FontStyle.Normal, Color.white,
            new Vector2(30f, -74f), new Vector2(460f, 76f), TextAnchor.MiddleCenter);

        CreateButton(endPanel.transform, "RetryBtn", "Reintentar Nivel",
            new Vector2(-110f, -172f), new Vector2(180f, 42f), new Color(0.18f, 0.52f, 0.85f),
            () => { if (GameManager.Instance != null) GameManager.Instance.RestartCurrentLevel(); });

        CreateButton(endPanel.transform, "MenuBtn", "Menú Principal",
            new Vector2(110f, -172f), new Vector2(180f, 42f), new Color(0.28f, 0.32f, 0.42f),
            () => { if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu(); });

        endPanel.SetActive(false);
    }

    private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color bgColor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.color = bgColor;
        return go;
    }

    private Text CreateText(Transform parent, string name, string content, int size, FontStyle style, Color color, Vector2 pos, Vector2 rectSize, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = rectSize;

        Text txt = go.AddComponent<Text>();
        txt.font = GetSafeFont();
        txt.text = content;
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        return txt;
    }

    private void CreateButton(Transform parent, string name, string label, Vector2 centerOffset, Vector2 size, Color color, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnGO = new GameObject(name);
        btnGO.transform.SetParent(parent, false);
        RectTransform rt = btnGO.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = centerOffset;
        rt.sizeDelta = size;

        Image img = btnGO.AddComponent<Image>();
        img.color = color;

        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject txtGO = new GameObject("Label");
        txtGO.transform.SetParent(btnGO.transform, false);
        RectTransform trt = txtGO.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        Text txt = txtGO.AddComponent<Text>();
        txt.font = GetSafeFont();
        txt.text = label;
        txt.fontSize = 15;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
    }
}
