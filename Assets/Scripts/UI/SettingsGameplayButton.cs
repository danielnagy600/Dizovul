using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsGameplayButton : MyButton
{
    public SwitchPanelActivator PanelActivator;

    protected  override void OnClickAsync(){
        MyButton myGOSettingsGameplayButton = gameObject.GetComponent(typeof(SettingsGameplayButton)) as MyButton;
        PanelActivator.Activate(myGOSettingsGameplayButton);
    }
}
