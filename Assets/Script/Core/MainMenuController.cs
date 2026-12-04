using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Menú principal estilizado de SPACE DUNGEON (Año 2187 — ASTRA-07).
/// Incluye fondo espacial pixel art, partículas animadas, exhibición de nave/jefe/componentes,
/// tarjetas interactivas de niveles y controles claros.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Sprites de Exhibición (asignados por LevelSceneBuilder)")]
    [SerializeField] private Sprite backdropSprite;
    [SerializeField] private Sprite shipSprite;
    [SerializeField] private Sprite astronautSprite;
    [SerializeField] private Sprite bossSprite;
    [SerializeField] private Sprite droneSprite;
    [SerializeField] private Sprite batterySprite;
    [SerializeField] private Sprite generatorSprite;
    [SerializeField] private Sprite navCoreSprite;
    [SerializeField] private Sprite crystalSprite;

    private Font uiFont;
    private RectTransform primaryButtonRt;
    private RectTransform shipRt;
    private RectTransform astronautRt;
    private RectTransform bossRt;
    private RectTransform droneRt;
    private Text badgeText;

    private readonly List<RectTransform> driftingStars = new List<RectTransform>();
    private readonly List<float> starSpeeds = new List<float>();

    private void Start()
    {
        BuildMenuUI();
    }

    private void Update()
    {
        float t = Time.time;

        // Pulso sutil del botón principal
        if (primaryButtonRt != null)
        {
            float s = 1f + Mathf.Sin(t * 3.2f) * 0.025f;
            primaryButtonRt.localScale = new Vector3(s, s, 1f);
        }

        // Pulso de alerta de transmisión
        if (badgeText != null)
        {
            float a = 0.72f + Mathf.Sin(t * 4f) * 0.28f;
            badgeText.color = new Color(0.45f, 0.96f, 1f, a);
        }

        // Flotación suave de nave, astronauta, dron y jefe
        if (shipRt != null) shipRt.anchoredPosition = new Vector2(-495f, 38f + Mathf.Sin(t * 1.4f) * 8f);
        if (astronautRt != null) astronautRt.anchoredPosition = new Vector2(-445f, -42f + Mathf.Sin(t * 2.2f) * 5f);
        if (bossRt != null) bossRt.anchoredPosition = new Vector2(495f, 15f + Mathf.Sin(t * 1.6f + 1f) * 10f);
        if (droneRt != null) droneRt.anchoredPosition = new Vector2(440f, 118f + Mathf.Cos(t * 2.5f) * 9f);

        // Movimiento de partículas estelares en el fondo
        for (int i = 0; i < driftingStars.Count; i++)
        {
            RectTransform st = driftingStars[i];
            if (st == null) continue;
            Vector2 p = st.anchoredPosition;
            p.x -= starSpeeds[i] * Time.deltaTime;
            if (p.x < -680f) p.x = 680f;
            st.anchoredPosition = p;
        }
    }

    private Font GetSafeFont()
    {
        if (uiFont != null) return uiFont;
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        return uiFont;
    }

    private void BuildMenuUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        GameObject canvasGO = new GameObject("MainMenu_Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // 1. Fondo espacial Pixel Art
        GameObject bg = CreatePanel(canvasGO.transform, "Backdrop", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.03f, 0.04f, 0.1f, 1f));
        if (backdropSprite != null)
        {
            Image bgImg = bg.GetComponent<Image>();
            bgImg.sprite = backdropSprite;
            bgImg.color = Color.white;
            bgImg.preserveAspect = false;
        }

        // Velo sutil para alto contraste de textos
        CreatePanel(canvasGO.transform, "VignetteOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.03f, 0.08f, 0.32f));

        // 2. Partículas estelares animadas
        for (int i = 0; i < 24; i++)
        {
            float px = Random.Range(-620f, 620f);
            float py = Random.Range(-320f, 340f);
            float size = Random.Range(2f, 5f);
            GameObject star = CreateCenteredPanel(canvasGO.transform, $"Star_{i}", new Vector2(px, py), new Vector2(size, size),
                new Color(0.75f, 0.95f, 1f, Random.Range(0.35f, 0.85f)));
            driftingStars.Add(star.GetComponent<RectTransform>());
            starSpeeds.Add(Random.Range(14f, 42f));
        }

        // 3. Exhibición lateral izquierda (ASTRA-07 + Astronauta + Cristales)
        if (shipSprite != null)
        {
            GameObject shipGO = CreateSpriteWidget(canvasGO.transform, "Showcase_Ship", shipSprite, new Vector2(-495f, 38f), new Vector2(165f, 165f), new Color(1f, 1f, 1f, 0.95f));
            shipRt = shipGO.GetComponent<RectTransform>();
        }
        if (astronautSprite != null)
        {
            GameObject astroGO = CreateSpriteWidget(canvasGO.transform, "Showcase_Astronaut", astronautSprite, new Vector2(-445f, -42f), new Vector2(68f, 84f), Color.white);
            astronautRt = astroGO.GetComponent<RectTransform>();
            var outline = astroGO.AddComponent<Outline>();
            outline.effectColor = new Color(0.35f, 0.92f, 1f, 0.85f);
            outline.effectDistance = new Vector2(2f, -2f);
        }
        if (crystalSprite != null)
        {
            CreateSpriteWidget(canvasGO.transform, "Showcase_Crystal_L", crystalSprite, new Vector2(-545f, -112f), new Vector2(64f, 64f), new Color(0.8f, 0.98f, 1f, 0.92f));
        }

        // 4. Exhibición lateral derecha (Alienígena Supremo + Dron)
        if (bossSprite != null)
        {
            GameObject bossGO = CreateSpriteWidget(canvasGO.transform, "Showcase_Boss", bossSprite, new Vector2(495f, 15f), new Vector2(180f, 180f), new Color(0.95f, 0.72f, 1f, 0.95f));
            bossRt = bossGO.GetComponent<RectTransform>();
            var glow = bossGO.AddComponent<Outline>();
            glow.effectColor = new Color(0.8f, 0.25f, 1f, 0.55f);
            glow.effectDistance = new Vector2(2f, -2f);
        }
        if (droneSprite != null)
        {
            GameObject droneGO = CreateSpriteWidget(canvasGO.transform, "Showcase_Drone", droneSprite, new Vector2(440f, 118f), new Vector2(68f, 68f), Color.white);
            droneRt = droneGO.GetComponent<RectTransform>();
        }

        // 5. Encabezado neón principal
        GameObject badgePanel = CreateCenteredPanel(canvasGO.transform, "MissionBadge", new Vector2(0f, 286f), new Vector2(470f, 28f), new Color(0.06f, 0.14f, 0.28f, 0.9f));
        AddNeonBorder(badgePanel, new Color(0.25f, 0.88f, 1f, 0.8f), 1.5f);
        badgeText = CreateText(badgePanel.transform, "BadgeText", "SEÑAL DETECTADA  •  AÑO 2187  •  NAVE ASTRA-07",
            13, FontStyle.Bold, new Color(0.45f, 0.96f, 1f), Vector2.zero, new Vector2(460f, 26f), TextAnchor.MiddleCenter);

        Text titleText = CreateText(canvasGO.transform, "Title", "SPACE DUNGEON", 64, FontStyle.Bold, new Color(0.35f, 0.94f, 1f),
            new Vector2(0f, 224f), new Vector2(820f, 82f), TextAnchor.MiddleCenter);
        var titleOutline = titleText.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0.05f, 0.14f, 0.35f, 1f);
        titleOutline.effectDistance = new Vector2(3f, -3f);
        var titleShadow = titleText.gameObject.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0.62f, 0.2f, 1f, 0.7f);
        titleShadow.effectDistance = new Vector2(0f, -5f);

        CreateText(canvasGO.transform, "Subtitle", "ACCIÓN  •  SHOOTER 2D  •  DUNGEON CRAWLER ESPACIAL",
            15, FontStyle.Bold, new Color(0.86f, 0.82f, 1f), new Vector2(0f, 174f), new Vector2(760f, 26f), TextAnchor.MiddleCenter);

        // 6. Consola central de misión
        GameObject mainCard = CreateCenteredPanel(canvasGO.transform, "CommandConsoleCard", new Vector2(0f, -10f), new Vector2(730f, 322f), new Color(0.04f, 0.06f, 0.14f, 0.88f));
        AddNeonBorder(mainCard, new Color(0.24f, 0.78f, 1f, 0.85f), 2f);

        // Barra superior de la consola
        CreateCenteredPanel(mainCard.transform, "ConsoleTopBar", new Vector2(0f, 145f), new Vector2(730f, 30f), new Color(0.09f, 0.18f, 0.34f, 0.95f));
        CreateText(mainCard.transform, "ConsoleBarText", "TERMINAL DE MISIÓN ASTRA-07  —  ESTADO: COMPONENTES EXTRAVIADOS (0/3)",
            12, FontStyle.Bold, new Color(0.6f, 0.94f, 1f), new Vector2(0f, 145f), new Vector2(700f, 24f), TextAnchor.MiddleCenter);

        CreateText(mainCard.transform, "StoryText",
            "Tras un aterrizaje de emergencia en un planeta desconocido, debes explorar cada zona,\n" +
            "derrotar a las defensas alienígenas para desbloquear las compuertas, recuperar los 3 componentes\n" +
            "de la nave y vencer al Alienígena Supremo.",
            14, FontStyle.Normal, new Color(0.85f, 0.9f, 0.98f), new Vector2(0f, 92f), new Vector2(680f, 68f), TextAnchor.MiddleCenter);

        // Botón principal INICIAR MISIÓN
        GameObject startBtn = CreateStyledButton(mainCard.transform, "INICIAR MISIÓN", "Aterrizar en Nivel 1",
            new Vector2(0f, 20f), new Vector2(360f, 58f), new Color(0.11f, 0.56f, 0.92f), new Color(0.45f, 0.95f, 1f),
            null, () => GameManager.Instance?.StartNewGame(), 20);
        primaryButtonRt = startBtn.GetComponent<RectTransform>();

        CreateText(mainCard.transform, "SelectZoneLabel", "— SELECCIÓN DIRECTA DE SECTOR —",
            12, FontStyle.Bold, new Color(0.62f, 0.76f, 0.94f), new Vector2(0f, -34f), new Vector2(500f, 22f), TextAnchor.MiddleCenter);

        // 3 Tarjetas de nivel con íconos de sus componentes
        CreateStyledButton(mainCard.transform, "01 • PLANETA", "Batería de energía",
            new Vector2(-225f, -94f), new Vector2(212f, 82f), new Color(0.12f, 0.14f, 0.28f), new Color(0.35f, 0.75f, 1f),
            batterySprite, () => GameManager.Instance?.LoadLevel(1), 13);

        CreateStyledButton(mainCard.transform, "02 • BASE ALIEN", "Generador de energía",
            new Vector2(0f, -94f), new Vector2(212f, 82f), new Color(0.1f, 0.19f, 0.24f), new Color(0.3f, 0.95f, 0.7f),
            generatorSprite, () => GameManager.Instance?.LoadLevel(2), 13);

        CreateStyledButton(mainCard.transform, "03 • NAVE FINAL", "Núcleo + Jefe Final",
            new Vector2(225f, -94f), new Vector2(212f, 82f), new Color(0.2f, 0.1f, 0.26f), new Color(0.88f, 0.4f, 1f),
            navCoreSprite, () => GameManager.Instance?.LoadLevel(3), 13);

        // 7. Barra inferior de controles + Créditos del equipo
        GameObject controlsBar = CreateCenteredPanel(canvasGO.transform, "ControlsBar", new Vector2(0f, -218f), new Vector2(880f, 38f), new Color(0.04f, 0.06f, 0.14f, 0.84f));
        AddNeonBorder(controlsBar, new Color(0.28f, 0.45f, 0.72f, 0.6f), 1f);
        CreateText(controlsBar.transform, "ControlsText",
            "CONTROLES:   [WASD / Flechas] Mover   •   [Ratón + Clic / J] Disparar   •   [Shift / Espacio] Esquivar   •   [1-4] Armas   •   [E] Terminales",
            13, FontStyle.Bold, new Color(0.78f, 0.88f, 0.98f), Vector2.zero, new Vector2(860f, 30f), TextAnchor.MiddleCenter);

        CreateText(canvasGO.transform, "TeamCredits",
            "SPACE DUNGEON  •  Victor Manuel Rufin Piña  |  Fatima Ximena Garcia Gonzalez  |  Melanie Jolie Bonilla Dominguez",
            12, FontStyle.Italic, new Color(0.65f, 0.74f, 0.88f), new Vector2(0f, -278f), new Vector2(960f, 26f), TextAnchor.MiddleCenter);
    }

    private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        if (anchorMin == anchorMax)
        {
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }
        go.AddComponent<Image>().color = bgColor;
        return go;
    }

    private GameObject CreateCenteredPanel(Transform parent, string name, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.AddComponent<Image>().color = bgColor;
        return go;
    }

    private GameObject CreateSpriteWidget(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, Color tint)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = tint;
        img.preserveAspect = true;
        return go;
    }

    private Text CreateText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Text t = go.AddComponent<Text>();
        t.font = GetSafeFont();
        t.text = content;
        t.fontSize = fontSize;
        t.fontStyle = style;
        t.color = color;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    private GameObject CreateStyledButton(Transform parent, string title, string subtitle, Vector2 pos, Vector2 size,
        Color bgColor, Color accentColor, Sprite icon, UnityEngine.Events.UnityAction onClick, int titleSize)
    {
        GameObject go = CreateCenteredPanel(parent, "Btn_" + title, pos, size, bgColor);
        AddNeonBorder(go, accentColor, 1.8f);

        Image bgImg = go.GetComponent<Image>();
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = bgImg;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.22f, 1.22f, 1.28f, 1f);
        cb.pressedColor = new Color(0.75f, 0.82f, 0.95f, 1f);
        cb.fadeDuration = 0.08f;
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        // Franja superior de color
        CreateCenteredPanel(go.transform, "AccentStrip", new Vector2(0f, (size.y * 0.5f) - 3f), new Vector2(size.x, 5f), accentColor);

        if (icon != null)
        {
            CreateSpriteWidget(go.transform, "Icon", icon, new Vector2((-size.x * 0.5f) + 28f, -2f), new Vector2(34f, 34f), Color.white);
            CreateText(go.transform, "Title", title, titleSize, FontStyle.Bold, Color.white,
                new Vector2(22f, 11f), new Vector2(size.x - 56f, 24f), TextAnchor.MiddleLeft);
            CreateText(go.transform, "Sub", subtitle, 11, FontStyle.Normal, accentColor,
                new Vector2(22f, -14f), new Vector2(size.x - 56f, 20f), TextAnchor.MiddleLeft);
        }
        else
        {
            CreateText(go.transform, "Title", title, titleSize, FontStyle.Bold, Color.white,
                new Vector2(0f, 8f), new Vector2(size.x - 20f, 28f), TextAnchor.MiddleCenter);
            CreateText(go.transform, "Sub", subtitle, 12, FontStyle.Normal, accentColor,
                new Vector2(0f, -15f), new Vector2(size.x - 20f, 18f), TextAnchor.MiddleCenter);
        }

        return go;
    }

    private void AddNeonBorder(GameObject target, Color borderColor, float thickness)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = borderColor;
        outline.effectDistance = new Vector2(thickness, -thickness);
    }
}
