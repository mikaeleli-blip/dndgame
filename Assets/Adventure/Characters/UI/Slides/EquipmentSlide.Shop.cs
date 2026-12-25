using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // Starting gold: what is left and the basket on the glass, the shop on the wide parchment.
    internal sealed partial class EquipmentSlide
    {
        readonly StageUi.KeptScroll basket = new StageUi.KeptScroll("st-dark-scroll");
        ShopView shop;
        string shopOf;

        void FillShop(VisualElement glass)
        {
            long left = Rules.CopperLeft(Draft), spent = Rules.StartingGold(Draft) * 100L - left;
            StageUi.Text(glass, left < 0 ? "You spent too much" : "Gold left to spend", "kicker", 48, 82, 540, 50);
            glass.Add(Kit.Art.Picture(36, 142, 176, 176, "coin"));
            string number = (left < 0 ? "\u2212" : "") + Math.Abs(left) / 100;
            float size = LegendText.Fit(LegendText.Black, number, 260, 130, 70), width = LegendText.Width(LegendText.Black, number, size);
            StageUi.Text(glass, number, left < 0 ? "st-gold st-gold--bad" : "st-gold", 216, 112, width + 6, 192, size);
            StageUi.Text(glass, "gp", left < 0 ? "st-gold st-gold--bad" : "st-gold", 226 + width, 186, 80, 72, 44);
            long small = Math.Abs(left) % 100;
            string rest = StageUi.Join(" and ", new[] { small / 10 > 0 ? small / 10 + " silver" : null, small % 10 > 0 ? small % 10 + " copper" : null });
            StageUi.Text(glass, (rest.Length > 0 ? "and " + rest + ", " : "") + "of " + Rules.StartingGold(Draft) + " gp", "st-pale", 222, 258, 360, 28, 20);

            var items = Draft.Purchases.Where(p => p.Value > 0).Select(p => (id: p.Key, count: p.Value, gear: Data.Find(p.Key) as Gear))
                .OrderBy(p => p.gear?.Name ?? p.id, StringComparer.Ordinal).ToList();
            StageUi.Text(glass, "Basket", "st-basket__title", 48, 340, 240, 52);
            int things = items.Sum(i => i.count);
            if (things > 0) StageUi.Text(glass, things + (things == 1 ? " thing, " : " things, ") + SlideUi.Coins(spent), "st-basket__sum", 250, 354, 320, 28);
            if (items.Count == 0) StageUi.Text(glass, "Nothing bought yet.", "st-pale", 48, 402, 500, 28);
            else
            {
                var area = basket.Fill(glass, 40, 394, 548, 444);
                foreach (var item in items) BasketRow(area, item.id, item.count, item.gear);
            }
            StageUi.Text(glass, "This replaces the gear from your class and background.", "st-pale", 48, 846, 522, 26, 17);

            Modes(glass, 680);
            if (shop == null || shopOf != Kit.Look.UssClass) shop = new ShopView(Context); // its chips have the colour of the class
            shopOf = Kit.Look.UssClass;
            shop.Show(glass, Context, Trained());
        }

        void BasketRow(VisualElement area, string id, int count, Gear gear)
        {
            var row = Kit.Box(area, "st-basket__row");
            var chip = Kit.Chip(row, id, "gear", 46);
            chip.style.position = Position.Absolute;
            chip.style.left = 8;
            chip.style.top = 8;
            StageUi.Fitted(row, Pack(gear, id) + (count > 1 ? " \u00d7 " + count : ""), "st-basket__name", LegendText.Heading, 66, 4, 340, 32, 20, 15);
            StageUi.Text(row, gear?.Cost == null ? "" : SlideUi.Coins(gear.Cost.ToCopper() * count), "st-pale", 66, 31, 340, 24);
            Kit.Tip(row, id, true);
            var back = LegendKit.Plaque(Kit.Art, "Return", "plaque", () => Buy(Context, id, -1));
            back.name = "s:basket:" + id;
            row.Add(LegendFrame.Place(back, 416, 10, 116, 42));
        }

        static string Pack(Gear gear, string id) => gear == null ? id : StageUi.Natural(gear.Name) + (gear.BundleSize > 1 && gear.Name.IndexOf('(') < 0 ? " (" + gear.BundleSize + ")" : "");

        static void Buy(BuilderContext context, string id, int change)
        {
            if (context.Rules.Buy(context.Draft, id, change)) context.Changed();
        }

        /// <summary>The weapons and armor the character is proficient with.</summary>
        HashSet<string> Trained()
        {
            var names = new HashSet<string>(sheet.WeaponProficiencies.Concat(sheet.ArmorProficiencies));
            var trained = new HashSet<string>();
            foreach (var p in Data.All<Proficiency>())
            {
                if (!names.Contains(p.Name)) continue;
                var covered = Data.Find(p.Reference);
                if (covered is Gear g) trained.Add(g.Id);
                if (!(covered is GearCategory category)) continue;
                // "All armor" does not mean shields.
                bool Shield(string id) => (Data.Find(id) as Gear)?.ArmorCategory == "Shield";
                bool onlyShields = category.GearIds.All(Shield);
                foreach (string id in category.GearIds)
                    if (onlyShields || !Shield(id)) trained.Add(id);
            }
            return trained;
        }

        /// <summary>
        /// The shop list. Its elements are kept and moved into each rebuilt slide, so the search field, scroll position
        /// and recycled rows stay as they are when something is bought.
        /// </summary>
        sealed class ShopView
        {
            const float X = 684, Top = 136, Width = 1186, RowHeight = 67;

            /// <summary>One recycled row. Handlers are added once and read the gear the row shows now.</summary>
            sealed class Row
            {
                public Gear Gear;
                public int Index;
                public readonly TipText Tip = new TipText { Choice = true };
                public VisualElement Back, Line, Icon;
                public Label Name, Facts, Problem, Weight, Price, Dear, Count;
                public Button Less, More;
            }

            static readonly (string id, string name)[] Categories =
                { ("", "All"), ("weapon", "Weapons"), ("armor", "Armor"), ("adventuring-gear", "Adventuring gear"), ("tools", "Tools"), ("mounts-and-vehicles", "Mounts") };

            readonly VisualElement root = LegendStage.Layer();
            readonly LegendArt art;
            readonly ListView list;
            readonly Label none;
            readonly List<Gear> shown = new List<Gear>();
            readonly Dictionary<string, StageUi.Plate> plates = new Dictionary<string, StageUi.Plate>();
            readonly IReadOnlyList<Gear> all;
            BuilderContext context;
            HashSet<string> trained = new HashSet<string>();
            long copper;
            string search = "", category = "";
            float scroll;

            public ShopView(BuilderContext context)
            {
                this.context = context;
                art = new LegendArt(root);
                all = context.Rules.Shop() ?? Array.Empty<Gear>();
                context.Kit.Field(StageUi.Box(root, "st-box", X, 142, 330, 46), "s:search:shop", null, "", text => { search = text; Filter(); }, "Search the shop");
                foreach (var (id, name) in Categories)
                    if (id.Length == 0 || all.Any(g => g.Category == id))
                        plates[id] = new StageUi.Plate(context.Kit, art, root, "s:category:" + id, name, () =>
                        {
                            if (category == id) return;
                            category = id;
                            Arrange();
                            Filter();
                        });
                Arrange();
                list = new ListView
                {
                    fixedItemHeight = RowHeight,
                    virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                    selectionType = SelectionType.None,
                    makeItem = MakeRow,
                    bindItem = BindRow,
                    unbindItem = (element, _) => ((Row)element.userData).Gear = null,
                    makeNoneElement = () => new VisualElement(),
                    itemsSource = shown,
                };
                list.AddToClassList("st-list");
                list.AddToClassList("wing-scroll");
                root.Add(LegendFrame.Place(list, X - 8, 204, Width + 14, 688));
                none = StageUi.Text(root, "Nothing matches the search.", "kit-note", X, 214, 500, 30);
                var view = list.Q<ScrollView>();
                if (view != null)
                {
                    view.mouseWheelScrollSize = Ui.WheelStep;
                    view.verticalScroller.valueChanged += y => { if (root.panel != null) scroll = y; };
                }
            }

            void Arrange()
            {
                float x = X + 344;
                foreach (var plate in plates) x = plate.Value.Set(plate.Key == category, x, Top) - 4;
            }

            public void Show(VisualElement parent, BuilderContext newContext, HashSet<string> nowTrained)
            {
                context = newContext;
                trained = nowTrained;
                copper = context.Rules.CopperLeft(context.Draft);
                float wanted = scroll;
                parent.Add(root);
                if (shown.Count == 0) Filter();
                else list.RefreshItems();
                // The list normally keeps its position when it is moved; put it back if it did not.
                root.schedule.Execute(() =>
                {
                    var view = list.Q<ScrollView>();
                    if (view != null && Math.Abs(view.scrollOffset.y - wanted) > 1) view.scrollOffset = new Vector2(0, wanted);
                });
            }

            void Filter()
            {
                shown.Clear();
                shown.AddRange(all.Where(g => (category.Length == 0 || g.Category == category) &&
                    SlideUi.Matches(search, g.Name, g.GearCategory, g.ToolCategory, g.WeaponCategory, g.ArmorCategory, g.VehicleCategory)));
                LegendStage.Show(none, shown.Count == 0 ? 1 : 0);
                list.RefreshItems();
                if (shown.Count > 0 && root.panel != null) list.ScrollToItem(0);
            }

            VisualElement MakeRow()
            {
                var kit = context.Kit;
                var e = new VisualElement();
                e.AddToClassList("st-list__item");
                var row = new Row();
                e.userData = row;
                row.Back = StageUi.Box(e, "st-shop__back", 0, 1, Width - 14, RowHeight - 3);
                row.Line = StageUi.Box(e, "st-line", 68, 0, Width - 90, 1);
                var chip = kit.Look.ClassArt("chip");
                e.Add(art.Picture(3, 5, 58, 58, chip.name, chip.fallback));
                row.Icon = LegendFrame.Place(new VisualElement { pickingMode = PickingMode.Ignore }, 18, 20, 28, 28);
                row.Icon.AddToClassList("kit-icon");
                e.Add(row.Icon);
                row.Name = StageUi.Text(e, "", "st-pick__name", 74, 4, 630, 34);
                var facts = StageUi.Box(e, "st-row", 74, 33, 640, 24);
                facts.Add(row.Facts = Ui.Text("", "st-shop__facts"));
                facts.Add(row.Problem = Ui.Text(" \u00b7 not proficient", "st-shop__problem"));
                row.Facts.pickingMode = row.Problem.pickingMode = PickingMode.Ignore;
                row.Weight = StageUi.Text(e, "", "st-shop__weight", 716, 17, 102, 30);
                row.Price = StageUi.Text(e, "", "st-shop__price", 826, 14, 122, 38);
                row.Dear = StageUi.Text(e, "too dear", "st-shop__dear", 826, 41, 122, 22);
                row.Less = StageUi.RoundButton(kit, art, e, null, "\u2212", 982, 9, () => Change(row, -1));
                row.Count = StageUi.Text(e, "", "st-shop__count", 1030, 13, 56, 40);
                row.More = StageUi.RoundButton(kit, art, e, null, "+", 1086, 9, () => Change(row, 1));
                foreach (var b in new[] { row.Less, row.More })
                    b.RegisterCallback<FocusInEvent>(_ =>
                    {
                        // Tabbing goes on into the rows that are not made yet.
                        if (KeyboardFocus.Active && row.Gear != null) list.ScrollToItem(Mathf.Min(row.Index + 1, shown.Count - 1));
                    });
                e.AddManipulator(new LegendTip(kit.Tips, row.Tip));
                return e;
            }

            void BindRow(VisualElement e, int index)
            {
                var row = (Row)e.userData;
                var gear = index >= 0 && index < shown.Count ? shown[index] : null;
                row.Gear = gear;
                row.Index = index;
                if (gear == null) return;
                row.Tip.Title = gear.Name;
                row.Tip.Summary = context.Rules.Summary(gear.Id);
                row.Tip.Text = () => context.Rules.Describe(gear.Id);
                context.Draft.Purchases.TryGetValue(gear.Id, out int count);
                bool can = gear.Cost != null && gear.Cost.ToCopper() <= copper;
                StageUi.Show(row.Icon, "Icons/" + gear.Id, "Icons/" + (gear.IsWeapon ? "weapon" : gear.IsArmor ? "armor" : "gear"));
                row.Name.text = Pack(gear, gear.Id);
                row.Facts.text = context.Rules.Summary(gear.Id) ?? "";
                row.Name.style.top = row.Facts.text.Length > 0 ? 4 : 15;
                LegendStage.Show(row.Problem, (gear.IsWeapon || gear.IsArmor) && !trained.Contains(gear.Id) ? 1 : 0);
                row.Weight.text = gear.WeightLb is double w && w > 0 ? w.ToString("0.##", CultureInfo.InvariantCulture) + " lb" : "";
                row.Price.text = gear.Cost?.ToString() ?? "";
                bool dear = !can && count == 0;
                row.Price.style.top = dear ? 4 : 14;
                LegendStage.Show(row.Dear, dear ? 1 : 0);
                row.Count.text = count.ToString();
                LegendStage.Show(row.Back, count > 0 ? 1 : 0);
                LegendStage.Show(row.Line, count > 0 || index == 0 ? 0 : 1);
                row.Less.name = "s:return:" + gear.Id;
                row.More.name = "s:buy:" + gear.Id;
                row.Less.SetEnabled(count > 0);
                row.More.SetEnabled(can);
            }

            void Change(Row row, int change)
            {
                if (row.Gear != null) Buy(context, row.Gear.Id, change);
            }
        }
    }
}
