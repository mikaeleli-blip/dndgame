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
    /// The gear of class and background: every "this or that" as roundels on the glass, what is given anyway on the sill, and
    /// the result on the parchment. Or the shop, when the starting gold is spent instead (EquipmentSlide.Shop.cs).
    /// </summary>
    internal sealed partial class EquipmentSlide : StageSlide
    {
        const float RightX = 1262, RightWidth = 608;

        public override string Title => "Equipment";
        public override LegendPaper Paper(BuilderContext context) => IsShop(context.Draft) ? LegendPaper.Wide : LegendPaper.Narrow;
        public override (float left, float right) TipSides(BuilderContext context) => IsShop(context.Draft) ? (-10000, 616) : (-10000, 1220);

        static bool IsShop(CharacterDraft d) => d.EquipmentMode == EquipmentMode.Gold && d.ClassId != null;

        CharacterSheet sheet;
        readonly StageUi.KeptScroll carried = new StageUi.KeptScroll("st-scroll"), cells = new StageUi.KeptScroll("st-scroll");

        protected override void FillGlass(VisualElement glass)
        {
            if (!pickerKept) pickerSlot = null; // the slide was left in between
            pickerKept = false;
            sheet = Rules.Compute(Draft, true) ?? new CharacterSheet();
            if (IsShop(Draft))
            {
                pickerSlot = null;
                FillShop(glass);
                return;
            }
            StageUi.Text(glass, "Choose your gear", "kicker", 48, 82, 640, 50);
            Modes(glass, RightX - 4);
            StageUi.Text(glass, "You can switch at any time. Both are kept until you finish.", "st-ink", RightX, 134, RightWidth, 26);

            var slots = (Rules.Slots(Draft, BuilderStep.Equipment) ?? Array.Empty<ChoiceSlot>()).ToList();
            float from = 250;
            if (Draft.ClassId == null)
            {
                StageUi.Text(glass, Draft.EquipmentMode == EquipmentMode.Gold ? "Choose a class first: it decides how much gold you start with." : "Choose a class first: it decides most of your gear.", "glass-text", 52, 146, 620, 30);
                ToStep(glass, "Go to class", BuilderStep.Class, 48, 190);
                from = 400;
            }
            if (Draft.EquipmentMode == EquipmentMode.Package)
            {
                Cells(glass, slots, from);
                Shelf(glass);
            }
            Parchment(glass);
            if (pickerSlot != null) Picker(glass, slots);
        }

        void Modes(VisualElement glass, float x)
        {
            bool gold = Draft.EquipmentMode == EquipmentMode.Gold;
            void Mode(string name, string text, EquipmentMode mode)
            {
                var plate = new StageUi.Plate(Kit, Kit.Art, glass, name, text, () =>
                {
                    if (Draft.EquipmentMode == mode) return;
                    Rules.SetEquipmentMode(Draft, mode); // the choices and the basket are kept for the way back
                    pickerSlot = null;
                    Context.Changed();
                });
                x = plate.Set(Draft.EquipmentMode == mode, x, 70);
            }
            Mode("s:mode:package", "Class and background gear", EquipmentMode.Package);
            Mode("s:mode:gold", Draft.ClassId == null ? "Buy with gold" : "Buy with " + Rules.StartingGold(Draft) + " gp", EquipmentMode.Gold);
        }

        // ---------- This or that ----------
        /// <summary>How the roundels of one choice stand, around its centre.</summary>
        struct Fit
        {
            public float Scale, Pitch, NameWidth, NameY, NameSize;
        }

        static Fit FitOf(int options, bool tight)
        {
            if (!tight) return options < 3 ? new Fit { Scale = 0.92f, Pitch = 260, NameWidth = 250, NameY = 98, NameSize = 25 }
                : new Fit { Scale = 0.68f, Pitch = 182, NameWidth = 176, NameY = 98, NameSize = 25 };
            return options < 3 ? new Fit { Scale = 0.68f, Pitch = 184, NameWidth = 176, NameY = 82, NameSize = 22 }
                : new Fit { Scale = 0.46f, Pitch = 123, NameWidth = 120, NameY = 82, NameSize = 20 };
        }

        void Cells(VisualElement glass, List<ChoiceSlot> slots, float from)
        {
            var tops = slots.Where(s => s.Depth == 0).ToList();
            bool tight = tops.Count > 4;
            int columns = tight ? 3 : 2;
            VisualElement box = glass;
            float top = 0;
            if (tops.Count > 6)
            {
                var area = cells.Fill(glass, 0, 130, 1134, 650);
                box = Kit.Box(area, "st-grow");
                box.style.height = (tops.Count + 2) / 3 * 325 + 20;
                top = -130;
            }
            for (int i = 0; i < tops.Count; i++)
                Cell(box, tops[i], slots, tight ? 200 + i % columns * 368 : 300 + i % columns * 540, top + from + i / columns * 325, tight);
        }

        void Cell(VisualElement box, ChoiceSlot slot, List<ChoiceSlot> slots, float cx, float cy, bool tight)
        {
            if (slot.Options.Count > 3 || slot.Choose > 1)
            {
                Single(box, slot, cx, cy, tight);
                return;
            }
            var fit = FitOf(slot.Options.Count, tight);
            var facts = slot.Options.Select(o => FactsOf(o)).ToList();
            // The same words under all of them stand once, below the middle, with where the choice comes from.
            bool same = facts.Count > 1 && facts.Distinct().Count() == 1 && slot.Options.All(o => o.Blocked == null);
            for (int i = 0; i < slot.Options.Count; i++)
            {
                var option = slot.Options[i];
                float x = cx + (i - (slot.Options.Count - 1) / 2f) * fit.Pitch;
                bool on = slot.Selected.Contains(option.Key);
                var inside = on ? slots.Where(s => s.Depth == slot.Depth + 1 && s.Key.StartsWith(slot.Key + "/" + option.Key + "/", StringComparison.Ordinal)).ToList() : null;
                bool nested = inside != null && inside.Count > 0;
                Roundel(box, "s:slot:" + slot.Key + ":" + option.Key, x, cy, fit, on, nested && inside.Any(s => !s.Done), IconOf(option, inside), NameOf(option, inside),
                    same ? null : nested && inside.Any(s => !s.Done) ? "Click to choose" : nested ? With(option, false) : facts[i], option.Blocked, option, () =>
                {
                    if (nested) { OpenPicker((inside.FirstOrDefault(s => !s.Done) ?? inside[0]).Key, x, cy, "s:slot:" + slot.Key + ":" + option.Key); return; }
                    if (option.Blocked != null && !on) return;
                    // Picking an option that holds a choice of its own opens that one at once.
                    if (!on && Rules.Pick(Draft, slot.Key, option.Key))
                    {
                        var next = Rules.Slots(Draft, BuilderStep.Equipment).FirstOrDefault(s => !s.Done && s.Depth > slot.Depth && s.Key.StartsWith(slot.Key + "/" + option.Key + "/", StringComparison.Ordinal));
                        if (next != null) SetPicker(next.Key, x, cy, "s:slot:" + slot.Key + ":" + option.Key);
                        Context.Changed();
                    }
                    else ChoiceControl.Click(slot, option, Context);
                }, slot.Selected.Count == 0);
                if (i > 0) StageUi.Text(box, "or", "st-or", x - fit.Pitch / 2 - 24, cy - 20, 48, 38, fit.Pitch < 130 ? 19 : tight ? 22 : 26);
            }
            if (same) StageUi.Text(box, slot.Title.StartsWith("(", StringComparison.Ordinal) ? "From " + slot.Source : A(slot.Title) + ", from " + slot.Source, "st-facts st-wrap st-center",
                cx - fit.Pitch * 1.5f, cy + fit.NameY + 28, fit.Pitch * 3, 44);
        }

        /// <summary>Many options: one roundel that opens the list.</summary>
        void Single(VisualElement box, ChoiceSlot slot, float cx, float cy, bool tight)
        {
            var fit = FitOf(1, tight);
            fit.NameWidth = tight ? 340 : 380;
            string name = "s:slot:" + slot.Key;
            var picks = slot.Selected.GroupBy(k => k).Select(g => Times(LabelOf(slot, g.Key), g.Count())).ToList();
            string icon = slot.Selected.Count > 0 ? slot.Selected[0] : slot.Options.All(o => (Data.Find(o.RefId) as Gear)?.IsWeapon == true) ? "weapon" : slot.Options[0].RefId;
            var first = slot.Options.FirstOrDefault(o => o.Key == slot.Selected.FirstOrDefault());
            Roundel(box, name, cx, cy, fit, slot.Selected.Count > 0, slot.Selected.Count > 0 && !slot.Done, icon,
                picks.Count > 0 ? string.Join(", ", picks) : A(slot.Title),
                slot.Done && first != null ? FactsOf(first) + "\nClick to change, from " + slot.Source : "Click to choose, from " + slot.Source, null, first, () => OpenPicker(slot.Key, cx, cy, name), slot.Selected.Count == 0);
        }

        static string A(string title)
        {
            foreach (var word in new[] { "A ", "An ", "Any ", "One ", "Two ", "Three " })
                if (title.StartsWith(word, StringComparison.OrdinalIgnoreCase)) return title;
            return ("AEIOU".IndexOf(char.ToUpperInvariant(title[0])) >= 0 ? "An " : "A ") + char.ToLowerInvariant(title[0]) + title.Substring(1);
        }

        void Roundel(VisualElement box, string name, float x, float cy, Fit fit, bool on, bool open, string icon, string title, string facts, string blocked, ChoiceOption option, Action click, bool waiting)
        {
            float size = 240 * fit.Scale, disc = 98 * fit.Scale, w = fit.NameWidth, small = fit.Pitch < 130 ? 16 : 17;
            float font = LegendText.Fit(LegendText.Heading, title, w - 4, fit.NameSize, fit.NameSize > 22 ? 20 : 17);
            int lines = Mathf.Min(2, LegendText.Lines(LegendText.Heading, title, w - 4, font));
            float line = Mathf.Ceil(font * LegendText.LineHeight(LegendText.Heading));
            string under = blocked ?? facts;
            int most = blocked != null ? 4 : fit.Pitch < 130 ? 3 : 2;
            float factsY = fit.NameY - 6 + lines * line, height = disc + factsY + (under == null ? 0 : most * 21 + 4);

            var b = LegendFrame.Place(Kit.Press(box, name, click, "st-roundel"), x - w / 2, cy - disc, w, height);
            b.EnableInClassList("st-roundel--on", on);
            b.EnableInClassList("st-roundel--blocked", blocked != null);
            b.EnableInClassList("st-roundel--waiting", waiting && blocked == null); // nothing chosen here yet: lit, not spent
            float cx = w / 2;
            var glow = Kit.Art.Picture(cx - size * 0.55f, disc - size * 0.55f, size * 1.1f, size * 1.1f, "glow");
            glow.AddToClassList("st-roundel__glow");
            b.Add(glow);
            var glass = Kit.Art.Picture(cx - size / 2, disc - size / 2, size, size, on ? "gear_on" : "gear_off");
            glass.AddToClassList("st-roundel__glass");
            b.Add(glass);
            float picture = Mathf.Round(92 * fit.Scale);
            bool kind = icon == "weapon" || icon == "gear";
            var image = LegendFrame.Place(Kit.Icon(kind ? null : icon, kind ? icon : null), cx - picture / 2, disc - picture / 2, picture, picture);
            image.AddToClassList("st-roundel__icon");
            b.Add(image);
            float tick = Mathf.Max(30, 40 * fit.Scale);
            if (on && !open) b.Add(Kit.Art.Picture(cx + 46 * fit.Scale, disc + 40 * fit.Scale, tick, tick, "tick"));

            StageUi.Text(b, title, lines > 1 ? "st-roundel__name st-wrap st-center" : "st-roundel__name", 0, disc + fit.NameY - 6, w, lines * line + 2, font);
            if (under != null)
                StageUi.Text(b, blocked != null || open ? under : string.Join("\n", under.Split('\n').Select((t, i) => StageUi.Shorten(t, w - 6, small, under.IndexOf('\n') < 0 ? most : 1))),
                    "st-facts st-wrap st-center" + (blocked != null || open ? " st-facts--open" : ""), 0, disc + factsY, w, most * 21 + 4, small);
            if (option == null) return;
            if (option.RefId != null) Kit.Tip(b, option.RefId, true);
            else Kit.Tip(b, option.Label, option.Summary, null, true);
        }

        // ---------- Words ----------
        string LabelOf(ChoiceSlot slot, string key) => StageUi.Natural(slot.Options.FirstOrDefault(o => o.Key == key)?.Label ?? SlideUi.Name(Data, key));

        static string Times(string name, int count) => count > 1 ? name + " \u00d7 " + count : name;

        static string[] Pieces(ChoiceOption option) => (option.Label ?? "").Split(new[] { " + " }, StringSplitOptions.None);

        /// <summary>The first piece of a bundle, or what was chosen in its place.</summary>
        string NameOf(ChoiceOption option, List<ChoiceSlot> inside)
        {
            var picks = inside == null ? null : inside.SelectMany(s => s.Selected.GroupBy(k => k).Select(g => Times(LabelOf(s, g.Key), g.Count()))).ToList();
            return picks != null && picks.Count > 0 ? string.Join(", ", picks) : StageUi.Natural(Pieces(option)[0]).Replace(" \u00d7", " \u00d7 ");
        }

        /// <summary>"and crossbow bolt × 20": the rest of a bundle.</summary>
        static string With(ChoiceOption option, bool ofMany)
        {
            var rest = Pieces(option).Skip(1).Select(p => StageUi.Natural(p).ToLowerInvariant().Replace(" \u00d7", " \u00d7 ")).ToList();
            return rest.Count == 0 ? "Click to change" : "and " + string.Join(", ", rest);
        }

        string FactsOf(ChoiceOption option)
        {
            if (option.RefId == null)
            {
                if (Pieces(option).Length > 1) return With(option, true);
                return option.Key.Contains("focus") ? "Crystal, orb, rod, staff or wand" : option.Key.Contains("instrument") ? "Flute, drum, viol and others" : "One of your choice".Replace("One", option.Key.StartsWith("two", StringComparison.Ordinal) ? "Two" : "One");
            }
            return GearFacts(option.RefId, false);
        }

        /// <summary>What a thing is good for, in a few words.</summary>
        string GearFacts(string id, bool full)
        {
            if (!(Data.Find(id) is Gear gear)) return "";
            if (id == "gear.component-pouch") return full ? "Stands in for every material component without a price." : "Small things for every spell";
            if (id == "gear.spellbook") return "100 blank pages. The spells you choose go in here.";
            if (gear.Contents != null && gear.Contents.Count > 0)
            {
                var things = gear.Contents.Select(i => Times(Plain(SlideUi.Name(Data, i.GearId)), full ? i.Quantity : 1)).ToList();
                if (!full) things.Remove("backpack");
                string all = string.Join(", ", things);
                return all.Length == 0 ? "" : char.ToUpperInvariant(all[0]) + all.Substring(1);
            }
            switch (gear.GearCategory)
            {
                case "Holy Symbols": return full ? "A holy symbol. Clerics and paladins cast through it." : "A holy symbol";
                case "Druidic Foci": return full ? "A druidic focus. Druids cast through it." : "A druidic focus";
                case "Arcane Foci": return full ? "An arcane focus. It stands in for material components without a price." : "An arcane focus";
            }
            return Rules.Summary(id) ?? "";
        }

        /// <summary>"Rope, hempen (50 feet)" → "hempen rope".</summary>
        static string Plain(string name)
        {
            int paren = name.IndexOf(" (", StringComparison.Ordinal);
            return StageUi.Natural(paren < 0 ? name : name.Substring(0, paren)).ToLowerInvariant();
        }

        string IconOf(ChoiceOption option, List<ChoiceSlot> inside)
        {
            string picked = inside?.SelectMany(s => s.Selected).FirstOrDefault();
            if (picked != null) return picked;
            if (option.RefId != null) return option.RefId;
            if (option.Key.Contains("focus")) return "gear.crystal";
            if (option.Key.Contains("instrument")) return "gear.drum";
            foreach (var piece in Pieces(option))
            {
                if (piece.IndexOf("weapon", StringComparison.OrdinalIgnoreCase) >= 0) return "weapon";
                int times = piece.IndexOf(" \u00d7", StringComparison.Ordinal);
                string name = times < 0 ? piece : piece.Substring(0, times);
                var gear = Data.All<Gear>().FirstOrDefault(g => g.Name == name);
                if (gear != null) return gear.Id;
            }
            return "gear";
        }

        // ---------- The sill ----------
        void Shelf(VisualElement glass)
        {
            Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen);
            Data.TryGet<Background>(Draft.BackgroundId, out var background);
            var things = new List<(string id, int count, string source, string chip)>();
            if (chosen != null) foreach (var i in chosen.StartingEquipment) things.Add((i.Equipment, i.Quantity, chosen.Name, null));
            if (background != null) foreach (var i in background.StartingEquipment) things.Add((i.Equipment, i.Quantity, background.Name, "chip_none"));
            var gold = background?.StartingGold;
            int all = things.Count + (gold != null ? 1 : 0);
            if (all == 0)
            {
                StageUi.Text(glass, background == null ? "Your background adds more gear once you have chosen one." : "Only the choices above.", "st-pale", 48, 868, 640, 26);
                return;
            }
            StageUi.Text(glass, "You always", "st-kicker", 48, 808, 180, 42, 27);
            StageUi.Text(glass, "get", "st-kicker", 48, 838, 180, 42, 27);
            float pitch = all > 1 ? Mathf.Min(200, 800f / (all - 1)) : 200;
            for (int i = 0; i < all; i++)
            {
                float x = 330 + i * pitch;
                bool coin = i == things.Count;
                var b = StageUi.Box(glass, "st-shelf", x - Mathf.Min(95, pitch / 2 - 4), 792, Mathf.Min(190, pitch - 8), 148);
                float middle = Mathf.Min(95, pitch / 2 - 4);
                if (coin) b.Add(Kit.Art.Picture(middle - 62, -4, 124, 124, "coin"));
                else
                {
                    var art = Kit.Look.ClassArt("chip");
                    b.Add(Kit.Art.Picture(middle - 58, 0, 116, 116, things[i].chip ?? art.name, art.fallback));
                    b.Add(LegendFrame.Place(Kit.Icon(things[i].id), middle - 29, 29, 58, 58));
                }
                string name = coin ? gold.Quantity + (gold.Unit == "gp" ? " gold pieces" : " " + gold.Unit) : Times(StageUi.Natural(SlideUi.Name(Data, things[i].id)), things[i].count);
                StageUi.Fitted(b, name, "st-shelf__name", LegendText.Line, 0, 118, middle * 2, 32, 19, 15);
                if (coin) Kit.Tip(b, name, "From " + background.Name);
                else Kit.Tip(b, name, "From " + things[i].source + ". " + (Rules.Summary(things[i].id) ?? ""), Describer(things[i].id));
            }
        }

        Func<IEnumerable<string>> Describer(string id) => () => Rules.Describe(id);

        // ---------- Parchment ----------
        void Parchment(VisualElement glass)
        {
            var area = carried.Fill(glass, RightX, 168, RightWidth + 22, 724, Draft.ClassId ?? "");
            var box = Kit.Box(area, "st-grow");
            box.style.width = RightWidth;
            Kit.Heading(box, "In a fight", null, true, null, RightWidth);
            // Fists only count for those who train them, or who have nothing else.
            bool open = Rules.Slots(Draft, BuilderStep.Equipment).Any(s => !s.Done);
            var attacks = sheet.Attacks.Where(a => a.Name != "Unarmed strike" || Draft.ClassId == "class.monk" || sheet.Attacks.Count == 1 && !open).ToList();
            bool compact = attacks.Count > 2;
            if (attacks.Count == 0) Kit.Text(box, "Choose a weapon to see your attack.", "st-ink", "st-quiet");
            foreach (var a in attacks)
                Number(box, SlideUi.Signed(a.AttackBonus), StageUi.Natural(a.Name), a.Damage + (string.IsNullOrEmpty(a.Note) ? "" : ", " + a.Note), a.Proficient ? null : "not proficient", compact);
            if (sheet.ArmorClass > 0) Number(box, sheet.ArmorClass.ToString(), "Armor Class", sheet.ArmorClassNote, null, compact);
            foreach (string warning in sheet.Warnings) Kit.Text(box, warning, "st-warn");

            double weight = sheet.Items.Sum(i => i.WeightLb ?? 0);
            int? strength = sheet.Abilities.Find(a => a.Id == "ability.str")?.Score;
            string load = weight <= 0 ? null : weight.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " lb" + (strength.HasValue ? " of " + strength.Value * 15 : "");
            Kit.Heading(box, "What you carry", load, !strength.HasValue || weight <= strength.Value * 15, null, RightWidth);
            var also = new List<string>();
            foreach (var item in sheet.Items)
            {
                var gear = Data.Find(item.Id) as Gear;
                bool plain = gear == null || gear.IsWeapon || gear.GearCategory == "Ammunition" || item.Id == "gear.clothes-common" || item.Id == "gear.pouch" || item.Id == "gear.quiver";
                if (plain) { also.Add(Times(Plain(item.Name), item.Quantity)); continue; }
                Kit.Row(box, null, item.Id, Times(StageUi.Natural(item.Name), item.Quantity) + (item.Worn ? ", worn" : ""), StageUi.Shorten(GearFacts(item.Id, true), 530, 17, 2), RightWidth, false, null, null, item.Id)
                    .AddToClassList("kit-row--plain");
            }
            if (sheet.Copper > 0) also.Add(SlideUi.Coins(sheet.Copper));
            if (also.Count > 0)
            {
                string all = string.Join(", ", also) + ".";
                Kit.Text(box, also.Count < sheet.Items.Count + (sheet.Copper > 0 ? 1 : 0) ? "Also " + all : char.ToUpperInvariant(all[0]) + all.Substring(1), "st-ink", "st-also");
            }
            if (sheet.Items.Count == 0 && sheet.Copper == 0) Kit.Text(box, "Nothing yet.", "st-ink");
        }

        void Number(VisualElement box, string number, string name, string facts, string problem, bool compact)
        {
            var row = Kit.Box(box, "st-number");
            if (compact) row.AddToClassList("st-number--compact");
            Kit.Text(row, number, "st-number__value");
            var words = Kit.Box(row, "st-number__words");
            Kit.Text(words, name, "st-number__name");
            Kit.Text(words, facts + (problem == null ? "" : " \u00b7 " + problem), problem == null ? "st-ink" : "st-warn");
        }
    }
}
