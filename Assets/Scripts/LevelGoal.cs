using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] int thisLevelNumber = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        SaveSystem.UnlockLevel(thisLevelNumber + 1);
        EndScreens.Instance.ShowWin();
    }
}