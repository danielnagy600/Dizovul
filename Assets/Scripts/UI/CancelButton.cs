using UnityEngine;

public class CancelButton : MyButton
{
    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        // Mentés nélkül kilépve a hangerő és a grafika is visszaáll a mentett értékre
        SettingsController.ApplySettings(SettingsController.LoadSavedSettings());
        Manager.Back();
    }
}
