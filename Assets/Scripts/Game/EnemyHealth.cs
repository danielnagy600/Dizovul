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

    // Az ütőtest vízszintes sugara méterben: Dizovul ütése ehhez a felülethez méri a távolságot
    public float BodyRadius { get; private set; }

    // A nehézségi szinthez tartozó ütésszám
    protected abstract int HitsFromDifficulty { get; }

    protected virtual void Start()
    {
        HitsToDie = HitsFromDifficulty;
        EnsureBodyCollider();
        if (!TryGetComponent(out EnemyHealthBar _)) gameObject.AddComponent<EnemyHealthBar>(); // életcsík a feje fölött
    }

    // Az ellenség modelljeinek nincs ütközőteste, ezért Dizovul átsétált rajtuk.
    // Induláskor kapnak egy, a modell méretéhez igazított kapszulát és egy kinematikus Rigidbodyt
    // (az AI a Transformot mozgatja, a Rigidbody ezt jelzi a fizikának). Halálkor a Die() kikapcsolja.
    private void EnsureBodyCollider()
    {
        foreach (Collider c in GetComponents<Collider>())
            if (!c.isTrigger) { BodyRadius = HorizontalRadius(c); return; } // már van saját ütközőteste

        // A modell nyugalmi (bind pose) mérete a gyökér saját terében; a pillanatnyi póz
        // (pl. Gazor alvása) nem torzítja el.
        bool any = false;
        Vector3 min = Vector3.positiveInfinity, max = Vector3.negativeInfinity;
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            Bounds local;
            if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) local = smr.sharedMesh.bounds;
            else if (r.TryGetComponent(out MeshFilter mf) && mf.sharedMesh != null) local = mf.sharedMesh.bounds;
            else continue;

            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = local.center + Vector3.Scale(local.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 p = transform.InverseTransformPoint(r.transform.TransformPoint(corner));
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }
            any = true;
        }

        float height = 1.8f, radius = 0.4f;
        Vector3 center = new Vector3(0f, 0.9f, 0f);
        if (any)
        {
            Vector3 size = max - min;
            height = Mathf.Max(size.y, 0.5f);
            // a T-pózban kitárt karok miatt a keskenyebb méret számít
            radius = Mathf.Clamp(Mathf.Min(size.x, size.z) * 0.6f, 0.2f, height * 0.35f);
            center = new Vector3(0f, min.y + height * 0.5f, 0f);
        }

        CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
        capsule.direction = 1; // függőleges
        capsule.center = center;
        capsule.height = height;
        capsule.radius = radius;
        BodyRadius = HorizontalRadius(capsule);

        if (!TryGetComponent(out Rigidbody body)) body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    void OnEnable()  { if (!All.Contains(this)) All.Add(this); }
    void OnDisable() { All.Remove(this); }

    // A collider vízszintes kiterjedése a középpontjától (világ méterben)
    static float HorizontalRadius(Collider c)
    {
        Vector3 e = c.bounds.extents;
        return Mathf.Min(e.x, e.z);
    }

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

    // ---------------- A holttest a talajon marad ----------------
    // A halál-animációban a test lefekszik, de a gyökér magasságban marad (az AI, amely eddig
    // a talajhoz igazította, már nem fut), így a fekvő test a levegőben lebegett.
    // Halál után minden képkockában a legalacsonyabb csont a talajhoz ereszkedik.

    private static readonly HumanBodyBones[] GroundBones =
    {
        HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.Head,
        HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm,
        HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg,
    };
    private const float CorpseSettleSpeed = 4f;   // m/s: ilyen gyorsan ereszkedik a talajra
    private Transform[] groundBones;

    void LateUpdate()
    {
        if (!isDead) return;

        if (groundBones == null)
        {
            Animator animator = GetComponent<Animator>();
            var list = new List<Transform>();
            if (animator != null && animator.isHuman)
                foreach (HumanBodyBones b in GroundBones)
                {
                    Transform t = animator.GetBoneTransform(b);
                    if (t != null) list.Add(t);
                }
            if (list.Count == 0) list.Add(transform);
            groundBones = list.ToArray();
        }

        // a test legalacsonyabb pontja
        float lowest = float.MaxValue;
        Vector3 lowestPos = transform.position;
        foreach (Transform t in groundBones)
        {
            if (t == null) continue;
            if (t.position.y < lowest) { lowest = t.position.y; lowestPos = t.position; }
        }
        if (lowest == float.MaxValue) return;

        if (!FindGround(lowestPos, out float groundY)) return;

        float margin = 0.08f * transform.lossyScale.y; // a csont a test belsejében van, a bőr alatta
        float gap = lowest - margin - groundY;
        if (gap > 0.01f)
            transform.position += Vector3.down * Mathf.Min(gap, CorpseSettleSpeed * Time.deltaTime);
    }

    // A talaj magassága a pont alatt (a saját testét és a játékost kihagyva)
    private bool FindGround(Vector3 point, out float groundY)
    {
        groundY = 0f;
        RaycastHit[] hits = Physics.RaycastAll(point + Vector3.up * 1f, Vector3.down, 30f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        foreach (RaycastHit h in hits)
        {
            if (h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<DizovulMovement>() != null) continue;
            if (h.collider.GetComponentInParent<EnemyHealth>() != null) continue;
            if (h.distance < best) { best = h.distance; groundY = h.point.y; }
        }
        return best < float.MaxValue;
    }
}
