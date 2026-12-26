using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// Playing from the sheet (CharacterSession), with dice that fall as told.
static partial class Program
{
    static readonly Queue<int> Next = new Queue<int>();
    static int saves;

    static CharacterSession Session(CharacterDraft d)
    {
        Next.Clear();
        saves = 0;
        return new CharacterSession(rules, d, sides => Next.Count > 0 ? Next.Dequeue() : throw new Exception("unexpected d" + sides)) { Changed = () => saves++ };
    }
    static void Fall(params int[] faces)
    {
        Equal(Next.Count, 0, "all dice used");
        foreach (int f in faces) Next.Enqueue(f);
    }
    static RollCard Press(RollCard card, string label, int amount = 0)
    {
        var action = card.Actions.Find(a => a.Label == label);
        Check(action != null, "button \"" + label + "\" on " + card.Title + " (has: " + string.Join(", ", card.Actions.Select(a => a.Label)) + ")");
        return action?.Run(amount);
    }
    static bool Has(RollCard card, string label) => card.Actions.Any(a => a.Label == label);
    static bool Says(RollCard card, string text) => card.Notes.Any(n => n.Contains(text));

    static CharacterDraft Quick(string race, string subrace, string cls, string subclass, int[] scores, params string[] prefer)
    {
        var d = New(race, subrace, cls, subclass);
        Scores(d, scores);
        for (int guard = 0; guard < 300; guard++)
        {
            var slot = AllSlots(d).FirstOrDefault(s => !s.Done && s.Options.Any(o => o.Blocked == null && (s.AllowDuplicates || !s.Selected.Contains(o.Key))));
            if (slot == null) break;
            var open = slot.Options.Where(o => o.Blocked == null && (slot.AllowDuplicates || !slot.Selected.Contains(o.Key))).ToList();
            rules.Pick(d, slot.Key, (prefer.Select(p => open.Find(o => o.Key.Contains(p))).FirstOrDefault(o => o != null) ?? open[0]).Key);
        }
        d.Complete = true;
        return d;
    }
    static SpellLine SpellOf(CharacterSession s, string id) =>
        s.Sheet.Spellcasting.Cantrips.Concat(s.Sheet.Spellcasting.Spells).Concat(s.Sheet.Spellcasting.Spellbook).Concat(s.Sheet.RacialSpells).First(x => x.Id == "spell." + id);
    static FeatureLine FeatureOf(CharacterSession s, string name) => s.Sheet.Features.First(f => f.Name == name);

    static void DiceTexts()
    {
        var t = DiceText.Parse("1d8 + MOD", -1);
        Equal(t.Flat, -1, "MOD");
        Equal(t.Dice.Single(), (1, 8), "1d8");
        Equal(DiceText.Parse("20").Flat, 20, "flat");
        Equal(DiceText.Parse("1d6\u22121").Flat, -1, "minus sign");
        Equal(DiceText.Parse("d12").Dice.Single(), (1, 12), "d12");
        t = DiceText.Parse("10d6 + 40");
        Equal((t.Dice.Single(), t.Flat), ((10, 6), 40), "10d6 + 40");
        foreach (var s in data.Spells)
            foreach (var text in s.Damage.SelectMany(x => (x.AtSlotLevel ?? x.AtCharacterLevel ?? new Dictionary<int, string>()).Values)
                .Concat(new[] { s.Healing, s.TemporaryHitPoints }.Where(h => h != null).SelectMany(h => h.AtSlotLevel.Values)))
                DiceText.Parse(text); // throws when unreadable
        foreach (var g in data.Gear) foreach (var x in new[] { g.Damage, g.TwoHandedDamage }) if (x != null) DiceText.Parse(x.Dice);
        foreach (var id in CharacterSession.KnownFeatures) Check(data.Find(id) != null, id + " exists");
        foreach (var id in CharacterSession.SpellsWithOwnDice) Check(data.Find(id) is Spell x && x.Damage.Count == 0, id + " exists and has no dice of its own");
    }

    static void PlayHitPoints()
    {
        var d = Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "defense"); // Con 14: 12 hit points
        var s = Session(d);
        Equal((s.HitPoints, s.MaxHitPoints), (12, 12), "full");
        s.Damage(5);
        Equal(s.HitPoints, 7, "damage");
        Equal(saves, 1, "saved");
        s.Temporary(4);
        s.Temporary(3);
        Equal(s.Play.TemporaryHitPoints, 4, "the higher one stays");
        s.Damage(6);
        Equal((s.HitPoints, s.Play.TemporaryHitPoints), (5, 0), "temporary first");
        Equal(s.Heal(50).Title, "7 hit points regained", "not above the maximum");
        Press(s.HitPointCard(), "Half damage", 5);
        Equal(s.HitPoints, 10, "half, rounded down");
        Press(s.Damage(3), "Undo");
        Equal(s.HitPoints, 10, "undo");

        // Down.
        var card = s.Damage(21); // 11 over, less than 12
        Equal((s.HitPoints, s.Play.Dead), (0, false), "down, not dead");
        Fall(12); s.DeathSave();
        Fall(9); s.DeathSave();
        Equal((s.Play.DeathSuccesses, s.Play.DeathFailures), (1, 1), "death saves");
        card = s.Damage(1);
        Equal(s.Play.DeathFailures, 2, "damage while down");
        Press(card, "It was a critical hit");
        Check(s.Play.Dead, "third failure");
        Equal(s.HitPoints, 0, "dead at 0");
        s.Heal(5);
        Equal(s.HitPoints, 0, "healing does not wake the dead");
        Press(s.HitPointCard(), "Bring back with 1 hit point");
        Equal((s.HitPoints, s.Play.Dead, s.Play.DeathFailures), (1, false, 0), "brought back");
        s.Damage(1);
        Fall(1); s.DeathSave();
        Equal(s.Play.DeathFailures, 2, "a 1 counts twice");
        Fall(20); s.DeathSave();
        Equal((s.HitPoints, s.Play.DeathFailures), (1, 0), "a 20 wakes");
        s.Damage(1);
        Fall(10, 15, 19); s.DeathSave(); s.DeathSave(); s.DeathSave();
        Check(s.Play.Stable && s.Down, "stable");
        s.DeathSave(); // no roll
        s.Damage(2);
        Check(!s.Play.Stable && s.Play.DeathFailures == 1, "not stable any more");
        s.Heal(3);
        Equal((s.HitPoints, s.Play.DeathFailures), (3, 0), "healed");
        s.Damage(14);
        Check(!s.Play.Dead, "11 over");
        s.Heal(3);
        s.Damage(15);
        Check(s.Play.Dead, "12 over: killed outright");
        Equal(s.LongRest().Headline, "Needs healing before a rest", "the dead do not rest");

        // Rests.
        Press(s.HitPointCard(), "Bring back with 1 hit point");
        card = s.ShortRest();
        Fall(6);
        Press(card, "Spend a hit die");
        Equal((s.HitPoints, s.HitDiceLeft), (9, 0), "d10 6 + Con 2");
        Check(!Has(s.ShortRest(), "Spend a hit die"), "no hit dice left");
        s.LongRest();
        Equal((s.HitPoints, s.HitDiceLeft), (12, 1), "long rest");

        // Out of range after an edit, and survives saving.
        s.Damage(12);
        d.Play.UsesSpent["feature.gone"] = 3; d.Play.SlotsSpent[1] = 9; d.Play.HitPointsLost = 99; d.Play.Concentration = "spell.gone";
        s = Session(d);
        Equal((s.HitPoints, d.Play.UsesSpent.Count, d.Play.SlotsSpent[1], d.Play.Concentration), (0, 0, 0, null), "cleaned");
        d.Play = null;
        Equal(Session(d).HitPoints, 12, "no play state yet");
        string folder = Path.Combine(Path.GetTempPath(), "play-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new CharacterStore(folder);
            d.Play.HitPointsLost = 3; d.Play.SlotsSpent[2] = 1; d.Play.UsesSpent["feature.second-wind"] = 1; d.Play.Raging = true;
            store.Save(d);
            var back = store.List().Single();
            Equal((back.Play.HitPointsLost, back.Play.SlotsSpent[2], back.Play.UsesSpent["feature.second-wind"], back.Play.Raging), (3, 1, 1, true), "saved");
            Equal(store.Duplicate(d).Play.HitPointsLost, 0, "a copy starts rested");
            string path = Directory.GetFiles(folder).Single(), json = File.ReadAllText(path);
            File.WriteAllText(path, json.Remove(json.IndexOf("\"Play\"", StringComparison.Ordinal)).TrimEnd().TrimEnd(',') + "}");
            Equal(store.List().Single().Play.HitPointsLost, 0, "files from before still open");
        }
        finally { Directory.Delete(folder, true); }
    }

    static void PlayRolls()
    {
        var d = Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "chain-mail", "dueling", "longsword", "shield"); // Str 16, Dex 14
        var s = Session(d);
        Fall(11);
        var card = s.Check(s.Sheet.Abilities[0]);
        Equal(card.D20.Total, 14, "Str check");
        Fall(4);
        card = Press(card, "Advantage");
        Equal((card.D20.Total, card.D20.Second), (14, 4), "advantage keeps the higher");
        card = Press(card, "Disadvantage");
        Equal((card.D20.Total, card.D20.TwoDice), (14, false), "they cancel: the first die, no new one");
        Check(!Has(card, "Advantage") && !Has(card, "Disadvantage"), "nothing left to add");
        Fall(18, 5);
        card = s.Skill(s.Sheet.Skills.Find(x => x.Name == "Stealth"));
        Equal((card.D20.Total, Says(card, "Chain Mail")), (7, true), "chain mail: disadvantage on Stealth");
        Fall(7, 15);
        Equal(s.Save(s.Sheet.Abilities[2], true).D20.Total, 19, "Con save 15 + 4, with Shift");
        Fall(10);
        Equal(s.Initiative().D20.Total, 12, "initiative");
        Equal(saves, 0, "rolls change nothing");

        var sword = s.Sheet.Attacks.Find(a => a.Name == "Longsword");
        Fall(12, 5);
        card = s.Attack(sword);
        Equal((card.D20.Total, card.Dice[0].Total, card.Dice[0].Name), (17, 10, "slashing damage"), "longsword +5, 1d8+3, dueling 2");
        Check(Says(card, "Dueling") && !Has(card, "In two hands"), "the shield takes the other hand");
        s.Wear("gear.shield", false);
        sword = s.Sheet.Attacks.Find(a => a.Name == "Longsword");
        Fall(12, 5);
        card = s.Attack(sword);
        Fall(9);
        card = Press(card, "In two hands");
        Equal((card.Dice[0].Total, Says(card, "Dueling")), (12, false), "1d10+3, no dueling");
        Fall(20, 5, 7);
        card = s.Attack(sword);
        Equal((card.Headline, card.Dice[0].Total), ("Critical hit", 17), "5 + 7 + 3 + 2");
        Fall(3);
        card = Press(card, "Disadvantage");
        Equal((card.Headline, card.Dice[0].Total), (null, 10), "no longer critical");
        Fall(1, 4);
        Check(s.Attack(sword).Bad, "a 1 misses");
        Fall(15);
        card = s.Attack(s.Sheet.Attacks.Find(a => a.Name == "Unarmed strike"));
        Equal(card.Dice[0].Total, 4, "unarmed 1 + 3");

        // Great weapon fighting.
        s = Session(Quick("human", null, "paladin", null, new[] { 15, 13, 14, 8, 12, 10 }));
        s = Session(Quick("half-orc", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "great-weapon", "greatsword", "martial"));
        var great = s.Sheet.Attacks.Find(a => a.Name == "Greatsword");
        Fall(10, 1, 6, 4);
        card = s.Attack(great);
        Equal(card.Dice[0].Total, 13, "the 1 becomes 4: 4 + 6 + 3");
        // Critical, half-orc: 2d6, 2d6 more, one more for Savage Attacks; then 1s and 2s again.
        Fall(20, 6, 6, 5, 5, 3);
        Equal(s.Attack(great).Dice[0].Total, 28, "critical with Savage Attacks");

        // Rogue and halfling luck.
        s = Session(Quick("halfling", "lightfoot-halfling", "rogue", null, new[] { 8, 15, 13, 14, 12, 10 }, "rapier"));
        Fall(1, 14, 6);
        card = s.Attack(s.Sheet.Attacks.Find(a => a.Name == "Rapier"));
        Equal((card.D20.Kept, Says(card, "Lucky")), (14, true), "Lucky");
        Fall(4);
        card = Press(card, "Sneak Attack");
        Equal((card.Dice.Count, card.Dice[1].Total, Has(card, "Sneak Attack")), (2, 4, false), "sneak attack once");
        Fall(1);
        card = Press(card, "Advantage");
        Equal((card.D20.Kept, card.Dice.Count), (14, 2), "Lucky only once; the damage stays");

        // A 20 with advantage afterwards: all dice double.
        Fall(10, 5, 3);
        card = Press(s.Attack(s.Sheet.Attacks.Find(a => a.Name == "Rapier")), "Sneak Attack");
        Fall(20, 2, 6);
        card = Press(card, "Advantage");
        Equal((card.Dice[0].Total, card.Dice[1].Total), (10, 9), "5 + 2 + 3, 3 + 6");

        s = Session(Quick("dwarf", "hill-dwarf", "cleric", "life", new[] { 14, 8, 13, 10, 15, 12 }));
        Fall(10);
        Check(Says(s.Save(s.Sheet.Abilities[2]), "Dwarven Resilience: advantage against poison"), "a hint for poison");
        Equal(Next.Count, 0, "all dice used");
    }

    static void PlaySpells()
    {
        var d = Quick("elf", "high-elf", "wizard", null, new[] { 8, 14, 13, 15, 12, 10 }, "fire-bolt", "acid-splash", "magic-missile", "detect-magic", "burning-hands", "sleep", "expeditious", "spell.fog", "false-life"); // Int 16
        var s = Session(d);
        Fall(12, 7);
        var card = s.Cast(SpellOf(s, "fire-bolt"));
        Equal((card.D20.Total, card.Dice[0].Total, card.Dice[0].Name), (17, 7, "fire damage"), "fire bolt +5");
        Equal(saves, 0, "a cantrip costs nothing");
        Fall(20, 7, 9);
        Equal(s.Cast(SpellOf(s, "fire-bolt")).Dice[0].Total, 16, "critical spell");
        Fall(5);
        card = s.Cast(SpellOf(s, "acid-splash"));
        Check(card.D20 == null && Says(card, "Dexterity save, DC 13: no effect"), "acid splash");
        Equal(s.SlotsLeft(1), 2, "two slots");
        Fall(1, 2, 3);
        card = s.Cast(SpellOf(s, "magic-missile"));
        Equal(string.Join(" ", card.Dice.Select(x => x.Total)), "2 3 4", "three darts");
        Equal(s.SlotsLeft(1), 1, "slot used");
        Press(card, "Undo");
        Equal(s.SlotsLeft(1), 2, "undo");
        Fall(3, 3, 3);
        s.Cast(SpellOf(s, "magic-missile"));
        Fall(1, 1, 1, 1, 1);
        card = s.Cast(SpellOf(s, "sleep"));
        Equal((card.Dice[0].Total, s.SlotsLeft(1)), (5, 0), "sleep 5d8");
        card = s.Cast(SpellOf(s, "magic-missile"));
        Check(card.Bad && card.Headline == "No spell slot left", "no slots");
        card = Press(s.Cast(SpellOf(s, "detect-magic")), "Cast as a ritual");
        Equal((s.SlotsLeft(1), s.Play.Concentration), (0, "spell.detect-magic"), "ritual, concentrating");
        s.ToggleSlot(1, false);
        Equal(s.SlotsLeft(1), 1, "a slot back by hand");
        card = Press(s.Cast(SpellOf(s, "detect-magic")), "As a ritual instead");
        Equal(s.SlotsLeft(1), 1, "the slot is kept");
        card = s.Damage(2);
        Fall(9);
        card = Press(card, "Roll concentration");
        Equal((card.D20.Total, card.Headline), (10, "You keep Detect Magic"), "Con +1 against DC 10");
        Fall(3);
        card = Press(s.Damage(1), "Roll concentration");
        Press(card, "End the spell");
        Equal(s.Play.Concentration, null, "lost");
        s.ToggleSlot(1, true);
        s.ToggleSlot(1, true);
        Equal(s.SlotsLeft(1), 0, "not below 0");
        card = Press(s.ShortRest(), "Arcane Recovery");
        Equal((s.SlotsLeft(1), s.UsesLeft("feature.arcane-recovery")), (1, 0), "one level 1 slot");
        s.LongRest();
        Equal((s.SlotsLeft(1), s.UsesLeft("feature.arcane-recovery")), (2, 1), "long rest");

        // Life cleric: Wis 16.
        s = Session(Quick("dwarf", "hill-dwarf", "cleric", "life", new[] { 14, 8, 13, 10, 15, 12 }));
        s.Damage(9);
        Fall(4);
        card = s.Cast(SpellOf(s, "cure-wounds"));
        Equal(card.Dice[0].Total, 10, "4 + 3, and 3 for Disciple of Life");
        int before = s.HitPoints;
        Press(card, "Heal yourself");
        Equal(s.HitPoints, Math.Min(s.MaxHitPoints, before + 10), "healed");
        Fall(4);
        s.Cast(SpellOf(s, "bless"));
        Equal((s.Play.Concentration, s.SlotsLeft(1)), ("spell.bless", 0), "bless");

        // Warlock: a pact slot after a short rest.
        s = Session(Quick("tiefling", null, "warlock", "fiend", new[] { 8, 14, 13, 10, 12, 15 }, "eldritch-blast", "hellish-rebuke"));
        Fall(5, 6);
        card = s.Cast(SpellOf(s, "hellish-rebuke"));
        Check(card.Dice[0].Total == 11 && Says(card, "half damage"), "hellish rebuke 2d10");
        Equal(s.SlotsLeft(1), 0, "pact slot used");
        s.ShortRest();
        Equal(s.SlotsLeft(1), 1, "pact slot back");
        s.Use(FeatureOf(s, "Dark One's Blessing"));
        Equal(s.Play.TemporaryHitPoints, 4, "Cha 3 + 1");
        Equal(Next.Count, 0, "all dice used");
    }

    static void PlayFeatures()
    {
        var s = Session(Quick("half-orc", null, "barbarian", null, new[] { 15, 13, 14, 8, 12, 10 }, "greataxe", "handaxe")); // Str 17, Con 15
        Equal(s.Uses("feature.rage"), 2, "two rages");
        s.Use(FeatureOf(s, "Rage"));
        Check(s.Play.Raging && s.UsesLeft("feature.rage") == 1, "raging");
        Fall(8, 12, 7);
        var card = s.Check(s.Sheet.Abilities[0]);
        Equal(card.D20.Total, 15, "advantage on Strength");
        Equal(Next.Dequeue(), 7, "two dice used");
        Fall(10, 6);
        Equal(s.Attack(s.Sheet.Attacks.Find(a => a.Name == "Greataxe")).Dice[0].Total, 11, "6 + 3 + rage 2");
        card = s.Damage(s.HitPoints + 1);
        Check(s.Down && !s.Play.Raging, "the rage ends");
        Press(card, "Relentless Endurance");
        Equal((s.HitPoints, s.UsesLeft("trait.relentless-endurance")), (1, 0), "still standing");
        Check(!Has(s.Damage(1), "Relentless Endurance"), "once");
        s.Heal(5);
        s.ShortRest();
        Equal(s.UsesLeft("feature.rage"), 1, "rage needs a long rest");
        s.Use(FeatureOf(s, "Rage"));
        s.Use(FeatureOf(s, "Rage"));
        Check(!s.Play.Raging && s.UsesLeft("feature.rage") == 0, "a second click ends it");
        Equal(s.Use(FeatureOf(s, "Rage")).Headline, "Nothing left", "none left");

        s = Session(Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "defense"));
        s.Damage(9);
        Fall(5);
        s.Use(FeatureOf(s, "Second Wind"));
        Equal(s.HitPoints, 9, "3 + 5 + 1");
        Check(s.Use(FeatureOf(s, "Second Wind")).Bad, "used");
        s.ShortRest();
        Equal(s.UsesLeft("feature.second-wind"), 1, "back after a short rest");

        s = Session(Quick("human", null, "paladin", null, new[] { 15, 10, 13, 8, 12, 14 })); // Cha 15
        Equal((s.Uses("feature.lay-on-hands"), s.Uses("feature.divine-sense")), (5, 3), "5 points; 1 + Cha 2");
        s.Damage(4);
        Press(s.Use(FeatureOf(s, "Lay on Hands")), "Heal yourself", 3);
        Equal((s.Play.HitPointsLost, s.UsesLeft("feature.lay-on-hands")), (1, 2), "3 points");
        Press(s.Use(FeatureOf(s, "Lay on Hands")), "Heal yourself", 9);
        Equal((s.Play.HitPointsLost, s.UsesLeft("feature.lay-on-hands")), (0, 1), "no more than needed");
        card = s.Use(FeatureOf(s, "Lay on Hands"));
        Check(!Has(card, "Cure, 5 points"), "too few to cure");
        Press(card, "Heal another", 9);
        Equal(s.UsesLeft("feature.lay-on-hands"), 0, "empty");

        s = Session(Quick("dragonborn", null, "sorcerer", "draconic", new[] { 10, 13, 14, 8, 12, 15 }));
        Fall(3, 4);
        card = s.Use(FeatureOf(s, "Breath Weapon"));
        Check(card.Dice[0].Total == 7 && Says(card, "DC 12"), "breath weapon 2d6, 8 + 2 + 2");
        Equal(s.UsesLeft("trait.breath-weapon"), 0, "used");
        s.ShortRest();
        Equal(s.UsesLeft("trait.breath-weapon"), 1, "back");

        s = Session(Quick("half-elf", null, "bard", null, new[] { 8, 14, 13, 10, 12, 15 })); // Cha 17
        Equal(s.Uses("feature.bardic-inspiration-d6"), 3, "Cha 3");
        card = s.Use(s.Sheet.Features.Find(f => f.RefId == "feature.bardic-inspiration-d6"));
        Fall(6);
        Equal(Press(card, "Roll the d6").Dice[0].Total, 6, "d6");
        Equal(Next.Count, 0, "all dice used");
    }

    /// <summary>Every class and race: press everything, and every button that comes, with real dice.</summary>
    static void PlayEverything()
    {
        var random = new Random(5);
        foreach (var race in data.Races)
            foreach (var cls in data.Classes)
            {
                var sub = rules.SubracesOf(race.Id).FirstOrDefault();
                var d = New(race.Id.Substring(5), sub?.Id.Substring(8), cls.Id.Substring(6), rules.SubclassesAtLevel1(cls.Id).FirstOrDefault()?.Id.Substring(9));
                Complete(d, random);
                var s = new CharacterSession(rules, d, sides => random.Next(1, sides + 1));
                string who = race.Name + " " + cls.Name;
                PlayAll(s, random, who, 250);
            }
    }

    /// <summary>Press random things on the sheet, and the buttons that come, and check that the state stays possible.</summary>
    static void PlayAll(CharacterSession s, Random random, string who, int presses)
    {
        var things = new List<Func<RollCard>> { () => s.Initiative(), () => s.HitPointCard(3), s.RestCard, s.DeathSave, s.StopConcentrating, s.SpendHitDie, s.LongRest };
        foreach (var a in s.Sheet.Abilities) { things.Add(() => s.Check(a)); things.Add(() => s.Save(a, true)); }
        foreach (var a in s.Sheet.Skills) things.Add(() => s.Skill(a, false));
        foreach (var a in s.Sheet.Attacks) things.Add(() => s.Attack(a));
        foreach (var f in s.Sheet.Features.Where(f => s.CanUse(f.RefId))) things.Add(() => s.Use(f));
        var spells = s.Sheet.RacialSpells.ToList();
        if (s.Sheet.Spellcasting != null) spells.AddRange(s.Sheet.Spellcasting.Cantrips.Concat(s.Sheet.Spellcasting.Spells).Concat(s.Sheet.Spellcasting.Special));
        foreach (var x in spells) { Check(x.AbilityId != null || x.Level == 0, who + ": " + x.Name + " has an ability"); things.Add(() => s.Cast(x)); }
        for (int i = 0; i < presses; i++)
        {
            var card = things[random.Next(things.Count)]();
            for (int depth = 0; card != null && depth < 6; depth++)
            {
                Check(!string.IsNullOrEmpty(card.Title) && card.Notes.All(n => !string.IsNullOrWhiteSpace(n)) && card.Actions.Select(a => a.Label).Distinct().Count() == card.Actions.Count, who + ": card " + card.Title);
                if (card.Actions.Count == 0) break;
                card = card.Actions[random.Next(card.Actions.Count)].Run(random.Next(0, 9));
            }
            var p = s.Play;
            Check(s.HitPoints >= 0 && s.HitPoints <= s.MaxHitPoints && p.TemporaryHitPoints >= 0 && s.HitDiceLeft >= 0 && s.HitDiceLeft <= s.Sheet.Level
                && Enumerable.Range(1, 9).All(l => s.SlotsLeft(l) >= 0 && s.SlotsLeft(l) <= s.Slots(l)) && s.Sheet.Features.All(f => s.UsesLeft(f.RefId) >= 0 && (s.Unlimited(f.RefId) || s.UsesLeft(f.RefId) <= (s.Uses(f.RefId) ?? 0)))
                && (!p.Dead || s.Down) && (!p.Stable || s.Down) && !(p.Dead && p.Stable) && p.DeathFailures <= 3 && p.DeathSuccesses < 3, who + ": state");
        }
    }
}
