using System.Collections.Generic;
using System.Text;
using AyatTales.Core;
using AyatTales.Quran;
using UnityEngine;
using UnityEngine.UIElements;

namespace AyatTales.DevTools
{
    /// <summary>
    /// Development screen that renders verified verses so Arabic shaping, diacritics, Quranic marks and
    /// right-to-left layout can be checked by eye on every target device. Not shipped in release builds.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class QuranRenderTest : MonoBehaviour
    {
        [SerializeField] private QuranDataConfig quranData;
        [SerializeField] private StyleSheet styleSheet;

        [Tooltip("Verse ranges to render, e.g. \"11:40-44\" or \"2:255\".")]
        [SerializeField] private List<string> passages = new List<string>
        {
            "1:1-7", "2:1-2", "2:255", "11:37", "11:40-44", "29:14", "32:15", "71:1-3", "112:1-4"
        };

        [Tooltip("Verse and word index rendered with the word visually hidden, as the completion challenge will do.")]
        [SerializeField] private string hiddenWordDemo = "11:37#1";

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            if (styleSheet != null) root.styleSheets.Add(styleSheet);
            root.AddToClassList("render-test");

            var db = ResolveDatabase();
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("render-test__scroll");
            root.Add(scroll);

            var status = new Label(db.Status == QuranDatabaseStatus.Verified
                ? $"Quran data VERIFIED — {db.AvailableVerseCount} verses available, {db.BlockedVerses.Count} withheld"
                : "Quran data REJECTED — " + string.Join(" | ", db.Errors));
            status.AddToClassList(db.Status == QuranDatabaseStatus.Verified ? "status--ok" : "status--error");
            scroll.Add(status);
            if (db.Status != QuranDatabaseStatus.Verified) return;

            AddHiddenWordDemo(scroll, db);
            foreach (var passage in passages) AddPassage(scroll, db, passage);
        }

        private QuranDatabase ResolveDatabase()
        {
            if (ServiceLocator.TryGet<IQuranDatabase>(out var registered) && registered is QuranDatabase existing)
                return existing;
            return quranData.Load();
        }

        private static void AddPassage(VisualElement parent, QuranDatabase db, string passage)
        {
            var parts = passage.Split(':', '-');
            if (parts.Length < 2 || !int.TryParse(parts[0], out var surah) || !int.TryParse(parts[1], out var from))
            {
                GameLog.Warn("RenderTest", "Bad passage: " + passage);
                return;
            }
            var to = parts.Length > 2 && int.TryParse(parts[2], out var end) ? end : from;
            if (!db.TryGetSurah(surah, out var info)) return;

            var card = new VisualElement();
            card.AddToClassList("passage");
            var header = new Label($"سورة {info.ArabicName} — {ToArabicDigits(from)}{(to > from ? "–" + ToArabicDigits(to) : "")}");
            header.AddToClassList("passage__header");
            card.Add(header);

            var body = new StringBuilder();
            for (var ayah = from; ayah <= to; ayah++)
            {
                var verseRef = new VerseRef(surah, ayah);
                if (!db.TryGetVerse(verseRef, out var verse))
                {
                    db.IsBlocked(verseRef, out var reason);
                    var withheld = new Label($"[{verseRef} withheld: {reason ?? "not found"}]");
                    withheld.AddToClassList("status--error");
                    card.Add(withheld);
                    continue;
                }
                if (verse.HasBasmalaPrefix && db.TryGetVerse(new VerseRef(1, 1), out var basmala))
                {
                    var basmalaLabel = new Label(basmala.Text);
                    basmalaLabel.AddToClassList("verse");
                    basmalaLabel.AddToClassList("verse--basmala");
                    card.Add(basmalaLabel);
                }
                if (body.Length > 0) body.Append(' ');
                body.Append(verse.Text).Append(" ۝").Append(ToArabicDigits(ayah));
            }

            var verseLabel = new Label(body.ToString()) { enableRichText = false };
            verseLabel.AddToClassList("verse");
            card.Add(verseLabel);
            parent.Add(card);
        }

        private void AddHiddenWordDemo(VisualElement parent, QuranDatabase db)
        {
            var hash = hiddenWordDemo.Split('#');
            if (hash.Length != 2 || !VerseRef.TryParse(hash[0], out var verseRef) || !int.TryParse(hash[1], out var wordIndex)) return;
            if (!db.TryGetVerse(verseRef, out var verse)) return;

            // The verse text is rendered unchanged; the hidden word is only made transparent.
            var sb = new StringBuilder();
            foreach (var token in verse.Tokens)
            {
                if (sb.Length > 0) sb.Append(' ');
                if (token.WordIndex == wordIndex) sb.Append("<alpha=#00>").Append(token.Text).Append("<alpha=#FF>");
                else sb.Append(token.Text);
            }

            var card = new VisualElement();
            card.AddToClassList("passage");
            var header = new Label($"Hidden-word demo ({verseRef}, word {wordIndex}: {verse.Words[wordIndex]})");
            header.AddToClassList("passage__header");
            card.Add(header);
            var label = new Label(sb.ToString()) { enableRichText = true };
            label.AddToClassList("verse");
            card.Add(label);
            parent.Add(card);
        }

        private static string ToArabicDigits(int value)
        {
            var digits = value.ToString();
            var sb = new StringBuilder(digits.Length);
            foreach (var c in digits) sb.Append((char)('٠' + (c - '0')));
            return sb.ToString();
        }
    }
}
