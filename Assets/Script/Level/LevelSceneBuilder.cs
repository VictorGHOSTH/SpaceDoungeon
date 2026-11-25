#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Generador de escenarios para SPACE DUNGEON.
/// Utiliza sub-sprites reales con tamaño de pixel art ajustado.
/// </summary>
public static class LevelSceneBuilder
{
    [MenuItem("SpaceDungeon/Setup/Build Complete Game (Levels 1 & 2 + Astronaut + Enemies)", false, 0)]
    public static void RunFullSetup()
    {
        Debug.Log("[SpaceDungeon] Iniciando construcción completa del juego...");

        LayerTagSetup.ConfigureLayersAndTags();
        PlayerAnimatorSetup.CreatePlayerAnimator();

        BuildLevel1();
        BuildLevel2();

        EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Level1_AlienPlanet.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2_ExtraterrestrialBase.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true)
        };
        EditorBuildSettings.scenes = scenes;

        Debug.Log("[SpaceDungeon] ¡Construcción finalizada con éxito con sprites corregidos!");
    }

    [MenuItem("SpaceDungeon/Setup/Build Complete Level 1 (Planeta Alienigena)")]
    public static void BuildLevel1()
    {
        BuildLevel(
            sceneName: "Level1_AlienPlanet",
            scenePath: "Assets/Scenes/Level1_AlienPlanet.unity",
            levelIndex: 1,
            levelName: "Nivel 1 — Planeta Alienígena",
            partType: ShipPartCollectible.PartType.EnergyBattery,
            partName: "Batería de Energía",
            isBaseInterior: false
        );
    }

    [MenuItem("SpaceDungeon/Setup/Build Complete Level 2 (Base Extraterrestre)")]
    public static void BuildLevel2()
    {
        BuildLevel(
            sceneName: "Level2_ExtraterrestrialBase",
            scenePath: "Assets/Scenes/Level2_ExtraterrestrialBase.unity",
            levelIndex: 2,
            levelName: "Nivel 2 — Base Extraterrestre",
            partType: ShipPartCollectible.PartType.EnergyGenerator,
            partName: "Generador de Energía",
            isBaseInterior: true
        );
    }

    private static void BuildLevel(
        string sceneName,
        string scenePath,
        int levelIndex,
        string levelName,
        ShipPartCollectible.PartType partType,
        string partName,
        bool isBaseInterior)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = sceneName;

        // 1. GameManager
        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        // 2. Main Camera
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = isBaseInterior ? new Color(0.04f, 0.08f, 0.06f) : new Color(0.06f, 0.07f, 0.16f);
        camGO.AddComponent<AudioListener>();
        var camCtrl = camGO.AddComponent<CameraController>();
        camGO.transform.position = new Vector3(-8f, 1f, -10f);

        // 3. Luz Global 2D
        var lightGO = new GameObject("Global Light 2D");
        var lightType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
        if (lightType != null)
        {
            var l2d = lightGO.AddComponent(lightType);
            lightType.GetProperty("lightType")?.SetValue(l2d, 4); // Global
            lightType.GetProperty("intensity")?.SetValue(l2d, isBaseInterior ? 0.9f : 1f);
        }

        // 4. Spawn Point
        var spawnGO = new GameObject("PlayerSpawn");
        spawnGO.transform.position = new Vector3(-8f, 0.5f, 0f);

        // 5. Astronauta
        GameObject playerGO = CreateAstronautPlayer(spawnGO.transform.position);

        // 6. LevelManager
        var levelMgrGO = new GameObject("LevelManager");
        var levelMgr = levelMgrGO.AddComponent<LevelManager>();
        var so = new SerializedObject(levelMgr);
        so.FindProperty("levelIndex").intValue = levelIndex;
        so.FindProperty("levelName").stringValue = levelName;
        so.FindProperty("cameraMinX").floatValue = -12f;
        so.FindProperty("cameraMaxX").floatValue = 42f;
        so.FindProperty("cameraMinY").floatValue = -3f;
        so.FindProperty("cameraMaxY").floatValue = 10f;
        so.FindProperty("applyBoundsToCamera").boolValue = true;
        so.FindProperty("playerSpawnPoint").objectReferenceValue = spawnGO.transform;
        so.FindProperty("cameraController").objectReferenceValue = camCtrl;
        so.ApplyModifiedPropertiesWithoutUndo();

        camCtrl.SetTarget(playerGO.transform);
        camCtrl.SetBounds(-12f, 42f, -3f, 10f);

        // 7. Plataformas y Escenario
        BuildPlatformsAndEnvironment(isBaseInterior);

        // 8. Enemigos con escala y sub-sprites correctos
        SpawnEnemiesForLevel(isBaseInterior);

        // 9. Pieza de la nave
        CreateShipPart(new Vector3(36f, isBaseInterior ? 4.5f : 3.5f, 0f), partType, partName);

        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.Refresh();
        Debug.Log($"[SpaceDungeon] ¡Escenario de {levelName} creado exitosamente!");
    }

    private static GameObject CreateAstronautPlayer(Vector3 position)
    {
        var player = new GameObject("AstronautPlayer");
        player.tag = "Player";
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer != -1) player.layer = playerLayer;
        player.transform.position = position;

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = player.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.5f, 0.8f);

        var sr = player.AddComponent<SpriteRenderer>();
        var idleSprite = LoadSubSprite("Assets/Sprites/idle 112x26.png");
        if (idleSprite != null) sr.sprite = idleSprite;

        var anim = player.AddComponent<Animator>();
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Player_Animator.controller");
        if (controller != null) anim.runtimeAnimatorController = controller;

        var mv = player.AddComponent<PlayerMovement2D>();
        var dash = player.AddComponent<PlayerDash>();
        var animCtrl = player.AddComponent<PlayerAnimationController>();
        var health = player.AddComponent<HealthSystem>();
        var shooting = player.AddComponent<PlayerShooting2D>();

        // Ground Check
        var gcGO = new GameObject("GroundCheck");
        gcGO.transform.parent = player.transform;
        gcGO.transform.localPosition = new Vector3(0, -0.42f, 0);
        var groundCheck = gcGO.AddComponent<PlayerGroundCheck>();

        var groundLayerMask = LayerMask.GetMask("Ground");
        if (groundLayerMask == 0) groundLayerMask = LayerMask.GetMask("Default");

        var pgcSO = new SerializedObject(groundCheck);
        pgcSO.FindProperty("groundCheck").objectReferenceValue = gcGO.transform;
        pgcSO.FindProperty("groundLayer").intValue = groundLayerMask;
        pgcSO.ApplyModifiedPropertiesWithoutUndo();

        // Collision Checks
        var ccGO = new GameObject("CollisionChecks");
        ccGO.transform.parent = player.transform;
        ccGO.transform.localPosition = Vector3.zero;

        var wl = new GameObject("WallCheckLeft"); wl.transform.parent = ccGO.transform; wl.transform.localPosition = new Vector3(-0.3f, 0, 0);
        var wr = new GameObject("WallCheckRight"); wr.transform.parent = ccGO.transform; wr.transform.localPosition = new Vector3(0.3f, 0, 0);
        var ce = new GameObject("CeilingCheck"); ce.transform.parent = ccGO.transform; ce.transform.localPosition = new Vector3(0, 0.42f, 0);

        var colCheck = ccGO.AddComponent<PlayerCollision2D>();
        var pcSO = new SerializedObject(colCheck);
        pcSO.FindProperty("wallCheckLeft").objectReferenceValue = wl.transform;
        pcSO.FindProperty("wallCheckRight").objectReferenceValue = wr.transform;
        pcSO.FindProperty("ceilingCheck").objectReferenceValue = ce.transform;
        pcSO.FindProperty("groundLayer").intValue = groundLayerMask;
        pcSO.ApplyModifiedPropertiesWithoutUndo();

        // Serializaciones
        var mvSO = new SerializedObject(mv);
        mvSO.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        mvSO.FindProperty("collisionCheck").objectReferenceValue = colCheck;
        mvSO.FindProperty("playerDash").objectReferenceValue = dash;
        mvSO.FindProperty("spriteRenderer").objectReferenceValue = sr;
        mvSO.ApplyModifiedPropertiesWithoutUndo();

        var dashSO = new SerializedObject(dash);
        dashSO.FindProperty("playerMovement").objectReferenceValue = mv;
        dashSO.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        dashSO.FindProperty("collisionCheck").objectReferenceValue = colCheck;
        dashSO.ApplyModifiedPropertiesWithoutUndo();

        var animSO = new SerializedObject(animCtrl);
        animSO.FindProperty("playerMovement").objectReferenceValue = mv;
        animSO.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        animSO.ApplyModifiedPropertiesWithoutUndo();

        return player;
    }

    private static void BuildPlatformsAndEnvironment(bool isBaseInterior)
    {
        var envParent = new GameObject("--- Escenario y Plataformas ---");
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1) groundLayer = LayerMask.NameToLayer("Default");

        Sprite platformSprite = isBaseInterior 
            ? LoadSubSprite("Assets/Sprites/scifi_1a1a.png") 
            : LoadSubSprite("Assets/Sprites/transparancies/scifi_platform_1a1a.png");

        if (platformSprite == null) platformSprite = LoadSubSprite("Assets/Sprites/lunar1b_tileset_compact.png");

        // 1. Suelo base extendido
        CreateSolidPlatform("Ground_Main", new Vector3(12f, -1.5f, 0), new Vector2(55f, 1.2f), platformSprite, groundLayer, envParent.transform);

        // 2. Paredes
        CreateSolidPlatform("Wall_Left", new Vector3(-13f, 4f, 0), new Vector2(1.5f, 12f), platformSprite, groundLayer, envParent.transform);
        CreateSolidPlatform("Wall_Right", new Vector3(40f, 4f, 0), new Vector2(1.5f, 12f), platformSprite, groundLayer, envParent.transform);

        // 3. Plataformas escalonadas
        CreateSolidPlatform("Platform_1", new Vector3(-3f, 0.8f, 0), new Vector2(4.5f, 0.6f), platformSprite, groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_2", new Vector3(5f, 2.3f, 0), new Vector2(5f, 0.6f), platformSprite, groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_3", new Vector3(14f, 4f, 0), new Vector2(5.5f, 0.6f), platformSprite, groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_4", new Vector3(23f, 2.5f, 0), new Vector2(5f, 0.6f), platformSprite, groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_Goal", new Vector3(35f, 3.8f, 0), new Vector2(6f, 0.6f), platformSprite, groundLayer, envParent.transform);

        if (isBaseInterior)
        {
            CreateSolidPlatform("Ceiling_Base", new Vector3(12f, 9.5f, 0), new Vector2(55f, 1.2f), platformSprite, groundLayer, envParent.transform);
            CreateSolidPlatform("Platform_Upper", new Vector3(18f, 6.5f, 0), new Vector2(6f, 0.6f), platformSprite, groundLayer, envParent.transform);
        }
    }

    private static void CreateSolidPlatform(string name, Vector3 pos, Vector2 size, Sprite sprite, int layer, Transform parent)
    {
        var plat = new GameObject(name);
        plat.transform.parent = parent;
        plat.transform.position = pos;
        plat.layer = layer;

        var col = plat.AddComponent<BoxCollider2D>();
        col.size = size;

        var sr = plat.AddComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
        }
    }

    private static void SpawnEnemiesForLevel(bool isBaseInterior)
    {
        var enemiesParent = new GameObject("--- Enemigos ---");

        if (!isBaseInterior)
        {
            // Nivel 1: Alien básico individual terrestre y volador
            Sprite alienSprite = LoadSubSprite("Assets/Sprites/anims/scifi_alien_idle_1.png");
            CreateEnemy("Alien_Ground_1", new Vector3(5f, 3.1f, 0), EnemyAI2D.EnemyType.PatrolGround, alienSprite, new Vector2(0.8f, 0.8f), enemiesParent.transform);
            CreateEnemy("Alien_Ground_2", new Vector3(23f, 3.3f, 0), EnemyAI2D.EnemyType.PatrolGround, alienSprite, new Vector2(0.8f, 0.8f), enemiesParent.transform);
            CreateEnemy("Alien_Flyer", new Vector3(14f, 6.5f, 0), EnemyAI2D.EnemyType.FlyingChaser, alienSprite, new Vector2(0.8f, 0.8f), enemiesParent.transform);
        }
        else
        {
            // Nivel 2: Robot marine, torreta y dron
            Sprite marineSprite = LoadSubSprite("Assets/Sprites/anims/scifi_marine_stand_1.png");
            Sprite turretSprite = LoadSubSprite("Assets/Sprites/TorretaAlienigena.png");

            CreateEnemy("Robot_Security", new Vector3(5f, 3.1f, 0), EnemyAI2D.EnemyType.PatrolGround, marineSprite, new Vector2(0.8f, 0.8f), enemiesParent.transform);
            CreateEnemy("Drone_Security", new Vector3(18f, 7.8f, 0), EnemyAI2D.EnemyType.FlyingChaser, marineSprite, new Vector2(0.7f, 0.7f), enemiesParent.transform);
            CreateEnemy("Auto_Turret", new Vector3(23f, 3.3f, 0), EnemyAI2D.EnemyType.Turret, turretSprite, new Vector2(0.9f, 0.9f), enemiesParent.transform);
        }
    }

    private static void CreateEnemy(string name, Vector3 pos, EnemyAI2D.EnemyType type, Sprite sprite, Vector2 size, Transform parent)
    {
        var enemy = new GameObject(name);
        enemy.transform.parent = parent;
        enemy.transform.position = pos;
        enemy.tag = "Enemy";
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer != -1) enemy.layer = enemyLayer;

        var rb = enemy.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        var col = enemy.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;

        var sr = enemy.AddComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sr.sprite = sprite;
        }

        // Ajustar escala adecuada para 2D Pixel Art
        enemy.transform.localScale = new Vector3(size.x, size.y, 1f);

        enemy.AddComponent<HealthSystem>();
        var ai = enemy.AddComponent<EnemyAI2D>();

        var aiSO = new SerializedObject(ai);
        aiSO.FindProperty("enemyType").enumValueIndex = (int)type;
        aiSO.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateShipPart(Vector3 pos, ShipPartCollectible.PartType partType, string partName)
    {
        var partGO = new GameObject($"ShipPart_{partType}");
        partGO.tag = "Collectible";
        int colLayer = LayerMask.NameToLayer("Collectible");
        if (colLayer != -1) partGO.layer = colLayer;
        partGO.transform.position = pos;

        var col = partGO.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.6f;

        var sr = partGO.AddComponent<SpriteRenderer>();
        var sprite = LoadSubSprite("Assets/Sprites/charge 112x26.png");
        if (sprite != null) sr.sprite = sprite;
        partGO.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

        var collectible = partGO.AddComponent<ShipPartCollectible>();
        var colSO = new SerializedObject(collectible);
        colSO.FindProperty("partType").enumValueIndex = (int)partType;
        colSO.FindProperty("partName").stringValue = partName;
        colSO.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Sprite LoadSubSprite(string assetPath)
    {
        var allAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        foreach (var obj in allAssets)
        {
            if (obj is Sprite s)
            {
                return s; // Retorna el primer sub-sprite recortado individual
            }
        }
        return null;
    }
}
#endif
