using UnityEngine;

public static class SaveSystem
{
    const string UnlockedKey = "UnlockedLevel";

    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(UnlockedKey, 1); 
    }

    public static void UnlockLevel(int level)
    {
        level = Mathf.Min(level, 3); 
        if (level > GetUnlockedLevel())
        {
            PlayerPrefs.SetInt(UnlockedKey, level);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        PlayerPrefs.Save();
    }
}