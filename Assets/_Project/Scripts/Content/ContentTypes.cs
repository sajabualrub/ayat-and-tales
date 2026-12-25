using System;
using AyatTales.Quran;
using UnityEngine;

namespace AyatTales.Content
{
    /// <summary>What a piece of educational content is based on. Shown to the player so the kinds are never mixed up.</summary>
    public enum ContentSourceType
    {
        /// <summary>Stated in the Quran. Requires at least one verse reference.</summary>
        Quran,
        /// <summary>From an authentic hadith. Requires a citation (collection and number).</summary>
        AuthenticHadith,
        /// <summary>A scholarly interpretation (tafsir). Requires a citation.</summary>
        Tafsir,
        /// <summary>An educational explanation written for the game, grounded in the cited sources.</summary>
        EducationalExplanation
    }

    public enum ReviewStatus
    {
        Draft,
        PendingScholarReview,
        Approved,
        Rejected
    }

    [Serializable]
    public struct LocalizedText
    {
        [TextArea(2, 6)] public string arabic;
        [TextArea(2, 6)] public string english;

        public LocalizedText(string arabic, string english)
        {
            this.arabic = arabic;
            this.english = english;
        }
    }

    /// <summary>A citation backing a piece of content.</summary>
    [Serializable]
    public struct SourceReference
    {
        public ContentSourceType type;

        [Tooltip("Quran: first verse of the cited passage.")]
        public VerseRef verse;

        [Tooltip("Quran: last ayah of the passage in the same surah, or 0 for a single verse.")]
        public int toAyah;

        [Tooltip("Hadith / tafsir: collection or book and number, e.g. \"Sahih al-Bukhari 3340\".")]
        public string citation;

        public static SourceReference Quran(int surah, int ayah, int toAyah = 0) =>
            new SourceReference { type = ContentSourceType.Quran, verse = new VerseRef(surah, ayah), toAyah = toAyah };

        public override string ToString() =>
            type == ContentSourceType.Quran
                ? (toAyah > verse.Ayah ? $"{verse}-{toAyah}" : verse.ToString())
                : $"{type}: {citation}";
    }

    /// <summary>Points at one word of a verified verse. Used for answer options so no Quranic word is ever typed by hand.</summary>
    [Serializable]
    public struct QuranWordRef
    {
        public VerseRef verse;

        [Tooltip("0-based index among the verse's words (pause marks are not counted).")]
        [Min(0)] public int wordIndex;

        public QuranWordRef(int surah, int ayah, int wordIndex)
        {
            verse = new VerseRef(surah, ayah);
            this.wordIndex = wordIndex;
        }

        public bool TryResolve(IQuranDatabase db, out string word)
        {
            word = null;
            if (!db.TryGetVerse(verse, out var v) || wordIndex < 0 || wordIndex >= v.Words.Count) return false;
            word = v.Words[wordIndex];
            return true;
        }

        public override string ToString() => $"{verse}#{wordIndex}";
    }

    [Serializable]
    public struct ContentReview
    {
        public ReviewStatus status;
        [Tooltip("Name of the qualified reviewer who approved the content.")]
        public string reviewer;
        [Tooltip("Review date, yyyy-MM-dd.")]
        public string reviewedOn;
        [TextArea(2, 8)] public string notes;
    }
}
