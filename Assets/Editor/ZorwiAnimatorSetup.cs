#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Menü: Tools > Dizovul > Zorwi Animator beállítása
// Létrehozza az ACZorwi paramétereit és átmeneteit (Idle <-> Walk, Idle/Walk -> Attack1/Attack2 -> Idle, Any -> Dying).
// Többször is futtatható: a kezelt állapotok átmeneteit minden futáskor újraépíti.
public static class ZorwiAnimatorSetup
{
    const string ControllerPath = "Assets/Characters/Zorwi/Art/Animations/Animators/ACZorwi.controller";

    [MenuItem("Tools/Dizovul/Zorwi Animator beállítása")]
    public static void Setup()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null) { Debug.LogError("Nem található: " + ControllerPath); return; }

        Undo.RecordObject(controller, "Zorwi Animator beállítása");

        AddParam(controller, "isWalking", AnimatorControllerParameterType.Bool);
        AddParam(controller, "Attack", AnimatorControllerParameterType.Trigger);
        AddParam(controller, "AttackIndex", AnimatorControllerParameterType.Int);
        AddParam(controller, "Die", AnimatorControllerParameterType.Trigger);

        var sm = controller.layers[0].stateMachine;
        AnimatorState S(string name)
        {
            var st = sm.states.FirstOrDefault(c => c.state.name == name).state;
            if (st == null) Debug.LogError("Hiányzó állapot: " + name);
            return st;
        }

        var idle = S("Idle"); var walk = S("Walk");
        var a1 = S("Attack1"); var a2 = S("Attack2"); var dying = S("Dying");
        if (idle == null || walk == null || a1 == null || a2 == null || dying == null) return;

        foreach (var st in new[] { idle, walk, a1, a2, dying })
            foreach (var t in st.transitions.ToArray()) st.RemoveTransition(t);
        foreach (var t in sm.anyStateTransitions.Where(t => t.destinationState == dying).ToArray())
            sm.RemoveAnyStateTransition(t);

        sm.defaultState = idle;
        a1.tag = "Attack"; a2.tag = "Attack";

        // Idle <-> Walk
        Quick(idle, walk).AddCondition(AnimatorConditionMode.If, 0, "isWalking");
        Quick(walk, idle).AddCondition(AnimatorConditionMode.IfNot, 0, "isWalking");

        // Idle/Walk -> Attack1/Attack2
        foreach (var from in new[] { idle, walk })
        {
            var t1 = Quick(from, a1);
            t1.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            t1.AddCondition(AnimatorConditionMode.Equals, 0, "AttackIndex");
            var t2 = Quick(from, a2);
            t2.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            t2.AddCondition(AnimatorConditionMode.Equals, 1, "AttackIndex");
        }

        // Attack -> Idle a klip végén
        foreach (var atk in new[] { a1, a2 })
        {
            var back = atk.AddTransition(idle);
            back.hasExitTime = true; back.exitTime = 0.9f; back.duration = 0.15f;
        }

        // Bármely állapotból -> Dying
        var die = sm.AddAnyStateTransition(dying);
        die.hasExitTime = false; die.duration = 0.1f; die.canTransitionToSelf = false;
        die.AddCondition(AnimatorConditionMode.If, 0, "Die");

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("ACZorwi beállítva: alapállapot Idle, támadás és séta átmenetek kész.");
    }

    static AnimatorStateTransition Quick(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false; t.duration = 0.15f;
        return t;
    }

    static void AddParam(AnimatorController c, string name, AnimatorControllerParameterType type)
    {
        if (c.parameters.All(p => p.name != name)) c.AddParameter(name, type);
    }
}
#endif
