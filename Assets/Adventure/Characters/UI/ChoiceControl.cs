using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// Draws any ChoiceSlot: chips or cards for a few options, a searchable grouped list for many. One object per slide:
    /// it remembers the search text and scroll position of each slot.
    /// </summary>
    internal sealed class ChoiceControl
    {
        const int MaxShort = 14, LongLabel = 44;

        sealed class View { public string Search = ""; public float Scroll; }
        sealed class Row { public VisualElement Element; public ChoiceOption Option; }
        sealed class Group { public VisualElement Header; public readonly List<Row> Rows = new List<Row>(); }

        readonly Dictionary<string, View> views = new Dictionary<string, View>();

        public void Build(VisualElement parent, IReadOnlyList<ChoiceSlot> slots, BuilderContext context)
        {
            if (slots == null) return;
            foreach (var slot in slots) Add(parent, slot, context);
        }

        void Add(VisualElement parent, ChoiceSlot slot, BuilderContext context)
        {
            var box = SlideUi.Box(parent, "slide-slot");
            if (slot.Depth > 0)
            {
                box.AddToClassList("slide-slot--child");
                box.style.marginLeft = 24 * slot.Depth;
            }

            var head = SlideUi.Box(box, "slide-heading");
            SlideUi.Text(head, slot.Title, "h2", "slide-shrink");
            if (!slot.Required) SlideUi.Text(head, "optional", "tag");
            if (!string.IsNullOrEmpty(slot.Source)) SlideUi.Text(head, slot.Source, "muted");
            SlideUi.Box(head, "slide-grow");
            if (slot.Choose > 0)
                SlideUi.Text(head, slot.Selected.Count + " of " + slot.Choose + " chosen", slot.Done ? "good" : "muted");
            if (!string.IsNullOrEmpty(slot.Help)) SlideUi.Text(box, slot.Help, "body", "muted");

            if (slot.Options.Count == 0)
            {
                SlideUi.Text(box, "There is nothing to choose from here.", "muted");
                return;
            }
            if (slot.Choose > 1 && slot.Done)
                SlideUi.Text(box, "To change a pick, take one away first.", "muted", "slide-small");

            if (slot.Options.Count > MaxShort) AddLong(box, slot, context);
            else AddShort(box, slot, context);
        }

        // ---------- A few options ----------
        static void AddShort(VisualElement box, ChoiceSlot slot, BuilderContext context)
        {
            bool counted = Counted(slot);
            bool rows = counted || slot.Options.Any(o => (o.Label?.Length ?? 0) > LongLabel);
            bool cards = !rows && slot.Options.Any(o => !string.IsNullOrEmpty(o.Summary) || o.Blocked != null);
            var groups = Grouped(slot);
            foreach (var group in groups)
            {
                if (groups.Count > 1 && !string.IsNullOrEmpty(group.Key)) SlideUi.Text(box, group.Key, "muted", "slide-group");
                var list = SlideUi.Box(box, rows ? "slide-rows" : cards ? "slide-cards" : "slide-chips");
                foreach (var option in group)
                {
                    if (rows) AddRow(list, slot, option, counted, context);
                    else
                    {
                        int count = Count(slot, option);
                        string name = ButtonName(slot, option);
                        Action click = () => Click(slot, option, context);
                        var button = cards
                            ? SlideUi.Card(list, name, option.Label, option.Summary, count > 0, option.Blocked, click)
                            : SlideUi.Chip(list, name, option.Label, count > 0, click);
                        MarkFull(button, slot, option, count);
                        SlideUi.Detail(button, option.RefId, context);
                    }
                }
            }
        }

        // ---------- Many options ----------
        void AddLong(VisualElement box, ChoiceSlot slot, BuilderContext context)
        {
            if (!views.TryGetValue(slot.Key, out var view)) views.Add(slot.Key, view = new View());

            // Always there, so the list does not jump under the mouse at the first pick.
            {
                var chosen = SlideUi.Box(box, "slide-chosen");
                SlideUi.Text(chosen, "Chosen", "muted", "slide-links-title");
                if (slot.Selected.Count == 0) SlideUi.Text(chosen, "None yet", "muted");
                foreach (var pick in slot.Selected.GroupBy(k => k))
                {
                    string key = pick.Key;
                    var option = slot.Options.FirstOrDefault(o => o.Key == key);
                    string label = (option?.Label ?? SlideUi.Name(context.Rules.Data, key)) + (pick.Count() > 1 ? " × " + pick.Count() : "");
                    SlideUi.Text(chosen, label, "body", "slide-chosen-name");
                    SlideUi.Button(chosen, "s:drop:" + slot.Key + ":" + key, "Remove", () =>
                    {
                        if (context.Rules.Remove(context.Draft, slot.Key, key)) context.Changed();
                    }, "btn", "btn--quiet", "btn--small", "slide-link");
                }
            }

            var groups = new List<Group>();
            Label none = null;
            void Filter()
            {
                bool any = false;
                foreach (var group in groups)
                {
                    bool visible = false;
                    foreach (var row in group.Rows)
                    {
                        bool match = SlideUi.Matches(view.Search, row.Option.Label, row.Option.Summary, row.Option.Group);
                        row.Element.style.display = match ? DisplayStyle.Flex : DisplayStyle.None;
                        visible |= match;
                    }
                    if (group.Header != null) group.Header.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                    any |= visible;
                }
                none.style.display = any ? DisplayStyle.None : DisplayStyle.Flex;
            }

            box.Add(SlideUi.Search("Search", view.Search, text => { view.Search = text; Filter(); }));
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("slide-list");
            SlideUi.KeepScroll(scroll, view.Scroll, y => view.Scroll = y);
            SlideUi.ScrollToFocus(scroll);
            box.Add(scroll);

            bool counted = Counted(slot);
            foreach (var options in Grouped(slot))
            {
                var group = new Group();
                if (!string.IsNullOrEmpty(options.Key)) group.Header = SlideUi.Text(scroll, options.Key, "slide-group", "slide-group--list");
                foreach (var option in options)
                    group.Rows.Add(new Row { Option = option, Element = AddRow(scroll, slot, option, counted, context) });
                groups.Add(group);
            }
            none = SlideUi.Text(scroll, "Nothing matches the search.", "muted", "slide-none");
            Filter();
        }

        // ---------- One full-width option ----------
        static VisualElement AddRow(VisualElement parent, ChoiceSlot slot, ChoiceOption option, bool counted, BuilderContext context)
        {
            int count = Count(slot, option);
            if (!counted)
            {
                var row = SlideUi.Button(parent, ButtonName(slot, option), "", () => Click(slot, option, context), "card", "slide-row");
                row.EnableInClassList("card--selected", count > 0);
                row.EnableInClassList("card--blocked", option.Blocked != null);
                SlideUi.Mark(row, count > 0);
                RowText(row, option);
                MarkFull(row, slot, option, count);
                SlideUi.Detail(row, option.RefId, context);
                return row;
            }

            var line = SlideUi.Box(parent, "card", "slide-row");
            line.EnableInClassList("card--selected", count > 0);
            line.EnableInClassList("card--blocked", option.Blocked != null);
            SlideUi.Mark(line, count > 0);
            RowText(line, option);
            var less = SlideUi.Button(line, ButtonName(slot, option) + "−", "−", () =>
            {
                if (context.Rules.Remove(context.Draft, slot.Key, option.Key)) context.Changed();
            }, "btn", "btn--small", "slide-step");
            SlideUi.Text(line, count.ToString(), "slide-count");
            var more = SlideUi.Button(line, ButtonName(slot, option), "+", () =>
            {
                if (context.Rules.Pick(context.Draft, slot.Key, option.Key)) context.Changed();
            }, "btn", "btn--small", "slide-step");
            less.SetEnabled(count > 0);
            more.SetEnabled(option.Blocked == null && slot.Selected.Count < slot.Choose);
            SlideUi.Detail(line, option.RefId, context);
            return line;
        }

        static void RowText(VisualElement row, ChoiceOption option)
        {
            bool wide = (option.Label?.Length ?? 0) > LongLabel;
            SlideUi.Text(row, option.Label, "slide-row-title", wide ? "slide-row-title--wide" : "slide-row-title--column");
            if (!string.IsNullOrEmpty(option.Summary)) SlideUi.Text(row, option.Summary, "muted", "slide-small", "slide-row-summary");
            if (option.Blocked != null) SlideUi.Text(row, option.Blocked, "bad", "slide-small", "slide-row-summary");
        }

        // ---------- Rules ----------
        static void Click(ChoiceSlot slot, ChoiceOption option, BuilderContext context)
        {
            if (!string.IsNullOrEmpty(option.RefId)) context.ShowDetail?.Invoke(option.RefId);
            bool picked = Count(slot, option) > 0;
            // A blocked option stays focusable so its reason and text can be read; only an existing pick can be undone.
            if (option.Blocked != null && !picked) return;
            bool changed = picked && (option.Blocked != null || slot.AllowDuplicates)
                ? context.Rules.Remove(context.Draft, slot.Key, option.Key)
                : context.Rules.Pick(context.Draft, slot.Key, option.Key);
            if (changed) context.Changed();
        }

        static bool Counted(ChoiceSlot slot) => slot.AllowDuplicates && slot.Choose > 1;
        static int Count(ChoiceSlot slot, ChoiceOption option) => slot.Selected.Count(k => k == option.Key);
        static string ButtonName(ChoiceSlot slot, ChoiceOption option) => "s:slot:" + slot.Key + ":" + option.Key;
        static List<IGrouping<string, ChoiceOption>> Grouped(ChoiceSlot slot) => slot.Options.GroupBy(o => o.Group ?? "").ToList();

        /// <summary>In a full slot the other options cannot be added: dim them. A choose-1 slot swaps, so it never looks full.</summary>
        static void MarkFull(VisualElement element, ChoiceSlot slot, ChoiceOption option, int count) =>
            element.EnableInClassList("slide-full", count == 0 && option.Blocked == null && slot.Choose > 1 && slot.Done);
    }
}
