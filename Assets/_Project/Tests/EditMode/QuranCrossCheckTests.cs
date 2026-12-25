using System.Collections.Generic;
using System.IO;
using AyatTales.Quran;
using NUnit.Framework;

namespace AyatTales.Tests
{
    /// <summary>
    /// Compares every verse with an independent source: the King Fahd Glorious Quran Printing Complex (QPC)
    /// Hafs text. Only SHA-256 hashes of the QPC consonantal skeleton are stored, so this proves that every
    /// letter, in order, matches the second source. Diacritics are encoded differently between the two
    /// sources and are covered by the checksum of the verified Tanzil file plus human review.
    /// </summary>
    public class QuranCrossCheckTests
    {
        [Test]
        public void EveryVerse_LettersMatchIndependentQpcText()
        {
            var expected = new Dictionary<VerseRef, string>();
            foreach (var line in File.ReadAllLines(QuranTestData.QpcSkeletonHashesPath))
            {
                if (line.Length == 0 || line[0] == '#') continue;
                var parts = line.Split('|');
                expected[new VerseRef(int.Parse(parts[0]), int.Parse(parts[1]))] = parts[2];
            }
            Assert.That(expected.Count, Is.EqualTo(QuranIntegrity.TotalVerseCount));

            var db = QuranTestData.LoadUnfiltered();
            var mismatches = new List<string>();
            foreach (var pair in expected)
            {
                if (!db.TryGetVerse(pair.Key, out var verse))
                {
                    mismatches.Add($"{pair.Key} missing");
                    continue;
                }
                if (QuranIntegrity.Sha256Hex(QuranSkeleton.Of(verse.Text)) != pair.Value)
                    mismatches.Add(pair.Key.ToString());
            }
            Assert.That(mismatches, Is.Empty, "Verses differing from the QPC text: " + string.Join(", ", mismatches));
        }
    }
}
