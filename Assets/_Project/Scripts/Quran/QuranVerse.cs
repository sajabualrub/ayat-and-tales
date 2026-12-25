using System.Collections.Generic;

namespace AyatTales.Quran
{
    /// <summary>
    /// One space-separated token of a verse. Pause marks (e.g. ۚ ۖ), the rub' el-hizb sign (۞) and the
    /// sajdah sign (۩) are tokens without letters; they are never hideable and have no word index.
    /// </summary>
    public readonly struct QuranToken
    {
        public QuranToken(string text, int wordIndex)
        {
            Text = text;
            WordIndex = wordIndex;
        }

        public string Text { get; }

        /// <summary>0-based index among the verse's real words, or -1 for a mark token.</summary>
        public int WordIndex { get; }

        public bool IsWord => WordIndex >= 0;
    }

    /// <summary>
    /// A verified verse. <see cref="Text"/> is an exact substring of the source line — characters are never
    /// changed. The only difference from the source line is that Tanzil's basmala prefix on verse 1 is excluded,
    /// because the basmala is not part of that verse.
    /// </summary>
    public sealed class QuranVerse
    {
        private readonly QuranToken[] tokens;
        private readonly string[] words;

        internal QuranVerse(VerseRef verseRef, string sourceLine, int textStart)
        {
            Ref = verseRef;
            SourceLine = sourceLine;
            HasBasmalaPrefix = textStart > 0;
            Text = textStart > 0 ? sourceLine.Substring(textStart) : sourceLine;

            var parts = Text.Split(' ');
            tokens = new QuranToken[parts.Length];
            var wordList = new List<string>(parts.Length);
            for (var i = 0; i < parts.Length; i++)
            {
                var isWord = QuranSkeleton.Of(parts[i]).Length > 0;
                tokens[i] = new QuranToken(parts[i], isWord ? wordList.Count : -1);
                if (isWord) wordList.Add(parts[i]);
            }
            words = wordList.ToArray();
        }

        public VerseRef Ref { get; }

        /// <summary>Verse text exactly as in the verified source (without Tanzil's basmala prefix).</summary>
        public string Text { get; }

        /// <summary>The complete source line, including the basmala prefix where present.</summary>
        public string SourceLine { get; }

        public bool HasBasmalaPrefix { get; }

        public IReadOnlyList<QuranToken> Tokens => tokens;

        public IReadOnlyList<string> Words => words;
    }

    public sealed class SurahInfo
    {
        public SurahInfo(int number, string arabicName, string transliteratedName, string englishName, int verseCount, bool isMeccan)
        {
            Number = number;
            ArabicName = arabicName;
            TransliteratedName = transliteratedName;
            EnglishName = englishName;
            VerseCount = verseCount;
            IsMeccan = isMeccan;
        }

        public int Number { get; }
        public string ArabicName { get; }
        public string TransliteratedName { get; }
        public string EnglishName { get; }
        public int VerseCount { get; }
        public bool IsMeccan { get; }
    }
}
