using UnityEngine;

public class SettingsButton : MyButton
{
    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        Manager.ShowSettings();
    }
}
