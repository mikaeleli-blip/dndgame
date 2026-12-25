using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// What the levels after the first give. The glass has the level in large and a coin for each level; the parchment its hit
    /// points, features and choices. Used for a level up (the new level) and in the builder (all levels again).
    /// </summary>
    internal sealed class LevelsSlide : LegendSlide
    {
        static readonly System.Random Dice = new System.Random();

        public override string Title => "Level " + level;
        public override string Intro => "";

        int level;
        /// <summary>The top level at the last build: a new one is shown at once.</summary>
        int top;

        // ---------- Glass ----------
        protected override void FillGlass(VisualElement glass)
        {
            int now = CharacterRules.LevelOf(Draft);
            var open = OpenLevels();
            if (top != now || level < 2 || level > now) level = open.Count > 0 ? open.Min() : now;
            top = now;
            string name = (Data.Find(Draft.ClassId) as CharacterClass)?.Name ?? "Character";
            glass.Add(Kit.Art.Picture(164, 326, 290, 578, Kit.Look.ClassArt("window")));
            glass.Add(LegendFrame.Text(name, "kicker", 50, 72, 500, 44));
            var title = LegendFrame.Text(Title, "big-title", 46, 100, 520, 120);
            title.style.fontSize = 96;
            glass.Add(title);

            const float Pitch = 50;
            for (int l = 2; l <= now; l++)
            {
                int at = l, i = l - 2;
                bool on = l == level, missing = open.Contains(l);
                var coin = Kit.Press(glass, "s:level:" + l, () =>
                {
                    if (level == at) return;
                    level = at;
                    Context.ToTop();
                    Refresh();
                }, "level-coin");
                LegendFrame.Place(coin, 46 + i % 10 * Pitch, 226 + i / 10 * Pitch, 48, 48);
                coin.EnableInClassList("level-coin--on", on);
                coin.EnableInClassList("level-coin--open", missing);
                Kit.Text(coin, l.ToString(), "level-coin__number");
                Kit.Tip(coin, "Level " + l, missing ? "Something is still to choose" : "Done", null, true);
            }
        }

        /// <summary>Levels with something required still open.</summary>
        HashSet<int> OpenLevels()
        {
            var open = new HashSet<int>(Rules.Slots(Draft, BuilderStep.Levels).Where(s => s.Required && !s.Done).Select(s => s.Level));
            int at = Rules.SubclassLevel(Draft.ClassId);
            if (Draft.SubclassId == null && at > 1 && at <= CharacterRules.LevelOf(Draft)) open.Add(at);
            return open;
        }

        // ---------- Parchment ----------
        protected override void Fill(VisualElement root)
        {
            if (!Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen))
            {
                Kit.Heading(root, "Choose a class first");
                Kit.Text(root, "The class decides what each level gives.");
                return;
            }
            var slots = Rules.Slots(Draft, BuilderStep.Levels).Where(s => s.Level == level).ToList();
            HitPoints(root, chosen);
            Gains(root);
            if (level == Rules.SubclassLevel(chosen.Id)) Subclass(root, chosen);
            // The feat is the other way to spend an improvement: it comes after the points.
            AddSlots(root, slots.Where(s => s.Kind != "feat").Concat(slots.Where(s => s.Kind == "feat")).ToList());
            if (level == top && Rules.Slots(Draft, BuilderStep.Spells).Any(s => s.Required && !s.Done)) Kit.Note(root, "New spells to choose: they are on the next page.");
            if (level != top || Context.LevelUp) return;
            var less = LegendKit.Plaque(Kit.Art, "Take level " + top + " away", "plaque plaque--danger", () =>
            {
                Rules.SetLevel(Draft, top - 1);
                Context.ToTop();
                Context.Changed();
            });
            less.name = "s:level-down";
            less.style.width = LegendKit.PlaqueWidth(less.text);
            less.style.height = 42;
            less.style.marginTop = 24;
            root.Add(Kit.Tip(less, "Back to level " + (top - 1), "What was chosen at level " + top + " is lost.", null, true));
        }

        void HitPoints(VisualElement root, CharacterClass chosen)
        {
            var sheet = Rules.Compute(Draft, true);
            int con = sheet.Abilities.Find(a => a.Id == "ability.con")?.Modifier ?? 0, fix = CharacterRules.FixedHitPoints(chosen.HitDie), at = level, roll = 0;
            bool rolled = Draft.HitPointRolls != null && Draft.HitPointRolls.TryGetValue(level, out roll);
            int die = rolled ? roll : fix;
            Kit.Heading(root, "Hit points");
            var row = Kit.Box(root, "level-points");
            Kit.Text(row, "+" + Math.Max(1, die + con), "hit-die__number");
            Kit.Text(row, (rolled ? "rolled " : "fixed ") + die + ", Constitution " + Ui.Signed(con) + "\n" + sheet.HitPoints + " in all at level " + sheet.Level, "hit-die__text");
            Kit.Tabs(row, new[] { ("fixed", "Fixed " + fix), ("roll", rolled ? "Rolled " + roll : "Roll a d" + chosen.HitDie) }, rolled ? "roll" : "fixed", key =>
            {
                Rules.SetHitPointRoll(Draft, at, key == "roll" ? Dice.Next(1, chosen.HitDie + 1) : (int?)null);
                Context.Changed();
            });
        }

        void Gains(VisualElement root)
        {
            var features = Rules.FeaturesAt(Draft, level);
            var numbers = Rules.NumbersAt(Draft, level);
            if (features.Count == 0 && numbers.Count == 0) return;
            Kit.Heading(root, "What you get");
            foreach (string line in numbers) Kit.Text(root, line, "level-gain");
            if (features.Count == 0) return;
            var rows = Kit.Columns(root, Kit.Width, 380, 2, out float each);
            foreach (var f in features) Kit.Row(rows, null, LegendArt.Has("Icons/" + f.Id) ? f.Id : Rules.FirstVersion(f.Id), f.Name, Rules.Summary(f.Id), each, false, null, null, f.Id);
        }

        void Subclass(VisualElement root, CharacterClass chosen)
        {
            var all = Rules.Subclasses(chosen.Id, level);
            string flavor = string.IsNullOrEmpty(all[0].SubclassFlavor) ? "Subclass" : all[0].SubclassFlavor;
            Kit.Heading(root, flavor, Draft.SubclassId == null ? "0 of 1 chosen" : "1 of 1 chosen", Draft.SubclassId != null);
            foreach (var s in all)
            {
                string id = s.Id;
                Kit.Row(root, "s:subclass:" + id, "feature", s.Name, Rules.Summary(id), Kit.Width, Draft.SubclassId == id, () =>
                {
                    Rules.SetSubclass(Draft, Draft.SubclassId == id ? null : id);
                    Context.Changed();
                }, null, id);
            }
        }
    }
}
