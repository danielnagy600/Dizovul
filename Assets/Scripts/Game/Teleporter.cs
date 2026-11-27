using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public GameObject Dizovul;
    public Transform TeleportTarget;
    public GameObject Level2Picture;
    private GameObject cloneLevel2Picture;


    void OnTriggerEnter(Collider otherObject)
    {
        cloneLevel2Picture = Instantiate(Level2Picture);
        StartCoroutine("ShowPicture");
        Dizovul.transform.position = TeleportTarget.transform.position;
        
    }

    private IEnumerator ShowPicture()
    {
        yield return new WaitForSeconds(2);
        Destroy(cloneLevel2Picture);
    }
}
