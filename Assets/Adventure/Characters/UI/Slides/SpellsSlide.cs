using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// An open book: the spells to choose from on the left page, what the character has on the right one. The counts on the
    /// glass decide what the left page lists: cantrips, spells known, the wizard's book, or what is prepared.
    /// </summary>
    internal sealed class SpellsSlide : StageSlide
    {
        const float LeftX = 488, LeftWidth = 612, RightX = 1204, RightWidth = 626;

        public override string Title => "Spells";
        public override LegendPaper Paper(BuilderContext context) => LegendPaper.None;
        // What is on the glass or the left page gets its tip over the right page.
        public override (float left, float right) TipSides(BuilderContext context) => (1112, 10000);

        string tab, tabsOf;
        SpellList list;
        readonly StageUi.KeptScroll pages = new StageUi.KeptScroll("st-scroll");

        IReadOnlyList<ChoiceSlot> slots;
        CharacterSheet sheet;

        static readonly HashSet<string> Main = new HashSet<string> { "spells/cantrips", "spells/known", "spells/book", "spells/prepared" };

        ChoiceSlot Slot(string kind) => slots.FirstOrDefault(s => s.Key == "spells/" + kind);

        protected override void FillGlass(VisualElement glass)
        {
            glass.Add(Kit.Art.Picture(414, 78, 1484, 834, "book_spread"));
            StageUi.Text(glass, Context.Prepare ? "Prepare spells" : "Choose your spells", "kicker", 48, 82, 350, 50);
            Data.TryGet<CharacterClass>(Draft.ClassId, out var caster);
            slots = Rules.Slots(Draft, BuilderStep.Spells) ?? Array.Empty<ChoiceSlot>();
            sheet = Rules.Compute(Draft, true) ?? new CharacterSheet();
            if (slots.Count == 0)
            {
                Kit.Text(StageUi.Box(glass, "st-box", LeftX, 190, LeftWidth, 80), caster == null ? "Choose a class first: it decides whether you cast spells, and which."
                    : "The " + caster.Name.ToLowerInvariant() + " has no spells to choose at level " + sheet.Level + ".");
                ToStep(glass, caster == null || Rules.ClassFixed(Draft) ? "Go to class" : "Change class", BuilderStep.Class, LeftX, 270);
                return;
            }

            if (tabsOf != Draft.ClassId || slots.All(s => s.Key != tab))
            {
                tabsOf = Draft.ClassId;
                tab = (slots.FirstOrDefault(s => !s.Done) ?? slots[0]).Key;
            }
            if (Context.Prepare && Slot("prepared") != null) tab = "spells/prepared";
            Counts(glass);
            Casting(glass);
            LeftPage(glass, slots.First(s => s.Key == tab), caster);
            RightPage(glass);
        }

        // ---------- On the glass ----------
        void Counts(VisualElement glass)
        {
            var slots = Context.Prepare ? this.slots.Where(s => s.Key == "spells/prepared").ToList() : this.slots;
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                string key = slot.Key;
                bool on = key == tab;
                var card = Kit.Press(glass, "s:tab:" + key, () =>
                {
                    if (tab == key) return;
                    tab = key;
                    list?.ToTop();
                    Refresh();
                }, "st-count");
                if (slots.Count > 3)
                {
                    // Up to six at high levels: one line each.
                    LegendFrame.Place(card, 30, 140 + i * 78, 372, 74);
                    card.EnableInClassList("st-count--on", on);
                    card.EnableInClassList("st-count--low", on);
                    string few = slot.Selected.Count.ToString();
                    float wide = LegendText.Width(LegendText.Black, few, 46);
                    StageUi.Text(card, few, "st-count__number", 18, -4, wide + 6, 78, 46);
                    StageUi.Text(card, "of " + slot.Choose, "st-count__of", 24 + wide, 20, 60, 36, 20);
                    StageUi.Fitted(card, NameOf(slot), "st-count__name", LegendText.Line, 120, 10, 236, 32, 23, 16);
                    StageUi.Text(card, slot.Done ? "done" : slot.Choose - slot.Selected.Count + " to go", slot.Done ? "st-count__done" : "st-count__open", 120, 40, 200, 24);
                    continue;
                }
                LegendFrame.Place(card, 30, 140 + i * 150, 372, 140);
                card.EnableInClassList("st-count--on", on);
                if (on)
                {
                    card.Add(StageUi.Sliced(Kit.Art, "card_on", "st-card", 372, 140));
                    card.Add(StageUi.Glass(Kit.Art, "card_on", 372, 140));
                }
                string number = slot.Selected.Count.ToString();
                float width = LegendText.Width(LegendText.Black, number, 78);
                StageUi.Text(card, number, "st-count__number", 22, -13, width + 6, 116);
                StageUi.Text(card, "of " + slot.Choose, "st-count__of", 28 + width, 32, 80, 40);
                StageUi.Text(card, NameOf(slot), "st-count__name", 166, 26, 190, 38);
                StageUi.Text(card, WordsOf(slot), "st-count__text st-wrap", 166, 59, 192, 66);
                if (slot.Done)
                {
                    card.Add(Kit.Art.Picture(22, 86, 30, 30, "tick"));
                    StageUi.Text(card, "done", "st-count__done", 58, 89, 90, 24);
                }
                else StageUi.Text(card, slot.Choose - slot.Selected.Count + " to go", "st-count__open", 22, 89, 130, 24);
            }
        }

        static string NameOf(ChoiceSlot slot)
        {
            switch (slot.Key)
            {
                case "spells/known": return "Known";
                case "spells/book": return "Spellbook";
                case "spells/prepared": return "Prepared";
                default: return slot.Title;
            }
        }

        int MaxLevel => Mathf.Max(1, sheet.Spellcasting == null ? 1 : Array.FindLastIndex(sheet.Spellcasting.Slots, n => n > 0));

        string WordsOf(ChoiceSlot slot)
        {
            switch (slot.Key)
            {
                case "spells/cantrips": return "Known by heart, cast at will";
                case "spells/known": return MaxLevel == 1 ? "Level 1 spells you can always cast" : "Up to level " + MaxLevel + ". Swap freely when you gain a level";
                case "spells/book": return MaxLevel == 1 ? "Level 1 spells you own" : "Spells you own, up to level " + MaxLevel;
                case "spells/prepared":
                    var ability = CastingAbility();
                    if (ability == null) return "Ready to cast today";
                    if (!ability.Score.HasValue) return "Set " + ability.FullName + " to see how many";
                    return ability.Modifier < 1 ? "Ready to cast today: at least one" : sheet.Level > 1 ? "Ready to cast today" : "Ready to cast today: 1 + " + ability.FullName + " " + ability.Modifier;
                default: return "";
            }
        }

        AbilityLine CastingAbility() => sheet.Spellcasting == null ? null : sheet.Abilities.Find(a => a.FullName == sheet.Spellcasting.AbilityName);

        void Casting(VisualElement glass)
        {
            var casting = sheet.Spellcasting;
            if (casting == null) return;
            StageUi.Text(glass, "How you cast", "st-kicker", 48, 622, 340, 42);
            var row = StageUi.Box(glass, "st-row", 48, 662, 360, 66);
            void Number(string value, string name)
            {
                Kit.Text(row, value, "st-cast__number");
                Kit.Text(row, name, "st-cast__name");
            }
            Number(casting.SaveDc.ToString(), "save DC");
            Number(SlideUi.Signed(casting.AttackBonus), "to hit");
            var levels = Enumerable.Range(1, casting.Slots.Length - 1).Where(l => casting.Slots[l] > 0).ToList();
            if (levels.Count == 1)
            {
                int slotCount = casting.Slots[levels[0]];
                for (int i = 0; i < slotCount && i < 4; i++) glass.Add(Kit.Art.Picture(46 + i * 42, 732, 42, 53, Kit.Look.ClassArt("pip")));
                string count = slotCount == 1 ? "one" : slotCount == 2 ? "two" : slotCount.ToString();
                StageUi.Text(glass, count + (casting.PactMagic ? " Pact Magic slot" : " spell slot") + (slotCount == 1 ? "" : "s") + ", level " + levels[0], "st-pale", 56 + Mathf.Min(slotCount, 4) * 42, 746, 270, 24);
            }
            else
                for (int i = 0; i < levels.Count; i++)
                {
                    // "4 x level 1" as a small gem with the number of slots, the level under it.
                    float x = 46 + i * 40;
                    glass.Add(Kit.Art.Picture(x, 732, 34, 43, Kit.Look.ClassArt("pip")));
                    StageUi.Text(glass, casting.Slots[levels[i]] + "", "st-slot__count", x, 740, 34, 26);
                    StageUi.Text(glass, "L" + levels[i], "st-pale st-slot__level", x, 776, 34, 22);
                }

            var ability = CastingAbility();
            if (ability == null || ability.Score.HasValue) return;
            StageUi.Text(glass, ability.FullName + " has no score yet, so these numbers will change.", "st-count__open st-wrap", 48, 796, 340, 44);
            var link = LegendKit.Plaque(Kit.Art, "Set the abilities", "plaque", () => GoTo(BuilderStep.Abilities));
            link.name = "s:goto:abilities";
            glass.Add(LegendFrame.Place(link, 44, 846, LegendKit.PlaqueWidth(link.text), 42));
        }

        // ---------- Left page ----------
        void LeftPage(VisualElement glass, ChoiceSlot slot, CharacterClass caster)
        {
            if (list == null) list = new SpellList(Context);
            string title = slot.Key == "spells/cantrips" ? caster.Name + " cantrips"
                : slot.Key == "spells/prepared" && Slot("book") != null ? "In your spellbook"
                : Main.Contains(slot.Key) ? caster.Name + (MaxLevel == 1 ? " spells, level 1" : " spells, up to level " + MaxLevel) : slot.Title;
            StageUi.Heading(Kit, glass, LeftX, 118, LeftWidth, title, slot.Options.Count + (slot.Key == "spells/cantrips" ? " cantrip" : " spell") + (slot.Options.Count == 1 ? "" : "s"));
            list.Show(glass, slot, Context, slot.Options.Count > 0 ? null : "Your spellbook is empty. Fill it first, then choose what to prepare.");
        }

        // ---------- Right page ----------
        void RightPage(VisualElement glass)
        {
            var cantrips = Slot("cantrips");
            var racial = sheet.RacialSpells.Where(s => s.Level == 0).ToList();
            float y = 118;
            if (cantrips != null || racial.Count > 0)
            {
                int choose = cantrips?.Choose ?? 0, all = choose + racial.Count;
                StageUi.Heading(Kit, glass, RightX, y, RightWidth, "Cantrips", cantrips == null ? null : cantrips.Selected.Count + " of " + choose, cantrips?.Done ?? true);
                float pitch = Mathf.Min(157, RightWidth / all), lens = Mathf.Min(82, pitch - 14);
                for (int i = 0; i < all; i++)
                {
                    float x = RightX + pitch / 2 + i * pitch;
                    string id = i >= choose ? racial[i - choose].Id : i < cantrips.Selected.Count ? cantrips.Selected[i] : null;
                    Place(glass, id, x, 208, lens, pitch - 4, 254, "Empty");
                    if (i >= choose) StageUi.Fitted(glass, "from " + Before(racial[i - choose].Note), "st-source", LegendText.Bold, x - pitch / 2, 278, pitch, 22, 16, 15);
                }
                y = 304;
            }

            ChoiceSlot book = Slot("book"), prepared = Slot("prepared"), known = Slot("known"), main = book ?? prepared ?? known;
            var special = Main.Contains(tab) ? null : slots.First(s => s.Key == tab); // Magical Secrets, Mystic Arcanum...
            if (special != null) { book = prepared = null; main = known = special; }
            if (main == null) return;
            // Subclass spells of those who prepare are always there and do not count.
            var always = prepared == null ? new List<SpellLine>() : sheet.Spellcasting?.Spells.Where(s => !string.IsNullOrEmpty(s.Note)).ToList() ?? new List<SpellLine>();
            var counted = prepared ?? known;
            StageUi.Heading(Kit, glass, RightX, y, RightWidth, book != null ? "Your spellbook" : prepared != null ? "Prepared" : special != null ? special.Title : "Spells known",
                counted.Selected.Count + " of " + counted.Choose + (book != null ? " prepared" : ""), counted.Done);

            int places = always.Count + Mathf.Max(main.Choose, main.Selected.Count);
            bool small = places > 6;
            int columns = small ? 4 : 3;
            float wide = RightWidth / columns, high = small ? book != null ? 210 : 175 : 230, size = small ? 84 : 104;
            VisualElement box = glass;
            float left = RightX, top = y + 66;
            int rows = (places + columns - 1) / columns;
            if (rows > 2)
            {
                var area = pages.Fill(glass, RightX, top, RightWidth + 16, 850 - top);
                box = Kit.Box(area, "st-grow");
                box.style.height = rows * high;
                (left, top) = (0, 0);
            }
            for (int i = 0; i < places; i++)
            {
                float x = left + wide / 2 + i % columns * wide, cy = top + size / 2 + 6 + i / columns * high;
                int at = i - always.Count;
                string id = at < 0 ? always[i].Id : at < main.Selected.Count ? main.Selected[at] : null;
                bool ready = book != null && id != null && prepared != null && prepared.Selected.Contains(id);
                if (ready || at < 0) box.Add(Kit.Art.Picture(x - size * 0.73f, cy - size * 0.73f, size * 1.46f, size * 1.46f, "gear_on"));
                float below = Place(box, id, x, cy, size, wide - 8, cy + size * 0.67f, book != null ? "Empty page" : "Empty");
                if (at < 0) StageUi.Fitted(box, Before(always[i].Note), "st-source", LegendText.Bold, x - wide / 2, below - 2, wide, 22, 16, 15);
                else if (book != null && id != null && prepared != null) Prepare(box, prepared, id, ready, x - 60, below);
            }
            if (book == null && prepared != null && !Context.Prepare) StageUi.Text(glass, "You can prepare others after a long rest.", "kit-note", RightX, 794, RightWidth, 24);
        }

        /// <summary>A lens with its name, or an empty place. Returns where the next line can stand.</summary>
        float Place(VisualElement parent, string id, float x, float y, float size, float width, float nameY, string empty)
        {
            if (id == null || !Data.TryGet<Spell>(id, out var spell))
            {
                parent.Add(Kit.Art.Picture(x - size * 0.66f, y - size * 0.66f, size * 1.32f, size * 1.32f, "gear_off"));
                StageUi.Text(parent, id ?? empty, "st-empty", x - width / 2, nameY, width, 26);
                return nameY + 26;
            }
            var lens = StageUi.Lens(Kit, spell, x, y, size);
            lens.AddToClassList("st-lens");
            parent.Add(Kit.Tip(lens, id));
            float font = LegendText.Fit(LegendText.Heading, spell.Name, width - 2, 21, 18);
            bool one = LegendText.Width(LegendText.Heading, spell.Name, font) <= width - 2;
            if (!one && spell.Name.IndexOf(' ') < 0) { font = LegendText.Fit(LegendText.Heading, spell.Name, width - 2, 18, 13); one = true; }
            if (!one) font = LegendText.Lines(LegendText.Heading, spell.Name, width - 4, 19) <= 2 ? 19 : 16;
            StageUi.Text(parent, spell.Name, one ? "st-name" : "st-name st-name--wrap", x - width / 2, nameY - 3, width, one ? 30 : 54, font);
            return nameY + (one ? 26 : 50);
        }

        void Prepare(VisualElement parent, ChoiceSlot prepared, string id, bool ready, float x, float y)
        {
            var option = prepared.Options.FirstOrDefault(o => o.Key == id);
            var b = LegendKit.Plaque(Kit.Art, ready ? "Prepared" : "Prepare", ready ? "plaque plaque--gold st-ready" : "plaque", () =>
            {
                if (option != null) ChoiceControl.Click(prepared, option, Context);
            });
            if (!ready) Kit.Art.Set(b, "plaque");
            else b.Add(Kit.Art.Picture(14, 11, 19, 19, "tick"));
            b.name = "s:prepare:" + id;
            b.SetEnabled(option != null && (ready || !prepared.Done && option.Blocked == null));
            parent.Add(LegendFrame.Place(b, x, y, 120, 42));
        }

        /// <summary>"High Elf, Intelligence" → "High Elf".</summary>
        static string Before(string note)
        {
            int comma = (note ?? "").IndexOf(',');
            return comma < 0 ? note ?? "" : note.Substring(0, comma);
        }
    }
}
