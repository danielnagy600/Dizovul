using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpSnowdrop : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            gameObject.SetActive(false);
            other.GetComponent<DizovulMovement>().LifeHandler=3;
        } 
    }
}
