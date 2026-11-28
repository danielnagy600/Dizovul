using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DizovulMovement : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;

    [Header("Mozgás")]
    public float Speed = 4f;
    public float TurnSpeed = 12f;          // milyen gyorsan fordul a haladási irányba
    public float InputX;
    public float InputZ;
    public Transform mainCameraTransform;

    [Header("Ugrás")]
    public float JumpHeight = 1.2f;        // méterben
    public float AirControl = 0.8f;        // levegőben ennyi része marad az irányíthatóságnak
    private const float Gravity = -9.81f;
    private const float GroundStick = -2f; // a talajhoz nyomja a karaktert (lejtőn ne "lebegjen")

    [Header("Támadás")]
    public float AttackCooldown = 0.8f;    // két ütés között
    public float AttackMoveLock = 0.6f;    // ütés közben ennyi ideig nem csúszik
    public float HitDelay = 0.35f;         // az ütés indítása után ennyivel talál
    public float AttackRange = 1.8f;
    [Range(0, 180)] public float AttackAngle = 70f; // ekkora szögben előtte talál
    public int AttackDamage = 1;

    public float RestartDelay = 3f;   // halál után ennyi másodperc múlva újraindul a jelenet

    [Header("Halál")]
    public GameObject DiePicture;     // ha üres, a jelenet csapdáinál beállított halálképet használja
    private GameObject shownDiePicture;

    private Vector3 velocity;
    private bool isJumping;
    private float nextAttackTime;
    private float attackLockUntil;
    private float pendingHitTime = -1f;

    private int jumpHash;
    private int fight1Hash;
    private int fight2Hash;
    private int speedHash;

    private bool isDead;
    public bool IsDead => isDead;

    private int _life;
    public int LifeHandler {
        set
        {
            if (isDead) return;
            _life = Mathf.Clamp(_life + value, 0, 8);
            Slider slider = FindObjectOfType<Slider>();
            if (slider != null) slider.value = _life;
            if (_life <= 0) Die();
        }
    }

    void Start() {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        mainCameraTransform = GameObject.FindWithTag("MainCamera").transform;
        jumpHash = Animator.StringToHash("Jump");
        fight1Hash = Animator.StringToHash("isFight1");
        fight2Hash = Animator.StringToHash("isFight2");
        speedHash = Animator.StringToHash("Speed");
        LifeHandler = DifficultySettings.PlayerStartLife; // Könnyű: 6, Közepes: 4, Nehéz: 3
    }

    void Update() {
        if (isDead) return;

        InputX = Input.GetAxis("Horizontal");
        InputZ = Input.GetAxis("Vertical");

        bool grounded = controller.isGrounded;

        // --- Land / ugrás ---
        if (grounded && velocity.y < 0f)
        {
            velocity.y = GroundStick;
            if (isJumping)
            {
                isJumping = false;
                animator.SetBool(jumpHash, false);
            }
        }

        bool attacking = Time.time < attackLockUntil;

        if (grounded && !attacking && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
            isJumping = true;
            animator.SetBool(jumpHash, true);
        }

        // --- Támadás ---
        if (grounded && Time.time >= nextAttackTime)
        {
            if (Input.GetButtonDown("Fire1")) StartAttack(fight1Hash);
            else if (Input.GetButtonDown("Fire2")) StartAttack(fight2Hash);
        }

        if (pendingHitTime > 0f && Time.time >= pendingHitTime)
        {
            pendingHitTime = -1f;
            DealDamage();
        }

        // --- Mozgás a kamera vízszintes iránya szerint ---
        Vector3 camForward = mainCameraTransform.forward;
        Vector3 camRight = mainCameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = InputX * camRight + InputZ * camForward;
        move = Vector3.ClampMagnitude(move, 1f); // átlósan se legyen gyorsabb

        if (attacking) move = Vector3.zero;
        float control = grounded ? 1f : AirControl;

        // A karakter csak függőleges tengely körül fordul, sosem dől el
        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, TurnSpeed * Time.deltaTime);
        }

        velocity.y += Gravity * Time.deltaTime;
        Vector3 motion = move * Speed * control + Vector3.up * velocity.y;
        controller.Move(motion * Time.deltaTime);

        animator.SetFloat(speedHash, move.sqrMagnitude);
    }

    private void StartAttack(int hash)
    {
        animator.SetBool(hash, true);
        nextAttackTime = Time.time + AttackCooldown;
        attackLockUntil = Time.time + AttackMoveLock;
        pendingHitTime = Time.time + HitDelay;
    }

    // Az előtte lévő, közeli Zorwi(k) sebződnek
    private void DealDamage()
    {
        foreach (ZorwiHealth enemy in ZorwiHealth.All)
        {
            if (enemy == null || enemy.IsDead) continue;
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;
            if (toEnemy.magnitude > AttackRange) continue;
            if (toEnemy.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, toEnemy) > AttackAngle) continue;
            enemy.TakeHit(AttackDamage);
        }
    }

    // Azonnali halál (pl. szakadékba esés): élet 0, halál animáció, újraindulás
    public void Kill()
    {
        LifeHandler = -_life;
        if (!isDead) Die();
    }

    private void Die()
    {
        isDead = true;
        pendingHitTime = -1f;
        animator.SetFloat(speedHash, 0f);
        animator.CrossFadeInFixedTime("Death", 0.15f);
        ShowDiePicture(null); // pl. Zorwi ölte meg: itt is megjelenik a halálkép, mint a csapdáknál
        StartCoroutine(RestartAfterDelay());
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
        Fall fall = FindFirstObjectByType<Fall>(FindObjectsInactive.Include);
        if (fall != null && fall.DiePicture != null) return fall.DiePicture;
        LordOfLie lie = FindFirstObjectByType<LordOfLie>(FindObjectsInactive.Include);
        if (lie != null && lie.DiePicture != null) return lie.DiePicture;
        LordOfTruth truth = FindFirstObjectByType<LordOfTruth>(FindObjectsInactive.Include);
        if (truth != null && truth.DiePicture != null) return truth.DiePicture;
        return null;
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(RestartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
