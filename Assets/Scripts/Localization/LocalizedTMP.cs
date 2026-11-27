using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTMP : MonoBehaviour
{
    public string key;

    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        LocalizationManager.LanguageChanged += ChangeLanguage;
        ChangeLanguage();
    }

    private void Start()
    {
        // Ha a LocalizationManager ugyanebben a jelenetben később ébredt fel, itt már biztosan kész.
        ChangeLanguage();
    }

    private void OnDisable()
    {
        LocalizationManager.LanguageChanged -= ChangeLanguage;
    }

    public void ChangeLanguage()
    {
        LocalizationManager manager = LocalizationManager.instance;
        if (manager == null || !manager.IsLoaded)
            return; // Majd a LanguageChanged esemény frissíti.

        if (manager.TryGetText(key, out string value))
            _text.text = value;
        else
            Debug.LogWarning($"Hiányzó fordítási kulcs: '{key}' ({name})", this);
    }
}
