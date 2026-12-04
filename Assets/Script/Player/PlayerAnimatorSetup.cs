#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

/// <summary>
/// Crea los AnimationClips reales desde los spritesheets del astronauta
/// y configura Player_Animator.controller sin clips nulos.
/// </summary>
public static class PlayerAnimatorSetup
{
    private const string CONTROLLER_PATH = "Assets/Animations/Player_Animator.controller";
    private const string CLIPS_FOLDER = "Assets/Animations/Clips";

    [MenuItem("SpaceDungeon/Setup/Create Player Animator Controller")]
    public static AnimatorController CreatePlayerAnimator()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");
        if (!AssetDatabase.IsValidFolder(CLIPS_FOLDER))
            AssetDatabase.CreateFolder("Assets/Animations", "Clips");

        AnimationClip idleClip = CreateOrUpdateSpriteClip("Assets/Sprites/idle 112x26.png", "Astronaut_Idle", 6f, true);
        AnimationClip runClip = CreateOrUpdateSpriteClip("Assets/Sprites/move 112x26.png", "Astronaut_Run", 12f, true);
        AnimationClip dashClip = CreateOrUpdateSpriteClip("Assets/Sprites/fire dash 112x26.png", "Astronaut_Dash", 24f, true);
        AnimationClip hurtClip = CreateOrUpdateSpriteClip("Assets/Sprites/damaged 112x26.png", "Astronaut_Damaged", 10f, false);
        AnimationClip deathClip = CreateOrUpdateSpriteClip("Assets/Sprites/death 112x26.png", "Astronaut_Death", 10f, false);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_PATH);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsDashing", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine rootSM = controller.layers[0].stateMachine;

        AnimatorState stateIdle = rootSM.AddState("Idle", new Vector3(250, 0, 0));
        AnimatorState stateRun = rootSM.AddState("Run", new Vector3(250, 110, 0));
        AnimatorState stateDash = rootSM.AddState("Dash", new Vector3(520, 55, 0));
        AnimatorState stateHurt = rootSM.AddState("Damaged", new Vector3(520, 170, 0));
        AnimatorState stateDeath = rootSM.AddState("Death", new Vector3(520, 260, 0));

        stateIdle.motion = idleClip;
        stateRun.motion = runClip;
        stateDash.motion = dashClip;
        stateHurt.motion = hurtClip;
        stateDeath.motion = deathClip;

        rootSM.defaultState = stateIdle;

        // Idle <-> Run
        AddTransition(stateIdle, stateRun, false, 0.05f, (t) =>
            t.AddCondition(AnimatorConditionMode.Greater, 0.05f, "Speed"));
        AddTransition(stateRun, stateIdle, false, 0.05f, (t) =>
            t.AddCondition(AnimatorConditionMode.Less, 0.05f, "Speed"));

        // Any -> Dash -> Idle
        AnimatorStateTransition anyToDash = rootSM.AddAnyStateTransition(stateDash);
        anyToDash.AddCondition(AnimatorConditionMode.If, 0f, "IsDashing");
        anyToDash.duration = 0.02f;
        anyToDash.hasExitTime = false;
        anyToDash.canTransitionToSelf = false;

        AddTransition(stateDash, stateIdle, false, 0.05f, (t) =>
            t.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsDashing"));

        // Any -> Hurt -> Idle
        AnimatorStateTransition anyToHurt = rootSM.AddAnyStateTransition(stateHurt);
        anyToHurt.AddCondition(AnimatorConditionMode.If, 0f, "Hurt");
        anyToHurt.duration = 0.02f;
        anyToHurt.hasExitTime = false;

        AnimatorStateTransition hurtToIdle = stateHurt.AddTransition(stateIdle);
        hurtToIdle.hasExitTime = true;
        hurtToIdle.exitTime = 0.9f;
        hurtToIdle.duration = 0.05f;

        // Any -> Death
        AnimatorStateTransition anyToDeath = rootSM.AddAnyStateTransition(stateDeath);
        anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Death");
        anyToDeath.duration = 0.02f;
        anyToDeath.hasExitTime = false;
        anyToDeath.canTransitionToSelf = false;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[SpaceDungeon] AnimatorController y clips creados en: {CONTROLLER_PATH}");
        return controller;
    }

    private static void AddTransition(AnimatorState from, AnimatorState to, bool hasExitTime, float duration, System.Action<AnimatorStateTransition> config)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = hasExitTime;
        t.duration = duration;
        config?.Invoke(t);
    }

    private static AnimationClip CreateOrUpdateSpriteClip(string texturePath, string clipName, float frameRate, bool loop)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(texturePath)
            .OfType<Sprite>()
            .OrderBy(s => s.name)
            .ToArray();

        if (sprites.Length == 0)
        {
            Debug.LogWarning($"[PlayerAnimatorSetup] No se encontraron sprites en '{texturePath}'.");
            return null;
        }

        string clipPath = $"{CLIPS_FOLDER}/{clipName}.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, clipPath);
        }

        clip.frameRate = frameRate;

        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        List<ObjectReferenceKeyframe> keyframes = new List<ObjectReferenceKeyframe>();
        for (int i = 0; i < sprites.Length; i++)
        {
            keyframes.Add(new ObjectReferenceKeyframe
            {
                time = i / frameRate,
                value = sprites[i]
            });
        }

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes.ToArray());

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        EditorUtility.SetDirty(clip);
        return clip;
    }
}
#endif
