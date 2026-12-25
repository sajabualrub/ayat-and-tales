using System;
using System.Collections.Generic;
using UnityEngine;

namespace AyatTales.Quran
{
    /// <summary>
    /// Points the game at the verified Quran source files and holds the reviewer blocklist.
    /// A verse on the blocklist is never shown, regardless of what the automated checks say.
    /// </summary>
    [CreateAssetMenu(menuName = "Ayat & Tales/Quran Data Config", fileName = "QuranDataConfig")]
    public sealed class QuranDataConfig : ScriptableObject
    {
        [Serializable]
        public struct BlockedVerse
        {
            public VerseRef verse;
            [Tooltip("Why this verse is withheld, and who decided it.")]
            public string reason;
        }

        [Tooltip("Tanzil Uthmani text, unmodified (Content/Quran/Source/quran-uthmani.txt).")]
        public TextAsset quranText;

        [Tooltip("Tanzil metadata, unmodified (Content/Quran/Source/quran-data.xml).")]
        public TextAsset metadata;

        public List<BlockedVerse> blockedVerses = new List<BlockedVerse>();

        public QuranDatabase Load()
        {
            var blocked = new Dictionary<VerseRef, string>();
            foreach (var entry in blockedVerses) blocked[entry.verse] = entry.reason;
            return QuranDatabase.Load(
                quranText != null ? quranText.bytes : null,
                metadata != null ? metadata.bytes : null,
                blocked);
        }
    }
}
