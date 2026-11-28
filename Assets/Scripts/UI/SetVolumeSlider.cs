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
        CurrentSettingsData = Contorller.GetComponent<SettingsController>().CurrentSettingsData;
        _volumeChange = GetComponent<Slider>();
        if (CurrentSettingsData != null)
            _volumeChange.value = CurrentSettingsData.Volume;
        _volumeChange.onValueChanged.AddListener(value => OnVoumeChanged(value));
    }

    private void OnVoumeChanged(float value)
    {
        CurrentSettingsData.Volume = (int)value;
        if (audioSource != null) audioSource.volume = value / 10;
    }

    private void OnDestroy()
    {
        _volumeChange.onValueChanged.RemoveListener(OnVoumeChanged);
    }
}
