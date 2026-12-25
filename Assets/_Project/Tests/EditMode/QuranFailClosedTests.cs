using System.Collections.Generic;
using AyatTales.Quran;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AyatTales.Tests
{
    /// <summary>Proves that damaged or withheld data is never shown.</summary>
    public class QuranFailClosedTests
    {
        [Test]
        public void ChangingOneByte_RejectsWholeDatabase()
        {
            var text = (byte[])QuranTestData.Config.quranText.bytes.Clone();
            var index = System.Array.IndexOf(text, (byte)'|') + 3; // inside the text of verse 1:1
            text[index] ^= 0x01;

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("REJECTED"));
            var db = QuranDatabase.Load(text, QuranTestData.Config.metadata.bytes, null);

            Assert.That(db.Status, Is.EqualTo(QuranDatabaseStatus.Rejected));
            Assert.That(db.TryGetVerse(new VerseRef(1, 1), out _), Is.False);
            Assert.That(db.TryGetVerse(new VerseRef(11, 37), out _), Is.False);
            Assert.That(db.AvailableVerseCount, Is.Zero);
        }

        [Test]
        public void ChangedMetadata_RejectsWholeDatabase()
        {
            var metadata = (byte[])QuranTestData.Config.metadata.bytes.Clone();
            metadata[metadata.Length - 3] ^= 0x01;

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("REJECTED"));
            var db = QuranDatabase.Load(QuranTestData.Config.quranText.bytes, metadata, null);

            Assert.That(db.Status, Is.EqualTo(QuranDatabaseStatus.Rejected));
            Assert.That(db.TryGetSurah(1, out _), Is.False);
        }

        [Test]
        public void MissingFiles_RejectDatabase()
        {
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("REJECTED"));
            var db = QuranDatabase.Load(null, null, null);
            Assert.That(db.Status, Is.EqualTo(QuranDatabaseStatus.Rejected));
        }

        [Test]
        public void ReviewerBlocklist_WithholdsOnlyThatVerse()
        {
            var blocked = new VerseRef(11, 37);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("11:37 withheld"));
            var db = QuranDatabase.Load(QuranTestData.Config.quranText.bytes, QuranTestData.Config.metadata.bytes,
                new Dictionary<VerseRef, string> { { blocked, "test" } });

            Assert.That(db.Status, Is.EqualTo(QuranDatabaseStatus.Verified));
            Assert.That(db.TryGetVerse(blocked, out _), Is.False);
            Assert.That(db.IsBlocked(blocked, out var reason), Is.True);
            Assert.That(reason, Does.Contain("test"));
            Assert.That(db.TryGetVerse(new VerseRef(11, 38), out _), Is.True);
            Assert.That(db.AvailableVerseCount, Is.EqualTo(QuranIntegrity.TotalVerseCount - 1));
        }

        [Test]
        public void VerseRef_RejectsAddressesOutsideMushaf()
        {
            Assert.That(VerseRef.TryParse("11:37", out var ok), Is.True);
            Assert.That(ok, Is.EqualTo(new VerseRef(11, 37)));
            Assert.That(VerseRef.TryParse("1:8", out _), Is.False);
            Assert.That(VerseRef.TryParse("115:1", out _), Is.False);
            Assert.That(VerseRef.TryParse("0:1", out _), Is.False);
            Assert.That(VerseRef.TryParse("abc", out _), Is.False);
        }
    }
}
