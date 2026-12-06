using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[System.Serializable]
public class PotionEntry
{
    public string potionName;
    [TextArea(3, 8)] public string description;
}

public class BookMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [SerializeField] GameObject bookPanel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text pageText;
    [SerializeField] PlayerController player;
    [SerializeField] PotionEntry[] entries;

    int page;

    void Start()
    {
        IsOpen = false;
        bookPanel.SetActive(false);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.bKey.wasPressedThisFrame)
        {
            if (IsOpen) Close();
            else if (CanOpen()) Open();
        }
    }

    bool CanOpen()
    {
        if (Time.timeScale == 0f) return false;                      
        if (!player.canMove) return false;                             
        if (EndScreens.Instance != null && EndScreens.Instance.IsShowing) return false;
        return true;
    }

    public void Open()
    {
        IsOpen = true;
        bookPanel.SetActive(true);
        Time.timeScale = 0f;
        Show(page);
    }

    public void Close()
    {
        IsOpen = false;
        bookPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Next() { if (entries.Length > 0) Show((page + 1) % entries.Length); }
    public void Prev() { if (entries.Length > 0) Show((page - 1 + entries.Length) % entries.Length); }

    void Show(int index)
    {
        if (entries.Length == 0)
        {
            titleText.text = "";
            descriptionText.text = "";
            pageText.text = "";
            return;
        }
        page = Mathf.Clamp(index, 0, entries.Length - 1);
        titleText.text = entries[page].potionName;
        descriptionText.text = entries[page].description;
        pageText.text = (page + 1) + " / " + entries.Length;
    }
}