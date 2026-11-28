using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetDifficultyToggles : MonoBehaviour
{
    public GameObject Contorller;
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből

    public GameObject Easy;
    public GameObject Medium;
    public GameObject Hard;

    private List<Toggle> _difficultyLevels = new List<Toggle>();

    private void Start()
    {
        _difficultyLevels.Add(Easy.GetComponent<Toggle>());
        _difficultyLevels.Add(Medium.GetComponent<Toggle>());
        _difficultyLevels.Add(Hard.GetComponent<Toggle>());

        SettingsController controller = Contorller != null ? Contorller.GetComponent<SettingsController>() : null;
        if (controller == null) controller = FindAnyObjectByType<SettingsController>();
        CurrentSettingsData = controller != null ? controller.CurrentSettingsData : SettingsController.LoadSavedSettings();
        for (int i = 0; i < 3; i++)
        {
            if (i == CurrentSettingsData.Difficulty) _difficultyLevels[i].isOn = true;
            else _difficultyLevels[i].isOn = false;
        }

        _difficultyLevels[0].onValueChanged.AddListener((value) => OnEasyChanged(value));
        _difficultyLevels[1].onValueChanged.AddListener((value) => OnMediumChanged(value));
        _difficultyLevels[2].onValueChanged.AddListener((value) => OnHardChanged(value));

    }

    private void OnEasyChanged(bool value)
    {
        if (value)
        {
            CurrentSettingsData.Difficulty = 0;
            //Logika
        }

    }

    private void OnMediumChanged(bool value)
    {
        if (value)
        {
            CurrentSettingsData.Difficulty = 1;
        }

    }
    private void OnHardChanged(bool value)
    {
        if (value)
        {
            CurrentSettingsData.Difficulty = 2;
        }

    }

    private void OnDestroy()
    {
        // Lambdát RemoveListener-rel nem lehet leszedni (és a Hard-nál véletlenül AddListener volt).
        foreach (Toggle t in _difficultyLevels)
            if (t != null) t.onValueChanged.RemoveAllListeners();
    }
}
