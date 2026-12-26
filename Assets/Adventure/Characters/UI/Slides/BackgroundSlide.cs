using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;
using Background = Adventure.Data.Background;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The background as a round window, with a strip of roundels when there are several. On the parchment what it gives and
    /// its choices, and beside that the personality as cards.
    /// </summary>
    internal sealed class BackgroundSlide : LegendSlide, ILegendLayout
    {
        const float TextX = 794, TextWidth = 470, CardsX = 1322, CardsWidth = 548, Pitch = 112, Room = 600;

        public override string Title => "Background";
        public override string Intro => "";
        public LegendParchment Parchment => LegendParchment.Wide;
        public Rect Page => RaceParts.Page(TextX, TextWidth);
        public bool CloseOverlay() => picker != null && picker.Close();

        RacePicker picker;
        /// <summary>The key of the open tab, and how far each list of cards and the strip are scrolled.</summary>
        string tab;
        readonly Dictionary<string, float> scrolls = new Dictionary<string, float>();
        float stripScroll;
        string shown;

        // ---------- Glass ----------
        protected override void FillGlass(VisualElement glass)
        {
            var all = Data.All<Background>().ToList();
            bool chosen = Data.TryGet<Background>(Draft.BackgroundId, out var background), several = all.Count > 1;
            RaceParts.Title(glass, Rules.BackgroundFixed(Draft) ? "Your background" : "Choose your background", chosen ? background.Name : "Background", 120, 150);

            float x = 344, y = several ? 532 : 598, scale = several ? 0.6f : 0.72f, size = 760 * scale;
            var large = chosen ? background : several ? null : all.FirstOrDefault();
            VisualElement window = null;
            if (large != null)
            {
                window = Picture(large, x, y, size);
                glass.Add(window);
                if (shown != null && shown != large.Id) Motion.Enter(window, 0.35f, 0, 0);
            }
            shown = large?.Id ?? "";
            RaceParts.Ring(glass, Kit.Art, x, y, scale, null);
            if (several) Strip(glass, all);
            else if (large != null) Only(glass, large, window, chosen, x, y, size);
            Personality(glass);
        }

        static string Art(Background background) => "bg_" + RaceParts.ArtName(background.Id);

        /// <summary>Its round picture; without one its icon on dark glass.</summary>
        VisualElement Picture(Background background, float x, float y, float size)
        {
            if (LegendArt.Has(Art(background))) return RaceParts.Round(Kit.Art, x, y, size, Art(background));
            var box = LegendFrame.Place(Ui.Box("round-picture", "background-icon"), x - size / 2, y - size / 2, size, size);
            box.pickingMode = PickingMode.Ignore;
            box.Add(LegendFrame.Place(Kit.Icon(background.Id, "background"), size * 0.16f, size * 0.16f, size * 0.68f, size * 0.68f));
            return box;
        }

        /// <summary>A single background: its picture is the button.</summary>
        void Only(VisualElement glass, Background background, VisualElement window, bool chosen, float x, float y, float size)
        {
            var button = Kit.Press(glass, "s:background:" + background.Id, () => Choose(background.Id), "background-only");
            LegendFrame.Place(button, x - size / 2, y - size / 2, size, size);
            Kit.Tip(button, background.Name, Rules.Summary(background.Id), () => Rules.Describe(background.Id), true);
            if (chosen)
            {
                RaceParts.Line(glass, background.Name, "background-name", x - 156, 912, 312, 26, 20);
                return;
            }
            window.AddToClassList("background-dim");
            string words = "Choose " + background.Name;
            float width = LegendKit.PlaqueWidth(words, true);
            var plaque = LegendFrame.Place(Ui.Text(words, "plaque", "plaque--next"), (size - width) / 2, size / 2 - 28, width, 56);
            plaque.pickingMode = PickingMode.Ignore;
            Kit.Art.Set(plaque, "plaque_next");
            button.Add(plaque);
        }

        void Strip(VisualElement glass, List<Background> all)
        {
            float content = 42 + all.Count * Pitch + 10;
            var row = glass;
            float down = 0;
            if (content > Room)
            {
                const float Top = 784;
                stripScroll = Mathf.Min(content - Room, RaceParts.InSight(stripScroll, Room, all.FindIndex(b => b.Id == Draft.BackgroundId), 42, Pitch));
                row = RaceParts.Sideways(glass, 0, Top, Room, 168, content, stripScroll, v => stripScroll = v)[0];
                down = -Top;
            }
            for (int i = 0; i < all.Count; i++)
            {
                var background = all[i];
                bool on = Draft.BackgroundId == background.Id;
                var button = Kit.Press(row, "s:background:" + background.Id, () => Choose(background.Id), "background-one");
                LegendFrame.Place(button, 98 + i * Pitch - 62, 788 + down, 124, 150);
                button.EnableInClassList("background-one--on", on);
                button.Add(Kit.Art.Picture(0, 0, 124, 124, on ? "gear_on" : "gear_off"));
                if (LegendArt.Has(Art(background)))
                {
                    var small = RaceParts.Round(Kit.Art, 62, 62, 66, Art(background));
                    if (!on) small.AddToClassList("background-dim");
                    button.Add(small);
                }
                else button.Add(LegendFrame.Place(Kit.Icon(background.Id, "background"), 32, 32, 60, 60));
                RaceParts.Line(button, background.Name, "background-one__name", 7, 124, 110, 26, LegendText.Fit(on ? LegendText.Heading : LegendText.Line, background.Name, 106, on ? 20 : 17, 15))
                    .AddToClassList("cut");
                Kit.Tip(button, background.Name, Rules.Summary(background.Id), () => Rules.Describe(background.Id), true);
            }
        }

        void Choose(string id)
        {
            if (Draft.BackgroundId == id || Rules.BackgroundFixed(Draft)) return;
            Rules.SetBackground(Draft, id);
            tab = null;
            scrolls.Clear();
            Context.ToTop();
            Context.Changed();
        }

        // ---------- What it gives ----------
        protected override void Fill(VisualElement root)
        {
            root.AddToClassList("side-page");
            root.style.width = TextWidth;
            picker = null;
            if (!Data.TryGet<Background>(Draft.BackgroundId, out var chosen))
            {
                Kit.Heading(root, "What a background gives you");
                Kit.Text(root, "What you did before the adventure: skills, languages or tools, some gear, and a feature that opens doors.");
                Kit.Text(root, "Choose a background to see its feature and choices.", "kit-text--gap");
                return;
            }
            var slots = Rules.Slots(Draft, BuilderStep.Background);
            var sheet = Rules.Compute(Draft, true);

            if (RaceWords.Of(chosen.Id) is string story) Kit.Text(root, story);
            Kit.Heading(root, "What you get");
            var skills = Kit.Box(root, "gains");
            var others = new List<string>();
            foreach (string id in chosen.StartingProficiencies)
            {
                var skill = Data.Find((Data.Find(id) as Proficiency)?.Reference) as Skill;
                if (skill == null)
                {
                    others.Add(SlideUi.Name(Data, id));
                    continue;
                }
                var line = sheet.Skills.Find(s => s.Id == skill.Id);
                bool known = sheet.Abilities.Any(a => a.Id == skill.AbilityScore && a.Score.HasValue);
                var one = Kit.Box(skills, "trait", "gain");
                Kit.Chip(one, skill.Id, "skill", 46);
                var words = Kit.Box(one, "trait__words");
                Kit.Text(words, skill.Name, "trait__name");
                Kit.Text(words, RaceParts.Short(Data, skill.AbilityScore) + (known && line != null ? " " + Ui.Signed(line.Modifier) : "") + ", proficient", "trait__text");
                Kit.Tip(one, skill.Id);
            }
            others.AddRange(chosen.Languages.Select(l => SlideUi.Name(Data, l)));
            Kit.Info(root, "Also", others);
            Kit.Info(root, "Gear", Gear(chosen));

            var picks = slots.Where(s => s.Kind != "text").ToList();
            if (picks.Count > 0) picker = new RacePicker(Context, 326, true, s => s.Kind == "language" ? "You can speak, read and write it." : s.Help, FocusNext);
            foreach (var slot in picks)
            {
                Kit.Heading(root, slot.Title, LegendKit.Count(slot), slot.Done || !slot.Required, slot.Required ? null : "optional");
                RaceParts.Picks(Kit, Kit.Box(root, "picks"), slot, 232, null, picker, Context);
                if (slot.Kind != "language") continue;
                var known = sheet.Languages.Where(l => slot.Selected.All(k => SlideUi.Name(Data, k) != l)).ToList();
                if (known.Count > 0) Kit.Text(root, "You already know " + RaceParts.And(known) + ".", "background-note");
            }

            if (chosen.Feature == null) return;
            Kit.Heading(root, chosen.Feature.Name ?? "Feature");
            foreach (string paragraph in chosen.Feature.Description) Kit.Text(root, paragraph, "background-feature");
        }

        /// <summary>"a holy symbol", "common clothes", "a pouch", "15 gp".</summary>
        IEnumerable<string> Gear(Background background)
        {
            string A(string name)
            {
                name = name.ToLowerInvariant();
                int comma = name.IndexOf(", ", StringComparison.Ordinal);
                if (comma > 0) name = name.Substring(comma + 2) + " " + name.Substring(0, comma);
                return name.EndsWith("s", StringComparison.Ordinal) ? name : ("aeiou".IndexOf(name[0]) >= 0 ? "an " : "a ") + name;
            }
            foreach (var option in background.StartingEquipmentOptions)
            {
                string name = option.Description ?? Data.Find(option.From?.EquipmentCategory)?.Name;
                if (string.IsNullOrEmpty(name)) continue;
                yield return option.Description != null ? name : option.Choose == 1 && name.EndsWith("s", StringComparison.Ordinal) ? A(name.Substring(0, name.Length - 1)) : option.Choose + " " + name.ToLowerInvariant();
            }
            foreach (var item in background.StartingEquipment)
            {
                string name = SlideUi.Name(Data, item.Equipment);
                if (!string.IsNullOrEmpty(name)) yield return item.Quantity > 1 ? item.Quantity + " " + name.ToLowerInvariant() : A(name);
            }
            if (background.StartingGold != null) yield return background.StartingGold.ToString();
        }

        // ---------- Personality ----------
        /// <summary>Lies on the parchment but not in the page, which is the other column.</summary>
        void Personality(VisualElement glass)
        {
            var slots = Rules.Slots(Draft, BuilderStep.Background).Where(s => s.Kind == "text").ToList();
            var head = LegendFrame.Place(new VisualElement(), CardsX, 70, CardsWidth, 60);
            head.pickingMode = PickingMode.Ignore;
            glass.Add(head);
            if (slots.Count == 0)
            {
                if (Draft.BackgroundId == null) return;
                Kit.Heading(head, "Personality", "optional", true, null, CardsWidth).AddToClassList("background-head");
                Kit.Text(head, "This background has no suggestions. Write your own on the Bio slide.");
                return;
            }
            Kit.Heading(head, "Personality", "optional", true, null, CardsWidth).AddToClassList("background-head");
            var open = slots.Find(s => s.Key == tab) ?? slots[0];
            tab = open.Key;

            var tabs = LegendFrame.Place(Ui.Box("text-tabs"), CardsX, 124, CardsWidth, 44);
            tabs.pickingMode = PickingMode.Ignore;
            glass.Add(tabs);
            foreach (var slot in slots)
            {
                var button = Kit.Press(tabs, "s:tab:" + slot.Key, () =>
                {
                    if (tab == slot.Key) return;
                    tab = slot.Key;
                    Refresh();
                }, "text-tab");
                button.EnableInClassList("text-tab--on", slot == open);
                Kit.Text(button, slot.Title.Substring(slot.Title.LastIndexOf(' ') + 1, 1).ToUpperInvariant() + slot.Title.Substring(slot.Title.LastIndexOf(' ') + 2), "text-tab__name");
                Kit.Text(button, slot.Selected.Count + " of " + slot.Choose, "text-tab__count");
            }

            var list = Ui.Scroll("wing-scroll", "text-cards");
            LegendFrame.Place(list, CardsX - 4, 176, CardsWidth + 24, 716);
            glass.Add(list);
            string key = open.Key;
            RaceParts.KeepScroll(list, scrolls.TryGetValue(key, out float at) ? at : 0, v => scrolls[key] = v);
            foreach (var option in open.Options) Card(list, open, option);
            Kit.Text(list, open.Choose > 1 && open.Done ? "Click a chosen one to take it away. None fits? Write your own on the Bio slide."
                : "None of these fits? Write your own on the Bio slide.", "text-cards__note");
        }

        void Card(VisualElement parent, ChoiceSlot slot, ChoiceOption option)
        {
            const float Width = CardsWidth + 8;
            bool on = slot.Selected.Contains(option.Key);
            float left = on ? 58 : 24, room = Width - left - 22;
            int rows = LegendText.Lines(LegendText.Body, option.Label, room - 6, 17);
            float height = 32 + 20 * rows;
            var card = Kit.Press(parent, "s:text:" + slot.Key + ":" + option.Key, () =>
            {
                if (Rules.Pick(Draft, slot.Key, option.Key)) Context.Changed();
            }, "text-card");
            card.style.width = Width;
            card.style.height = height;
            card.EnableInClassList("text-card--on", on);
            card.EnableInClassList("text-card--full", !on && slot.Choose > 1 && slot.Done);
            Kit.Art.Set(card, on ? "card_on" : "card");
            if (on)
            {
                RaceParts.Glass(Kit, card, "card_on_glass", "text-card__glass");
                card.Add(Kit.Art.Picture(16, height / 2 - 15, 30, 30, "tick"));
            }
            var label = LegendFrame.Place(Ui.Text(option.Label, "text-card__text"), left, 0, room, height - 2);
            label.pickingMode = PickingMode.Ignore;
            card.Add(label);
            if (!string.IsNullOrEmpty(option.Summary)) Kit.Tip(card, "Often found with", option.Summary, null, true);
        }
    }
}
