using Newtonsoft.Json;
using UnityEngine;

public class SettingsController : MonoBehaviour
{
    private const string _settingsDataKey = "LocationOfStoredData";

    private SettingsData _currentSettingsData;

    /// <summary>
    /// Az aktuális beállítások. Ha valaki az Awake előtt kéri (pl. egy additívan betöltött jelenet
    /// Start-ja korábban fut), akkor itt töltődik be, így soha nem null.
    /// </summary>
    public SettingsData CurrentSettingsData
    {
        get
        {
            if (_currentSettingsData == null) _currentSettingsData = LoadSavedSettings();
            return _currentSettingsData;
        }
        set { _currentSettingsData = value; }
    }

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
