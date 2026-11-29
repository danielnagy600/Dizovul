using UnityEngine;

// Zorwi viselkedése: áll (Idle), amíg meg nem látja Dizovult,
// utána felé sétál, és ha elég közel ér, támad (Attack1/Attack2 váltakozva) és sebez.
[RequireComponent(typeof(Animator))]
public class ZorwiAI : MonoBehaviour
{
    [Header("Észlelés")]
    public float sightRange = 12f;          // ennyiről veszi észre
    [Range(0, 360)] public float fieldOfView = 140f;
    public bool requireLineOfSight = true;  // fal mögül ne lássa
    public LayerMask obstacleMask = ~0;
    public float loseInterestRange = 20f;   // ennél messzebb feladja az üldözést

    [Header("Mozgás")]
    public float walkSpeed = 1.6f;
    public float turnSpeed = 6f;

    [Header("Támadás")]
    public float attackRange = 1.6f;
    public float attackCooldown = 1.8f;     // két támadás között (kb. a klip hossza)
    public float hitDelay = 0.6f;           // a támadás indítása után ennyivel sebez
    public int damage = 1;

    Animator animator;
    Transform player;
    DizovulMovement playerLife;
    bool chasing;
    float nextAttackTime;
    float pendingHitTime = -1f;
    int attackIndex;

    static readonly int IsWalking = Animator.StringToHash("isWalking");
    static readonly int AttackTrig = Animator.StringToHash("Attack");
    static readonly int AttackIdx = Animator.StringToHash("AttackIndex");

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false; // a szkript mozgatja, ne a Mixamo klip
        if (GetComponent<ZorwiHealth>() == null) gameObject.AddComponent<ZorwiHealth>(); // Dizovul 3 ütéssel megölheti
    }

    void Start()
    {
        damage = DifficultySettings.ZorwiDamagePerHit; // Könnyű: 1, Közepes: 1, Nehéz: 2
        playerLife = FindAnyObjectByType<DizovulMovement>();
        if (playerLife != null) player = playerLife.transform;
        else Debug.LogWarning("ZorwiAI: nem található DizovulMovement a jelenetben.");
    }

    void Update()
    {
        if (player == null) return;
        if (playerLife != null && playerLife.IsDead)
        {
            animator.SetBool(IsWalking, false);
            pendingHitTime = -1f;
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (!chasing && CanSeePlayer(toPlayer, dist)) chasing = true;
        if (chasing && dist > loseInterestRange) chasing = false;

        bool attacking = animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") || animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsTag("Attack");

        if (pendingHitTime > 0f && Time.time >= pendingHitTime)
        {
            pendingHitTime = -1f;
            if (dist <= attackRange * 1.3f && playerLife != null)
                playerLife.LifeHandler = -damage; // a LifeHandler hozzáadja az értéket az élethez
        }

        if (!chasing)
        {
            animator.SetBool(IsWalking, false);
            return;
        }

        if (dist > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        if (dist > attackRange)
        {
            animator.SetBool(IsWalking, !attacking);
            if (!attacking)
                transform.position += toPlayer.normalized * walkSpeed * Time.deltaTime;
        }
        else
        {
            animator.SetBool(IsWalking, false);
            if (!attacking && Time.time >= nextAttackTime)
            {
                animator.SetInteger(AttackIdx, attackIndex);
                animator.SetTrigger(AttackTrig);
                attackIndex = 1 - attackIndex;
                nextAttackTime = Time.time + attackCooldown;
                pendingHitTime = Time.time + hitDelay;
            }
        }
    }

    bool CanSeePlayer(Vector3 toPlayer, float dist)
    {
        if (dist > sightRange) return false;
        if (Vector3.Angle(transform.forward, toPlayer) > fieldOfView * 0.5f) return false;
        if (!requireLineOfSight) return true;

        Vector3 eye = transform.position + Vector3.up * 1.6f;
        Vector3 target = player.position + Vector3.up * 1.0f;
        if (Physics.Linecast(eye, target, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
            return hit.transform == player || hit.transform.IsChildOf(player) || hit.transform.IsChildOf(transform);
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
