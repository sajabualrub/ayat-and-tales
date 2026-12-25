using System.Linq;
using AyatTales.Quran;
using NUnit.Framework;

namespace AyatTales.Tests
{
    public class QuranDatabaseIntegrityTests
    {
        private QuranDatabase db;

        [OneTimeSetUp]
        public void LoadDatabase() => db = QuranTestData.LoadUnfiltered();

        [Test]
        public void SourceFiles_MatchVerifiedChecksums()
        {
            var config = QuranTestData.Config;
            Assert.That(config, Is.Not.Null, "QuranDataConfig asset is missing.");
            Assert.That(QuranIntegrity.Sha256Hex(config.quranText.bytes), Is.EqualTo(QuranIntegrity.ExpectedTextSha256));
            Assert.That(QuranIntegrity.Sha256Hex(config.metadata.bytes), Is.EqualTo(QuranIntegrity.ExpectedMetadataSha256));
        }

        [Test]
        public void Database_IsVerified_WithNoWithheldVerses()
        {
            Assert.That(db.Status, Is.EqualTo(QuranDatabaseStatus.Verified), string.Join(" | ", db.Errors));
            Assert.That(db.BlockedVerses, Is.Empty,
                string.Join("\n", db.BlockedVerses.Select(kv => $"{kv.Key}: {kv.Value}")));
            Assert.That(db.AvailableVerseCount, Is.EqualTo(QuranIntegrity.TotalVerseCount));
        }

        [Test]
        public void ReferenceVerseCounts_Total6236_Over114Surahs()
        {
            Assert.That(QuranIntegrity.VersesPerSurah.Count, Is.EqualTo(114));
            Assert.That(QuranIntegrity.VersesPerSurah.Sum(), Is.EqualTo(6236));
        }

        [Test]
        public void All114Surahs_HaveNames_AndExpectedVerseCounts()
        {
            for (var s = 1; s <= QuranIntegrity.SurahCount; s++)
            {
                Assert.That(db.TryGetSurah(s, out var info), Is.True, $"Surah {s} missing.");
                Assert.That(info.ArabicName, Is.Not.Empty, $"Surah {s} has no Arabic name.");
                var expected = QuranIntegrity.VersesPerSurah[s - 1];
                Assert.That(info.VerseCount, Is.EqualTo(expected), $"Surah {s} verse count.");
                Assert.That(db.TryGetVerse(new VerseRef(s, expected), out _), Is.True, $"Last verse of surah {s} missing.");
                Assert.That(db.TryGetVerse(new VerseRef(s, expected + 1), out _), Is.False, $"Surah {s} has an extra verse.");
            }
        }

        [Test]
        public void SurahNames_SpotCheck()
        {
            Assert.That(Name(1), Is.EqualTo("الفاتحة"));
            Assert.That(Name(2), Is.EqualTo("البقرة"));
            Assert.That(Name(11), Is.EqualTo("هود"));
            Assert.That(Name(71), Is.EqualTo("نوح"));
            Assert.That(Name(114), Is.EqualTo("الناس"));
        }

        [Test]
        public void EveryVerse_TextIsExactSuffixOfSourceLine_AndTokensRejoinExactly()
        {
            for (var s = 1; s <= QuranIntegrity.SurahCount; s++)
            for (var a = 1; a <= QuranIntegrity.VersesPerSurah[s - 1]; a++)
            {
                Assert.That(db.TryGetVerse(new VerseRef(s, a), out var verse), Is.True, $"{s}:{a} missing.");
                Assert.That(verse.Words.Count, Is.GreaterThan(0), $"{s}:{a} has no words.");
                Assert.That(verse.SourceLine.EndsWith(verse.Text, System.StringComparison.Ordinal), Is.True, $"{s}:{a} text altered.");
                Assert.That(string.Join(" ", verse.Tokens.Select(t => t.Text)), Is.EqualTo(verse.Text), $"{s}:{a} tokens do not rejoin.");
            }
        }

        [Test]
        public void Basmala_IsSeparatedFromVerseOne_ExactlyWhereExpected()
        {
            Assert.That(QuranSkeleton.Of(Verse(1, 1).Text), Is.EqualTo(QuranIntegrity.BasmalaSkeleton),
                "Al-Fatiha 1:1 should be the basmala.");
            var prefixed = 0;
            for (var s = 1; s <= QuranIntegrity.SurahCount; s++)
            {
                var verse = Verse(s, 1);
                Assert.That(verse.HasBasmalaPrefix, Is.EqualTo(QuranIntegrity.SurahHasBasmalaPrefix(s)), $"Surah {s}.");
                if (verse.HasBasmalaPrefix) prefixed++;
                if (s != 1)
                    Assert.That(QuranSkeleton.Of(verse.Text).StartsWith(QuranIntegrity.BasmalaSkeleton), Is.False,
                        $"Surah {s} verse 1 still starts with the basmala.");
            }
            Assert.That(prefixed, Is.EqualTo(112));
        }

        [Test]
        public void PauseAndSajdahMarks_AreNotCountedAsWords()
        {
            var sajdah = Verse(32, 15);
            Assert.That(sajdah.Tokens.Last().Text, Is.EqualTo("۩"));
            Assert.That(sajdah.Tokens.Last().IsWord, Is.False);

            var hud40 = Verse(11, 40);
            Assert.That(hud40.Tokens.Any(t => !t.IsWord), Is.True, "11:40 contains a pause mark token.");
            Assert.That(hud40.Words.All(w => QuranSkeleton.Of(w).Length > 0), Is.True);
        }

        private QuranVerse Verse(int s, int a)
        {
            Assert.That(db.TryGetVerse(new VerseRef(s, a), out var verse), Is.True, $"{s}:{a} missing.");
            return verse;
        }

        private string Name(int s)
        {
            Assert.That(db.TryGetSurah(s, out var info), Is.True);
            return info.ArabicName;
        }
    }
}
