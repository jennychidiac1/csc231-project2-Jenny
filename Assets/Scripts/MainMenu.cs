using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject quitButton;

    void Start()
    {
#if UNITY_WEBGL
        if (quitButton != null) quitButton.SetActive(false); // Quit does nothing in a browser
#endif
    }

    public void OnPlay() { SceneManager.LoadScene("LevelSelect"); }
    public void OnQuit() { Application.Quit(); }
}