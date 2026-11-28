using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lándzsacsapda (a jelenet "FirstSpears" objektumára kerül, Tools > Dizovul > Lándzsacsapda beállítása).
// A gyerek lándzsák időközönként kirepülnek a falból, átrepülnek a szemközti falig, ott eltűnnek,
// majd újra megjelennek a kiinduló helyükön (újratöltődnek). Ha Dizovulhoz érnek, sebeznek
// (a sebzés a nehézségtől függ: DifficultySettings.SpearTrapDamage).
// A repülés iránya a lándzsa saját felfelé (Y) tengelye, ahogy a Spear Ejector modellben a hegye mutat;
// a megtett út a szemközti falig mért távolság (sugárvetéssel számolva a játék indulásakor).
public class SpearTrap : MonoBehaviour
{
    [Header("Időzítés")]
    public float startDelay = 1.5f;       // a jelenet indulása után ennyi idő múlva lő először
    public float interval = 3f;           // két kilövés között (újratöltés után) ennyi ideig vár
    public float stagger = 0.25f;         // a lándzsák ennyivel egymás után indulnak (0 = egyszerre)
    public float stickTime = 0.4f;        // a szemközti falba csapódva ennyi ideig látszik még

    [Header("Repülés")]
    public float speed = 14f;
    public bool invertDirection = false;  // ha fordítva repülnének, kapcsold be
    public float maxTravel = 40f;         // ha nem talál falat, legfeljebb ennyit repül
    public float activationRange = 0f;    // csak ekkora távolságon belül lő Dizovulhoz (0 = mindig)

    [Header("Sebzés")]
    public float hitRadius = 0.45f;       // a lándzsa és Dizovul teste közti távolság, amelynél talál
    public float hitCooldown = 1f;        // egy találat után ennyi ideig nem sebez újra

    class Spear
    {
        public Transform t;
        public Renderer[] renderers;
        public Vector3 startPos;
        public Vector3 dir;
        public float tipOffset;   // a forgáspont és a hegy távolsága a repülés irányában
        public float tailOffset;  // a forgáspont és a vége (negatív, ha mögötte van)
        public float travel;
    }

    readonly List<Spear> spears = new List<Spear>();
    DizovulMovement player;
    int damage;
    float nextHitTime;

    void Start()
    {
        damage = DifficultySettings.SpearTrapDamage; // Könnyű: 1, Közepes: 1, Nehéz: 2
        player = FindAnyObjectByType<DizovulMovement>();
        if (player == null) Debug.LogWarning("SpearTrap: nem található DizovulMovement a jelenetben.");

        // A csomag saját animációja (kiszúrás/visszahúzás) felülírná a mozgatást.
        foreach (Animator a in GetComponentsInChildren<Animator>(true)) a.enabled = false;

        CollectSpears();
        if (spears.Count == 0) { Debug.LogWarning("SpearTrap: nincs lándzsa a(z) " + name + " alatt."); enabled = false; return; }

        // A lándzsák saját ütközői ne lökjék el a játékost; a találatot távolság alapján számoljuk.
        foreach (Spear s in spears)
            foreach (Collider c in s.t.GetComponentsInChildren<Collider>(true)) c.enabled = false;

        foreach (Spear s in spears) MeasureTravel(s);

        StartCoroutine(Run());
    }

    void CollectSpears()
    {
        var found = new List<Transform>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            string n = r.name.ToLowerInvariant();
            if (n.Contains("spear") && !n.Contains("hole")) found.Add(r.transform);
        }
        if (found.Count == 0) // más modell: minden megjeleníthető gyerek lándzsa
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
                if (r.transform != transform) found.Add(r.transform);

        foreach (Transform t in found)
        {
            var s = new Spear
            {
                t = t,
                renderers = t.GetComponentsInChildren<Renderer>(true),
                startPos = t.position,
                dir = (invertDirection ? -t.up : t.up).normalized,
            };

            // A hegy és a vég helye a renderer befoglaló dobozának sarkaiból.
            float min = float.MaxValue, max = float.MinValue;
            foreach (Renderer r in s.renderers)
            {
                Bounds b = r.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = b.center + Vector3.Scale(b.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    float p = Vector3.Dot(corner - s.startPos, s.dir);
                    min = Mathf.Min(min, p);
                    max = Mathf.Max(max, p);
                }
            }
            s.tipOffset = max;
            s.tailOffset = min;
            spears.Add(s);
        }
    }

    void MeasureTravel(Spear s)
    {
        Vector3 tip = s.startPos + s.dir * s.tipOffset;
        const float skin = 0.3f; // a saját fal felületét átugorja
        Vector3 from = tip + s.dir * skin;
        s.travel = maxTravel;

        RaycastHit[] hits = Physics.RaycastAll(from, s.dir, maxTravel, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        foreach (RaycastHit h in hits)
        {
            if (h.transform.IsChildOf(transform)) continue;                       // a csapda saját része
            if (player != null && h.transform.IsChildOf(player.transform)) continue; // Dizovul ne állítsa meg
            if (h.collider.GetComponentInParent<EnemyHealth>() != null) continue;  // ellenség sem
            if (h.distance < best) best = h.distance;
        }
        if (best < float.MaxValue) s.travel = best + skin;
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(startDelay);
        while (true)
        {
            while (!PlayerInRange()) yield return new WaitForSeconds(0.25f);

            int running = 0;
            for (int i = 0; i < spears.Count; i++)
            {
                running++;
                StartCoroutine(Fly(spears[i], i * stagger, () => running--));
            }
            while (running > 0) yield return null;

            yield return new WaitForSeconds(interval);
        }
    }

    IEnumerator Fly(Spear s, float delay, System.Action done)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        // Újratöltés: a lándzsa megjelenik a kiinduló helyén.
        s.t.position = s.startPos;
        SetVisible(s, true);

        float moved = 0f;
        while (moved < s.travel)
        {
            moved = Mathf.Min(s.travel, moved + speed * Time.deltaTime);
            s.t.position = s.startPos + s.dir * moved;
            CheckHit(s);
            yield return null;
        }

        yield return new WaitForSeconds(stickTime);
        SetVisible(s, false);
        s.t.position = s.startPos;
        done();
    }

    void CheckHit(Spear s)
    {
        if (player == null || player.IsDead || player.HasWon || Time.time < nextHitTime) return;

        Vector3 pos = s.t.position;
        Vector3 tail = pos + s.dir * s.tailOffset;
        Vector3 tip = pos + s.dir * s.tipOffset;
        Vector3 feet = player.transform.position + Vector3.up * 0.2f;
        Vector3 head = player.transform.position + Vector3.up * 1.7f;

        if (SegmentDistanceSqr(tail, tip, feet, head) <= hitRadius * hitRadius)
        {
            nextHitTime = Time.time + hitCooldown;
            player.LifeHandler = -damage;
        }
    }

    bool PlayerInRange()
    {
        if (activationRange <= 0f || player == null) return true;
        return (player.transform.position - transform.position).sqrMagnitude <= activationRange * activationRange;
    }

    static void SetVisible(Spear s, bool visible)
    {
        foreach (Renderer r in s.renderers) r.enabled = visible;
    }

    // Két szakasz legkisebb távolságának négyzete (a lándzsa tengelye és Dizovul függőleges teste).
    static float SegmentDistanceSqr(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
    {
        Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2;
        float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r);
        float s, t;
        if (a <= 1e-6f && e <= 1e-6f) return r.sqrMagnitude;
        if (a <= 1e-6f) { s = 0f; t = Mathf.Clamp01(f / e); }
        else
        {
            float c = Vector3.Dot(d1, r);
            if (e <= 1e-6f) { t = 0f; s = Mathf.Clamp01(-c / a); }
            else
            {
                float b = Vector3.Dot(d1, d2), denom = a * e - b * b;
                s = denom > 1e-6f ? Mathf.Clamp01((b * f - c * e) / denom) : 0f;
                t = (b * s + f) / e;
                if (t < 0f) { t = 0f; s = Mathf.Clamp01(-c / a); }
                else if (t > 1f) { t = 1f; s = Mathf.Clamp01((b - c) / a); }
            }
        }
        return ((p1 + d1 * s) - (p2 + d2 * t)).sqrMagnitude;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            string n = r.name.ToLowerInvariant();
            if (!n.Contains("spear") || n.Contains("hole")) continue;
            Vector3 d = invertDirection ? -r.transform.up : r.transform.up;
            Gizmos.DrawRay(r.bounds.center, d * 3f);
        }
    }
}
