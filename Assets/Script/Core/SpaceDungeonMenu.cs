#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Menú principal de SPACE DUNGEON en el Editor de Unity.
/// Centraliza la construcción de niveles, animaciones y capas sin duplicar entradas de menú.
/// </summary>
public static class SpaceDungeonMenu
{
    [MenuItem("SpaceDungeon/Setup/Build Complete Game (MainMenu + Levels 1-3)", false, 0)]
    public static void RunFullSetup()
    {
        LevelSceneBuilder.BuildAllScenes();
    }

    [MenuItem("SpaceDungeon/Setup/Build MainMenu Scene", false, 20)]
    public static void BuildMenuOnly()
    {
        LevelSceneBuilder.ConfigureGeneratedSprites();
        LevelSceneBuilder.BuildMainMenu();
    }

    [MenuItem("SpaceDungeon/Setup/Build Level 1 (Planeta Alienigena)", false, 21)]
    public static void BuildLevel1Only()
    {
        LevelSceneBuilder.ConfigureGeneratedSprites();
        LevelSceneBuilder.BuildLevel1();
    }

    [MenuItem("SpaceDungeon/Setup/Build Level 2 (Base Extraterrestre)", false, 22)]
    public static void BuildLevel2Only()
    {
        LevelSceneBuilder.ConfigureGeneratedSprites();
        LevelSceneBuilder.BuildLevel2();
    }

    [MenuItem("SpaceDungeon/Setup/Build Level 3 (Nave Abandonada + Boss)", false, 23)]
    public static void BuildLevel3Only()
    {
        LevelSceneBuilder.ConfigureGeneratedSprites();
        LevelSceneBuilder.BuildLevel3();
    }
}
#endif
