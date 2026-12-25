using System.Collections.Generic;
using System.Linq;
using AyatTales.Content;
using AyatTales.Quran;
using NUnit.Framework;
using UnityEditor;

namespace AyatTales.Tests
{
    public class StoryContentTests
    {
        private static IEnumerable<StoryDefinition> AllStories() =>
            AssetDatabase.FindAssets("t:" + nameof(StoryDefinition))
                .Select(guid => AssetDatabase.LoadAssetAtPath<StoryDefinition>(AssetDatabase.GUIDToAssetPath(guid)));

        [Test]
        public void AtLeastOneStoryExists() => Assert.That(AllStories().Count(), Is.GreaterThan(0));

        [Test]
        public void AllStories_PassValidation()
        {
            var db = QuranTestData.Database;
            var failures = new List<string>();
            foreach (var story in AllStories())
                failures.AddRange(StoryValidator.Validate(story, db).Select(e => $"{story.name}: {e}"));
            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        /// <summary>
        /// Authored text must never contain Quranic text: verses are shown only from the verified database.
        /// Uthmani-specific characters (alef wasla, superscript alef, Quranic annotation marks) reveal pasted verses.
        /// </summary>
        [Test]
        public void AuthoredText_ContainsNoPastedQuranicText()
        {
            var failures = new List<string>();
            foreach (var story in AllStories())
            {
                var texts = new List<(string field, string value)>
                {
                    ("title", story.title.arabic), ("summary", story.summary.arabic),
                    ("identification.prompt", story.identification.prompt.arabic)
                };
                texts.AddRange(story.hints.Select((h, i) => ($"hints[{i}]", h.text.arabic)));
                texts.AddRange(story.lessons.Select((l, i) => ($"lessons[{i}]", l.text.arabic)));
                texts.AddRange(story.verseChallenges.Select((c, i) => ($"verseChallenges[{i}].context", c.context.arabic)));

                foreach (var (field, value) in texts)
                    if (!string.IsNullOrEmpty(value) && value.Any(IsUthmaniMark))
                        failures.Add($"{story.name}.{field}");
            }
            Assert.That(failures, Is.Empty, "Fields that look like pasted Quranic text: " + string.Join(", ", failures));
        }

        [Test]
        public void VerseChallenge_AnswerComesFromDatabase_NotFromAuthoredText()
        {
            var db = QuranTestData.Database;
            foreach (var story in AllStories())
            foreach (var challenge in story.verseChallenges)
            {
                Assert.That(db.TryGetVerse(challenge.verse, out var verse), Is.True);
                Assert.That(challenge.Answer.TryResolve(db, out var answer), Is.True);
                Assert.That(answer, Is.EqualTo(verse.Words[challenge.hiddenWordIndex]));
            }
        }

        [Test]
        public void UnapprovedStories_AreNotPublishable()
        {
            foreach (var story in AllStories())
                Assert.That(story.IsPublishable, Is.EqualTo(story.review.status == ReviewStatus.Approved), story.name);
        }

        private static bool IsUthmaniMark(char c) => c == 'ٱ' || c == 'ٰ' || (c >= 'ۖ' && c <= 'ۭ');
    }
}
