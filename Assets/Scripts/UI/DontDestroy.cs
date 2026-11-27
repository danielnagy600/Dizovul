using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    [SerializeField] public GameObject _backgroundMusic;
    [SerializeField] public GameObject _NavigationManager;
    [SerializeField] public GameObject _settingsManager; 
    [SerializeField] public GameObject _localizationManager; 

    public void Awake()
    {
        DontDestroyOnLoad(_backgroundMusic);
        DontDestroyOnLoad(_NavigationManager);
        DontDestroyOnLoad(_settingsManager);
        DontDestroyOnLoad(_localizationManager);
    }
    public void Start()
    {
         GameObject[] _tmpMusic = GameObject.FindGameObjectsWithTag("BackgroundMusic");
        if (_tmpMusic.Length > 1)
        {
            Destroy(_backgroundMusic);
            Destroy(_NavigationManager);
            Destroy(_settingsManager);
            Destroy(_localizationManager);
        }

    }
}
