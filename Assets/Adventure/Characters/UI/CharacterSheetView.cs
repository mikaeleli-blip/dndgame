using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>A finished character, to read: four columns that each scroll on their own.</summary>
    public sealed class CharacterSheetView : VisualElement
    {
        public Action Edit, Back;

        readonly CharacterRules rules;
        readonly CharacterDraft draft;
        readonly CharacterSheet sheet;

        public CharacterSheetView(CharacterRules rules, CharacterDraft draft)
        {
            this.rules = rules;
            this.draft = draft;
            sheet = rules.Compute(draft);
            AddToClassList("page");

            var header = Ui.Box("header");
            header.Add(Ui.Button("Characters", () => Back?.Invoke(), "btn--quiet"));
            header.Add(Ui.Text(string.IsNullOrWhiteSpace(sheet.Name) ? "Unnamed" : sheet.Name, "h1", "header__title"));
            header.Add(Ui.Text(Line(), "body", "header__line"));
            if (!draft.Complete) header.Add(Ui.Tag("Draft"));
            header.Add(Ui.Box("spacer"));
            header.Add(Ui.Button("Edit", () => Edit?.Invoke(), "btn--primary"));
            Add(header);

            var body = Ui.Box("sheet");
            body.Add(Column("sheet__column--abilities", AbilityBoxes, Skills));
            body.Add(Column("sheet__column--combat", Combat, Warnings, Attacks, Spellcasting));
            body.Add(Column("sheet__column--features", Features, Proficiencies));
            body.Add(Column("sheet__column--gear", Equipment, Personality, Bio));
            Add(body);
        }

        string Line()
        {
            string type = string.IsNullOrEmpty(sheet.Subclass) ? sheet.Class : sheet.Class + " (" + sheet.Subclass + ")";
            return Join(", ", Join(" ", sheet.Race, type), "level " + sheet.Level, sheet.Background, sheet.Alignment);
        }

        static string Join(string separator, params string[] parts) =>
            string.Join(separator, parts.Where(p => !string.IsNullOrWhiteSpace(p)));

        // One part that fails must not take the rest of the sheet with it.
        static VisualElement Column(string name, params Action<VisualElement>[] parts)
        {
            var scroll = Ui.Scroll("sheet__column", name);
            foreach (var part in parts)
            {
                var section = Ui.Box("section");
                if (!Ui.Try(() => part(section), out var error)) section.Add(Ui.Text(error, "body", "bad"));
                if (section.childCount > 0) scroll.Add(section);
            }
            return scroll;
        }

        // ---------- Abilities and skills ----------
        void AbilityBoxes(VisualElement root)
        {
            var row = Ui.Box("abilities");
            foreach (var a in sheet.Abilities)
            {
                var box = Ui.Box("ability");
                box.Add(Ui.Text(a.FullName ?? a.Name, "ability__name"));
                box.Add(Ui.Text(a.Score.HasValue ? Ui.Signed(a.Modifier) : "\u2014", "ability__modifier"));
                box.Add(Ui.Text(a.Score?.ToString() ?? "\u2014", "ability__score"));
                row.Add(box);
            }
            root.Add(row);
            root.Add(Ui.H2("Saving throws"));
            foreach (var a in sheet.Abilities) root.Add(Line(a.FullName ?? a.Name, null, Ui.Signed(a.Save), a.SaveProficient, false));
        }

        void Skills(VisualElement root)
        {
            root.Add(Ui.H2("Skills"));
            foreach (var s in sheet.Skills) root.Add(Line(s.Name, s.AbilityName, Ui.Signed(s.Modifier), s.Proficient, s.Expertise));
            root.Add(Ui.Muted("Filled dot: proficient. Ringed dot: expertise."));
        }

        static VisualElement Line(string name, string note, string value, bool proficient, bool expertise)
        {
            var line = Ui.Box("line");
            var dot = Ui.Box("dot");
            dot.EnableInClassList("dot--on", proficient || expertise);
            dot.EnableInClassList("dot--expert", expertise);
            line.Add(dot);
            var label = Ui.Text(name, "line__name");
            label.EnableInClassList("line__name--on", proficient || expertise);
            line.Add(label);
            if (!string.IsNullOrEmpty(note)) line.Add(Ui.Text(note, "muted", "line__note"));
            line.Add(Ui.Text(value, "line__value"));
            return line;
        }

        // ---------- Combat ----------
        void Combat(VisualElement root)
        {
            var row = Ui.Box("stats");
            row.Add(Stat("Hit points", sheet.HitPoints.ToString()));
            row.Add(Stat("Armor Class", sheet.ArmorClass.ToString()));
            row.Add(Stat("Initiative", Ui.Signed(sheet.Initiative)));
            row.Add(Stat("Speed", sheet.Speed + " ft"));
            row.Add(Stat("Hit die", sheet.HitDie > 0 ? sheet.Level + "d" + sheet.HitDie : "\u2014"));
            row.Add(Stat("Proficiency", Ui.Signed(sheet.ProficiencyBonus)));
            row.Add(Stat("Passive Perception", sheet.PassivePerception.ToString()));
            row.Add(Stat("Size", string.IsNullOrEmpty(sheet.Size) ? "\u2014" : sheet.Size));
            root.Add(row);
            if (!string.IsNullOrEmpty(sheet.ArmorClassNote)) root.Add(Ui.Muted("Armor Class: " + sheet.ArmorClassNote));
        }

        static VisualElement Stat(string name, string value)
        {
            var box = Ui.Box("stat");
            box.Add(Ui.Text(value, "stat__value"));
            box.Add(Ui.Text(name, "stat__name"));
            return box;
        }

        void Warnings(VisualElement root)
        {
            if (sheet.Warnings.Count == 0) return;
            root.AddToClassList("warnings");
            foreach (var w in sheet.Warnings) root.Add(Ui.Text(w, "body", "bad"));
        }

        void Attacks(VisualElement root)
        {
            root.Add(Ui.H2("Attacks"));
            if (sheet.Attacks.Count == 0) root.Add(Ui.Muted("No weapons."));
            foreach (var a in sheet.Attacks)
            {
                var card = Ui.Box("attack");
                var top = Ui.Box("line");
                top.Add(Ui.Text(a.Name, "line__name", "line__name--on"));
                top.Add(Ui.Text(Ui.Signed(a.AttackBonus) + " to hit", "attack__hit"));
                top.Add(Ui.Text(a.Damage, "attack__damage"));
                card.Add(top);
                string note = Join(", ", a.Note, a.Proficient ? null : "not proficient");
                if (note.Length > 0) card.Add(Ui.Muted(note));
                root.Add(card);
            }
        }

        void Spellcasting(VisualElement root)
        {
            var s = sheet.Spellcasting;
            if (s == null && sheet.RacialSpells.Count == 0) return;
            root.Add(Ui.H2("Spellcasting"));
            if (s != null)
            {
                var row = Ui.Box("stats");
                row.Add(Stat("Ability", string.IsNullOrEmpty(s.AbilityName) ? "\u2014" : s.AbilityName.Substring(0, Math.Min(3, s.AbilityName.Length)).ToUpperInvariant()));
                row.Add(Stat("Save DC", s.SaveDc.ToString()));
                row.Add(Stat("Spell attack", Ui.Signed(s.AttackBonus)));
                for (int level = 1; level < s.Slots.Length; level++)
                    if (s.Slots[level] > 0) row.Add(Stat((s.PactMagic ? "Pact slots, level " : "Slots, level ") + level, s.Slots[level].ToString()));
                root.Add(row);
                Spells(root, "Cantrips", s.Cantrips);
                Spells(root, s.Spellbook.Count > 0 ? "Prepared spells" : "Spells", s.Spells);
                Spells(root, "Spellbook", s.Spellbook);
            }
            Spells(root, "Racial spells", sheet.RacialSpells);
        }

        void Spells(VisualElement root, string title, List<SpellLine> spells)
        {
            if (spells.Count == 0) return;
            root.Add(Ui.Text(title, "subhead"));
            foreach (var spell in spells)
                root.Add(Ui.Expander(spell.Name, spell.Note, () => rules.Describe(spell.Id)));
        }

        // ---------- Features ----------
        void Features(VisualElement root)
        {
            root.Add(Ui.H2("Features and traits"));
            if (sheet.Features.Count == 0) root.Add(Ui.Muted("None yet."));
            foreach (var f in sheet.Features) root.Add(Ui.Expander(f.Name, f.Source, () => f.Description));
        }

        void Proficiencies(VisualElement root)
        {
            root.Add(Ui.H2("Proficiencies and languages"));
            Field(root, "Armor", List(sheet.ArmorProficiencies));
            Field(root, "Weapons", List(sheet.WeaponProficiencies));
            Field(root, "Tools", List(sheet.ToolProficiencies));
            Field(root, "Languages", List(sheet.Languages));
        }

        static string List(List<string> names) => names.Count == 0 ? "None" : string.Join(", ", names);

        static void Field(VisualElement root, string name, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            root.Add(Ui.Text(name, "subhead"));
            root.Add(Ui.Body(value));
        }

        // ---------- Gear and bio ----------
        void Equipment(VisualElement root)
        {
            root.Add(Ui.H2("Equipment"));
            foreach (var item in sheet.Items)
            {
                var line = Ui.Box("line");
                line.Add(Ui.Text(item.Quantity > 1 ? item.Name + " \u00d7 " + item.Quantity : item.Name, "line__name"));
                if (item.Worn) line.Add(Ui.Tag("Worn"));
                if (item.WeightLb.HasValue) line.Add(Ui.Text(item.WeightLb.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " lb", "muted", "line__note"));
                root.Add(line);
            }
            if (sheet.Items.Count == 0) root.Add(Ui.Muted("Nothing carried."));
            Field(root, "Money", Ui.Coins(sheet.Copper));
            double weight = sheet.Items.Sum(i => i.WeightLb ?? 0);
            if (weight > 0) Field(root, "Known weight", weight.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " lb");
        }

        void Personality(VisualElement root)
        {
            Field(root, "Personality", sheet.Personality);
            Field(root, "Ideals", sheet.Ideals);
            Field(root, "Bonds", sheet.Bonds);
            Field(root, "Flaws", sheet.Flaws);
            if (root.childCount > 0) root.Insert(0, Ui.H2("Personality"));
        }

        void Bio(VisualElement root)
        {
            Field(root, "Deity", draft.Deity);
            Field(root, "Age", draft.Age);
            Field(root, "Height", draft.Height);
            Field(root, "Weight", draft.Weight);
            Field(root, "Eyes", draft.Eyes);
            Field(root, "Skin", draft.Skin);
            Field(root, "Hair", draft.Hair);
            Field(root, "Appearance", draft.Appearance);
            Field(root, "Backstory", draft.Backstory);
            if (root.childCount > 0) root.Insert(0, Ui.H2("Bio"));
        }
    }
}
