using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// Draws any ChoiceSlot with the kit: plates for short names, rows for options with a line of rules, and a searchable
    /// list for many. One object per slide: it remembers the search text and scroll position of each slot.
    /// </summary>
    internal sealed class ChoiceControl
    {
        const int MaxShort = 14;
        const float Indent = 16, ListHeight = 400, WideListHeight = 560;

        static readonly HashSet<string> PlateKinds = new HashSet<string> { "skill", "tool", "language", "ability", "text" };

        readonly Dictionary<string, LegendKit.ListState> lists = new Dictionary<string, LegendKit.ListState>();

        public void Build(VisualElement parent, IReadOnlyList<ChoiceSlot> slots, BuilderContext context)
        {
            if (slots == null) return;
            foreach (var slot in slots) Add(parent, slot, context);
        }

        void Add(VisualElement parent, ChoiceSlot slot, BuilderContext context)
        {
            var kit = context.Kit;
            float width = kit.Width;
            var box = kit.Box(parent, "kit-slot");
            if (slot.Depth > 0)
            {
                box.AddToClassList("kit-slot--child");
                box.style.marginLeft = Indent * (slot.Depth - 1);
                width -= Indent * slot.Depth;
            }

            kit.Heading(box, slot.Title, slot.Choose > 0 ? LegendKit.Count(slot) : null, slot.Done || !slot.Required, slot.Required ? null : "optional", width);
            if (!string.IsNullOrEmpty(slot.Help)) kit.Text(box, slot.Help);
            if (slot.Options.Count == 0)
            {
                kit.Note(box, "There is nothing to choose from here.");
                return;
            }

            // The same summary under every option says nothing about the options.
            bool summaries = slot.Options.Count == 1 || slot.Options.Select(o => o.Summary ?? "").Distinct().Count() > 1;
            bool counted = slot.AllowDuplicates && slot.Choose > 1, skills = slot.Kind == "skill";
            bool plates = !counted && (skills || slot.Options.Count <= MaxShort) && (PlateKinds.Contains(slot.Kind ?? "") || !summaries);
            if (plates)
            {
                var columns = kit.Columns(box, width, 200, 3, out float each);
                plates = slot.Options.All(o => LegendKit.FitsPlate(Label(slot, o), each, skills));
                if (plates) AddPlates(columns, slot, skills, each, context);
                else columns.RemoveFromHierarchy();
            }
            if (!plates)
            {
                if (slot.Options.Count > MaxShort) AddList(box, slot, summaries, counted, width, context);
                else
                    foreach (var group in Grouped(slot))
                    {
                        if (group.Key != "" && Grouped(slot).Count > 1) kit.Text(box, group.Key, "kit-list__group");
                        var rows = kit.Columns(box, width, 380, 2, out float row);
                        foreach (var option in group) AddRow(rows, slot, option, summaries, counted, row, context);
                    }
            }
            // Always the same line, so nothing moves at the last pick.
            if (slot.Choose > 1) kit.Note(box, counted ? "Choose " + slot.Choose + ". The same one may be taken more than once."
                : "Choose " + slot.Choose + ". Click a choice again to take it away.");
        }

        static void AddPlates(VisualElement parent, ChoiceSlot slot, bool skills, float width, BuilderContext context)
        {
            foreach (var option in slot.Options)
            {
                bool on = Count(slot, option) > 0;
                var plate = context.Kit.Plate(parent, ButtonName(slot, option), Label(slot, option), width, on, () => Click(slot, option, context),
                    skills && !string.IsNullOrEmpty(option.Summary) && option.Summary.Length < 14 ? option.Summary.Substring(0, 3) : null, option.Blocked?.Replace("Already proficient from", "Already from"), option.RefId);
                MarkFull(plate, slot, option, on);
            }
        }

        void AddList(VisualElement box, ChoiceSlot slot, bool summaries, bool counted, float width, BuilderContext context)
        {
            var kit = context.Kit;
            if (!lists.TryGetValue(slot.Key, out var state)) lists.Add(slot.Key, state = new LegendKit.ListState());

            // Always there, with room for a full choice, so the list does not move under the pointer.
            var chosen = kit.Box(box, "kit-chosen");
            chosen.style.minHeight = 36 * Mathf.Ceil(Mathf.Min(slot.Choose, slot.Options.Count) / Mathf.Max(1, Mathf.Floor(width / 200)));
            if (slot.Selected.Count == 0) kit.Note(chosen, "None chosen yet");
            foreach (var pick in slot.Selected.GroupBy(k => k))
            {
                string key = pick.Key;
                var option = slot.Options.FirstOrDefault(o => o.Key == key);
                var chip = kit.Press(chosen, "s:drop:" + slot.Key + ":" + key, () =>
                {
                    if (context.Rules.Remove(context.Draft, slot.Key, key)) context.Changed();
                }, "kit-pick");
                kit.Text(chip, (option == null ? SlideUi.Name(context.Rules.Data, key) : Label(slot, option)) + (pick.Count() > 1 ? " × " + pick.Count() : ""), "kit-pick__name");
                kit.Text(chip, "×", "kit-pick__drop");
                kit.Tip(chip, "Take it away", null, null, true);
            }

            kit.List(box, slot.Key, state, width, width > 700 ? WideListHeight : ListHeight,
                Grouped(slot).Select(g => (g.Key, (IEnumerable<ChoiceOption>)g)),
                (parent, option, each) => AddRow(parent, slot, option, summaries, counted, each, context),
                option => new[] { option.Label, option.Summary, option.Group });
        }

        static VisualElement AddRow(VisualElement parent, ChoiceSlot slot, ChoiceOption option, bool summaries, bool counted, float width, BuilderContext context)
        {
            int count = Count(slot, option);
            string icon = option.RefId == null || slot.Kind == "language" || slot.Kind == "ability" ? "" : option.RefId;
            var row = context.Kit.Row(parent, ButtonName(slot, option), icon, Label(slot, option), summaries ? option.Summary : null, width, count > 0,
                counted ? (Action)null : () => Click(slot, option, context), option.Blocked, option.RefId);
            if (counted)
                context.Kit.Stepper(row, ButtonName(slot, option), count.ToString(),
                    count == 0 ? (Action)null : () => { if (context.Rules.Remove(context.Draft, slot.Key, option.Key)) context.Changed(); },
                    option.Blocked != null || slot.Selected.Count >= slot.Choose ? (Action)null : () => { if (context.Rules.Pick(context.Draft, slot.Key, option.Key)) context.Changed(); });
            else MarkFull(row, slot, option, count > 0);
            return row;
        }

        // ---------- Rules ----------
        internal static void Click(ChoiceSlot slot, ChoiceOption option, BuilderContext context)
        {
            bool picked = Count(slot, option) > 0;
            // A blocked option stays focusable so its reason and text can be read; only an existing pick can be undone.
            if (option.Blocked != null && !picked) return;
            bool changed = picked && (option.Blocked != null || slot.AllowDuplicates)
                ? context.Rules.Remove(context.Draft, slot.Key, option.Key)
                : context.Rules.Pick(context.Draft, slot.Key, option.Key);
            if (changed) context.Changed();
        }

        /// <summary>"Fighting Style: Archery" under the heading "Fighting Style" is just "Archery".</summary>
        static string Label(ChoiceSlot slot, ChoiceOption option)
        {
            string label = option.Label ?? "", prefix = slot.Title + ": ";
            return label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? label.Substring(prefix.Length) : label;
        }

        static int Count(ChoiceSlot slot, ChoiceOption option) => slot.Selected.Count(k => k == option.Key);
        static string ButtonName(ChoiceSlot slot, ChoiceOption option) => "s:slot:" + slot.Key + ":" + option.Key;
        static List<IGrouping<string, ChoiceOption>> Grouped(ChoiceSlot slot) => slot.Options.GroupBy(o => o.Group ?? "").ToList();

        /// <summary>In a full slot the other options cannot be added: dim them. A choose-1 slot swaps, so it never looks full.</summary>
        static void MarkFull(VisualElement element, ChoiceSlot slot, ChoiceOption option, bool picked) =>
            element.EnableInClassList("kit-full", !picked && option.Blocked == null && slot.Choose > 1 && slot.Done);
    }
}
