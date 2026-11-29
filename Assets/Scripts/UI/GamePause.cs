using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A játék megállítása: amíg nyitva van az Esc-menü vagy a játék fölé töltött Beállítások,
/// Time.timeScale = 0, így az ellenségek, lövedékek és csapdák is állnak.
/// A menük gombjai (DOTween) és a töltőképernyő skálázatlan időt használnak, ezért működnek.
/// </summary>
public static class GamePause
{
    public static bool IsPaused => Time.timeScale == 0f;
    public static bool IsSettingsOpen => SceneManager.GetSceneByName("Settings").isLoaded;
    public static bool IsEscMenuOpen => GameObject.FindGameObjectWithTag("ShowMenu") != null;

    public static void Pause() { Time.timeScale = 0f; }
    public static void Resume() { Time.timeScale = 1f; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Init()
    {
        Time.timeScale = 1f;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Biztonsági háló: új jelenet (Menu, Loading1, Game újraindítás) soha ne induljon megállítva.
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) Resume();
    }
}
