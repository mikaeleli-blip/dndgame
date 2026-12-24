using System;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>What a slide needs from the screen around it.</summary>
    public sealed class BuilderContext
    {
        public CharacterRules Rules;
        public CharacterDraft Draft;
        /// <summary>Call after any change to the draft: saves it, then refreshes the current slide, the slide list and the side panel.</summary>
        public Action Changed;
        /// <summary>Save only, without rebuilding the slide (for typing in text fields).</summary>
        public Action SaveQuietly;
        /// <summary>Show an entry's full text in the detail panel on the right (id, or null to clear).</summary>
        public Action<string> ShowDetail;
        public Action<BuilderStep> GoTo;
        /// <summary>Review slide: marks the character complete, saves and opens its sheet.</summary>
        public Action Finish;
    }

    /// <summary>One slide. Build is called again after every Changed; keep view state (search text, open tab) in fields.</summary>
    public interface IBuilderSlide
    {
        string Title { get; }
        string Intro { get; }
        void Build(VisualElement root, BuilderContext context);
    }
}
