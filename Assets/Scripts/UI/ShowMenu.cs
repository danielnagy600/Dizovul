using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ShowMenu : MonoBehaviour
{
    [SerializeField]public GameObject Menu;
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape)){
            GameObject MyMenu = Instantiate(Menu);

        }
    }
}
