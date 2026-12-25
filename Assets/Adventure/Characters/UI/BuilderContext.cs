using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>What a slide needs from the screen around it.</summary>
    public sealed class BuilderContext
    {
        public CharacterRules Rules;
        public CharacterDraft Draft;
        /// <summary>Call after any change to the draft: saves it, then refreshes the slide and the frame.</summary>
        public Action Changed;
        /// <summary>Save only, without rebuilding the slide (for typing in text fields).</summary>
        public Action SaveQuietly;
        /// <summary>The shared pieces for this build of the slide: pictures, tips, plates, rows, lists. New for every Build.</summary>
        public LegendKit Kit;
        /// <summary>The whole 1920x1080 sheet under the parchment's text, for ILegendSlide. Empty at every Build.</summary>
        public VisualElement Stage;
        /// <summary>Build the slide again after a change of view state only (nothing to save).</summary>
        public Action Redraw;
        /// <summary>The next Changed shows the page from its top instead of keeping the scroll position.</summary>
        public Action ToTop;
        public Action<BuilderStep> GoTo;
        /// <summary>Review slide: marks the character complete, saves and opens its sheet.</summary>
        public Action Finish;
        /// <summary>True on the level-up pages: a copy that is saved only at the end.</summary>
        public bool LevelUp;
        /// <summary>True after a long rest: only the prepared spells can change.</summary>
        public bool Prepare;
    }

    /// <summary>
    /// A slide made for the stained-glass frame. The frame calls BuildStage first (glass on the left, in sheet units) and then
    /// Build, whose root lies on the parchment, scrolls when it must, and is Context.Kit.Width wide.
    /// </summary>
    public interface ILegendSlide : IBuilderSlide
    {
        /// <summary>True: the parchment starts at x 620 (lists). False: at x 1200, with the glass as the main thing.</summary>
        bool Wide { get; }
        void BuildStage(VisualElement stage, BuilderContext context);
    }

    public enum LegendParchment { Side, Wide, Low, None }

    /// <summary>For an ILegendSlide that needs other places than the usual two.</summary>
    public interface ILegendLayout
    {
        LegendParchment Parchment { get; }
        /// <summary>The scrolling part, in sheet units; Kit.Width is 34 less. Without a width there is none: everything is on the stage.</summary>
        Rect Page { get; }
        /// <summary>Esc: close what is open over the slide. False when there was nothing.</summary>
        bool CloseOverlay();
    }

    public enum LegendPaper { None, Narrow, Wide }

    /// <summary>
    /// A slide that places everything on the stage itself, the text on the parchment too: the frame's scrolling page is
    /// hidden, and Build's root is only there to keep its pictures loaded.
    /// </summary>
    public interface IStageSlide : ILegendSlide
    {
        /// <summary>The parchment behind the stage; it may depend on the draft. None: the slide brings its own.</summary>
        LegendPaper Paper(BuilderContext context);
        /// <summary>Tips of what is left of 'left' or right of 'right' open on the other side of that line.</summary>
        (float left, float right) TipSides(BuilderContext context);
        /// <summary>Esc: close what lies over the slide. False when there was nothing.</summary>
        bool CloseOverlay();
    }

    /// <summary>One slide. Build is called again after every Changed; keep view state (search text, open tab) in fields.</summary>
    public interface IBuilderSlide
    {
        string Title { get; }
        string Intro { get; }
        void Build(VisualElement root, BuilderContext context);
    }
}
