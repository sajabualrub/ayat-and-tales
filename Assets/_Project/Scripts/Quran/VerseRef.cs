using System;
using UnityEngine;

namespace AyatTales.Quran
{
    /// <summary>
    /// Permanent address of a Quranic verse (surah number : ayah number).
    /// Content never stores Quranic text — only these references.
    /// </summary>
    [Serializable]
    public struct VerseRef : IEquatable<VerseRef>
    {
        [SerializeField, Range(1, 114)] private int surah;
        [SerializeField, Min(1)] private int ayah;

        public VerseRef(int surah, int ayah)
        {
            this.surah = surah;
            this.ayah = ayah;
        }

        public int Surah => surah;
        public int Ayah => ayah;

        /// <summary>True when the numbers point inside the Mushaf (checked against the reference verse counts).</summary>
        public bool IsWithinMushaf => QuranIntegrity.IsWithinMushaf(surah, ayah);

        public static bool TryParse(string value, out VerseRef verseRef)
        {
            verseRef = default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            var parts = value.Split(':');
            if (parts.Length != 2) return false;
            if (!int.TryParse(parts[0].Trim(), out var s) || !int.TryParse(parts[1].Trim(), out var a)) return false;
            verseRef = new VerseRef(s, a);
            return verseRef.IsWithinMushaf;
        }

        public bool Equals(VerseRef other) => surah == other.surah && ayah == other.ayah;
        public override bool Equals(object obj) => obj is VerseRef other && Equals(other);
        public override int GetHashCode() => surah * 1000 + ayah;
        public static bool operator ==(VerseRef a, VerseRef b) => a.Equals(b);
        public static bool operator !=(VerseRef a, VerseRef b) => !a.Equals(b);
        public override string ToString() => $"{surah}:{ayah}";
    }
}
