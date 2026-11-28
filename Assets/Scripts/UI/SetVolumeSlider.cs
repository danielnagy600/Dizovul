using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetVolumeSlider : MonoBehaviour
{
    public GameObject Contorller;
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből

    private Slider _volumeChange;
    AudioSource audioSource;


    private void Start()
    {
        audioSource = FindAnyObjectByType<AudioSource>();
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
        if (CurrentSettingsData != null) CurrentSettingsData.Volume = (int)value;
        if (audioSource != null) audioSource.volume = value / 10;
    }

    private void OnDestroy()
    {
        if (_volumeChange != null) _volumeChange.onValueChanged.RemoveListener(OnVoumeChanged);
    }
}
