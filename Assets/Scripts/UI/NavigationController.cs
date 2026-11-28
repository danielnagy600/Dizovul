using UnityEngine;
using UnityEngine.SceneManagement;


public class NavigationController : MonoBehaviour
{
    public void StartGame(){
        SceneManager.LoadSceneAsync("Loading1");
        SceneManager.LoadSceneAsync("Game");
    }

    public void ShowSettings()
    {
        if (SceneManager.GetSceneByName("Menu").IsValid()){
            SceneManager.LoadSceneAsync("Settings");
        }
        else
        {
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
                if (es != UnityEngine.EventSystems.EventSystem.current || FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None).Length > 1)
                    es.enabled = false;
        }
    }

    public void Back(){
        if (SceneManager.GetSceneByName("Game").IsValid()){
            SceneManager.LoadSceneAsync("Game");
        }
        else SceneManager.LoadSceneAsync("Menu", LoadSceneMode.Single);
    }

    public void GotoMenu()
    {
         SceneManager.LoadSceneAsync("Menu", LoadSceneMode.Single);
    }

    public void ContinurPlay(){
        GameObject UIRendering = GameObject.FindGameObjectWithTag("ShowMenu");
        Destroy(UIRendering);
    }
    
    public void Exit(){
        Application.Quit();
    }

}
