using UnityEngine;

// Zorwi élete: Dizovul ütései sebzik, HitsToDie ütés után meghal.
// A ZorwiAI automatikusan hozzáadja, ha nincs rajta.
public class ZorwiHealth : EnemyHealth
{
    protected override int HitsFromDifficulty => DifficultySettings.ZorwiHitsToDie; // Könnyű: 2, Közepes: 3, Nehéz: 4

    protected override void DisableAI()
    {
        ZorwiAI ai = GetComponent<ZorwiAI>();
        if (ai != null) ai.enabled = false;
        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetBool("isWalking", false);
    }
}
