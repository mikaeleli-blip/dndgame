using System;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>What all slides share: the context of the last Build, the choice control, and keyboard focus that survives a rebuild.</summary>
    internal abstract class SlideBase : IBuilderSlide
    {
        readonly ChoiceControl choices = new ChoiceControl();
        VisualElement content;
        string focusName;

        public abstract string Title { get; }
        public abstract string Intro { get; }

        protected BuilderContext Context { get; private set; }
        protected CharacterRules Rules => Context.Rules;
        protected CharacterDraft Draft => Context.Draft;
        protected Compendium Data => Context.Rules.Data;
        protected LegendKit Kit => Context.Kit;

        public void Build(VisualElement root, BuilderContext context)
        {
            Use(context);
            content = new VisualElement();
            content.AddToClassList("slide-root");
            if (SlideUi.Styles != null) content.styleSheets.Add(SlideUi.Styles);
            WatchFocus(content);
            WatchFocus(context.Stage);
            root.Add(content);
            Fill(content);
            RestoreFocus();
        }

        protected void Use(BuilderContext context) => Context = context;

        void WatchFocus(VisualElement part)
        {
            part.RegisterCallback<FocusInEvent>(e =>
            {
                string name = (e.target as VisualElement)?.name;
                focusName = name != null && name.StartsWith("s:", StringComparison.Ordinal) ? name : null;
            });
            part.RegisterCallback<FocusOutEvent>(e =>
            {
                // Focus moved to the screen around the slide (Next, the step gems): nothing to restore on the next visit.
                // During a rebuild there is no related target, and the name is kept.
                if (e.relatedTarget is VisualElement next && !part.Contains(next)) focusName = null;
            });
        }

        /// <summary>The slide's content on the parchment.</summary>
        protected abstract void Fill(VisualElement root);

        /// <summary>Redraw this slide after a change of view state only (nothing to save).</summary>
        protected void Refresh() => Context.Redraw();

        /// <summary>The element that gets the focus after the next build, instead of the one that has it now.</summary>
        protected void FocusNext(string name) => focusName = name;

        /// <summary>Open another slide from a button in this one.</summary>
        protected void GoTo(BuilderStep step)
        {
            focusName = null;
            Context.GoTo?.Invoke(step);
        }

        protected void AddSlots(VisualElement parent, System.Collections.Generic.IReadOnlyList<ChoiceSlot> slots) => choices.Build(parent, slots, Context);
        protected void AddSlots(VisualElement parent, BuilderStep step) => choices.Build(parent, Rules.Slots(Draft, step), Context);

        /// <summary>The clicked button is gone after a rebuild: give its replacement the focus, so the keyboard keeps its place.</summary>
        void RestoreFocus()
        {
            string wanted = focusName;
            var current = content;
            var stage = Context.Stage;
            if (wanted == null) return;
            current.schedule.Execute(() =>
            {
                if (current != content || current.panel == null) return;
                if (current.focusController?.focusedElement is VisualElement focused && focused.panel != null) return;
                (current.Q(wanted) ?? stage.Q(wanted))?.Focus();
            });
        }
    }
}
