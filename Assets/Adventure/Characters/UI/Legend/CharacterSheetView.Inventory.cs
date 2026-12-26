using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // The inventory: weapons, armor and money on the left parchment, everything else on the right. A click on a row opens
    // its card. Nothing can be added here: items and money come from the builder at the start, and then from the game.
    public sealed partial class CharacterSheetView
    {
        const string GearHint = "Click to wear, use or drop it";
        const float BagRow = 40, PageHeight = 710;

        VisualElement bag;
        LegendArt bagArt;
        readonly float[] bagScroll = new float[2];

        void Inventory(VisualElement root)
        {
            root.Add(bag = LegendStage.Layer());
            FillBag();
        }

        /// <summary>Bring the page up to date, if it has been opened.</summary>
        void ShowInventory()
        {
            if (bag != null) FillBag();
        }

        string CarriedText() => sheet.CarriedLb.ToString("0.#", CultureInfo.InvariantCulture) + (sheet.CapacityLb is int most ? " of " + most : "") + " lb carried";

        string State(ItemLine item) => item.PutAway ? "put away" : session.HandOf(item.Id) is string hand ? item.Attuned ? hand + ", attuned" : hand : item.Attuned ? item.Worn ? "worn, attuned" : "attuned" : item.Worn ? "worn" : null;

        // ---------- What is carried ----------
        void FillBag()
        {
            bag.Clear();
            var page = LegendStage.Layer();
            bagArt = new LegendArt(page); // goes with the rows
            var totals = Ignored(Ui.Box("totals"));
            Total(totals, sheet.CarriedLb.ToString("0.#", CultureInfo.InvariantCulture), sheet.CapacityLb is int most ? "of " + most + " lb" : "lb");
            totals.EnableInClassList("totals--over", sheet.CarriedLb > sheet.CapacityLb);
            page.Add(Tip(Heading("Carried", LeftX, 78, 412, totals), "Weight", CarriedText()));

            var money = Box("purse", LeftX - 4, 130, 420, 50);
            money.Add(bagArt.Picture(2, 1, 48, 48, "coin"));
            string coins = CharacterSession.Money(sheet.Copper);
            money.Add(Fitted(coins, "red", LegendText.Black, 30, 18, 58, 0, 350, 50));
            page.Add(Tip(money, "Money", coins));

            var groups = sheet.Items.GroupBy(GroupOf).ToDictionary(g => g.Key, g => g.OrderBy(i => Natural(i.Name), StringComparer.OrdinalIgnoreCase).ToList());
            BagSide(page, 0, LeftX, 190, groups, BagGroups[0], BagGroups[1]);
            page.Add(Heading("Belongings", RightX, 78, 412));
            BagSide(page, 1, RightX, 130, groups, BagGroups[2], BagGroups[3]);
            bag.Add(page);
        }

        void BagSide(VisualElement page, int side, float x, float y, Dictionary<string, List<ItemLine>> groups, params string[] names)
        {
            var area = Ui.Scroll("wing-scroll");
            Place(area, x - 10, y, 444, 78 + PageHeight - y);
            SlideUi.KeepScroll(area, bagScroll[side], v => bagScroll[side] = v);
            page.Add(area);
            bool any = false;
            foreach (string name in names)
            {
                if (!groups.TryGetValue(name, out var items)) continue;
                any = true;
                area.Add(Ignored(Ui.Text(name, "bag__group")));
                foreach (var item in items) area.Add(BagLine(item));
            }
            if (!any) area.Add(Ignored(Ui.Text(side == 0 ? "No weapons or armor." : "Nothing else carried.", "bag__group")));
        }

        static readonly string[] BagGroups = { "Weapons and armor", "Magic items", "Potions and supplies", "Everything else" };

        string GroupOf(ItemLine item)
        {
            string kind = rules.KindOfItem(item.Id);
            return kind == "weapon" || kind == "armor" ? BagGroups[0]
                : kind == "magic" ? BagGroups[1] : CharacterSession.IsUsedUp(rules.Item(item.Id)) ? BagGroups[2] : BagGroups[3];
        }

        VisualElement BagLine(ItemLine item)
        {
            var row = Ignored(Ui.Box("bag__row"));
            row.style.height = BagRow;
            row.Add(bagArt.Icon(rules.IconOf(item.Id), IconKind(item.Id), "bag__icon", true));
            string name = GearName(item), state = State(item);
            float room = 356 - (state == null ? 0 : LegendText.Width(LegendText.Bold, state, 16.5f) + 12);
            var label = Ignored(Ui.Text(name, "bag__name"));
            label.EnableInClassList("bag__name--away", item.PutAway);
            Fit(label, LegendText.Body, room, 20, 15);
            row.Add(label);
            if (state != null) row.Add(Ignored(Ui.Text(state, "bag__state")));
            return GearTip(row, item);
        }

        /// <summary>For things without a picture of their own.</summary>
        string IconKind(string id)
        {
            string kind = rules.KindOfItem(id);
            return kind == "weapon" || kind == "armor" ? kind : "gear";
        }
    }
}
