#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Generador y configurador integral de los Niveles 1 y 2 con escenarios ricos,
/// plataformas, iluminación, enemigos y piezas de la nave ASTRA-07.
/// </summary>
public static class LevelSceneBuilder
{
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

        // 2. Main Camera con CameraController
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = isBaseInterior ? new Color(0.04f, 0.08f, 0.06f) : new Color(0.05f, 0.05f, 0.14f);
        camGO.AddComponent<AudioListener>();
        var camCtrl = camGO.AddComponent<CameraController>();
        camGO.transform.position = new Vector3(-10f, 2f, -10f);

        // 3. Luz Global 2D
        var lightGO = new GameObject("Global Light 2D");
        var lightType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
        if (lightType != null)
        {
            var l2d = lightGO.AddComponent(lightType);
            lightType.GetProperty("lightType")?.SetValue(l2d, 4); // Global
            lightType.GetProperty("intensity")?.SetValue(l2d, isBaseInterior ? 0.85f : 1f);
        }

        // 4. Spawn Point
        var spawnGO = new GameObject("PlayerSpawn");
        spawnGO.transform.position = new Vector3(-12f, 1f, 0f);

        // 5. Jugador (Astronauta completo)
        GameObject playerGO = CreateAstronautPlayer(spawnGO.transform.position);

        // 6. Configurar LevelManager
        var levelMgrGO = new GameObject("LevelManager");
        var levelMgr = levelMgrGO.AddComponent<LevelManager>();
        var so = new SerializedObject(levelMgr);
        so.FindProperty("levelIndex").intValue = levelIndex;
        so.FindProperty("levelName").stringValue = levelName;
        so.FindProperty("cameraMinX").floatValue = -16f;
        so.FindProperty("cameraMaxX").floatValue = 55f;
        so.FindProperty("cameraMinY").floatValue = -4f;
        so.FindProperty("cameraMaxY").floatValue = 14f;
        so.FindProperty("applyBoundsToCamera").boolValue = true;
        so.FindProperty("playerSpawnPoint").objectReferenceValue = spawnGO.transform;
        so.FindProperty("cameraController").objectReferenceValue = camCtrl;
        so.ApplyModifiedPropertiesWithoutUndo();

        camCtrl.SetTarget(playerGO.transform);
        camCtrl.SetBounds(-16f, 55f, -4f, 14f);

        // 7. Estructuras de Escenario y Plataformas
        BuildPlatformsAndEnvironment(isBaseInterior);

        // 8. Enemigos distribuidos por el nivel
        SpawnEnemiesForLevel(isBaseInterior);

        // 9. Pieza de la nave coleccionable al final del nivel
        CreateShipPart(new Vector3(45f, isBaseInterior ? 5.5f : 3.5f, 0f), partType, partName);

        // Guardar escena
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.Refresh();
        Debug.Log($"[SpaceDungeon] ¡Escenario de {levelName} generado y guardado en {scenePath}!");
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
        col.size = new Vector2(0.6f, 0.9f);

        var sr = player.AddComponent<SpriteRenderer>();
        var idleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/idle 112x26.png");
        if (idleSprite != null) sr.sprite = idleSprite;

        var anim = player.AddComponent<Animator>();
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Player_Animator.controller");
        if (controller != null) anim.runtimeAnimatorController = controller;

        // Scripts del astronauta
        var mv = player.AddComponent<PlayerMovement2D>();
        var dash = player.AddComponent<PlayerDash>();
        var animCtrl = player.AddComponent<PlayerAnimationController>();
        var health = player.AddComponent<HealthSystem>();
        var shooting = player.AddComponent<PlayerShooting2D>();

        // Ground Check
        var gcGO = new GameObject("GroundCheck");
        gcGO.transform.parent = player.transform;
        gcGO.transform.localPosition = new Vector3(0, -0.45f, 0);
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

        var wl = new GameObject("WallCheckLeft"); wl.transform.parent = ccGO.transform; wl.transform.localPosition = new Vector3(-0.35f, 0, 0);
        var wr = new GameObject("WallCheckRight"); wr.transform.parent = ccGO.transform; wr.transform.localPosition = new Vector3(0.35f, 0, 0);
        var ce = new GameObject("CeilingCheck"); ce.transform.parent = ccGO.transform; ce.transform.localPosition = new Vector3(0, 0.45f, 0);

        var colCheck = ccGO.AddComponent<PlayerCollision2D>();
        var pcSO = new SerializedObject(colCheck);
        pcSO.FindProperty("wallCheckLeft").objectReferenceValue = wl.transform;
        pcSO.FindProperty("wallCheckRight").objectReferenceValue = wr.transform;
        pcSO.FindProperty("ceilingCheck").objectReferenceValue = ce.transform;
        pcSO.FindProperty("groundLayer").intValue = groundLayerMask;
        pcSO.ApplyModifiedPropertiesWithoutUndo();

        // Serializar referencias de PlayerMovement2D
        var mvSO = new SerializedObject(mv);
        mvSO.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        mvSO.FindProperty("collisionCheck").objectReferenceValue = colCheck;
        mvSO.FindProperty("playerDash").objectReferenceValue = dash;
        mvSO.FindProperty("spriteRenderer").objectReferenceValue = sr;
        mvSO.ApplyModifiedPropertiesWithoutUndo();

        // Serializar referencias de PlayerDash
        var dashSO = new SerializedObject(dash);
        dashSO.FindProperty("playerMovement").objectReferenceValue = mv;
        dashSO.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        dashSO.FindProperty("collisionCheck").objectReferenceValue = colCheck;
        dashSO.ApplyModifiedPropertiesWithoutUndo();

        // Serializar PlayerAnimationController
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

        // Suelo principal
        CreateSolidPlatform("Ground_Main", new Vector3(15f, -1.5f, 0), new Vector2(70f, 2f), groundLayer, envParent.transform);

        // Paredes delimitadoras
        CreateSolidPlatform("Wall_Left", new Vector3(-17f, 5f, 0), new Vector2(2f, 16f), groundLayer, envParent.transform);
        CreateSolidPlatform("Wall_Right", new Vector3(52f, 5f, 0), new Vector2(2f, 16f), groundLayer, envParent.transform);

        // Plataformas escalonadas
        CreateSolidPlatform("Platform_1", new Vector3(-4f, 1.5f, 0), new Vector2(6f, 0.8f), groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_2", new Vector3(5f, 3.5f, 0), new Vector2(7f, 0.8f), groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_3", new Vector3(16f, 5.5f, 0), new Vector2(8f, 0.8f), groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_4", new Vector3(28f, 3f, 0), new Vector2(6f, 0.8f), groundLayer, envParent.transform);
        CreateSolidPlatform("Platform_Goal", new Vector3(44f, 4.5f, 0), new Vector2(8f, 0.8f), groundLayer, envParent.transform);

        if (isBaseInterior)
        {
            // Plataformas superiores adicionales y techo para sensación de base cerrada
            CreateSolidPlatform("Ceiling_Base", new Vector3(15f, 13f, 0), new Vector2(70f, 2f), groundLayer, envParent.transform);
            CreateSolidPlatform("Platform_High_1", new Vector3(10f, 8f, 0), new Vector2(8f, 0.8f), groundLayer, envParent.transform);
            CreateSolidPlatform("Platform_High_2", new Vector3(35f, 8.5f, 0), new Vector2(8f, 0.8f), groundLayer, envParent.transform);
        }
    }

    private static void CreateSolidPlatform(string name, Vector3 pos, Vector2 size, int layer, Transform parent)
    {
        var plat = new GameObject(name);
        plat.transform.parent = parent;
        plat.transform.position = pos;
        plat.layer = layer;

        var col = plat.AddComponent<BoxCollider2D>();
        col.size = size;

        var sr = plat.AddComponent<SpriteRenderer>();
        // Intentar usar sprite existente de plataforma
        var platformSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/transparancies/scifi_platform_1a1a.png");
        if (platformSprite != null)
        {
            sr.sprite = platformSprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
        }
    }

    private static void SpawnEnemiesForLevel(bool isBaseInterior)
    {
        var enemiesParent = new GameObject("--- Enemigos ---");

        if (!isBaseInterior)
        {
            // Nivel 1: Criaturas alienígenas y aliens terrestres
            CreateEnemy("Alien_Ground_1", new Vector3(0f, 0f, 0), EnemyAI2D.EnemyType.PatrolGround, "Assets/Sprites/criatura.png", enemiesParent.transform);
            CreateEnemy("Alien_Ground_2", new Vector3(28f, 4f, 0), EnemyAI2D.EnemyType.PatrolGround, "Assets/Sprites/criatura.png", enemiesParent.transform);
            CreateEnemy("Alien_Flyer", new Vector3(16f, 8f, 0), EnemyAI2D.EnemyType.FlyingChaser, "Assets/Sprites/CriaturaVoladora.png", enemiesParent.transform);
        }
        else
        {
            // Nivel 2: Robots de seguridad, drones y torretas automáticas
            CreateEnemy("Robot_Security_1", new Vector3(5f, 4.5f, 0), EnemyAI2D.EnemyType.PatrolGround, "Assets/Sprites/MutanteElitesprites.png", enemiesParent.transform);
            CreateEnemy("Security_Drone", new Vector3(20f, 8f, 0), EnemyAI2D.EnemyType.FlyingChaser, "Assets/Sprites/CriaturaVoladora.png", enemiesParent.transform);
            CreateEnemy("Auto_Turret", new Vector3(36f, 0.5f, 0), EnemyAI2D.EnemyType.Turret, "Assets/Sprites/TorretaAlienigena.png", enemiesParent.transform);
        }
    }

    private static void CreateEnemy(string name, Vector3 pos, EnemyAI2D.EnemyType type, string spritePath, Transform parent)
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
        col.radius = 0.5f;

        var sr = enemy.AddComponent<SpriteRenderer>();
        var spr = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (spr != null) sr.sprite = spr;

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
        col.radius = 0.8f;

        var sr = partGO.AddComponent<SpriteRenderer>();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/charge 112x26.png");
        if (sprite != null) sr.sprite = sprite;

        var collectible = partGO.AddComponent<ShipPartCollectible>();
        var colSO = new SerializedObject(collectible);
        colSO.FindProperty("partType").enumValueIndex = (int)partType;
        colSO.FindProperty("partName").stringValue = partName;
        colSO.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
