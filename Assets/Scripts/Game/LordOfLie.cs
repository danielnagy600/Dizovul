using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LordOfLie : MonoBehaviour
{
    public GameObject DiePicture;
    public GameObject Stone;
    private GameObject CloneDiePicture;
    private bool triggered;
    private DizovulMovement player;


    void OnTriggerEnter(Collider otherObject)
    {
        if (triggered || !otherObject.CompareTag("Player")) return;
        triggered = true;
        player = otherObject.GetComponent<DizovulMovement>();
      Stone.GetComponent<Rigidbody>().useGravity = true;
      StartCoroutine("Wait");
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.5f);

        StartCoroutine("ShowDiePicture");
    }

    private IEnumerator ShowDiePicture()
    {
        if (player == null) player = FindFirstObjectByType<DizovulMovement>();
        if (player != null) player.ShowDiePicture(DiePicture);
        else CloneDiePicture = Instantiate(DiePicture);
        if (player != null) player.Kill(); // halál animáció, majd RestartDelay után újraindul
        yield return new WaitForSeconds(4);
        
    }

}
