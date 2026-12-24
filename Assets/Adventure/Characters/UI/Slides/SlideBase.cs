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

        public void Build(VisualElement root, BuilderContext context)
        {
            Context = context;
            content = new VisualElement();
            content.AddToClassList("slide-root");
            if (SlideUi.Styles != null) content.styleSheets.Add(SlideUi.Styles);
            content.RegisterCallback<FocusInEvent>(e =>
            {
                string name = (e.target as VisualElement)?.name;
                focusName = name != null && name.StartsWith("s:", StringComparison.Ordinal) ? name : null;
            });
            root.Add(content);
            Fill(content);
            RestoreFocus();
        }

        protected abstract void Fill(VisualElement root);

        /// <summary>Redraw this slide after a change of view state only (nothing to save).</summary>
        protected void Refresh()
        {
            if (content == null) return;
            content.Clear();
            Fill(content);
            RestoreFocus();
        }

        protected void Show(string id) => Context.ShowDetail?.Invoke(id);
        protected void AddSlots(VisualElement parent, BuilderStep step) => choices.Build(parent, Rules.Slots(Draft, step), Context);

        /// <summary>The clicked button is gone after a rebuild: give its replacement the focus, so the keyboard keeps its place.</summary>
        void RestoreFocus()
        {
            string wanted = focusName;
            var current = content;
            if (wanted == null) return;
            current.schedule.Execute(() =>
            {
                if (current != content || current.panel == null) return;
                if (current.focusController?.focusedElement is VisualElement focused && focused.panel != null) return;
                current.Q(wanted)?.Focus();
            });
        }
    }
}
