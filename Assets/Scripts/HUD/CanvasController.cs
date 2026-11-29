using System.Collections;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    public GameObject startPicture; // Inspectorban beállítható; ha üres, név szerint keresi
    public float ShowSeconds = 5f;

    void Start()
    {
        if (startPicture == null) startPicture = GameObject.Find("StartInfoCanvasDialog");
        if (startPicture == null)
        {
            Debug.LogWarning("CanvasController: nem található a \"StartInfoCanvasDialog\" kezdő üzenet.", this);
            return;
        }

        // Mentési pontról újraindulva a kezdő üzenet már nem kell
        if (Checkpoint.HasPosition) { startPicture.SetActive(false); return; }

        StartCoroutine(StartInfo());
    }

    private IEnumerator StartInfo()
    {
        yield return new WaitForSeconds(ShowSeconds);
        if (startPicture != null) startPicture.SetActive(false);
    }
}
