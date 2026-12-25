using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using AyatTales.Core;

namespace AyatTales.Quran
{
    public enum QuranDatabaseStatus
    {
        /// <summary>Source verified; verses not on the blocked list may be shown.</summary>
        Verified,
        /// <summary>Source failed verification; no verse may be shown.</summary>
        Rejected
    }

    public interface IQuranDatabase
    {
        QuranDatabaseStatus Status { get; }

        /// <summary>Returns a verse only if the whole source is verified and the verse itself is not blocked.</summary>
        bool TryGetVerse(VerseRef verseRef, out QuranVerse verse);

        bool TryGetSurah(int surahNumber, out SurahInfo surah);

        bool IsBlocked(VerseRef verseRef, out string reason);
    }

    /// <summary>
    /// The only source of displayed Quranic text. Loading is fail-closed: if any whole-file check fails the
    /// database is <see cref="QuranDatabaseStatus.Rejected"/> and returns nothing; if a single verse fails,
    /// only that verse is withheld.
    /// </summary>
    public sealed class QuranDatabase : IQuranDatabase
    {
        private const string LogTag = "Quran";

        private readonly Dictionary<VerseRef, QuranVerse> verses = new Dictionary<VerseRef, QuranVerse>();
        private readonly Dictionary<int, SurahInfo> surahs = new Dictionary<int, SurahInfo>();
        private readonly Dictionary<VerseRef, string> blocked = new Dictionary<VerseRef, string>();
        private readonly List<string> errors = new List<string>();

        private QuranDatabase() { }

        public QuranDatabaseStatus Status { get; private set; } = QuranDatabaseStatus.Rejected;

        /// <summary>Whole-file problems that caused rejection.</summary>
        public IReadOnlyList<string> Errors => errors;

        /// <summary>Verses withheld, with the reason for each.</summary>
        public IReadOnlyDictionary<VerseRef, string> BlockedVerses => blocked;

        public int AvailableVerseCount => Status == QuranDatabaseStatus.Verified ? verses.Count - blocked.Count : 0;

        public bool TryGetVerse(VerseRef verseRef, out QuranVerse verse)
        {
            verse = null;
            if (Status != QuranDatabaseStatus.Verified || blocked.ContainsKey(verseRef)) return false;
            return verses.TryGetValue(verseRef, out verse);
        }

        public bool TryGetSurah(int surahNumber, out SurahInfo surah)
        {
            surah = null;
            return Status == QuranDatabaseStatus.Verified && surahs.TryGetValue(surahNumber, out surah);
        }

        public bool IsBlocked(VerseRef verseRef, out string reason) => blocked.TryGetValue(verseRef, out reason);

        public static QuranDatabase Load(byte[] textBytes, byte[] metadataBytes, IReadOnlyDictionary<VerseRef, string> reviewerBlocklist)
        {
            var db = new QuranDatabase();
            try
            {
                if (db.VerifyChecksums(textBytes, metadataBytes) && db.ParseMetadata(metadataBytes) && db.ParseText(textBytes))
                {
                    if (reviewerBlocklist != null)
                        foreach (var entry in reviewerBlocklist)
                            db.Block(entry.Key, "Reviewer: " + entry.Value);
                    db.Status = QuranDatabaseStatus.Verified;
                }
            }
            catch (Exception e)
            {
                db.Reject("Unexpected error while loading: " + e.Message);
            }

            if (db.Status == QuranDatabaseStatus.Verified)
                GameLog.Info(LogTag, $"Verified {db.verses.Count} verses, {db.blocked.Count} withheld.");
            else
                GameLog.Error(LogTag, "Quran data REJECTED, no verse will be shown: " + string.Join(" | ", db.errors));
            return db;
        }

        private bool VerifyChecksums(byte[] textBytes, byte[] metadataBytes)
        {
            if (textBytes == null || metadataBytes == null) return Reject("Quran source files are missing.");
            if (QuranIntegrity.Sha256Hex(textBytes) != QuranIntegrity.ExpectedTextSha256)
                return Reject("Quran text checksum does not match the verified source.");
            if (QuranIntegrity.Sha256Hex(metadataBytes) != QuranIntegrity.ExpectedMetadataSha256)
                return Reject("Quran metadata checksum does not match the verified source.");
            return true;
        }

        private bool ParseMetadata(byte[] metadataBytes)
        {
            var doc = new XmlDocument();
            using (var stream = new MemoryStream(metadataBytes)) doc.Load(stream);
            var nodes = doc.SelectNodes("/quran/suras/sura");
            if (nodes == null || nodes.Count != QuranIntegrity.SurahCount)
                return Reject($"Metadata lists {nodes?.Count ?? 0} surahs, expected {QuranIntegrity.SurahCount}.");

            foreach (XmlElement node in nodes)
            {
                var number = int.Parse(node.GetAttribute("index"));
                var count = int.Parse(node.GetAttribute("ayas"));
                if (number < 1 || number > QuranIntegrity.SurahCount || surahs.ContainsKey(number))
                    return Reject($"Metadata has an invalid or duplicate surah index {number}.");
                if (count != QuranIntegrity.VersesPerSurah[number - 1])
                    return Reject($"Metadata verse count for surah {number} is {count}, expected {QuranIntegrity.VersesPerSurah[number - 1]}.");
                var name = node.GetAttribute("name");
                if (string.IsNullOrWhiteSpace(name)) return Reject($"Metadata has no Arabic name for surah {number}.");
                surahs[number] = new SurahInfo(number, name, node.GetAttribute("tname"), node.GetAttribute("ename"),
                    count, node.GetAttribute("type") == "Meccan");
            }
            return true;
        }

        private bool ParseText(byte[] textBytes)
        {
            string content;
            try
            {
                content = new UTF8Encoding(false, true).GetString(textBytes);
            }
            catch (ArgumentException)
            {
                return Reject("Quran text is not valid UTF-8.");
            }

            int expectedSurah = 1, expectedAyah = 1;
            foreach (var rawLine in content.Split('\n'))
            {
                var line = rawLine.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;

                var first = line.IndexOf('|');
                var second = first < 0 ? -1 : line.IndexOf('|', first + 1);
                if (second < 0 || !int.TryParse(line.Substring(0, first), out var s) ||
                    !int.TryParse(line.Substring(first + 1, second - first - 1), out var a))
                    return Reject("Malformed line in Quran text: " + Truncate(line));

                if (s != expectedSurah || a != expectedAyah)
                    return Reject($"Verse order broken: found {s}:{a}, expected {expectedSurah}:{expectedAyah}.");

                AddVerse(new VerseRef(s, a), line.Substring(second + 1));

                if (a == QuranIntegrity.VersesPerSurah[s - 1]) { expectedSurah++; expectedAyah = 1; }
                else expectedAyah++;
            }

            if (verses.Count != QuranIntegrity.TotalVerseCount)
                return Reject($"Quran text has {verses.Count} verses, expected {QuranIntegrity.TotalVerseCount}.");
            return true;
        }

        private void AddVerse(VerseRef verseRef, string text)
        {
            var textStart = 0;
            if (verseRef.Ayah == 1 && QuranIntegrity.SurahHasBasmalaPrefix(verseRef.Surah))
            {
                textStart = IndexAfterWords(text, 4);
                if (textStart <= 0 || QuranSkeleton.Of(text.Substring(0, textStart)) != QuranIntegrity.BasmalaSkeleton)
                {
                    textStart = 0;
                    Block(verseRef, "Expected basmala prefix was not found.");
                }
            }

            var verse = new QuranVerse(verseRef, text, textStart);
            verses[verseRef] = verse;

            if (verse.Text.Trim().Length == 0 || verse.Words.Count == 0)
                Block(verseRef, "Verse text is empty.");
            else if (!QuranIntegrity.ContainsOnlyAllowedChars(text, out var bad))
                Block(verseRef, $"Unexpected character U+{(int)bad:X4}.");
            else if (text != text.Trim() || text.Contains("  "))
                Block(verseRef, "Unexpected spacing.");
        }

        /// <summary>Index of the first character after <paramref name="wordCount"/> space-separated words, or -1.</summary>
        private static int IndexAfterWords(string text, int wordCount)
        {
            var index = -1;
            for (var i = 0; i < wordCount; i++)
            {
                index = text.IndexOf(' ', index + 1);
                if (index < 0) return -1;
            }
            return index + 1;
        }

        private void Block(VerseRef verseRef, string reason)
        {
            blocked[verseRef] = reason;
            GameLog.Warn(LogTag, $"Verse {verseRef} withheld: {reason}");
        }

        private bool Reject(string reason)
        {
            errors.Add(reason);
            Status = QuranDatabaseStatus.Rejected;
            return false;
        }

        private static string Truncate(string s) => s.Length <= 40 ? s : s.Substring(0, 40) + "…";
    }
}
