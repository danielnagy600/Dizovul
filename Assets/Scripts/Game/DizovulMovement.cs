using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Dizovul irányítása. A mozgás az Invector Third Person Controller (Melee Combat Template)
// mintáját követi: séta/futás/sprint, lágy gyorsulás és fordulás, lejtőkezelés,
// coyote time és ugráspuffer, kardkombó, valamint opcionális célpontrögzítés (lock-on).
// A billentyűk is az Invectoréi: Shift = sprint, CapsLock = séta, Tab = lock-on.
public class DizovulMovement : MonoBehaviour
{
    // Egy kombólépés: melyik Animator állapotot játssza le, mikor talál, mikortól lehet továbbütni.
    [System.Serializable]
    public class ComboStep
    {
        public string State = "Fight1";
        [Range(0f, 1f)] public float HitPoint = 0.4f;   // az animáció ennyi részénél talál
        [Range(0f, 1f)] public float ExitPoint = 0.8f;  // innen jöhet a következő lépés, vagy vége a kombónak
        public int BonusDamage = 0;                     // az AttackDamage-hez adódik
        public float StepForward = 0.6f;                // ütés közben ennyit lép előre (m)

        public ComboStep() { }
        public ComboStep(string state, float hit, float exit, int bonus, float step)
        {
            State = state; HitPoint = hit; ExitPoint = exit; BonusDamage = bonus; StepForward = step;
        }
    }

    private CharacterController controller;
    private Animator animator;

    [Header("Mozgás")]
    public float Speed = 4f;               // futási sebesség (alap)
    public float TurnSpeed = 12f;          // milyen gyorsan fordul a haladási irányba
    public float Acceleration = 20f;       // m/s²: milyen gyorsan éri el a célsebességet
    public float Deceleration = 25f;       // m/s²: milyen gyorsan áll meg, ha elengedjük
    public float InputX;
    public float InputZ;
    public Transform mainCameraTransform;

    [Header("Séta / sprint")]
    public KeyCode WalkToggleKey = KeyCode.CapsLock;
    [Range(0.1f, 1f)] public float WalkSpeedMultiplier = 0.45f;
    public KeyCode SprintKey = KeyCode.LeftShift;
    public float SprintSpeedMultiplier = 1.5f;
    public float SprintAnimationSpeed = 1.25f; // sprint közben ennyivel gyorsabb a futás animáció

    [Header("Ugrás")]
    public float JumpHeight = 1.2f;        // méterben
    public float AirControl = 0.8f;        // levegőben ennyi része marad az irányíthatóságnak
    public float CoyoteTime = 0.15f;       // a perem elhagyása után még ennyi ideig lehet ugrani
    public float JumpBuffer = 0.15f;       // földet érés előtt ennyivel korábban lenyomott ugrás is érvényes
    public float FallGravityMultiplier = 1.6f; // lefelé gyorsabban esik: kevésbé "lebegős" ugrás
    public float LowJumpMultiplier = 1.8f;     // ha hamar elengedi a Space-t, alacsonyabbat ugrik
    private const float Gravity = -9.81f;
    private const float GroundStick = -2f; // a talajhoz nyomja a karaktert (lejtőn ne "lebegjen")

    [Header("Lejtők")]
    public float SteepSlideSpeed = 6f;     // a CharacterController Slope Limitjénél meredekebb lejtőn ilyen gyorsan csúszik le

    [Header("Célpontrögzítés (lock-on)")]
    public bool LockOnEnabled = false;     // alapból kikapcsolva
    public KeyCode LockOnKey = KeyCode.Tab;
    public float LockOnRange = 12f;

    [Header("Támadás (kombó)")]
    public float AttackRange = 1.8f;
    [Range(0, 180)] public float AttackAngle = 70f; // ekkora szögben előtte talál
    public int AttackDamage = 1;
    public float ComboCooldown = 0.35f;    // a kombó vége után ennyi ideig nem lehet újrakezdeni
    public float AttackTurnSpeed = 20f;    // ütés elején ilyen gyorsan fordul a nyomott irányba
    public ComboStep[] LightCombo =
    {
        new ComboStep("Fight1", 0.35f, 0.75f, 0, 0.5f),
        new ComboStep("Attack1", 0.40f, 0.80f, 0, 0.5f),
        new ComboStep("Attack2", 0.45f, 0.85f, 1, 0.8f),
    };
    public ComboStep HeavyAttack = new ComboStep("Fight2", 0.45f, 0.8f, 1, 0.8f);

    public float RestartDelay = 3f;   // halál után ennyi másodperc múlva újraindul a jelenet

    [Header("Halál")]
    public GameObject DiePicture;     // ha üres, a jelenet csapdáinál beállított halálképet használja
    private GameObject shownDiePicture;

    private const string FreeMoveState = "Free Move";

    private Vector3 velocity;          // csak a függőleges összetevő számít
    private Vector3 planarVelocity;    // vízszintes sebesség (lágy gyorsuláshoz)
    private bool isJumping;
    private bool isWalking;
    private bool isSprinting;
    private float lastGroundedTime = -10f;
    private float lastJumpPressedTime = -10f;

    // kombó állapota
    private ComboStep currentStep;
    private int comboIndex = -1;       // -1: nem támad; LightCombo index, vagy int.MaxValue a nehéz ütésnél
    private float stepStartTime;
    private bool stepHitDone;
    private bool stepEntered;
    private bool comboQueued;
    private float nextAttackTime;

    private Vector3 groundNormal = Vector3.up;
    private Vector3 lastGroundNormal = Vector3.up;
    private bool groundHitThisFrame;
    private float defaultStepOffset;
    private float airStuckTime;
    private Vector3 hangNormal;
    private const float LedgeSlideOffSpeed = 2.5f; // ennyivel tolja le a peremről, ha fennakadt (m/s)
    private const float MaxFallSpeed = -30f;       // esési sebesség korlátja
    private Vector3 enemyBelowPush;
    private float enemyBelowTime = -10f;
    private const float EnemyHeadSlideSpeed = 3f;  // ennyivel tolja le az ellenség fejéről (m/s)

    private EnemyHealth lockTarget;
    public EnemyHealth LockTarget => lockTarget;

    private int jumpHash;
    private int speedHash;
    private int inputXHash;
    private int inputZHash;

    private bool isDead;
    public bool IsDead => isDead;
    private bool hasWon;
    public bool HasWon => hasWon;   // megszerezte a tudás gyümölcsét: vége a játéknak
    public bool IsAttacking => comboIndex >= 0;

    [Header("Életcsík")]
    [SerializeField] private Slider lifeSlider; // ha üres, egyszer megkeresi (a "Life" nevű Slidert)

    private int _life;
    public int LifeHandler {
        set
        {
            ChangeLife(value);
        }
    }

    private void ChangeLife(int value)
    {
        if (isDead || hasWon) return;
        _life = Mathf.Clamp(_life + value, 0, 8);
        if (lifeSlider == null) lifeSlider = FindLifeSlider();
        if (lifeSlider != null) lifeSlider.value = _life;
        if (_life <= 0) Die();
    }

    // Az életcsík: elsősorban a "Life"/"Health"/"Elet" nevű Slider, különben az első, amelyik nem hangerő-csúszka
    private static Slider FindLifeSlider()
    {
        Slider[] sliders = FindObjectsByType<Slider>(FindObjectsInactive.Include);
        foreach (Slider s in sliders)
        {
            if (!s.gameObject.scene.IsValid()) continue;
            string n = s.gameObject.name.ToLowerInvariant();
            if (n.Contains("life") || n.Contains("health") || n.Contains("elet") || n.Contains("élet")) return s;
        }
        foreach (Slider s in sliders)
        {
            if (!s.gameObject.scene.IsValid()) continue;
            if (s.GetComponent<SetVolumeSlider>() != null || s.GetComponentInParent<SetVolumeSlider>(true) != null) continue;
            return s;
        }
        return null;
    }

    void Start() {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        mainCameraTransform = GameObject.FindWithTag("MainCamera").transform;
        defaultStepOffset = controller.stepOffset;
        jumpHash = Animator.StringToHash("Jump");
        speedHash = Animator.StringToHash("Speed");
        inputXHash = Animator.StringToHash("InputX");
        inputZHash = Animator.StringToHash("InputZ");
        LifeHandler = DifficultySettings.PlayerStartLife; // Könnyű: 6, Közepes: 4, Nehéz: 3

        // Halál után az utolsó mentési ponttól folytatja (pl. a 2. pálya eleje), nem a pálya elejéről
        if (Checkpoint.HasPosition) Checkpoint.PlaceAt(transform, Checkpoint.Position, Checkpoint.Rotation);
    }

    void Update() {
        if (isDead || hasWon) return;
        if (GamePause.IsPaused) return; // Esc-menü / Beállítások alatt ne vegyen fel bemenetet (pl. kattintásra ütés)

        InputX = Input.GetAxis("Horizontal");
        InputZ = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(WalkToggleKey)) isWalking = !isWalking;
        if (Input.GetButtonDown("Jump")) lastJumpPressedTime = Time.time;

        // --- Talaj és lejtő ---
        // A kapszula alsó íve egy perem sarkán ferde normált ad. Ha ezt hinnénk el, a karakter
        // földet éréskor "meredek lejtőn" állna: csúszna, és nem lehetne irányítani.
        // Ezért a talaj dőlését a karakter közepe alatti sugárral mérjük.
        bool nearGround = ProbeGround(out bool steepBelow, out Vector3 probeNormal);
        bool onGround = (controller.isGrounded || nearGround) && velocity.y <= 0.01f;
        bool onSteepSlope = onGround && steepBelow;
        bool grounded = onGround && !onSteepSlope;
        lastGroundNormal = onGround ? probeNormal : groundNormal;
        if (grounded) lastGroundedTime = Time.time;
        controller.stepOffset = grounded ? defaultStepOffset : 0f; // levegőben ne akadjon fel a peremeken

        if (onGround && velocity.y < 0f)
        {
            velocity.y = GroundStick;
            if (isJumping)
            {
                isJumping = false;
                animator.SetBool(jumpHash, false);
            }
        }

        // --- Mozgásirány a kamera vízszintes iránya szerint ---
        Vector3 camForward = mainCameraTransform.forward;
        Vector3 camRight = mainCameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = InputX * camRight + InputZ * camForward;
        move = Vector3.ClampMagnitude(move, 1f); // átlósan se legyen gyorsabb

        UpdateLockOn();
        UpdateCombo(grounded, move);

        bool attacking = IsAttacking;

        // --- Ugrás: coyote time + ugráspuffer ---
        bool canJump = !isJumping && !attacking && Time.time - lastGroundedTime <= CoyoteTime;
        if (canJump && Time.time - lastJumpPressedTime <= JumpBuffer)
        {
            velocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
            isJumping = true;
            lastJumpPressedTime = -10f;
            lastGroundedTime = -10f; // ne lehessen a levegőben még egyszer
            animator.SetBool(jumpHash, true);
        }

        isSprinting = grounded && !attacking && !isWalking && Input.GetKey(SprintKey) && move.sqrMagnitude > 0.25f;
        float speedMultiplier = isSprinting ? SprintSpeedMultiplier : (isWalking ? WalkSpeedMultiplier : 1f);

        // --- Lágy gyorsulás / lassulás ---
        if (attacking)
        {
            // ütés közben csak egy kicsit lép előre, nem csúszik
            float stepSpeed = currentStep.StepForward / Mathf.Max(0.05f, StepDurationGuess());
            bool stepping = !stepHitDone;
            Vector3 target = stepping ? transform.forward * stepSpeed : Vector3.zero;
            planarVelocity = Vector3.MoveTowards(planarVelocity, target, Deceleration * 2f * Time.deltaTime);
        }
        else
        {
            Vector3 targetVelocity = move * Speed * speedMultiplier;
            float rate = targetVelocity.sqrMagnitude > planarVelocity.sqrMagnitude ? Acceleration : Deceleration;
            if (!grounded) rate *= AirControl;
            planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, rate * Time.deltaTime);
        }

        // --- Forgás: csak függőleges tengely körül, sosem dől el ---
        Vector3 faceDir = Vector3.zero;
        float turnSpeed = TurnSpeed;
        if (attacking)
        {
            // az ütés elején a célpont / nyomott irány felé fordul (Invector-szerűen)
            if (!stepHitDone)
            {
                faceDir = lockTarget != null ? lockTarget.transform.position - transform.position : move;
                turnSpeed = AttackTurnSpeed;
            }
        }
        else if (lockTarget != null) faceDir = lockTarget.transform.position - transform.position;
        else if (move.sqrMagnitude > 0.001f) faceDir = move;
        faceDir.y = 0f;

        if (faceDir.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(faceDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // --- Gravitáció: gyorsabb esés, változtatható ugrásmagasság ---
        float gravity = Gravity;
        if (velocity.y < 0f) gravity *= FallGravityMultiplier;
        else if (isJumping && !Input.GetButton("Jump")) gravity *= LowJumpMultiplier;
        velocity.y += gravity * Time.deltaTime;

        // --- Lejtők ---
        Vector3 horizontal = planarVelocity;
        if (grounded && !isJumping && horizontal.sqrMagnitude > 0.0001f)
        {
            // A lejtő síkjára vetítve lefelé sem "ugrál" a karakter
            float magnitude = horizontal.magnitude;
            horizontal = Vector3.ProjectOnPlane(horizontal, lastGroundNormal).normalized * magnitude;
        }

        if (onSteepSlope)
        {
            // túl meredek: lecsúszik, nem tud felmászni
            Vector3 slideDir = Vector3.ProjectOnPlane(Vector3.down, lastGroundNormal).normalized;
            horizontal += slideDir * SteepSlideSpeed;
        }

        // --- Peremen "fennakadás" ellen ---
        // A CharacterController kapszulája egy perem sarkán vagy meredek felületen fennakadhat:
        // esne, de nem tud lejjebb menni, és a kód sem tekinti talajnak, így a levegőben marad.
        // Ilyenkor lecsúsztatjuk a peremről, és ha ez sem segít, talajnak vesszük, hogy irányítható maradjon.
        if (airStuckTime > 0f && hangNormal.sqrMagnitude > 0f)
        {
            Vector3 away = new Vector3(hangNormal.x, 0f, hangNormal.z);
            if (away.sqrMagnitude < 0.0001f) away = -transform.forward;
            horizontal += away.normalized * LedgeSlideOffSpeed;
        }

        // Ellenség fejére nem lehet felállni: lecsúszik róla
        if (Time.time - enemyBelowTime < 0.1f) horizontal += enemyBelowPush * EnemyHeadSlideSpeed;

        velocity.y = Mathf.Max(velocity.y, MaxFallSpeed);
        groundNormal = Vector3.up; // a Move közbeni ütközések frissítik
        groundHitThisFrame = false;
        float yBefore = transform.position.y;
        CollisionFlags flags = controller.Move((horizontal + Vector3.up * velocity.y) * Time.deltaTime);
        float yMoved = transform.position.y - yBefore;

        if ((flags & CollisionFlags.Above) != 0 && velocity.y > 0f) velocity.y = 0f; // plafonba ütközött

        bool hanging = !onGround && velocity.y < -1f && groundHitThisFrame &&
                       yMoved > velocity.y * Time.deltaTime * 0.25f; // esnie kellene, de alig mozdult lefelé
        if (hanging)
        {
            airStuckTime += Time.deltaTime;
            hangNormal = groundNormal;
            if (airStuckTime > 0.35f)
            {
                // végső mentőöv: álló helyzetnek vesszük (lehet ugrani, mozogni)
                velocity.y = GroundStick;
                lastGroundedTime = Time.time;
                if (isJumping)
                {
                    isJumping = false;
                    animator.SetBool(jumpHash, false);
                }
            }
        }
        else
        {
            airStuckTime = 0f;
            hangNormal = Vector3.zero;
        }

        // --- Animáció ---
        float animSpeed = 0f;
        if (!attacking && Speed > 0f)
            animSpeed = Mathf.Clamp01(new Vector3(planarVelocity.x, 0f, planarVelocity.z).magnitude / Speed);
        animator.SetFloat(speedHash, animSpeed, 0.08f, Time.deltaTime); // 0 = áll, ~0.5 = sétál, 1 = fut
        if (!attacking) animator.speed = isSprinting ? SprintAnimationSpeed : 1f;

        Vector3 localMove = transform.InverseTransformDirection(move);
        animator.SetFloat(inputXHash, localMove.x);
        animator.SetFloat(inputZHash, localMove.z);
    }

    // Talajkeresés a CharacterController alja alatt (a karakter saját collidereit kihagyva).
    // nearGround: közvetlenül alatta (legfeljebb GroundProbeDistance-re) van talaj.
    // steepBelow: a karakter közepe alatt a Slope Limitnél meredekebb felület van.
    // Ha a közepe egy perem fölé lóg ki, az nem számít meredeknek: ott állhat és mozoghat.
    private readonly RaycastHit[] probeHits = new RaycastHit[8];
    private const float GroundProbeDistance = 0.12f;

    private bool ProbeGround(out bool steepBelow, out Vector3 normal)
    {
        steepBelow = false;
        normal = Vector3.up;

        float scale = transform.lossyScale.y;
        float radius = controller.radius * scale * 0.99f; // a kapszula pereme alatti élt is érzékelje
        float halfHeight = Mathf.Max(controller.height * 0.5f * scale, radius);
        Vector3 center = transform.TransformPoint(controller.center);
        float skin = controller.skinWidth;

        // 1. Közel van-e a talaj (gömbbel, hogy a perem szélén is érzékelje)
        bool near = false;
        float sphereDist = halfHeight - radius + skin + GroundProbeDistance;
        int count = Physics.SphereCastNonAlloc(center, radius, Vector3.down, probeHits, sphereDist,
                                               ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            RaycastHit h = probeHits[i];
            if (h.collider == null || h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<EnemyHealth>() != null) continue; // ellenség feje nem talaj
            if (h.distance <= 0f) continue; // már kezdetben átfedő collider: nem talaj
            near = true;
            break;
        }

        // 2. A dőlés a közép alatt
        float rayDist = halfHeight + skin + 0.4f;
        count = Physics.RaycastNonAlloc(center, Vector3.down, probeHits, rayDist, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            RaycastHit h = probeHits[i];
            if (h.collider == null || h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<EnemyHealth>() != null) continue; // ellenség feje nem talaj
            if (h.distance < best)
            {
                best = h.distance;
                normal = h.normal;
            }
        }
        if (best < float.MaxValue)
        {
            steepBelow = Vector3.Angle(normal, Vector3.up) > controller.slopeLimit;
        }
        else
        {
            normal = Vector3.up; // a közepe egy perem fölött van: vízszintesnek vesszük
        }
        return near;
    }

    // Az animációk saját elmozdulása (root motion). Eddig a Unity közvetlenül a Transformot tolta el,
    // a CharacterControlleren kívül: így a karakter belecsúszhatott a talajba/falba, és ugrás után
    // beragadt. Most a CharacterControlleren keresztül mozgatjuk (ütközéssel), és ugrás közben
    // egyáltalán nem: a levegőben a kód irányít, földet éréskor az ugrás-animáció ne tolja tovább.
    void OnAnimatorMove()
    {
        if (animator == null || controller == null || !controller.enabled) return;
        if (isJumping || isDead || hasWon) return;
        if (InJumpState()) return; // a földet érés utáni kiúszás alatt se csússzon
        Vector3 delta = animator.deltaPosition;
        delta.y = 0f;
        if (delta.sqrMagnitude > 0f) controller.Move(delta);
    }

    private static readonly int JumpStateHash = Animator.StringToHash("Jump 0");

    private bool InJumpState()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == JumpStateHash) return true;
        return animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).shortNameHash == JumpStateHash;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // ellenség: nem talaj; ha felülről érintjük, lecsúsztatjuk róla
        if (hit.collider.GetComponentInParent<EnemyHealth>() != null)
        {
            if (hit.normal.y > 0.2f)
            {
                Vector3 away = transform.position - hit.collider.bounds.center;
                away.y = 0f;
                enemyBelowPush = away.sqrMagnitude > 0.0001f ? away.normalized : -transform.forward;
                enemyBelowTime = Time.time;
            }
            return;
        }

        // csak az alattunk lévő felület számít talajnak
        if (hit.moveDirection.y > -0.3f || hit.normal.y <= 0f) return;
        // több érintkezésnél a laposabb felület számít
        if (!groundHitThisFrame || hit.normal.y > groundNormal.y) groundNormal = hit.normal;
        groundHitThisFrame = true;
    }

    // ---------------- Kardkombó ----------------

    private void UpdateCombo(bool grounded, Vector3 move)
    {
        bool lightPressed = Input.GetButtonDown("Fire1");
        bool heavyPressed = Input.GetButtonDown("Fire2");

        if (!IsAttacking)
        {
            if (!grounded || Time.time < nextAttackTime) return;
            if (lightPressed && LightCombo != null && LightCombo.Length > 0) StartStep(0, LightCombo[0]);
            else if (heavyPressed && HeavyAttack != null) StartStep(int.MaxValue, HeavyAttack);
            return;
        }

        float normalized = StepNormalizedTime(out bool entered);

        // Ha az Animator már magától kilépett az állapotból, vége a lépésnek.
        if (!entered && stepEntered)
        {
            EndCombo();
            return;
        }
        if (entered) stepEntered = true;

        // Biztonsági háló: ha az állapot nem indult el (rossz név), ne ragadjon be.
        if (!entered && Time.time - stepStartTime > 0.5f)
        {
            Debug.LogWarning($"DizovulMovement: nincs '{currentStep.State}' állapot az Animatorban.");
            EndCombo();
            return;
        }
        if (!entered) return;

        if (!stepHitDone && normalized >= currentStep.HitPoint)
        {
            stepHitDone = true;
            DealDamage(AttackDamage + currentStep.BonusDamage);
        }

        // a következő ütést a lépés második felétől lehet "előre" lenyomni
        bool isLight = comboIndex != int.MaxValue;
        if (isLight && lightPressed && normalized >= currentStep.HitPoint * 0.5f) comboQueued = true;

        if (normalized >= currentStep.ExitPoint)
        {
            int next = comboIndex + 1;
            if (isLight && comboQueued && next < LightCombo.Length) StartStep(next, LightCombo[next]);
            else EndCombo();
        }
    }

    private void StartStep(int index, ComboStep step)
    {
        comboIndex = index;
        currentStep = step;
        stepStartTime = Time.time;
        stepHitDone = false;
        stepEntered = false;
        comboQueued = false;
        isSprinting = false;
        animator.speed = 1f;
        animator.SetFloat(speedHash, 0f);
        animator.CrossFadeInFixedTime(step.State, 0.1f);
    }

    private void EndCombo()
    {
        comboIndex = -1;
        currentStep = null;
        nextAttackTime = Time.time + ComboCooldown;
        if (!isDead) animator.CrossFadeInFixedTime(FreeMoveState, 0.2f);
    }

    private void CancelCombo()
    {
        if (!IsAttacking) return;
        comboIndex = -1;
        currentStep = null;
        nextAttackTime = Time.time + ComboCooldown;
    }

    // Az aktuális kombólépés állapotának normalizált ideje (0..1); a beúszó (next) állapotot is nézi.
    private float StepNormalizedTime(out bool entered)
    {
        AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(0);
        if (animator.IsInTransition(0) && next.IsName(currentStep.State))
        {
            entered = true;
            return next.normalizedTime;
        }
        AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(0);
        entered = current.IsName(currentStep.State);
        return entered ? current.normalizedTime : 0f;
    }

    private float StepDurationGuess()
    {
        AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(0);
        float length = current.IsName(currentStep.State) ? current.length : 0.8f;
        return length * currentStep.HitPoint;
    }

    private bool HasState(string stateName)
    {
        return !string.IsNullOrEmpty(stateName) && animator.HasState(0, Animator.StringToHash(stateName));
    }

    // Az előtte lévő, közeli ellenfelek (Zorwi, Gazor, Muccer) sebződnek
    private void DealDamage(int damage)
    {
        foreach (EnemyHealth enemy in EnemyHealth.All.ToArray()) // másolat: a halál kiveszi a listából
        {
            if (enemy == null || enemy.IsDead) continue;
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;
            // Az ellenség teste (collider) felületéig mérünk: a nagy Muccer közepéig nem érne el a kard,
            // mióta nem lehet belesétálni.
            if (toEnemy.magnitude - enemy.BodyRadius > AttackRange) continue;
            if (toEnemy.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, toEnemy) > AttackAngle) continue;
            enemy.TakeHit(damage);
        }
    }

    // ---------------- Célpontrögzítés ----------------

    private void UpdateLockOn()
    {
        if (!LockOnEnabled)
        {
            lockTarget = null;
            return;
        }

        if (lockTarget != null)
        {
            bool lost = lockTarget.IsDead ||
                        (lockTarget.transform.position - transform.position).sqrMagnitude > LockOnRange * LockOnRange * 1.5f;
            if (lost) lockTarget = null;
        }

        if (Input.GetKeyDown(LockOnKey))
            lockTarget = lockTarget != null ? null : FindLockTarget();
    }

    // A kamera irányához legközelebb eső, hatótávon belüli élő ellenfél
    private EnemyHealth FindLockTarget()
    {
        EnemyHealth best = null;
        float bestScore = float.MaxValue;
        Vector3 camForward = mainCameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        foreach (EnemyHealth enemy in EnemyHealth.All)
        {
            if (enemy == null || enemy.IsDead) continue;
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;
            float distance = toEnemy.magnitude;
            if (distance > LockOnRange) continue;
            float angle = distance > 0.01f ? Vector3.Angle(camForward, toEnemy) : 0f;
            float score = angle + distance * 3f;
            if (score < bestScore)
            {
                bestScore = score;
                best = enemy;
            }
        }
        return best;
    }

    // ---------------- Győzelem / halál ----------------

    // Győzelem (a tudás gyümölcse): a karakter megáll, többé nem irányítható és nem sebződik
    public void Win()
    {
        if (isDead || hasWon) return;
        hasWon = true;
        StopMotion();
    }

    // Azonnali halál (pl. szakadékba esés): élet 0, halál animáció, újraindulás.
    public void Kill()
    {
        if (hasWon || isDead) return; // győzelem után (vagy már halottként) nem halhat meg újra
        ChangeLife(-_life);
        if (!isDead) Die();
    }

    private void Die()
    {
        isDead = true;
        StopMotion();
        animator.CrossFadeInFixedTime("Death", 0.15f);
        ShowDiePicture(null); // pl. Zorwi ölte meg: itt is megjelenik a halálkép, mint a csapdáknál
        StartCoroutine(RestartAfterDelay());
    }

    private void StopMotion()
    {
        comboIndex = -1;
        currentStep = null;
        planarVelocity = Vector3.zero;
        lockTarget = null;
        animator.speed = 1f;
        animator.SetFloat(speedHash, 0f);
    }

    // Egyszer jeleníti meg a halálképet; a csapdák is ezt hívják, így nem lesz belőle két példány.
    public void ShowDiePicture(GameObject picture)
    {
        if (shownDiePicture != null) return;
        if (picture == null) picture = DiePicture != null ? DiePicture : FindSceneDiePicture();
        if (picture != null) shownDiePicture = Instantiate(picture);
    }

    // Ha a karakteren nincs beállítva halálkép, a jelenet csapdáinál beállítottat használja.
    private static GameObject FindSceneDiePicture()
    {
        Fall fall = FindAnyObjectByType<Fall>(FindObjectsInactive.Include);
        if (fall != null && fall.DiePicture != null) return fall.DiePicture;
        LordOfLie lie = FindAnyObjectByType<LordOfLie>(FindObjectsInactive.Include);
        if (lie != null && lie.DiePicture != null) return lie.DiePicture;
        LordOfTruth truth = FindAnyObjectByType<LordOfTruth>(FindObjectsInactive.Include);
        if (truth != null && truth.DiePicture != null) return truth.DiePicture;
        return null;
    }

    // Újraindítja a Game jelenetet; Dizovul a Start-ban az utolsó mentési pontra kerül (Checkpoint)
    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(RestartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
