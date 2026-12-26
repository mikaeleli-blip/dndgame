#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // For trying things out while the game cannot hand them out yet: give any item, money and conditions. Not in any build.
    public sealed partial class CharacterSheetView
    {
        const float GiveRow = 54;

        sealed class GiveLine
        {
            public Definition Item;
            public readonly TipText Tip = new TipText { Choice = true, Hint = "Click to get one" };
            public VisualElement Icon;
            public Label Name, Facts;
        }

        static readonly (string kind, string name)[] GiveKinds =
            { ("", "All"), ("weapon", "Weapons"), ("armor", "Armor"), ("potion", "Potions, scrolls"), ("magic", "Magic items"), ("adventuring-gear", "Gear"), ("tools", "Tools") };

        VisualElement testing;
        Button testButton;
        ListView give;
        readonly List<Definition> goods = new List<Definition>();
        readonly Dictionary<string, Button> kinds = new Dictionary<string, Button>();
        readonly Dictionary<string, Button> ailments = new Dictionary<string, Button>();
        string giveSearch = "", giveKind = "";

        partial void AddTestPage(VisualElement canvas)
        {
            testing = LegendStage.Layer();
            testing.style.display = DisplayStyle.None;
            canvas.Add(testing);
            testButton = Plaque("Test", 0, 96, "plaque", () =>
            {
                if (testing.childCount == 0) Part(testing, TestPage, 58, 130);
                TurnTo(testing);
            });
            stage.Bottom.Add(Place(testButton, 290, 1036, 96, 38));
        }

        partial void RefreshTestPage()
        {
            if (testing == null || testing.childCount == 0) return;
            foreach (var a in ailments) a.Value.EnableInClassList("bag__kind--on", a.Key == "condition.exhaustion" ? session.Play.Exhaustion > 0 : session.Play.Conditions.Contains(a.Key));
        }

        void TestPage(VisualElement root)
        {
            var page = LegendStage.Layer();
            root.Add(page);
            var pageArt = new LegendArt(page);
            var kit = new LegendKit(rules, pageArt, tips, look, 412);

            // Left: conditions and money.
            page.Add(Heading("Test: conditions", LeftX, 78, 412));
            float x = LeftX, y = 136;
            Button Pill(string name, string text, Action click)
            {
                var b = kit.Press(null, "s:test:" + name, click, "bag__kind");
                b.text = text;
                float width = Mathf.Ceil(LegendText.Width(LegendText.Bold, text, 18)) + 24;
                if (x + width > LeftX + 414) { x = LeftX; y += 40; }
                page.Add(Place(b, x, y, width, 34));
                x += width + 6;
                return b;
            }
            foreach (var c in rules.Data.All<Condition>().Where(c => c.Id != "condition.exhaustion").OrderBy(c => c.Name, StringComparer.Ordinal))
                ailments[c.Id] = Pill(c.Id, c.Name, () => Do(null, _ => session.Play.Conditions.Contains(c.Id) ? session.RemoveCondition(c.Id) : session.AddCondition(c.Id), null));
            ailments["condition.exhaustion"] = Pill("tired", "Exhaustion +1", () => Do(null, _ => session.Exhaust(1), null));
            Pill("rested", "Exhaustion \u22121", () => Do(null, _ => session.Exhaust(-1), null));
            y += 60;
            page.Add(Heading("Test: money", LeftX, y, 412));
            x = LeftX;
            y += 58;
            Pill("gold", "+100 gp", () => Do(null, _ => session.Coins(10000), null));
            Pill("poor", "\u2212100 gp", () => Do(null, _ => session.Coins(-10000), null));
            y += 60;
            page.Add(Text("This page is only in the Unity editor. Players never see it.", "story__text", LeftX, y, 412, 60));

            // Right: every item there is.
            page.Add(Heading("Test: get items", RightX, 78, 412));
            var search = kit.Field(StageUi.Box(page, "st-box", RightX, 128, 412, 46), "s:search:test", null, "", text => { giveSearch = text; FilterGoods(); }, "Search all items");
            search.textSelection.selectAllOnFocus = search.textSelection.selectAllOnMouseUp = true;
            float kx = RightX, ky = 180;
            foreach (var (kind, name) in GiveKinds)
            {
                var b = kit.Press(null, "s:kind:" + kind, () => { giveKind = kind; FilterGoods(); }, "bag__kind");
                b.text = name;
                float width = Mathf.Ceil(LegendText.Width(LegendText.Bold, name, 18)) + 22;
                if (kx + width > RightX + 414) { kx = RightX; ky += 36; }
                kinds[kind] = b;
                page.Add(Place(b, kx, ky, width, 32));
                kx += width + 5;
            }
            ky += 44;
            give = new ListView
            {
                fixedItemHeight = GiveRow,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                selectionType = SelectionType.None,
                makeItem = MakeGiveLine,
                bindItem = BindGiveLine,
                unbindItem = (e, _) => ((GiveLine)e.userData).Item = null,
                makeNoneElement = () => new VisualElement(),
                itemsSource = goods,
            };
            give.AddToClassList("st-list");
            give.AddToClassList("wing-scroll");
            page.Add(Place(give, RightX - 6, ky, 440, 788 - ky));
            var view = give.Q<ScrollView>();
            if (view != null) view.mouseWheelScrollSize = Ui.WheelStep;
            FilterGoods();
            RefreshTestPage();
        }

        void FilterGoods()
        {
            foreach (var k in kinds) k.Value.EnableInClassList("bag__kind--on", k.Key == giveKind);
            goods.Clear();
            goods.AddRange(rules.Stock().Where(d => (giveKind.Length == 0 || rules.KindOfItem(d.Id) == giveKind) && SlideUi.Matches(giveSearch, d.Name, (d as MagicItem)?.Rarity, (d as Gear)?.GearCategory)));
            give.RefreshItems();
            if (goods.Count > 0 && give.panel != null) give.ScrollToItem(0);
        }

        VisualElement MakeGiveLine()
        {
            var e = new VisualElement();
            e.AddToClassList("st-list__item");
            var line = new GiveLine();
            e.userData = line;
            var row = Place(new VisualElement(), 2, 0, 422, GiveRow - 2);
            row.AddToClassList("bag__shop");
            line.Icon = Place(new VisualElement { pickingMode = PickingMode.Ignore }, 6, 12, 28, 28);
            line.Icon.AddToClassList("bag__picture");
            row.Add(line.Icon);
            row.Add(line.Name = Text("", "bag__name", 44, 3, 370, 27));
            row.Add(line.Facts = Text("", "bag__facts", 44, 27, 370, 22));
            Act(row, line.Tip, _ => line.Item == null ? null : session.Take(SomeForm(line.Item.Id), 1));
            e.Add(row);
            return e;
        }

        /// <summary>A Flame Tongue is some sword, a scroll some spell of its level: one that suits the character when there is one.</summary>
        string SomeForm(string id)
        {
            var forms = rules.Forms(id);
            var suit = forms.Where(f => rules.Item(f) is ItemInfo i && (i.Spell != null ? i.Spell.ClassIds.Contains(draft.ClassId) : i.Base == null || rules.IsProficient(draft, i.Base.Id))).ToList();
            var from = suit.Count > 0 ? suit : forms;
            return from[Dice.Next(from.Count)];
        }

        void BindGiveLine(VisualElement e, int index)
        {
            var line = (GiveLine)e.userData;
            var item = line.Item = index >= 0 && index < goods.Count ? goods[index] : null;
            if (item == null) return;
            string facts = item is MagicItem m ? Join(", ", m.Rarity, m.RequiresAttunement ? "attunement" : null, m.BaseType) : rules.Summary(item.Id) ?? "";
            line.Tip.Title = item.Name;
            line.Tip.Icon = rules.IconOf(item.Id);
            line.Tip.Summary = facts;
            line.Tip.Text = () => rules.Describe(item.Id);
            StageUi.Show(line.Icon, "SmallIcons/" + rules.IconOf(item.Id), "SmallIcons/gear");
            line.Name.text = Natural(item.Name);
            line.Facts.text = StageUi.Shorten(facts, 364, 16, 1);
        }
    }
}
#endif
