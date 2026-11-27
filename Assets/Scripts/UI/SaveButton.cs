using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveButton : MyButton 
{

    //Nem szabad még egyszer Startot hívni
    public GameObject Contorller;

    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        Contorller.GetComponent<SettingsController>().SaveSettings();
        Manager.Back();
    }
}
