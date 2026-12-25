using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The left page of the spell slide: search, the eight schools, and the list. Its elements are kept and moved into each
    /// rebuilt slide, so the search, the scroll position and the rows stay as they are when a spell is chosen.
    /// </summary>
    internal sealed class SpellList
    {
        const float X = 488, RowHeight = 70, Width = 612, Lens = 54;
        static readonly string[] Schools = { "abjuration", "conjuration", "divination", "enchantment", "evocation", "illusion", "necromancy", "transmutation" };

        /// <summary>One recycled row. Handlers are added once and read the option the row shows now.</summary>
        sealed class Row
        {
            public ChoiceOption Option;
            public int Index;
            public readonly TipText Tip = new TipText { Choice = true };
            public Button Button;
            public VisualElement Glass, Icon, Tick, Line;
            public Label Name, Facts, Add, State;
        }

        readonly VisualElement root = LegendStage.Layer();
        readonly LegendArt art;
        readonly ListView list;
        readonly TextField field;
        readonly Label hint, none;
        readonly Dictionary<string, Button> lenses = new Dictionary<string, Button>();
        readonly List<ChoiceOption> shown = new List<ChoiceOption>();
        readonly Dictionary<string, string> facts = new Dictionary<string, string>();
        BuilderContext context;
        ChoiceSlot slot;
        string search = "", school = "", empty;
        float scroll;

        public SpellList(BuilderContext context)
        {
            this.context = context;
            art = new LegendArt(root);
            var kit = context.Kit;
            var box = StageUi.Box(root, "st-box", X, 168, 300, 46);
            field = kit.Field(box, "s:search:spells", null, "", text => { search = text; Filter(true); }, "Search by name or damage");
            for (int i = 0; i < Schools.Length; i++)
            {
                string id = Schools[i], name = char.ToUpperInvariant(id[0]) + id.Substring(1);
                var lens = LegendFrame.Place(kit.Press(root, "s:school:" + id, () => { school = school == id ? "" : id; Filter(true); }, "st-school"), X + 304 + i * 38.5f, 171, 38, 38);
                var picture = art.Picture(-3, -3, 44, 44, "school_" + id); // the ring of the button goes around the glass
                lens.Add(picture);
                kit.Tip(lens, name, "Show only these. Click again for all.", null, true);
                lenses.Add(id, lens);
            }
            hint = StageUi.Text(root, "", "st-hint", X + 306, 212, 306, 22);
            list = new ListView
            {
                fixedItemHeight = RowHeight,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                selectionType = SelectionType.None,
                makeItem = MakeRow,
                bindItem = BindRow,
                unbindItem = (e, _) => ((Row)e.userData).Option = null,
                makeNoneElement = () => new VisualElement(),
                itemsSource = shown,
            };
            list.AddToClassList("st-list");
            list.AddToClassList("wing-scroll");
            root.Add(LegendFrame.Place(list, X - 6, 240, Width + 18, 562));
            none = StageUi.Text(root, "", "kit-note", X, 250, Width - 30, 60);
            var view = list.Q<ScrollView>();
            if (view != null)
            {
                view.mouseWheelScrollSize = Ui.WheelStep;
                view.verticalScroller.valueChanged += y => { if (root.panel != null) scroll = y; };
            }
        }

        /// <summary>Another list comes: start at its top, without the filters.</summary>
        public void ToTop()
        {
            search = school = "";
            field.SetValueWithoutNotify("");
            scroll = 0;
        }

        public void Show(VisualElement parent, ChoiceSlot newSlot, BuilderContext newContext, string whyEmpty)
        {
            if (slot != null && slot.Key != newSlot.Key) ToTop();
            context = newContext;
            slot = newSlot;
            empty = whyEmpty;
            float wanted = scroll;
            parent.Add(root);
            Filter(false);
            // The list normally keeps its position when it is moved; put it back if it did not.
            root.schedule.Execute(() =>
            {
                var view = list.Q<ScrollView>();
                if (view != null && Mathf.Abs(view.scrollOffset.y - wanted) > 1) view.scrollOffset = new Vector2(0, wanted);
            });
        }

        void Filter(bool toTop)
        {
            shown.Clear();
            foreach (var o in slot.Options)
            {
                if (!context.Rules.Data.TryGet<Spell>(o.Key, out var spell)) { if (school.Length == 0 && SlideUi.Matches(search, o.Label)) shown.Add(o); continue; }
                if (school.Length > 0 && spell.SchoolId != "school." + school) continue;
                if (SlideUi.Matches(search, spell.Name, Facts(spell))) shown.Add(o);
            }
            // At higher levels the new spells are what one looks for: the highest first.
            if (shown.Any(o => LevelOf(o) > 1))
            {
                var sorted = shown.OrderByDescending(LevelOf).ToList();
                shown.Clear();
                shown.AddRange(sorted);
            }
            foreach (var lens in lenses)
            {
                lens.Value.EnableInClassList("st-school--on", lens.Key == school);
                lens.Value.EnableInClassList("st-school--none", lens.Key != school && !Any(lens.Key));
            }
            hint.text = school.Length == 0 ? "Show one school" : "Only " + school + ", click again for all";
            none.text = shown.Count > 0 ? "" : empty ?? "Nothing matches the search.";
            list.RefreshItems();
            if (toTop && shown.Count > 0 && root.panel != null) list.ScrollToItem(0);
        }

        int LevelOf(ChoiceOption o) => context.Rules.Data.TryGet<Spell>(o.Key, out var spell) ? spell.Level : 0;

        bool Any(string id)
        {
            foreach (var o in slot.Options)
                if (context.Rules.Data.TryGet<Spell>(o.Key, out var s) && s.SchoolId == "school." + id) return true;
            return false;
        }

        // ---------- Rows ----------
        VisualElement MakeRow()
        {
            var element = new VisualElement();
            var row = new Row();
            element.userData = row;
            element.AddToClassList("st-list__item");
            var kit = context.Kit;
            row.Line = StageUi.Box(element, "st-line", 66, 0, Width - 90, 1);
            var b = row.Button = LegendFrame.Place(kit.Press(element, null, () =>
            {
                if (row.Option != null) ChoiceControl.Click(slot, row.Option, context);
            }, "st-pick"), 0, 1, Width - 14, 66);
            row.Glass = art.Picture(3, 2, Lens * 1.153f, Lens * 1.153f, "school_evocation");
            b.Add(row.Glass);
            row.Icon = LegendFrame.Place(new VisualElement { pickingMode = PickingMode.Ignore }, 18, 17, 31, 31);
            row.Icon.AddToClassList("kit-icon");
            b.Add(row.Icon);
            row.Name = StageUi.Text(b, "", "st-pick__name", 74, 5, 380, 34);
            row.Facts = StageUi.Text(b, "", "st-pick__facts", 74, 34, 386, 24);
            row.Add = StageUi.Text(b, "", "plaque", 476, 12, 116, 42);
            art.Set(row.Add, "plaque_btn");
            row.Tick = art.Picture(458, 18, 30, 30, "tick");
            b.Add(row.Tick);
            row.State = StageUi.Text(b, "", "st-pick__state", 492, 21, 104, 24);
            b.AddManipulator(new LegendTip(kit.Tips, row.Tip));
            b.RegisterCallback<FocusInEvent>(_ =>
            {
                // Tabbing goes on into the rows that are not made yet.
                if (KeyboardFocus.Active && row.Option != null) list.ScrollToItem(Mathf.Min(row.Index + 1, shown.Count - 1));
            });
            return element;
        }

        void BindRow(VisualElement element, int index)
        {
            var row = (Row)element.userData;
            var option = index >= 0 && index < shown.Count ? shown[index] : null;
            row.Option = option;
            row.Index = index;
            if (option == null) return;
            context.Rules.Data.TryGet<Spell>(option.Key, out var spell);
            row.Button.name = "s:slot:" + slot.Key + ":" + option.Key;
            row.Tip.Title = option.Label;
            row.Tip.Summary = option.Summary;
            row.Tip.Text = () => context.Rules.Describe(option.Key);
            StageUi.Show(row.Glass, StageUi.SchoolArt(spell?.SchoolId), "school_evocation");
            StageUi.Show(row.Icon, "Icons/" + option.Key, "Icons/spell");
            row.Name.text = option.Label;

            bool on = slot.Selected.Contains(option.Key), blocked = option.Blocked != null && !on;
            bool always = blocked && option.Blocked.StartsWith("Always", StringComparison.Ordinal);
            row.Facts.text = blocked ? option.Blocked : spell == null ? option.Summary ?? "" : Facts(spell);
            row.Button.EnableInClassList("st-pick--on", on);
            row.Button.EnableInClassList("st-pick--blocked", blocked && !always);
            row.Button.EnableInClassList("st-pick--always", always);
            LegendStage.Show(row.Line, on || index == 0 ? 0 : 1);
            var words = Words(slot.Key);
            bool free = !on && !blocked && !slot.Done || slot.Choose == 1 && !on && !blocked;
            row.Add.text = words.add;
            LegendStage.Show(row.Add, free ? 1 : 0);
            LegendStage.Show(row.Tick, on || always ? 1 : 0);
            row.State.text = on ? words.has : always ? "Always" : blocked ? "" : words.full;
            LegendStage.Show(row.State, free ? 0 : 1);
            row.State.EnableInClassList("st-pick__state--on", on || always);
        }

        static (string add, string has, string full) Words(string key)
        {
            switch (key)
            {
                case "spells/book": return ("Add", "In your book", "Book is full");
                case "spells/prepared": return ("Prepare", "Prepared", "None left");
                default: return ("Add", "Known", "None left");
            }
        }

        /// <summary>"Evocation · 15-foot cone · fire · concentration": what decides between spells; the tip has the rest.</summary>
        string Facts(Spell s)
        {
            string key = slot.Key + s.Id;
            if (facts.TryGetValue(key, out var text)) return text;
            var data = context.Rules.Data;
            string time = s.CastingTime == "1 action" ? null : s.CastingTime == "1 bonus action" ? "Bonus action" : s.CastingTime == "1 reaction" ? "Reaction" : s.CastingTime;
            var area = s.RangeKind == "self" ? s.AreaOfEffect : null;
            string range = area == null ? s.Range : area.Size + "-foot " + area.Type;
            var parts = new List<string> { s.Level > 0 && slot.Options.Any(o => LevelOf(o) > 1) ? "Level " + s.Level : null, data.Find(s.SchoolId)?.Name, time, range };
            parts.AddRange((s.DamageTypeIds ?? new List<string>()).Take(2).Select(d => data.Find(d)?.Name.ToLowerInvariant()));
            if (s.Concentration) parts.Add("concentration");
            if (s.Ritual) parts.Add("ritual");
            return facts[key] = StageUi.Join(" \u00b7 ", parts);
        }
    }
}
