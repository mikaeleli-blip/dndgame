using System;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class BioSlide : SlideBase
    {
        public override string Title => "Bio";
        public override string Intro => "Only a name is required. The rest is there if you want it.";

        protected override void Fill(VisualElement root)
        {
            var d = Draft;
            var nameHead = SlideUi.Heading(root, "Name", "Required", "bad");
            var required = nameHead.Q<Label>(className: "tag");
            void ShowRequired() => required.style.display =
                string.IsNullOrWhiteSpace(d.Name) ? DisplayStyle.Flex : DisplayStyle.None;
            var name = Field(root, null, d.Name, v => { d.Name = v; ShowRequired(); }, 60);
            name.AddToClassList("slide-name");
            ShowRequired();

            SlideUi.Heading(root, "Alignment", "optional");
            var chips = SlideUi.Box(root, "slide-chips");
            foreach (var alignment in Data.All<Alignment>())
            {
                string id = alignment.Id;
                var chip = SlideUi.Chip(chips, "s:alignment:" + id, alignment.Name, d.AlignmentId == id, () =>
                {
                    Show(id);
                    d.AlignmentId = d.AlignmentId == id ? null : id;
                    Context.Changed();
                });
                SlideUi.Detail(chip, id, Context);
            }

            SlideUi.Heading(root, "Looks", "optional");
            if (Data.TryGet<Race>(d.RaceId, out var race))
            {
                if (!string.IsNullOrEmpty(race.Age)) SlideUi.Text(root, race.Age, "body", "muted");
                if (!string.IsNullOrEmpty(race.SizeDescription)) SlideUi.Text(root, race.SizeDescription, "body", "muted");
            }
            var details = SlideUi.Box(root, "slide-fields");
            Field(details, "Age", d.Age, v => d.Age = v, 40);
            Field(details, "Height", d.Height, v => d.Height = v, 40);
            Field(details, "Weight", d.Weight, v => d.Weight = v, 40);
            Field(details, "Eyes", d.Eyes, v => d.Eyes = v, 40);
            Field(details, "Skin", d.Skin, v => d.Skin = v, 40);
            Field(details, "Hair", d.Hair, v => d.Hair = v, 40);
            Area(root, "Appearance", d.Appearance, null, v => d.Appearance = v);

            SlideUi.Heading(root, "Character", "optional");
            if (d.BackgroundId != null)
                SlideUi.Text(root, "Text here replaces what you chose on the Background slide.", "muted");
            var sheet = Rules.Compute(d);
            Area(root, "Personality", d.Personality, sheet?.Personality, v => d.Personality = v);
            Area(root, "Ideals", d.Ideals, sheet?.Ideals, v => d.Ideals = v);
            Area(root, "Bonds", d.Bonds, sheet?.Bonds, v => d.Bonds = v);
            Area(root, "Flaws", d.Flaws, sheet?.Flaws, v => d.Flaws = v);
            Field(root, "Deity", d.Deity, v => d.Deity = v, 60);
            Area(root, "Backstory", d.Backstory, null, v => d.Backstory = v).AddToClassList("slide-area--tall");
        }

        /// <summary>Writes on every keystroke and saves without a rebuild, so the field keeps its focus.</summary>
        TextField Field(VisualElement parent, string label, string value, Action<string> write, int maxLength, bool multiline = false)
        {
            var box = SlideUi.Box(parent, "slide-field");
            if (label != null) SlideUi.Text(box, label, "muted");
            var field = new TextField { multiline = multiline, maxLength = maxLength };
            field.AddToClassList("field");
            field.AddToClassList("slide-input");
            field.SetValueWithoutNotify(value ?? "");
            field.RegisterValueChangedCallback(e =>
            {
                write(e.newValue ?? "");
                Context.SaveQuietly?.Invoke();
            });
            box.Add(field);
            return field;
        }

        TextField Area(VisualElement parent, string label, string value, string suggestion, Action<string> write)
        {
            var field = Field(parent, label, value, write, -1, true);
            field.AddToClassList("slide-area");
            // The background's text shows as a placeholder; when the draft has its own text the sheet returns that instead.
            if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(suggestion)) field.textEdition.placeholder = suggestion;
            return field;
        }
    }
}
