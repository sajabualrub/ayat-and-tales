using System;
using System.Collections.Generic;
using AyatTales.Quran;
using UnityEngine;

namespace AyatTales.Content
{
    /// <summary>
    /// One Prophet story and its challenges. Holds no Quranic text: verses and answer words are references
    /// resolved at runtime from the verified <see cref="IQuranDatabase"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Ayat & Tales/Story", fileName = "Story_")]
    public sealed class StoryDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class Hint
        {
            public LocalizedText text;
            public ContentSourceType basis;
            public List<SourceReference> sources = new List<SourceReference>();
        }

        [Serializable]
        public sealed class ProphetQuestion
        {
            public LocalizedText prompt;
            [Tooltip("Answer options. Must include the story's Prophet.")]
            public List<ProphetDefinition> options = new List<ProphetDefinition>();
        }

        [Serializable]
        public sealed class VerseChallenge
        {
            public VerseRef verse;

            [Tooltip("0-based index of the word the player must supply (pause marks are not counted).")]
            [Min(0)] public int hiddenWordIndex;

            [Tooltip("Wrong options, each taken from a real word of the verified text.")]
            public List<QuranWordRef> distractors = new List<QuranWordRef>();

            [Tooltip("Why this verse belongs to the story. Not Quranic text.")]
            public LocalizedText context;

            public QuranWordRef Answer => new QuranWordRef(verse.Surah, verse.Ayah, hiddenWordIndex);
        }

        [Serializable]
        public sealed class Lesson
        {
            public LocalizedText text;
            public ContentSourceType basis;
            public List<SourceReference> sources = new List<SourceReference>();
        }

        public string storyId;
        public LocalizedText title;
        public ProphetDefinition prophet;
        public LocalizedText summary;
        public List<SourceReference> primarySources = new List<SourceReference>();

        [Tooltip("Revealed in order, from most general to most specific.")]
        public List<Hint> hints = new List<Hint>();

        public ProphetQuestion identification = new ProphetQuestion();
        public List<VerseChallenge> verseChallenges = new List<VerseChallenge>();
        public List<Lesson> lessons = new List<Lesson>();
        public ContentReview review;

        /// <summary>Only scholar-approved stories may appear in release builds.</summary>
        public bool IsPublishable => review.status == ReviewStatus.Approved;
    }
}
