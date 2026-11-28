#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Menü: Tools > Dizovul > Lándzsacsapda beállítása
// A nyitott jelenet lándzsacsapda objektumaira (FirstSpears, SecondSpear(s), ThirdSpear(s)) felteszi a SpearTrap
// komponenst, mindegyikre más időzítéssel, hogy ne egyszerre lőjenek. Ha egyiket sem találja, a kijelölt objektumra teszi.
// Az időzítést csak az újonnan felrakott komponensnél állítja be, így az Inspectorban átírt értékek megmaradnak.
// A jelenetet csak módosítottnak jelöli: utána mentsd el (Ctrl+S).
public static class SpearTrapSetup
{
    struct Timing
    {
        public string[] names;
        public float startDelay, interval, stagger, speed;
    }

    static readonly Timing[] Traps =
    {
        new Timing { names = new[] { "FirstSpears",  "FirstSpear"  }, startDelay = 1.5f, interval = 3.0f, stagger = 0.25f, speed = 14f },
        new Timing { names = new[] { "SecondSpear",  "SecondSpears" }, startDelay = 2.5f, interval = 4.0f, stagger = 0.40f, speed = 12f },
        new Timing { names = new[] { "ThirdSpear",   "ThirdSpears"  }, startDelay = 0.8f, interval = 2.2f, stagger = 0.15f, speed = 16f },
    };

    [MenuItem("Tools/Dizovul/Lándzsacsapda beállítása")]
    public static void Setup()
    {
        var done = new List<string>();
        var missing = new List<string>();

        foreach (Timing timing in Traps)
        {
            GameObject target = null;
            foreach (string n in timing.names)
            {
                target = FindInOpenScenes(n);
                if (target != null) break;
            }
            if (target == null) { missing.Add(timing.names[0]); continue; }
            Apply(target, timing);
            done.Add(target.name);
        }

        if (done.Count == 0 && Selection.activeGameObject != null)
        {
            Apply(Selection.activeGameObject, Traps[0]);
            done.Add(Selection.activeGameObject.name);
        }

        if (done.Count == 0)
        {
            EditorUtility.DisplayDialog("Lándzsacsapda",
                "Nem található FirstSpears / SecondSpear / ThirdSpear objektum a nyitott jelenetben, és nincs kijelölve semmi.", "OK");
            return;
        }

        string msg = "Lándzsacsapda beállítva: " + string.Join(", ", done) + ". Mentsd el a jelenetet (Ctrl+S).";
        if (missing.Count > 0) msg += " Nem található: " + string.Join(", ", missing) + ".";
        Debug.Log(msg);
    }

    static void Apply(GameObject target, Timing timing)
    {
        SpearTrap trap = target.GetComponent<SpearTrap>();
        if (trap == null)
        {
            trap = Undo.AddComponent<SpearTrap>(target);
            trap.startDelay = timing.startDelay;
            trap.interval = timing.interval;
            trap.stagger = timing.stagger;
            trap.speed = timing.speed;
            EditorUtility.SetDirty(trap);
        }
        EditorSceneManager.MarkSceneDirty(target.scene);
    }

    static GameObject FindInOpenScenes(string objectName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform found = FindDeep(root.transform, objectName);
                if (found != null) return found.gameObject;
            }
        }
        return null;
    }

    static Transform FindDeep(Transform t, string objectName)
    {
        if (t.name == objectName) return t;
        foreach (Transform child in t)
        {
            Transform found = FindDeep(child, objectName);
            if (found != null) return found;
        }
        return null;
    }
}
#endif
