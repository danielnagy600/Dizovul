using Newtonsoft.Json;
using UnityEngine;

public class SettingsController : MonoBehaviour
{
    private const string _settingsDataKey = "LocationOfStoredData";

    public SettingsData CurrentSettingsData;

    /// <summary>A PlayerPrefs-be mentett beállítások, vagy alapértékek, ha még nincs mentés.</summary>
    public static SettingsData LoadSavedSettings()
    {
        try
        {
            return JsonConvert.DeserializeObject<SettingsData>(PlayerPrefs.GetString(_settingsDataKey, "{}"))
                   ?? new SettingsData();
        }
        catch (JsonException)
        {
            return new SettingsData();
        }
    }

    private void Awake()
    {
        CurrentSettingsData = LoadSavedSettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetString(_settingsDataKey, JsonConvert.SerializeObject(CurrentSettingsData));
        PlayerPrefs.Save();
        StartLanguage();
    }

    public void StartLanguage()
    {
        if (LocalizationManager.instance != null)
            LocalizationManager.instance.LoadLanguage(CurrentSettingsData.Language);
        else
            Debug.LogWarning("Nincs LocalizationManager a jelenetben, a nyelv nem töltődött be.");
    }
}
