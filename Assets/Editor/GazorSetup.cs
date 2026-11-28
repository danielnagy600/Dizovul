#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Menü: Tools > Dizovul > Gazor beállítása
// 1. Az ACGazor paramétereit és átmeneteit felépíti:
//    Sleep -> Idle (ébredés), Idle <-> Walk <-> Run, Idle/Walk/Run -> Punch1/Punch2/JumpAttack -> Idle, Any -> Dying.
// 2. Az Idle/Walk/Run/Sleep klipeket ismétlődőre állítja.
// 3. A Gazor prefabra felteszi a GazorAI és GazorHealth komponenst (így a jelenet összes Gazorja megkapja).
// Többször is futtatható. Ha a projekt megnyitásakor még nincs beállítva, magától lefut egyszer.
[InitializeOnLoad]
public static class GazorSetup
{
    const string ControllerPath = "Assets/Characters/Gazor/Art/Animations/Animators/ACGazor.controller";
    const string PrefabPath = "Assets/MyPrefabs/Gazor.prefab";
    const string AnimFolder = "Assets/Characters/Gazor/Art/Animations/";
    static readonly string[] LoopingClips = { "GazorIdle", "GazorWalk", "GazorRun", "GazorSleep" };

    static GazorSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (NeedsSetup()) Setup();
        };
    }

    static bool NeedsSetup()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (controller == null || prefab == null) return false;
        return controller.parameters.All(p => p.name != "AttackIndex") || prefab.GetComponent<GazorAI>() == null;
    }

    [MenuItem("Tools/Dizovul/Gazor beállítása")]
    public static void Setup()
    {
        SetupClips();
        if (!SetupController()) return;
        SetupPrefab();
        AssetDatabase.SaveAssets();
        Debug.Log("Gazor beállítva: animator átmenetek, ismétlődő klipek, GazorAI + GazorHealth a prefabon.");
    }

    static void SetupClips()
    {
        foreach (string name in LoopingClips)
        {
            string path = AnimFolder + name + ".fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) { Debug.LogWarning("Nem található: " + path); continue; }

            var clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0) clips = importer.defaultClipAnimations;
            bool changed = false;
            foreach (var c in clips)
            {
                if (c.loopTime) continue;
                c.loopTime = true;
                c.lockRootPositionXZ = true; // helyben fusson, a szkript mozgatja
                changed = true;
            }
            if (!changed) continue;
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }
    }

    static bool SetupController()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null) { Debug.LogError("Nem található: " + ControllerPath); return false; }

        Undo.RecordObject(controller, "Gazor Animator beállítása");

        AddParam(controller, "Move", AnimatorControllerParameterType.Int);
        AddParam(controller, "isSleeping", AnimatorControllerParameterType.Bool);
        AddParam(controller, "Attack", AnimatorControllerParameterType.Trigger);
        AddParam(controller, "AttackIndex", AnimatorControllerParameterType.Int);
        AddParam(controller, "Die", AnimatorControllerParameterType.Trigger);

        var sm = controller.layers[0].stateMachine;
        AnimatorState S(string name)
        {
            var st = sm.states.FirstOrDefault(c => c.state.name == name).state;
            if (st == null) Debug.LogError("Hiányzó állapot az ACGazorban: " + name);
            return st;
        }

        var sleep = S("Sleep"); var idle = S("Idle"); var walk = S("Walk"); var run = S("Run");
        var p1 = S("Punch1"); var p2 = S("Punch2"); var jump = S("JumpAttack"); var dying = S("Dying");
        var all = new[] { sleep, idle, walk, run, p1, p2, jump, dying };
        if (all.Any(s => s == null)) return false;

        foreach (var st in all)
            foreach (var t in st.transitions.ToArray()) st.RemoveTransition(t);
        foreach (var t in sm.anyStateTransitions.Where(t => t.destinationState == dying).ToArray())
            sm.RemoveAnyStateTransition(t);

        sm.defaultState = sleep;
        foreach (var st in new[] { idle, walk, run, p1, p2, jump, dying }) st.tag = "";
        p1.tag = "Attack"; p2.tag = "Attack"; jump.tag = "Attack";

        // Ébredés
        var wake = Quick(sleep, idle, 0.6f);
        wake.AddCondition(AnimatorConditionMode.IfNot, 0, "isSleeping");

        // Idle / Walk / Run a Move érték szerint (0 / 1 / 2)
        var moves = new[] { idle, walk, run };
        for (int from = 0; from < 3; from++)
            for (int to = 0; to < 3; to++)
            {
                if (from == to) continue;
                Quick(moves[from], moves[to], 0.2f).AddCondition(AnimatorConditionMode.Equals, to, "Move");
            }

        // Idle/Walk/Run -> támadások
        var attacks = new[] { p1, p2, jump };
        foreach (var from in moves)
            for (int i = 0; i < attacks.Length; i++)
            {
                var t = Quick(from, attacks[i], 0.15f);
                t.AddCondition(AnimatorConditionMode.If, 0, "Attack");
                t.AddCondition(AnimatorConditionMode.Equals, i, "AttackIndex");
            }

        // Támadás -> Idle a klip végén
        foreach (var atk in attacks)
        {
            var back = atk.AddTransition(idle);
            back.hasExitTime = true; back.exitTime = 0.9f; back.duration = 0.15f;
        }

        // Bármely állapotból -> Dying
        var die = sm.AddAnyStateTransition(dying);
        die.hasExitTime = false; die.duration = 0.1f; die.canTransitionToSelf = false;
        die.AddCondition(AnimatorConditionMode.If, 0, "Die");

        EditorUtility.SetDirty(controller);
        return true;
    }

    static void SetupPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var animator = root.GetComponent<Animator>();
            if (animator != null) animator.applyRootMotion = false;
            foreach (var a in root.GetComponentsInChildren<Animator>(true))
                if (a != animator) a.enabled = false; // a gyerek objektum avatar nélküli Animatora

            if (root.GetComponent<GazorAI>() == null) root.AddComponent<GazorAI>();
            if (root.GetComponent<GazorHealth>() == null) root.AddComponent<GazorHealth>();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static AnimatorStateTransition Quick(AnimatorState from, AnimatorState to, float duration)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false; t.duration = duration;
        return t;
    }

    static void AddParam(AnimatorController c, string name, AnimatorControllerParameterType type)
    {
        if (c.parameters.All(p => p.name != name)) c.AddParameter(name, type);
    }
}
#endif
