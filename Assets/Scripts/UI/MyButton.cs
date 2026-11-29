using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Threading.Tasks;

public abstract class MyButton : MonoBehaviour {
    private const float _duration = 0.3f;
    private const float _strength = 0.1f;
    private Button _button;

    private static NavigationController _manager;

    /// <summary>
    /// A NavigationController-t csak használatkor keressük meg (nem Awake-ben), így nem maradhat
    /// egy közben törölt duplikátumra mutató hivatkozás. Ha a jelenetet nem a Menu-ből indították
    /// és nincs NavigationController, létrehozunk egyet (nincs állapota, ezért ez biztonságos).
    /// </summary>
    protected NavigationController Manager {
        get {
            if (_manager == null) {
                _manager = FindAnyObjectByType<NavigationController>();
                if (_manager == null) {
                    GameObject go = new GameObject("NavigationManager (auto)");
                    _manager = go.AddComponent<NavigationController>();
                    DontDestroyOnLoad(go);
                }
            }
            return _manager;
        }
    }

    private void Awake() {
        _button = GetComponent<Button>();
    }

    private void Start() {
        _button.onClick.AddListener(OnClickAsync);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnClickAsync);
    }

    public Task<bool> ButtonAnimation()
    {
        var taskCompletionSource = new TaskCompletionSource<bool>();
        Tweener temp = _button.transform.DOShakeScale(_duration, _strength);
        temp.SetUpdate(true); // skálázatlan idő: megállított játékban (Esc-menü, Beállítások) is lefut

        temp.onComplete = () => taskCompletionSource.TrySetResult(true);
        temp.onKill = () => taskCompletionSource.TrySetResult(false);
        return taskCompletionSource.Task;
    }

    protected abstract void OnClickAsync();
}
