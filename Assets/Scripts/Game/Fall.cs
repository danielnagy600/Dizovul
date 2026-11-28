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
        player.ShowDiePicture(DiePicture);
        player.Kill(); // RestartDelay után újraindul a jelenet
    }

   
}
