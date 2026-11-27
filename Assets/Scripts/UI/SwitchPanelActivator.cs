using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class SwitchPanelActivator :MonoBehaviour
{
    public MyButton SettingsGraphicsButton;
    public MyButton SettingsGameplayButton;
    public MyButton SettingsSoundButton;

    public GameObject SettingsGraphicsPanel;
    public GameObject SettingsGameplayPanel;
    public GameObject SettingsSoundPanel;

    public void Activate(MyButton currentButton){
        if(currentButton.GetEntityId() == SettingsGraphicsButton.GetEntityId()){
            SettingsGraphicsPanel.SetActive(true);
            SettingsGameplayPanel.SetActive(false);
            SettingsSoundPanel.SetActive(false);
        }
        else if (currentButton.GetEntityId() == SettingsGameplayButton.GetEntityId()){
            SettingsGraphicsPanel.SetActive(false);
            SettingsGameplayPanel.SetActive(true);
            SettingsSoundPanel.SetActive(false);
        }
        else{
            SettingsGraphicsPanel.SetActive(false);
            SettingsGameplayPanel.SetActive(false);
            SettingsSoundPanel.SetActive(true);
        }
    }
}
