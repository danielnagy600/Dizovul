using UnityEngine;

// Gazor viselkedése: alszik (Sleep), amíg Dizovul a közelébe nem ér (vagy meg nem üti),
// utána felé fut / sétál. Közepes távolságból ráugrik (JumpAttack), közelről üt (Punch1/Punch2 váltakozva).
// Ha Dizovul túl messzire kerül, Gazor megáll (Idle), és újra üldözi, ha meglátja.
[RequireComponent(typeof(Animator))]
public class GazorAI : MonoBehaviour
{
    [Header("Alvás / észlelés")]
    public bool startAsleep = true;
    public float wakeRange = 7f;            // alvás közben ennyire kell megközelíteni
    public float sightRange = 14f;          // ébren ennyiről veszi észre
    [Range(0, 360)] public float fieldOfView = 160f;
    public bool requireLineOfSight = true;  // fal mögül ne lássa
    public LayerMask obstacleMask = ~0;
    public float loseInterestRange = 25f;   // ennél messzebb feladja az üldözést

    [Header("Mozgás")]
    public float walkSpeed = 1.8f;
    public float runSpeed = 4f;
    public float runDistance = 6f;          // ennél messzebbről fut, közelebbről sétál
    public float turnSpeed = 6f;
    public bool snapToGround = true;        // egyenetlen talajon a felszínhez igazodik

    [Header("Ütés")]
    public float attackRange = 1.8f;
    public float attackCooldown = 1.6f;
    [Range(0f, 1f)] public float punchHitPoint = 0.45f; // a klip ennyiedénél sebez
    public int damage = 1;

    [Header("Ugró támadás")]
    public bool useJumpAttack = true;
    public float jumpMinRange = 3f;
    public float jumpMaxRange = 5.5f;
    public float jumpCooldown = 7f;
    public float lungeSpeed = 4.5f;          // ugrás közben ilyen gyorsan halad előre
    [Range(0f, 1f)] public float jumpHitPoint = 0.55f;

    Animator animator;
    Transform player;
    DizovulMovement playerLife;
    bool sleeping;
    bool chasing;
    float nextAttackTime;
    float nextJumpTime;
    bool hitPending;
    bool attackEntered;     // a kiváltott támadás állapota már elindult az Animatorban
    float pendingSince;
    const float PendingTimeout = 1.5f; // ha addig sem indul el a támadás, ne ragadjon be a függő sebzés
    int attackIndex;

    static readonly int MoveParam = Animator.StringToHash("Move");          // 0 áll, 1 sétál, 2 fut
    static readonly int SleepParam = Animator.StringToHash("isSleeping");
    static readonly int AttackTrig = Animator.StringToHash("Attack");
    static readonly int AttackIdx = Animator.StringToHash("AttackIndex");   // 0 Punch1, 1 Punch2, 2 JumpAttack
    static readonly int JumpState = Animator.StringToHash("JumpAttack");

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false; // a szkript mozgatja, ne a Mixamo klip

        // A modell gyerek objektumán is van egy (avatar nélküli) Animator: az csak zavarna
        foreach (Animator a in GetComponentsInChildren<Animator>())
            if (a != animator) a.enabled = false;

        if (GetComponent<GazorHealth>() == null) gameObject.AddComponent<GazorHealth>();
    }

    void Start()
    {
        damage = DifficultySettings.GazorDamagePerHit; // Könnyű: 1, Közepes: 1, Nehéz: 2
        nextJumpTime = Time.time + 2f;
        sleeping = startAsleep;
        animator.SetBool(SleepParam, sleeping);
        if (sleeping) animator.Play("Sleep", 0, Random.value); // ne egyszerre lélegezzen az összes Gazor
        else animator.Play("Idle", 0, 0f);

        playerLife = FindAnyObjectByType<DizovulMovement>();
        if (playerLife != null) player = playerLife.transform;
        else Debug.LogWarning("GazorAI: nem található DizovulMovement a jelenetben.");
    }

    // Felébred és üldözni kezd (pl. ha megütik)
    public void WakeUp()
    {
        if (!enabled) return;
        sleeping = false;
        chasing = true;
        animator.SetBool(SleepParam, false);
    }

    void Update()
    {
        if (player == null) return;
        if (playerLife != null && playerLife.IsDead)
        {
            animator.SetInteger(MoveParam, 0);
            hitPending = false;
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (sleeping)
        {
            if (dist <= wakeRange) WakeUp();
            else return;
        }

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        bool inAttack = state.IsTag("Attack");
        bool attacking = inAttack || animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsTag("Attack");
        bool waking = state.IsName("Sleep"); // még feláll, ne csússzon közben

        // Sebzés a klip megfelelő pillanatában
        if (hitPending && inAttack && !animator.IsInTransition(0))
        {
            bool jump = state.shortNameHash == JumpState;
            if (state.normalizedTime >= (jump ? jumpHitPoint : punchHitPoint))
            {
                hitPending = false;
                if (dist <= attackRange * 1.4f && playerLife != null)
                    playerLife.LifeHandler = -damage; // a LifeHandler hozzáadja az értéket az élethez
            }
        }
        // A SetTrigger utáni frame-ben az Animator még nem feltétlenül lépett át: addig ne töröljük a függő sebzést
        if (hitPending && attacking) attackEntered = true;
        if (hitPending && !attacking && !animator.IsInTransition(0) &&
            (attackEntered || Time.time - pendingSince > PendingTimeout))
            hitPending = false;

        if (!chasing && CanSeePlayer(toPlayer, dist)) chasing = true;
        if (chasing && dist > loseInterestRange) chasing = false;

        if (!chasing || waking)
        {
            animator.SetInteger(MoveParam, 0);
            return;
        }

        if (dist > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        // Ugró támadás közben előre halad, amíg el nem éri Dizovult
        if (inAttack && state.shortNameHash == JumpState && state.normalizedTime < jumpHitPoint && dist > attackRange * 0.7f)
            Move(toPlayer.normalized * lungeSpeed * Time.deltaTime);

        if (attacking)
        {
            animator.SetInteger(MoveParam, 0);
            return;
        }

        if (useJumpAttack && dist >= jumpMinRange && dist <= jumpMaxRange && Time.time >= nextJumpTime)
        {
            StartAttack(2);
            nextJumpTime = Time.time + jumpCooldown;
            return;
        }

        if (dist > attackRange)
        {
            bool run = dist > runDistance;
            animator.SetInteger(MoveParam, run ? 2 : 1);
            Move(toPlayer.normalized * (run ? runSpeed : walkSpeed) * Time.deltaTime);
        }
        else
        {
            animator.SetInteger(MoveParam, 0);
            if (Time.time >= nextAttackTime)
            {
                StartAttack(attackIndex);
                attackIndex = 1 - attackIndex;
            }
        }
    }

    void StartAttack(int index)
    {
        animator.SetInteger(MoveParam, 0);
        animator.SetInteger(AttackIdx, index);
        animator.SetTrigger(AttackTrig);
        nextAttackTime = Time.time + attackCooldown;
        hitPending = true;
        attackEntered = false;
        pendingSince = Time.time;
    }

    void Move(Vector3 delta)
    {
        Vector3 pos = transform.position + delta;
        if (snapToGround) pos.y = GroundHeight(pos, transform.position.y);
        transform.position = pos;
    }

    // A legközelebbi talaj magassága (Dizovult és saját magát kihagyva)
    float GroundHeight(Vector3 pos, float fallback)
    {
        const float up = 1.5f;
        RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * up, Vector3.down, up + 3f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        float y = fallback;
        foreach (RaycastHit h in hits)
        {
            if (h.transform.IsChildOf(transform)) continue;
            if (player != null && h.transform.IsChildOf(player)) continue;
            if (h.distance < best) { best = h.distance; y = h.point.y; }
        }
        return y;
    }

    bool CanSeePlayer(Vector3 toPlayer, float dist)
    {
        if (dist > sightRange) return false;
        if (Vector3.Angle(transform.forward, toPlayer) > fieldOfView * 0.5f) return false;
        if (!requireLineOfSight) return true;

        Vector3 eye = transform.position + Vector3.up * 1.8f;
        Vector3 target = player.position + Vector3.up * 1.0f;
        if (Physics.Linecast(eye, target, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
            return hit.transform == player || hit.transform.IsChildOf(player) || hit.transform.IsChildOf(transform);
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(transform.position, wakeRange);
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = new Color(1f, 0.5f, 0f); Gizmos.DrawWireSphere(transform.position, jumpMaxRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
