#if UNITY_EDITOR
using System.Linq;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Dizovul mozgásához tartozó beállítások (az Invector Third Person Controller mintájára).
//
// Tools > Dizovul > Gurulás animáció beállítása
//   Ha van Assets/Characters/Dizovul/Art/Animations/Roll.fbx (pl. Mixamo "Stand To Roll"),
//   felvesz egy "Roll" állapotot a DizovulAC-ba. A DizovulMovement kódból indítja és zárja le,
//   ezért átmenet nem kell. Animáció nélkül a gurulás gyors kitérésként működik.
//   Ha a Roll.fbx megvan, de az állapot még nincs, a projekt megnyitásakor magától lefut.
//
// Tools > Dizovul > Kamera beállítása (Invector-stílus)
//   A régi (elavult) CinemachineFreeLook kamerát kikapcsolja (nem törli), és helyette
//   Cinemachine 3 kamerát hoz létre: vállmagasságra néz, egérrel körbeforgatható,
//   görgővel zoomol, és falnál előrehúzódik, hogy a karakter mindig látsszon.
//   A Game jelenetnek nyitva kell lennie.
[InitializeOnLoad]
public static class DizovulSetup
{
    const string ControllerPath = "Assets/Characters/Dizovul/Art/Animations/DizovulAC.controller";
    const string RollClipPath = "Assets/Characters/Dizovul/Art/Animations/Roll.fbx";
    const string RollState = "Roll";
    const string NewCameraName = "Third Person Camera (Invector)";
    const string CameraTargetName = "CameraTarget";

    static DizovulSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (RollNeedsSetup()) SetupRoll();
        };
    }

    static AnimationClip LoadRollClip()
    {
        return AssetDatabase.LoadAllAssetsAtPath(RollClipPath)
            .OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__"));
    }

    static bool RollNeedsSetup()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null || LoadRollClip() == null) return false;
        return controller.layers[0].stateMachine.states.All(s => s.state.name != RollState);
    }

    [MenuItem("Tools/Dizovul/Gurulás animáció beállítása")]
    public static void SetupRoll()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        var clip = LoadRollClip();
        if (controller == null)
        {
            Debug.LogError("DizovulSetup: nem található " + ControllerPath);
            return;
        }
        if (clip == null)
        {
            Debug.LogWarning("DizovulSetup: nincs gurulás animáció. Tölts le egyet (pl. Mixamo: \"Stand To Roll\", " +
                             "In Place kikapcsolva, Without Skin), és mentsd ide: " + RollClipPath +
                             ". Rig: Humanoid, Avatar: a Dizovul többi animációjáé.");
            return;
        }

        var sm = controller.layers[0].stateMachine;
        var existing = sm.states.FirstOrDefault(s => s.state.name == RollState).state;
        var state = existing != null ? existing : sm.AddState(RollState, new Vector3(300, 300, 0));
        state.motion = clip;
        state.writeDefaultValues = true;
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("DizovulSetup: a Roll állapot kész a DizovulAC-ban (" + clip.name + ").");
    }

    [MenuItem("Tools/Dizovul/Kamera beállítása (Invector-stílus)")]
    public static void SetupCamera()
    {
        var player = Object.FindAnyObjectByType<DizovulMovement>();
        if (player == null)
        {
            EditorUtility.DisplayDialog("Dizovul kamera", "Nincs DizovulMovement a megnyitott jelenetben. Nyisd meg a Game jelenetet.", "OK");
            return;
        }

        if (GameObject.Find(NewCameraName) != null &&
            !EditorUtility.DisplayDialog("Dizovul kamera", "Az új kamera már létezik. Újra létrehozzam?", "Igen", "Mégse"))
            return;

        Undo.SetCurrentGroupName("Dizovul kamera beállítása");
        int group = Undo.GetCurrentGroup();

        // 1. Célpont vállmagasságban (a régi kamera a talpára nézett)
        Transform target = player.transform.Find(CameraTargetName);
        if (target == null)
        {
            var go = new GameObject(CameraTargetName);
            Undo.RegisterCreatedObjectUndo(go, "CameraTarget");
            target = go.transform;
            target.SetParent(player.transform, false);
        }
        var cc = player.GetComponent<CharacterController>();
        float height = cc != null ? cc.center.y + cc.height * 0.3f : 1.4f;
        target.localPosition = new Vector3(0f, height, 0f);
        target.localRotation = Quaternion.identity;

        // 2. Régi kamerák kikapcsolása (az egér-invertálást átvesszük)
        bool invertX = false, invertY = true;
        Transform parent = null;
        foreach (var vcam in Object.FindObjectsByType<CinemachineVirtualCameraBase>())
        {
            if (vcam is CinemachineCamera || vcam.ParentCamera != null) continue; // a FreeLook belső rigjeit nem külön kezeljük
            var so = new SerializedObject(vcam);
            var x = so.FindProperty("m_XAxis.m_InvertInput");
            var y = so.FindProperty("m_YAxis.m_InvertInput");
            if (x != null) invertX = x.boolValue;
            if (y != null) invertY = y.boolValue;
            parent = vcam.transform.parent;
            Undo.RecordObject(vcam.gameObject, "Régi kamera kikapcsolása");
            vcam.gameObject.SetActive(false);
        }

        var old = GameObject.Find(NewCameraName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        // 3. Új Cinemachine 3 kamera
        var camGo = new GameObject(NewCameraName);
        Undo.RegisterCreatedObjectUndo(camGo, NewCameraName);
        if (parent != null) camGo.transform.SetParent(parent, false);

        var cam = Undo.AddComponent<CinemachineCamera>(camGo);
        cam.Target.TrackingTarget = target;
        cam.Priority = 20;
        cam.Lens.FieldOfView = 50f;
        cam.Lens.NearClipPlane = 0.1f;
        cam.Lens.FarClipPlane = 5000f;

        var orbit = Undo.AddComponent<CinemachineOrbitalFollow>(camGo);
        orbit.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.ThreeRing;
        orbit.Orbits = new Cinemachine3OrbitRig.Settings
        {
            Top = new Cinemachine3OrbitRig.Orbit { Height = 2.2f, Radius = 2.4f },
            Center = new Cinemachine3OrbitRig.Orbit { Height = 0.5f, Radius = 4.2f },
            Bottom = new Cinemachine3OrbitRig.Orbit { Height = -0.7f, Radius = 2.6f },
            SplineCurvature = 0.5f,
        };
        var tracker = orbit.TrackerSettings;
        tracker.BindingMode = BindingMode.WorldSpace; // egérrel szabadon forgatható, mint az Invectornál
        tracker.PositionDamping = new Vector3(0.15f, 0.25f, 0.15f);
        orbit.TrackerSettings = tracker;
        orbit.HorizontalAxis.Value = player.transform.eulerAngles.y; // a karakter mögül indul
        orbit.HorizontalAxis.Recentering.Enabled = false;
        orbit.VerticalAxis.Recentering.Enabled = false;
        orbit.RadialAxis.Range = new Vector2(0.6f, 1.5f);  // görgő: közelebb / távolabb
        orbit.RadialAxis.Value = 1f;
        orbit.RadialAxis.Center = 1f;

        var composer = Undo.AddComponent<CinemachineRotationComposer>(camGo);
        composer.Damping = new Vector2(0.4f, 0.4f);

        var deoccluder = Undo.AddComponent<CinemachineDeoccluder>(camGo);
        deoccluder.CollideAgainst = ~(LayerMask.GetMask("Ignore Raycast", "UI", "Water"));
        deoccluder.MinimumDistanceFromTarget = 0.6f; // a karakter saját colliderei ne zavarjanak
        var avoid = deoccluder.AvoidObstacles;
        avoid.Enabled = true;
        avoid.CameraRadius = 0.25f;
        avoid.Strategy = CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward;
        avoid.Damping = 0.3f;
        avoid.DampingWhenOccluded = 0.05f;
        avoid.SmoothingTime = 0.1f;
        deoccluder.AvoidObstacles = avoid;

        var input = Undo.AddComponent<CinemachineInputAxisController>(camGo);
        input.SynchronizeControllers();
        foreach (var c in input.Controllers)
        {
            c.Enabled = true;
            switch (c.Name)
            {
                case "Look Orbit X":
                    c.Input.LegacyInput = "Mouse X";
                    c.Input.LegacyGain = invertX ? -150f : 150f;
                    break;
                case "Look Orbit Y":
                    c.Input.LegacyInput = "Mouse Y";
                    c.Input.LegacyGain = invertY ? -60f : 60f;
                    break;
                case "Orbit Scale":
                    c.Input.LegacyInput = "Mouse ScrollWheel";
                    c.Input.LegacyGain = -2f;
                    break;
            }
        }

        // 4. A fő kamerán legyen CinemachineBrain
        var mainCam = GameObject.FindWithTag("MainCamera");
        if (mainCam != null && mainCam.GetComponent<CinemachineBrain>() == null)
            Undo.AddComponent<CinemachineBrain>(mainCam);

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        Selection.activeGameObject = camGo;
        Debug.Log("DizovulSetup: kész az új kamera. A régi FreeLook ki van kapcsolva; ha az új nem tetszik, " +
                  "töröld az új kamerát és kapcsold vissza a régit (vagy Ctrl+Z). Mentsd a jelenetet!");
    }
}
#endif
