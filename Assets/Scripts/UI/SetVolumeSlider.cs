using UnityEngine;
using UnityEngine.UI;

public class SetVolumeSlider : MonoBehaviour
{
    public GameObject Contorller;
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből

    private Slider _volumeChange;


    private void Start()
    {
        SettingsController settings = Contorller != null ? Contorller.GetComponent<SettingsController>() : null;
        if (settings == null)
        {
            Debug.LogWarning($"SetVolumeSlider: a(z) '{name}' Contorller mezője üres, vagy nincs rajta SettingsController.", this);
            return;
        }
        CurrentSettingsData = settings.CurrentSettingsData;
        _volumeChange = GetComponent<Slider>();
        if (CurrentSettingsData != null)
            _volumeChange.value = CurrentSettingsData.Volume;
        _volumeChange.onValueChanged.AddListener(OnVoumeChanged); // metóduscsoport: az OnDestroy le tudja venni
    }

    private void OnVoumeChanged(float value)
    {
        if (CurrentSettingsData == null) return;
        CurrentSettingsData.Volume = Mathf.RoundToInt(value);
        // Az egész játék hangereje (AudioListener), nem egy véletlenszerű AudioSource
        SettingsController.ApplyAudio(CurrentSettingsData.Volume, CurrentSettingsData.Mute);
    }

    private void OnDestroy()
    {
        if (_volumeChange != null) _volumeChange.onValueChanged.RemoveListener(OnVoumeChanged);
    }
}
