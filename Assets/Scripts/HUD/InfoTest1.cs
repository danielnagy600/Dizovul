using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoTest1 : MonoBehaviour
{
    public GameObject FirstTrap;
    private GameObject cloneFirstTrapInfo;

    private void OnTriggerEnter(Collider other)
    {
        // Csak a játékosra reagál; más collider (kő, ellenfél, fegyver) ne nyissa/zárja be az infót.
        if (!other.CompareTag("Player")) return;
        if (cloneFirstTrapInfo != null) return; // már látszik, ne legyen belőle több példány

        if (FirstTrap == null)
        {
            Debug.LogWarning("InfoTest1: nincs beállítva a FirstTrap prefab.", this);
            return;
        }

        cloneFirstTrapInfo = Instantiate(FirstTrap);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        HideInfo();
    }

    private void OnDisable()
    {
        HideInfo();
    }

    private void HideInfo()
    {
        if (cloneFirstTrapInfo != null) Destroy(cloneFirstTrapInfo);
        cloneFirstTrapInfo = null;
    }
}
