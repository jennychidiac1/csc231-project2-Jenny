using UnityEngine;
using UnityEngine.Audio;

public static class VolumeSettings
{
    const string MusicKey = "MusicVol";
    const string SfxKey = "SfxVol";

    static AudioMixer Mixer => Resources.Load<AudioMixer>("MainMixer");

    public static float GetMusic() { return PlayerPrefs.GetFloat(MusicKey, 0.75f); }
    public static float GetSfx() { return PlayerPrefs.GetFloat(SfxKey, 0.75f); }

    public static void SetMusic(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        Mixer.SetFloat("MusicVolume", ToDecibels(value));
    }

    public static void SetSfx(float value)
    {
        PlayerPrefs.SetFloat(SfxKey, value);
        Mixer.SetFloat("SFXVolume", ToDecibels(value));
    }

    // Mixers use decibels (a log scale); sliders are linear 0 to 1.
    static float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplySavedVolumes()
    {
        SetMusic(GetMusic());
        SetSfx(GetSfx());
    }
}
