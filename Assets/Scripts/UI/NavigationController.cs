using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class NavigationController : MonoBehaviour
{
    private const float MinLoadingScreenSeconds = 1.5f; // ennyi ideig biztosan látszik a töltőképernyő
    private static bool isLoadingGame;

    public void StartGame(){
        if (isLoadingGame) return;

        // A halálkép "Újra" gombja a mentési pontról folytat, minden más indítás új játék
        DizovulMovement player = FindAnyObjectByType<DizovulMovement>();
        if (player == null || !player.IsDead) Checkpoint.Clear();
        GamePause.Resume();

        // A töltést egy külön, jelenetváltást túlélő objektum végzi, mert a hívó gomb jelenete közben megszűnik
        GameObject loader = new GameObject("GameLoader (auto)");
        DontDestroyOnLoad(loader);
        NavigationController runner = loader.AddComponent<NavigationController>();
        runner.StartCoroutine(runner.LoadGameWithLoadingScreen());
    }

    // Előbb a Loading1 jelenik meg, a Game a háttérben töltődik, és csak akkor vált át, ha kész
    private IEnumerator LoadGameWithLoadingScreen()
    {
        isLoadingGame = true;
        try
        {
            AsyncOperation loading = SceneManager.LoadSceneAsync("Loading1", LoadSceneMode.Single);
            if (loading != null)
                while (!loading.isDone) yield return null;

            float shownAt = Time.unscaledTime;
            AsyncOperation game = SceneManager.LoadSceneAsync("Game", LoadSceneMode.Single);
            if (game == null) yield break;
            game.allowSceneActivation = false;

            while (game.progress < 0.9f || Time.unscaledTime - shownAt < MinLoadingScreenSeconds)
                yield return null;

            game.allowSceneActivation = true;
            while (!game.isDone) yield return null;
        }
        finally
        {
            isLoadingGame = false;
            Destroy(gameObject);
        }
    }

    public void ShowSettings()
    {
        if (SceneManager.GetSceneByName("Menu").IsValid()){
            SceneManager.LoadSceneAsync("Settings");
        }
        else
        {
            if (GamePause.IsSettingsOpen) return;
            GamePause.Pause(); // játék közben a Beállítások alatt álljon a játék
            AsyncOperation op = SceneManager.LoadSceneAsync("Settings", LoadSceneMode.Additive);
            if (op != null) op.completed += _ => DisableDuplicatesInSettings();
        }
    }

    /// <summary>
    /// Játék közben a Settings additívan töltődik rá a Game-re. A Settings saját kamerájának
    /// AudioListenere és az EventSystemje ilyenkor duplikátum ("2 audio listeners / 2 event systems"),
    /// ezért ezeket a Settings jelenetben kikapcsoljuk.
    /// </summary>
    private static void DisableDuplicatesInSettings()
    {
        Scene settings = SceneManager.GetSceneByName("Settings");
        if (!settings.IsValid()) return;

        foreach (GameObject root in settings.GetRootGameObjects())
        {
            foreach (AudioListener l in root.GetComponentsInChildren<AudioListener>(true))
                l.enabled = false;
            foreach (UnityEngine.EventSystems.EventSystem es in root.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true))
                if (es != UnityEngine.EventSystems.EventSystem.current || FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Length > 1)
                    es.enabled = false;
        }
    }

    public void Back(){
        if (SceneManager.GetSceneByName("Game").isLoaded && GamePause.IsSettingsOpen){
            // Játék közben: csak a Beállításokat zárjuk be, a pálya és az előrehaladás megmarad
            SceneManager.UnloadSceneAsync("Settings");
            if (!GamePause.IsEscMenuOpen) GamePause.Resume(); // ha az Esc-menüből jött, az marad nyitva, megállítva
        }
        else SceneManager.LoadSceneAsync("Menu", LoadSceneMode.Single);
    }

    public void GotoMenu()
    {
        Checkpoint.Clear();
        GamePause.Resume();
        SceneManager.LoadSceneAsync("Menu", LoadSceneMode.Single);
    }

    public void ContinurPlay(){
        GameObject UIRendering = GameObject.FindGameObjectWithTag("ShowMenu");
        if (UIRendering != null) Destroy(UIRendering);
        GamePause.Resume();
    }
    
    public void Exit(){
        Application.Quit();
    }

}
