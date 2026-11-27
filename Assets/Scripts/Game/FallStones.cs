using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallStones : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")){
            this.GetComponent<Rigidbody>().useGravity = true;
            other.GetComponent<Animator>().SetBool("isFall", true);
         
        }
        
    }

   
}
