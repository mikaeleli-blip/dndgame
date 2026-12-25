using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // The list that a roundel opens: "any martial weapon", an arcane focus, an instrument.
    internal sealed partial class EquipmentSlide
    {
        const float PickerWidth = 462, PickerHeight = 640;

        string pickerSlot, pickerOwner, pickerSearch = "";
        float pickerX, pickerY;
        bool pickerNew, pickerKept;
        readonly StageUi.KeptScroll pickerRows = new StageUi.KeptScroll("st-dark-scroll");

        void SetPicker(string slot, float roundelX, float roundelY, string owner)
        {
            pickerSlot = slot;
            pickerOwner = owner;
            pickerSearch = "";
            pickerNew = pickerKept = true;
            pickerY = roundelY - 100;
            // Beside its roundel, on the side with more room.
            pickerX = roundelX < 560 ? roundelX + 112 : roundelX - 112 - PickerWidth;
            pickerX = Mathf.Clamp(pickerX, 24, 1130 - PickerWidth);
        }

        void OpenPicker(string slot, float roundelX, float roundelY, string owner)
        {
            SetPicker(slot, roundelX, roundelY, owner);
            Refresh();
        }

        public override bool CloseOverlay()
        {
            if (pickerSlot == null) return false;
            pickerSlot = null;
            FocusNext(pickerOwner);
            Refresh();
            return true;
        }

        void Picker(VisualElement glass, List<ChoiceSlot> slots)
        {
            var slot = slots.Find(s => s.Key == pickerSlot);
            if (slot == null) { pickerSlot = null; return; }

            // A click anywhere else closes it.
            var behind = LegendFrame.Place(new VisualElement { name = "picker-behind" }, 0, 0, LegendStage.Width, 944);
            behind.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); CloseOverlay(); });
            glass.Add(behind);

            float height = Mathf.Min(PickerHeight, 172 + slot.Options.Count * 58);
            var panel = StageUi.Box(glass, "st-picker", pickerX, Mathf.Clamp(pickerY, 130, 780 - height), PickerWidth, height);
            panel.pickingMode = PickingMode.Position;
            Kit.Art.Set(panel, "card_dark");
            bool counted = slot.Choose > 1;
            StageUi.Fitted(panel, slot.Title.StartsWith("(", StringComparison.Ordinal) ? "Choose one" : slot.Title, "kicker", LegendText.Line, 30, 14, 300, 52, 34, 22);
            StageUi.Text(panel, counted ? slot.Selected.Count + " of " + slot.Choose + " chosen. The same one may be taken twice."
                : "Point at one for its rules. Click to take it.", "st-picker__help", 30, 60, 402, 24);
            var close = LegendKit.Plaque(Kit.Art, counted && slot.Done ? "Done" : "Close", counted && slot.Done ? "plaque plaque--gold" : "plaque", () => CloseOverlay());
            close.name = "s:picker:close";
            panel.Add(LegendFrame.Place(close, PickerWidth - 122, 18, 100, 42));

            Label none = null;
            var rows = new List<(VisualElement row, ChoiceOption option)>();
            void Filter()
            {
                bool any = false;
                foreach (var (row, option) in rows)
                {
                    bool match = SlideUi.Matches(pickerSearch, option.Label, option.Summary, option.Group);
                    LegendStage.Show(row, match ? 1 : 0);
                    any |= match;
                }
                LegendStage.Show(none, any ? 0 : 1);
            }
            var field = Kit.Field(StageUi.Box(panel, "st-box", 30, 94, 402, 46), "s:search:picker", null, pickerSearch, text => { pickerSearch = text; Filter(); }, "Search");
            var area = pickerRows.Fill(panel, 18, 150, 432, height - 168, slot.Key);
            foreach (var option in slot.Options) rows.Add((PickerRow(area, slot, option, counted), option));
            none = Kit.Text(area, "Nothing matches the search.", "st-picker__help");
            Filter();
            if (!pickerNew) return;
            pickerNew = false;
            FocusNext("s:search:picker");
            field.schedule.Execute(() => field.Focus());
            Motion.Enter(panel, 0.18f, 0, 8);
        }

        VisualElement PickerRow(VisualElement area, ChoiceSlot slot, ChoiceOption option, bool counted)
        {
            int count = slot.Selected.Count(k => k == option.Key);
            string name = "s:slot:" + slot.Key + ":" + option.Key;
            void Take(bool more)
            {
                if (!(more ? Rules.Pick(Draft, slot.Key, option.Key) : Rules.Remove(Draft, slot.Key, option.Key))) return;
                pickerKept = true;
                if (!counted)
                {
                    // The next open choice of the same option, if any.
                    var next = Rules.Slots(Draft, BuilderStep.Equipment).FirstOrDefault(s => !s.Done && s.Depth == slot.Depth && s.Depth > 0 && Parent(s.Key) == Parent(slot.Key));
                    pickerSlot = next?.Key;
                    pickerSearch = "";
                    if (next == null) FocusNext(pickerOwner);
                }
                Context.Changed();
            }
            VisualElement row = counted ? Kit.Box(area, "st-picker__row") : Kit.Press(area, name, () =>
            {
                if (count > 0) CloseOverlay();
                else if (option.Blocked == null) Take(true);
            }, "st-picker__row");
            row.EnableInClassList("st-picker__row--on", count > 0);
            row.EnableInClassList("st-picker__row--blocked", option.Blocked != null);
            var lens = Kit.Chip(row, option.RefId ?? option.Key, null, 46);
            lens.style.position = Position.Absolute;
            lens.style.left = 10;
            lens.style.top = 6;
            float width = counted ? 226 : count > 0 ? 300 : 336;
            StageUi.Fitted(row, StageUi.Natural(option.Label), "st-picker__name", LegendText.Heading, 68, 3, width, 32, 21, 16);
            StageUi.Text(row, option.Blocked ?? (option.RefId == null ? option.Summary : GearFacts(option.RefId, true)), option.Blocked == null ? "st-picker__facts" : "st-picker__facts st-facts--open", 68, 30, width, 24);
            if (option.RefId != null) Kit.Tip(row, option.RefId, true);
            if (counted)
            {
                StageUi.RoundButton(Kit, Kit.Art, row, name + "\u2212", "\u2212", 288, 5, () => Take(false)).SetEnabled(count > 0);
                StageUi.Text(row, count.ToString(), "st-picker__count", 334, 9, 34, 38);
                StageUi.RoundButton(Kit, Kit.Art, row, name + "+", "+", 366, 5, () => Take(true)).SetEnabled(option.Blocked == null && slot.Selected.Count < slot.Choose);
            }
            else if (count > 0) row.Add(Kit.Art.Picture(382, 15, 28, 28, "tick"));
            return row;
        }

        static string Parent(string key) => key.Substring(0, Mathf.Max(0, key.LastIndexOf('/')));
    }
}
