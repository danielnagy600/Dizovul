using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    // A SettingsData.Language indexe szerinti sorrend: 0 = angol, 1 = német, 2 = magyar
    private static readonly string[] LanguageFiles =
    {
        "localizedText_en.json",
        "localizedText_de.json",
        "localizedText_hun.json"
    };

    public static LocalizationManager instance;

    /// <summary>Akkor sül el, amikor egy új nyelvi fájl betöltődött.</summary>
    public static event Action LanguageChanged;

    [NonSerialized] public Dictionary<string, string> localizedText; // a JSON-ból töltődik be

    public bool IsLoaded => localizedText != null;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // A mentett nyelv azonnal betöltődik, így a szövegeknek nem kell időzítéssel várniuk rá.
        if (!IsLoaded)
            LoadLanguage(SettingsController.LoadSavedSettings().Language);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void LoadLanguage(int languageIndex)
    {
        if (languageIndex < 0 || languageIndex >= LanguageFiles.Length)
        {
            Debug.LogWarning($"Ismeretlen nyelvi index: {languageIndex}, angol nyelv töltődik be.");
            languageIndex = 0;
        }

        LoadLocalizedText(LanguageFiles[languageIndex]);
    }

    public void LoadLocalizedText(string fileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);
        try
        {
            localizedText = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(filePath))
                            ?? new Dictionary<string, string>();
        }
        catch (Exception e)
        {
            Debug.LogError($"Nem sikerült betölteni a nyelvi fájlt: {filePath}\n{e}");
            localizedText = new Dictionary<string, string>();
        }

        LanguageChanged?.Invoke();
    }

    public bool TryGetText(string key, out string value)
    {
        value = null;
        return localizedText != null && key != null && localizedText.TryGetValue(key, out value);
    }
}
