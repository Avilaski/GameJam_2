using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GameplayAnimationSetup
{
    private const string AnimationFolder = "Assets/Animations/Gameplay";
    private const string PackFolder = "Assets/Animations/Action Adventure Pack(1)/";

    [InitializeOnLoadMethod]
    private static void QueueInitialSetup()
    {
        if (File.Exists("Temp/FixRunningMotion.request"))
        {
            EditorApplication.delayCall += FixRunningMotion;
        }

        if (File.Exists("Temp/ValidateGameplayAnimations.request"))
        {
            EditorApplication.delayCall += Validate;
        }

        if (!Application.isBatchMode && !File.Exists(AnimationFolder + "/BossGameplay.controller"))
        {
            EditorApplication.delayCall += RunWhenReady;
        }
    }

    [MenuItem("Tools/Game Jam/Fix Running Motion")]
    public static void FixRunningMotion()
    {
        File.Delete("Temp/FixRunningMotion.request");
        float before = MeasureRunningDisplacement();
        PrepareClip(PackFolder + "running.fbx", true);
        float after = MeasureRunningDisplacement();
        AssetDatabase.SaveAssets();
        File.WriteAllText("Temp/RunningMotionValidation.txt",
            "Run hip horizontal excursion before: " + before + " meters; after: " + after + " meters.");
        if (after < 0.0001f || after > 0.3f)
        {
            throw new InvalidOperationException("Running still moves the hips too far from the character root: " + after);
        }

        Debug.Log("RUNNING_MOTION_FIXED: horizontal hip excursion " + before + " -> " + after);
    }

    private static float MeasureRunningDisplacement()
    {
        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            GameObject player = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Vanguard By T. Choonyung.fbx"));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(player, preview);
            Animator animator = player.GetComponent<Animator>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimationFolder + "/PlayerMovement.controller");
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.Rebind();
            animator.SetFloat("MoveSpeed", 1f);
            animator.SetBool("Grounded", true);
            animator.Play("Run");
            animator.Update(0f);
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            Bounds positions = new Bounds(hips.position - player.transform.position, Vector3.zero);
            for (int i = 0; i < 100; i++)
            {
                animator.Update(0.02f);
                positions.Encapsulate(hips.position - player.transform.position);
            }

            return new Vector2(positions.size.x, positions.size.z).magnitude;
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(preview);
        }
    }

    [MenuItem("Tools/Game Jam/Validate Gameplay Animations")]
    public static void Validate()
    {
        File.Delete("Temp/ValidateGameplayAnimations.request");
        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            GameObject player = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Vanguard By T. Choonyung.fbx"));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(player, preview);
            Animator playerAnimator = player.GetComponent<Animator>();
            playerAnimator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimationFolder + "/PlayerMovement.controller");
            playerAnimator.applyRootMotion = false;
            playerAnimator.Rebind();
            playerAnimator.SetBool("Grounded", true);
            playerAnimator.Play("Idle");
            Advance(playerAnimator, 0.3f);
            RequireState(playerAnimator, "Idle");
            playerAnimator.SetFloat("MoveSpeed", 1f);
            Advance(playerAnimator, 0.4f);
            RequireState(playerAnimator, "Run");
            playerAnimator.SetBool("Grounded", false);
            Advance(playerAnimator, 0.4f);
            RequireState(playerAnimator, "Jump");
            playerAnimator.SetBool("Grounded", true);
            Advance(playerAnimator, 0.4f);
            RequireState(playerAnimator, "Run");
            playerAnimator.SetFloat("MoveSpeed", 0f);
            Advance(playerAnimator, 0.4f);
            RequireState(playerAnimator, "Idle");

            GameObject boss = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Mutant.fbx"));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(boss, preview);
            Animator bossAnimator = boss.GetComponent<Animator>();
            if (bossAnimator == null)
            {
                bossAnimator = boss.AddComponent<Animator>();
            }

            bossAnimator.avatar = LoadAvatar("Assets/Animations/Mutant Idle.fbx");
            bossAnimator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimationFolder + "/BossGameplay.controller");
            bossAnimator.applyRootMotion = false;
            bossAnimator.Rebind();
            bossAnimator.Update(0f);
            foreach (string attack in new[] { "Flexing", "Punch", "Swiping", "Downward", "Roar" })
            {
                bossAnimator.CrossFadeInFixedTime(attack, 0.1f, 0, 0f);
                Advance(bossAnimator, 0.3f);
                RequireState(bossAnimator, attack);
                float length = bossAnimator.GetCurrentAnimatorStateInfo(0).length;
                Advance(bossAnimator, length + 0.5f);
                RequireState(bossAnimator, "Idle");
            }

            if (!playerAnimator.isHuman || !bossAnimator.isHuman ||
                playerAnimator.GetBoneTransform(HumanBodyBones.Head) == null ||
                bossAnimator.GetBoneTransform(HumanBodyBones.Head) == null)
            {
                throw new InvalidOperationException("The character skeletons did not bind to their humanoid avatars.");
            }

            File.WriteAllText("Temp/GameplayAnimationValidation.txt", "PASS: Player Idle/Run/Jump/Run/Idle transitions; all five boss attacks return to Idle; both humanoid skeletons bind.");
            Debug.Log("GAMEPLAY_ANIMATIONS_VALIDATED");
        }
        catch (Exception exception)
        {
            File.WriteAllText("Temp/GameplayAnimationValidation.txt", exception.ToString());
            throw;
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(preview);
        }
    }

    private static void Advance(Animator animator, float duration)
    {
        for (float elapsed = 0f; elapsed < duration; elapsed += 0.02f)
        {
            animator.Update(0.02f);
        }
    }

    private static void RequireState(Animator animator, string state)
    {
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(state))
        {
            throw new InvalidOperationException("Expected Animator state: " + state);
        }
    }

    private static void RunWhenReady()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += RunWhenReady;
            return;
        }

        Run();
    }

    [MenuItem("Tools/Game Jam/Set Up Gameplay Animations")]
    public static void Run()
    {
        Directory.CreateDirectory(AnimationFolder);
        AssetDatabase.Refresh();
        PrepareModel("Assets/Prefabs/Vanguard By T. Choonyung.fbx");
        AnimationClip playerIdle = PrepareClip(PackFolder + "idle.fbx", true);
        AnimationClip playerRun = PrepareClip(PackFolder + "running.fbx", true);
        AnimationClip playerJump = PrepareClip(PackFolder + "jumping up.fbx", false);
        AnimationClip bossIdle = PrepareClip("Assets/Animations/Mutant Idle.fbx", true);
        AnimationClip flexing = PrepareClip("Assets/Animations/Mutant Flexing Muscles.fbx", false);
        AnimationClip punch = PrepareClip("Assets/Animations/Mutant Punch.fbx", false);
        AnimationClip swiping = PrepareClip("Assets/Animations/Mutant Swiping.fbx", false);
        AnimationClip downward = PrepareClip("Assets/Animations/Standing Melee Attack Downward.fbx", false);
        AnimationClip roar = PrepareClip("Assets/Animations/Mutant Roaring.fbx", false);

        AnimatorController playerController = CreateController(AnimationFolder + "/PlayerMovement.controller");
        playerController.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        playerController.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        AnimatorControllerParameter[] parameters = playerController.parameters;
        parameters[1].defaultBool = true;
        playerController.parameters = parameters;
        AnimatorStateMachine playerMachine = playerController.layers[0].stateMachine;
        AnimatorState idle = AddState(playerMachine, "Idle", playerIdle, 200f, 0f);
        AnimatorState run = AddState(playerMachine, "Run", playerRun, 450f, 0f);
        AnimatorState jump = AddState(playerMachine, "Jump", playerJump, 320f, 150f);
        playerMachine.defaultState = idle;
        Transition(idle, run).AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
        Transition(run, idle).AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
        Transition(idle, jump).AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        Transition(run, jump).AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        AnimatorStateTransition landIdle = Transition(jump, idle);
        landIdle.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        landIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
        AnimatorStateTransition landRun = Transition(jump, run);
        landRun.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        landRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

        AnimatorController bossController = CreateController(AnimationFolder + "/BossGameplay.controller");
        AnimatorStateMachine bossMachine = bossController.layers[0].stateMachine;
        AnimatorState bossIdleState = AddState(bossMachine, "Idle", bossIdle, 200f, 0f);
        bossMachine.defaultState = bossIdleState;
        string[] names = { "Flexing", "Punch", "Swiping", "Downward", "Roar" };
        AnimationClip[] clips = { flexing, punch, swiping, downward, roar };
        for (int i = 0; i < names.Length; i++)
        {
            AnimatorState state = AddState(bossMachine, names[i], clips[i], 450f, i * 90f);
            AnimatorStateTransition returnToIdle = Transition(state, bossIdleState);
            returnToIdle.hasExitTime = true;
            returnToIdle.exitTime = 0.95f;
        }

        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/MutantFight.unity");
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene("Assets/Scenes/MutantFight.unity", OpenSceneMode.Additive);
        }
        PlayerMovement player = UnityEngine.Object.FindFirstObjectByType<PlayerMovement>();
        BossAttackController boss = UnityEngine.Object.FindFirstObjectByType<BossAttackController>();
        if (player == null || boss == null)
        {
            throw new InvalidOperationException("The gameplay scene needs a player and boss scheduler.");
        }

        Animator playerAnimator = player.GetComponent<Animator>();
        if (playerAnimator == null)
        {
            playerAnimator = player.gameObject.AddComponent<Animator>();
        }

        playerAnimator.avatar = LoadAvatar("Assets/Prefabs/Vanguard By T. Choonyung.fbx");
        playerAnimator.runtimeAnimatorController = playerController;
        playerAnimator.applyRootMotion = false;
        playerAnimator.enabled = true;
        SerializedObject playerObject = new SerializedObject(player);
        playerObject.FindProperty("animator").objectReferenceValue = playerAnimator;
        playerObject.ApplyModifiedPropertiesWithoutUndo();

        Animator bossAnimator = boss.GetComponent<Animator>();
        if (bossAnimator == null)
        {
            bossAnimator = boss.gameObject.AddComponent<Animator>();
        }

        // Give only the gameplay Animator a humanoid avatar; keep the cinematic controller intact.
        bossAnimator.avatar = LoadAvatar("Assets/Animations/Mutant Idle.fbx");
        bossAnimator.runtimeAnimatorController = bossController;
        bossAnimator.applyRootMotion = false;
        bossAnimator.enabled = true;
        SerializedObject bossObject = new SerializedObject(boss);
        bossObject.FindProperty("attackAnimator").objectReferenceValue = bossAnimator;
        bossObject.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("GAMEPLAY_ANIMATIONS_READY: player idle/run/jump and five boss attacks configured.");
    }

    private static void PrepareModel(string path)
    {
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            throw new InvalidOperationException("Missing model: " + path);
        }

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.SaveAndReimport();
        LoadAvatar(path);
    }

    private static AnimationClip PrepareClip(string path, bool loop)
    {
        PrepareModel(path);
        ModelImporter importer = (ModelImporter)AssetImporter.GetAtPath(path);
        ModelImporterClipAnimation[] clips = importer.clipAnimations;
        if (clips.Length == 0)
        {
            clips = importer.defaultClipAnimations;
        }

        foreach (ModelImporterClipAnimation clip in clips)
        {
            clip.loopTime = loop;
            clip.loopPose = loop;
            clip.lockRootRotation = true;
            clip.lockRootHeightY = true;
            // Extract a travelling run's horizontal motion instead of baking it into the body pose.
            // PlayerMovement owns displacement, so the Animator leaves that extracted motion unapplied.
            clip.lockRootPositionXZ = !path.EndsWith("/running.fbx");
            clip.keepOriginalOrientation = true;
            clip.keepOriginalPositionXZ = !path.EndsWith("/running.fbx");
        }

        importer.clipAnimations = clips;
        importer.SaveAndReimport();
        AnimationClip result = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .FirstOrDefault(clip => !clip.name.StartsWith("__preview__"));
        if (result == null || !result.isHumanMotion)
        {
            throw new InvalidOperationException("No humanoid animation imported: " + path);
        }

        Debug.Log("Gameplay clip imported: " + path + " (" + result.length + " seconds)");
        return result;
    }

    private static Avatar LoadAvatar(string path)
    {
        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
        if (avatar == null || !avatar.isValid || !avatar.isHuman)
        {
            throw new InvalidOperationException("Invalid humanoid avatar: " + path);
        }

        return avatar;
    }

    private static AnimatorController CreateController(string path)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        foreach (ChildAnimatorState state in machine.states)
        {
            machine.RemoveState(state.state);
        }

        controller.parameters = new AnimatorControllerParameter[0];
        return controller;
    }

    private static AnimatorState AddState(AnimatorStateMachine machine, string name, AnimationClip clip, float x, float y)
    {
        AnimatorState state = machine.AddState(name, new Vector3(x, y));
        state.motion = clip;
        state.writeDefaultValues = false;
        return state;
    }

    private static AnimatorStateTransition Transition(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.hasFixedDuration = true;
        transition.duration = to.name == "Idle" ? 0.06f : 0.12f;
        return transition;
    }
}
