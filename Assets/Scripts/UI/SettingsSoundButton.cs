using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsSoundButton : MyButton
{
    public SwitchPanelActivator PanelActivator;

    protected override void OnClickAsync(){
        MyButton myGOSettingsSoundButton = gameObject.GetComponent(typeof(SettingsSoundButton)) as MyButton;
        PanelActivator.Activate(myGOSettingsSoundButton);
    }
}
