using UnityEngine;

public static class SaveManager
{
    private const string DAY_KEY = "CurrentUnlockedDay";
    
    public static void SaveCurrentDay(int dayIndex)
    {
        PlayerPrefs.SetInt(DAY_KEY, dayIndex);
        PlayerPrefs.Save();
        Debug.Log($"[SaveManager] Saved progression to Day {dayIndex + 1}");
    }
    
    public static int LoadCurrentDay()
    {
        int day = PlayerPrefs.GetInt(DAY_KEY, 0);
        Debug.Log($"[SaveManager] Loaded progression: Day {day + 1}");
        return day;
    }
    
    public static void ClearSaveData()
    {
        PlayerPrefs.DeleteKey(DAY_KEY);
        PlayerPrefs.Save();
        Debug.Log("[SaveManager] Save data cleared!");
    }
}
