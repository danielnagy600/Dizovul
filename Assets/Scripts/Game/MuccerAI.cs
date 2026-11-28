using UnityEngine;

// Muccer, a főellenség viselkedése:
// - áll (Idle), amíg meg nem látja Dizovult; ekkor felordít (Roar), és üldözni kezdi (sétál / fut),
// - közelről a Punch1 és Punch2 ütést váltogatja, közepes távolságból varázslövedéket lő (Magic),
// - ha megütik, időnként megtántorodik (Damage), de nem lehet folyamatosan sakkban tartani,
// - fél életnél újra felordít, és feldühödik: gyorsabb lesz és sűrűbben támad.
[RequireComponent(typeof(Animator))]
public class MuccerAI : MonoBehaviour
{
    [Header("Észlelés")]
    public float sightRange = 16f;
    [Range(0, 360)] public float fieldOfView = 160f;
    public bool requireLineOfSight = true;
    public LayerMask obstacleMask = ~0;
    public float loseInterestRange = 35f;

    [Header("Mozgás")]
    public float walkSpeed = 2.2f;
    public float runSpeed = 5f;
    public float runDistance = 8f;          // ennél messzebbről fut
    public float turnSpeed = 5f;
    public bool snapToGround = true;

    [Header("Ütés")]
    public float attackRange = 2.8f;         // Muccer nagy, messzebbre ér el
    public float attackCooldown = 1.8f;
    [Range(0f, 1f)] public float punchHitPoint = 0.45f;
    public int punchDamage = 1;

    [Header("Varázslat")]
    public bool useMagic = true;
    public float magicMinRange = 5f;
    public float magicMaxRange = 13f;
    public float magicCooldown = 6f;
    [Range(0f, 1f)] public float magicCastPoint = 0.5f; // a klip ennyiedénél indul a lövedék
    public float boltSpeed = 9f;
    public int magicDamage = 1;
    public Color boltColor = new Color(0.6f, 0.2f, 1f);

    [Header("Sérülés / düh")]
    public float staggerCooldown = 5f;       // legfeljebb ennyi időnként tántorodik meg
    [Range(0f, 1f)] public float enrageAt = 0.5f; // ennyi elvesztett életnél feldühödik
    public float enrageSpeedMultiplier = 1.3f;
    public float enrageCooldownMultiplier = 0.7f;

    Animator animator;
    MuccerHealth health;
    Transform player;
    DizovulMovement playerLife;
    bool awake;
    bool chasing;
    bool enraged;
    float nextAttackTime;
    float nextMagicTime;
    float nextStaggerTime;
    bool actionPending;      // a futó támadás még nem sebzett / nem lőtt
    bool attackEntered;      // a kiváltott támadás állapota már elindult az Animatorban
    float pendingSince;
    const float PendingTimeout = 1.5f; // ha addig sem indul el a támadás, ne ragadjon be a függő akció
    int attackIndex;

    static readonly int MoveParam = Animator.StringToHash("Move");          // 0 áll, 1 sétál, 2 fut
    static readonly int AttackTrig = Animator.StringToHash("Attack");
    static readonly int AttackIdx = Animator.StringToHash("AttackIndex");   // 0 Punch1, 1 Punch2, 2 Magic
    static readonly int RoarTrig = Animator.StringToHash("Roar");
    static readonly int HurtTrig = Animator.StringToHash("Hurt");
    static readonly int MagicState = Animator.StringToHash("Magic");

    float SpeedMul => enraged ? enrageSpeedMultiplier : 1f;
    float CooldownMul => enraged ? enrageCooldownMultiplier : 1f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false; // a szkript mozgatja, ne a Mixamo klip
        health = GetComponent<MuccerHealth>();
        if (health == null) health = gameObject.AddComponent<MuccerHealth>();
    }

    void Start()
    {
        punchDamage = DifficultySettings.MuccerPunchDamage; // Könnyű: 1, Közepes: 2, Nehéz: 2
        magicDamage = DifficultySettings.MuccerMagicDamage; // Könnyű: 1, Közepes: 1, Nehéz: 2
        animator.Play("Idle", 0, 0f);

        playerLife = FindAnyObjectByType<DizovulMovement>();
        if (playerLife != null) player = playerLife.transform;
        else Debug.LogWarning("MuccerAI: nem található DizovulMovement a jelenetben.");
    }

    // A MuccerHealth hívja, ha Dizovul eltalálta
    public void OnDamaged()
    {
        if (!enabled || health.HitsTaken >= health.HitsToDie) return;

        if (!awake) { Notice(); return; }

        if (!enraged && health.HitsTaken >= Mathf.CeilToInt(health.HitsToDie * enrageAt))
        {
            enraged = true;
            Trigger(RoarTrig);
            return;
        }

        if (Time.time >= nextStaggerTime && !IsBusy())
        {
            nextStaggerTime = Time.time + staggerCooldown;
            Trigger(HurtTrig);
        }
    }

    void Notice()
    {
        awake = true;
        chasing = true;
        nextMagicTime = Time.time + 3f;
        Trigger(RoarTrig);
    }

    void Trigger(int trigger)
    {
        animator.ResetTrigger(AttackTrig);
        animator.ResetTrigger(RoarTrig);
        animator.ResetTrigger(HurtTrig);
        animator.SetInteger(MoveParam, 0);
        actionPending = false;
        animator.SetTrigger(trigger);
    }

    bool IsBusy()
    {
        AnimatorStateInfo s = animator.GetCurrentAnimatorStateInfo(0);
        if (s.IsTag("Attack") || s.IsTag("Busy")) return true;
        if (!animator.IsInTransition(0)) return false;
        AnimatorStateInfo n = animator.GetNextAnimatorStateInfo(0);
        return n.IsTag("Attack") || n.IsTag("Busy");
    }

    void Update()
    {
        if (player == null) return;
        if (playerLife != null && playerLife.IsDead)
        {
            animator.SetInteger(MoveParam, 0);
            actionPending = false;
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (!awake)
        {
            if (CanSeePlayer(toPlayer, dist)) Notice();
            else return;
        }

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        bool inAttack = state.IsTag("Attack") && !animator.IsInTransition(0);
        bool busy = IsBusy();

        // Ütés sebzése / lövedék indítása a klip megfelelő pillanatában
        if (actionPending && inAttack)
        {
            bool magic = state.shortNameHash == MagicState;
            if (state.normalizedTime >= (magic ? magicCastPoint : punchHitPoint))
            {
                actionPending = false;
                if (magic) CastBolt();
                else if (dist <= attackRange * 1.3f && playerLife != null)
                    playerLife.LifeHandler = -punchDamage; // a LifeHandler hozzáadja az értéket az élethez
            }
        }
        // A SetTrigger utáni frame-ben az Animator még nem feltétlenül lépett át: addig ne töröljük a függő akciót
        bool attackReached = state.IsTag("Attack") ||
                             (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).IsTag("Attack"));
        if (actionPending && attackReached) attackEntered = true;
        if (actionPending && !busy && (attackEntered || Time.time - pendingSince > PendingTimeout))
            actionPending = false;

        if (chasing && dist > loseInterestRange) chasing = false;
        if (!chasing && CanSeePlayer(toPlayer, dist)) chasing = true;

        // Mindig Dizovul felé fordul (ordítás és varázslás közben is), kivéve ha megtántorodott
        if (dist > 0.01f && !state.IsName("Damage"))
        {
            Quaternion look = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        if (!chasing || busy)
        {
            animator.SetInteger(MoveParam, 0);
            return;
        }

        if (dist <= attackRange)
        {
            animator.SetInteger(MoveParam, 0);
            if (Time.time >= nextAttackTime)
            {
                StartAttack(attackIndex);
                attackIndex = 1 - attackIndex;
                nextAttackTime = Time.time + attackCooldown * CooldownMul;
            }
            return;
        }

        if (useMagic && dist >= magicMinRange && dist <= magicMaxRange && Time.time >= nextMagicTime && HasLineOfSight())
        {
            StartAttack(2);
            nextMagicTime = Time.time + magicCooldown * CooldownMul;
            return;
        }

        bool run = dist > runDistance;
        animator.SetInteger(MoveParam, run ? 2 : 1);
        Move(toPlayer.normalized * (run ? runSpeed : walkSpeed) * SpeedMul * Time.deltaTime);
    }

    void StartAttack(int index)
    {
        animator.SetInteger(MoveParam, 0);
        animator.SetInteger(AttackIdx, index);
        animator.SetTrigger(AttackTrig);
        actionPending = true;
        attackEntered = false;
        pendingSince = Time.time;
    }

    void CastBolt()
    {
        float h = 1.4f * transform.lossyScale.y;
        Vector3 origin = transform.position + Vector3.up * h + transform.forward * 1.2f;
        Vector3 target = player.position + Vector3.up * 1.0f;
        MuccerMagicBolt.Spawn(origin, target, boltSpeed, magicDamage, boltColor, playerLife);
    }

    void Move(Vector3 delta)
    {
        Vector3 pos = transform.position + delta;
        if (snapToGround) pos.y = GroundHeight(pos, transform.position.y);
        transform.position = pos;
    }

    float GroundHeight(Vector3 pos, float fallback)
    {
        const float up = 1.5f;
        RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * up, Vector3.down, up + 3f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        float y = fallback;
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;
            if (player != null && hit.transform.IsChildOf(player)) continue;
            if (hit.distance < best) { best = hit.distance; y = hit.point.y; }
        }
        return y;
    }

    bool CanSeePlayer(Vector3 toPlayer, float dist)
    {
        if (dist > sightRange) return false;
        if (Vector3.Angle(transform.forward, toPlayer) > fieldOfView * 0.5f) return false;
        return !requireLineOfSight || HasLineOfSight();
    }

    bool HasLineOfSight()
    {
        Vector3 eye = transform.position + Vector3.up * (1.6f * transform.lossyScale.y);
        Vector3 target = player.position + Vector3.up * 1.0f;
        if (Physics.Linecast(eye, target, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
            return hit.transform.IsChildOf(player) || hit.transform.IsChildOf(transform);
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = new Color(0.6f, 0.2f, 1f); Gizmos.DrawWireSphere(transform.position, magicMaxRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
