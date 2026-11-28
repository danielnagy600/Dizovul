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
        SettingsController settings = Contorller != null ? Contorller.GetComponent<SettingsController>() : null;
        if (settings == null)
        {
            Debug.LogWarning($"SetMuteToggle: a(z) '{name}' Contorller mezője üres, vagy nincs rajta SettingsController.", this);
            return;
        }
        CurrentSettingsData = settings.CurrentSettingsData;
        _muteToggle = GetComponent<Toggle>();
        if (CurrentSettingsData != null)
            _muteToggle.isOn = CurrentSettingsData.Mute;
        _muteToggle.onValueChanged.AddListener(OnMuteChanged); // metóduscsoport: az OnDestroy le tudja venni
    }

    private void OnMuteChanged(bool value)
    {
        if (CurrentSettingsData != null) CurrentSettingsData.Mute = value;
        if (audioSource != null) audioSource.mute = value;
    }

    private void OnDestroy()
    {
        if (_muteToggle != null) _muteToggle.onValueChanged.RemoveListener(OnMuteChanged);
    }
}
