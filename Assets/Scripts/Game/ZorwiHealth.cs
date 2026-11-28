using System.Collections.Generic;
using UnityEngine;

// Zorwi élete: Dizovul ütései sebzik, HitsToDie ütés után meghal.
// A ZorwiAI automatikusan hozzáadja, ha nincs rajta.
public class ZorwiHealth : MonoBehaviour
{
    public static readonly List<ZorwiHealth> All = new List<ZorwiHealth>();

    public int HitsToDie = 3;
    public float DestroyAfter = 6f;      // halál után ennyivel eltűnik (0 = marad)

    private int hitsTaken;
    private bool isDead;
    public bool IsDead => isDead;

    void Start() { HitsToDie = DifficultySettings.ZorwiHitsToDie; } // Könnyű: 2, Közepes: 3, Nehéz: 4

    void OnEnable()  { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void TakeHit(int damage)
    {
        if (isDead) return;
        hitsTaken += Mathf.Max(1, damage);
        if (hitsTaken >= HitsToDie) Die();
    }

    private void Die()
    {
        isDead = true;
        All.Remove(this);

        ZorwiAI ai = GetComponent<ZorwiAI>();
        if (ai != null) ai.enabled = false;

        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("isWalking", false);
            animator.CrossFadeInFixedTime("Dying", 0.15f);
        }

        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;

        if (DestroyAfter > 0f) Destroy(gameObject, DestroyAfter);
    }
}
