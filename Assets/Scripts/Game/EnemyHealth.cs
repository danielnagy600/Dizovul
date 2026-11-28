using System.Collections.Generic;
using UnityEngine;

// Közös ellenség-élet (Zorwi, Gazor): Dizovul ütései sebzik, HitsToDie ütés után meghal.
// A DizovulMovement az All listán keresi a közeli ellenfeleket.
public abstract class EnemyHealth : MonoBehaviour
{
    public static readonly List<EnemyHealth> All = new List<EnemyHealth>();

    public int HitsToDie = 3;
    public float DestroyAfter = 6f;      // halál után ennyivel eltűnik (0 = marad)

    private int hitsTaken;
    private bool isDead;
    public bool IsDead => isDead;
    public int HitsTaken => hitsTaken;

    // A nehézségi szinthez tartozó ütésszám
    protected abstract int HitsFromDifficulty { get; }

    protected virtual void Start() { HitsToDie = HitsFromDifficulty; }

    void OnEnable()  { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void TakeHit(int damage)
    {
        if (isDead) return;
        hitsTaken += Mathf.Max(1, damage);
        OnHit();
        if (hitsTaken >= HitsToDie) Die();
    }

    protected virtual void OnHit() { }

    // Halálkor a mesterséges intelligencia leáll
    protected abstract void DisableAI();

    private void Die()
    {
        isDead = true;
        All.Remove(this);
        DisableAI();

        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.CrossFadeInFixedTime("Dying", 0.15f);

        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;

        if (DestroyAfter > 0f) Destroy(gameObject, DestroyAfter);
    }
}
