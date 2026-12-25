using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The shared pieces of the builder's slides on parchment. BuilderView makes a new one for every build of a slide
    /// (Context.Kit), so its pictures are let go with the slide. How it goes together:
    ///   Heading   title, rule and "1 of 2 chosen"
    ///   Columns   a wrapping box, and how wide each piece in it is
    ///   Plate     toggle for a short name          Row    chip, name, summary, reason, tick
    ///   Card      parchment card with free content  List   search field and grouped rows with a scroll of its own
    ///   Tabs, Stepper, Field, Info, Note, Chip, Tip
    /// Clickable pieces take a name starting with "s:": the keyboard focus finds its way back to it after a rebuild.
    /// Styles: the "Kit" part of Legend.uss.
    /// </summary>
    public sealed class LegendKit
    {
        public const float Gap = 8, PlateHeight = 58;
        const float SmallestName = 16;

        public readonly LegendArt Art;
        public readonly LegendTips Tips;
        public readonly LegendLook Look;
        /// <summary>The room on the parchment, in units. Children of an indented box have less: pass that along.</summary>
        public readonly float Width;
        readonly CharacterRules rules;

        public LegendKit(CharacterRules rules, LegendArt art, LegendTips tips, LegendLook look, float width)
        {
            this.rules = rules;
            Art = art;
            Tips = tips;
            Look = look;
            Width = width;
        }

        // ---------- Text ----------
        /// <summary>A wrapping line of text that lets the pointer through. Without a class it is body text.</summary>
        public Label Text(VisualElement parent, string text, params string[] classes)
        {
            var label = Ui.Text(text, classes);
            label.AddToClassList("kit-text");
            label.pickingMode = PickingMode.Ignore;
            parent.Add(label);
            return label;
        }

        /// <summary>Teal hint under a heading or a list.</summary>
        public Label Note(VisualElement parent, string text) => Text(parent, text, "kit-note");

        /// <summary>
        /// Section title with a rule and, at the right, a counter such as "1 of 2 chosen" (teal when done, red when not).
        /// A title too long for one line wraps and has no rule.
        /// </summary>
        public VisualElement Heading(VisualElement parent, string title, string counter = null, bool done = true, string tag = null, float width = 0)
        {
            if (width <= 0) width = Width;
            var row = Box(parent, "kit-heading");
            float room = width - 40;
            if (counter != null) room -= LegendText.Width(LegendText.Bold, counter, 18) + 16;
            if (tag != null) room -= LegendText.Width(LegendText.Bold, tag, 16) + 14;
            bool fits = LegendText.Width(LegendText.Heading, title, 26) <= room;
            var name = Text(row, title, "kit-heading__text");
            name.style.fontSize = fits ? LegendText.Fit(LegendText.Heading, title, room, 38, 26) : 24;
            if (!fits) name.AddToClassList("kit-heading__text--long");
            if (tag != null) Text(row, tag, "kit-heading__tag");
            if (fits) Box(row, "kit-heading__rule");
            if (counter != null) Text(row, counter, "kit-heading__count", done ? "kit-heading__count--done" : "kit-heading__count--open");
            return row;
        }

        /// <summary>The counter's words for a slot: "1 of 2 chosen".</summary>
        public static string Count(ChoiceSlot slot) => slot.Selected.Count + " of " + slot.Choose + " chosen";

        /// <summary>"Saves  Intelligence, Wisdom": bold label, then the words, wrapping between them. Nothing when there are none.</summary>
        public void Info(VisualElement parent, string label, IEnumerable<string> words, string id = null)
        {
            var list = words?.Where(w => !string.IsNullOrWhiteSpace(w)).ToList();
            if (list == null || list.Count == 0) return;
            var row = Box(parent, "kit-info");
            Text(row, label, "kit-info__label");
            for (int i = 0; i < list.Count; i++) Text(row, list[i] + (i < list.Count - 1 ? "," : ""), "kit-info__word");
            if (id != null) Tip(row, id);
        }

        public void Info(VisualElement parent, string label, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var row = Box(parent, "kit-info", "kit-info--long");
            Text(row, label, "kit-info__label");
            Text(row, value, "kit-info__value");
        }

        // ---------- Boxes ----------
        public VisualElement Box(VisualElement parent, params string[] classes)
        {
            var e = Ui.Box(classes);
            e.pickingMode = PickingMode.Ignore;
            parent.Add(e);
            return e;
        }

        /// <summary>A wrapping box for pieces of equal width: as many columns of at least 'least' units as fit, up to 'most'.</summary>
        public VisualElement Columns(VisualElement parent, float width, float least, int most, out float each)
        {
            int columns = Mathf.Max(1, Mathf.Min(most, (int)((width + Gap) / (least + Gap))));
            each = Mathf.Floor((width + Gap) / columns - Gap - 0.5f); // a little less, so that rounding never wraps the last one
            return Box(parent, "kit-columns");
        }

        // ---------- Pictures and tips ----------
        /// <summary>
        /// White icon of a compendium entry on the class's round chip. Entries without a picture of their own get the one of
        /// their kind, so any id works; without an id give the kind: feature, gear, spell, trait, skill, armor, weapon, background.
        /// </summary>
        public VisualElement Chip(VisualElement parent, string id, string kind = null, float size = 46)
        {
            var chip = Box(parent, "kit-chip");
            chip.style.width = size;
            chip.style.height = size;
            var art = Look.ClassArt("chip");
            float edge = size * 0.11f; // the picture has a shadow around it
            chip.Add(Art.Picture(-edge, -edge, size + 2 * edge, size + 2 * edge, art));
            var icon = Icon(id, kind);
            icon.style.position = Position.Absolute;
            icon.style.left = icon.style.top = Mathf.Round(size * 0.2f);
            icon.style.width = icon.style.height = Mathf.Round(size * 0.6f);
            chip.Add(icon);
            return chip;
        }

        /// <summary>The same icon alone; class kit-icon gives it its colour, the caller its size.</summary>
        public VisualElement Icon(string id, string kind = null)
        {
            if (rules.Data.Find(id) is Proficiency p && p.Reference != null) id = p.Reference;
            return Art.Icon(id, kind ?? KindOf(id), "kit-icon");
        }

        string KindOf(string id)
        {
            if (rules.Data.Find(id) is Gear gear) return gear.IsWeapon ? "weapon" : gear.IsArmor ? "armor" : "gear";
            string kind = id == null ? null : id.Substring(0, Mathf.Max(0, id.IndexOf('.')));
            return Kinds.Contains(kind) ? kind : "feature";
        }

        static readonly HashSet<string> Kinds = new HashSet<string> { "feature", "gear", "spell", "trait", "skill", "background" };

        /// <summary>
        /// Name, one line and the full rules of an entry on hover or focus. A click keeps it open; on something to choose
        /// (choice) the right button does. Nothing happens for an unknown id.
        /// </summary>
        public T Tip<T>(T element, string id, bool choice = false) where T : VisualElement
        {
            var entry = rules.Data.Find(id);
            if (entry == null) return element;
            // The summaries of the others are the first sentence of the text itself.
            bool own = entry is Gear || entry is Spell || entry is Race || entry is Subrace || entry is CharacterClass || entry is Skill || entry is Language;
            return Tip(element, entry.Name, own ? rules.Summary(id) : null, () => rules.Describe(id), choice);
        }

        public T Tip<T>(T element, string title, string summary, Func<IEnumerable<string>> text = null, bool choice = false) where T : VisualElement
        {
            element.pickingMode = PickingMode.Position;
            element.AddManipulator(new LegendTip(Tips, new TipText { Title = title, Summary = summary, Text = text, Choice = choice }));
            return element;
        }

        // ---------- Things to choose ----------
        /// <summary>Whether all these names can stand on plates of this width; if not, use rows.</summary>
        public static bool FitsPlate(string name, float width, bool note = false) =>
            LegendText.Width(LegendText.Heading, name, SmallestName) <= width - 54 - (note ? 32 : 0);

        /// <summary>
        /// Toggle for a short name, with an optional short note at the right ("Int"). Chosen: dark glass instead of parchment.
        /// A blocked plate is faded and says why in a second line; it still has its tip.
        /// </summary>
        public Button Plate(VisualElement parent, string name, string text, float width, bool selected, Action click,
            string note = null, string blocked = null, string id = null)
        {
            var plate = Press(parent, name, click, "plate");
            plate.style.width = width;
            plate.EnableInClassList("plate--on", selected);
            plate.EnableInClassList("plate--blocked", blocked != null);
            Art.Set(plate, selected ? "skill_on" : "skill");
            if (selected) RaceParts.Glass(this, plate, "skill_on_glass", "pick-plate__glass"); // the class's colour
            if (blocked != null) note = null; // the reason needs the whole width
            var words = Box(plate, "plate__words");
            float room = width - 54 - (note == null ? 0 : LegendText.Width(LegendText.Body, note, 16.5f) + 6);
            Text(words, text, "plate__name").style.fontSize = LegendText.Fit(LegendText.Heading, text, room, blocked == null ? 21.5f : 19, SmallestName);
            if (blocked != null) Text(words, blocked, "plate__why");
            if (note != null) Text(plate, note, "plate__note");
            if (blocked != null) Tip(plate, text, blocked, id == null ? (Func<IEnumerable<string>>)null : () => rules.Describe(id), true);
            else if (id != null) Tip(plate, id, true);
            return plate;
        }

        /// <summary>
        /// One option over the width given: icon chip (icon = compendium id, or "" for none), name, summary, why it is
        /// blocked, and a tick when chosen. Pass click = null for a row that has its own controls: add them to it.
        /// </summary>
        public VisualElement Row(VisualElement parent, string name, string icon, string title, string summary, float width,
            bool selected, Action click, string blocked = null, string id = null)
        {
            VisualElement row = click == null ? Box(parent, "kit-row") : Press(parent, name, click, "kit-row");
            row.style.width = width;
            row.EnableInClassList("kit-row--on", selected);
            row.EnableInClassList("kit-row--blocked", blocked != null);
            if (icon != "") Chip(row, icon ?? id);
            var words = Box(row, "kit-row__words");
            Text(words, title, "kit-row__name");
            if (!string.IsNullOrEmpty(summary)) Text(words, summary, "kit-row__summary");
            if (blocked != null) Text(words, blocked, "kit-row__why");
            if (click != null) Mark(row, selected);
            if (id != null) Tip(row, id, click != null);
            return row;
        }

        /// <summary>
        /// A parchment card to click: put what you like in it (Picture, Text...). It has a brass frame and a tick at the top
        /// right when chosen. For text only, give title and body.
        /// </summary>
        public Button Card(VisualElement parent, string name, string title, string body, float width, bool selected, Action click,
            string blocked = null, string id = null)
        {
            var card = Press(parent, name, click, "kit-card");
            card.style.width = width;
            card.EnableInClassList("kit-card--on", selected);
            card.EnableInClassList("kit-card--blocked", blocked != null);
            if (title != null) Text(card, title, "kit-card__name").style.fontSize = LegendText.Fit(LegendText.Heading, title, width - 66, 26, 18);
            if (!string.IsNullOrEmpty(body)) Text(card, body, "kit-row__summary");
            if (blocked != null) Text(card, blocked, "kit-row__why");
            Mark(card, selected).AddToClassList("kit-mark--corner");
            if (id != null) Tip(card, id, true);
            return card;
        }

        /// <summary>The tick, so that chosen is not shown by colour alone. Its room is there from the start.</summary>
        VisualElement Mark(VisualElement parent, bool on)
        {
            var mark = Box(parent, "kit-mark");
            mark.EnableInClassList("kit-mark--on", on);
            Box(mark, "kit-mark__tick");
            return mark;
        }

        /// <summary>A button that holds other elements, without any of the theme's looks.</summary>
        public Button Press(VisualElement parent, string name, Action click, params string[] classes)
        {
            var button = new Button(click) { name = name, enableRichText = false };
            button.RemoveFromClassList(Button.ussClassName);
            button.AddToClassList("kit-press");
            foreach (var c in classes) button.AddToClassList(c);
            parent?.Add(button);
            return button;
        }

        // ---------- Controls ----------
        /// <summary>− value +. Null for a side that cannot go further.</summary>
        public VisualElement Stepper(VisualElement parent, string name, string value, Action less, Action more)
        {
            var box = Box(parent, "kit-stepper");
            Step(box, name + "\u2212", "\u2212", less);
            Text(box, value, "kit-stepper__value");
            Step(box, name + "+", "+", more);
            return box;
        }

        void Step(VisualElement box, string name, string sign, Action click)
        {
            var b = Press(box, name, click, "kit-step");
            b.text = sign;
            b.SetEnabled(click != null);
        }

        /// <summary>Plates in a row of which one is on (gold). The names are "s:tab:" + key.</summary>
        public VisualElement Tabs(VisualElement parent, IEnumerable<(string key, string text)> tabs, string current, Action<string> pick)
        {
            var row = Box(parent, "kit-tabs");
            foreach (var (key, text) in tabs)
            {
                bool on = key == current;
                var b = Plaque(Art, text, on ? "plaque plaque--gold" : "plaque", () => { if (!on) pick(key); });
                b.name = "s:tab:" + key;
                b.style.width = PlaqueWidth(text);
                b.style.height = 42;
                b.AddToClassList("kit-tab");
                row.Add(b);
            }
            return row;
        }

        /// <summary>
        /// Text field on parchment, with its label above it (or null). 'changed' comes at every key: write the draft and call
        /// Context.SaveQuietly there, not Changed. A height above 0 makes it multiline.
        /// </summary>
        public TextField Field(VisualElement parent, string name, string label, string value, Action<string> changed,
            string placeholder = null, int maxLength = -1, float height = 0)
        {
            var box = Box(parent, "kit-field-box");
            if (label != null) Text(box, label, "kit-field-label");
            var field = new TextField { name = name, multiline = height > 0, maxLength = maxLength };
            field.AddToClassList("kit-field");
            if (height > 0)
            {
                field.AddToClassList("kit-field--area");
                field.style.height = height;
            }
            if (!string.IsNullOrEmpty(placeholder)) field.textEdition.placeholder = placeholder;
            field.SetValueWithoutNotify(value ?? "");
            field.RegisterValueChangedCallback(e => changed(e.newValue ?? ""));
            box.Add(field);
            return field;
        }

        /// <summary>What a List remembers between builds: keep one per list in the slide.</summary>
        public sealed class ListState { public string Search = ""; public float Scroll; }

        /// <summary>
        /// Search field and a scrolling list of its own, grouped (group name null or "" = no title). It keeps its search text
        /// and scroll position in 'state'. 'row' adds one entry to the parent it gets, at the width given; 'texts' are what the
        /// search looks in. In a wide place the rows stand in two columns.
        /// </summary>
        public void List<T>(VisualElement parent, string name, ListState state, float width, float height, IEnumerable<(string group, IEnumerable<T> items)> groups,
            Func<VisualElement, T, float, VisualElement> row, Func<T, string[]> texts, string placeholder = "Search")
        {
            var parts = new List<(VisualElement header, List<(VisualElement element, string[] texts)> rows)>();
            Label none = null;
            void Filter()
            {
                bool any = false;
                foreach (var (header, rows) in parts)
                {
                    bool visible = false;
                    foreach (var (element, words) in rows)
                    {
                        bool match = SlideUi.Matches(state.Search, words);
                        element.style.display = match ? DisplayStyle.Flex : DisplayStyle.None;
                        visible |= match;
                    }
                    if (header != null) header.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                    any |= visible;
                }
                none.style.display = any ? DisplayStyle.None : DisplayStyle.Flex;
            }

            Field(parent, "s:search:" + name, null, state.Search, text => { state.Search = text; Filter(); }, placeholder).AddToClassList("kit-search");
            var scroll = Ui.Scroll("kit-list", "wing-scroll");
            scroll.style.height = height;
            scroll.style.width = width;
            parent.Add(scroll);
            foreach (var (group, items) in groups)
            {
                var header = string.IsNullOrEmpty(group) ? null : Text(scroll, group, "kit-list__group");
                var box = Columns(scroll, width - 34, 380, 2, out float each); // 34: the frame and the scroll bar
                parts.Add((header, items.Select(i => (row(box, i, each), texts(i))).ToList()));
            }
            none = Text(scroll, "Nothing matches the search.", "kit-note");
            Filter();
            SlideUi.KeepScroll(scroll, state.Scroll, y => state.Scroll = y);
            SlideUi.ScrollToFocus(scroll);
        }

        // ---------- Plaques ----------
        /// <summary>A glass button with words: classes "plaque", "plaque plaque--gold" "plaque plaque--next" (the large one)
        /// or "plaque plaque--text" (words only).</summary>
        public static Button Plaque(LegendArt art, string text, string classes, Action click)
        {
            var b = new Button(click) { text = text, enableRichText = false };
            b.RemoveFromClassList(Button.ussClassName);
            foreach (var c in classes.Split(' ')) b.AddToClassList(c);
            if (!classes.Contains("--text")) art.Set(b, classes.Contains("next") ? "plaque_next" : classes.Contains("gold") || classes.Contains("danger") ? "plaque_on" : "plaque_btn");
            return b;
        }

        /// <summary>The width a plaque needs for its words.</summary>
        public static float PlaqueWidth(string text, bool next = false) =>
            next ? Mathf.Max(196, Mathf.Ceil(LegendText.Width(LegendText.Heading, text, 21) + 62)) : Mathf.Max(96, Mathf.Ceil(LegendText.Width(LegendText.Bold, text, 17) + 56));
    }
}
