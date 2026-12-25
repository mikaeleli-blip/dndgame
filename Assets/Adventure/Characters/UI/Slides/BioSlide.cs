using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The name written large over the glass, the alignment as a compass of coloured glass, and everything else, all of it
    /// optional, on the low parchment. Typing never builds the slide again.
    /// </summary>
    internal sealed class BioSlide : LegendSlide, ILegendLayout
    {
        const float LooksX = 684, LooksWidth = 456, CharacterX = 1184, CharacterWidth = 686;
        const float CompassX = 310, CompassY = 620, CompassSize = 520, Centre = 78, Rim = 238;
        const float NameWidth = 1640, LargestName = 196;

        public override string Title => "Bio";
        public override string Intro => "";
        public LegendParchment Parchment => LegendParchment.Low;
        public Rect Page => new Rect(0, 0, 0, 0);
        public bool CloseOverlay() => false;

        protected override void Fill(VisualElement root) { }

        protected override void FillGlass(VisualElement glass)
        {
            NameField(glass);
            Compass(glass);
            Looks(glass);
            Character(glass);
        }

        // ---------- Name ----------
        void NameField(VisualElement glass)
        {
            RaceParts.Line(glass, "Name your character", "kicker", 48, 88, 640, 40, 34);
            glass.Add(Kit.Art.Picture(48, 312, 1700, 4, "bio_rule"));
            var quill = LegendFrame.Place(Kit.Icon("gear.ink-pen"), 1700, 172, 150, 150);
            quill.AddToClassList("bio-quill");
            glass.Add(quill);

            var field = new TextField { name = "s:name", maxLength = 60 };
            field.AddToClassList("bio-name");
            field.textEdition.placeholder = "Write a name";
            field.SetValueWithoutNotify(Draft.Name ?? "");
            // As high as the largest letters need; their middle stays on the same line.
            LegendFrame.Place(field, 40, 70, NameWidth, 292);
            // Builder.uss gives the text inside every field a size, so it is set on that one.
            var letters = field.Q(className: "unity-text-element");
            void Fit(string text)
            {
                float size = LegendText.Fit(LegendText.Black, string.IsNullOrEmpty(text) ? "Write a name" : text, NameWidth - 60, LargestName, 60);
                field.style.fontSize = size;
                if (letters != null) letters.style.fontSize = size;
            }
            Fit(Draft.Name);
            field.RegisterValueChangedCallback(e =>
            {
                Draft.Name = e.newValue ?? "";
                Fit(Draft.Name);
                Context.SaveQuietly?.Invoke();
            });
            glass.Add(field);
        }

        // ---------- Alignment ----------
        /// <summary>Clockwise from the top; the last one is the middle.</summary>
        static readonly string[] Alignments =
        {
            "alignment.neutral-good", "alignment.chaotic-good", "alignment.chaotic-neutral", "alignment.chaotic-evil", "alignment.neutral-evil",
            "alignment.lawful-evil", "alignment.lawful-neutral", "alignment.lawful-good", "alignment.neutral",
        };

        void Compass(VisualElement glass)
        {
            RaceParts.Line(glass, "Alignment", "bio-heading", 48, 350, 300, 34, 30);
            var wheel = LegendFrame.Place(new VisualElement(), CompassX - CompassSize / 2, CompassY - CompassSize / 2, CompassSize, CompassSize);
            Kit.Art.Set(wheel, "compass");
            glass.Add(wheel);
            VisualElement Light(string ussClass, int at)
            {
                var light = Kit.Art.Picture(0, 0, CompassSize, CompassSize, at == 8 ? "compass_on_centre" : "compass_on");
                light.AddToClassList(ussClass);
                if (at < 8) light.style.rotate = new Rotate(at * 45);
                wheel.Add(light);
                return light;
            }
            int chosen = Array.IndexOf(Alignments, Draft.AlignmentId), pointed = -1;
            var hints = new VisualElement[Alignments.Length];
            for (int i = 0; i < hints.Length; i++)
            {
                hints[i] = Light("compass__hint", i);
                hints[i].style.display = DisplayStyle.None;
            }
            if (chosen >= 0) Light("compass__on", chosen);

            var names = new VisualElement[Alignments.Length];
            var tips = new TipText[Alignments.Length];
            for (int i = 0; i < Alignments.Length; i++)
            {
                string id = Alignments[i];
                if (!Data.TryGet<Alignment>(id, out var alignment)) continue;
                float turn = (i * 45 - 90) * Mathf.Deg2Rad, r = i == 8 ? 0 : 144;
                float x = CompassSize / 2 + r * Mathf.Cos(turn), y = CompassSize / 2 + r * Mathf.Sin(turn);
                // Not pickable: the wheel finds the piece under the pointer by its angle. This one is for the keyboard.
                var name = LegendFrame.Place(Ui.Box("compass__name"), x - 55, y - 32, 110, 64);
                var words = alignment.Name.Split(' ');
                for (int w = 0; w < words.Length; w++) // the font's own lines stand too far apart
                    RaceParts.Line(name, words[w], "compass__word", 0, 32 + 25 * (w - words.Length / 2f), 110, 25, i == 8 ? 22 : 23);
                name.name = "s:alignment:" + id;
                name.pickingMode = PickingMode.Ignore;
                name.focusable = true;
                name.EnableInClassList("compass__name--dark", i == 0 || i == 1 || i == 7 || i == 8);
                tips[i] = new TipText { Title = alignment.Name, Summary = null, Text = () => Rules.Describe(id), Choice = true };
                int index = i;
                name.RegisterCallback<FocusInEvent>(_ => { if (KeyboardFocus.Active) Point(index); });
                name.RegisterCallback<FocusOutEvent>(_ => Point(-1));
                name.RegisterCallback<NavigationSubmitEvent>(e => { e.StopPropagation(); Toggle(index); });
                names[i] = name;
                wheel.Add(name);
            }

            void Point(int to)
            {
                if (to == pointed) return;
                if (pointed >= 0)
                {
                    hints[pointed].style.display = DisplayStyle.None;
                    if (names[pointed] != null) Kit.Tips.Release(names[pointed]);
                }
                pointed = to;
                if (to < 0) return;
                hints[to].style.display = DisplayStyle.Flex;
                if (names[to] != null) Kit.Tips.Request(names[to], tips[to]);
            }
            wheel.RegisterCallback<PointerMoveEvent>(e => Point(At(e.localPosition)));
            wheel.RegisterCallback<PointerLeaveEvent>(_ => Point(-1));
            wheel.RegisterCallback<PointerDownEvent>(e =>
            {
                int at = At(e.localPosition);
                if (at < 0 || names[at] == null) return;
                if (e.button == 1) Kit.Tips.Pin(names[at], tips[at]);
            });
            wheel.RegisterCallback<ClickEvent>(e => Toggle(At(e.localPosition)));

            void Toggle(int at)
            {
                if (at < 0 || names[at] == null) return;
                string id = Alignments[at];
                Draft.AlignmentId = Draft.AlignmentId == id ? null : id;
                FocusNext(names[at].name);
                Context.Changed();
            }
        }

        /// <summary>The piece at a point of the wheel, or -1 outside it.</summary>
        static int At(Vector2 point)
        {
            float x = point.x - CompassSize / 2, y = point.y - CompassSize / 2, far = Mathf.Sqrt(x * x + y * y);
            if (far > Rim) return -1;
            if (far < Centre) return 8;
            return Mathf.RoundToInt((Mathf.Atan2(y, x) * Mathf.Rad2Deg + 90) / 45 + 8) % 8;
        }

        // ---------- Parchment ----------
        void Looks(VisualElement glass)
        {
            var d = Draft;
            Heading(glass, "Looks", LooksX, LooksWidth);
            var body = RaceWords.Body(d.RaceId);
            Field(glass, "Age", 0, 0, d.Age, v => d.Age = v, body?.age);
            Field(glass, "Height", 1, 0, d.Height, v => d.Height = v, body?.height);
            Field(glass, "Weight", 2, 0, d.Weight, v => d.Weight = v, body?.weight);
            Field(glass, "Eyes", 0, 1, d.Eyes, v => d.Eyes = v, null);
            Field(glass, "Skin", 1, 1, d.Skin, v => d.Skin = v, null);
            Field(glass, "Hair", 2, 1, d.Hair, v => d.Hair = v, null);
            Field(glass, "Appearance", LooksX, 570, LooksWidth, 112, d.Appearance, v => d.Appearance = v, "What do people notice first?", -1);
            string who = d.BackgroundId == "background.acolyte" ? "Who did you serve as an acolyte?"
                : d.ClassId == "class.cleric" || d.ClassId == "class.paladin" ? "Whose power do you carry?" : "Do you follow a god?";
            Field(glass, "Deity", LooksX, 718, LooksWidth, 40, d.Deity, v => d.Deity = v, who, 60);

            string life = body?.life ?? (Data.TryGet<Race>(d.RaceId, out var race) ? race.Age : null);
            if (string.IsNullOrWhiteSpace(life)) return;
            var note = LegendFrame.Place(Ui.Text(life, "bio-note"), LooksX, 798, LooksWidth, 88);
            note.pickingMode = PickingMode.Ignore;
            note.style.overflow = Overflow.Hidden;
            glass.Add(note);
        }

        void Character(VisualElement glass)
        {
            var d = Draft;
            Heading(glass, "Character", CharacterX, CharacterWidth);
            // The sheet has the texts picked on Background where the draft has none of its own.
            var sheet = Rules.Compute(d, true);
            const string Empty = "Empty. Pick one on Background or write your own.";
            void Text(string label, int column, int row, string value, string picked, Action<string> write) =>
                Field(glass, label, CharacterX + column * 349, 418 + row * 118, 337, 78, value, write, string.IsNullOrWhiteSpace(picked) ? Empty : picked, -1);
            Text("Personality", 0, 0, d.Personality, sheet.Personality, v => d.Personality = v);
            Text("Ideals", 1, 0, d.Ideals, sheet.Ideals, v => d.Ideals = v);
            Text("Bonds", 0, 1, d.Bonds, sheet.Bonds, v => d.Bonds = v);
            Text("Flaws", 1, 1, d.Flaws, sheet.Flaws, v => d.Flaws = v);
            Field(glass, "Backstory", CharacterX, 656, CharacterWidth, 196, d.Backstory, v => d.Backstory = v, "Where do you come from, and why did you leave?", -1);
        }

        void Heading(VisualElement glass, string title, float x, float width)
        {
            var box = LegendFrame.Place(new VisualElement { pickingMode = PickingMode.Ignore }, x, 350, width, 66);
            glass.Add(box);
            Kit.Heading(box, title, "optional", true, null, width);
        }

        /// <summary>One of the six small fields.</summary>
        void Field(VisualElement glass, string label, int column, int row, string value, Action<string> write, string placeholder) =>
            Field(glass, label, LooksX + column * 156, 418 + row * 76, 144, 40, value, write, placeholder, 40);

        /// <summary>A label and its field; higher than one line it takes long text and scrolls. Every key is written to the draft.</summary>
        void Field(VisualElement glass, string label, float x, float y, float width, float height, string value, Action<string> write, string placeholder, int longest)
        {
            RaceParts.Line(glass, label, "bio-label", x, y, width, 22, 17);
            bool area = height > 50;
            var field = new TextField { name = "s:bio:" + label, multiline = area, maxLength = longest };
            field.AddToClassList("bio-field");
            field.EnableInClassList("bio-field--area", area);
            if (area) field.verticalScrollerVisibility = ScrollerVisibility.Auto;
            LegendFrame.Place(field, x, y + 24, width, height);
            if (!string.IsNullOrEmpty(placeholder)) field.textEdition.placeholder = placeholder;
            field.SetValueWithoutNotify(value ?? "");
            field.RegisterValueChangedCallback(e =>
            {
                write(e.newValue ?? "");
                Context.SaveQuietly?.Invoke();
            });
            glass.Add(field);
        }
    }
}
