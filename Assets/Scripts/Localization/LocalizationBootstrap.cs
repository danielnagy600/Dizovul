using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Ha a játékot nem a Menu-ből indítják (pl. az Editorban közvetlenül a Game scene-en nyomnak Play-t),
/// akkor nincs LocalizationManager, mert az a Menu-ben jön létre és DontDestroyOnLoad-dal megy tovább.
/// Ilyenkor itt létrehozunk egyet, hogy a fordított szövegek (pl. a csapda-leírások) működjenek.
/// </summary>
public static class LocalizationBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureLocalizationManager()
    {
        if (LocalizationManager.instance != null) return;
        if (SceneManager.GetActiveScene().name == "Menu") return; // a Menu a sajátját hozza

        GameObject go = new GameObject("LocalizationManager (auto)");
        go.AddComponent<LocalizationManager>(); // Awake: DontDestroyOnLoad + a mentett nyelv betöltése
    }
}
