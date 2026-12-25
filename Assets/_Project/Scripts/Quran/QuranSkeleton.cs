using System.Text;

namespace AyatTales.Quran
{
    /// <summary>
    /// Reduces Arabic text to its consonantal skeleton (base letters only, hamza/alef forms folded).
    /// Used to compare verses against independent sources that encode diacritics differently.
    /// Never used to produce displayed text.
    /// MUST stay identical to Tools/QuranVerification/build_verification_data.py.
    /// </summary>
    public static class QuranSkeleton
    {
        private const string Letters = "ابتثجحخدذرزسشصضطظعغفقكلمنهوي";

        public static string Of(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var sb = new StringBuilder(text.Length);
            foreach (var c in text)
            {
                var folded = Fold(c);
                if (Letters.IndexOf(folded) >= 0) sb.Append(folded);
            }
            return sb.ToString();
        }

        private static char Fold(char c)
        {
            switch (c)
            {
                case 'ٱ': // alef wasla
                case 'أ': // alef with hamza above
                case 'إ': // alef with hamza below
                case 'آ': // alef with madda
                    return 'ا';
                case 'ى': return 'ي'; // alef maksura -> yeh
                case 'ة': return 'ه'; // teh marbuta -> heh
                case 'ؤ': return 'و'; // waw with hamza -> waw
                case 'ئ': return 'ي'; // yeh with hamza -> yeh
                default: return c;
            }
        }
    }
}
