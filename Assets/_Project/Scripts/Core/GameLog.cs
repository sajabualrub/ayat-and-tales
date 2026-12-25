using UnityEngine;

namespace AyatTales.Core
{
    /// <summary>
    /// Single entry point for logging so every message carries a subsystem tag
    /// and verbose logs can be stripped from release builds.
    /// </summary>
    public static class GameLog
    {
        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        public static void Info(string tag, string message) => Debug.Log($"[{tag}] {message}");

        public static void Warn(string tag, string message) => Debug.LogWarning($"[{tag}] {message}");

        public static void Error(string tag, string message) => Debug.LogError($"[{tag}] {message}");
    }
}
