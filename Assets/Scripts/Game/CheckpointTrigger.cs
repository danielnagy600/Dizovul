using UnityEngine;

/// <summary>
/// Mentési pont a pályán: ha Dizovul belép a trigger-colliderbe, halál után innen folytatja.
/// Használat: üres GameObject + Box Collider (Is Trigger), erre a komponens; a SpawnPoint
/// megadható (különben maga az objektum helye és iránya a kezdőpont). Pl. Muccer elé érdemes tenni.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CheckpointTrigger : MonoBehaviour
{
    public Transform SpawnPoint;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        DizovulMovement player = other.GetComponentInParent<DizovulMovement>();
        if (player == null || player.IsDead || player.HasWon) return;

        Transform spawn = SpawnPoint != null ? SpawnPoint : transform;
        Checkpoint.Set(spawn.position, spawn.rotation);
    }
}
