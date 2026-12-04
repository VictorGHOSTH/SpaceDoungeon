#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Constructor integral de SPACE DUNGEON (MainMenu + Nivel 1 + Nivel 2 + Nivel 3).
/// Configura vistas desde arriba (Dungeon Crawler 2D), habitaciones con puertas automáticas,
/// iluminación URP 2D real, astronauta animado, multi-arma, enemigos, jefe final y narrativa.
/// </summary>
public static class LevelSceneBuilder
{
    private const string GEN_DIR = "Assets/Sprites/Generated";

    public static void BuildAllScenes()
    {
        Debug.Log("[SpaceDungeon] Construyendo MainMenu y Niveles 1, 2 y 3...");

        ConfigureGeneratedSprites();
        LayerTagSetup.ConfigureLayersAndTags();
        PlayerAnimatorSetup.CreatePlayerAnimator();

        BuildMainMenu();
        BuildLevel1();
        BuildLevel2();
        BuildLevel3();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1_AlienPlanet.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2_ExtraterrestrialBase.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3_AbandonedShip.unity", true)
        };

        // Dejar abierto Nivel 1 para prueba inmediata en el Editor
        EditorSceneManager.OpenScene("Assets/Scenes/Level1_AlienPlanet.unity", OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[SpaceDungeon] ¡Construcción completa! MainMenu y Niveles 1, 2 y 3 listos.");
    }

    public static void ConfigureGeneratedSprites()
    {
        if (!Directory.Exists(GEN_DIR)) return;

        string[] pngFiles = Directory.GetFiles(GEN_DIR, "*.png");
        foreach (string file in pngFiles)
        {
            string assetPath = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                dirty = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                dirty = true;
            }
            if (Mathf.Abs(importer.spritePixelsPerUnit - 32f) > 0.01f)
            {
                importer.spritePixelsPerUnit = 32f;
                dirty = true;
            }
            if (importer.filterMode != FilterMode.Point)
            {
                importer.filterMode = FilterMode.Point;
                dirty = true;
            }

            TextureImporterSettings tis = new TextureImporterSettings();
            importer.ReadTextureSettings(tis);
            if (tis.spriteMeshType != SpriteMeshType.FullRect)
            {
                tis.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(tis);
                dirty = true;
            }

            if (dirty)
            {
                importer.SaveAndReimport();
            }
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // MAIN MENU
    // ════════════════════════════════════════════════════════════════════════
    public static void BuildMainMenu()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MainMenu";

        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        var camGO = CreateMainCamera(new Vector3(0f, 0f, -10f), new Color(0.03f, 0.04f, 0.1f), 5f);
        Object.DestroyImmediate(camGO.GetComponent<CameraController>());

        var menuGO = new GameObject("MainMenuController");
        var menuCtrl = menuGO.AddComponent<MainMenuController>();

        var so = new SerializedObject(menuCtrl);
        so.FindProperty("backdropSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/menu_backdrop.png");
        so.FindProperty("shipSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/prop_ship_astra07.png");
        so.FindProperty("astronautSprite").objectReferenceValue = LoadSprite("Assets/Sprites/idle 112x26.png");
        so.FindProperty("bossSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/boss_supreme_alien.png");
        so.FindProperty("droneSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/enemy_drone.png");
        so.FindProperty("batterySprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/part_battery.png");
        so.FindProperty("generatorSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/prop_generator_unit.png");
        so.FindProperty("navCoreSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/part_navcore.png");
        so.FindProperty("crystalSprite").objectReferenceValue = LoadSprite("Assets/Sprites/Generated/prop_crystal_energy.png");
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    // ════════════════════════════════════════════════════════════════════════
    // NIVEL 1 — PLANETA ALIENÍGENA
    // ════════════════════════════════════════════════════════════════════════
    public static void BuildLevel1()
    {
        Scene scene = CreateBaseLevelScene(
            sceneName: "Level1_AlienPlanet",
            levelIndex: 1,
            levelName: "Nivel 1 — Planeta Alienígena",
            objective: "Recuperar la Batería de energía",
            openSpeaker: "SISTEMA ASTRA-07",
            openMessage: "Componente de energía perdido. Explora el planeta y recupera la batería.",
            bgColor: new Color(0.06f, 0.05f, 0.12f),
            lightIntensity: 1f,
            spawnPos: new Vector3(-4f, 0f, 0f),
            out GameObject playerGO
        );

        Sprite floorSprite = LoadSprite("Assets/Sprites/Generated/tile_planet_floor.png");
        Sprite wallSprite = LoadSprite("Assets/Sprites/Generated/prop_rock_alien.png");
        Sprite rockSprite = LoadSprite("Assets/Sprites/Generated/prop_rock_alien.png");
        Sprite craterSprite = LoadSprite("Assets/Sprites/Generated/prop_crater_alien.png");
        Sprite plantSprite = LoadSprite("Assets/Sprites/Generated/prop_plant_alien.png");
        Sprite crystalSprite = LoadSprite("Assets/Sprites/Generated/prop_crystal_energy.png");
        Sprite shipSprite = LoadSprite("Assets/Sprites/Generated/prop_ship_astra07.png");
        Sprite doorSprite = LoadSprite("Assets/Sprites/Generated/prop_door_auto.png");

        Sprite alienSprite = LoadSprite("Assets/Sprites/anims/scifi_alien_idle_1.png");
        Sprite creatureSprite = LoadSprite("Assets/Sprites/Generated/enemy_flyer.png");
        Sprite droneSprite = LoadSprite("Assets/Sprites/Generated/enemy_drone.png");
        Sprite projSprite = LoadSprite("Assets/Sprites/anims/scifi_blasterfire_1.png");
        Sprite batterySprite = LoadSprite("Assets/Sprites/Generated/part_battery.png");
        Sprite medkitSprite = LoadSprite("Assets/Sprites/Generated/pickup_medkit.png");
        Sprite consoleSprite = LoadSprite("Assets/Sprites/transparancies/scifi_console_1a1a.png");

        BuildDungeonShell(floorSprite, wallSprite, new Color(1f, 0.92f, 1.1f), new Color(0.65f, 0.58f, 0.82f));

        // Puertas automáticas entre habitaciones
        AutomaticDoor door12 = CreateDoor("Door_1_2", new Vector3(9f, 0f, 0f), doorSprite);
        AutomaticDoor door23 = CreateDoor("Door_2_3", new Vector3(29f, 0f, 0f), doorSprite);
        AutomaticDoor door34 = CreateDoor("Door_3_4", new Vector3(49f, 0f, 0f), doorSprite);

        // Decoración y obstáculos por habitación
        Transform props = new GameObject("--- Escenario Planeta ---").transform;

        // Habitación 1: Zona de aterrizaje de ASTRA-07
        CreateProp("ASTRA07_Wreck", new Vector3(-5.2f, 2.5f, 0f), shipSprite, 2.2f, true, 3, props);
        CreateProp("Crater_Landing", new Vector3(-2.5f, -2.5f, 0f), craterSprite, 1.8f, false, 1, props);
        CreateProp("Rock_1", new Vector3(4f, 3.2f, 0f), rockSprite, 1.2f, true, 3, props);
        CreateProp("Plant_1", new Vector3(3.5f, -3.2f, 0f), plantSprite, 1.1f, false, 3, props);
        CreateTerminal("ASTRA07_Terminal", new Vector3(-2.2f, 2.2f, 0f), consoleSprite, 1.7f,
            "SISTEMA ASTRA-07", "Tres componentes desaparecieron en el aterrizaje. Necesitas la Batería de energía.",
            "Presiona [E] para revisar bitácora de ASTRA-07", false, props);

        // Habitación 2: Valle de Cristales
        CreateProp("Crystal_2A", new Vector3(15f, 3.5f, 0f), crystalSprite, 1.25f, true, 3, props);
        CreateProp("Crystal_2B", new Vector3(22f, -3.5f, 0f), crystalSprite, 1.25f, true, 3, props);
        CreateProp("Rock_2A", new Vector3(19f, 0f, 0f), rockSprite, 1.3f, true, 3, props);
        CreateProp("Plant_2A", new Vector3(13f, -3.8f, 0f), plantSprite, 1.2f, false, 3, props);
        CreateProp("Crater_2A", new Vector3(24f, 3.2f, 0f), craterSprite, 1.6f, false, 1, props);

        var room2Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Alien_Pequeno_2A", new Vector3(17f, 2.8f, 0f), EnemyAI2D.EnemyType.SmallAlien, alienSprite, 1.35f, 3.0f, 50, 12, 1f, projSprite, new Color(0.8f, 1f, 0.7f)),
            CreateEnemy("Alien_Pequeno_2B", new Vector3(23f, -2.2f, 0f), EnemyAI2D.EnemyType.SmallAlien, alienSprite, 1.35f, 3.0f, 50, 12, 1f, projSprite, new Color(0.8f, 1f, 0.7f)),
            CreateEnemy("Criatura_2C", new Vector3(24f, 2.4f, 0f), EnemyAI2D.EnemyType.AlienCreature, creatureSprite, 0.85f, 3.8f, 65, 16, 1.1f, projSprite, new Color(0.85f, 1f, 0.75f))
        };
        CreateDungeonRoom("Room_2_CrystalValley", new Vector3(19f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door12, door23 }, room2Enemies, null,
            "ASTRONAUTA", "Criaturas hostiles en el valle de cristales.", "Zona despejada. Avanza hacia las ruinas.");

        // Habitación 3: Ruinas Extraterrestres
        CreateProp("Ruins_Console", new Vector3(39f, 4.2f, 0f), consoleSprite, 1.7f, true, 3, props);
        CreateProp("Rock_3A", new Vector3(36f, -2.5f, 0f), rockSprite, 1.3f, true, 3, props);
        CreateProp("Rock_3B", new Vector3(42f, 2.2f, 0f), rockSprite, 1.3f, true, 3, props);
        CreateProp("Crystal_3A", new Vector3(34f, 3.8f, 0f), crystalSprite, 1.2f, true, 3, props);
        CreatePickup("Medkit_Lvl1", new Vector3(45f, -4f, 0f), PickupItem.ItemKind.Medkit, 40, medkitSprite);
        CreateTerminal("Alien_Structure_Sign", new Vector3(39f, 3.1f, 0f), consoleSprite, 1.5f,
            "ASTRONAUTA", "Estructuras antiguas... detecto una enorme base subterránea más adelante.",
            "Presiona [E] para escanear estructura alienígena", false, props);

        var room3Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Criatura_3A", new Vector3(35f, 2.2f, 0f), EnemyAI2D.EnemyType.AlienCreature, creatureSprite, 0.85f, 4.0f, 65, 16, 1f, projSprite, Color.white),
            CreateEnemy("Dron_Explorador_3B", new Vector3(43f, -2.5f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.0f, 3.4f, 60, 14, 1.4f, projSprite, Color.white),
            CreateEnemy("Dron_Explorador_3C", new Vector3(44f, 3.2f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.0f, 3.4f, 60, 14, 1.4f, projSprite, Color.white)
        };
        CreateDungeonRoom("Room_3_AlienRuins", new Vector3(39f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door23, door34 }, room3Enemies, null,
            "SISTEMA", "Señal desconocida localizada en el interior de la base.", "Ruinas aseguradas. Acceso final abierto.");

        // Habitación 4: Acceso a la Base + Batería de energía
        CreateProp("Crystal_4A", new Vector3(56f, 4.8f, 0f), crystalSprite, 1.4f, true, 3, props);
        CreateProp("Crystal_4B", new Vector3(56f, -4.8f, 0f), crystalSprite, 1.4f, true, 3, props);
        CreateProp("Rock_4A", new Vector3(63f, 4.2f, 0f), rockSprite, 1.4f, true, 3, props);
        CreateProp("Rock_4B", new Vector3(63f, -4.2f, 0f), rockSprite, 1.4f, true, 3, props);

        var room4Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Alien_Pequeno_4A", new Vector3(57f, 2.5f, 0f), EnemyAI2D.EnemyType.SmallAlien, alienSprite, 1.4f, 3.2f, 55, 14, 1f, projSprite, new Color(0.8f, 1f, 0.7f)),
            CreateEnemy("Criatura_4B", new Vector3(60f, -2.5f, 0f), EnemyAI2D.EnemyType.AlienCreature, creatureSprite, 0.9f, 4.1f, 70, 18, 1f, projSprite, Color.white),
            CreateEnemy("Dron_Explorador_4C", new Vector3(64f, 0f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.05f, 3.5f, 65, 14, 1.3f, projSprite, Color.white)
        };
        CreateDungeonRoom("Room_4_BaseEntrance", new Vector3(60f, 0f, 0f), new Vector2(16f, 12f),
            new List<AutomaticDoor> { door34 }, room4Enemies, null,
            "ASTRONAUTA", "¡Ahí está la Batería de energía frente a la entrada de la base!", "Camino libre. Recoge la Batería de energía.");

        CreateShipPart("ShipPart_EnergyBattery", new Vector3(66f, 0f, 0f),
            ShipPartCollectible.PartType.EnergyBattery, "Batería de energía",
            "Entrada a la base extraterrestre desbloqueada.", batterySprite);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level1_AlienPlanet.unity");
    }

    // ════════════════════════════════════════════════════════════════════════
    // NIVEL 2 — BASE EXTRATERRESTRE
    // ════════════════════════════════════════════════════════════════════════
    public static void BuildLevel2()
    {
        Scene scene = CreateBaseLevelScene(
            sceneName: "Level2_ExtraterrestrialBase",
            levelIndex: 2,
            levelName: "Nivel 2 — Base Extraterrestre",
            objective: "Recuperar el Generador de energía",
            openSpeaker: "COMPUTADORA EXTRATERRESTRE",
            openMessage: "Intruso detectado. Activando sistemas de seguridad.",
            bgColor: new Color(0.04f, 0.06f, 0.08f),
            lightIntensity: 0.95f,
            spawnPos: new Vector3(-4f, 0f, 0f),
            out GameObject playerGO
        );

        Sprite floorSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_4a1a.png");
        Sprite wallSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_1a1a.png");
        Sprite boxSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_1c1a.png");
        Sprite consoleSprite = LoadSprite("Assets/Sprites/transparancies/scifi_console_1b1a.png");
        Sprite camSprite = LoadSprite("Assets/Sprites/Generated/prop_camera_security.png");
        Sprite pipeSprite = LoadSprite("Assets/Sprites/Generated/prop_pipe_metal.png");
        Sprite genPropSprite = LoadSprite("Assets/Sprites/Generated/prop_generator_unit.png");
        Sprite crystalSprite = LoadSprite("Assets/Sprites/Generated/prop_crystal_energy.png");
        Sprite doorSprite = LoadSprite("Assets/Sprites/Generated/prop_door_auto.png");

        Sprite robotSprite = LoadSprite("Assets/Sprites/anims/scifi_marine_stand_1.png");
        Sprite turretSprite = LoadSprite("Assets/Sprites/Generated/enemy_turret.png");
        Sprite droneSprite = LoadSprite("Assets/Sprites/Generated/enemy_drone.png");
        Sprite alienSprite = LoadSprite("Assets/Sprites/anims/scifi_alien_idle_1.png");
        Sprite projSprite = LoadSprite("Assets/Sprites/anims/scifi_blasterfire_1.png");

        Sprite electricPickupSprite = LoadSprite("Assets/Sprites/Generated/pickup_electric.png");
        Sprite grenadePickupSprite = LoadSprite("Assets/Sprites/Generated/pickup_grenade.png");
        Sprite medkitSprite = LoadSprite("Assets/Sprites/Generated/pickup_medkit.png");

        BuildDungeonShell(floorSprite, wallSprite, new Color(0.85f, 0.95f, 1f), new Color(0.75f, 0.85f, 1f));

        AutomaticDoor door12 = CreateDoor("Door_1_2", new Vector3(9f, 0f, 0f), doorSprite);
        AutomaticDoor door23 = CreateDoor("Door_2_3", new Vector3(29f, 0f, 0f), doorSprite);
        AutomaticDoor door34 = CreateDoor("Door_3_4", new Vector3(49f, 0f, 0f), doorSprite);

        Transform props = new GameObject("--- Escenario Base ---").transform;

        // Habitación 1: Esclusa + Rayo eléctrico
        CreateProp("Console_1", new Vector3(-2f, 3.8f, 0f), consoleSprite, 1.7f, true, 3, props);
        CreateProp("SecCam_1", new Vector3(5.5f, 4.2f, 0f), camSprite, 1.0f, false, 4, props);
        CreateProp("Pipe_1", new Vector3(-5f, -3.8f, 0f), pipeSprite, 1.2f, true, 3, props);
        CreateTerminal("Base_Terminal_1", new Vector3(-2f, 2.7f, 0f), consoleSprite, 1.5f,
            "ASTRONAUTA", "Esta instalación parece haber sido abandonada hace mucho tiempo, pero las torretas siguen activas.",
            "Presiona [E] para hackear terminal de entrada", false, props);
        CreatePickup("Weapon_ElectricBeam", new Vector3(2f, 0f, 0f), PickupItem.ItemKind.ElectricBeamWeapon, 1, electricPickupSprite);

        // Habitación 2: Pasillo de Seguridad (Robots + Torreta + Aliens)
        CreateProp("Crate_2A", new Vector3(16f, 2.5f, 0f), boxSprite, 1.1f, true, 3, props);
        CreateProp("Crate_2B", new Vector3(22f, -2.5f, 0f), boxSprite, 1.1f, true, 3, props);
        CreateProp("SecCam_2", new Vector3(19f, 5.2f, 0f), camSprite, 1.0f, false, 4, props);
        CreateProp("Pipe_2", new Vector3(13f, -4.8f, 0f), pipeSprite, 1.2f, true, 3, props);

        var room2Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Robot_Seguridad_2A", new Vector3(18f, 3f, 0f), EnemyAI2D.EnemyType.SecurityRobot, robotSprite, 1.65f, 2.8f, 70, 14, 1.35f, projSprite, Color.white),
            CreateEnemy("Torreta_Auto_2B", new Vector3(25f, 0f, 0f), EnemyAI2D.EnemyType.AutoTurret, turretSprite, 0.85f, 0f, 80, 14, 1.2f, projSprite, Color.white),
            CreateEnemy("Alien_2C", new Vector3(21f, -3.5f, 0f), EnemyAI2D.EnemyType.SmallAlien, alienSprite, 1.35f, 3.3f, 55, 14, 1f, projSprite, new Color(0.8f, 1f, 0.7f))
        };
        CreateDungeonRoom("Room_2_SecurityHall", new Vector3(19f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door12, door23 }, room2Enemies, null,
            "COMPUTADORA EXTRATERRESTRE", "Unidad de seguridad desplegada.", "Puertas de seguridad desbloqueadas.");

        // Habitación 3: Sala de Control y Generadores + Granada
        CreateProp("Panel_3A", new Vector3(39f, 4.8f, 0f), consoleSprite, 1.7f, true, 3, props);
        CreateProp("Gen_Prop_3A", new Vector3(34f, -4f, 0f), genPropSprite, 1.3f, true, 3, props);
        CreateProp("Crystal_3B", new Vector3(44f, 4.2f, 0f), crystalSprite, 1.2f, true, 3, props);
        CreatePickup("Weapon_Grenades", new Vector3(33f, 2.5f, 0f), PickupItem.ItemKind.GrenadePack, 5, grenadePickupSprite);
        CreatePickup("Medkit_Lvl2", new Vector3(44f, -4.2f, 0f), PickupItem.ItemKind.Medkit, 45, medkitSprite);

        var room3Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Robot_Seguridad_3A", new Vector3(38f, 2f, 0f), EnemyAI2D.EnemyType.SecurityRobot, robotSprite, 1.65f, 3.0f, 75, 15, 1.3f, projSprite, Color.white),
            CreateEnemy("Dron_Base_3B", new Vector3(42f, -2.5f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.0f, 3.6f, 65, 14, 1.3f, projSprite, Color.white),
            CreateEnemy("Dron_Base_3C", new Vector3(44f, 2.5f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.0f, 3.6f, 65, 14, 1.3f, projSprite, Color.white)
        };
        CreateDungeonRoom("Room_3_ControlRoom", new Vector3(39f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door23, door34 }, room3Enemies, null,
            "ASTRONAUTA", "Usa las granadas [Tecla 3] o el Rayo eléctrico [Tecla 2] contra grupos de drones.", "Sala de control despejada.");

        // Habitación 4: Cámara del Generador
        CreateProp("Gen_Prop_4A", new Vector3(56f, 4.5f, 0f), genPropSprite, 1.4f, true, 3, props);
        CreateProp("Gen_Prop_4B", new Vector3(56f, -4.5f, 0f), genPropSprite, 1.4f, true, 3, props);
        CreateProp("Crate_4A", new Vector3(61f, 0f, 0f), boxSprite, 1.2f, true, 3, props);

        var room4Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Torreta_4A", new Vector3(64f, 4.2f, 0f), EnemyAI2D.EnemyType.AutoTurret, turretSprite, 0.85f, 0f, 85, 15, 1.15f, projSprite, Color.white),
            CreateEnemy("Torreta_4B", new Vector3(64f, -4.2f, 0f), EnemyAI2D.EnemyType.AutoTurret, turretSprite, 0.85f, 0f, 85, 15, 1.15f, projSprite, Color.white),
            CreateEnemy("Robot_Seguridad_4C", new Vector3(58f, 2.2f, 0f), EnemyAI2D.EnemyType.SecurityRobot, robotSprite, 1.65f, 3.0f, 80, 15, 1.25f, projSprite, Color.white),
            CreateEnemy("Dron_Base_4D", new Vector3(59f, -2.5f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.0f, 3.7f, 65, 14, 1.3f, projSprite, Color.white)
        };
        CreateDungeonRoom("Room_4_GeneratorChamber", new Vector3(60f, 0f, 0f), new Vector2(16f, 12f),
            new List<AutomaticDoor> { door34 }, room4Enemies, null,
            "COMPUTADORA EXTRATERRESTRE", "Alerta máxima en cámara del generador.", "Defensas neutralizadas. Recoge el Generador de energía.");

        CreateShipPart("ShipPart_EnergyGenerator", new Vector3(66.5f, 0f, 0f),
            ShipPartCollectible.PartType.EnergyGenerator, "Generador de energía",
            "Has localizado la nave alienígena abandonada en el subsuelo.", genPropSprite);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level2_ExtraterrestrialBase.unity");
    }

    // ════════════════════════════════════════════════════════════════════════
    // NIVEL 3 — NAVE ABANDONADA + JEFE FINAL
    // ════════════════════════════════════════════════════════════════════════
    public static void BuildLevel3()
    {
        Scene scene = CreateBaseLevelScene(
            sceneName: "Level3_AbandonedShip",
            levelIndex: 3,
            levelName: "Nivel 3 — Nave Abandonada",
            objective: "Derrotar al Alienígena Supremo y recuperar el Núcleo de navegación",
            openSpeaker: "SISTEMA",
            openMessage: "Señal misteriosa localizada en la cabina de control de esta nave alienígena.",
            bgColor: new Color(0.06f, 0.02f, 0.09f),
            lightIntensity: 0.95f,
            spawnPos: new Vector3(-4f, 0f, 0f),
            out GameObject playerGO
        );

        Sprite floorSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_3a1a.png");
        Sprite wallSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_5a1a.png");
        Sprite boxSprite = LoadSprite("Assets/Sprites/32x32/scifi_boxes_1a1a.png");
        Sprite consoleSprite = LoadSprite("Assets/Sprites/transparancies/scifi_console_1c1a.png");
        Sprite capsuleSprite = LoadSprite("Assets/Sprites/Generated/prop_capsule_lab.png");
        Sprite windowSprite = LoadSprite("Assets/Sprites/Generated/prop_space_window.png");
        Sprite genPropSprite = LoadSprite("Assets/Sprites/Generated/prop_generator_unit.png");
        Sprite doorSprite = LoadSprite("Assets/Sprites/Generated/prop_door_auto.png");

        Sprite alienSprite = LoadSprite("Assets/Sprites/anims/scifi_alien_idle_1.png");
        Sprite mutantSprite = LoadSprite("Assets/Sprites/Generated/enemy_mutant.png");
        Sprite robotSprite = LoadSprite("Assets/Sprites/anims/scifi_marine_stand_1.png");
        Sprite droneSprite = LoadSprite("Assets/Sprites/Generated/enemy_drone.png");
        Sprite turretSprite = LoadSprite("Assets/Sprites/Generated/enemy_turret.png");
        Sprite bossSprite = LoadSprite("Assets/Sprites/Generated/boss_supreme_alien.png");
        Sprite projSprite = LoadSprite("Assets/Sprites/anims/scifi_blasterfire_1.png");
        Sprite ringSprite = LoadSprite("Assets/Sprites/Generated/vfx_ring.png");

        Sprite plasmaPickupSprite = LoadSprite("Assets/Sprites/Generated/pickup_plasma.png");
        Sprite grenadePickupSprite = LoadSprite("Assets/Sprites/Generated/pickup_grenade.png");
        Sprite medkitSprite = LoadSprite("Assets/Sprites/Generated/pickup_medkit.png");
        Sprite navCoreSprite = LoadSprite("Assets/Sprites/Generated/part_navcore.png");

        BuildDungeonShell(floorSprite, wallSprite, new Color(0.95f, 0.85f, 1f), new Color(0.8f, 0.7f, 0.95f));

        AutomaticDoor door12 = CreateDoor("Door_1_2", new Vector3(9f, 0f, 0f), doorSprite);
        AutomaticDoor door23 = CreateDoor("Door_2_3", new Vector3(29f, 0f, 0f), doorSprite);
        AutomaticDoor door34 = CreateDoor("Door_3_4", new Vector3(49f, 0f, 0f), doorSprite);

        Transform props = new GameObject("--- Escenario Nave Abandonada ---").transform;

        // Habitación 1: Pasillo de abordaje + Arma de Plasma
        CreateProp("SpaceWindow_1A", new Vector3(-2f, 4.5f, 0f), windowSprite, 1.3f, false, 4, props);
        CreateProp("SpaceWindow_1B", new Vector3(3f, 4.5f, 0f), windowSprite, 1.3f, false, 4, props);
        CreateProp("Container_1", new Vector3(-4f, -3.5f, 0f), boxSprite, 1.1f, true, 3, props);
        CreatePickup("Weapon_Plasma", new Vector3(2f, 0f, 0f), PickupItem.ItemKind.PlasmaRifleWeapon, 1, plasmaPickupSprite);
        CreatePickup("Grenades_Lvl3", new Vector3(4.5f, -2.5f, 0f), PickupItem.ItemKind.GrenadePack, 4, grenadePickupSprite);

        // Habitación 2: Laboratorios Experimentales
        CreateProp("Capsule_2A", new Vector3(14f, 4.4f, 0f), capsuleSprite, 1.3f, true, 3, props);
        CreateProp("Capsule_2B", new Vector3(19f, 4.4f, 0f), capsuleSprite, 1.3f, true, 3, props);
        CreateProp("Capsule_2C", new Vector3(24f, 4.4f, 0f), capsuleSprite, 1.3f, true, 3, props);
        CreateProp("Lab_Console", new Vector3(19f, -4.5f, 0f), consoleSprite, 1.7f, true, 3, props);

        var room2Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Criatura_Experimental_2A", new Vector3(16f, 2f, 0f), EnemyAI2D.EnemyType.AlienCreature, mutantSprite, 0.88f, 4.2f, 80, 18, 1f, projSprite, new Color(0.8f, 1f, 0.85f)),
            CreateEnemy("Criatura_Experimental_2B", new Vector3(22f, -2f, 0f), EnemyAI2D.EnemyType.AlienCreature, mutantSprite, 0.88f, 4.2f, 80, 18, 1f, projSprite, new Color(0.8f, 1f, 0.85f)),
            CreateEnemy("Alien_Lab_2C", new Vector3(24f, 1.5f, 0f), EnemyAI2D.EnemyType.SmallAlien, alienSprite, 1.35f, 3.4f, 60, 14, 1f, projSprite, new Color(0.8f, 1f, 0.7f))
        };
        CreateDungeonRoom("Room_2_Laboratories", new Vector3(19f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door12, door23 }, room2Enemies, null,
            "ASTRONAUTA", "Cápsulas biológicas rotas... ¡criaturas experimentales sueltas!", "Laboratorios asegurados.");

        // Habitación 3: Sala de Motores
        CreateProp("Engine_3A", new Vector3(34f, 4.2f, 0f), genPropSprite, 1.5f, true, 3, props);
        CreateProp("Engine_3B", new Vector3(44f, -4.2f, 0f), genPropSprite, 1.5f, true, 3, props);
        CreateProp("SpaceWindow_3", new Vector3(39f, 5.2f, 0f), windowSprite, 1.3f, false, 4, props);
        CreatePickup("Medkit_Lvl3", new Vector3(33f, -4.2f, 0f), PickupItem.ItemKind.Medkit, 60, medkitSprite);

        var room3Enemies = new List<EnemyAI2D>
        {
            CreateEnemy("Robot_Nave_3A", new Vector3(38f, 2.5f, 0f), EnemyAI2D.EnemyType.SecurityRobot, robotSprite, 1.65f, 3.1f, 85, 16, 1.25f, projSprite, Color.white),
            CreateEnemy("Dron_Nave_3B", new Vector3(42f, -2.5f, 0f), EnemyAI2D.EnemyType.Drone, droneSprite, 1.05f, 3.8f, 70, 15, 1.25f, projSprite, Color.white),
            CreateEnemy("Torreta_Nave_3C", new Vector3(45f, 3.2f, 0f), EnemyAI2D.EnemyType.AutoTurret, turretSprite, 0.88f, 0f, 95, 16, 1.1f, projSprite, Color.white)
        };
        CreateDungeonRoom("Room_3_EngineRoom", new Vector3(39f, 0f, 0f), new Vector2(14f, 10f),
            new List<AutomaticDoor> { door23, door34 }, room3Enemies, null,
            "SISTEMA", "Motores alienígenas detectados. La cabina de control está adelante.", "Sala de motores despejada. Prepárate para el núcleo.");

        // Habitación 4: Cabina de Control + JEFE FINAL: ALIENÍGENA SUPREMO
        CreateProp("Control_Console_4A", new Vector3(67f, 4.5f, 0f), consoleSprite, 1.8f, true, 3, props);
        CreateProp("Control_Console_4B", new Vector3(67f, -4.5f, 0f), consoleSprite, 1.8f, true, 3, props);
        CreateProp("SpaceWindow_4", new Vector3(60f, 6.2f, 0f), windowSprite, 1.4f, false, 4, props);

        GameObject navCoreGO = CreateShipPart("ShipPart_NavigationCore", new Vector3(66f, 0f, 0f),
            ShipPartCollectible.PartType.NavigationCore, "Núcleo de navegación",
            "¡Todos los componentes de ASTRA-07 recuperados! Escapando del planeta.", navCoreSprite);
        navCoreGO.SetActive(false); // Se revela al derrotar al Alienígena Supremo

        SupremeAlienBoss boss = CreateSupremeBoss(new Vector3(63f, 0f, 0f), bossSprite, projSprite, ringSprite, alienSprite, navCoreGO);

        CreateDungeonRoom("Room_4_ControlCabin_Boss", new Vector3(60f, 0f, 0f), new Vector2(16f, 12f),
            new List<AutomaticDoor> { door34 }, new List<EnemyAI2D>(), boss,
            "SISTEMA", "Sistema principal activado... ¡El Alienígena Supremo ha despertado!",
            "¡Has vencido al Alienígena Supremo!");

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level3_AbandonedShip.unity");
    }

    // ════════════════════════════════════════════════════════════════════════
    // HELPERS DE CONSTRUCCIÓN DE ESCENAS Y ENTIDADES
    // ════════════════════════════════════════════════════════════════════════
    private static Scene CreateBaseLevelScene(
        string sceneName, int levelIndex, string levelName, string objective,
        string openSpeaker, string openMessage, Color bgColor, float lightIntensity,
        Vector3 spawnPos, out GameObject playerGO)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = sceneName;

        var gmGO = new GameObject("GameManager");
        gmGO.AddComponent<GameManager>();

        var camGO = CreateMainCamera(new Vector3(spawnPos.x, spawnPos.y, -10f), bgColor, 6.5f);
        var camCtrl = camGO.GetComponent<CameraController>();

        var lightGO = new GameObject("Global Light 2D");
        Light2D l2d = lightGO.AddComponent<Light2D>();
        l2d.lightType = Light2D.LightType.Global;
        l2d.intensity = lightIntensity;

        var spawnGO = new GameObject("PlayerSpawn");
        spawnGO.transform.position = spawnPos;

        playerGO = CreateAstronautPlayer(spawnPos);

        var levelMgrGO = new GameObject("LevelManager");
        LevelManager levelMgr = levelMgrGO.AddComponent<LevelManager>();
        levelMgr.ConfigureLevelMetadata(levelIndex, levelName, objective, openSpeaker, openMessage);

        var so = new SerializedObject(levelMgr);
        so.FindProperty("cameraMinX").floatValue = 2f;
        so.FindProperty("cameraMaxX").floatValue = 60f;
        so.FindProperty("cameraMinY").floatValue = -2f;
        so.FindProperty("cameraMaxY").floatValue = 2f;
        so.FindProperty("applyBoundsToCamera").boolValue = true;
        so.FindProperty("playerSpawnPoint").objectReferenceValue = spawnGO.transform;
        so.FindProperty("cameraController").objectReferenceValue = camCtrl;
        so.ApplyModifiedPropertiesWithoutUndo();

        camCtrl.SetTarget(playerGO.transform);
        camCtrl.SetBounds(2f, 60f, -2f, 2f);

        return scene;
    }

    private static GameObject CreateMainCamera(Vector3 pos, Color bgColor, float orthoSize)
    {
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        camGO.transform.position = pos;

        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgColor;
        cam.farClipPlane = 100f;

        camGO.AddComponent<AudioListener>();
        camGO.AddComponent<UniversalAdditionalCameraData>();
        camGO.AddComponent<CameraController>();
        return camGO;
    }

    private static GameObject CreateAstronautPlayer(Vector3 position)
    {
        var player = new GameObject("AstronautPlayer");
        player.tag = "Player";
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer != -1) player.layer = playerLayer;
        player.transform.position = position;
        player.transform.localScale = new Vector3(4.0f, 4.0f, 1f); // Escala nítida para sprites 15x19 @ 100ppu

        var lightChild = new GameObject("SuitFlashlight");
        lightChild.transform.SetParent(player.transform, false);
        Light2D suitLight = lightChild.AddComponent<Light2D>();
        suitLight.lightType = Light2D.LightType.Point;
        suitLight.pointLightOuterRadius = 6f;
        suitLight.intensity = 1.15f;
        suitLight.color = new Color(0.7f, 0.92f, 1f);

        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = player.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.18f, 0.22f);

        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Assets/Sprites/idle 112x26.png");
        sr.sortingOrder = 10;

        var anim = player.AddComponent<Animator>();
        anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Player_Animator.controller");

        var health = player.AddComponent<HealthSystem>();
        health.ConfigureHealth(100, true);

        var mv = player.AddComponent<PlayerMovement2D>();
        var dash = player.AddComponent<PlayerDash>();
        var animCtrl = player.AddComponent<PlayerAnimationController>();
        var shooting = player.AddComponent<PlayerShooting2D>();

        Sprite laserSpr = LoadSprite("Assets/Sprites/anims/scifi_blasterfire_1.png");
        Sprite grenadeSpr = LoadSprite("Assets/Sprites/Generated/pickup_grenade.png");
        Sprite ringSpr = LoadSprite("Assets/Sprites/Generated/vfx_ring.png");
        shooting.ConfigureVisuals(laserSpr, grenadeSpr, ringSpr);

        var mvSO = new SerializedObject(mv);
        mvSO.FindProperty("playerDash").objectReferenceValue = dash;
        mvSO.FindProperty("spriteRenderer").objectReferenceValue = sr;
        mvSO.ApplyModifiedPropertiesWithoutUndo();

        var dashSO = new SerializedObject(dash);
        dashSO.FindProperty("playerMovement").objectReferenceValue = mv;
        dashSO.FindProperty("healthSystem").objectReferenceValue = health;
        dashSO.ApplyModifiedPropertiesWithoutUndo();

        var animSO = new SerializedObject(animCtrl);
        animSO.FindProperty("playerMovement").objectReferenceValue = mv;
        animSO.FindProperty("playerDash").objectReferenceValue = dash;
        animSO.FindProperty("healthSystem").objectReferenceValue = health;
        animSO.ApplyModifiedPropertiesWithoutUndo();

        return player;
    }

    private static void BuildDungeonShell(Sprite floorSprite, Sprite wallSprite, Color floorTint, Color wallTint)
    {
        Transform layout = new GameObject("--- Habitaciones y Paredes ---").transform;
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1) groundLayer = LayerMask.NameToLayer("Default");

        // Pisos de las 4 habitaciones y los 3 pasillos
        CreateFloorArea("Floor_Room1", new Vector3(0f, 0f, 0f), new Vector2(16f, 10f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Corridor12", new Vector3(9f, 0f, 0f), new Vector2(4f, 4f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Room2", new Vector3(19f, 0f, 0f), new Vector2(16f, 12f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Corridor23", new Vector3(29f, 0f, 0f), new Vector2(4f, 4f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Room3", new Vector3(39f, 0f, 0f), new Vector2(16f, 12f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Corridor34", new Vector3(49f, 0f, 0f), new Vector2(4f, 4f), floorSprite, floorTint, layout);
        CreateFloorArea("Floor_Room4", new Vector3(60f, 0f, 0f), new Vector2(18f, 14f), floorSprite, floorTint, layout);

        // Muros de la Habitación 1 [-8..8, -5..5]
        CreateWall("R1_Top", new Vector3(0f, 5.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R1_Bot", new Vector3(0f, -5.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R1_Left", new Vector3(-8.5f, 0f, 0f), new Vector2(1f, 12f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R1_RightTop", new Vector3(8.5f, 3.75f, 0f), new Vector2(1f, 3.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R1_RightBot", new Vector3(8.5f, -3.75f, 0f), new Vector2(1f, 3.5f), wallSprite, wallTint, groundLayer, layout);

        // Pasillo 1-2 y 2-3 y 3-4 paredes superior/inferior
        CreateWall("C12_Top", new Vector3(9.5f, 2.5f, 0f), new Vector2(3f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("C12_Bot", new Vector3(9.5f, -2.5f, 0f), new Vector2(3f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("C23_Top", new Vector3(29f, 2.5f, 0f), new Vector2(4f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("C23_Bot", new Vector3(29f, -2.5f, 0f), new Vector2(4f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("C34_Top", new Vector3(49f, 2.5f, 0f), new Vector2(4f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("C34_Bot", new Vector3(49f, -2.5f, 0f), new Vector2(4f, 1f), wallSprite, wallTint, groundLayer, layout);

        // Muros de la Habitación 2 [11..27, -6..6]
        CreateWall("R2_Top", new Vector3(19f, 6.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R2_Bot", new Vector3(19f, -6.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R2_LeftTop", new Vector3(10.5f, 4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R2_LeftBot", new Vector3(10.5f, -4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R2_RightTop", new Vector3(27.5f, 4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R2_RightBot", new Vector3(27.5f, -4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);

        // Muros de la Habitación 3 [31..47, -6..6]
        CreateWall("R3_Top", new Vector3(39f, 6.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R3_Bot", new Vector3(39f, -6.5f, 0f), new Vector2(18f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R3_LeftTop", new Vector3(30.5f, 4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R3_LeftBot", new Vector3(30.5f, -4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R3_RightTop", new Vector3(47.5f, 4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R3_RightBot", new Vector3(47.5f, -4.25f, 0f), new Vector2(1f, 4.5f), wallSprite, wallTint, groundLayer, layout);

        // Muros de la Habitación 4 [51..69, -7..7]
        CreateWall("R4_Top", new Vector3(60f, 7.5f, 0f), new Vector2(20f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R4_Bot", new Vector3(60f, -7.5f, 0f), new Vector2(20f, 1f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R4_LeftTop", new Vector3(50.5f, 4.75f, 0f), new Vector2(1f, 5.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R4_LeftBot", new Vector3(50.5f, -4.75f, 0f), new Vector2(1f, 5.5f), wallSprite, wallTint, groundLayer, layout);
        CreateWall("R4_Right", new Vector3(69.5f, 0f, 0f), new Vector2(1f, 16f), wallSprite, wallTint, groundLayer, layout);
    }

    private static void CreateFloorArea(string name, Vector3 pos, Vector2 size, Sprite sprite, Color tint, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.color = tint;
        sr.sortingOrder = 0;
    }

    private static void CreateWall(string name, Vector3 pos, Vector2 size, Sprite sprite, Color tint, int layer, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.layer = layer;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = size;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.color = tint;
        sr.sortingOrder = 2;
    }

    private static AutomaticDoor CreateDoor(string name, Vector3 pos, Sprite sprite)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != -1) go.layer = groundLayer;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 4f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(1f, 4f);
        sr.sortingOrder = 5;

        var door = go.AddComponent<AutomaticDoor>();
        door.ConfigureInitialState(true);
        return door;
    }

    private static void CreateProp(string name, Vector3 pos, Sprite sprite, float scale, bool solidCollider, int sortOrder, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortOrder;

        if (solidCollider)
        {
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer != -1) go.layer = groundLayer;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.85f, 0.85f);
        }
    }

    private static void CreateTerminal(string name, Vector3 pos, Sprite sprite, float scale,
        string speaker, string msg, string prompt, bool autoTrigger, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 1.4f;

        var term = go.AddComponent<InteractiveTerminal>();
        term.Configure(speaker, msg, prompt, autoTrigger);
    }

    private static EnemyAI2D CreateEnemy(string name, Vector3 pos, EnemyAI2D.EnemyType type, Sprite sprite,
        float scale, float speed, int maxHp, int damage, float cooldown, Sprite projSprite, Color tint)
    {
        var enemy = new GameObject(name);
        enemy.transform.position = pos;
        enemy.transform.localScale = Vector3.one * scale;
        enemy.tag = "Enemy";
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer != -1) enemy.layer = enemyLayer;

        var rb = enemy.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        var col = enemy.AddComponent<CircleCollider2D>();
        col.radius = 0.48f;

        var sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = 9;

        enemy.AddComponent<HealthSystem>();
        var ai = enemy.AddComponent<EnemyAI2D>();
        ai.Configure(type, speed, maxHp, damage, cooldown, projSprite, false);
        return ai;
    }

    private static SupremeAlienBoss CreateSupremeBoss(Vector3 pos, Sprite bossSprite, Sprite projSprite, Sprite ringSprite, Sprite minionSprite, GameObject navCore)
    {
        var go = new GameObject("AlienSupremo_Boss");
        go.transform.position = pos;
        go.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        go.tag = "Enemy";
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer != -1) go.layer = enemyLayer;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.85f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = bossSprite;
        sr.color = new Color(0.95f, 0.72f, 1f, 1f);
        sr.sortingOrder = 9;

        go.AddComponent<HealthSystem>();
        var boss = go.AddComponent<SupremeAlienBoss>();
        boss.Configure(projSprite, ringSprite, minionSprite, navCore);
        return boss;
    }

    private static void CreateDungeonRoom(string name, Vector3 center, Vector2 triggerSize,
        List<AutomaticDoor> doors, List<EnemyAI2D> enemies, SupremeAlienBoss boss,
        string enterSpeaker, string enterMsg, string clearMsg)
    {
        var go = new GameObject(name);
        go.transform.position = center;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = triggerSize;

        var room = go.AddComponent<DungeonRoom>();
        room.Configure(name, true, doors, enemies, boss, enterSpeaker, enterMsg, clearMsg);
    }

    private static void CreatePickup(string name, Vector3 pos, PickupItem.ItemKind kind, int amount, Sprite sprite)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.tag = "Collectible";
        int colLayer = LayerMask.NameToLayer("Collectible");
        if (colLayer != -1) go.layer = colLayer;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.75f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 6;

        var item = go.AddComponent<PickupItem>();
        item.Configure(kind, amount);
    }

    private static GameObject CreateShipPart(string name, Vector3 pos, ShipPartCollectible.PartType partType, string partName, string msg, Sprite sprite)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.tag = "Collectible";
        int colLayer = LayerMask.NameToLayer("Collectible");
        if (colLayer != -1) go.layer = colLayer;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.85f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 7;

        var collectible = go.AddComponent<ShipPartCollectible>();
        collectible.Configure(partType, partName, msg);
        return go;
    }

    private static Sprite LoadSprite(string assetPath)
    {
        Sprite direct = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (direct != null) return direct;

        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is Sprite s) return s;
        }
        return null;
    }
}
#endif
