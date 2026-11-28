using UnityEngine;

// Muccer (főellenség) élete: Dizovul ütései sebzik, HitsToDie ütés után meghal.
// A MuccerAI automatikusan hozzáadja, ha nincs rajta. Találatkor szól az AI-nak (megtántorodás, felébredés, dühödés).
public class MuccerHealth : EnemyHealth
{
    protected override int HitsFromDifficulty => DifficultySettings.MuccerHitsToDie; // Könnyű: 6, Közepes: 8, Nehéz: 10

    // Igaz, ha a jelenetben minden Muccer meghalt (a tudás gyümölcse csak ekkor vehető fel).
    // A MuccerAI-kat keresi (rejtetteket is), hogy egy még nem aktivált főellenség se számítson legyőzöttnek.
    public static bool AllDefeated()
    {
        if (Time.time < cacheUntil) return cachedDefeated;
        cacheUntil = Time.time + 0.5f;
        cachedDefeated = true;
        foreach (MuccerAI ai in FindObjectsByType<MuccerAI>(FindObjectsInactive.Include))
        {
            if (!ai.gameObject.scene.IsValid()) continue; // prefab eszköz, nem jelenetbeli
            MuccerHealth h = ai.GetComponent<MuccerHealth>();
            if (h == null || !h.IsDead) { cachedDefeated = false; break; }
        }
        return cachedDefeated;
    }
    static float cacheUntil = -1f;
    static bool cachedDefeated;

    protected override void Start()
    {
        base.Start();
        DestroyAfter = 0f; // a legyőzött főellenség teste a pályán marad
    }

    protected override void OnHit()
    {
        MuccerAI ai = GetComponent<MuccerAI>();
        if (ai != null && !IsDead) ai.OnDamaged();
    }

    protected override void DisableAI()
    {
        MuccerAI ai = GetComponent<MuccerAI>();
        if (ai != null) ai.enabled = false;
        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetInteger("Move", 0);
    }
}
