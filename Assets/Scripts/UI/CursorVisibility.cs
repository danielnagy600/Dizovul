using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Az egérkurzor láthatóságát egy helyen kezeli az egész játékban.
/// A kurzor csak akkor rejtett, ha éppen játszanak: a Game jelenet fut, és nincs nyitva
/// sem az Esc-menü (a "ShowMenu" címkéjű UIRendering), sem a rátöltött Settings jelenet,
/// és Dizovul még él és nem nyert (a halál- és győzelmi kép gombjaihoz kell a kurzor).
/// Minden más esetben (Menu, Settings, Loading, Esc-menü) látható és szabadon mozog.
/// Magától jön létre a játék indulásakor, a jelenetekbe nem kell felvenni.
/// </summary>
public class CursorVisibility : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("CursorVisibility (auto)");
        DontDestroyOnLoad(go);
        go.AddComponent<CursorVisibility>();
    }

    DizovulMovement player;

    void LateUpdate()
    {
        bool hide = IsGameplayRunning();
        Cursor.visible = !hide;
        Cursor.lockState = CursorLockMode.None; // a játék eddig sem zárolta a kurzort
    }

    bool IsGameplayRunning()
    {
        if (!SceneManager.GetSceneByName("Game").isLoaded) return false;
        if (SceneManager.GetSceneByName("Settings").isLoaded) return false;
        if (GameObject.FindGameObjectWithTag("ShowMenu") != null) return false;

        if (player == null) player = FindAnyObjectByType<DizovulMovement>();
        if (player != null && (player.IsDead || player.HasWon)) return false;
        return true;
    }
}
