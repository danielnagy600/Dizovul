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
        if (!PlayerPrefs.HasKey(_settingsDataKey))
        {
            // Még nincs mentés: a grafika maradjon a projekt alapértelmezett minőségi szintjén
            return new SettingsData { GraphicalQualityLevel = QualitySettings.GetQualityLevel() };
        }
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

    /// <summary>
    /// A játék indulásakor (még az első jelenet előtt) érvényesíti a mentett hangerőt, némítást és
    /// grafikai minőséget, így nem kell hozzá megnyitni a Beállításokat.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettingsAtStartup()
    {
        ApplySettings(LoadSavedSettings());
    }

    public static void ApplySettings(SettingsData data)
    {
        if (data == null) return;
        ApplyAudio(data.Volume, data.Mute);
        ApplyQuality(data.GraphicalQualityLevel);
    }

    /// <summary>
    /// A hangerő és a némítás az egész játékra hat (AudioListener), nem egyetlen AudioSource-ra.
    /// A hangerő 0–10 közötti érték (a csúszka skálája).
    /// </summary>
    public static void ApplyAudio(int volume, bool mute)
    {
        AudioListener.volume = mute ? 0f : Mathf.Clamp01(volume / 10f);
    }

    public static void ApplyQuality(int level)
    {
        if (level < 0 || level >= QualitySettings.names.Length) return;
        if (QualitySettings.GetQualityLevel() != level) QualitySettings.SetQualityLevel(level, true);
    }

    private void Awake()
    {
        CurrentSettingsData = LoadSavedSettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetString(_settingsDataKey, JsonConvert.SerializeObject(CurrentSettingsData));
        PlayerPrefs.Save();
        ApplySettings(CurrentSettingsData);
        DifficultySettings.Reload(); // a játékmenet az új nehézséget használja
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
