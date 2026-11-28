using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LanguageChangeDropdown : MonoBehaviour
{
    [System.NonSerialized] public SettingsData CurrentSettingsData; // futáskor töltődik be, nem a jelenetből
    private TMP_Dropdown _languageChangeDropdown;
    public GameObject Contorller;
    //private IEnumerator coroutine;

    private void Start()
    {
        CurrentSettingsData = Contorller.GetComponent<SettingsController>().CurrentSettingsData;
        _languageChangeDropdown = GetComponent<TMP_Dropdown>();
        if (CurrentSettingsData != null)
            _languageChangeDropdown.value = CurrentSettingsData.Language; ;
        _languageChangeDropdown.onValueChanged.AddListener(OnDropdownChanged);

    }

    private void OnDropdownChanged(int LanguageIndex)
    {
        CurrentSettingsData.Language = LanguageIndex;
        //coroutine = Wait(0.2f, LanguageIndex);
        //StartCoroutine(coroutine);
    }

    //private IEnumerator Wait(float waitTime,int LanguageIndex)
    //{
    //    yield return new WaitForSeconds(waitTime);
    //    ChangeLanguage(LanguageIndex);
    //}

    //public void ChangeLanguage(int LanguageIndex)
    //{
    //    switch (LanguageIndex)
    //    {
    //        case 0:
    //            LocalizationManager.instance.LoadLocalizedText("localizedText_en.jsn");
    //            break;
    //        case 1:
    //            LocalizationManager.instance.LoadLocalizedText("localizedText_de.jsn");
    //            break;
    //        case 2:
    //            LocalizationManager.instance.LoadLocalizedText("localizedText_hun.jsn");
    //            break;

    //    }
    //}





    private void OnDestroy()
    {
        _languageChangeDropdown.onValueChanged.RemoveListener(OnDropdownChanged);
    }
}
