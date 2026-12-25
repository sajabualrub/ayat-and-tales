using AyatTales.Quran;
using UnityEditor;

namespace AyatTales.Tests
{
    internal static class QuranTestData
    {
        public const string ConfigPath = "Assets/_Project/Content/Quran/QuranDataConfig.asset";
        public const string QpcSkeletonHashesPath = "Assets/_Project/Content/Quran/Verification/qpc-skeleton-sha256.txt";

        private static QuranDatabase cached;

        public static QuranDataConfig Config => AssetDatabase.LoadAssetAtPath<QuranDataConfig>(ConfigPath);

        /// <summary>The database exactly as the game loads it (with the reviewer blocklist).</summary>
        public static QuranDatabase Database => cached ?? (cached = Config.Load());

        /// <summary>The database without the reviewer blocklist, for checks that must cover every verse.</summary>
        public static QuranDatabase LoadUnfiltered() => QuranDatabase.Load(Config.quranText.bytes, Config.metadata.bytes, null);
    }
}
