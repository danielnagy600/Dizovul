using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fall : MonoBehaviour
{
    public GameObject DiePicture;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) Instantiate(DiePicture);
    }

   
}
