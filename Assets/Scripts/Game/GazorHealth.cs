using UnityEngine;

// Gazor élete: Dizovul ütései sebzik, HitsToDie ütés után meghal.
// A GazorAI automatikusan hozzáadja, ha nincs rajta. Ha alvás közben megütik, felébred.
public class GazorHealth : EnemyHealth
{
    protected override int HitsFromDifficulty => DifficultySettings.GazorHitsToDie; // Könnyű: 3, Közepes: 4, Nehéz: 5

    protected override void OnHit()
    {
        GazorAI ai = GetComponent<GazorAI>();
        if (ai != null) ai.WakeUp();
    }

    protected override void DisableAI()
    {
        GazorAI ai = GetComponent<GazorAI>();
        if (ai != null) ai.enabled = false;
        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetInteger("Move", 0);
    }
}
