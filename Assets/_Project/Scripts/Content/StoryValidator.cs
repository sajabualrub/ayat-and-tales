using System.Collections.Generic;
using AyatTales.Quran;

namespace AyatTales.Content
{
    /// <summary>
    /// Checks a story against the verified Quran database. Any error means the story must not be shown.
    /// Run by the automated tests and usable from editor tooling.
    /// </summary>
    public static class StoryValidator
    {
        public const int MinHints = 3;
        public const int MinProphetOptions = 3;
        public const int MinDistractors = 2;

        public static List<string> Validate(StoryDefinition story, IQuranDatabase db)
        {
            var errors = new List<string>();
            if (story == null)
            {
                errors.Add("Story is null.");
                return errors;
            }
            if (db == null || db.Status != QuranDatabaseStatus.Verified)
            {
                errors.Add("Quran database is not verified; story cannot be validated.");
                return errors;
            }

            Require(errors, !string.IsNullOrWhiteSpace(story.storyId), "storyId is empty.");
            Require(errors, !string.IsNullOrWhiteSpace(story.title.arabic), "Arabic title is empty.");
            Require(errors, !string.IsNullOrWhiteSpace(story.summary.arabic), "Arabic summary is empty.");
            Require(errors, story.prophet != null, "Prophet is not set.");
            Require(errors, story.primarySources.Exists(s => s.type == ContentSourceType.Quran),
                "Story needs at least one Quranic primary source.");
            ValidateSources(errors, db, "primarySources", ContentSourceType.Quran, story.primarySources);

            Require(errors, story.hints.Count >= MinHints, $"Story needs at least {MinHints} hints.");
            for (var i = 0; i < story.hints.Count; i++)
            {
                var hint = story.hints[i];
                Require(errors, !string.IsNullOrWhiteSpace(hint.text.arabic), $"hints[{i}] Arabic text is empty.");
                ValidateSources(errors, db, $"hints[{i}]", hint.basis, hint.sources);
            }

            ValidateIdentification(errors, story);

            Require(errors, story.verseChallenges.Count >= 1, "Story needs at least one verse challenge.");
            for (var i = 0; i < story.verseChallenges.Count; i++)
                ValidateVerseChallenge(errors, db, $"verseChallenges[{i}]", story.verseChallenges[i]);

            Require(errors, story.lessons.Count >= 1, "Story needs at least one lesson.");
            for (var i = 0; i < story.lessons.Count; i++)
            {
                var lesson = story.lessons[i];
                Require(errors, !string.IsNullOrWhiteSpace(lesson.text.arabic), $"lessons[{i}] Arabic text is empty.");
                ValidateSources(errors, db, $"lessons[{i}]", lesson.basis, lesson.sources);
            }

            if (story.review.status == ReviewStatus.Approved)
            {
                Require(errors, !string.IsNullOrWhiteSpace(story.review.reviewer), "Approved story has no reviewer name.");
                Require(errors, !string.IsNullOrWhiteSpace(story.review.reviewedOn), "Approved story has no review date.");
            }
            return errors;
        }

        private static void ValidateIdentification(List<string> errors, StoryDefinition story)
        {
            var options = story.identification.options;
            Require(errors, !string.IsNullOrWhiteSpace(story.identification.prompt.arabic), "Identification prompt is empty.");
            Require(errors, options.Count >= MinProphetOptions, $"Identification needs at least {MinProphetOptions} options.");
            Require(errors, !options.Contains(null), "Identification has an empty option.");
            Require(errors, story.prophet != null && options.Contains(story.prophet), "Identification options do not include the story's Prophet.");
            var seen = new HashSet<ProphetDefinition>();
            foreach (var option in options)
                Require(errors, option == null || seen.Add(option), $"Identification option {option?.name} is duplicated.");
        }

        private static void ValidateVerseChallenge(List<string> errors, IQuranDatabase db, string path, StoryDefinition.VerseChallenge challenge)
        {
            if (!challenge.Answer.TryResolve(db, out var answer))
            {
                errors.Add($"{path}: verse {challenge.verse} word {challenge.hiddenWordIndex} is not available in the verified database.");
                return;
            }

            Require(errors, challenge.distractors.Count >= MinDistractors, $"{path}: needs at least {MinDistractors} distractors.");
            var answerSkeleton = QuranSkeleton.Of(answer);
            var optionTexts = new HashSet<string> { answer };
            foreach (var distractor in challenge.distractors)
            {
                if (!distractor.TryResolve(db, out var word))
                {
                    errors.Add($"{path}: distractor {distractor} is not available in the verified database.");
                    continue;
                }
                Require(errors, QuranSkeleton.Of(word) != answerSkeleton, $"{path}: distractor {distractor} has the same letters as the answer.");
                Require(errors, optionTexts.Add(word), $"{path}: distractor {distractor} duplicates another option.");
            }
        }

        private static void ValidateSources(List<string> errors, IQuranDatabase db, string path, ContentSourceType basis, List<SourceReference> sources)
        {
            if (basis == ContentSourceType.Quran)
                Require(errors, sources.Exists(s => s.type == ContentSourceType.Quran), $"{path}: Quran-based content needs a verse reference.");
            if (basis == ContentSourceType.AuthenticHadith || basis == ContentSourceType.Tafsir)
                Require(errors, sources.Exists(s => s.type == basis), $"{path}: {basis}-based content needs a {basis} citation.");
            if (basis == ContentSourceType.EducationalExplanation)
                Require(errors, sources.Count > 0, $"{path}: an educational explanation must cite what it is based on.");

            foreach (var source in sources)
            {
                if (source.type == ContentSourceType.Quran)
                {
                    Require(errors, db.TryGetVerse(source.verse, out _), $"{path}: verse {source.verse} is not available in the verified database.");
                    if (source.toAyah != 0)
                        Require(errors, source.toAyah > source.verse.Ayah && db.TryGetVerse(new VerseRef(source.verse.Surah, source.toAyah), out _),
                            $"{path}: verse range {source} is invalid.");
                }
                else
                {
                    Require(errors, !string.IsNullOrWhiteSpace(source.citation), $"{path}: {source.type} source has no citation.");
                }
            }
        }

        private static void Require(List<string> errors, bool condition, string message)
        {
            if (!condition) errors.Add(message);
        }
    }
}
