#if UNITY_EDITOR
using BreadBowl;
using BreadBowl.Levels;
using UnityEditor;
using UnityEngine;

public static class ProgressDebugMenu
{
    [MenuItem("BreadBowl/Progress/Complete All Levels")]
    private static void CompleteAll() => SetAll(true);

    [MenuItem("BreadBowl/Progress/Reset All Levels")]
    private static void ResetAll() => SetAll(false);

    private static void SetAll(bool completed)
    {
        var levelNames = GameController.GetLevelNames();
        if (levelNames.Count != GameController.LevelCount)
        {
            Debug.LogWarning($"Found {levelNames.Count} levels; " +
                "expected {GameController.LevelCount}. No progress was changed.");
            return;
        }
        
        if (completed)
        {
            foreach (string levelName in levelNames)
                LevelProgress.RecordCompletion(levelName, 100, null);
        }
        else
        {
            foreach (string levelName in levelNames)
                LevelProgress.RemoveCompletion(levelName);
            GameController.ResetCredits();
        }

        Debug.Log($"Set {levelNames.Count} levels to completed = {completed}");
    }
}
#endif
