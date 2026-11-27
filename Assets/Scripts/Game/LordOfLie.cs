using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LordOfLie : MonoBehaviour
{
    public GameObject DiePicture;
    public GameObject Stone;
    private GameObject CloneDiePicture;


    void OnTriggerEnter(Collider otherObject)
    {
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
        CloneDiePicture = Instantiate(DiePicture);
        yield return new WaitForSeconds(4);
        
    }

}
