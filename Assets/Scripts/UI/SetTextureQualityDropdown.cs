using UnityEngine;
using TMPro;


public class SetTextureQualityDropdown : MonoBehaviour
{
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből
    private TMP_Dropdown _textureQualityDropdown;
    public GameObject Contorller;

    private void Start()
    {
        SettingsController settings = Contorller != null ? Contorller.GetComponent<SettingsController>() : null;
        if (settings == null)
        {
            Debug.LogWarning($"SetTextureQualityDropdown: a(z) '{name}' Contorller mezője üres, vagy nincs rajta SettingsController.", this);
            return;
        }
        CurrentSettingsData = settings.CurrentSettingsData;
        _textureQualityDropdown = GetComponent<TMP_Dropdown>();
        if (CurrentSettingsData != null)
            _textureQualityDropdown.value = CurrentSettingsData.GraphicalQualityLevel;
        _textureQualityDropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    private void OnDropdownChanged(int QualityLevel)
    {
        if (CurrentSettingsData != null) CurrentSettingsData.GraphicalQualityLevel = QualityLevel;
        SettingsController.ApplyQuality(QualityLevel);
    }

    private void OnDestroy()
    {
        if (_textureQualityDropdown != null) _textureQualityDropdown.onValueChanged.RemoveListener(OnDropdownChanged);
    }
}
