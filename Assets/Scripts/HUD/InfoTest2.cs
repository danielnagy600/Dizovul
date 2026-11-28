using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoTest2 : MonoBehaviour
{
    public GameObject SecondTrap;
    private GameObject cloneSecondTrap;

    private void OnTriggerEnter(Collider other)
    {
        // Csak a játékosra reagál; más collider (kő, ellenfél, fegyver) ne nyissa/zárja be az infót.
        if (!other.CompareTag("Player")) return;
        if (cloneSecondTrap != null) return; // már látszik, ne legyen belőle több példány

        if (SecondTrap == null)
        {
            Debug.LogWarning("InfoTest2: nincs beállítva a SecondTrap prefab.", this);
            return;
        }

        cloneSecondTrap = Instantiate(SecondTrap);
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
        if (cloneSecondTrap != null) Destroy(cloneSecondTrap);
        cloneSecondTrap = null;
    }
}
