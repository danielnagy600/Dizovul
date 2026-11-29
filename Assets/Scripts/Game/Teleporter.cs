using System.Collections;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public GameObject Dizovul;
    public Transform TeleportTarget;
    public GameObject Level2Picture;
    public float PictureSeconds = 2f;

    private GameObject cloneLevel2Picture;
    private bool used; // csak egyszer süljön el

    void OnTriggerEnter(Collider otherObject)
    {
        if (used || TeleportTarget == null) return;

        // Csak Dizovul teleportál: ellenség (Zorwi, Gazor) vagy leeső kő nem indítja el
        DizovulMovement player = otherObject.GetComponentInParent<DizovulMovement>();
        if (player == null && !otherObject.CompareTag("Player")) return;
        if (player != null && (player.IsDead || player.HasWon)) return;

        GameObject target = Dizovul != null ? Dizovul : (player != null ? player.gameObject : otherObject.gameObject);
        used = true;

        Checkpoint.PlaceAt(target.transform, TeleportTarget.position, target.transform.rotation);
        Checkpoint.Set(TeleportTarget.position, target.transform.rotation); // halál után a 2. pályán folytatja

        if (Level2Picture != null)
        {
            cloneLevel2Picture = Instantiate(Level2Picture);
            StartCoroutine(ShowPicture());
        }
    }

    private IEnumerator ShowPicture()
    {
        yield return new WaitForSeconds(PictureSeconds);
        if (cloneLevel2Picture != null) Destroy(cloneLevel2Picture);
    }
}
