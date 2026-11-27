using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsGraphicsButton : MyButton
{
    public SwitchPanelActivator PanelActivator;

    protected  override void OnClickAsync(){
        MyButton myGOSettingsGraphicsButton = gameObject.GetComponent(typeof(SettingsGraphicsButton)) as MyButton;
        PanelActivator.Activate(myGOSettingsGraphicsButton);
    }
}
