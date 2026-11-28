#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Menü: Tools > Dizovul > Muccer és a tudás gyümölcse beállítása
// 1. Az ACMuccer paramétereit és átmeneteit felépíti:
//    Idle <-> Walking <-> Running, mozgásból -> Punch1/Punch2/Magic, Roar, Damage -> Idle, Any -> Dying.
// 2. Az Idle/Walking/Running klipeket ismétlődőre állítja.
// 3. A Muccer prefabra felteszi a MuccerAI és MuccerHealth komponenst.
// 4. Az Apple prefabra felteszi a FruitOfKnowledge komponenst (csak Muccer legyőzése után vehető fel).
// Többször is futtatható. Ha a projekt megnyitásakor még nincs beállítva, magától lefut egyszer.
[InitializeOnLoad]
public static class MuccerSetup
{
    const string ControllerPath = "Assets/Characters/Muccer/Art/Animations/Animators/ACMuccer.controller";
    const string PrefabPath = "Assets/MyPrefabs/Muccer.prefab";
    const string ApplePath = "Assets/MyPrefabs/Apple.prefab";
    const string AnimFolder = "Assets/Characters/Muccer/Art/Animations/";
    static readonly string[] LoopingClips = { "MuccerIdle", "MuccerWalking", "MuccerRunning" };

    static MuccerSetup()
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
        var apple = AssetDatabase.LoadAssetAtPath<GameObject>(ApplePath);
        if (controller == null || prefab == null || apple == null) return false;
        return controller.parameters.All(p => p.name != "Hurt")
            || prefab.GetComponent<MuccerAI>() == null
            || apple.GetComponent<FruitOfKnowledge>() == null;
    }

    [MenuItem("Tools/Dizovul/Muccer és a tudás gyümölcse beállítása")]
    public static void Setup()
    {
        SetupClips();
        if (!SetupController()) return;
        AddComponents(PrefabPath, root =>
        {
            var animator = root.GetComponent<Animator>();
            if (animator != null) animator.applyRootMotion = false;
            if (root.GetComponent<MuccerAI>() == null) root.AddComponent<MuccerAI>();
            if (root.GetComponent<MuccerHealth>() == null) root.AddComponent<MuccerHealth>();
        });
        AddComponents(ApplePath, root =>
        {
            if (root.GetComponent<FruitOfKnowledge>() == null) root.AddComponent<FruitOfKnowledge>();
        });
        AssetDatabase.SaveAssets();
        Debug.Log("Muccer beállítva: animator átmenetek, ismétlődő klipek, MuccerAI + MuccerHealth a prefabon, FruitOfKnowledge az almákon.");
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
                c.lockRootPositionXZ = true; // helyben mozogjon, a szkript viszi előre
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

        Undo.RecordObject(controller, "Muccer Animator beállítása");

        AddParam(controller, "Move", AnimatorControllerParameterType.Int);
        AddParam(controller, "Attack", AnimatorControllerParameterType.Trigger);
        AddParam(controller, "AttackIndex", AnimatorControllerParameterType.Int);
        AddParam(controller, "Roar", AnimatorControllerParameterType.Trigger);
        AddParam(controller, "Hurt", AnimatorControllerParameterType.Trigger);
        AddParam(controller, "Die", AnimatorControllerParameterType.Trigger);

        var sm = controller.layers[0].stateMachine;
        AnimatorState S(string name)
        {
            var st = sm.states.FirstOrDefault(c => c.state.name == name).state;
            if (st == null) Debug.LogError("Hiányzó állapot az ACMuccerben: " + name);
            return st;
        }

        var idle = S("Idle"); var walk = S("Walking"); var run = S("Running");
        var p1 = S("Punch1"); var p2 = S("Punch2"); var magic = S("Magic");
        var roar = S("Roar"); var hurt = S("Damage"); var dying = S("Dying");
        var all = new[] { idle, walk, run, p1, p2, magic, roar, hurt, dying };
        if (all.Any(s => s == null)) return false;

        foreach (var st in all)
            foreach (var t in st.transitions.ToArray()) st.RemoveTransition(t);
        foreach (var t in sm.anyStateTransitions.Where(t => t.destinationState == dying).ToArray())
            sm.RemoveAnyStateTransition(t);

        sm.defaultState = idle;
        foreach (var st in all) st.tag = "";
        p1.tag = "Attack"; p2.tag = "Attack"; magic.tag = "Attack";
        roar.tag = "Busy"; hurt.tag = "Busy";

        // Idle / Walking / Running a Move érték szerint (0 / 1 / 2)
        var moves = new[] { idle, walk, run };
        for (int from = 0; from < 3; from++)
            for (int to = 0; to < 3; to++)
            {
                if (from == to) continue;
                Quick(moves[from], moves[to], 0.2f).AddCondition(AnimatorConditionMode.Equals, to, "Move");
            }

        var attacks = new[] { p1, p2, magic };
        foreach (var from in moves)
        {
            for (int i = 0; i < attacks.Length; i++)
            {
                var t = Quick(from, attacks[i], 0.15f);
                t.AddCondition(AnimatorConditionMode.If, 0, "Attack");
                t.AddCondition(AnimatorConditionMode.Equals, i, "AttackIndex");
            }
            Quick(from, roar, 0.2f).AddCondition(AnimatorConditionMode.If, 0, "Roar");
            Quick(from, hurt, 0.1f).AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        }

        // Támadás / ordítás / megtántorodás -> Idle a klip végén
        foreach (var st in new[] { p1, p2, magic, roar, hurt })
        {
            var back = st.AddTransition(idle);
            back.hasExitTime = true; back.exitTime = 0.9f; back.duration = 0.15f;
        }

        var die = sm.AddAnyStateTransition(dying);
        die.hasExitTime = false; die.duration = 0.1f; die.canTransitionToSelf = false;
        die.AddCondition(AnimatorConditionMode.If, 0, "Die");

        EditorUtility.SetDirty(controller);
        return true;
    }

    static void AddComponents(string prefabPath, System.Action<GameObject> edit)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            edit(root);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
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
