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
        var levels = GameController.GetLevelNames();
        if (levels.Count != GameController.LevelCount)
        {
            Debug.LogWarning($"Found {levels.Count} levels; expected {GameController.LevelCount}. No progress was changed.");
            return;
        }

        foreach (string name in levels)
            LevelProgress.SetCompleted(name, completed);

        if (!completed) GameController.ResetCredits();
        Debug.Log($"Set {levels.Count} levels to completed = {completed}");
    }
}
#endif
