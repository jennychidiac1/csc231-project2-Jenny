using UnityEngine;

public class ChestEnding : MonoBehaviour
{
    [SerializeField] private string speakerName = "Narrator";
    [TextArea(2, 4)][SerializeField] private string[] endingLines;

    private bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (other.GetComponentInParent<PlayerHealth>() == null) return;
        if (DialogueManager.Instance == null || DialogueManager.Instance.IsActive) return;

        used = true;

        if (endingLines == null || endingLines.Length == 0)
        {
            EndScreens.Instance.ShowWin();   
            return;
        }

        DialogueManager.Instance.Show(speakerName, endingLines, () => EndScreens.Instance.ShowWin());
    }
}