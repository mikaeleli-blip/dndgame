using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // Right parchment: spells, attacks and gear. A Plan holds the sizes; Choose takes the roomiest plan that fits.
    public sealed partial class CharacterSheetView
    {
        const float RightX = 1450, RightTop = 78, RightWidth = 422, RightRoom = 708, HeadingHeight = 52;
        const float GearCloser = 5; // the attack rows end with some air of their own
        const float TwoLines = 58; // attack rows from this height have the damage under the name

        sealed class Plan
        {
            /// <summary>Row height of the known or prepared spells (on a round chip from 40), and of cantrips.</summary>
            public float Spell = 51, Small = 30;
            /// <summary>Row height of the attacks; 0 = as in the design: large, and the unarmed strike small.</summary>
            public float Attack;
            /// <summary>Row height of gear with icons; 0 = gear as running text.</summary>
            public float Gear;
            /// <summary>Lines of running text to show; the rest scrolls.</summary>
            public int GearLines = int.MaxValue;
            public float Gap = 11;
        }

        sealed class SpellGroup
        {
            public string Title;
            public List<SpellLine> Spells;
            public bool Small, Running;
            /// <summary>The slots of this level stand in the title. 0 = none there.</summary>
            public int Slots;
        }

        List<SpellGroup> groups;
        float rightScroll, gearScroll;
        List<string> gearNames;

        void RightWing(VisualElement root)
        {
            groups = SpellGroups();
            gearNames = sheet.Items.Select(i => GearName(i)).ToList();
            var plan = Choose();
            var area = Ui.Scroll("wing-scroll");
            Place(area, RightX - 10, RightTop, RightWidth + 26, RightRoom + 4);
            SlideUi.KeepScroll(area, rightScroll, v => rightScroll = v);
            var content = Ignored(Ui.Box("wing-content"));
            content.style.width = RightWidth + 10;
            area.Add(content);
            root.Add(area);

            float y = 0;
            // With many spell levels the wing scrolls: the attacks come first then, so that they are always in sight.
            if (ManyLevels) y = Attacks(content, plan, y) + plan.Gap;
            if (sheet.Spellcasting != null) y = Spells(content, plan, y) + plan.Gap;
            if (!ManyLevels) y = Attacks(content, plan, y);
            if (sheet.Spellcasting == null && groups.Count > 0) y = Groups(content, plan, y + 10);
            y = Gear(content, plan, y + plan.Gap - GearCloser);
            content.style.height = y;
        }

        /// <summary>Slots of more than one level: each spell level is a group with its slots.</summary>
        bool ManyLevels => sheet.Spellcasting != null && sheet.Spellcasting.Slots.Count(n => n > 0) > 1;

        // ---------- The plan ----------
        Plan Choose()
        {
            bool caster = sheet.Spellcasting != null;
            var plans = new List<Plan>();
            if (caster)
            {
                plans.Add(new Plan { Attack = TwoLines, Gear = 32 });
                if (sheet.Attacks.Count <= 3) plans.Add(new Plan { Gear = 30 });
                if (sheet.Attacks.Count <= 3) plans.Add(new Plan());
                plans.Add(new Plan { Attack = 40, Gear = 30 });
                plans.Add(new Plan { Attack = 40 });
                plans.Add(new Plan { Spell = 44, Small = 28, Attack = 36, Gap = 10 });
                plans.Add(new Plan { Spell = 40, Small = 27, Attack = 33, Gap = 8 });
                plans.Add(new Plan { Spell = 30, Small = 27, Attack = 33, Gap = 8 });
            }
            else
            {
                plans.Add(new Plan { Attack = 76, Gear = 36 });
                plans.Add(new Plan { Attack = TwoLines, Gear = 32 });
                plans.Add(new Plan { Attack = 44, Gear = 30 });
                plans.Add(new Plan { Attack = TwoLines });
                plans.Add(new Plan { Attack = 44 });
                plans.Add(new Plan { Attack = 36, Gap = 8 });
            }
            foreach (var plan in plans)
            {
                float left = RightRoom - Height(plan);
                if (left < 0) continue;
                Spread(plan, left);
                return plan;
            }
            // Only the gear is too long: it scrolls on its own, so that every title stays in sight.
            foreach (var plan in new[] { new Plan { Attack = caster ? 40 : TwoLines }, plans[plans.Count - 1] })
            {
                plan.GearLines = 3;
                float left = RightRoom - Height(plan);
                if (left < 0) continue;
                plan.GearLines += (int)(left / 23);
                return plan;
            }
            return new Plan { Attack = 44, Spell = 44, Small = 28 }; // the whole wing scrolls
        }

        /// <summary>Use what is left over: larger attacks first, then gear rows, then the space between the parts.</summary>
        void Spread(Plan plan, float left)
        {
            int attacks = Mathf.Max(1, sheet.Attacks.Count), rows = (sheet.Items.Count + 1) / 2;
            if (plan.Attack >= TwoLines)
            {
                float more = Mathf.Min(left / attacks, (sheet.Spellcasting == null ? 104 : 80) - plan.Attack);
                plan.Attack += more;
                left -= more * attacks;
            }
            if (plan.Gear > 0 && rows > 0)
            {
                float more = Mathf.Min(left / rows, 40 - plan.Gear);
                plan.Gear += more;
                left -= more * rows;
            }
            int chips = groups.Sum(g => g.Small ? 0 : (g.Spells.Count + 1) / 2);
            if (plan.Spell >= 40 && chips > 0)
            {
                float more = Mathf.Min(left / chips, 51 - plan.Spell);
                plan.Spell += more;
                left -= more * chips;
            }
            if (left > 30) plan.Gap += Mathf.Min(30, (left - 20) / (sheet.Spellcasting == null ? 1 : 2));
        }

        float Height(Plan p)
        {
            float y = HeadingHeight + AttacksHeight(p) + p.Gap - GearCloser + HeadingHeight + GearHeight(p);
            if (sheet.Spellcasting != null) y += SpellTop + groups.Sum(g => GroupHeight(p, g)) + p.Gap;
            else if (groups.Count > 0) y += 10 + groups.Sum(g => GroupHeight(p, g));
            return y;
        }

        // ---------- Spells ----------
        const float SpellTop = 144; // title and the row with save DC, attack and slots

        List<SpellGroup> SpellGroups()
        {
            var list = new List<SpellGroup>();
            var s = sheet.Spellcasting;
            void Add(string title, List<SpellLine> spells, bool small = false, bool running = false)
            {
                if (spells.Count > 0) list.Add(new SpellGroup { Title = title, Spells = spells, Small = small, Running = running });
            }
            var racial = sheet.RacialSpells.Where(x => x != null).ToList();
            if (s != null)
            {
                bool prepares = draft.Choices?.ContainsKey("spells/prepared") == true;
                if (ManyLevels)
                    for (int level = 1; level <= 9; level++)
                    {
                        var spells = s.Spells.Where(x => x != null && x.Level == level).OrderBy(x => x.Name, StringComparer.Ordinal).ToList();
                        if (spells.Count > 0 || s.Slots[level] > 0) list.Add(new SpellGroup { Title = "Level " + level, Spells = spells, Small = true, Slots = level });
                    }
                else if (s.Spells.Any(x => x?.Level > 1)) // the warlock: one kind of slot for all levels
                    foreach (var g in s.Spells.Where(x => x != null).GroupBy(x => x.Level).OrderBy(g => g.Key)) Add("Level " + g.Key, g.OrderBy(x => x.Name, StringComparer.Ordinal).ToList(), true);
                else
                {
                    Add(prepares ? "Prepared" : "Known", s.Spells.Where(x => x != null && x.Note == null).ToList());
                    foreach (var g in s.Spells.Where(x => x?.Note != null).GroupBy(x => x.Note)) Add(g.Key, g.ToList()); // "Life domain, always prepared"
                }
                foreach (var g in s.Special.Where(x => x != null).GroupBy(x => x.Note)) Add(g.Key, g.ToList(), true);
                // A racial cantrip with the same ability is one more cantrip; with another it says so.
                bool Same(SpellLine x) => x.Level == 0 && x.Note?.EndsWith(s.AbilityName ?? "?", StringComparison.Ordinal) == true;
                Add("Cantrips, at will", s.Cantrips.Concat(racial.Where(Same)).ToList(), true);
                racial.RemoveAll(Same);
            }
            foreach (var g in racial.GroupBy(x => x.Note ?? ""))
                Add(Join(" from ", g.All(x => x.Level == 0) ? "Cantrip" : "Spells", g.Key), g.ToList(), s != null);
            if (s != null) Add("Also in the spellbook", s.Spellbook.Where(b => b != null && s.Spells.All(x => x?.Id != b.Id)).ToList(), true, true);
            return list;
        }

        static float GroupHeight(Plan p, SpellGroup g)
        {
            if (g.Running) return 24 + 23 * WordLines(Words(g.Spells.Select(x => x.Name)), RightWidth, 18) + 2;
            return (g.Slots > 0 ? 32 : 24) + (g.Spells.Count + 1) / 2 * (g.Small ? p.Small : p.Spell) + (p.Spell < 40 ? 4 : 8);
        }

        float Spells(VisualElement root, Plan p, float y)
        {
            var s = sheet.Spellcasting;
            string sum = Ui.Signed(sheet.ProficiencyBonus) + " proficiency, " + Ui.Signed(s.AttackBonus - sheet.ProficiencyBonus) + " " + s.AbilityName;
            root.Add(Heading("Spells", 10, y, 412));
            var row = Box("casting", 10, y + 60, RightWidth, 72);
            row.Add(Number(s.SaveDc.ToString(), "save DC", "Spell save DC " + s.SaveDc, "8, " + sum));
            row.Add(Number(Ui.Signed(s.AttackBonus), "to hit", "Spell attack " + Ui.Signed(s.AttackBonus), sum));
            for (int level = 1; level < s.Slots.Length && !ManyLevels; level++)
            {
                int count = s.Slots[level];
                if (count <= 0) continue;
                var slots = Ignored(Ui.Box("casting__slots"));
                for (int i = 0; i < count; i++) slots.Add(count > 2 ? SlotGem(level, i, s.PactMagic, 26, 33) : SlotGem(level, i, s.PactMagic));
                slots.Add(Ignored(Ui.Text("level " + level + (s.PactMagic ? "\npact slot" : "\nslot") + (count == 1 ? "" : "s"), "casting__name")));
                row.Add(slots);
            }
            root.Add(row);
            return Groups(root, p, y + SpellTop);
        }

        /// <summary>One slot. Casting uses them from the right; a click uses one or gives one back.</summary>
        VisualElement SlotGem(int level, int index, bool pact, float width = 36, float height = 46)
        {
            var gem = Ui.Box("casting__slot");
            gem.style.width = width;
            gem.style.height = height;
            var spent = art.Picture(0, 0, width, height, "pip_spent");
            var full = art.Picture(0, 0, width, height, look.ClassArt("pip"));
            gem.Add(spent);
            gem.Add(full);
            void Update()
            {
                bool left = index < session.SlotsLeft(level);
                full.style.opacity = left ? 1 : 0;
                spent.style.opacity = left ? 0 : 1;
            }
            refresh.Add(Update);
            Update();
            return Act(gem, (pact ? "Pact Magic slot" : "Spell slot") + ", level " + level, pact ? "Back after a short or long rest" : "Back after a long rest", null,
                "Casting a spell uses one. Click to use or restore it yourself.", _ =>
                {
                    session.ToggleSlot(level, index < session.SlotsLeft(level));
                    return null;
                });
        }

        VisualElement Number(string value, string name, string title, string summary)
        {
            var box = Ui.Box("casting__number");
            box.Add(Ignored(Ui.Text(value, "red", "casting__value")));
            box.Add(Ignored(Ui.Text(name, "casting__name")));
            return Tip(box, title, summary);
        }

        float Groups(VisualElement root, Plan p, float y)
        {
            foreach (var g in groups)
            {
                float head = g.Slots > 0 ? 30 : g.Small ? 22 : 24;
                root.Add(Fitted(g.Title, "cap", LegendText.Bold, g.Slots > 0 ? 18 : 16, 15, 10, g.Slots > 0 ? y + 4 : y, g.Slots > 0 ? 70 : RightWidth, 20));
                for (int i = 0; g.Slots > 0 && i < sheet.Spellcasting.Slots[g.Slots]; i++)
                    root.Add(Place(SlotGem(g.Slots, i, false, 22, 28), 76 + i * 27, y, 24, 30));
                if (g.Running)
                {
                    var words = Place(Ignored(Ui.Box("words")), 10, y + 22, RightWidth + 2, GroupHeight(p, g) - 24);
                    for (int i = 0; i < g.Spells.Count; i++)
                        words.Add(SpellTip(Word(g.Spells[i].Name + (i < g.Spells.Count - 1 ? "," : ""), "words__word", 18, 23), g.Spells[i], true));
                    root.Add(words);
                }
                else for (int i = 0; i < g.Spells.Count; i++)
                {
                    float h = g.Small ? p.Small : p.Spell;
                    root.Add(SpellTip(SpellBox(g.Spells[i], g.Small || h < 40, 6 + i % 2 * 206, y + head + i / 2 * h, h), g.Spells[i]));
                }
                y += GroupHeight(p, g);
            }
            return y;
        }

        VisualElement SpellBox(SpellLine s, bool small, float x, float y, float h)
        {
            if (small)
            {
                var line = Box("small", x, y, 206, h);
                line.Add(art.Icon(s.Id, "spell", "small__icon", true));
                var label = Ignored(Ui.Text(s.Name, "small__name"));
                Fit(label, LegendText.Body, 170, 18.5f, 15);
                line.Add(label);
                return line;
            }
            float chip = Mathf.Min(46, h - 2);
            var box = Box("spell", x, y, 206, h);
            box.Add(Chip(s.Id, "spell", 0, (h - chip) / 2 - (h > 48 ? 2.5f : 0), chip));
            box.Add(Fitted(TwoLined(s.Name, 150), "ink", LegendText.Heading, LegendText.Width(LegendText.Heading, s.Name, 17) > 150 ? 17 : h > 48 ? 23 : 21, 15, chip + 8, h > 48 ? -3 : 0, 150, h));
            return box;
        }

        /// <summary>A name that would get too small on one line is broken in the middle.</summary>
        static string TwoLined(string name, float width)
        {
            if (LegendText.Width(LegendText.Heading, name, 17) <= width) return name;
            int best = -1;
            for (int i = 0; i < name.Length; i++)
                if (name[i] == ' ' && (best < 0 || Mathf.Abs(name.Length / 2f - i) < Mathf.Abs(name.Length / 2f - best))) best = i;
            return best < 0 ? name : name.Substring(0, best) + "\n" + name.Substring(best + 1);
        }

        /// <summary>An icon at its full size.</summary>
        VisualElement Chip(string id, string kind, float x, float y, float size)
        {
            var chip = Box("round-chip", x, y, size, size);
            float edge = size * 0.03f;
            chip.Add(Place(art.Icon(id, kind, "round-chip__icon"), -edge, -edge, size + 2 * edge, size + 2 * edge));
            return chip;
        }

        /// <summary>Spells that are only in the book, not prepared, can be cast as rituals or not at all.</summary>
        VisualElement SpellTip(VisualElement e, SpellLine s, bool onlyRitual = false)
        {
            string summary = Join("\n", rules.Summary(s.Id), s.Note);
            if (!session.CanCast(s, onlyRitual)) return Tip(e, s.Name, summary, () => rules.Describe(s.Id), s.Id);
            return Act(e, s.Name, summary, () => rules.Describe(s.Id), onlyRitual ? "Not prepared. Click to cast as a ritual." : "Click to cast", adv => session.Cast(s, onlyRitual, adv), s.Id);
        }

        // ---------- Attacks ----------
        ItemLine ItemOf(AttackLine a) => a.GearId == null ? null : sheet.Items.Find(i => i.Id == a.GearId); // null for the unarmed strike

        float AttackHeight(Plan p, AttackLine a) => p.Attack > 0 ? p.Attack : ItemOf(a) == null ? 42 : 56;
        float AttacksHeight(Plan p) => sheet.Attacks.Sum(a => AttackHeight(p, a));

        float Attacks(VisualElement root, Plan p, float y)
        {
            root.Add(Heading("Attacks", 10, y, RightWidth));
            y += HeadingHeight;
            foreach (var a in sheet.Attacks)
            {
                float h = AttackHeight(p, a);
                root.Add(AttackBox(a, y, h, p.Attack == 0));
                y += h;
            }
            return y;
        }

        VisualElement AttackBox(AttackLine a, float y, float h, bool design)
        {
            var item = ItemOf(a);
            var box = Box("strike", 6, y, RightWidth + 4, h);
            float x = 4, number = design ? h > 50 ? 50 : 36 : Mathf.Min(62, h * 0.8f), column = design ? 72 : number * 1.44f;
            if (sheet.Attacks.Any(x => x.AttackBonus > 9)) column = LegendText.Width(LegendText.Black, "+00", number) + 12;
            if (!design)
            {
                float chip = Mathf.Min(66, h - 6);
                // The unarmed strike has no gear entry of its own; the monk's Martial Arts has the right icon.
                box.Add(Chip(item == null ? "feature.martial-arts" : rules.IconOf(item.Id), "weapon", 0, (h - chip) / 2, chip));
                x = chip + 12;
            }
            box.Add(Fitted(Ui.Signed(a.AttackBonus), "red", LegendText.Black, number, 20, x, 0, column, h));
            x += column;
            float width = RightWidth + 4 - x;
            string details = Details(a, width), title = Natural(a.Name);
            if (h < 50) // one line: name and damage
            {
                float name = Mathf.Min(23, h * 0.6f), nameWidth = Mathf.Ceil(LegendText.Width(LegendText.Heading, title, name)) + 4;
                box.Add(Text(title, "ink", x, 0, nameWidth, h));
                box[box.childCount - 1].style.fontSize = name;
                box.Add(Fitted(a.Damage, "strike__damage", LegendText.Body, 17.5f, 15, x + nameWidth + 5, 1, width - nameWidth - 5, h));
            }
            else
            {
                // Lines around the middle: name, damage and, when there is room, the notes under it.
                bool third = !design && h >= 72 && details != a.Damage;
                float name = design ? 23 : Mathf.Clamp(h * 0.31f, 21, 28), middle = h / 2 - (third ? 11 : 0);
                box.Add(Fitted(title, "ink", LegendText.Heading, name, 17, x, middle - name * 0.42f - 21, width, 40));
                box.Add(Fitted(third ? a.Damage : details, "strike__damage", LegendText.Body, third ? 19 : 17.5f, 15, x, middle - 1, width, 24));
                if (third) box.Add(Fitted(details.Substring(a.Damage.Length + 2), "strike__note", LegendText.Body, 17, 15, x, middle + 20, width, 24));
            }
            string note = Join("\n", a.Damage, a.Note, a.Proficient ? null : "Not proficient: no proficiency bonus");
            return Act(box, title + " " + Ui.Signed(a.AttackBonus) + " to hit", note, item == null ? null : (Func<IEnumerable<string>>)(() => rules.Describe(item.Id)), RollHint, adv => session.Attack(a, adv), item == null ? "feature.martial-arts" : rules.IconOf(item.Id));
        }

        /// <summary>"1d6−1 bludgeoning, or 1d8−1 two-handed": the damage and as many short notes as fit. All are in the tip.</summary>
        static string Details(AttackLine a, float width)
        {
            string text = a.Damage;
            if (!a.Proficient) text += ", not proficient";
            foreach (var full in (a.Note ?? "").Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries))
            {
                string note = full.StartsWith("No ammunition", StringComparison.Ordinal) ? "No ammunition" : full;
                if (note.Length > 30) continue;
                string more = text + (note.EndsWith(" two-handed", StringComparison.Ordinal) ? ", or " + note : ", " + char.ToLowerInvariant(note[0]) + note.Substring(1));
                if (LegendText.Width(LegendText.Body, more, 16) <= width) text = more;
            }
            return text;
        }

        // ---------- Gear ----------
        int GearTextLines => sheet.Items.Count == 0 ? 1 : WordLines(Words(gearNames), 412, 17.5f);

        float GearHeight(Plan p) => p.Gear > 0 ? Mathf.Max(1, (sheet.Items.Count + 1) / 2) * p.Gear : Mathf.Min(p.GearLines, GearTextLines) * 23;

        float Gear(VisualElement root, Plan p, float y)
        {
            var totals = Ignored(Ui.Box("totals"));
            foreach (var coin in Ui.Coins(sheet.Copper).Split(new[] { ", " }, StringSplitOptions.None))
            {
                int space = coin.IndexOf(' ');
                Total(totals, coin.Substring(0, space), coin.Substring(space + 1));
            }
            if (sheet.CarriedLb > 0) Total(totals, sheet.CarriedLb.ToString("0.#", CultureInfo.InvariantCulture), "lb");
            root.Add(Act(Heading("Gear", 10, y, RightWidth, totals), "Gear", CarriedText(), null, "Click for the inventory", _ => { TurnTo(inventory); return null; }));
            y += HeadingHeight;

            float height = GearHeight(p);
            if (sheet.Items.Count == 0) root.Add(Text("Nothing carried", "small__name", 10, y - 2, 300, 23));
            else if (p.Gear > 0)
                for (int i = 0; i < sheet.Items.Count; i++)
                {
                    var item = sheet.Items[i];
                    var box = Box("small", 6 + i % 2 * 211, y + i / 2 * p.Gear, 210, p.Gear);
                    box.Add(art.Icon(rules.IconOf(item.Id), IconKind(item.Id), "small__icon", true));
                    var label = Ignored(Ui.Text(gearNames[i], "small__name"));
                    string mark = item.PutAway ? "put away" : item.Worn ? "worn" : session.HandOf(item.Id) != null ? "held" : null;
                    Fit(label, LegendText.Body, item.PutAway ? 108 : mark != null ? 128 : 176, 18.5f, 15);
                    box.Add(label);
                    if (mark != null) box.Add(Ignored(Ui.Text(mark, "small__worn")));
                    root.Add(GearTip(box, item));
                }
            else
            {
                var words = Ignored(Ui.Box("words"));
                if (GearTextLines > p.GearLines)
                {
                    var area = Ui.Scroll("wing-scroll");
                    Place(area, 0, y, RightWidth + 14, height);
                    SlideUi.KeepScroll(area, gearScroll, v => gearScroll = v);
                    words.style.width = 414;
                    words.style.marginLeft = 10;
                    area.Add(words);
                    root.Add(area);
                }
                else root.Add(Place(words, 10, y, 414, height));
                for (int i = 0; i < sheet.Items.Count; i++)
                    words.Add(GearTip(Word(gearNames[i] + (i < sheet.Items.Count - 1 ? "," : ""), "words__word", 17.5f, 23), sheet.Items[i]));
            }
            return y + height;
        }

        static string GearName(ItemLine i) => i.Quantity > 1 ? Natural(i.Name) + " \u00d7" + i.Quantity : Natural(i.Name);

        /// <summary>"Crossbow, light" → "Light crossbow", so that lists with commas read well.</summary>
        static string Natural(string name)
        {
            var match = Inverted.Match(name ?? "");
            return !match.Success ? name : char.ToUpperInvariant(match.Groups[2].Value[0]) + match.Groups[2].Value.Substring(1)
                + " " + match.Groups[1].Value.ToLowerInvariant() + match.Groups[3].Value;
        }
        static readonly Regex Inverted = new Regex(@"^([^,(]+), ([^,(]+?)( \(.*\))?$", RegexOptions.Compiled);

        static void Total(VisualElement row, string number, string unit)
        {
            row.Add(Ignored(Ui.Text(number, "red", "totals__number")));
            row.Add(Ignored(Ui.Text(unit, "totals__unit")));
        }

        VisualElement GearTip(VisualElement e, ItemLine item)
        {
            string weight = item.WeightLb is double w && w > 0 ? w.ToString("0.##", CultureInfo.InvariantCulture) + " lb" : null;
            return Act(e, GearName(item), Join(", ", item.Worn ? "Worn" : item.PutAway ? "Put away" : session.HandOf(item.Id) is string hand ? char.ToUpperInvariant(hand[0]) + hand.Substring(1) : null, item.Attuned ? "attuned" : null, weight), () => rules.Describe(item.Id), GearHint, _ => session.ItemCard(item.Id), rules.IconOf(item.Id));
        }
    }
}
