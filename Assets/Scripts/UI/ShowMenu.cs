using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ShowMenu : MonoBehaviour
{
    [SerializeField]public GameObject Menu;
    void Update()
    {
        // A UIRendering (menü) prefab maga is tartalmaz egy ShowMenu-t üres Menu mezővel:
        // az a példány ne csináljon semmit, különben UnassignedReferenceException jön.
        if (Menu == null) return;

        if (Input.GetKeyDown(KeyCode.Escape)){
            GameObject openMenu = GameObject.FindGameObjectWithTag("ShowMenu");
            if (openMenu != null) Destroy(openMenu);   // nyitva van -> Escape bezárja
            else Instantiate(Menu);                    // nincs nyitva -> megnyitja (csak egy példányban)
        }
    }
}
