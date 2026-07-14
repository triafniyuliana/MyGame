using UnityEngine;

public static class LevelProgress
{
    private const string KEY = "HighestCompletedLevel";

    // Panggil ini pas player MENANG / selesaikan sebuah level
    public static void CompleteLevel(int levelIndex)
    {
        if (levelIndex > GetHighestCompleted())
        {
            PlayerPrefs.SetInt(KEY, levelIndex);
            PlayerPrefs.Save();
        }
    }

    public static int GetHighestCompleted()
    {
        return PlayerPrefs.GetInt(KEY, 0); // 0 = belum ada yang selesai
    }

    // Level 1 selalu boleh main. Level N boleh kalau level N-1 sudah selesai.
    public static bool IsUnlocked(int levelIndex)
    {
        if (levelIndex <= 1) return true;
        return GetHighestCompleted() >= levelIndex - 1;
    }
}