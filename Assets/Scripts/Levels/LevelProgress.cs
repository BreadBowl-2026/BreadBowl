using UnityEngine;

namespace BreadBowl.Levels
{
    public static class LevelProgress
    {
        private const string FewestAttemptsKey = "fewestAttempts.";
        private const string ClearedWithKey = "clearedWith.";

        public static bool IsCompleted(string sceneName)
        {
            return PlayerPrefs.HasKey(FewestAttemptsKey + sceneName);
        }

        public static int FewestAttempts(string sceneName)
        {
            return PlayerPrefs.GetInt(FewestAttemptsKey + sceneName, 0);
        }

        public static bool IsCompletedWith(string sceneName, BreadShape shape)
        {
            return PlayerPrefs.HasKey(ShapeKey(sceneName, shape));
        }

        public static void RecordCompletion(string sceneName, int attempts, BreadShape shape)
        {
            if (shape != null)
            {
                PlayerPrefs.SetInt(ShapeKey(sceneName, shape), 1);
            }

            if (!IsCompleted(sceneName) || attempts < FewestAttempts(sceneName))
            {
                PlayerPrefs.SetInt(FewestAttemptsKey + sceneName, attempts);
            }

            PlayerPrefs.Save();
        }

        private static string ShapeKey(string sceneName, BreadShape shape)
        {
            return ClearedWithKey + sceneName + "." + shape.name;
        }
    }
}