using UnityEngine;
using UnityEngine.UI;

// Piros életcsík az ellenség feje fölött (Zorwi, Gazor, Muccer).
// Az EnemyHealth magától hozzáadja; futás közben építi fel egy kis világtérbeli Canvasból,
// ezért a jelenetben és a prefabokban nem kell semmit beállítani.
// Mindig a kamera felé fordul, a találatokkal fogy, halálkor eltűnik.
[RequireComponent(typeof(EnemyHealth))]
public class EnemyHealthBar : MonoBehaviour
{
    public float Width = 1.0f;                // méterben
    public float Height = 0.12f;              // méterben
    public float HeadOffset = 0.35f;          // ennyivel a fej fölött
    public float VisibleDistance = 30f;       // ennél messzebbről nem látszik
    public Color FillColor = new Color(0.85f, 0.08f, 0.05f, 1f);
    public Color BackColor = new Color(0.05f, 0.02f, 0.02f, 0.85f);
    public float SmoothSpeed = 6f;            // milyen gyorsan fogy a csík

    private EnemyHealth health;
    private Transform cam;
    private Transform barRoot;
    private RectTransform fill;
    private float shown = 1f;
    private float topY;                       // a fej magassága a gyökérhez képest

    void Start()
    {
        health = GetComponent<EnemyHealth>();
        topY = FindTopHeight();
        Build();
    }

    // A fej magassága: a kapszula teteje (az EnemyHealth teszi fel), különben 2 m
    float FindTopHeight()
    {
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule != null) return capsule.center.y + capsule.height * 0.5f;
        return 2f;
    }

    void Build()
    {
        // Fontos: RectTransformmal kell létrehozni. Ha sima GameObjectre tesszük a Canvast, a Unity
        // lecseréli a Transformot RectTransformra, és a korábban eltárolt Transform-hivatkozás
        // érvénytelenné (null) válik. Ettől nem frissült eddig a csík.
        GameObject root = new GameObject("HealthBar", typeof(RectTransform), typeof(Canvas));
        RectTransform rt = root.GetComponent<RectTransform>();
        barRoot = rt;
        barRoot.SetParent(transform, false);
        barRoot.localPosition = new Vector3(0f, topY + HeadOffset / Mathf.Max(0.01f, transform.lossyScale.y), 0f);

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10;

        // 100 x 12 egységes vászon, méterre skálázva (a szülő méretezését kiegyenlítve)
        rt.sizeDelta = new Vector2(100f, 100f * Height / Width);
        Vector3 parentScale = transform.lossyScale;
        float s = Width / 100f;
        rt.localScale = new Vector3(s / parentScale.x, s / parentScale.y, s / parentScale.z);

        Image back = CreateImage("Back", rt, BackColor);
        Stretch(back.rectTransform, 0f);

        Image fillImage = CreateImage("Fill", back.rectTransform, FillColor);
        fill = fillImage.rectTransform;
        Stretch(fill, 1.5f); // vékony keret marad körülötte
    }

    static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static void Stretch(RectTransform r, float inset)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.pivot = new Vector2(0f, 0.5f);
        r.offsetMin = new Vector2(inset, inset);
        r.offsetMax = new Vector2(-inset, -inset);
    }

    void LateUpdate()
    {
        if (barRoot == null) return;

        if (health == null || health.IsDead)
        {
            barRoot.gameObject.SetActive(false);
            enabled = false;
            return;
        }

        if (cam == null)
        {
            Camera main = Camera.main;
            if (main == null) return;
            cam = main.transform;
        }

        bool visible = (cam.position - barRoot.position).sqrMagnitude <= VisibleDistance * VisibleDistance;
        if (barRoot.gameObject.activeSelf != visible) barRoot.gameObject.SetActive(visible);
        if (!visible) return;

        // a kamera felé fordul (a csík mindig vízszintes marad a képen)
        barRoot.rotation = Quaternion.LookRotation(barRoot.position - cam.position, cam.up);

        float target = health.HitsToDie > 0
            ? Mathf.Clamp01(1f - (float)health.HitsTaken / health.HitsToDie)
            : 1f;
        shown = Mathf.MoveTowards(shown, target, SmoothSpeed * Time.deltaTime);
        fill.anchorMax = new Vector2(shown, 1f);
    }
}
