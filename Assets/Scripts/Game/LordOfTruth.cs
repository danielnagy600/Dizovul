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

    void Start()
    {
        Fire.SetActive(false);
    }

        void OnTriggerEnter(Collider otherObject)
    {
        if (triggered || !otherObject.CompareTag("Player")) return;
        triggered = true;
        player = otherObject.GetComponent<DizovulMovement>();
        // Fire.GetComponent<VisualEffect>().Play();
        // Fire.GetComponent<VisualEffect>().Stop();
        Fire.SetActive(true);
        StartCoroutine("Wait");

    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(1);

        StartCoroutine("ShowDiePicture");
    }

    private IEnumerator ShowDiePicture()
    {
        CloneDiePicture = Instantiate(DiePicture);
        if (player == null) player = FindFirstObjectByType<DizovulMovement>();
        if (player != null) player.Kill(); // halál animáció, majd RestartDelay után újraindul
        yield return new WaitForSeconds(4);

    }
}


