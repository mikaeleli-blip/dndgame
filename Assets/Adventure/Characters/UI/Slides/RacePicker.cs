using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The dark glass panel with all options of one choice, beside the plate that opened it. A click picks and closes; Esc, a
    /// click elsewhere or tabbing away closes it. Make one per build of a slide: any change builds the slide again without it.
    /// </summary>
    internal sealed class RacePicker
    {
        const float Width = 462, Tallest = 640, Row = 58, Bottom = 890;
        const int SearchFrom = 9;

        readonly BuilderContext context;
        readonly float x;
        readonly bool tipsAtRight;
        readonly Func<ChoiceSlot, string> help;
        readonly Action<string> focusNext;
        VisualElement panel, watched;
        Button opener;

        /// <param name="tipsAtRight">Which side of the panel has room for the rules of an option.</param>
        /// <param name="help">The line under the title.</param>
        /// <param name="focusNext">SlideBase.FocusNext: the plate has the focus after a pick.</param>
        public RacePicker(BuilderContext context, float x, bool tipsAtRight, Func<ChoiceSlot, string> help, Action<string> focusNext)
        {
            this.context = context;
            this.x = x;
            this.tipsAtRight = tipsAtRight;
            this.help = help;
            this.focusNext = focusNext;
        }

        public void Toggle(ChoiceSlot slot, int index, Button plate)
        {
            bool same = opener == plate;
            Close(false);
            if (!same) Open(slot, index, plate);
        }

        public bool Close(bool focusPlate = true)
        {
            if (panel == null) return false;
            var (old, plate) = (panel, opener);
            panel = null;
            opener = null;
            watched?.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            watched = null;
            var tips = context.Kit.Tips;
            tips.Hide();
            (tips.WingLeft, tips.WingRight, tips.WingBottom) = wings;
            old.RemoveFromHierarchy();
            if (focusPlate && plate?.panel != null) plate.Focus();
            return true;
        }

        (float, float, float) wings;

        void Open(ChoiceSlot slot, int index, Button plate)
        {
            var kit = context.Kit;
            opener = plate;
            bool search = slot.Options.Count >= SearchFrom;
            float top = search ? 152 : 100, height = Mathf.Min(Tallest, top + slot.Options.Count * Row + 20);
            float at = context.Stage.WorldToLocal(plate.worldBound).center.y;
            panel = LegendFrame.Place(Ui.Box("picker"), x, Mathf.Clamp(at - height / 2, 80, Bottom - height), Width, height);
            panel.focusable = true; // a click between the rows keeps the focus in here
            panel.tabIndex = -1;
            kit.Art.Set(panel, "card_dark");
            context.Stage.Add(panel);

            string title = Caption(slot, context.Rules.Data);
            RaceParts.Line(panel, title, "picker__title", 30, 18, Width - 60, 40, LegendText.Fit(LegendText.Line, title, Width - 60, 34, 20));
            var line = LegendFrame.Text(help?.Invoke(slot) ?? slot.Help ?? "You can change it at any time.", "picker__help", 30, 60, Width - 48, 24);
            panel.Add(line);

            var rows = new List<(VisualElement row, ChoiceOption option)>();
            Label none = null;
            TextField field = null;
            if (search)
            {
                field = kit.Field(panel, "s:search:" + slot.Key, null, "", text =>
                {
                    bool any = false;
                    foreach (var (row, option) in rows)
                    {
                        bool match = SlideUi.Matches(text, option.Label, option.Summary, option.Group);
                        row.style.display = match ? DisplayStyle.Flex : DisplayStyle.None;
                        any |= match;
                    }
                    none.style.display = any ? DisplayStyle.None : DisplayStyle.Flex;
                }, "Search " + slot.Options.Count + " " + Noun(slot));
                field.AddToClassList("picker__search");
            }

            var list = Ui.Scroll("picker__list");
            LegendFrame.Place(list, 18, top, Width - 32, height - top - 18);
            panel.Add(list);
            string current = index < slot.Selected.Count ? slot.Selected[index] : null;
            foreach (var option in slot.Options) rows.Add((Option(list, slot, index, option, current), option));
            none = kit.Text(list, "Nothing matches the search.", "picker__none");
            none.style.display = DisplayStyle.None;
            RaceParts.KeepScroll(list, Mathf.Max(0, (slot.Options.FindIndex(o => o.Key == current) - 2) * Row), _ => { });

            // The rules of an option open beside the panel, not over the list.
            var tips = kit.Tips;
            tips.Hide();
            wings = (tips.WingLeft, tips.WingRight, tips.WingBottom);
            (tips.WingLeft, tips.WingRight, tips.WingBottom) = tipsAtRight ? (x + Width + 6, 10000f, 1000f) : (-10000f, x - 6, 1000f);

            for (watched = panel; watched.hierarchy.parent != null && !(watched is BuilderView);) watched = watched.hierarchy.parent;
            watched.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            // Esc in the search field gives the focus to the screen, Tab after the last row to what follows: close as well.
            var mine = panel;
            panel.RegisterCallback<FocusOutEvent>(e =>
            {
                if (!(e.relatedTarget is VisualElement to) || mine.Contains(to)) return;
                bool back = to.Contains(mine);
                context.Stage.schedule.Execute(() => { if (panel == mine) Close(back); });
            });
            var first = (VisualElement)field ?? rows.Select(r => r.row).FirstOrDefault();
            context.Stage.schedule.Execute(() => { if (panel == mine) first?.Focus(); });
            Motion.Enter(panel, 0.16f, 0, 6);
        }

        void OnPointerDown(PointerDownEvent e)
        {
            if (panel == null || !(e.target is VisualElement v)) return;
            if (panel.Contains(v) || opener != null && opener.Contains(v)) return; // on its own plate the click closes it
            if (context.Kit.Tips.Contains(v)) return;
            Close(false);
        }

        VisualElement Option(VisualElement list, ChoiceSlot slot, int index, ChoiceOption option, string current)
        {
            var kit = context.Kit;
            bool on = option.Key == current;
            string blocked = on ? null : option.Blocked ?? (!slot.AllowDuplicates && slot.Selected.Contains(option.Key) ? "Already chosen" : null);
            var row = kit.Press(list, "s:option:" + slot.Key + ":" + option.Key, () => { if (blocked == null) Choose(slot, index, option.Key); }, "picker__row");
            row.EnableInClassList("picker__row--on", on);
            float left = 12;
            var spell = context.Rules.Data.Find(option.RefId) as Spell;
            VisualElement picture = null;
            if (spell?.SchoolId != null)
            {
                picture = kit.Box(row);
                picture.Add(kit.Art.Picture(0, 0, 58, 58, "school_" + RaceParts.ArtName(spell.SchoolId), "gear_off"));
                var icon = LegendFrame.Place(kit.Icon(option.RefId), 14, 14, 30, 30);
                picture.Add(icon);
                LegendFrame.Place(picture, 6, 0, 58, 58);
            }
            else if (option.RefId != null && slot.Kind != "language" && slot.Kind != "ability")
            {
                picture = kit.Chip(row, option.RefId, null, 44);
                LegendFrame.Place(picture, 12, 7, 44, 44);
            }
            if (picture != null) left = 74;
            float width = Width - 32 - left - 24 - (on ? 34 : 0);
            string facts = blocked ?? option.Summary, name = RaceParts.Label(slot, option.Label);
            var words = kit.Box(row);
            LegendFrame.Place(words, left, 0, width, Row);
            RaceParts.Line(words, name, "picker__name", 0, string.IsNullOrEmpty(facts) ? 17 : 5, width, 24, LegendText.Fit(LegendText.Heading, name, width, 21, 16));
            if (!string.IsNullOrEmpty(facts)) words.Add(LegendFrame.Text(facts, blocked != null ? "picker__why" : "picker__facts", 0, 29, width, 22));
            if (blocked != null)
            {
                words.style.opacity = 0.75f;
                if (picture != null) picture.style.opacity = 0.55f;
            }
            if (on) row.Add(kit.Art.Picture(Width - 32 - 58, 14, 30, 30, "tick"));
            if (option.RefId != null) kit.Tip(row, option.RefId, true);
            return row;
        }

        void Choose(ChoiceSlot slot, int index, string key)
        {
            string old = index < slot.Selected.Count ? slot.Selected[index] : null;
            if (old == key)
            {
                Close();
                return;
            }
            var (rules, draft) = (context.Rules, context.Draft);
            if (old != null && slot.Choose > 1) rules.Remove(draft, slot.Key, old);
            bool changed = rules.Pick(draft, slot.Key, key);
            // The new one takes the place of the old one, so that the plates do not trade places.
            if (draft.Choices.TryGetValue(slot.Key, out var picks) && picks.Count > index + 1 && picks[picks.Count - 1] == key)
            {
                picks.RemoveAt(picks.Count - 1);
                picks.Insert(index, key);
            }
            string plate = opener?.name;
            Close();
            if (!changed && old == null) return;
            focusNext(plate);
            context.Changed();
        }

        // ---------- Words ----------
        /// <summary>What a choice is called: "High elf cantrip", "Extra language"; for one of the race itself "Language".</summary>
        public static string Caption(ChoiceSlot slot, Compendium data)
        {
            bool own = string.IsNullOrEmpty(slot.Source) || slot.Depth > 0 || data.All<Race>().Any(r => r.Name == slot.Source)
                || data.All<Subrace>().Any(r => r.Name == slot.Source) || data.All<Adventure.Data.Background>().Any(b => b.Name == slot.Source);
            string text = own ? slot.Title : slot.Source;
            return string.IsNullOrEmpty(text) ? "Choice" : text.Substring(0, 1) + text.Substring(1).ToLowerInvariant();
        }

        static string Noun(ChoiceSlot slot)
        {
            switch (slot.Kind)
            {
                case "spell": return slot.Title == "Cantrip" || slot.Title == "Cantrips" ? "cantrips" : "spells";
                case "language": return "languages";
                case "skill": return "skills";
                case "tool": return "tools";
                default: return "options";
            }
        }
    }
}
