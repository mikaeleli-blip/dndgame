using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>Base of Spells, Equipment and Review: everything stands on the stage, in sheet units.</summary>
    internal abstract class StageSlide : LegendSlide, IStageSlide
    {
        public override string Intro => "";
        public virtual LegendPaper Paper(BuilderContext context) => LegendPaper.Narrow;
        public abstract (float left, float right) TipSides(BuilderContext context);
        public virtual bool CloseOverlay() => false;

        protected sealed override void Fill(VisualElement root) { }

        protected Button ToStep(VisualElement parent, string text, BuilderStep step, float x, float y)
        {
            var b = LegendKit.Plaque(Kit.Art, text, "plaque plaque--next", () => GoTo(step));
            b.name = "s:goto:" + step;
            parent.Add(LegendFrame.Place(b, x, y, LegendKit.PlaqueWidth(text, true), 56));
            return b;
        }
    }

    /// <summary>Pieces that these three slides share. Styles: LegendSlidesB.uss.</summary>
    internal static class StageUi
    {
        // ---------- Text ----------
        /// <summary>One line at a fixed place, cut with an ellipsis; add "st-wrap" for a text that wraps.</summary>
        public static Label Text(VisualElement parent, string text, string classes, float x, float y, float width, float height, float size = 0)
        {
            var all = classes.Split(' ');
            var label = LegendFrame.Text(text, all[0], x, y, width, height);
            for (int i = 1; i < all.Length; i++) label.AddToClassList(all[i]);
            if (size > 0) label.style.fontSize = size;
            // Seen in Unity 6000.6: with an ellipsis a text never wraps.
            if (classes.Contains("wrap")) label.style.textOverflow = TextOverflow.Clip;
            parent.Add(label);
            return label;
        }

        /// <summary>The same in the largest size that fits the width.</summary>
        public static Label Fitted(VisualElement parent, string text, string classes, byte[] font, float x, float y, float width, float height, float max, float min) =>
            Text(parent, text, classes, x, y, width, height, LegendText.Fit(font, text, width - 2, max, min));

        public static VisualElement Box(VisualElement parent, string ussClass, float x, float y, float width, float height)
        {
            var e = LegendFrame.Place(Ui.Box(ussClass), x, y, width, height);
            e.pickingMode = PickingMode.Ignore;
            parent.Add(e);
            return e;
        }

        /// <summary>Heading with rule and counter on the parchment, its text line starting at y.</summary>
        public static void Heading(LegendKit kit, VisualElement parent, float x, float y, float width, string title, string counter = null, bool done = true) =>
            kit.Heading(Box(parent, "st-box", x, y - 12, width, 64), title, counter, done, null, width);

        /// <summary>"Crossbow, light" → "Light crossbow".</summary>
        public static string Natural(string name)
        {
            if (name == null) return "";
            int comma = name.IndexOf(", ", StringComparison.Ordinal), paren = name.IndexOf(" (", StringComparison.Ordinal);
            if (comma < 0 || (paren >= 0 && paren < comma) || name.IndexOf(',', comma + 1) >= 0) return name;
            string rest = paren < 0 ? name.Substring(comma + 2) : name.Substring(comma + 2, paren - comma - 2), tail = paren < 0 ? "" : name.Substring(paren);
            return char.ToUpperInvariant(rest[0]) + rest.Substring(1) + " " + name.Substring(0, comma).ToLowerInvariant() + tail;
        }

        /// <summary>As many of the comma-separated parts as fit in the lines given.</summary>
        public static string Shorten(string text, float width, float size, int lines)
        {
            if (string.IsNullOrEmpty(text) || LegendText.Lines(LegendText.Body, text, width, size) <= lines) return text ?? "";
            string all = "";
            foreach (var part in text.Split(new[] { ", " }, StringSplitOptions.None))
            {
                string longer = all.Length == 0 ? part : all + ", " + part;
                if (all.Length > 0 && LegendText.Lines(LegendText.Body, longer, width, size) > lines) break;
                all = longer;
            }
            return all;
        }

        public static string Join(string separator, IEnumerable<string> parts) => string.Join(separator, parts.Where(p => !string.IsNullOrWhiteSpace(p)));

        // ---------- Pictures ----------
        /// <summary>The coloured glass of card_on, skill_on or btn_round: white art over the picture, in the class's colour.</summary>
        public static VisualElement Glass(LegendArt art, string name, float width, float height)
        {
            var e = art.Picture(0, 0, width, height, name + "_glass");
            e.AddToClassList("st-glass");
            e.AddToClassList("st-" + name);
            return e;
        }

        public static VisualElement Sliced(LegendArt art, string name, string ussClass, float width, float height)
        {
            var e = art.Picture(0, 0, width, height, name);
            e.AddToClassList(ussClass);
            return e;
        }

        /// <summary>A spell: its school's lens with its icon. The size is that of the glass; the picture is a little larger.</summary>
        public static VisualElement Lens(LegendKit kit, Spell spell, float x, float y, float size)
        {
            var box = LegendFrame.Place(new VisualElement { pickingMode = PickingMode.Ignore }, x - size / 2, y - size / 2, size, size);
            float picture = size * 1.153f, icon = Mathf.Round(size * 0.58f);
            var glass = LegendFrame.Place(new VisualElement { pickingMode = PickingMode.Ignore }, (size - picture) / 2, (size - picture) / 2, picture, picture);
            kit.Art.Set(glass, SchoolArt(spell.SchoolId), "school_evocation", true);
            box.Add(glass);
            box.Add(LegendFrame.Place(kit.Icon(spell.Id, "spell"), (size - icon) / 2, (size - icon) / 2, icon, icon));
            return box;
        }

        public static string SchoolArt(string schoolId) => "school_" + (schoolId ?? "").Substring((schoolId ?? "").IndexOf('.') + 1);

        /// <summary>For recycled rows: they change their picture often, so it is set directly. Only for small shared pictures.</summary>
        public static void Show(VisualElement e, string name, string fallback)
        {
            var texture = Resources.Load<Texture2D>("CharacterBuilder/Art/" + name);
            if (texture == null) texture = Resources.Load<Texture2D>("CharacterBuilder/Art/" + fallback);
            if (texture != null) e.style.backgroundImage = new StyleBackground(texture);
        }

        // ---------- Controls ----------
        /// <summary>A plate of glass with words; chosen it has the class's colour and a tick.</summary>
        public sealed class Plate
        {
            public const float Height = 58;
            public readonly Button Button;
            readonly string text;
            readonly VisualElement off, on, glass, tick;
            readonly Label label;

            public Plate(LegendKit kit, LegendArt art, VisualElement parent, string name, string text, Action click)
            {
                this.text = text;
                Button = kit.Press(parent, name, click, "st-plate");
                Button.Add(off = Sliced(art, "skill", "st-skill_on", 0, Height));
                Button.Add(on = Sliced(art, "skill_on", "st-skill_on", 0, Height));
                Button.Add(glass = Glass(art, "skill_on", 0, Height));
                Button.Add(tick = art.Picture(18, 15, 27, 27, "tick"));
                label = StageUi.Text(Button, text, "st-plate__name", 29, 0, 10, 56);
            }

            public static float Width(string text, bool selected) => Mathf.Ceil(LegendText.Width(LegendText.Heading, text, 21.5f)) + (selected ? 85 : 63);

            /// <summary>Returns the x for the next one.</summary>
            public float Set(bool selected, float x, float y)
            {
                float width = Width(text, selected);
                LegendFrame.Place(Button, x, y, width, Height);
                foreach (var e in new[] { off, on, glass }) e.style.width = width;
                Button.EnableInClassList("st-plate--on", selected);
                LegendStage.Show(off, selected ? 0 : 1);
                foreach (var e in new[] { on, glass, tick }) LegendStage.Show(e, selected ? 1 : 0);
                label.style.left = selected ? 50 : 29;
                label.style.width = width - (selected ? 74 : 52);
                return x + width + 4;
            }
        }

        /// <summary>The round + or − of 48 units; dark when it cannot be used.</summary>
        public static Button RoundButton(LegendKit kit, LegendArt art, VisualElement parent, string name, string sign, float x, float y, Action click)
        {
            var b = kit.Press(parent, name, click, "st-round");
            LegendFrame.Place(b, x, y, 48, 48);
            b.Add(Sliced(art, "btn_round_off", "st-round__off", 48, 48));
            b.Add(Sliced(art, "btn_round", "st-round__on", 48, 48));
            var glass = Glass(art, "btn_round", 48, 48);
            glass.AddToClassList("st-round__on");
            b.Add(glass);
            Text(b, sign, "st-round__sign", 0, 0, 48, 46);
            return b;
        }

        // ---------- Scrolling ----------
        /// <summary>
        /// A scrolling area that lives as long as its slide. Each build empties and fills it again, so it stays where it was
        /// without a jump; another key starts at the top.
        /// </summary>
        public sealed class KeptScroll
        {
            readonly ScrollView view;
            IVisualElementScheduledItem settle;
            string key;
            float at;
            bool settling;

            public KeptScroll(string ussClass)
            {
                view = Ui.Scroll("wing-scroll", ussClass);
                view.verticalScroller.valueChanged += y => { if (!settling && view.panel != null) at = y; };
                SlideUi.ScrollToFocus(view);
            }

            /// <summary>The empty area, at its place on the parent.</summary>
            public ScrollView Fill(VisualElement parent, float x, float y, float width, float height, string newKey = "")
            {
                if (newKey != key) at = 0;
                key = newKey;
                settling = true;
                view.Clear();
                parent.Add(LegendFrame.Place(view, x, y, width, height));
                float wanted = at;
                if (wanted <= 0) view.scrollOffset = Vector2.zero;
                int frames = 0;
                settle?.Pause();
                // The range is known after the layout, and the scroller may be a frame behind.
                settle = view.schedule.Execute(() =>
                {
                    if (Mathf.Abs(view.scrollOffset.y - wanted) > 0.5f) view.scrollOffset = new Vector2(0, wanted);
                    if (++frames < 2) return;
                    settling = false;
                    at = view.scrollOffset.y;
                }).Every(1).Until(() => !settling);
                return view;
            }
        }
    }
}
