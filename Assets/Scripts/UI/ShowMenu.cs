using UnityEngine;


public class ShowMenu : MonoBehaviour
{
    [SerializeField]public GameObject Menu;
    private DizovulMovement player;

    void Update()
    {
        // A UIRendering (menü) prefab maga is tartalmaz egy ShowMenu-t üres Menu mezővel:
        // az a példány ne csináljon semmit, különben UnassignedReferenceException jön.
        if (Menu == null) return;
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // A Beállításokat a saját Mentés / Vissza gombjai zárják be
        if (GamePause.IsSettingsOpen) return;

        GameObject openMenu = GameObject.FindGameObjectWithTag("ShowMenu");
        if (openMenu != null)
        {
            Destroy(openMenu);    // nyitva van -> Escape bezárja
            GamePause.Resume();
            return;
        }

        // Halál- vagy győzelmi képnél már nincs mit folytatni
        if (player == null) player = FindAnyObjectByType<DizovulMovement>();
        if (player != null && (player.IsDead || player.HasWon)) return;

        Instantiate(Menu);        // nincs nyitva -> megnyitja (csak egy példányban)
        GamePause.Pause();
    }
}
