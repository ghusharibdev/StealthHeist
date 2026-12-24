using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using Object = UnityEngine.Object;

// Run explicitly from the Tools menu, outside Play Mode. No automatic scene edits on import.
public static class Step4AnimationSetup
{
    private const string ScenePath = "Assets/Scenes/MissionComplete.unity";
    private const string Folder = "Assets/Animations/Player/Reveal";
    private const string ClipPath = Folder + "/RecoveryStep.anim";
    private const string ControllerPath = Folder + "/RevealAnimator.controller";
    private const string TrackName = "Eve Recovery Step";
    private const string ActorName = "Eve Reveal Actor";
    private const float StepDuration = 0.6f;
    private const float StepDistance = 0.6f;

    [MenuItem("Tools/Stealth Heist/Set Up Step 4 Reveal")]
    public static void SetUp()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before setting up the reveal.");
            return;
        }

        Scene originalActive = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !scene.IsValid() || !scene.isLoaded;
        if (openedHere)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

        try
        {
            PlayableDirector director = scene.GetRootGameObjects()
                .SelectMany(go => go.GetComponentsInChildren<PlayableDirector>(true)).Single();
            TimelineAsset timeline = director.playableAsset as TimelineAsset;
            if (timeline == null)
                throw new InvalidOperationException("Mission Complete is missing its reveal Timeline.");

            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Animations/Player", "Reveal");

            AnimationClip step = CreateStepClip();
            AnimatorController controller = CreateRevealController();
            GameObject actor = scene.GetRootGameObjects().SingleOrDefault(go => go.name == ActorName);
            if (actor == null)
            {
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/Animations/Player/Eve By J.Gonzales.fbx");
                if (model == null)
                    throw new InvalidOperationException("Eve's source model is missing.");
                actor = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
                actor.name = ActorName;
                actor.transform.SetPositionAndRotation(new Vector3(-1.3f, 0f, -1.2f), Quaternion.identity);
            }

            Animator animator = actor.GetComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = true;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            MissionRevealRootMotion motion = actor.GetComponent<MissionRevealRootMotion>();
            if (motion == null)
                motion = actor.AddComponent<MissionRevealRootMotion>();
            var settings = new SerializedObject(motion);
            settings.FindProperty("reveal").objectReferenceValue = director;
            settings.FindProperty("stepStart").floatValue = 0.2f;
            settings.FindProperty("stepDuration").floatValue = StepDuration;
            settings.FindProperty("maximumTravel").floatValue = StepDistance;
            settings.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);

            AnimationTrack track = timeline.GetOutputTracks().OfType<AnimationTrack>()
                .SingleOrDefault(t => t.name == TrackName);
            if (track == null)
                track = timeline.CreateTrack<AnimationTrack>(null, TrackName);
            track.trackOffset = TrackOffset.ApplySceneOffsets;
            track.applyAvatarMask = false;
            foreach (TimelineClip previous in track.GetClips().ToArray())
                track.DeleteClip(previous);

            TimelineClip clip = track.CreateClip<AnimationPlayableAsset>();
            var playable = (AnimationPlayableAsset)clip.asset;
            playable.clip = step;
            playable.removeStartOffset = true;
            playable.applyFootIK = true;
            clip.displayName = "Eve steps towards the recovered artifact";
            clip.start = 0.2;
            clip.duration = StepDuration;
            clip.easeInDuration = 0.08;
            clip.easeOutDuration = 0;
            // Timeline exposes this setting read-only outside its own editor assembly.
            var trackSettings = new SerializedObject(track);
            trackSettings.FindProperty("m_Clips").GetArrayElementAtIndex(0)
                .FindPropertyRelative("m_PostExtrapolationMode").intValue = (int)TimelineClip.ClipExtrapolation.Hold;
            trackSettings.ApplyModifiedPropertiesWithoutUndo();
            director.SetGenericBinding(track, animator);

            EditorUtility.SetDirty(playable);
            EditorUtility.SetDirty(track);
            EditorUtility.SetDirty(timeline);
            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save MissionComplete.unity.");
            Debug.Log("Step 4 reveal ready: separate Eve actor, 0.6-second non-in-place step, " +
                "Timeline animation track and scripted OnAnimatorMove. " +
                "Open MissionComplete and press Play to check framing, motion, and results.");
        }
        finally
        {
            if (originalActive.IsValid() && originalActive.isLoaded)
                SceneManager.SetActiveScene(originalActive);
            if (openedHere)
                EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static AnimationClip CreateStepClip()
    {
        AnimationClip walk = LoadClip("Assets/Animations/Player/Eve By J.Gonzales@Walking.fbx");
        AnimationClip generated = Object.Instantiate(walk);
        generated.name = "RecoveryStep";

        // The imported walk is in-place. Author a reveal-only body/root trajectory,
        // preserving its humanoid leg/arm animation. Gameplay clips remain unchanged.
        var zBinding = EditorCurveBinding.FloatCurve("", typeof(Animator), "RootT.z");
        AnimationCurve originalZ = AnimationUtility.GetEditorCurve(walk, zBinding);
        float startZ = originalZ != null ? originalZ.Evaluate(0f) : 0f;
        var trajectory = AnimationCurve.Linear(0f, startZ, StepDuration, startZ + StepDistance);
        AnimationUtility.SetEditorCurve(generated, zBinding, trajectory);

        var clipSettings = AnimationUtility.GetAnimationClipSettings(generated);
        clipSettings.startTime = 0f;
        clipSettings.stopTime = StepDuration;
        clipSettings.loopTime = false;
        clipSettings.loopBlend = false;
        clipSettings.loopBlendPositionXZ = false;
        clipSettings.loopBlendPositionY = true;
        clipSettings.loopBlendOrientation = true;
        clipSettings.keepOriginalPositionXZ = true;
        AnimationUtility.SetAnimationClipSettings(generated, clipSettings);

        AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath);
        if (existing == null)
        {
            AssetDatabase.CreateAsset(generated, ClipPath);
            return generated;
        }
        EditorUtility.CopySerialized(generated, existing);
        Object.DestroyImmediate(generated);
        EditorUtility.SetDirty(existing);
        return existing;
    }

    private static AnimatorController CreateRevealController()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller != null)
            return controller;
        controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        AnimatorState idle = controller.layers[0].stateMachine.AddState("Idle");
        idle.motion = LoadClip("Assets/Animations/Player/Eve By J.Gonzales@Idle.fbx");
        controller.layers[0].stateMachine.defaultState = idle;
        return controller;
    }

    private static AnimationClip LoadClip(string path)
    {
        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal));
        if (clip == null)
            throw new InvalidOperationException("Animation clip missing: " + path);
        return clip;
    }
}
