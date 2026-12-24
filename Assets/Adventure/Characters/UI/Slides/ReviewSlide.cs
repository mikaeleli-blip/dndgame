using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class ReviewSlide : SlideBase
    {
        public override string Title => "Review";
        public override string Intro => "Check your character, then finish it.";

        protected override void Fill(VisualElement root)
        {
            var issues = Rules.Validate(Draft) ?? Array.Empty<BuilderIssue>();
            var sheet = Rules.Compute(Draft) ?? new CharacterSheet();

            if (issues.Count > 0)
            {
                SlideUi.Heading(root, "Still missing", issues.Count.ToString(), "bad");
                for (int i = 0; i < issues.Count; i++)
                {
                    var issue = issues[i];
                    var row = SlideUi.Box(root, "slide-issue");
                    SlideUi.Text(row, issue.Message, "body", "slide-grow");
                    SlideUi.Button(row, "s:issue:" + i, "Go to " + SlideUi.StepName(issue.Step).ToLowerInvariant(),
                        () => Context.GoTo(issue.Step), "btn", "btn--small");
                }
            }
            else SlideUi.Text(root, "Everything is filled in.", "good", "slide-hint");
            SlideUi.Button(root, "s:finish", "Finish character", () => Context.Finish?.Invoke(), "btn", "btn--primary", "slide-start")
                .SetEnabled(issues.Count == 0);

            foreach (string warning in sheet.Warnings) SlideUi.Text(root, warning, "bad");

            SlideUi.Heading(root, "The numbers");
            Numbers(root, sheet);

            foreach (var step in Rules.Steps(Draft))
                if (step != BuilderStep.Review) Section(root, step, sheet);
        }

        // ---------- Derived numbers ----------
        void Numbers(VisualElement root, CharacterSheet sheet)
        {
            var abilities = SlideUi.Box(root, "slide-stats");
            foreach (var line in sheet.Abilities)
                Stat(abilities, line.Name, line.Score.HasValue ? SlideUi.Signed(line.Modifier) : "–",
                    line.Score.HasValue ? line.Score.Value.ToString() : "not set");
            var stats = SlideUi.Box(root, "slide-stats");
            Stat(stats, "Hit points", sheet.HitPoints > 0 ? sheet.HitPoints.ToString() : "–", sheet.HitDie > 0 ? "hit die d" + sheet.HitDie : "");
            Stat(stats, "Armor Class", sheet.ArmorClass > 0 ? sheet.ArmorClass.ToString() : "–", "");
            Stat(stats, "Initiative", SlideUi.Signed(sheet.Initiative), "");
            Stat(stats, "Speed", sheet.Speed > 0 ? sheet.Speed.ToString() : "–", "feet");
            Stat(stats, "Proficiency", SlideUi.Signed(sheet.ProficiencyBonus), "");
            Stat(stats, "Perception", sheet.PassivePerception > 0 ? sheet.PassivePerception.ToString() : "–", "passive");

            SlideUi.Fact(root, "Armor", sheet.ArmorClassNote);
            SlideUi.Fact(root, "Saving throws", Join(sheet.Abilities.Where(a => a.SaveProficient)
                .Select(a => a.FullName + " " + SlideUi.Signed(a.Save))));
            SlideUi.Fact(root, "Skills", Join(sheet.Skills.Where(s => s.Proficient || s.Expertise)
                .Select(s => s.Name + " " + SlideUi.Signed(s.Modifier) + (s.Expertise ? " (expertise)" : ""))));
            foreach (var attack in sheet.Attacks)
                SlideUi.Fact(root, attack.Name, SlideUi.Signed(attack.AttackBonus) + " to hit · " + attack.Damage +
                    (string.IsNullOrEmpty(attack.Note) ? "" : " · " + attack.Note) + (attack.Proficient ? "" : " · not proficient"));
            SlideUi.Fact(root, "Armor training", Join(sheet.ArmorProficiencies));
            SlideUi.Fact(root, "Weapon training", Join(sheet.WeaponProficiencies));
            SlideUi.Fact(root, "Tools", Join(sheet.ToolProficiencies));
            SlideUi.Fact(root, "Languages", Join(sheet.Languages));

            var casting = sheet.Spellcasting;
            if (casting != null)
            {
                SlideUi.Fact(root, "Spellcasting", casting.AbilityName + " · save DC " + casting.SaveDc + " · attack " + SlideUi.Signed(casting.AttackBonus) +
                    (casting.Slots != null && casting.Slots.Length > 1 ? " · level 1 slots: " + casting.Slots[1] : ""));
                SlideUi.Fact(root, "Cantrips", Spells(casting.Cantrips));
                SlideUi.Fact(root, "Spells", Spells(casting.Spells));
                SlideUi.Fact(root, "Spellbook", Spells(casting.Spellbook));
            }
            SlideUi.Fact(root, "Racial spells", Spells(sheet.RacialSpells));
            SlideUi.Fact(root, "Gear", Join(sheet.Items.Select(i => i.Name + (i.Quantity > 1 ? " × " + i.Quantity : "") + (i.Worn ? " (worn)" : ""))));
            if (sheet.Copper > 0) SlideUi.Fact(root, "Money", SlideUi.Coins(sheet.Copper));
        }

        static void Stat(VisualElement parent, string label, string value, string note)
        {
            var box = SlideUi.Box(parent, "slide-stat");
            SlideUi.Text(box, label, "muted", "slide-small", "slide-center");
            SlideUi.Text(box, value, "h2", "slide-center");
            SlideUi.Text(box, note, "muted", "slide-small", "slide-center");
        }

        // ---------- What was chosen ----------
        void Section(VisualElement root, BuilderStep step, CharacterSheet sheet)
        {
            var box = SlideUi.Box(root, "slide-section");
            var head = SlideUi.Heading(box, SlideUi.StepName(step));
            SlideUi.Box(head, "slide-grow");
            SlideUi.Button(head, "s:edit:" + step, "Edit", () => Context.GoTo(step), "btn", "btn--quiet", "btn--small");

            int before = box.childCount;
            var d = Draft;
            switch (step)
            {
                case BuilderStep.Race:
                    Entry(box, "Race", d.RaceId);
                    Entry(box, "Subrace", d.SubraceId);
                    break;
                case BuilderStep.Class:
                    Entry(box, "Class", d.ClassId);
                    Entry(box, "Subclass", d.SubclassId);
                    break;
                case BuilderStep.Abilities:
                    SlideUi.Fact(box, "Method", MethodName(d.AbilityMethod));
                    SlideUi.Fact(box, "Base scores", Join(sheet.Abilities.Where(a => a.Base.HasValue).Select(a => a.FullName + " " + a.Base.Value)));
                    break;
                case BuilderStep.Background:
                    Entry(box, "Background", d.BackgroundId);
                    break;
                case BuilderStep.Equipment:
                    bool gold = d.EquipmentMode == EquipmentMode.Gold;
                    SlideUi.Fact(box, "Gear from", gold ? "Starting gold" : "Class and background");
                    if (gold)
                        SlideUi.Fact(box, "Bought", Join(d.Purchases.Where(p => p.Value > 0).OrderBy(p => p.Key, StringComparer.Ordinal).Select(p =>
                        {
                            int pieces = p.Value * ((Data.Find(p.Key) as Gear)?.BundleSize ?? 1);
                            return SlideUi.Name(Data, p.Key) + (pieces > 1 ? " × " + pieces : "");
                        })));
                    break;
                case BuilderStep.Bio:
                    SlideUi.Fact(box, "Name", d.Name);
                    Entry(box, "Alignment", d.AlignmentId);
                    SlideUi.Fact(box, "Deity", d.Deity);
                    SlideUi.Fact(box, "Age", d.Age);
                    SlideUi.Fact(box, "Height", d.Height);
                    SlideUi.Fact(box, "Weight", d.Weight);
                    SlideUi.Fact(box, "Eyes", d.Eyes);
                    SlideUi.Fact(box, "Skin", d.Skin);
                    SlideUi.Fact(box, "Hair", d.Hair);
                    SlideUi.Fact(box, "Appearance", d.Appearance);
                    SlideUi.Fact(box, "Personality", d.Personality);
                    SlideUi.Fact(box, "Ideals", d.Ideals);
                    SlideUi.Fact(box, "Bonds", d.Bonds);
                    SlideUi.Fact(box, "Flaws", d.Flaws);
                    SlideUi.Fact(box, "Backstory", d.Backstory);
                    break;
            }
            foreach (var slot in Rules.Slots(d, step) ?? Array.Empty<ChoiceSlot>())
                SlideUi.Fact(box, slot.Title, Picked(slot));
            if (box.childCount == before) SlideUi.Text(box, "Nothing chosen yet.", "muted");
        }

        void Entry(VisualElement parent, string label, string id)
        {
            if (id != null) SlideUi.Fact(parent, label, SlideUi.Name(Data, id));
        }

        string Picked(ChoiceSlot slot) => Join(slot.Selected.GroupBy(k => k).Select(g =>
            (slot.Options.FirstOrDefault(o => o.Key == g.Key)?.Label ?? SlideUi.Name(Data, g.Key)) + (g.Count() > 1 ? " × " + g.Count() : "")));

        static string MethodName(AbilityMethod method)
        {
            switch (method)
            {
                case AbilityMethod.PointBuy: return "Point buy";
                case AbilityMethod.Roll: return "Roll";
                case AbilityMethod.Custom: return "Custom";
                default: return "Standard array";
            }
        }

        static string Spells(List<SpellLine> spells) => spells == null ? "" : Join(spells.Select(s => s.Name));
        static string Join(IEnumerable<string> parts) => string.Join(", ", parts);
    }
}
