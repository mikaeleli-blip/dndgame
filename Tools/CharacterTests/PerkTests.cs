using System;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// The backgrounds and their perks.
static partial class Program
{
    /// <summary>A human fighter (Str 16, Dex 14, Con 15, Int 9, Wis 13, Cha 11; 12 hit points) with this background.</summary>
    static CharacterSession Of(string background, string cls = "fighter", params string[] prefer)
    {
        var d = New("human", null, cls, null, background);
        Scores(d, 15, 13, 14, 8, 12, 10);
        for (int guard = 0; guard < 300; guard++)
        {
            var slot = AllSlots(d).FirstOrDefault(s => !s.Done && s.Options.Any(o => o.Blocked == null && (s.AllowDuplicates || !s.Selected.Contains(o.Key))));
            if (slot == null) break;
            var open = slot.Options.Where(o => o.Blocked == null && (slot.AllowDuplicates || !slot.Selected.Contains(o.Key))).ToList();
            rules.Pick(d, slot.Key, (prefer.Select(p => open.Find(o => o.Key.Contains(p))).FirstOrDefault(o => o != null) ?? open[0]).Key);
        }
        Finished(d);
        return Session(d);
    }
    static AbilityLine Ability(CharacterSession s, string id) => s.Sheet.Abilities.Find(a => a.Id == "ability." + id);
    static SkillLine SkillOf(CharacterSession s, string id) => s.Sheet.Skills.Find(x => x.Id == "skill." + id);

    /// <summary>The perk is spent, comes back after a long rest and not after a short one.</summary>
    static void Once(CharacterSession s, string id)
    {
        id = "background." + id;
        Equal(s.UsesText(id), "0/1", id + " spent");
        if (s.Down) s.Heal(1);
        s.ShortRest();
        Equal(s.UsesLeft(id), 0, id + " after a short rest");
        s.LongRest();
        Equal(s.UsesText(id), "1/1", id + " after a long rest");
    }

    static void Backgrounds()
    {
        Equal(data.Backgrounds.Count, 15, "backgrounds");
        Same(CharacterSession.KnownPerks, string.Join(", ", data.Backgrounds.Select(b => b.Id)), "every background has a perk in the code");
        foreach (var b in data.Backgrounds)
        {
            Equal(b.StartingProficiencies.Count(p => p.StartsWith("proficiency.skill-")), 2, b.Id + " skills");
            Equal(b.StartingProficiencies.Count - 2 + b.Languages.Count + (b.LanguageOptions?.Choose ?? 0), 2, b.Id + " tools and languages");
            double worth = b.StartingGold.ToCopper() / 100.0 + b.StartingEquipment.Sum(i => data.Find(i.Equipment) is Gear g && g.Cost != null ? g.Cost.ToCopper() / 100.0 * i.Quantity / Math.Max(1, g.BundleSize ?? 1) : 0);
            Check(worth >= 40 && worth <= 51, b.Id + " is worth " + worth + " gp");
            Equal(b.Feature.Uses == null, b.Id == "background.grave-keeper", b.Id + " uses");
            Check(b.PersonalityTraits.From.Options.Count >= 5 && b.Ideals.From.Options.Count >= 4 && b.Bonds.From.Options.Count >= 3 && b.Flaws.From.Options.Count >= 3, b.Id + " personality");
            var s = Of(b.Id.Substring(11));
            Check(s.Sheet.Features.Any(f => f.Name == b.Feature.Name && f.RefId == b.Id), b.Id + " perk on the sheet");
        }
        string Words(string id) => string.Join(", ", ((Background)data.Find("background." + id)).StartingEquipment.Select(i => CharacterRules.InWords(data.Find(i.Equipment).Name, i.Quantity)));
        Equal(Words("survivor"), "leatherworker's tools, a hunting trap, a dagger, a hempen rope (50 feet), a bedroll, a waterskin, 5 days of rations, a tinderbox, traveler's clothes", "gear in words");
        Equal(Words("criminal"), "2 daggers, thieves' tools, a crowbar, 2 pouches, traveler's clothes", "plurals");
        Equal(Words("acolyte"), "common clothes, a pouch, a book, vestments, 5 blocks of incense", "blocks of incense");
        Equal(CharacterRules.InWords("Parchment (one sheet)", 8), "8 sheets of parchment", "parchment");
        // Draconic is there already: one more language to choose.
        var d = New("dragonborn", null, "fighter", null, "dragons-captive");
        Equal(Slot(d, "background/languages").Choose, 2, "a dragonborn chooses two");
        d = New("human", null, "fighter", null, "dragons-captive");
        Equal(Slot(d, "background/languages").Choose, 1, "a human chooses one");
        Check(rules.Compute(d).Languages.Contains("Draconic"), "and speaks Draconic");
        d = New("human", null, "fighter", null, "witchs-child");
        Check(Slot(d, "background/languages") == null && rules.Compute(d).Languages.Contains("Sylvan"), "Sylvan, nothing to choose");
        Check(rules.Describe("background.dragons-captive").Any(t => t.Contains("Languages: Draconic, 1 more of your choice.")), "said so");
    }

    static void PerksOnRolls()
    {
        // Criminal: roll again, keep the second, once.
        var s = Of("criminal", "rogue");
        Fall(15); var card = s.Skill(SkillOf(s, "stealth"));
        Fall(3); card = Press(card, "Second Shadow: roll again");
        Equal(card.D20.Kept, 3, "the second roll counts, also when it is worse");
        Check(!Has(card, "Second Shadow: roll again"), "not twice");
        Press(card, "Undo");
        Equal(s.UsesLeft("background.criminal"), 1, "undone");
        Fall(4, 9); card = s.Skill(SkillOf(s, "stealth"), false);
        Fall(11, 12); card = Press(card, "Second Shadow: roll again");
        Equal(card.D20.Kept, 11, "still with disadvantage");
        Fall(5); Check(!Has(s.Skill(SkillOf(s, "athletics")), "Second Shadow: roll again"), "only for Stealth");
        Once(s, "criminal");

        s = Of("runaway-noble");
        Fall(2); card = s.Skill(SkillOf(s, "persuasion"));
        Fall(19); Equal(Press(card, "Court Manners: roll again").D20.Total, 19 + SkillOf(s, "persuasion").Modifier, "Court Manners");
        Once(s, "runaway-noble");

        s = Of("sage");
        Fall(10); Check(!Has(s.Skill(SkillOf(s, "arcana")), "Read It Somewhere"), "a 10 needs no help");
        Fall(2); card = Press(s.Skill(SkillOf(s, "history")), "Read It Somewhere");
        Equal(card.D20.Total, 10 + SkillOf(s, "history").Modifier, "counts as a 10");
        Check(Says(card, "Read It Somewhere: 2 counts as 10"), "says so");
        Once(s, "sage");

        s = Of("soldier");
        Fall(4); card = s.Save(Ability(s, "wis"));
        Fall(17); card = Press(card, "Hold the Line, against fear");
        Equal((card.D20.Kept, Says(card, "Advantage: Hold the Line")), (17, true), "Hold the Line");
        Once(s, "soldier");
        Fall(4); Check(!Has(s.Save(Ability(s, "str")), "Hold the Line, against fear"), "not on Strength");

        s = Of("dragons-captive");
        Fall(4); card = s.Save(Ability(s, "dex"));
        Fall(16); Equal(Press(card, "Burned Before, against breath").D20.Kept, 16, "Burned Before");
        Once(s, "dragons-captive");

        s = Of("acolyte");
        Fall(9); card = s.Save(Ability(s, "cha"));
        Fall(3); Equal(Press(card, "Answered Prayer: +1d4").D20.Total, 9 + 3 + Ability(s, "cha").Save, "Answered Prayer");
        Once(s, "acolyte");

        s = Of("caravan-guard");
        Fall(4); card = s.Initiative();
        Fall(18); Equal(Press(card, "Road Instinct").D20.Total, 18 + s.Sheet.Initiative, "Road Instinct");
        Once(s, "caravan-guard");

        s = Of("grave-keeper");
        Check(!s.CanUse("background.grave-keeper"), "nothing to count");
        Fall(4); Check(Says(s.Save(Ability(s, "wis")), "Used to the Dead: advantage"), "reminds of it");
        Equal(Next.Count, 0, "all dice used");
    }

    static void PerksOthers()
    {
        var s = Of("survivor");
        var card = s.Damage(s.HitPoints);
        Fall(3, 14); card = Press(card, "Hard to Kill: with advantage");
        Equal((s.Play.DeathSuccesses, s.Play.DeathFailures), (1, 0), "14 counts, not 3");
        Check(!Has(card, "Hard to Kill: with advantage"), "once");
        Once(s, "survivor");

        s = Of("disgraced-squire");
        int max = s.MaxHitPoints;
        Equal(max, 12, "10 + 2");
        card = s.Damage(6);
        Equal(s.Play.TemporaryHitPoints, 0, "exactly half is not below half");
        card = s.Damage(1);
        Equal((s.Play.TemporaryHitPoints, s.HitPoints, Says(card, "Not This Time: 2 temporary")), (2, 5, true), "below half");
        s.Heal(7); s.Damage(9);
        Equal(s.Play.TemporaryHitPoints, 0, "once");
        Once(s, "disgraced-squire");
        s.Damage(max);
        Equal((s.Down, s.UsesLeft("background.disgraced-squire")), (true, 1), "not when it takes you down");

        s = Of("witchs-child");
        card = Press(s.Damage(2), "Mother\u2019s Curse");
        Equal((card.Headline, s.HitPoints), ("Your attacker is cursed", 10), "cursed");
        Check(!Has(s.Damage(1), "Mother\u2019s Curse"), "once");
        Once(s, "witchs-child");

        s = Of("pit-fighter");
        s.AddCondition("condition.prone");
        s.AddCondition("condition.grappled");
        Check(!Has(s.ConditionCard("condition.prone"), "Up Again: 5 ft"), "not without speed");
        s.RemoveCondition("condition.grappled");
        Press(s.ConditionCard("condition.prone"), "Up Again: 5 ft");
        Check(!s.Suffers("prone"), "up");
        Once(s, "pit-fighter");

        s = Of("bonesetter");
        s.Damage(8);
        Fall(3); card = s.Use(FeatureOf(s, "Steady Hands"));
        Equal((card.Dice[0].Total, Says(card, "9 of 10 uses left")), (5, true), "1d6 + 2, one use of the kit");
        Press(card, "Heal yourself");
        Equal(s.HitPoints, 9, "healed");
        Once(s, "bonesetter");
        s.Drop("gear.healers-kit", 1);
        Equal((s.Use(FeatureOf(s, "Steady Hands")).Headline, s.UsesLeft("background.bonesetter")), ("No healer\u2019s kit", 1), "needs the kit");

        s = Of("failed-apprentice");
        Fall(1); card = s.Use(FeatureOf(s, "Half-Learned Spell"));
        Equal((card.Headline, card.Dice.Count, s.Play.HitPointsLost), ("It fizzles", 0, 0), "nobody is hurt");
        Once(s, "failed-apprentice");
        Fall(2, 1, 2, 3); card = s.Use(FeatureOf(s, "Half-Learned Spell"));
        Equal(card.Dice.Sum(x => x.Total), 9, "three darts of 1d4 + 1");
        s = Of("failed-apprentice", "barbarian");
        s.Use(FeatureOf(s, "Rage"));
        Equal((s.Use(FeatureOf(s, "Half-Learned Spell")).Headline, s.UsesLeft("background.failed-apprentice")), ("No spells while raging", 1), "not in a rage");

        s = Of("tomb-robber");
        Check(s.CanLootTwice && s.LootTwice() && !s.CanLootTwice && !s.LootTwice(), "one chest");
        Once(s, "tomb-robber");
        Equal(s.Use(FeatureOf(s, "Grave Luck")).Notes[0], "It is offered when you open a chest.", "a click explains");
        Check(!Of("sage").CanLootTwice, "nobody else");
        Equal(Next.Count, 0, "all dice used");
    }
}
