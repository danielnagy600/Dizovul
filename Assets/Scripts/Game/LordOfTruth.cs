using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class LordOfTruth : MonoBehaviour
{

    public GameObject DiePicture;
    private GameObject CloneDiePicture;
    private bool triggered;
    private DizovulMovement player;
    public GameObject Fire;

    // Ennyi ideig látszik a tűz, mielőtt a halál-kép eltakarja a képernyőt.
    public float FireVisibleTime = 2f;

    // Ennyi másodpercnyit "előre lejátszik" a VFX-ből bekapcsoláskor, így a láng azonnal teljes.
    public float FirePrewarmTime = 2f;

    void Start()
    {
        Fire.SetActive(false);
    }

    void OnTriggerEnter(Collider otherObject)
    {
        if (triggered || !otherObject.CompareTag("Player")) return;
        triggered = true;
        player = otherObject.GetComponent<DizovulMovement>();

        Fire.SetActive(true);
        VisualEffect vfx = Fire.GetComponent<VisualEffect>();
        if (vfx != null)
        {
            vfx.Reinit();
            vfx.Play();
            // "Előmelegítés": a tűz rögtön kifejlett lángként jelenik meg,
            // nem kell kivárni, amíg a részecskék megnőnek.
            if (FirePrewarmTime > 0f)
                vfx.Simulate(0.05f, (uint)Mathf.CeilToInt(FirePrewarmTime / 0.05f));
        }

        StartCoroutine(ShowDiePicture());
    }

    private IEnumerator ShowDiePicture()
    {
        yield return new WaitForSeconds(FireVisibleTime);
        if (player == null) player = FindFirstObjectByType<DizovulMovement>();
        if (player != null) player.ShowDiePicture(DiePicture);
        else CloneDiePicture = Instantiate(DiePicture);
        if (player != null) player.Kill(); // halál animáció, majd RestartDelay után újraindul
    }
}
