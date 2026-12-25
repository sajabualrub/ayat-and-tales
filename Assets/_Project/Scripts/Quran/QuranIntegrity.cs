using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AyatTales.Quran
{
    /// <summary>
    /// Fixed facts the shipped Quran data is checked against. These values were verified
    /// independently of the data file (see Docs/QuranDataProvenance.md) and must only change
    /// together with a re-verified source file.
    /// </summary>
    public static class QuranIntegrity
    {
        /// <summary>SHA-256 of Tanzil Uthmani text v1.1 exactly as downloaded (quran-uthmani.txt).</summary>
        public const string ExpectedTextSha256 = "7f30c647331a61100ebf24a80507dc0fcdd9f2df97f1312b5b2dfcb982a7f326";

        /// <summary>SHA-256 of Tanzil metadata v1.0 exactly as downloaded (quran-data.xml).</summary>
        public const string ExpectedMetadataSha256 = "8867c1d88191472adec9db694b3cd9f135b1a2ef580574d32cf888dcb22c5c7a";

        public const int SurahCount = 114;
        public const int TotalVerseCount = 6236;

        /// <summary>Verses per surah (Kufan count, Hafs). Index 0 = Al-Fatiha.</summary>
        public static readonly IReadOnlyList<int> VersesPerSurah = new[]
        {
            7, 286, 200, 176, 120, 165, 206, 75, 129, 109, 123, 111, 43, 52, 99, 128, 111, 110, 98, 135,
            112, 78, 118, 64, 77, 227, 93, 88, 69, 60, 34, 30, 73, 54, 45, 83, 182, 88, 75, 85,
            54, 53, 89, 59, 37, 35, 38, 29, 18, 45, 60, 49, 62, 55, 78, 96, 29, 22, 24, 13,
            14, 11, 11, 18, 12, 12, 30, 52, 52, 44, 28, 28, 20, 56, 40, 31, 50, 40, 46, 42,
            29, 19, 36, 25, 22, 17, 19, 26, 30, 20, 15, 21, 11, 8, 8, 19, 5, 8, 8, 11,
            11, 8, 3, 9, 5, 4, 7, 3, 6, 3, 5, 4, 5, 6
        };

        /// <summary>Every code point used by the verified text. Anything else means corruption.</summary>
        private static readonly HashSet<char> AllowedChars = new HashSet<char>(
            " ءأؤإئابةتثجحخد" +
            "ذرزسشصضطظعغـفقك" +
            "لمنهوىيًٌٍَُِّْ" +
            "ٰٓٔٱۖۗۘۙۚۛۜ۞۟۠ۢ" +
            "ۣۥۦۧۨ۩۪ۭ۫۬");

        /// <summary>Skeleton of "بسم الله الرحمن الرحيم", which Tanzil prefixes to verse 1 of surahs 2–114 except 9.</summary>
        public const string BasmalaSkeleton = "بسماللهالرحمنالرحيم";

        public static bool IsWithinMushaf(int surah, int ayah) =>
            surah >= 1 && surah <= SurahCount && ayah >= 1 && ayah <= VersesPerSurah[surah - 1];

        public static bool SurahHasBasmalaPrefix(int surah) => surah != 1 && surah != 9;

        public static bool ContainsOnlyAllowedChars(string text, out char offending)
        {
            foreach (var c in text)
            {
                if (!AllowedChars.Contains(c))
                {
                    offending = c;
                    return false;
                }
            }
            offending = default;
            return true;
        }

        public static string Sha256Hex(byte[] bytes)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static string Sha256Hex(string text) => Sha256Hex(Encoding.UTF8.GetBytes(text));
    }
}
