using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// Characters above level 1.
static partial class Program
{
    /// <summary>Go to a level and answer what is open: the preferred options first, else the first allowed.</summary>
    static void Raise(CharacterDraft d, int level, params string[] prefer)
    {
        for (int l = d.Level + 1; l <= level; l++)
        {
            rules.SetLevel(d, l);
            Answer(d, null, prefer);
        }
        var open = rules.Validate(d);
        Check(open.Count == 0, d.ClassId + " level " + level + " is complete: " + string.Join("; ", open.Select(i => i.Message)));
    }

    static void Answer(CharacterDraft d, Random random, params string[] prefer)
    {
        if (d.SubclassId == null && rules.Subclasses(d.ClassId, d.Level).Count > 0) rules.SetSubclass(d, rules.Subclasses(d.ClassId, d.Level)[0].Id);
        for (int guard = 0; guard < 400; guard++)
        {
            // Feats are optional: only by preference or by chance.
            bool Open(ChoiceSlot s) => !s.Done && s.Options.Any(o => o.Blocked == null && (s.AllowDuplicates || !s.Selected.Contains(o.Key)));
            var slot = AllSlots(d).FirstOrDefault(s => s.Required && Open(s));
            if (slot == null) return;
            var open = slot.Options.Where(o => o.Blocked == null && (slot.AllowDuplicates || !slot.Selected.Contains(o.Key))).ToList();
            var pick = prefer.Select(p => open.Find(o => o.Key.Contains(p))).FirstOrDefault(o => o != null) ?? (random == null ? open[0] : open[random.Next(open.Count)]);
            if (!rules.Pick(d, slot.Key, pick.Key)) { Check(false, "pick refused in " + slot.Key); return; }
        }
        Check(false, "never finishes at level " + d.Level);
    }

    static AttackLine AttackOf(CharacterSession s, string name) => s.Sheet.Attacks.Find(a => a.Name == name);

    static void LevelFighter()
    {
        var d = Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "defense", "greatsword", "martial"); // Str 16, Con 15
        Raise(d, 3);
        Equal((d.SubclassId, rules.Compute(d).HitPoints), ("subclass.champion", 28), "champion; 12 + 8 + 8");
        Raise(d, 4, "ability.con");
        var s = rules.Compute(d);
        Equal((s.Abilities[2].Score, s.Abilities[2].Raised, s.HitPoints), (17, 2, 40), "Con 15 + 2: 10 + 3 + 3 x 9");
        Check(!rules.Pick(d, "class/fighter-ability-score-improvement-1", "ability.con"), "both points are spent");
        rules.Remove(d, "class/fighter-ability-score-improvement-1", "ability.con");
        rules.Pick(d, "class/fighter-ability-score-improvement-1", "ability.dex");
        s = rules.Compute(d);
        Equal((s.Abilities[1].Score, s.Abilities[2].Score), (15, 16), "one point each");
        Equal(Slot(d, "class/fighter-ability-score-improvement-1/feat").Options[0].Blocked, null, "Grappler: Str 16 is enough");
        rules.Pick(d, "class/fighter-ability-score-improvement-1/feat", "feat.grappler");
        Equal(Slot(d, "class/fighter-ability-score-improvement-1"), null, "a feat instead of the points");
        s = rules.Compute(d);
        Check(s.Features.Any(f => f.Name == "Grappler") && s.Abilities[2].Score == 15, "Grappler, Con back to 15");
        rules.Pick(d, "class/fighter-ability-score-improvement-1/feat", "feat.grappler");
        Raise(d, 5, "ability.str");
        s = rules.Compute(d);
        Equal((s.ProficiencyBonus, s.Abilities[0].Score, s.Attacks.Find(a => a.Name == "Greatsword").AttackBonus), (3, 18, 7), "level 5: +3, Str 18");

        // Hit points: rolled instead of fixed.
        int before = s.HitPoints;
        rules.SetHitPointRoll(d, 5, 10);
        Equal(rules.Compute(d).HitPoints, before + 4, "a 10 instead of 6");
        rules.SetHitPointRoll(d, 5, 11);
        Equal(rules.Compute(d).HitPoints, before, "11 on a d10 does not exist");
        rules.SetHitPointRoll(d, 9, 5);
        Check(!d.HitPointRolls.ContainsKey(9), "no roll for a level not reached");

        // Critical from 19, two action surges at 17, seven improvements at 19.
        var p = Session(d);
        Fall(19, 1, 2, 3, 4);
        Equal(p.Attack(AttackOf(p, "Greatsword")).Headline, "Critical hit", "Improved Critical");
        Raise(d, 20, "ability.str", "ability.con", "ability.dex");
        s = rules.Compute(d);
        Equal((s.Abilities[0].Score, s.Abilities[2].Score, s.Abilities[1].Score), (20, 20, 19), "Str and Con stop at 20: 2+2, 5, 5");
        Equal(s.HitPoints, 15 + 19 * 11, "level 20, Con 20");
        p = Session(d);
        Equal((p.HitDiceLeft, p.UsesLeft(s.Features.Find(f => f.Name.StartsWith("Action Surge")).RefId), s.CriticalFrom), (20, 2, 18), "20 hit dice, 2 action surges, critical from 18");
        Equal(s.Features.Count(f => f.Name.StartsWith("Extra Attack")), 1, "one line for Extra Attack");
        Equal(s.Features.Count(f => f.Name.StartsWith("Indomitable")), 1, "one line for Indomitable");
        Check(s.Features.All(f => !f.Name.Contains("Improvement") && f.Name != "Martial Archetype"), "no placeholders");
        // Uses survive a better version.
        rules.SetLevel(d, 16);
        p = Session(d);
        p.Use(p.Sheet.Features.Find(f => f.Name.StartsWith("Action Surge")));
        rules.SetLevel(d, 17);
        Answer(d, null, "ability.dex");
        p = Session(d);
        Equal(p.UsesText(p.Sheet.Features.Find(f => f.Name.StartsWith("Action Surge")).RefId), "1/2", "one of two left");

        // Down again: later choices and rolls go.
        rules.SetLevel(d, 1);
        Check(d.SubclassId == null && d.HitPointRolls.Count == 0 && d.Choices.Keys.All(k => !k.Contains("improvement")), "level 1 again");
        Equal(rules.Compute(d).HitPoints, 12, "12 hit points");
        Equal(rules.Validate(d).Count, 0, "complete");
    }

    static void LevelCasters()
    {
        // Wizard 5: Int 16 + 2 = 18.
        var d = Quick("elf", "high-elf", "wizard", null, new[] { 8, 14, 13, 15, 12, 10 }, "fire-bolt", "magic-missile", "detect-magic");
        Raise(d, 5, "ability.int", "fireball", "scorching-ray", "magic-missile", "detect-magic");
        var s = rules.Compute(d);
        Equal((s.Spellcasting.SaveDc, string.Join(" ", s.Spellcasting.Slots.Skip(1).Take(4)), s.Spellcasting.Spellbook.Count, s.Spellcasting.Spells.Count, s.Spellcasting.Cantrips.Count),
            (15, "4 3 2 0", 14, 9, 4), "DC 8 + 3 + 4, slots, 6 + 4 x 2 in the book, 4 + 5 prepared");
        Equal(s.HitPoints, 7 + 4 * 5, "6 + 1, then 4 + 1");
        var p = Session(d);
        var card = p.Cast(SpellOf(p, "magic-missile"));
        Equal((card.Subtitle, card.Actions.Count), ("Which slot?", 3), "levels 1, 2 and 3");
        Fall(1, 1, 1, 1, 1);
        card = Press(card, "Level 3 (2)");
        Equal((card.Dice.Count, p.SlotsLeft(3), p.SlotsLeft(1)), (5, 1, 4), "five darts from a level 3 slot");
        Fall(1, 1, 1, 1, 1, 1, 1, 1);
        card = p.Cast(SpellOf(p, "fireball"));
        Equal((card.Dice[0].Total, p.SlotsLeft(3)), (8, 0), "8d6");
        Fall(10, 4, 4);
        Equal(p.Cast(SpellOf(p, "fire-bolt")).Dice[0].Total, 8, "2d10 at level 5");
        Fall(12, 3, 4);
        card = p.Cast(SpellOf(p, "scorching-ray")); // only level 2 is left: no question
        Equal((card.D20.Total, card.Dice.Single().Total, card.Subtitle), (19, 7, "Attack 1 of 3. Level 2 slot used, 2 left"), "a ray: 12 + 7, 2d6");
        Fall(5, 1, 1);
        card = Press(card, "Attack 2 of 3");
        Fall(6, 1, 1);
        card = Press(card, "Attack 3 of 3");
        Equal((p.SlotsLeft(2), Has(card, "Attack 4 of 3")), (2, false), "three rays, one slot");
        p.ToggleSlot(3, false);
        p.ToggleSlot(3, false);
        p.ToggleSlot(3, true);
        card = Press(p.ShortRest(), "Arcane Recovery");
        Equal((p.SlotsLeft(3), card.Headline), (2, "1 level 3 slot back"), "half of 5, rounded up: 3 levels");

        // Wizard 20: mastery and signature spells.
        Raise(d, 20, "ability.int", "ability.con", "fireball", "magic-missile", "scorching-ray", "counterspell", "detect-magic", "shield");
        s = rules.Compute(d);
        Equal((s.Spellcasting.Spellbook.Count, s.Spellcasting.Spells.Count, s.Spellcasting.Special.Count), (44, 25, 4), "6 + 19 x 2; 20 + 5; two and two");
        p = Session(d);
        var mastered = p.Sheet.Spellcasting.Special.First(x => x.AtWill && x.Level == 1);
        Equal(mastered.Id, "spell.magic-missile", "mastered");
        Fall(1, 1, 1);
        Equal((p.Cast(mastered).Dice.Count, p.SlotsLeft(1)), (3, 4), "at will");
        var signature = p.Sheet.Spellcasting.Special.First(x => x.Id == "spell.fireball");
        Fall(1, 1, 1, 1, 1, 1, 1, 1);
        Equal((p.Cast(signature).Dice[0].Total, p.SlotsLeft(3)), (13, 3), "8 and Empowered Evocation +5, no slot");
        Equal(p.Cast(signature).Subtitle, "Which slot?", "after that with a slot");
        p.ShortRest();
        Fall(1, 1, 1, 1, 1, 1, 1, 1);
        p.Cast(signature);
        Equal(p.SlotsLeft(3), 3, "back after a short rest");

        // Tiefling fiend warlock 5: Cha 17.
        d = Quick("tiefling", null, "warlock", "fiend", new[] { 8, 14, 13, 10, 12, 15 }, "eldritch-blast", "hellish-rebuke");
        rules.SetLevel(d, 2);
        Equal(Slot(d, "class/eldritch-invocations").Choose, 2, "two invocations");
        Equal(Blocked(d, "class/eldritch-invocations", "feature.eldritch-invocation-thirsting-blade"), "Needs level 5", "level needed");
        Raise(d, 5, "agonizing-blast", "pact-of-the-blade", "ability.cha", "devils-sight", "thirsting-blade", "fireball");
        s = rules.Compute(d);
        Check(d.Choices["class/eldritch-invocations"].Contains("feature.eldritch-invocation-thirsting-blade"), "Thirsting Blade at 5 with the Pact of the Blade");
        Equal((s.Spellcasting.Slots[1], s.Spellcasting.Slots[3], s.Spellcasting.Spells.Count), (0, 2, 6), "two level 3 pact slots, six spells");
        p = Session(d);
        Fall(10, 5);
        card = p.Cast(SpellOf(p, "eldritch-blast"));
        Equal((card.Dice[0].Total, Has(card, "Attack 2 of 2")), (9, true), "5 + 4 Agonizing Blast, two beams");
        var rebuke = s.RacialSpells.Find(x => x.Id == "spell.hellish-rebuke");
        rebuke = p.Sheet.RacialSpells.Find(x => x.Id == rebuke.Id);
        Check(p.Sheet.Spellcasting.Spells.Any(x => x.Id == "spell.hellish-rebuke"), "the class may know it too");
        Fall(1, 1, 1);
        Equal((p.Cast(rebuke).Dice[0].Total, p.SlotsLeft(3)), (3, 2), "3d10 at level 2, no slot");
        Equal(p.Cast(rebuke).Headline, "Already cast", "once");
        p.ShortRest();
        Equal(p.Cast(rebuke).Headline, "Already cast", "not after a short rest");
        p.LongRest();
        Fall(1, 1, 1);
        Check(!p.Cast(rebuke).Bad, "after a long rest");
        rules.Pick(d, "class/pact-boon", "feature.pact-of-the-tome");
        Check(!d.Choices["class/eldritch-invocations"].Contains("feature.eldritch-invocation-thirsting-blade"), "another pact: its invocation goes");
        Check(Slot(d, "spells/tome") != null, "the tome's cantrips");
        Raise(d, 11, "ability.cha", "circle-of-death");
        p = Session(d);
        var arcanum = p.Sheet.Spellcasting.Special.Find(x => x.Level == 6);
        Fall(1, 1, 1, 1, 1, 1, 1, 1);
        Equal((p.Cast(arcanum).Dice[0].Total, p.SlotsLeft(5), p.Cast(arcanum).Headline), (8, 3, "Already cast"), "Mystic Arcanum: Circle of Death 8d6, once");
    }

    static void LevelOthers()
    {
        // Paladin: Str 16, Cha 15 + 1 + 2.
        var d = Quick("human", null, "paladin", null, new[] { 15, 10, 13, 8, 12, 14 }, "longsword", "martial");
        Raise(d, 2, "dueling", "fighting-style-dueling", "bless");
        var s = rules.Compute(d);
        Equal((s.Spellcasting.Slots[1], s.Spellcasting.Spells.Count), (2, 3), "two slots; Cha 2 + half of 2");
        Raise(d, 6, "ability.cha", "bless");
        s = rules.Compute(d);
        Equal((s.Abilities[0].Save, s.Abilities[5].Save), (3 + 3, 3 + 3 + 3), "Aura of Protection +3 on every save");
        var p = Session(d);
        Fall(10, 4);
        var card = p.Attack(AttackOf(p, "Longsword"));
        Fall(8, 8, 8);
        card = Press(card, "Smite, level 2");
        Equal((card.Dice.Count, card.Dice[1].Total, p.SlotsLeft(2), Has(card, "Smite, level 1")), (2, 24, 1, false), "3d8 radiant, once");
        Press(card, "Undo");
        Equal(p.SlotsLeft(2), 2, "the slot is back");
        p.Use(FeatureOf(p, "Channel Divinity: Sacred Weapon"));
        Equal(p.UsesText("feature.channel-divinity"), "0/1", "Channel Divinity used");
        Check(p.Use(FeatureOf(p, "Channel Divinity: Turn the Unholy")).Bad, "shared");
        p.ShortRest();
        Equal(p.UsesText("feature.channel-divinity"), "1/1", "back");
        Raise(d, 11, "ability.str", "bless");
        p = Session(d);
        Fall(10, 4, 5);
        Equal(p.Attack(AttackOf(p, "Longsword")).Dice[1].Total, 5, "Improved Divine Smite 1d8");

        // Rogue 11: Dex 17, expertise twice.
        d = Quick("halfling", "lightfoot-halfling", "rogue", null, new[] { 8, 15, 13, 14, 12, 10 }, "rapier", "skill-stealth", "skill-acrobatics");
        Raise(d, 11, "ability.dex", "ability.con", "skill-");
        s = rules.Compute(d);
        Equal(s.Skills.Count(x => x.Expertise), 4, "four expertises");
        Equal(s.Abilities[1].Score, 20, "Dex 17 + 2 + 1");
        p = Session(d);
        Fall(3);
        card = p.Skill(p.Sheet.Skills.Find(x => x.Name == "Stealth"));
        Equal((card.D20.Total, Says(card, "Reliable Talent")), (10 + 5 + 8, true), "a 3 counts as 10");
        Fall(10, 4);
        card = p.Attack(AttackOf(p, "Rapier"));
        Fall(1, 1, 1, 1, 1, 1);
        Equal(Press(card, "Sneak Attack").Dice[1].Total, 6, "6d6");
        Raise(d, 15, "ability.con", "ability.wis", "skill-");
        Check(rules.Compute(d).Abilities[4].SaveProficient, "Slippery Mind: Wisdom save");

        // Barbarian and monk: speed; rage without limit; Str and Con 24.
        d = Quick("half-orc", null, "barbarian", null, new[] { 15, 13, 14, 8, 12, 10 }, "greataxe");
        Raise(d, 9, "ability.str", "ability.con");
        s = rules.Compute(d);
        Equal(s.Speed, 40, "Fast Movement");
        p = Session(d);
        Fall(20, 5, 6, 1, 2);
        Equal(p.Attack(AttackOf(p, "Greataxe")).Dice[0].Total, 5 + 6 + 1 + 2 + s.Abilities[0].Modifier, "critical: Savage Attacks and Brutal Critical");
        Raise(d, 20, "ability.str", "ability.con", "ability.dex");
        s = rules.Compute(d);
        Equal((s.Abilities[0].Score, s.Abilities[2].Score), (24, 24), "Primal Champion");
        p = Session(d);
        Equal(p.UsesText("feature.rage"), "any", "no limit");
        for (int i = 0; i < 9; i++) p.Use(FeatureOf(p, "Rage"));
        Check(p.Play.Raging && p.Play.UsesSpent.Count == 0, "raging, nothing counted");

        d = Quick("human", null, "monk", null, new[] { 10, 15, 13, 8, 14, 12 });
        Raise(d, 6, "ability.dex");
        s = rules.Compute(d);
        Equal((s.Speed, s.Attacks.Last().Damage), (45, "1d6+4 bludgeoning"), "30 + 15; martial arts d6");
        Check(s.Attacks.Where(a => a.Name == "Dagger" || a.Name == "Club" || a.Name == "Handaxe").All(a => a.Dice == "1d6"), "monk weapons are at least a d6");
        p = Session(d);
        p.Use(FeatureOf(p, "Flurry of Blows"));
        Equal(p.UsesText("feature.ki"), "5/6", "one ki");
        Raise(d, 14, "ability.dex", "ability.wis");
        Check(rules.Compute(d).Abilities.All(a => a.SaveProficient), "Diamond Soul");

        // Sorcerer 5: points and slots.
        d = Quick("dragonborn", null, "sorcerer", "draconic", new[] { 10, 13, 14, 8, 12, 15 }, "ancestor-red", "fire-bolt");
        Raise(d, 6, "ability.cha", "fireball", "scorching-ray");
        s = rules.Compute(d);
        Equal(s.HitPoints, 6 + 2 + 1 + 5 * (4 + 2 + 1), "Draconic Resilience: one more each level");
        p = Session(d);
        Fall(10, 1, 1);
        Equal(p.Cast(SpellOf(p, "fire-bolt")).Dice[0].Total, 2 + 4, "2d10 and Elemental Affinity: Cha 15 + 1 + 2 = 18");
        p.ToggleSlot(2, true);
        card = p.Use(FeatureOf(p, "Font of Magic"));
        Press(card, "Level 2 slot for 3");
        Equal((p.SlotsLeft(2), p.UsesText("feature.font-of-magic")), (3, "3/6"), "three points for a level 2 slot");
        Press(p.Use(FeatureOf(p, "Font of Magic")), "2 points for a level 2 slot");
        Equal((p.SlotsLeft(2), p.UsesText("feature.font-of-magic")), (2, "5/6"), "and back");
    }

    static void LevelChoices()
    {
        // Ranger: three different enemies, three terrains.
        var d = Quick("elf", "high-elf", "ranger", null, new[] { 12, 15, 13, 8, 14, 10 });
        Equal(rules.Compute(d).Spellcasting, null, "no spells at level 1");
        Raise(d, 14, "ability.dex", "ability.wis");
        var enemies = d.Choices.Where(c => c.Key.EndsWith("/enemy")).SelectMany(c => c.Value).ToList();
        var terrains = d.Choices.Where(c => c.Key.EndsWith("/terrain")).SelectMany(c => c.Value).ToList();
        Equal((enemies.Count, enemies.Distinct().Count(), terrains.Count, terrains.Distinct().Count()), (3, 3, 3, 3), "three of each, all different");
        var s = rules.Compute(d);
        Equal(s.Features.Count(f => f.Name.StartsWith("Favored Enemy")), 1, "one line");
        Equal(s.Features.Find(f => f.Name.StartsWith("Favored Enemy")).Description.Last().Split(',').Length >= 3, true, "that names all three");

        // Lore bard 10: secrets from any class are part of the number, except the college's.
        d = Quick("half-elf", null, "bard", null, new[] { 8, 14, 13, 10, 12, 15 });
        Raise(d, 10, "ability.cha", "fireball", "skill-");
        s = rules.Compute(d);
        Equal((Slot(d, "spells/known").Choose, Slot(d, "spells/secrets").Choose, Slot(d, "spells/lore-secrets").Choose), (12, 2, 2), "14 with 2 secrets, 2 more from the college");
        Check(s.Spellcasting.Spells.Any(x => x.Id == "spell.fireball"), "fireball for a bard");
        var stealth = s.Skills.Where(x => !x.Proficient).ToList();
        Equal(stealth[0].Modifier - s.Abilities.Find(a => a.FullName == stealth[0].AbilityName).Modifier, 2, "Jack of All Trades: half of 4");
        var p = Session(d);
        var inspiration = p.Sheet.Features.Find(f => f.Name.StartsWith("Bardic Inspiration"));
        Equal(inspiration.RefId, "feature.bardic-inspiration-d10", "the d10 version only");
        p.Use(inspiration);
        Equal(p.UsesText(inspiration.RefId), "4/5", "Cha 20");
        p.ShortRest();
        Equal(p.UsesText(inspiration.RefId), "5/5", "Font of Inspiration: a short rest is enough");

        // Land druid: circle spells and one more cantrip.
        d = Quick("human", null, "druid", null, new[] { 8, 13, 14, 10, 15, 12 });
        Raise(d, 5, "circle-of-the-land-forest", "ability.wis");
        s = rules.Compute(d);
        Equal((s.Spellcasting.Cantrips.Count, s.Spellcasting.Spells.Count(x => x.Note != null)), (4, 4), "3 + 1 cantrips; four forest spells");

        // Metamagic: no option twice.
        d = Quick("human", null, "sorcerer", "draconic", new[] { 10, 13, 14, 8, 12, 15 });
        Raise(d, 17, "ability.cha", "ability.con", "ability.dex");
        Equal(rules.Compute(d).Features.Count(f => f.RefId.Contains("metamagic")), 4, "four metamagic options, no empty row");
    }

    static void LevelEverything()
    {
        var random = new Random(11);
        foreach (var cls in data.Classes)
            for (int run = 0; run < 3; run++)
            {
                var race = data.Races[random.Next(data.Races.Count)];
                var d = New(race.Id.Substring(5), rules.SubracesOf(race.Id).FirstOrDefault()?.Id.Substring(8), cls.Id.Substring(6), rules.SubclassesAtLevel1(cls.Id).FirstOrDefault()?.Id.Substring(9));
                Complete(d, random);
                int last = 0;
                for (int level = 2; level <= 20; level++)
                {
                    string who = race.Name + " " + cls.Name + " " + level;
                    rules.SetLevel(d, level);
                    if (random.Next(3) == 0) rules.SetHitPointRoll(d, level, random.Next(1, cls.HitDie + 1));
                    Answer(d, random);
                    var open = rules.Validate(d);
                    Check(open.Count == 0, who + " complete: " + string.Join("; ", open.Select(i => i.Message)));
                    Check(!rules.Prune(d), who + ": nothing to prune");
                    var s = rules.Compute(d);
                    var row = data.Level(cls.Id, level);
                    Check(s.HitPoints > last, who + ": more hit points");
                    last = s.HitPoints;
                    Check(s.Abilities.All(a => a.Score <= (level == 20 && cls.Id == "class.barbarian" ? 24 : 20)), who + ": scores");
                    Check(s.Features.Select(f => f.RefId + f.Name).Distinct().Count() == s.Features.Count, who + ": no feature twice");
                    Check(s.Features.All(f => f.Description.Count > 0), who + ": features have text: " + string.Join(", ", s.Features.Where(f => f.Description.Count == 0).Select(f => f.Name)));
                    var c = s.Spellcasting;
                    Equal(c != null, row.Spellcasting != null && Enumerable.Range(1, 9).Any(l => row.Spellcasting.Slots(l) > 0), who + ": casts");
                    if (c != null)
                    {
                        for (int l = 1; l <= 9; l++) Equal(c.Slots[l], row.Spellcasting.Slots(l), who + ": slots " + l);
                        int max = Enumerable.Range(1, 9).Last(l => c.Slots[l] > 0);
                        Check(c.Spells.Concat(c.Spellbook).All(x => x.Level <= max), who + ": spell levels");
                        Check(c.Spells.Select(x => x.Id).Distinct().Count() == c.Spells.Count, who + ": no spell twice");
                        if (row.Spellcasting.SpellsKnown is int known)
                            Equal(c.Spells.Count + c.Cantrips.Count, known + (row.Spellcasting.CantripsKnown ?? 0) + (d.SubclassId == "subclass.lore" && level >= 6 ? 2 : 0)
                                + (s.FeatureIds.Contains("feature.pact-of-the-tome") ? 3 : 0), who + ": spells known");
                    }
                    PlayAll(new CharacterSession(rules, d, sides => random.Next(1, sides + 1)), random, who, 60);
                }
                // Through a file and back down.
                for (int level = 19; level >= 1; level -= 3) { rules.SetLevel(d, level); Check(rules.Validate(d).Count == 0 || level < 20, "down"); ReadAll(d); }
            }
    }
}
