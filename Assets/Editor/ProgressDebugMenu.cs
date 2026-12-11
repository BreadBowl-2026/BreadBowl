// #if UNITY_EDITOR
// using System.Collections.Generic;
// using System.IO;
// using BreadBowl.Levels;
// using UnityEditor;
// using UnityEngine;

// public static class ProgressDebugMenu
// {
//     private static readonly string[] NonLevelScenes = { "MainMenu", "EndCredits" };

//     [MenuItem("BreadBowl/Progress/Complete All Levels")]
//     private static void CompleteAll() => SetAll(true);

//     [MenuItem("BreadBowl/Progress/Reset All Levels")]
//     private static void ResetAll() => SetAll(false);

//     private static void SetAll(bool completed)
//     {
//         List<string> levels = GetLevelNames();

//         foreach (string name in levels)
//         {
//             Debug.Log($"Setting level {name} to completed = {completed}");
//             LevelProgress.SetCompleted(name, completed);
//         }


        
//         Debug.Log($"Set {levels.Count} levels to completed = {completed}");
//     }

//     private static List<string> GetLevelNames()
//     {
//         List<string> names = new List<string>();

//         foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
//         {
//             string name = Path.GetFileNameWithoutExtension(scene.path);

//             if (System.Array.IndexOf(NonLevelScenes, name) < 0)
//             {
//                 names.Add(name);
//             }
//         }

//         return names;
//     }
// }
// #endif


using System;
using UnityEngine;

namespace BreadBowl.Levels
{
    public static class LevelProgress
    {
        private const string FewestAttemptsKey = "fewestAttempts.";
        private const string ClearedWithKey = "clearedWith.";
        private const string CompletedKey = "completed.";

        public static bool IsCompleted(string sceneName)
        {
            // Existing saves used a best-attempts record as the completion flag.
            int legacyValue = PlayerPrefs.HasKey(FewestAttemptsKey + sceneName) ? 1 : 0;
            return PlayerPrefs.GetInt(CompletedKey + sceneName, legacyValue) == 1;
        }

        public static int FewestAttempts(string sceneName)
        {
            return PlayerPrefs.GetInt(FewestAttemptsKey + sceneName, 0);
        }

        public static bool IsCompletedWith(string sceneName, BreadShape shape)
        {
            return shape != null && IsCompleted(sceneName) && PlayerPrefs.HasKey(ShapeKey(sceneName, shape));
        }

        // Optionally grants the selected bread badge without inventing an attempt score.
        public static void SetCompleted(string sceneName, bool completed, BreadShape shape = null)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
                throw new ArgumentException("A level scene name is required.", nameof(sceneName));

            PlayerPrefs.SetInt(CompletedKey + sceneName, completed ? 1 : 0);
            if (shape != null)
            {
                string key = ShapeKey(sceneName, shape);
                if (completed)
                    PlayerPrefs.SetInt(key, 1);
                else
                    PlayerPrefs.DeleteKey(key);
            }
            PlayerPrefs.Save();
        }

        public static void RecordCompletion(string sceneName, int attempts, BreadShape shape)
        {
            if (shape != null)
            {
                PlayerPrefs.SetInt(ShapeKey(sceneName, shape), 1);
            }

            // Check the record itself: a cheat completion may have no attempts yet.
            if (!PlayerPrefs.HasKey(FewestAttemptsKey + sceneName) || attempts < FewestAttempts(sceneName))
            {
                PlayerPrefs.SetInt(FewestAttemptsKey + sceneName, attempts);
            }

            PlayerPrefs.SetInt(CompletedKey + sceneName, 1);
            PlayerPrefs.Save();
        }

        private static string ShapeKey(string sceneName, BreadShape shape)
        {
            return ClearedWithKey + sceneName + "." + shape.name;
        }
    }
}
