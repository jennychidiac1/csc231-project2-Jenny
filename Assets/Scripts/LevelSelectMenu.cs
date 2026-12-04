using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectMenu : MonoBehaviour
{
    [SerializeField] Button[] levelButtons;
    [SerializeField] GameObject[] lockIcons;
    [SerializeField] string[] sceneNames = { "Level1", "Level2", "Level3" };

    void Start() { Refresh(); }

    void Refresh()
    {
        int unlocked = SaveSystem.GetUnlockedLevel();
        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isUnlocked = (i + 1) <= unlocked;
            levelButtons[i].interactable = isUnlocked;
            if (i < lockIcons.Length) lockIcons[i].SetActive(!isUnlocked);
        }
    }

    public void LoadLevel(int index) { SceneManager.LoadScene(sceneNames[index]); }
    public void OnBack() { SceneManager.LoadScene("MainMenu"); }
    public void OnResetProgress() { SaveSystem.ResetProgress(); Refresh(); }
}