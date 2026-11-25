#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Menú principal de Space Dungeon en el editor de Unity.
/// Agrupa todos los utilitarios de setup en un único menú accesible.
/// </summary>
public static class SpaceDungeonMenu
{
    [MenuItem("SpaceDungeon/Setup/Build Complete Game (Levels 1 & 2 + Astronaut + Enemies)", false, 0)]
    public static void RunFullSetup()
    {
        Debug.Log("[SpaceDungeon] Iniciando construcción completa del juego...");

        // 1. Configurar layers y tags
        LayerTagSetup.ConfigureLayersAndTags();

        // 2. Crear AnimatorController del jugador
        PlayerAnimatorSetup.CreatePlayerAnimator();

        // 3. Crear escenas completas con plataformas, astronauta y enemigos
        LevelSceneBuilder.BuildLevel1();
        LevelSceneBuilder.BuildLevel2();

        // 4. Registrar escenas en Build Settings
        EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Level1_AlienPlanet.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2_ExtraterrestrialBase.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true)
        };
        EditorBuildSettings.scenes = scenes;

        Debug.Log("[SpaceDungeon] ¡Construcción completa de Niveles 1 y 2 finalizada con éxito!");
    }

    [MenuItem("SpaceDungeon/Documentation/Open Diagnostico", false, 100)]
    public static void OpenDocs()
    {
        Application.OpenURL("https://github.com/VictorGHOSTH/SpaceDoungeon");
    }
}
#endif
