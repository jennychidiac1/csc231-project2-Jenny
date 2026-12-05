using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    void OnEnable()
    {
      
        musicSlider.SetValueWithoutNotify(VolumeSettings.GetMusic());
        sfxSlider.SetValueWithoutNotify(VolumeSettings.GetSfx());
    }

    public void OnMusicChanged(float value) { VolumeSettings.SetMusic(value); }
    public void OnSfxChanged(float value) { VolumeSettings.SetSfx(value); }
    public void OnClose() { gameObject.SetActive(false); }
}