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
        else SceneManager.LoadSceneAsync("Settings", LoadSceneMode.Additive);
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
