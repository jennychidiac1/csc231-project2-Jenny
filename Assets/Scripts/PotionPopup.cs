using System.Collections;
using TMPro;
using UnityEngine;

public class PotionPopup : MonoBehaviour
{
    [SerializeField] TMP_Text popupText;
    [SerializeField] float showSeconds = 2f;

    public Color correctColor = new Color(0.25f, 0.85f, 0.3f); 
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f);   

    Coroutine hideRoutine;

    void Awake()
    {
        popupText.gameObject.SetActive(false);
    }

    public void Show(string potionName, bool correct)
    {
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        popupText.text = potionName;
        popupText.color = correct ? correctColor : wrongColor;
        popupText.gameObject.SetActive(true);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(showSeconds); 
        popupText.gameObject.SetActive(false);
    }
}