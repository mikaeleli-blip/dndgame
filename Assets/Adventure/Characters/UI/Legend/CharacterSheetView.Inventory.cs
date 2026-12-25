using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // The inventory: what is carried on the left parchment, the shop on the right. A click on a row opens its card.
    public sealed partial class CharacterSheetView
    {
        const string GearHint = "Click to wear, use, sell or drop it";
        const float BagRow = 40, ShopRow = 54, PageHeight = 710;

        VisualElement bag;
        LegendArt bagArt;
        ListView shop;
        Label shopEmpty;
        readonly List<Definition> goods = new List<Definition>();
        readonly Dictionary<string, Button> kinds = new Dictionary<string, Button>();
        string shopSearch = "", shopKind = "";
        float bagScroll;

        static readonly (string kind, string name)[] ShopKinds =
            { ("", "All"), ("weapon", "Weapons"), ("armor", "Armor"), ("potion", "Potions"), ("adventuring-gear", "Gear"), ("tools", "Tools"), ("mounts-and-vehicles", "Mounts") };

        void Inventory(VisualElement root)
        {
            bag = Place(new VisualElement { pickingMode = PickingMode.Ignore }, LeftX - 10, 78, 444, PageHeight);
            root.Add(bag);
            FillBag();
            root.Add(Shop());
        }

        /// <summary>Bring the page up to date, if it has been opened.</summary>
        void ShowInventory()
        {
            if (bag == null) return;
            FillBag();
            shop?.RefreshItems();
        }

        string CarriedText() => sheet.CarriedLb.ToString("0.#", CultureInfo.InvariantCulture) + (sheet.CapacityLb is int most ? " of " + most : "") + " lb carried";

        static string State(ItemLine item) => item.Worn ? "worn" : item.PutAway ? "put away" : null;

        // ---------- What is carried ----------
        void FillBag()
        {
            bag.Clear();
            var page = Place(new VisualElement { pickingMode = PickingMode.Ignore }, 0, 0, 444, PageHeight);
            bagArt = new LegendArt(page); // goes with the rows
            var totals = Ignored(Ui.Box("totals"));
            Total(totals, sheet.CarriedLb.ToString("0.#", CultureInfo.InvariantCulture), sheet.CapacityLb is int most ? "of " + most + " lb" : "lb");
            totals.EnableInClassList("totals--over", sheet.CarriedLb > sheet.CapacityLb);
            page.Add(Heading("Carried", 10, 0, 412, totals));

            var money = Box("purse", 6, 52, 420, 50);
            money.Add(bagArt.Picture(2, 1, 48, 48, "coin"));
            string coins = CharacterSession.Money(sheet.Copper);
            money.Add(Fitted(coins, "red", LegendText.Black, 30, 18, 58, 0, 214, 50));
            money.Add(Text("Add or spend", "purse__hint", 282, 0, 132, 50));
            page.Add(Act(money, "Money", coins, null, "Click to add or spend coins", _ => session.MoneyCard()));

            var area = Ui.Scroll("wing-scroll");
            Place(area, 0, 110, 444, PageHeight - 110);
            SlideUi.KeepScroll(area, bagScroll, v => bagScroll = v);
            page.Add(area);
            if (sheet.Items.Count == 0) area.Add(Ignored(Ui.Text("Nothing carried.", "bag__group")));
            foreach (var group in sheet.Items.GroupBy(GroupOf).OrderBy(g => Array.IndexOf(BagGroups, g.Key)))
            {
                area.Add(Ignored(Ui.Text(group.Key, "bag__group")));
                foreach (var item in group.OrderBy(i => Natural(i.Name), StringComparer.OrdinalIgnoreCase)) area.Add(BagLine(item));
            }
            bag.Add(page);
        }

        static readonly string[] BagGroups = { "Weapons and armor", "Potions and supplies", "Everything else" };

        string GroupOf(ItemLine item)
        {
            string kind = rules.KindOfItem(item.Id);
            return kind == "weapon" || kind == "armor" ? BagGroups[0]
                : kind == "potion" || CharacterSession.IsUsedUp(rules.Data.Find(item.Id)) ? BagGroups[1] : BagGroups[2];
        }

        VisualElement BagLine(ItemLine item)
        {
            var row = Ignored(Ui.Box("bag__row"));
            row.style.height = BagRow;
            row.Add(bagArt.Icon(item.Id, IconKind(item.Id), "bag__icon"));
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
            return kind == "potion" ? "gear.antitoxin-vial" : kind == "weapon" || kind == "armor" ? kind : "gear";
        }

        // ---------- The shop ----------
        sealed class ShopLine
        {
            public Definition Item;
            public readonly TipText Tip = new TipText { Choice = true, Hint = "Click to buy or take it" };
            public VisualElement Icon;
            public Label Name, Facts, Price;
        }

        VisualElement Shop()
        {
            var page = Place(new VisualElement { pickingMode = PickingMode.Ignore }, RightX - 10, 78, 452, PageHeight);
            var shopArt = new LegendArt(page);
            var kit = new LegendKit(rules, shopArt, tips, look, 412);
            page.Add(Heading("Shop", 10, 0, 412));
            var search = kit.Field(StageUi.Box(page, "st-box", 10, 50, 412, 46), "s:search:shop", null, "", text => { shopSearch = text; FilterShop(); }, "Search the shop");
            search.textSelection.selectAllOnFocus = search.textSelection.selectAllOnMouseUp = true; // the next search replaces the last one
            float x = 10, y = 102;
            foreach (var (kind, name) in ShopKinds)
            {
                var b = kit.Press(null, "s:kind:" + kind, () => { shopKind = kind; FilterShop(); }, "bag__kind");
                b.text = name;
                float width = Mathf.Ceil(LegendText.Width(LegendText.Bold, name, 18)) + 22;
                if (x + width > 424) { x = 10; y += 36; }
                kinds[kind] = b;
                page.Add(Place(b, x, y, width, 32));
                x += width + 5;
            }
            y += 44;
            shop = new ListView
            {
                fixedItemHeight = ShopRow,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                selectionType = SelectionType.None,
                makeItem = MakeShopLine,
                bindItem = BindShopLine,
                unbindItem = (e, _) => ((ShopLine)e.userData).Item = null,
                makeNoneElement = () => new VisualElement(),
                itemsSource = goods,
            };
            shop.AddToClassList("st-list");
            shop.AddToClassList("wing-scroll");
            page.Add(Place(shop, 4, y, 440, PageHeight - y));
            var view = shop.Q<ScrollView>();
            if (view != null) view.mouseWheelScrollSize = Ui.WheelStep;
            shopEmpty = Text("Nothing matches the search.", "bag__group", 10, y, 400, 30);
            page.Add(shopEmpty);
            FilterShop();
            return page;
        }

        void FilterShop()
        {
            foreach (var k in kinds) k.Value.EnableInClassList("bag__kind--on", k.Key == shopKind);
            goods.Clear();
            goods.AddRange(rules.Stock().Where(d => (shopKind.Length == 0 || rules.KindOfItem(d.Id) == shopKind)
                && (d is Gear g ? SlideUi.Matches(shopSearch, g.Name, g.GearCategory, g.ToolCategory, g.WeaponCategory, g.ArmorCategory, g.VehicleCategory) : SlideUi.Matches(shopSearch, d.Name))));
            LegendStage.Show(shopEmpty, goods.Count == 0 ? 1 : 0);
            shop.RefreshItems();
            if (goods.Count > 0 && shop.panel != null) shop.ScrollToItem(0);
        }

        VisualElement MakeShopLine()
        {
            var e = new VisualElement();
            e.AddToClassList("st-list__item");
            var line = new ShopLine();
            e.userData = line;
            var row = Place(new VisualElement(), 2, 0, 422, ShopRow - 2);
            row.AddToClassList("bag__shop");
            line.Icon = Place(new VisualElement { pickingMode = PickingMode.Ignore }, 6, 12, 28, 28);
            line.Icon.AddToClassList("bag__picture");
            row.Add(line.Icon);
            row.Add(line.Name = Text("", "bag__name", 44, 3, 276, 27));
            row.Add(line.Facts = Text("", "bag__facts", 44, 27, 276, 22));
            row.Add(line.Price = Text("", "bag__price", 322, 0, 94, ShopRow - 2));
            foreach (var label in new[] { line.Name, line.Facts })
            {
                label.style.overflow = Overflow.Hidden;
                label.style.textOverflow = TextOverflow.Ellipsis;
            }
            Act(row, line.Tip, _ => line.Item == null ? null : session.ShopCard(line.Item.Id));
            row.RegisterCallback<FocusInEvent>(_ =>
            {
                // Tabbing goes on into the rows that are not made yet.
                int at = line.Item == null ? -1 : goods.IndexOf(line.Item);
                if (KeyboardFocus.Active && at >= 0) shop.ScrollToItem(Mathf.Min(at + 1, goods.Count - 1));
            });
            e.Add(row);
            return e;
        }

        void BindShopLine(VisualElement e, int index)
        {
            var line = (ShopLine)e.userData;
            var item = line.Item = index >= 0 && index < goods.Count ? goods[index] : null;
            if (item == null) return;
            int bundle = rules.BundleOf(item.Id), have = session.Has(item.Id);
            string facts = rules.Summary(item.Id) ?? "";
            line.Tip.Title = item.Name;
            line.Tip.Summary = facts;
            line.Tip.Text = () => rules.Describe(item.Id);
            StageUi.Show(line.Icon, "Icons/" + item.Id, "Icons/" + IconKind(item.Id));
            line.Name.text = Natural(item.Name) + (bundle > 1 ? " \u00d7 " + bundle : "");
            line.Facts.text = StageUi.Shorten(Join(", ", have > 0 ? "you have " + have : null, facts), 270, 16, 1);
            line.Name.style.top = line.Facts.text.Length > 0 ? 3 : 13;
            var price = rules.PriceOf(item.Id);
            line.Price.text = price is long p ? CharacterSession.Money(p) : "found only";
            line.Price.EnableInClassList("bag__price--dear", price == null || price > sheet.Copper);
        }
    }
}
