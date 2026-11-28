using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetMuteToggle : MonoBehaviour
{
    public GameObject Contorller;
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből
    private Toggle _muteToggle;
    AudioSource audioSource;


    private void Start()
    {
        audioSource = FindAnyObjectByType<AudioSource>();
        CurrentSettingsData = Contorller.GetComponent<SettingsController>().CurrentSettingsData;
        _muteToggle = GetComponent<Toggle>();
        if (CurrentSettingsData != null)
            _muteToggle.isOn = CurrentSettingsData.Mute; ;
        _muteToggle.onValueChanged.AddListener((value) =>OnMuteChanged(value));
    }

    private void OnMuteChanged(bool value)
    {
        CurrentSettingsData.Mute = value;
        if (audioSource != null) audioSource.mute = value;
    }

    private void OnDestroy()
    {
        _muteToggle.onValueChanged.RemoveListener(OnMuteChanged);
    }
}
