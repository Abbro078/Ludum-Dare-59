#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adds a custom "Tools > Save Data" menu to the Unity Editor, 
/// allowing you to easily wipe or modify your saved progression.
/// </summary>
public class SaveManagerEditor : EditorWindow
{
    [MenuItem("Tools/Save Data/Clear All Data")]
    public static void ClearSaveData()
    {
        SaveManager.ClearSaveData();
        Debug.Log("<b>[SaveManagerEditor]</b> Successfully wiped all PlayerPrefs save data.");
    }

    [MenuItem("Tools/Save Data/Unlock All Days")]
    public static void UnlockAllDays()
    {
        // Sets the save data to Day 99 (virtually unlocking everything)
        SaveManager.SaveCurrentDay(99);
        Debug.Log("<b>[SaveManagerEditor]</b> Successfully set save progression to max.");
    }
}
#endif
