using UnityEngine;

/// <summary>
/// Leeső kő csapda. Ha Dizovul hozzáér a kő (trigger) colliderjéhez, a kő leesik; ha esés
/// közben eltalálja Dizovult, egyszer sebez. A kő trigger, ezért átesik a talajon: néhány
/// másodperc múlva eltűnik.
/// Rigidbody nélküli objektumon (pl. a Primek szülőobjektumán) nem csinál semmit: nem adunk
/// hozzá automatikusan Rigidbodyt, mert a gyerekek konkáv MeshCollidereivel az hibát okozna.
/// </summary>
public class FallStones : MonoBehaviour
{
    public float MinHitSpeed = 1.5f; // m/s: ennél gyorsabban lefelé eső kő sebez
    public float LifeTime = 6f;      // leesés után ennyi másodperc múlva eltűnik

    private Rigidbody body;
    private bool falling;
    private bool hasHit;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (body == null) return;
        DizovulMovement player = other.GetComponentInParent<DizovulMovement>();
        if (player == null) return;

        if (!falling) StartFalling(player);
        else TryHit(player);
    }

    private void OnTriggerStay(Collider other)
    {
        if (body == null || !falling || hasHit) return;
        DizovulMovement player = other.GetComponentInParent<DizovulMovement>();
        if (player != null) TryHit(player);
    }

    private void StartFalling(DizovulMovement player)
    {
        falling = true;
        if (body != null) body.useGravity = true;

        Animator animator = player.GetComponent<Animator>();
        if (animator != null) animator.SetBool("isFall", true);

        Destroy(gameObject, LifeTime);
    }

    private void TryHit(DizovulMovement player)
    {
        if (hasHit || player.IsDead || player.HasWon || body == null) return;
        if (body.linearVelocity.y > -MinHitSpeed) return; // még csak most indult: nem sebez
        hasHit = true;
        player.LifeHandler = -DifficultySettings.FallingStoneDamage;
    }
}
