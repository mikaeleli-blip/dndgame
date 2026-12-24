using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine.UIElements;
using Background = Adventure.Data.Background;

namespace Adventure.Characters.UI
{
    internal sealed class EquipmentSlide : SlideBase
    {
        ShopView shop;
        bool confirmPackage;

        public override string Title => "Equipment";
        public override string Intro => "Take the gear your class and background give you, or buy your own.";

        protected override void Fill(VisualElement root)
        {
            bool gold = Draft.EquipmentMode == EquipmentMode.Gold;
            int bought = Draft.Purchases.Values.Sum();
            if (!gold || bought == 0) confirmPackage = false;

            var tabs = SlideUi.Box(root, "slide-chips");
            SlideUi.Chip(tabs, "s:mode:package", "Class and background gear", !gold, () =>
            {
                if (Draft.EquipmentMode == EquipmentMode.Package) return;
                if (Draft.Purchases.Values.Sum() > 0) { confirmPackage = true; Refresh(); }
                else SetMode(EquipmentMode.Package);
            });
            SlideUi.Chip(tabs, "s:mode:gold",
                Draft.ClassId == null ? "Starting gold" : "Starting gold (" + Rules.StartingGold(Draft) + " gp)", gold, () =>
            {
                if (Draft.EquipmentMode == EquipmentMode.Gold) return;
                SetMode(EquipmentMode.Gold);
            });
            if (confirmPackage)
                SlideUi.Confirm(root, "Switching removes everything you bought.", "Switch", () => SetMode(EquipmentMode.Package),
                    "Keep shopping", () => { confirmPackage = false; Refresh(); });

            if (Draft.ClassId == null)
            {
                SlideUi.Text(root, "Choose a class first: it decides your gear and your gold.", "muted", "slide-hint");
                SlideUi.Button(root, "s:goto-class", "Go to class", () => Context.GoTo(BuilderStep.Class), "btn", "slide-start");
                if (!gold) FillPackage(root);
                return;
            }
            if (gold) FillGold(root);
            else FillPackage(root);
        }

        void SetMode(EquipmentMode mode)
        {
            confirmPackage = false;
            Rules.SetEquipmentMode(Draft, mode);
            Context.Changed();
        }

        // ---------- Gear package ----------
        void FillPackage(VisualElement root)
        {
            Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen);
            Data.TryGet<Background>(Draft.BackgroundId, out var background);
            if (chosen != null || background != null) SlideUi.Heading(root, "You always get");
            if (chosen != null) Given(root, chosen.Name, chosen.StartingEquipment, null);
            if (background != null) Given(root, background.Name, background.StartingEquipment, background.StartingGold);
            else SlideUi.Text(root, "Your background adds more gear once you have chosen one.", "muted");
            AddSlots(root, BuilderStep.Equipment);
        }

        void Given(VisualElement root, string source, List<StartingItem> items, Cost gold)
        {
            var row = SlideUi.Box(root, "slide-links");
            SlideUi.Text(row, source, "muted", "slide-links-title");
            foreach (var item in items)
            {
                string id = item.Equipment;
                string label = SlideUi.Name(Data, id) + (item.Quantity > 1 ? " × " + item.Quantity : "");
                var link = SlideUi.Button(row, "s:given:" + source + ":" + id, label, () => Show(id), "btn", "btn--quiet", "btn--small", "slide-link");
                SlideUi.Detail(link, id, Context);
            }
            if (gold != null) SlideUi.Text(row, gold.ToString(), "body");
            else if (items.Count == 0) SlideUi.Text(row, "Only the choices below.", "body");
        }

        // ---------- Starting gold ----------
        void FillGold(VisualElement root)
        {
            var head = SlideUi.Box(root, "slide-heading");
            SlideUi.Text(head, SlideUi.Coins(Rules.CopperLeft(Draft)) + " left", "h2");
            SlideUi.Text(head, "of " + Rules.StartingGold(Draft) + " gp. This replaces the gear from your class and background.", "muted", "slide-shrink");

            var columns = SlideUi.Box(root, "slide-shop");
            if (shop == null) shop = new ShopView();
            shop.Show(columns, Context);

            var basket = SlideUi.Box(columns, "slide-basket");
            SlideUi.Text(basket, "Basket", "h2");
            var items = Draft.Purchases.Where(p => p.Value > 0)
                .Select(p => (id: p.Key, count: p.Value, gear: Data.Find(p.Key) as Gear))
                .OrderBy(p => p.gear?.Name ?? p.id, StringComparer.Ordinal).ToList();
            if (items.Count == 0) SlideUi.Text(basket, "Nothing bought yet.", "muted");
            var list = new ScrollView(ScrollViewMode.Vertical);
            list.AddToClassList("slide-basket-list");
            SlideUi.KeepScroll(list, basketScroll, y => basketScroll = y);
            SlideUi.ScrollToFocus(list);
            basket.Add(list);
            foreach (var item in items)
            {
                string id = item.id;
                var row = SlideUi.Box(list, "slide-basket-row");
                var text = SlideUi.Box(row, "slide-grow");
                SlideUi.Text(text, (item.gear?.Name ?? id) + " × " + item.count * (item.gear?.BundleSize ?? 1), "body");
                if (item.gear?.Cost != null) SlideUi.Text(text, SlideUi.Coins(item.gear.Cost.ToCopper() * item.count), "muted", "slide-small");
                SlideUi.Button(row, "s:basket:" + id, "Return", () => Buy(Context, id, -1), "btn", "btn--quiet", "btn--small");
                SlideUi.Detail(row, id, Context);
            }
        }
        float basketScroll;

        static void Buy(BuilderContext context, string id, int change)
        {
            if (context.Rules.Buy(context.Draft, id, change)) context.Changed();
        }

        /// <summary>
        /// The shop list. Its elements are kept and moved into each rebuilt slide, so the search field, scroll position
        /// and recycled rows stay as they are when something is bought.
        /// </summary>
        sealed class ShopView
        {
            /// <summary>One recycled row. Handlers are added once and read the gear the row shows now.</summary>
            sealed class Row
            {
                public Gear Gear;
                public Label Name, Summary, Price, Count;
                public Button Less, More;
            }

            readonly VisualElement root = new VisualElement();
            readonly VisualElement categories;
            readonly ListView list;
            readonly List<Gear> shown = new List<Gear>();
            readonly Dictionary<string, Button> chips = new Dictionary<string, Button>();
            IReadOnlyList<Gear> all;
            BuilderContext context;
            long copper;
            string search = "", category = "";
            float scroll;

            public ShopView()
            {
                root.AddToClassList("slide-shop-main");
                root.Add(SlideUi.Search("Search the shop", "", text => { search = text; Filter(); }));
                categories = SlideUi.Box(root, "slide-chips");
                list = new ListView
                {
                    fixedItemHeight = 54,
                    virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                    selectionType = SelectionType.None,
                    makeItem = MakeRow,
                    bindItem = BindRow,
                    unbindItem = (element, _) => ((Row)element.userData).Gear = null,
                    makeNoneElement = () =>
                    {
                        var none = new Label("Nothing matches the search.");
                        none.AddToClassList("muted");
                        none.AddToClassList("slide-none");
                        return none;
                    },
                    itemsSource = shown,
                };
                list.AddToClassList("slide-shop-list");
                root.Add(list);
            }

            public void Show(VisualElement parent, BuilderContext newContext)
            {
                context = newContext;
                copper = context.Rules.CopperLeft(context.Draft);
                float wanted = scroll;
                parent.Add(root);
                if (all == null)
                {
                    all = context.Rules.Shop() ?? Array.Empty<Gear>();
                    AddCategory("", "All");
                    foreach (string id in all.Select(g => g.Category).Where(c => !string.IsNullOrEmpty(c)).Distinct())
                        AddCategory(id, char.ToUpperInvariant(id[0]) + id.Substring(1).Replace('-', ' '));
                    var view = list.Q<ScrollView>();
                    if (view != null) view.verticalScroller.valueChanged += y => { if (root.panel != null) scroll = y; };
                    Filter();
                    return;
                }
                list.RefreshItems();
                // The list normally keeps its position when it is moved; put it back if it did not.
                root.schedule.Execute(() =>
                {
                    var view = list.Q<ScrollView>();
                    if (view != null && Math.Abs(view.scrollOffset.y - wanted) > 1) view.scrollOffset = new UnityEngine.Vector2(0, wanted);
                });
            }

            void AddCategory(string id, string label) =>
                chips[id] = SlideUi.Chip(categories, "s:category:" + id, label, id == category, () =>
                {
                    category = id;
                    foreach (var chip in chips) SlideUi.SetSelected(chip.Value, chip.Key == id);
                    Filter();
                });

            void Filter()
            {
                if (all == null) return;
                shown.Clear();
                shown.AddRange(all.Where(g => (category.Length == 0 || g.Category == category) &&
                    SlideUi.Matches(search, g.Name, g.GearCategory, g.ToolCategory, g.WeaponCategory, g.ArmorCategory, g.VehicleCategory)));
                list.RefreshItems();
                if (shown.Count > 0 && root.panel != null) list.ScrollToItem(0);
            }

            VisualElement MakeRow()
            {
                var element = new VisualElement();
                element.AddToClassList("slide-shop-row");
                var row = new Row();
                element.userData = row;
                var text = SlideUi.Box(element, "slide-shop-text");
                row.Name = SlideUi.Text(text, "", "slide-shop-name");
                row.Summary = SlideUi.Text(text, "", "muted", "slide-small", "slide-shop-summary");
                row.Price = SlideUi.Text(element, "", "body", "slide-shop-price");
                row.Less = SlideUi.Button(element, null, "−", () => Change(row, -1), "btn", "btn--small", "slide-step");
                row.Count = SlideUi.Text(element, "", "slide-count");
                row.More = SlideUi.Button(element, null, "+", () => Change(row, 1), "btn", "btn--small", "slide-step");
                element.RegisterCallback<PointerEnterEvent>(_ => Detail(row));
                element.RegisterCallback<FocusInEvent>(_ => Detail(row));
                return element;
            }

            void BindRow(VisualElement element, int index)
            {
                var row = (Row)element.userData;
                var gear = index >= 0 && index < shown.Count ? shown[index] : null;
                row.Gear = gear;
                if (gear == null) return;
                context.Draft.Purchases.TryGetValue(gear.Id, out int count);
                row.Name.text = gear.Name + (gear.BundleSize > 1 ? " (" + gear.BundleSize + ")" : "");
                row.Summary.text = context.Rules.Summary(gear.Id) ?? "";
                row.Price.text = gear.Cost?.ToString() ?? "";
                row.Count.text = count.ToString();
                row.Count.EnableInClassList("good", count > 0);
                row.Less.name = "s:return:" + gear.Id;
                row.More.name = "s:buy:" + gear.Id;
                row.Less.SetEnabled(count > 0);
                row.More.SetEnabled(gear.Cost != null && gear.Cost.ToCopper() <= copper);
            }

            void Change(Row row, int change)
            {
                if (row.Gear != null) Buy(context, row.Gear.Id, change);
            }

            void Detail(Row row)
            {
                if (row.Gear != null) context.ShowDetail?.Invoke(row.Gear.Id);
            }
        }
    }
}
