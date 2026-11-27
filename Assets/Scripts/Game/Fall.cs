using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fall : MonoBehaviour
{
    public GameObject DiePicture;


    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        DizovulMovement player = other.GetComponent<DizovulMovement>();
        if (player == null || player.IsDead) return;
        if (DiePicture != null) Instantiate(DiePicture);
        player.Kill(); // RestartDelay után újraindul a jelenet
    }

   
}
