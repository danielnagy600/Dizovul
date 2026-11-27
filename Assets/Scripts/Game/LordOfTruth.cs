using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class LordOfTruth : MonoBehaviour
{

    public GameObject DiePicture;
    private GameObject CloneDiePicture;
    public GameObject Fire;

    void Start()
    {
        Fire.SetActive(false);
    }

        void OnTriggerEnter(Collider otherObject)
    {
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
        yield return new WaitForSeconds(4);

    }
}


