using UnityEngine;

// A tudás gyümölcse (az almák az "Appels" csoportban): ha Dizovul odaér, felveheti, és ezzel megnyeri a játékot,
// de csak akkor, ha Muccer, a főellenség már meghalt. Addig egy figyelmeztetés jelenik meg.
// A MuccerSetup menü az Apple prefabra teszi, így minden alma megkapja.
public class FruitOfKnowledge : MonoBehaviour
{
    public float pickupRadius = 1.6f;      // Dizovul testközéppontjától mérve (ugrással magasabbra is elér)
    public GameObject WinPicture;          // ha üres, a jelenetben lévő (rejtett) "Win" objektumot jeleníti meg
    public float hintDuration = 3f;

    const string HintKey = "defeatMuccerText";
    const string HintFallback = "Előbb győzd le Muccert!";

    static float hintUntil;
    static float nextHintAllowed;
    static bool gameWon;

    DizovulMovement player;

    void Start()
    {
        gameWon = false;
        hintUntil = 0f;
        player = FindAnyObjectByType<DizovulMovement>();
    }

    void Update()
    {
        if (gameWon || player == null || player.IsDead) return;

        Vector3 body = player.transform.position + Vector3.up * 1.0f;
        if ((transform.position - body).sqrMagnitude > pickupRadius * pickupRadius) return;

        if (!MuccerHealth.AllDefeated())
        {
            if (Time.time >= nextHintAllowed)
            {
                hintUntil = Time.time + hintDuration;
                nextHintAllowed = hintUntil + 1f;
            }
            return;
        }

        PickUp();
    }

    void PickUp()
    {
        gameWon = true;
        gameObject.SetActive(false);
        player.Win();

        GameObject win = WinPicture != null ? Instantiate(WinPicture) : FindSceneWin();
        if (win != null)
        {
            win.transform.SetParent(null, false); // a saját Canvasa van, a szülőtől függetlenül látszódjon
            win.SetActive(true);
        }
        else Debug.LogWarning("FruitOfKnowledge: nem található \"Win\" objektum a jelenetben.");

        Cursor.visible = true;                 // a győzelmi kép gombjaihoz
        Cursor.lockState = CursorLockMode.None;
    }

    static GameObject FindSceneWin()
    {
        foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.gameObject.name == "Win" && c.gameObject.scene.IsValid()) return c.gameObject;
        return null;
    }

    void OnGUI()
    {
        if (Time.time >= hintUntil || gameWon) return;
        // Csak egy alma rajzolja ki, ne annyiszor, ahány alma van
        if (!IsHintOwner()) return;

        string text = HintFallback;
        if (LocalizationManager.instance != null && LocalizationManager.instance.TryGetText(HintKey, out string t)) text = t;

        // A stílust egyszer hozza létre (a GUI.skin csak OnGUI-ban érvényes), csak a betűméretet frissíti
        if (hintStyle == null)
        {
            hintStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            hintStyle.normal.textColor = Color.white;
        }
        hintStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.045f);
        GUIStyle style = hintStyle;
        Rect r = new Rect(0, Screen.height * 0.12f, Screen.width, Screen.height * 0.1f);
        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        GUI.color = Color.white;
        GUI.Label(r, text, style);
    }

    static GUIStyle hintStyle;
    static FruitOfKnowledge hintOwner;
    bool IsHintOwner()
    {
        if (hintOwner == null || !hintOwner.isActiveAndEnabled) hintOwner = this;
        return hintOwner == this;
    }
}
