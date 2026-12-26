using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;
using Newtonsoft.Json;

// Tests the character builder's rules. Usage: dotnet run --project Tools/CharacterTests [-- dump]
// "dump" also prints finished example characters. Exit code 0 only when every check passes.
static partial class Program
{
    static CharacterRules rules;
    static Compendium data;
    static int checks, failed;

    static int Main(string[] args)
    {
        data = Compendium.Load(FindCompendium());
        if (!data.Ok) { Console.WriteLine("The compendium has errors: run Tools/CompendiumCheck"); return 1; }
        rules = new CharacterRules(data);

        Run("every class, race and subrace", EveryCombination);
        Run("dwarf life cleric", DwarfLifeCleric);
        Run("high elf wizard", HighElfWizard);
        Run("human fighter", HumanFighter);
        Run("half-orc barbarian", HalfOrcBarbarian);
        Run("halfling rogue", HalflingRogue);
        Run("dragonborn sorcerer", DragonbornSorcerer);
        Run("monk", Monk);
        Run("warlock and fiend", FiendWarlock);
        Run("ranger and half-elf", HalfElfRanger);
        Run("druid", Druid);
        Run("dragonborn paladin", DragonbornPaladin);
        Run("point buy", PointBuy);
        Run("score pools", ScorePools);
        Run("duplicate proficiencies", Duplicates);
        Run("pruning", Pruning);
        Run("picking", Picking);
        Run("gold mode", GoldMode);
        Run("armor choice", ArmorChoice);
        Run("homebrew", Homebrew);
        Run("odd drafts", OddDrafts);
        Run("texts", Texts);
        Run("dice text", DiceTexts);
        Run("play: hit points", PlayHitPoints);
        Run("play: rolls", PlayRolls);
        Run("play: spells", PlaySpells);
        Run("play: features", PlayFeatures);
        Run("play: everything on the sheet", PlayEverything);
        Run("items: wearing", ItemWearing);
        Run("items: using", ItemUsing);
        Run("items: money and weight", ItemMoney);
        Run("items: everything", ItemEverything);
        Run("icons", Icons);
        Run("conditions", Conditions);
        Run("exhaustion", Exhaustions);
        Run("magic: worn", MagicWorn);
        Run("magic: weapons", MagicWeapons);
        Run("magic: charges and spells", MagicCharges);
        Run("magic: potions, scrolls, books", MagicUsed);
        Run("hands", Hands);
        Run("magic: effects", MagicEffects);
        Run("magic: switched on", MagicToggles);
        Run("magic: powers", MagicPowers);
        Run("magic: every item", MagicEverything);
        Run("prepared spells", Preparing);
        Run("finished characters", FinishedStays);
        Run("levels: fighter", LevelFighter);
        Run("levels: casters", LevelCasters);
        Run("levels: others", LevelOthers);
        Run("levels: choices", LevelChoices);
        Run("levels: every class to 20", LevelEverything);
        Run("store", Store);
        Run("fuzz", Fuzz);
        Run("speed", Speed);

        if (args.Contains("dump")) Dump();
        Console.WriteLine(checks + " checks, " + failed + " failed" + (failed == 0 ? ": OK" : ""));
        return failed == 0 ? 0 : 1;
    }

    // ---------- Helpers ----------
    static string test;
    static void Run(string name, Action action)
    {
        test = name;
        try { action(); }
        catch (Exception e) { failed++; Console.WriteLine("FAIL " + name + ": " + e); }
    }

    static void Check(bool ok, string what)
    {
        checks++;
        if (ok) return;
        if (++failed <= 60) Console.WriteLine("FAIL " + test + ": " + what);
    }

    static void Equal<T>(T actual, T expected, string what) =>
        Check(EqualityComparer<T>.Default.Equals(actual, expected), what + " = " + actual + ", expected " + expected);

    /// <summary>The same names in any order.</summary>
    static void Same(IEnumerable<string> actual, string expected, string what)
    {
        string Sorted(string list) => string.Join(", ", list.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).OrderBy(x => x, StringComparer.Ordinal));
        Equal(Sorted(string.Join(", ", actual)), Sorted(expected), what);
    }

    static CharacterDraft New(string race, string subrace, string cls, string subclass, string background = "acolyte")
    {
        var d = new CharacterDraft { Name = "Test" };
        rules.SetRace(d, "race." + race);
        if (subrace != null) rules.SetSubrace(d, "subrace." + subrace);
        rules.SetClass(d, "class." + cls);
        if (subclass != null) rules.SetSubclass(d, "subclass." + subclass);
        if (background != null) rules.SetBackground(d, "background." + background);
        return d;
    }

    /// <summary>STR DEX CON INT WIS CHA from the standard array.</summary>
    static void Scores(CharacterDraft d, params int[] scores)
    {
        for (int i = 0; i < 6; i++) Check(rules.SetScore(d, Abilities[i], scores[i]) || d.BaseScores[Abilities[i]] == scores[i], "set " + Abilities[i]);
    }
    static readonly string[] Abilities = { "ability.str", "ability.dex", "ability.con", "ability.int", "ability.wis", "ability.cha" };

    static IEnumerable<ChoiceSlot> AllSlots(CharacterDraft d) => rules.Steps(d).SelectMany(s => rules.Slots(d, s));
    static ChoiceSlot Slot(CharacterDraft d, string key) => AllSlots(d).FirstOrDefault(s => s.Key == key);

    static void Pick(CharacterDraft d, string slot, params string[] options)
    {
        foreach (var o in options) Check(rules.Pick(d, slot, o), "pick " + o + " in " + slot + " (" + (Slot(d, slot) is ChoiceSlot s ? s.Options.Find(x => x.Key == o)?.Blocked ?? "no such option" : "no such slot") + ")");
    }
    static void Skills(CharacterDraft d, string slot, params string[] skills) => Pick(d, slot, skills.Select(s => "proficiency.skill-" + s).ToArray());
    static void Spells(CharacterDraft d, string slot, params string[] spells) => Pick(d, "spells/" + slot, spells.Select(s => "spell." + s).ToArray());
    static string Blocked(CharacterDraft d, string slot, string option) => Slot(d, slot)?.Options.Find(o => o.Key == option)?.Blocked;

    static void Finished(CharacterDraft d)
    {
        var issues = rules.Validate(d);
        Check(issues.Count == 0, "still open: " + string.Join("; ", issues.Select(i => i.Message)));
    }

    static void AbilityLine(CharacterSheet s, string scores, string saves)
    {
        Equal(string.Join(" ", s.Abilities.Select(a => a.Score)), scores, "scores");
        Equal(string.Join(" ", s.Abilities.Select(a => a.Save)), saves, "saves");
    }
    static int Skill(CharacterSheet s, string name) => s.Skills.Find(x => x.Name == name).Modifier;
    static void Attack(CharacterSheet s, string name, int bonus, string damage)
    {
        var a = s.Attacks.Find(x => x.Name == name);
        Check(a != null, "has attack " + name);
        if (a == null) return;
        Equal(a.AttackBonus, bonus, name + " attack bonus");
        Equal(a.Damage, damage, name + " damage");
    }

    /// <summary>Answer every open slot with random allowed options, and hand out the standard array.</summary>
    static void Complete(CharacterDraft d, Random random)
    {
        var free = rules.ScorePool(d).OrderBy(_ => random.Next()).ToList();
        for (int i = 0; i < 6 && free.Count == 6; i++) rules.SetScore(d, Abilities[i], free[i]);
        for (int round = 0; round < 300; round++)
        {
            var slot = AllSlots(d).FirstOrDefault(s => !s.Done && s.Options.Any(o => o.Blocked == null && (s.AllowDuplicates || !s.Selected.Contains(o.Key))));
            if (slot == null) return;
            var options = slot.Options.Where(o => o.Blocked == null && (slot.AllowDuplicates || !slot.Selected.Contains(o.Key))).ToList();
            if (!rules.Pick(d, slot.Key, options[random.Next(options.Count)].Key)) { Check(false, "pick refused in " + slot.Key); return; }
        }
        Check(false, "does not finish");
    }

    static void Invariants(CharacterDraft d, string who)
    {
        foreach (var slot in AllSlots(d))
        {
            Check(slot.Options.Select(o => o.Key).Distinct().Count() == slot.Options.Count, who + " unique option keys in " + slot.Key);
            Check(slot.Selected.Count <= slot.Choose, who + " not over the limit in " + slot.Key);
            Check(slot.Selected.All(k => slot.Options.Any(o => o.Key == k && o.Blocked == null && o.Label.Length > 0)), who + " selected options are allowed in " + slot.Key);
            Check(!string.IsNullOrEmpty(slot.Title) && !string.IsNullOrEmpty(slot.Source) && !string.IsNullOrEmpty(slot.Kind), who + " slot texts of " + slot.Key);
        }
        Check(AllSlots(d).Select(s => s.Key).Distinct().Count() == AllSlots(d).Count(), who + " unique slot keys");
        // The same skill, tool, language or spell is never chosen twice.
        var gained = AllSlots(d).Where(s => !s.Key.Contains("expertise") && s.Key != "spells/prepared" && s.Kind != "equipment" && s.Kind != "text" && s.Kind != "ability")
            .SelectMany(s => s.Selected).Where(k => k.Contains('.')).ToList();
        Check(gained.Distinct().Count() == gained.Count, who + " nothing chosen twice: " + string.Join(", ", gained.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key)));

        var s2 = rules.Compute(d);
        Check(s2.Abilities.Count == 6 && s2.Skills.Count == 18, who + " six abilities and 18 skills");
        Check(s2.Languages.Distinct().Count() == s2.Languages.Count, who + " languages once");
        Check(s2.ToolProficiencies.Distinct().Count() == s2.ToolProficiencies.Count, who + " tools once");
        Check(s2.Items.Select(i => i.Id).Distinct().Count() == s2.Items.Count, who + " items merged");
    }

    // ---------- Everything ----------
    static void EveryCombination()
    {
        var random = new Random(20141);
        foreach (var race in data.Races)
            foreach (var sub in rules.SubracesOf(race.Id).Select(s => s.Id).DefaultIfEmpty(null))
                foreach (var cls in data.Classes)
                    foreach (var subclass in rules.SubclassesAtLevel1(cls.Id).Select(s => s.Id).DefaultIfEmpty(null))
                        for (int i = 0; i < 4; i++)
                        {
                            string who = (sub ?? race.Id) + " " + cls.Id;
                            var d = new CharacterDraft { Name = "X" };
                            rules.SetClass(d, cls.Id);
                            rules.SetRace(d, race.Id);
                            rules.SetSubrace(d, sub);
                            rules.SetSubclass(d, subclass);
                            rules.SetBackground(d, "background.acolyte");
                            Complete(d, random);
                            var issues = rules.Validate(d);
                            Check(issues.Count == 0, who + ": " + string.Join("; ", issues.Select(x => x.Message)));
                            Invariants(d, who);

                            var s = rules.Compute(d);
                            int con = s.Abilities[2].Modifier;
                            Check(s.HitPoints >= Math.Max(1, cls.HitDie + con) && s.HitPoints <= cls.HitDie + con + 2, who + " HP " + s.HitPoints);
                            Check(s.ArmorClass >= 8 && s.ArmorClass <= 20, who + " AC " + s.ArmorClass);
                            // Class skills + 2 Acolyte + racial ones.
                            int racial = race.Id == "race.elf" || race.Id == "race.half-orc" ? 1 : race.Id == "race.half-elf" ? 2 : 0;
                            int own = cls.Id == "class.rogue" ? 4 : cls.Id == "class.bard" || cls.Id == "class.ranger" ? 3 : 2;
                            Equal(s.Skills.Count(x => x.Proficient), own + 2 + racial, who + " skills");
                            Equal(s.Skills.Count(x => x.Expertise) + s.ToolProficiencies.Count(t => t.EndsWith("(expertise)")), cls.Id == "class.rogue" ? 2 : 0, who + " expertise");
                            Equal(s.Copper, 1500L, who + " money");
                            Equal(s.Spellcasting != null, rules.Steps(d).Contains(BuilderStep.Spells), who + " casts");
                            if (s.Spellcasting is SpellcastingBlock b)
                            {
                                var (cantrips, spells) = Known(cls.Id, s);
                                Equal(b.Cantrips.Count, cantrips, who + " cantrips");
                                Equal(b.Spells.Count, spells, who + " spells");
                                Check(b.Spells.Select(x => x.Id).Distinct().Count() == b.Spells.Count, who + " spells once");
                                Equal(b.Spellbook.Count, cls.Id == "class.wizard" ? 6 : 0, who + " spellbook");
                                Check(b.Spells.All(x => b.Spellbook.Count == 0 || b.Spellbook.Any(y => y.Id == x.Id)), who + " prepares from the book");
                            }
                        }
    }

    /// <summary>From the SRD class tables and the preparation rules.</summary>
    static (int cantrips, int spells) Known(string cls, CharacterSheet s)
    {
        int Prepared(int ability) => Math.Max(1, 1 + s.Abilities[ability].Modifier);
        switch (cls)
        {
            case "class.bard": return (2, 4);
            case "class.cleric": return (3, Prepared(4) + 2); // Life: bless, cure wounds
            case "class.druid": return (2, Prepared(4));
            case "class.sorcerer": return (4, 2);
            case "class.warlock": return (2, 2);
            case "class.wizard": return (3, Prepared(3));
            default: throw new Exception(cls);
        }
    }

    // ---------- Hand-computed characters (numbers from the rules, not from the program) ----------
    static void DwarfLifeCleric()
    {
        var d = New("dwarf", "hill-dwarf", "cleric", "life");
        // Str 14, Dex 8, Con 13+2, Int 10, Wis 15+1, Cha 12
        Scores(d, 14, 8, 13, 10, 15, 12);
        Pick(d, "race/tool-proficiency/proficiencies", "proficiency.smiths-tools");
        Check(Blocked(d, "class/skills", "proficiency.skill-religion") == "Already proficient from Acolyte", "Religion blocked by Acolyte");
        Skills(d, "class/skills", "medicine", "persuasion");
        Pick(d, "background/languages", "language.celestial", "language.elvish");
        Equal(Blocked(d, "background/languages", "language.dwarvish"), "Already known from Dwarf", "Dwarvish");
        Pick(d, "equipment/class-1", "gear.warhammer");
        Pick(d, "equipment/class-2", "gear.chain-mail");
        Pick(d, "equipment/class-3", "bundle-1");
        Pick(d, "equipment/class-4", "gear.priests-pack");
        Pick(d, "equipment/class-5", "gear.amulet");
        Pick(d, "equipment/background-1", "gear.emblem");
        Spells(d, "cantrips", "guidance", "light", "sacred-flame");
        Equal(Slot(d, "spells/prepared").Choose, 4, "prepares 1 + Wis 3");
        Check(Blocked(d, "spells/prepared", "spell.bless") == "Always prepared (Life domain)", "bless blocked");
        Spells(d, "prepared", "healing-word", "guiding-bolt", "command", "sanctuary");
        Finished(d);

        var s = rules.Compute(d);
        AbilityLine(s, "14 8 15 10 16 12", "2 -1 2 0 5 3");
        Equal(s.HitPoints, 11, "HP 8 + Con 2 + Toughness 1");
        Equal(s.ArmorClass, 18, "AC chain mail 16 + shield 2");
        Equal(s.ArmorClassNote, "Chain Mail 16 + shield 2", "AC note");
        Equal(s.Speed, 25, "speed");
        Equal(s.Initiative, -1, "initiative");
        Equal(Skill(s, "Insight"), 5, "Insight");
        Equal(Skill(s, "Medicine"), 5, "Medicine");
        Equal(Skill(s, "Religion"), 2, "Religion");
        Equal(Skill(s, "Persuasion"), 3, "Persuasion");
        Equal(s.PassivePerception, 13, "passive Perception");
        Attack(s, "Warhammer", 4, "1d8+2 bludgeoning");
        Check(s.Attacks.Find(x => x.Name == "Warhammer").TwoHandedDice == null, "versatile, but the shield takes a hand");
        Check(s.Attacks.Find(x => x.Name == "Crossbow, light").Blocked != null, "no crossbow with a shield");
        Attack(s, "Crossbow, light", 1, "1d8−1 piercing");
        Attack(s, "Unarmed strike", 4, "3 bludgeoning");
        Equal(s.Spellcasting.SaveDc, 13, "spell DC");
        Equal(s.Spellcasting.AttackBonus, 5, "spell attack");
        Equal(s.Spellcasting.Spells.Count, 6, "4 prepared + 2 domain");
        Equal(s.Spellcasting.Slots[1], 2, "slots");
        Same(s.Languages, "Common, Dwarvish, Celestial, Elvish", "languages");
        Same(s.ArmorProficiencies, "Light Armor, Medium Armor, Shields, Heavy Armor", "armor");
        Same(s.WeaponProficiencies, "Simple Weapons, Battleaxes, Warhammers", "weapons");
        Same(s.ToolProficiencies, "Smith's Tools", "tools");
        Check(s.Warnings.Any(w => w.Contains("Disadvantage on Stealth")), "stealth warning");
        Equal(s.Items.Find(i => i.Id == "gear.crossbow-bolt").Quantity, 20, "bolts");
        Equal(s.Items.Count(i => i.Worn), 2, "worn");

        // Not proficient: another subclass-less cleric cannot take chain mail; an elf no warhammer.
        var elf = New("elf", "high-elf", "cleric", null);
        Equal(Blocked(elf, "equipment/class-1", "gear.warhammer"), "Needs proficiency with warhammers", "elf warhammer");
        Equal(Blocked(elf, "equipment/class-2", "gear.chain-mail"), "Needs proficiency with chain mail", "chain mail without domain");
        Equal(rules.Pick(elf, "equipment/class-1", "gear.warhammer"), false, "blocked pick");
        rules.SetSubclass(elf, "subclass.life");
        Equal(Blocked(elf, "equipment/class-2", "gear.chain-mail"), null, "chain mail with Life");

        // Strength below 13 slows other races, never dwarves.
        rules.SetScore(d, "ability.str", 8);
        Equal(rules.Compute(d).Speed, 25, "weak dwarf in chain mail");
        rules.SetRace(d, "race.human");
        Equal(rules.Compute(d).Speed, 20, "weak human in chain mail (30 − 10)");
    }

    static void HighElfWizard()
    {
        var d = New("elf", "high-elf", "wizard", null);
        // Str 8, Dex 14+2, Con 13, Int 15+1, Wis 12, Cha 10
        Scores(d, 8, 14, 13, 15, 12, 10);
        Pick(d, "race/high-elf-cantrip/spells", "spell.fire-bolt");
        Pick(d, "race/extra-language/languages", "language.draconic");
        Skills(d, "class/skills", "arcana", "investigation");
        Pick(d, "background/languages", "language.celestial", "language.infernal");
        Pick(d, "equipment/class-1", "gear.quarterstaff");
        Pick(d, "equipment/class-2", "arcane-focus");
        Pick(d, "equipment/class-2/arcane-focus/0", "gear.wand");
        Pick(d, "equipment/class-3", "gear.scholars-pack");
        Pick(d, "equipment/background-1", "gear.amulet");
        Equal(Blocked(d, "spells/cantrips", "spell.fire-bolt"), "Already known from High Elf", "fire bolt known");
        Spells(d, "cantrips", "light", "mage-hand", "prestidigitation");
        Equal(Slot(d, "spells/prepared").Options.Count, 0, "empty book, nothing to prepare");
        Spells(d, "book", "mage-armor", "magic-missile", "shield", "sleep", "detect-magic", "find-familiar");
        Equal(Slot(d, "spells/prepared").Options.Count, 6, "prepare from the book");
        Equal(Slot(d, "spells/prepared").Choose, 4, "Int 3 + 1");
        Spells(d, "prepared", "mage-armor", "magic-missile", "shield", "sleep");
        Equal(rules.Pick(d, "spells/prepared", "spell.detect-magic"), false, "full");
        Finished(d);

        var s = rules.Compute(d);
        AbilityLine(s, "8 16 13 16 12 10", "-1 3 1 5 3 0");
        Equal(s.HitPoints, 7, "HP 6 + 1");
        Equal(s.ArmorClass, 13, "AC 10 + 3");
        Equal(s.Initiative, 3, "initiative");
        Equal(Skill(s, "Perception"), 3, "Perception from Keen Senses");
        Equal(s.PassivePerception, 13, "passive Perception");
        Equal(Skill(s, "Arcana"), 5, "Arcana");
        Equal(s.Spellcasting.SaveDc, 13, "DC");
        Attack(s, "Quarterstaff", 1, "1d6−1 bludgeoning");
        Equal(s.RacialSpells.Single().Note, "High Elf, Intelligence", "racial cantrip note");
        Equal(s.Spellcasting.Spellbook.Count, 6, "book");
        Same(s.Languages, "Common, Elvish, Draconic, Celestial, Infernal", "languages");
        Same(s.WeaponProficiencies, "Longswords, Shortswords, Shortbows, Longbows, Daggers, Darts, Slings, Quarterstaffs, Crossbows, light", "weapons");
        Equal(s.Copper, 1500L, "15 gp");

        // A spell leaves the book: it is no longer prepared. A lower Int trims from the end.
        rules.Remove(d, "spells/book", "spell.shield");
        Equal(string.Join(" ", d.Choices["spells/prepared"]), "spell.mage-armor spell.magic-missile spell.sleep", "unprepared");
        rules.SetScore(d, "ability.int", 12); // swaps with Wis: 12+1 = 13 → +1 → 2 spells
        Equal(string.Join(" ", d.Choices["spells/prepared"]), "spell.mage-armor spell.magic-missile", "trimmed");
        rules.SetScore(d, "ability.int", null);
        Equal(string.Join(" ", d.Choices["spells/prepared"]), "spell.mage-armor spell.magic-missile", "kept while Int is not set");
        Check(Slot(d, "spells/prepared").Help.StartsWith("Set Intelligence first"), "help");
    }

    static void HumanFighter()
    {
        var d = New("human", null, "fighter", null);
        // all +1: Str 16, Dex 14, Con 15, Int 9, Wis 13, Cha 11
        Scores(d, 15, 13, 14, 8, 12, 10);
        Pick(d, "race/languages", "language.orc");
        Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-defense");
        Check(Blocked(d, "class/skills", "proficiency.skill-insight") != null, "Insight blocked");
        Skills(d, "class/skills", "athletics", "perception");
        Pick(d, "background/languages", "language.giant", "language.goblin");
        Pick(d, "equipment/class-1", "gear.chain-mail");
        Pick(d, "equipment/class-2", "bundle-1");
        Pick(d, "equipment/class-2/bundle-1/0", "gear.longsword");
        Pick(d, "equipment/class-3", "gear.handaxe");
        Pick(d, "equipment/class-4", "gear.explorers-pack");
        Pick(d, "equipment/background-1", "gear.reliquary");
        Finished(d);

        var s = rules.Compute(d);
        AbilityLine(s, "16 14 15 9 13 11", "5 2 4 -1 1 0");
        Equal(s.HitPoints, 12, "HP 10 + 2");
        Equal(s.ArmorClass, 19, "16 + 2 + 1");
        Equal(s.ArmorClassNote, "Chain Mail 16 + shield 2 + Defense 1", "AC note");
        Equal(s.Speed, 30, "speed");
        Equal(Skill(s, "Athletics"), 5, "Athletics");
        Equal(Skill(s, "Stealth"), 2, "Stealth");
        Equal(s.PassivePerception, 13, "passive Perception");
        Attack(s, "Longsword", 5, "1d8+3 slashing");
        Attack(s, "Handaxe", 5, "1d6+3 slashing");
        Equal(s.Items.Find(i => i.Id == "gear.handaxe").Quantity, 2, "two handaxes");
        Same(s.ArmorProficiencies, "All armor, Shields", "armor");
        Equal(s.Spellcasting, null, "no spells");
        Check(!rules.Steps(d).Contains(BuilderStep.Spells), "no Spells slide");
        Check(s.Features.Any(f => f.Name == "Fighting Style: Defense") && s.Features.All(f => f.Name != "Fighting Style"), "chosen style replaces the general feature");

        // Archery: +2 to hit with ranged weapons only. Two martial weapons may be the same.
        Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-archery");
        Pick(d, "equipment/class-1", "bundle-2");
        Pick(d, "equipment/class-2", "two-martial-weapons");
        Pick(d, "equipment/class-2/two-martial-weapons/0", "gear.scimitar", "gear.scimitar");
        Check(!rules.Pick(d, "equipment/class-2/two-martial-weapons/0", "gear.scimitar"), "both taken");
        Check(Slot(d, "equipment/class-2/bundle-1/0") == null && !d.Choices.ContainsKey("equipment/class-2/bundle-1/0"), "old child gone");
        Finished(d);
        s = rules.Compute(d);
        Attack(s, "Longbow", 6, "1d8+2 piercing"); // 2 + 2 + 2
        Attack(s, "Scimitar", 5, "1d6+3 slashing");
        Equal(s.ArmorClass, 13, "leather 11 + 2");
        Equal(s.Items.Find(i => i.Id == "gear.scimitar").Quantity, 2, "two scimitars");
        rules.Remove(d, "equipment/class-2/two-martial-weapons/0", "gear.scimitar");
        Equal(Slot(d, "equipment/class-2/two-martial-weapons/0").Selected.Count, 1, "one put back");
        Equal(rules.Validate(d).Single().Message, "Choose 1 more: two martial weapons (Fighter)", "message");
        Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-dueling");
        Attack(rules.Compute(d), "Scimitar", 5, "1d6+3 slashing");
        Check(rules.Compute(d).Attacks.Find(a => a.Name == "Scimitar").Note.Contains("Dueling: +2"), "Dueling is a note");
    }

    static void HalfOrcBarbarian()
    {
        var d = New("half-orc", null, "barbarian", null);
        // Str 15+2, Dex 14, Con 13+1, Int 8, Wis 12, Cha 10
        Scores(d, 15, 14, 13, 8, 12, 10);
        Equal(Blocked(d, "class/skills", "proficiency.skill-intimidation"), "Already proficient from Half-Orc", "Intimidation from Menacing");
        Skills(d, "class/skills", "athletics", "survival");
        Pick(d, "background/languages", "language.giant", "language.goblin");
        Pick(d, "equipment/class-1", "gear.greataxe");
        Pick(d, "equipment/class-2", "gear.handaxe");
        Pick(d, "equipment/background-1", "gear.amulet");
        Finished(d);
        var s = rules.Compute(d);
        AbilityLine(s, "17 14 14 8 12 10", "5 2 4 -1 1 0");
        Equal(s.HitPoints, 14, "HP 12 + 2");
        Equal(s.ArmorClass, 14, "10 + 2 + 2");
        Equal(s.ArmorClassNote, "Unarmored Defense 10 + Dex 2 + Con 2", "AC note");
        Equal(Skill(s, "Intimidation"), 2, "Intimidation");
        Attack(s, "Greataxe", 5, "1d12+3 slashing");
        Attack(s, "Javelin", 5, "1d6+3 piercing");
        Equal(s.Items.Find(i => i.Id == "gear.javelin").Quantity, 4, "javelins");
        Same(s.WeaponProficiencies, "Simple Weapons, Martial Weapons", "weapons");

        // With a shield the barbarian keeps Unarmored Defense: 16. A chain shirt gives 13 + 2 + 2 = 17.
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        Check(rules.Buy(d, "gear.shield", 1), "shield");
        Equal(rules.Compute(d).ArmorClass, 16, "with shield");
        Check(rules.Buy(d, "gear.chain-shirt", 1), "chain shirt");
        Equal(rules.Compute(d).ArmorClass, 17, "chain shirt and shield");
    }

    static void HalflingRogue()
    {
        var d = New("halfling", "lightfoot-halfling", "rogue", null);
        // Str 8, Dex 15+2, Con 14, Int 12, Wis 13, Cha 10+1
        Scores(d, 8, 15, 14, 12, 13, 10);
        Pick(d, "class/rogue-expertise-1", "bundle-2");
        Check(Blocked(d, "class/rogue-expertise-1/bundle-2/0", "proficiency.skill-stealth") == "Not proficient", "expertise needs the skill");
        Skills(d, "class/skills", "stealth", "sleight-of-hand", "acrobatics", "perception");
        Skills(d, "class/rogue-expertise-1/bundle-2/0", "stealth");
        Pick(d, "background/languages", "language.elvish", "language.goblin");
        Pick(d, "equipment/class-1", "gear.rapier");
        Pick(d, "equipment/class-2", "bundle-1");
        Pick(d, "equipment/class-3", "gear.burglars-pack");
        Pick(d, "equipment/background-1", "gear.emblem");
        Finished(d);
        var s = rules.Compute(d);
        AbilityLine(s, "8 17 14 12 13 11", "-1 5 2 3 1 0");
        Equal(s.HitPoints, 10, "HP 8 + 2");
        Equal(s.ArmorClass, 14, "leather 11 + 3");
        Equal(s.Speed, 25, "speed");
        Equal(Skill(s, "Stealth"), 7, "Stealth 3 + 4");
        Equal(Skill(s, "Acrobatics"), 5, "Acrobatics");
        Equal(s.PassivePerception, 13, "passive Perception");
        Attack(s, "Rapier", 5, "1d8+3 piercing");
        Attack(s, "Dagger", 5, "1d4+3 piercing");
        Attack(s, "Shortbow", 5, "1d6+3 piercing");
        Same(s.ToolProficiencies, "Thieves' Tools (expertise)", "tools");
        Check(s.Languages.Contains("Thieves' Cant"), "thieves' cant");

        // Two skills instead; dropping the skill drops the expertise.
        Pick(d, "class/rogue-expertise-1", "choice-1");
        Skills(d, "class/rogue-expertise-1/choice-1/0", "stealth", "insight"); // Insight from Acolyte counts
        Finished(d);
        Equal(Skill(rules.Compute(d), "Insight"), 5, "Insight 1 + 4");
        rules.Pick(d, "class/skills", "proficiency.skill-stealth");
        Equal(string.Join(" ", rules.Validate(d).Select(i => i.Message + ".")), "Choose 1 more skill (Rogue). Choose 1 more skill for Expertise (Rogue).", "both open");

        // Small and heavy weapons.
        rules.SetClass(d, "class.fighter");
        Pick(d, "equipment/class-2", "bundle-1");
        Pick(d, "equipment/class-2/bundle-1/0", "gear.greatsword");
        s = rules.Compute(d);
        Check(s.Warnings.Any(w => w.StartsWith("Small: disadvantage") && w.Contains("Greatsword")), "small with a heavy weapon");
        Check(s.Warnings.Any(w => w.StartsWith("The shield cannot be used")), "shield and only a two-handed weapon");
    }

    static void DragonbornSorcerer()
    {
        var d = New("dragonborn", null, "sorcerer", "draconic");
        // Str 8+2, Dex 14, Con 13, Int 10, Wis 12, Cha 15+1
        Scores(d, 8, 14, 13, 10, 12, 15);
        Pick(d, "race/draconic-ancestry", "trait.draconic-ancestry-red");
        Pick(d, "class/dragon-ancestor", "feature.dragon-ancestor-gold---fire-damage");
        Skills(d, "class/skills", "arcana", "persuasion");
        Pick(d, "background/languages", "language.elvish", "language.celestial");
        Pick(d, "equipment/class-1", "bundle-1");
        Pick(d, "equipment/class-2", "gear.component-pouch");
        Pick(d, "equipment/class-3", "gear.dungeoneers-pack");
        Pick(d, "equipment/background-1", "gear.emblem");
        Spells(d, "cantrips", "fire-bolt", "light", "mage-hand", "shocking-grasp");
        Spells(d, "known", "burning-hands", "shield");
        Finished(d);
        var s = rules.Compute(d);
        AbilityLine(s, "10 14 13 10 12 16", "0 2 3 0 1 5");
        Equal(s.HitPoints, 8, "HP 6 + 1 + 1");
        Equal(s.ArmorClass, 15, "13 + 2");
        Equal(s.ArmorClassNote, "Draconic Resilience 13 + Dex 2", "AC note");
        Equal(s.Spellcasting.SaveDc, 13, "DC");
        Equal(s.Spellcasting.Slots[1], 2, "slots");
        Same(s.Languages, "Common, Draconic, Elvish, Celestial", "Draconic once");
        Attack(s, "Crossbow, light", 4, "1d8+2 piercing");
        var breath = s.Features.Find(f => f.Name == "Breath Weapon");
        Check(breath.Description.Last() == "Yours: 15 ft cone, 2d6 fire, Dexterity save DC 11.", "breath: " + breath.Description.Last());
        Check(s.Features.Find(f => f.Name == "Damage Resistance").Description.Last().Contains("fire"), "resistance");
        Check(s.Features.Any(f => f.Name == "Draconic Ancestry (Red)"), "ancestry");
    }

    static void Monk()
    {
        var d = New("human", null, "monk", null);
        // +1: Str 13, Dex 16, Con 14, Int 9, Wis 15, Cha 11
        Scores(d, 12, 15, 13, 8, 14, 10);
        Pick(d, "race/languages", "language.elvish");
        Skills(d, "class/skills", "acrobatics", "stealth");
        Check(rules.Validate(d).Any(i => i.Message == "Choose one type of artisan’s tools or one musical instrument (Monk)"), "tool message");
        Check(rules.Validate(d).Any(i => i.Message == "Choose a holy symbol (Acolyte)"), "holy symbol message");
        Pick(d, "class/tools", "artisans-tools");
        var tools = Slot(d, "class/tools/artisans-tools/0");
        Equal(tools.Options.Count, 17, "17 artisan's tools, no kits");
        Pick(d, tools.Key, "proficiency.cooks-utensils");
        Pick(d, "class/tools", "musical-instrument");
        Check(Slot(d, tools.Key) == null, "only one of the two");
        Pick(d, "class/tools/musical-instrument/0", "proficiency.flute");
        Pick(d, "background/languages", "language.dwarvish", "language.celestial");
        Pick(d, "equipment/class-1", "gear.shortsword");
        Pick(d, "equipment/class-2", "gear.dungeoneers-pack");
        Pick(d, "equipment/background-1", "gear.emblem");
        Finished(d);
        var s = rules.Compute(d);
        AbilityLine(s, "13 16 14 9 15 11", "3 5 2 -1 2 0");
        Equal(s.HitPoints, 10, "HP 8 + 2");
        Equal(s.ArmorClass, 15, "10 + 3 + 2");
        Attack(s, "Unarmed strike", 5, "1d4+3 bludgeoning");
        Attack(s, "Shortsword", 5, "1d6+3 piercing");
        Attack(s, "Dart", 5, "1d4+3 piercing");
        Equal(s.Items.Find(i => i.Id == "gear.dart").Quantity, 10, "darts");
        Same(s.ToolProficiencies, "Flute", "tools");
        // Dex for monk weapons that are not finesse.
        Pick(d, "equipment/class-1", "any-simple-weapon");
        Pick(d, "equipment/class-1/any-simple-weapon/0", "gear.mace");
        Attack(rules.Compute(d), "Mace", 5, "1d6+3 bludgeoning");
        Pick(d, "equipment/class-1/any-simple-weapon/0", "gear.greatclub"); // two-handed: not a monk weapon
        Attack(rules.Compute(d), "Greatclub", 3, "1d8+1 bludgeoning");
        // A shield would end it, and monks have no proficiency.
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        rules.Buy(d, "gear.shield", 1);
        s = rules.Compute(d);
        Equal(s.ArmorClass, 15, "shield not worn");
        Check(s.Warnings.Contains("Not proficient with Shield: not worn"), "shield warning");
    }

    static void FiendWarlock()
    {
        var d = New("tiefling", null, "warlock", null);
        Scores(d, 8, 14, 13, 12, 10, 15);
        Check(Slot(d, "spells/known").Options.All(o => o.Key != "spell.command"), "command needs the Fiend");
        rules.SetSubclass(d, "subclass.fiend");
        var known = Slot(d, "spells/known");
        Equal(known.Options.Count, 9, "7 warlock + 2 fiend spells");
        Equal(known.Choose, 2, "the fiend spells are options, not extra");
        Spells(d, "known", "command", "hellish-rebuke");
        var s = rules.Compute(d);
        Equal(s.Spellcasting.Spells.Count, 2, "two spells known");
        Check(s.Spellcasting.PactMagic && s.Spellcasting.Slots[1] == 1, "one pact slot");
        Equal(s.RacialSpells.Single().Name, "Thaumaturgy", "Infernal Legacy at level 1");
        Equal(s.RacialSpells.Single().Note, "Tiefling, Charisma", "note");
        Equal(s.Spellcasting.SaveDc, 13, "Cha 15+2 → +3");
        rules.SetSubclass(d, null);
        Equal(string.Join(" ", d.Choices["spells/known"]), "spell.hellish-rebuke", "command goes with the Fiend");
        Check(rules.Validate(d).Any(i => i.Message == "Choose an otherworldly patron (Warlock)"), "patron required");

        // A tiefling cleric already knows thaumaturgy.
        rules.SetClass(d, "class.cleric");
        Equal(Blocked(d, "spells/cantrips", "spell.thaumaturgy"), "Already known from Tiefling", "thaumaturgy");
    }

    static void HalfElfRanger()
    {
        var d = New("half-elf", null, "ranger", null);
        Scores(d, 12, 15, 13, 10, 14, 8);
        Pick(d, "race/ability", "ability.dex", "ability.con");
        Check(!rules.Pick(d, "race/ability", "ability.str"), "only two");
        Skills(d, "race/skill-versatility/proficiencies", "perception", "stealth");
        Check(Blocked(d, "class/skills", "proficiency.skill-stealth") == "Already proficient from Half-Elf", "Stealth");
        Skills(d, "class/skills", "survival", "nature", "athletics");
        Pick(d, "race/languages", "language.dwarvish");
        Pick(d, "class/favored-enemy-1-type/enemy", "dragons");
        var language = Slot(d, "class/favored-enemy-1-type/enemy/language");
        Check(!language.Required && language.Options[0].Key == "language.draconic" && language.Options[0].Group.StartsWith("Spoken"), "Draconic first");
        Pick(d, language.Key, "language.draconic");
        Pick(d, "class/natural-explorer-1-terrain-type/terrain", "forest");
        Check(!rules.Steps(d).Contains(BuilderStep.Spells) && Slot(d, "spells/known") == null, "no spells at level 1");
        var s = rules.Compute(d);
        Equal(string.Join(" ", s.Abilities.Select(a => a.Score)), "12 16 14 10 14 10", "scores");
        Equal(s.HitPoints, 12, "10 + 2");
        Attack(s, "Longbow", 5, "1d8+3 piercing");
        Equal(s.Skills.Count(x => x.Proficient), 7, "2 + 3 + 2 skills");
        Check(s.Languages.Contains("Draconic"), "enemy's language");
        Check(s.Features.Find(f => f.RefId == "feature.favored-enemy-1-type").Description.Last() == "Chosen: Dragons, Draconic.", "chosen enemy on the sheet");

        Pick(d, "class/favored-enemy-1-type/enemy", "humanoids");
        Check(rules.Validate(d).Any(i => i.Message == "Choose 2 favored humanoid races (Ranger)"), "two humanoid races");
        Pick(d, "class/favored-enemy-1-type/enemy/races", "gnolls", "orcs");
        Check(rules.Compute(d).Languages.Contains("Draconic"), "language kept");
        Check(Slot(d, language.Key).Options[0].Key == "language.orc", "Orc first");
    }

    static void Druid()
    {
        var d = New("human", null, "druid", null);
        Scores(d, 10, 14, 13, 8, 15, 12); // Dex 15, Wis 16
        Check(rules.Compute(d).Languages.Contains("Druidic"), "Druidic");
        Check(rules.SubclassesAtLevel1("class.druid").Count == 0, "no circle at level 1");
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        rules.Buy(d, "gear.chain-shirt", 1);
        rules.Buy(d, "gear.hide-armor", 1);
        rules.Buy(d, "gear.shield", 1);
        var s = rules.Compute(d);
        Equal(s.ArmorClass, 16, "hide 12 + 2 + 2, no metal");
        Check(s.Warnings.Any(w => w.StartsWith("Chain Shirt not worn")), "metal armor");
        Same(s.ToolProficiencies, "Herbalism Kit", "tools");
        Equal(Slot(d, "spells/prepared").Choose, 4, "Wis 3 + 1");
    }

    static void DragonbornPaladin()
    {
        var d = New("dragonborn", null, "paladin", null);
        // Str 15+2, Dex 10, Con 13, Int 8, Wis 12, Cha 14+1
        Scores(d, 15, 10, 13, 8, 12, 14);
        Pick(d, "equipment/class-1", "bundle-1");
        Pick(d, "equipment/class-1/bundle-1/0", "gear.longsword");
        Pick(d, "equipment/class-2", "any-simple-weapon");
        var melee = Slot(d, "equipment/class-2/any-simple-weapon/0");
        Equal(melee.Options.Count, 10, "\"any simple melee weapon\": the 10 simple melee weapons");
        Check(!rules.Pick(d, melee.Key, "gear.crossbow-light"), "no crossbow");
        Pick(d, melee.Key, "gear.mace");
        var s = rules.Compute(d);
        AbilityLine(s, "17 10 13 8 12 15", "3 0 1 -1 3 4");
        Equal(s.HitPoints, 11, "HP 10 + 1");
        Equal(s.ArmorClass, 18, "chain mail 16 + shield 2");
        Attack(s, "Longsword", 5, "1d8+3 slashing");
        Attack(s, "Mace", 5, "1d6+3 bludgeoning");
        Equal(s.Spellcasting, null, "no spells at level 1");

        // The screens write "not proficient" from the flag: the note must not say it again.
        var sorcerer = New("human", null, "sorcerer", "draconic");
        Pick(sorcerer, "equipment/class-1", "any-simple-weapon");
        Pick(sorcerer, "equipment/class-1/any-simple-weapon/0", "gear.mace");
        var mace = rules.Compute(sorcerer).Attacks.Find(a => a.Name == "Mace");
        Check(!mace.Proficient && mace.Note == null, "not proficient, said once");
    }

    // ---------- Abilities ----------
    static void PointBuy()
    {
        var d = New("human", null, "fighter", null);
        rules.SetAbilityMethod(d, AbilityMethod.PointBuy);
        Equal(rules.PointsLeft(d), 27, "all 8s are free");
        Equal(d.BaseScores.Count, 6, "starts at 8");
        Check(rules.SetScore(d, "ability.str", 15) && rules.SetScore(d, "ability.dex", 15) && rules.SetScore(d, "ability.con", 15), "three 15s");
        Equal(rules.PointsLeft(d), 0, "27 spent");
        Check(!rules.SetScore(d, "ability.int", 9), "nothing left");
        Check(rules.SetScore(d, "ability.con", 14), "back to 14");
        Equal(rules.PointsLeft(d), 2, "15 → 14 returns 2");
        Check(!rules.SetScore(d, "ability.int", 11), "11 costs 3");
        Check(rules.SetScore(d, "ability.int", 10), "10 costs 2");
        Check(!rules.SetScore(d, "ability.int", 7) && !rules.SetScore(d, "ability.dex", 16), "8 to 15 only");
        Check(!rules.Validate(d).Any(i => i.Step == BuilderStep.Abilities), "valid");
        d.BaseScores["ability.wis"] = 15;
        Check(rules.Validate(d).Any(i => i.Message == "Lower the ability scores: 9 points too many"), "over budget is reported");
        Equal(rules.ScorePool(d).Count, 0, "no pool");
        rules.SetAbilityMethod(d, AbilityMethod.Custom);
        Check(d.BaseScores.Values.All(v => v == 10) && rules.PointsLeft(d) == 0, "custom starts at 10");
        Check(rules.SetScore(d, "ability.str", 18) && rules.SetScore(d, "ability.str", 3) && !rules.SetScore(d, "ability.str", 19) && !rules.SetScore(d, "ability.str", 2), "3 to 18");
        Check(!rules.SetScore(d, "ability.luck", 10) && !rules.SetScore(d, null, 10), "unknown ability");
        rules.SetRace(d, "race.half-orc");
        rules.SetScore(d, "ability.str", 18);
        Equal(rules.Compute(d).Abilities[0].Score, 20, "18 + 2");
        Equal(rules.Compute(d).Abilities[0].Modifier, 5, "+5");
    }

    static void ScorePools()
    {
        var d = new CharacterDraft();
        Equal(string.Join(" ", rules.ScorePool(d)), "15 14 13 12 10 8", "standard array");
        rules.SetScore(d, "ability.str", 15);
        rules.SetScore(d, "ability.dex", 14);
        Check(rules.SetScore(d, "ability.dex", 15), "take the 15");
        Equal(d.BaseScores["ability.str"], 14, "swapped");
        Check(rules.SetScore(d, "ability.con", 15), "take it with an unassigned ability");
        Check(!d.BaseScores.ContainsKey("ability.dex") && d.BaseScores["ability.con"] == 15, "moved");
        Check(!rules.SetScore(d, "ability.wis", 11), "11 is not in the array");
        Check(rules.SetScore(d, "ability.con", null) && !rules.SetScore(d, "ability.con", null), "clear once");
        Check(rules.Validate(d).Any(i => i.Message.StartsWith("Set Dexterity, Constitution")), "missing abilities by name");

        var dice = new Queue<int>(new[] { 6, 6, 6, 1, 4, 4, 4, 4, 1, 1, 1, 1, 6, 5, 4, 3, 2, 3, 4, 5, 6, 6, 1, 1 });
        rules.RollAbilities(d, dice.Dequeue);
        Equal(d.AbilityMethod, AbilityMethod.Roll, "method");
        Equal(string.Join(" ", rules.ScorePool(d)), "18 15 13 12 12 3", "lowest die dropped");
        Equal(d.BaseScores.Count, 0, "cleared");
        rules.SetScore(d, "ability.str", 12);
        rules.SetScore(d, "ability.dex", 12);
        Equal(d.BaseScores["ability.str"], 12, "two copies of 12");
        rules.SetScore(d, "ability.con", 18);
        rules.SetScore(d, "ability.con", 12); // both used: swaps with one of them
        Equal(d.BaseScores.Values.Count(v => v == 12), 2, "still two 12s");
        Equal(d.BaseScores.Values.Count(v => v == 18), 1, "18 handed over");
        rules.SetAbilityMethod(d, AbilityMethod.StandardArray);
        Check(d.BaseScores.Count == 0 && d.Rolls.Count == 6, "rolls kept");
        rules.SetAbilityMethod(d, AbilityMethod.Roll);
        Equal(rules.ScorePool(d)[0], 18, "same rolls");
        d.BaseScores["ability.str"] = 17;
        Check(rules.Validate(d).Any(i => i.Message.StartsWith("Set Strength again")), "score not from the pool");
        bool threw = false;
        try { rules.RollAbilities(d, () => 7); } catch (ArgumentOutOfRangeException) { threw = true; }
        Check(threw && d.Rolls[0][0] == 6, "bad die refused, rolls kept");
    }

    // ---------- Rules between choices ----------
    static void Duplicates()
    {
        // A fixed grant beats an earlier pick, whichever slide it is on.
        var half = New("half-elf", null, "rogue", null, null);
        Skills(half, "race/skill-versatility/proficiencies", "religion", "arcana");
        rules.SetBackground(half, "background.acolyte");
        Equal(string.Join(" ", half.Choices["race/skill-versatility/proficiencies"]), "proficiency.skill-arcana", "Acolyte's Religion wins");
        Check(rules.Validate(half).Any(i => i.Message == "Choose Expertise (Rogue)"), "expertise message");

        // All five cleric skills taken elsewhere but one: the other comes from any skill.
        var d = New("half-elf", null, "cleric", "life");
        Skills(d, "race/skill-versatility/proficiencies", "history", "medicine");
        var slot = Slot(d, "class/skills");
        Equal(slot.Choose, 2, "still two");
        Check(slot.Options.Any(o => o.Key == "proficiency.skill-arcana" && o.Blocked == null), "other skills offered");
        Skills(d, "class/skills", "arcana");
        Check(!rules.Pick(d, "class/skills", "proficiency.skill-stealth"), "only one from outside the list");
        Skills(d, "class/skills", "persuasion");
        Check(Slot(d, "class/skills").Done, "complete");
        // Give one back: the outside pick is no longer allowed.
        rules.Remove(d, "race/skill-versatility/proficiencies", "proficiency.skill-history");
        Equal(string.Join(" ", d.Choices["class/skills"]), "proficiency.skill-persuasion", "outside pick dropped");
        Check(Slot(d, "class/skills").Options.All(o => o.Key != "proficiency.skill-arcana"), "list is back to normal");

        // A cleric picks Religion, then becomes an Acolyte.
        d = New("human", null, "cleric", "life", null);
        Skills(d, "class/skills", "religion", "history");
        rules.SetBackground(d, "background.acolyte");
        Equal(string.Join(" ", d.Choices["class/skills"]), "proficiency.skill-history", "Religion dropped");
        Check(rules.Validate(d).Any(i => i.Message == "Choose 1 more skill (Cleric)" && i.SlotKey == "class/skills" && i.Step == BuilderStep.Class), "reported");
        Equal(rules.Compute(d).Skills.Count(s => s.Proficient), 3, "three skills");

        // Languages: a later race takes a language that was picked before.
        Pick(d, "background/languages", "language.dwarvish", "language.elvish");
        rules.SetRace(d, "race.dwarf");
        Equal(string.Join(" ", d.Choices["background/languages"]), "language.elvish", "Dwarvish dropped");
    }

    static void Pruning()
    {
        var d = New("human", null, "fighter", null);
        Complete(d, new Random(1));
        Finished(d);
        int skills = d.Choices["class/skills"].Count;
        rules.SetRace(d, "race.half-elf");
        Equal(d.Choices["class/skills"].Count, skills, "class choices survive a race change");
        Check(d.Choices.ContainsKey("equipment/class-1"), "gear too");
        rules.SetClass(d, "class.wizard");
        Check(d.Choices.Keys.All(k => !k.StartsWith("class/") && !k.StartsWith("equipment/class")), "class choices gone: " + string.Join(" ", d.Choices.Keys));
        Check(d.Choices.ContainsKey("background/languages") && d.Choices.ContainsKey("equipment/background-1"), "background choices stay");
        rules.SetRace(d, "race.dwarf");
        rules.SetSubrace(d, "subrace.high-elf");
        Equal(d.SubraceId, null, "a dwarf is no high elf");
        rules.SetSubrace(d, "subrace.hill-dwarf");
        rules.SetSubclass(d, "subclass.evocation");
        Equal(d.SubclassId, null, "wizards choose at level 2");
        rules.SetRace(d, "race.elf");
        Equal(d.SubraceId, null, "subrace cleared");
        rules.SetRace(d, "race.nonsense");
        Equal(d.RaceId, "race.elf", "unknown race ignored");
        rules.SetBackground(d, null);
        Check(d.Choices.Keys.All(k => !k.Contains("background")), "background choices gone");

        // Life → no domain: chain mail is not allowed any more.
        d = New("human", null, "cleric", "life");
        Pick(d, "equipment/class-2", "gear.chain-mail");
        rules.SetSubclass(d, null);
        Check(!d.Choices.ContainsKey("equipment/class-2"), "chain mail dropped");
        // Dwarf → human: no warhammer.
        d = New("dwarf", "hill-dwarf", "cleric", "life");
        Pick(d, "equipment/class-1", "gear.warhammer");
        rules.SetRace(d, "race.human");
        Check(!d.Choices.ContainsKey("equipment/class-1"), "warhammer dropped");
    }

    static void Picking()
    {
        var d = New("human", null, "fighter", null);
        Check(rules.Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-archery"), "pick");
        Check(rules.Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-defense"), "replace");
        Equal(string.Join(" ", Slot(d, "class/fighter-fighting-style").Selected), "feature.fighter-fighting-style-defense", "one");
        Check(rules.Pick(d, "class/fighter-fighting-style", "feature.fighter-fighting-style-defense"), "unpick");
        Check(!d.Choices.ContainsKey("class/fighter-fighting-style"), "empty");
        Skills(d, "class/skills", "athletics", "history");
        Check(!rules.Pick(d, "class/skills", "proficiency.skill-survival"), "full slot does nothing");
        Check(!rules.Pick(d, "nowhere", "x") && !rules.Pick(d, "class/skills", "x") && !rules.Pick(d, null, null), "unknown keys");
        Check(!rules.Remove(d, "class/skills", "proficiency.skill-survival") && !rules.Remove(d, null, null), "nothing to remove");
        Check(rules.Remove(d, "class/skills", "proficiency.skill-history"), "remove");
        var before = JsonConvert.SerializeObject(d);
        foreach (var step in rules.Steps(d)) rules.Slots(d, step);
        rules.Validate(d);
        rules.Compute(d);
        Equal(JsonConvert.SerializeObject(d), before, "reading does not change the draft");
        // Personality is optional, and own text wins.
        Pick(d, "background/personality", Slot(d, "background/personality").Options.Take(2).Select(o => o.Key).ToArray());
        Check(rules.Compute(d).Personality.StartsWith("I idolize") && rules.Compute(d).Personality.Contains("common ground"), "suggested traits");
        Check(!rules.Validate(d).Any(i => i.SlotKey == "background/ideal"), "ideal not required");
        Pick(d, "background/ideal", "charity");
        Check(rules.Compute(d).Ideals.StartsWith("Charity."), "ideal");
        d.Personality = "Grumpy";
        Equal(rules.Compute(d).Personality, "Grumpy", "own text");
        // Children come right after their parent.
        Pick(d, "equipment/class-2", "bundle-1");
        var keys = rules.Slots(d, BuilderStep.Equipment).Select(s => s.Key).ToList();
        Equal(keys.IndexOf("equipment/class-2/bundle-1/0"), keys.IndexOf("equipment/class-2") + 1, "child position");
        Equal(Slot(d, "equipment/class-2/bundle-1/0").Depth, 1, "depth");
    }

    static void GoldMode()
    {
        var d = New("human", null, "fighter", null);
        Pick(d, "equipment/class-1", "gear.chain-mail");
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        Equal(rules.Slots(d, BuilderStep.Equipment).Count, 0, "no gear choices");
        Equal(rules.CopperLeft(d), 15000L, "150 gp");
        Check(rules.Buy(d, "gear.chain-mail", 1) && rules.Buy(d, "gear.longbow", 1) && rules.Buy(d, "gear.arrow", 2), "buy");
        Equal(rules.CopperLeft(d), 2300L, "150 − 75 − 50 − 2");
        Check(!rules.Buy(d, "gear.plate-armor", 1), "too expensive");
        Check(!rules.Buy(d, "gear.shield", 3) && rules.Buy(d, "gear.shield", 2), "three cost 30 gp");
        Check(!rules.Buy(d, "gear.shield", -3) && rules.Buy(d, "gear.shield", -1), "return what you have");
        Check(!rules.Buy(d, "gear.warship", 1) && !rules.Buy(d, "gear.alms-box", 1) && !rules.Buy(d, "gear.nothing", 1) && !rules.Buy(d, null, 1), "not for sale");
        var s = rules.Compute(d);
        Equal(s.Items.Find(i => i.Id == "gear.arrow").Quantity, 40, "2 × 20 arrows");
        Equal(s.Items.Find(i => i.Id == "gear.arrow").WeightLb, 2.0, "2 lb");
        Equal(s.Items.Count, 4, "nothing from class or background");
        Equal(s.Copper, 1300L, "no background gold");
        Equal(s.ArmorClass, 18, "chain mail + shield");
        Check(!rules.Validate(d).Any(i => i.Step == BuilderStep.Equipment), "valid");
        d.Purchases["gear.plate-armor"] = 1;
        Check(rules.Validate(d).Any(i => i.Message.StartsWith("Return some gear")), "overspent is reported");
        rules.SetEquipmentMode(d, EquipmentMode.Package);
        Equal(rules.Compute(d).Copper, 1500L, "Acolyte's 15 gp");
        Equal(rules.Slots(d, BuilderStep.Equipment)[0].Selected.Count, 1, "gear choices are still there");
        rules.SetClass(d, "class.monk");
        Equal(d.Purchases.Count, 0, "purchases reset");
        Equal(rules.StartingGold(d), 25, "monk gold");
        Equal(rules.StartingGold(new CharacterDraft()), 0, "no class, no gold");
        var shop = rules.Shop();
        Check(shop.All(g => g.Cost != null && g.VehicleCategory != "Waterborne Vehicles") && shop.Count > 200, "shop " + shop.Count);
    }

    static void ArmorChoice()
    {
        // A paladin owns chain mail; an elf wizard with bought armor does not wear it.
        var d = New("human", null, "wizard", null);
        Scores(d, 8, 14, 13, 15, 12, 10);
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        rules.Buy(d, "gear.leather-armor", 1);
        var s = rules.Compute(d);
        Equal(s.ArmorClass, 12, "10 + 2");
        Check(s.Warnings.Contains("Not proficient with Leather Armor: not worn"), "warning");

        d = New("human", null, "fighter", null);
        Scores(d, 15, 8, 14, 13, 12, 10); // Dex 9 → −1
        Equal(rules.Compute(d).ArmorClassNote, "Unarmored 10 + Dex −1", "negative Dex");
        rules.SetEquipmentMode(d, EquipmentMode.Gold);
        rules.Buy(d, "gear.scale-mail", 1);
        rules.Buy(d, "gear.studded-leather-armor", 1);
        Equal(rules.Compute(d).ArmorClass, 13, "scale 14 − 1");
        rules.SetScore(d, "ability.dex", 15); // 16 → +3, capped at 2 for scale: 16; studded 15
        Equal(rules.Compute(d).ArmorClass, 16, "Dex cap 2");
        Equal(rules.Compute(d).Items.Single(i => i.Worn).Id, "gear.scale-mail", "scale mail worn");
    }

    // ---------- Homebrew ----------
    static void Homebrew()
    {
        string root = Path.Combine(Path.GetTempPath(), "character-tests-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var file in Directory.GetFiles(data.Root, "*.json", SearchOption.AllDirectories))
            {
                string to = Path.Combine(root, Path.GetRelativePath(data.Root, file));
                Directory.CreateDirectory(Path.GetDirectoryName(to));
                File.Copy(file, to);
            }
            File.WriteAllText(Path.Combine(root, "homebrew.json"), @"[
              { ""id"": ""background.scout"", ""name"": ""Scout"", ""startingProficiencies"": [""proficiency.skill-perception"", ""proficiency.skill-survival"", ""proficiency.thieves-tools""] },
              { ""id"": ""race.goblin"", ""name"": ""Goblin"", ""speed"": 30, ""size"": ""Small"", ""traits"": [""trait.sneaky""],
                ""abilityBonuses"": [{ ""abilityScore"": ""ability.dex"", ""bonus"": 2 }], ""languages"": [""language.common"", ""language.goblin""] },
              { ""id"": ""trait.sneaky"", ""name"": ""Sneaky"", ""description"": [""Quiet.""], ""proficiencies"": [""proficiency.skill-stealth""] },
              { ""id"": ""class.hexer"", ""name"": ""Hexer"", ""hitDie"": 6, ""savingThrows"": [""ability.wis""],
                ""proficiencies"": [""proficiency.simple-weapons""],
                ""proficiencyChoices"": [
                  { ""choose"": 2, ""type"": ""proficiencies"", ""from"": { ""optionSetType"": ""resource_list"", ""collection"": ""skills"" } },
                  { ""choose"": 1, ""type"": ""proficiencies"", ""from"": { ""optionSetType"": ""resource_list"", ""collection"": ""tools"" } } ],
                ""spellcasting"": { ""level"": 1, ""spellcastingAbility"": ""ability.wis"" } },
              { ""id"": ""level.hexer-1"", ""name"": ""Hexer 1"", ""level"": 1, ""class"": ""class.hexer"", ""features"": [""feature.hexer-style""],
                ""spellcasting"": { ""cantripsKnown"": 3, ""spellsKnown"": 1, ""spellSlotsLevel1"": 2 } },
              { ""id"": ""feature.hexer-style"", ""name"": ""Style"", ""class"": ""class.hexer"", ""level"": 1, ""description"": [""Pick.""],
                ""featureSpecific"": { ""subfeatureOptions"": { ""choose"": 1, ""type"": ""feature"", ""from"": { ""optionSetType"": ""options_array"",
                  ""options"": [{ ""optionType"": ""reference"", ""item"": ""feature.fighter-fighting-style-defense"" }, { ""optionType"": ""future_thing"" }] } } } },
              { ""id"": ""spell.hex"", ""name"": ""Hex"", ""level"": 1, ""schoolId"": ""school.enchantment"", ""classIds"": [""class.hexer""] },
              { ""id"": ""spell.wink"", ""name"": ""Wink"", ""level"": 0, ""schoolId"": ""school.illusion"", ""classIds"": [""class.hexer""] }
            ]");
            var homebrew = Compendium.Load(root);
            Check(homebrew.Ok, "loads: " + string.Join("; ", homebrew.Errors));
            var (oldData, oldRules) = (data, rules);
            data = homebrew;
            rules = new CharacterRules(homebrew);
            try
            {
                // Two fixed grants collide: elf and Scout both give Perception; rogue and Scout both give thieves' tools.
                var d = New("elf", "high-elf", "rogue", null, "scout");
                var skill = Slot(d, "background/replace-skill-perception");
                var tool = Slot(d, "background/replace-thieves-tools");
                Check(skill != null && tool != null, "replacement slots");
                Equal(skill.Help, "You already have Perception from Elf, so choose another skill.", "help");
                Check(skill.Options.Count == 18 && skill.Options.Find(o => o.Label == "Perception").Blocked == "Already proficient from Elf", "any other skill");
                Skills(d, skill.Key, "arcana");
                Pick(d, tool.Key, "proficiency.dice-set");
                Complete(d, new Random(3));
                Finished(d);
                Invariants(d, "elf scout rogue");
                Equal(rules.Compute(d).Skills.Count(s => s.Proficient), 7, "1 elf + 4 rogue + 2 scout");

                d = New("goblin", null, "hexer", null, "scout");
                Complete(d, new Random(4));
                Finished(d);
                Invariants(d, "goblin hexer");
                var sheet = rules.Compute(d);
                Equal(sheet.Spellcasting.Cantrips.Count, 1, "only one cantrip exists");
                Equal(sheet.Spellcasting.Spells.Count, 1, "one spell");
                Equal(sheet.Skills.Count(s => s.Proficient), 5, "goblin 1 + hexer 2 + scout 2");
                Equal(rules.StartingGold(d), BuilderNumbers.DefaultStartingGold, "default gold");
                Check(rules.Compute(d).Copper == 0, "no background gold");
            }
            finally { (data, rules) = (oldData, oldRules); }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    // ---------- Robustness ----------
    static void ReadAll(CharacterDraft d)
    {
        rules.Steps(d);
        foreach (BuilderStep step in Enum.GetValues(typeof(BuilderStep))) rules.Slots(d, step);
        rules.Validate(d);
        rules.Compute(d);
        rules.ScorePool(d);
        rules.PointsLeft(d);
        rules.CopperLeft(d);
    }

    static void OddDrafts()
    {
        var empty = new CharacterDraft();
        ReadAll(empty);
        Equal(string.Join("; ", rules.Validate(empty).Select(i => i.Message)), "Choose a race; Choose a class; Set the ability scores; Choose a background; Enter a name", "empty draft");
        ReadAll(new CharacterDraft { Choices = null, BaseScores = null, Purchases = null, Rolls = null, Name = null });

        var odd = new CharacterDraft
        {
            Name = "Odd", RaceId = "race.gone", SubraceId = "class.wizard", ClassId = "gear.club", SubclassId = "?", BackgroundId = "", AlignmentId = "alignment.gone",
            Level = 99, AbilityMethod = (AbilityMethod)77, EquipmentMode = (EquipmentMode)5,
            BaseScores = { ["ability.str"] = 9999, ["ability.dex"] = int.MinValue, ["ability.con"] = int.MaxValue, ["x"] = 1 },
            Purchases = { ["gear.gone"] = 3, ["gear.plate-armor"] = int.MaxValue, ["gear.club"] = -4 },
            Rolls = { null, new[] { 1 }, new[] { 9, 9, 9, 9 } },
        };
        odd.Choices["class/skills"] = null;
        odd.Choices["class/none"] = new List<string> { null, "x" };
        ReadAll(odd);
        var messages = rules.Validate(odd).Select(i => i.Message).ToList();
        foreach (var id in new[] { "race.gone", "gear.club", "alignment.gone", "gear.gone" }) Check(messages.Any(m => m.Contains("\"" + id + "\"")), "reports " + id);
        odd.ClassId = "class.wizard";
        odd.RaceId = "race.elf";
        ReadAll(odd);
        Check(rules.Validate(odd).Any(i => i.Message.Contains("\"class.wizard\"")), "reports a wrong subrace");
        rules.Prune(odd);
        ReadAll(odd);
        Check(odd.SubraceId == null && odd.SubclassId == null && odd.AlignmentId == null && !odd.Purchases.ContainsKey("gear.gone") && odd.Choices.Count == 0, "pruned");

        // A finished character whose options vanished: incomplete, not broken.
        var d = New("human", null, "fighter", null);
        Complete(d, new Random(5));
        d.Choices["class/skills"][0] = "proficiency.skill-basket-weaving";
        d.Choices["race/languages"] = new List<string> { "language.common" };
        ReadAll(d);
        Same(rules.Validate(d).Select(i => i.Message), "Choose 1 language (Human), Choose 1 more skill (Fighter)", "both slots open");
        Check(!rules.Validate(d).Any(i => i.Message.Contains("basket")), "plain message");

        // Nulls inside every list of picks (a damaged file).
        foreach (var cls in data.All<CharacterClass>())
        {
            d = New("half-elf", null, cls.Id.Substring("class.".Length), rules.SubclassesAtLevel1(cls.Id).FirstOrDefault()?.Id.Substring("subclass.".Length));
            Complete(d, new Random(6));
            var before = JsonConvert.SerializeObject(d.Choices);
            foreach (var picks in d.Choices.Values) picks.Insert(0, null);
            ReadAll(d);
            Finished(d);
            rules.Prune(d);
            Equal(JsonConvert.SerializeObject(d.Choices), before, "only the nulls removed");
        }
    }

    static void Fuzz()
    {
        var random = new Random(777);
        string Any<T>() where T : Definition => random.Next(12) == 0 ? null : random.Next(20) == 0 ? "race.gone" : data.All<T>()[random.Next(data.All<T>().Count)].Id;
        for (int i = 0; i < 150; i++)
        {
            var d = new CharacterDraft { Name = "F" };
            for (int j = 0; j < 80; j++)
            {
                switch (random.Next(16))
                {
                    case 0: rules.SetRace(d, Any<Race>()); break;
                    case 1: rules.SetSubrace(d, Any<Subrace>()); break;
                    case 2: if (random.Next(3) == 0) rules.SetClass(d, Any<CharacterClass>()); break;
                    case 3: rules.SetSubclass(d, Any<Subclass>()); break;
                    case 4: rules.SetBackground(d, Any<Background>()); break;
                    case 5: if (random.Next(5) == 0) rules.SetAbilityMethod(d, (AbilityMethod)random.Next(4)); break;
                    case 6: if (random.Next(5) == 0) rules.RollAbilities(d, () => random.Next(1, 7)); break;
                    case 7: case 8: rules.SetScore(d, Abilities[random.Next(6)], random.Next(8) == 0 ? (int?)null : random.Next(0, 21)); break;
                    case 9: rules.SetEquipmentMode(d, (EquipmentMode)random.Next(2)); break;
                    case 10: rules.Buy(d, data.Gear[random.Next(data.Gear.Count)].Id, random.Next(-2, 4)); break;
                    default:
                        var slots = AllSlots(d).ToList();
                        if (slots.Count == 0) break;
                        var slot = slots[random.Next(slots.Count)];
                        if (slot.Options.Count == 0) break;
                        var option = slot.Options[random.Next(slot.Options.Count)];
                        if (random.Next(8) == 0) rules.Remove(d, slot.Key, option.Key);
                        else rules.Pick(d, slot.Key, option.Key);
                        break;
                }
                if (random.Next(6) == 0) ReadAll(d);
            }
            Invariants(d, "fuzz " + i);
            Check(!rules.Prune(d), "nothing left to prune after a change");
            Check(rules.CopperLeft(d) >= 0, "never overspent");
        }
    }

    static void Texts()
    {
        foreach (var def in data.Races.Cast<Definition>().Concat(data.Subraces).Concat(data.Classes).Concat(data.Subclasses).Concat(data.Backgrounds).Concat(data.Traits)
            .Concat(data.Features).Concat(data.Spells).Concat(data.Gear).Concat(data.Languages).Concat(data.Skills).Concat(data.Proficiencies).Concat(data.MagicItems)
            .Concat(data.Conditions).Concat(data.Feats).Concat(data.Abilities).Concat(data.All<GearCategory>()).Concat(data.All<Alignment>()).Concat(data.All<ClassLevel>()))
        {
            string all = string.Join("\n", rules.Describe(def.Id));
            string line = rules.Summary(def.Id);
            Check(!all.Contains("**") && !all.Contains("|") && !all.Contains("##"), "plain text of " + def.Id);
            Check(line == null || (line.Trim().Length > 0 && !line.Contains('\n') && !line.Contains("**")), "one line for " + def.Id);
        }
        Equal(rules.Describe("nothing").Count + rules.Describe(null).Count, 0, "unknown id");
        Equal(rules.Summary("nothing") ?? rules.Summary(null), null, "unknown id");
        Equal(rules.Summary("spell.fire-bolt"), "Evocation · 1 action · 120 feet", "fire bolt");
        Equal(rules.Summary("spell.bless"), "Enchantment · 1 action · 30 feet · concentration", "bless");
        Equal(rules.Summary("gear.greataxe"), "1d12 slashing, heavy, two-handed", "greataxe");
        Equal(rules.Summary("gear.chain-mail"), "Heavy armor, AC 16, Strength 13, Stealth disadvantage", "chain mail");
        var dwarf = rules.Describe("race.dwarf");
        Check(dwarf[0].Contains("25 ft") && dwarf[1].Contains("Constitution +2") && dwarf.Any(p => p.StartsWith("Stonecunning. ")), "dwarf");
        Check(rules.Describe("spell.command").Any(p => p.StartsWith("Approach. The target")), "emphasis removed");
        var fighter = rules.Describe("class.fighter");
        Check(fighter[0] == "Hit die: d10. Saving throws: Strength, Constitution." && fighter.Any(p => p.StartsWith("Second Wind. ")), "fighter");
    }

    static void Store()
    {
        string folder = Path.Combine(Path.GetTempPath(), "character-store-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new CharacterStore(folder);
            Check(store.List().Count == 0 && store.Problems.Count == 0, "no folder yet");
            var d = New("elf", "high-elf", "wizard", null);
            Complete(d, new Random(9));
            rules.SetAbilityMethod(d, AbilityMethod.Roll);
            var dice = new Random(1);
            rules.RollAbilities(d, () => dice.Next(1, 7));
            d.Backstory = "Þórr said \"hæ\"\nand left.";
            d.Purchases["gear.club"] = 2;
            d.Step = BuilderStep.Spells;
            store.Save(d);
            string first = d.UpdatedUtc, created = d.CreatedUtc;
            Check(created == first, "stamps");
            var back = store.List().Single();
            Equal(JsonConvert.SerializeObject(back), JsonConvert.SerializeObject(d), "round trip");
            Equal(back.UpdatedUtc, first, "the time stamp survives as text");
            System.Threading.Thread.Sleep(5);
            var other = store.Duplicate(d);
            Check(other.Id != d.Id && other.Name == "Test (copy)" && other.CreatedUtc == null && d.Name == "Test", "copy");
            other.Choices["class/skills"].Clear();
            Check(d.Choices["class/skills"].Count == 2, "deep copy");
            store.Save(other);
            Equal(store.List()[0].Id, other.Id, "last changed first");
            System.Threading.Thread.Sleep(5);
            store.Save(d);
            Check(store.List()[0].Id == d.Id && d.CreatedUtc == created && string.CompareOrdinal(d.UpdatedUtc, first) > 0, "saved again");
            Equal(Directory.GetFiles(folder).Length, 2, "no files left over");

            // Files that must be left alone.
            string Name(string id) => Path.Combine(folder, id + ".json");
            var broken = Guid.NewGuid().ToString("N");
            var newer = new CharacterDraft { Name = "Future" };
            var bad = new Dictionary<string, string>
            {
                [Name(broken)] = "{ \"FormatVersion\": 1, \"Id\": ",
                [Name(newer.Id)] = JsonConvert.SerializeObject(newer).Replace("\"FormatVersion\":1", "\"FormatVersion\":2"),
                [Path.Combine(folder, "notes.json")] = "[1, 2]",
                [Path.Combine(folder, "empty.json")] = "",
                [Name(Guid.NewGuid().ToString("N"))] = JsonConvert.SerializeObject(new CharacterDraft { Id = "../../evil" }),
                [Name(Guid.NewGuid().ToString("N"))] = "{ \"FormatVersion\": 1, \"Level\": { \"a\": 1 } }",
                [Name(Guid.NewGuid().ToString("N"))] = "{ \"FormatVersion\": 99999999999999999999999 }",
            };
            foreach (var kv in bad) File.WriteAllText(kv.Key, kv.Value);
            Equal(store.List().Count, 2, "readable ones");
            Equal(store.Problems.Count, bad.Count, "problems");
            Check(store.Problems.Any(p => p.StartsWith(newer.Id + ".json: ") && p.Contains("newer")), "newer format");
            Check(Throws<InvalidOperationException>(() => store.Save(newer)), "newer file not overwritten");
            Check(Throws<InvalidOperationException>(() => store.Delete(broken)), "broken file not deleted");
            foreach (var kv in bad) Equal(File.ReadAllText(kv.Key), kv.Value, "left alone");

            // Unknown and null fields are fine.
            var extra = new CharacterDraft { Name = "Extra" };
            File.WriteAllText(Name(extra.Id), JsonConvert.SerializeObject(extra).Replace("{\"FormatVersion\":1", "{\"FormatVersion\":1,\"Pets\":[{\"a\":1}],\"Choices\":null,\"Rolls\":null"));
            back = store.List().FirstOrDefault(x => x.Id == extra.Id);
            Check(back?.Name == "Extra" && back.Choices != null && back.Rolls != null, "unknown fields");
            ReadAll(back);

            // Ids never leave the folder.
            foreach (var id in new[] { "../x", "", null, "abc", new string('.', 32), new string('/', 32) })
            {
                Check(Throws<ArgumentException>(() => store.Delete(id)), "delete refuses " + id);
                Check(Throws<ArgumentException>(() => store.Save(new CharacterDraft { Id = id })), "save refuses " + id);
            }

            // Interrupted halfway: the old file comes back.
            File.Move(Name(d.Id), Name(d.Id) + ".bak");
            Check(store.List().Any(x => x.Id == d.Id), "restored from .bak");
            store.Delete(d.Id);
            Check(store.List().All(x => x.Id != d.Id), "deleted");
            store.Delete(d.Id); // nothing there: fine

            // A failed write keeps the old stamps and leaves no temporary file (the folder path is a file here).
            var nowhere = new CharacterStore(Path.Combine(folder, "notes.json"));
            var x2 = new CharacterDraft();
            bool failedToSave = false;
            try { nowhere.Save(x2); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { failedToSave = true; }
            Check(failedToSave && x2.UpdatedUtc == null && nowhere.List().Count == 0, "failed save");
            Check(Directory.GetFiles(folder, "*.tmp").Length == 0, "no temporary files");
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); return false; } catch (T) { return true; }
    }

    static void Speed()
    {
        var d = New("elf", "high-elf", "wizard", null);
        Complete(d, new Random(2));
        ReadAll(d);
        double Time(Action action)
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < 200; i++) action();
            return sw.Elapsed.TotalMilliseconds / 200;
        }
        double slots = Time(() => rules.Slots(d, BuilderStep.Spells)), validate = Time(() => rules.Validate(d)), compute = Time(() => rules.Compute(d)),
            change = Time(() => rules.Pick(d, "spells/prepared", d.Choices["spells/book"][0]));
        Console.WriteLine("ms per call: Slots " + slots.ToString("0.00") + ", Validate " + validate.ToString("0.00") + ", Compute " + compute.ToString("0.00") + ", Pick " + change.ToString("0.00"));
        Check(Math.Max(Math.Max(slots, validate), Math.Max(compute, change)) < 20, "fast enough");
    }

    static void Dump()
    {
        foreach (var (race, sub, cls, subclass) in new[] { ("dragonborn", null, "cleric", "life"), ("half-elf", null, "ranger", null), ("elf", "high-elf", "rogue", null), ("human", null, "monk", null), ("tiefling", null, "warlock", "fiend"), ((string)"gnome", "rock-gnome", "fighter", (string)null) })
        {
            var d = New(race, sub, cls, subclass);
            Console.WriteLine("=== " + race + " " + cls + ": " + string.Join(" | ", rules.Validate(d).Select(i => i.Message)));
            Complete(d, new Random(11));
            foreach (var s in AllSlots(d))
                Console.WriteLine(new string(' ', s.Depth * 2) + s.Step + " " + s.Key + " [" + s.Kind + "] " + s.Source + " / " + s.Title + " " + s.Selected.Count + "/" + s.Choose + ": "
                    + string.Join(", ", s.Selected.Select(k => s.Options.Find(o => o.Key == k)).Select(o => o.Label + " {" + o.Summary + "}" + (o.Group != null ? " <" + o.Group + ">" : ""))));
            Console.WriteLine(JsonConvert.SerializeObject(rules.Compute(d), Formatting.Indented));
        }
        foreach (var id in new[] { "race.half-elf", "subrace.high-elf", "class.cleric", "subclass.life", "background.acolyte", "gear.longsword", "spell.confusion", "trait.draconic-ancestry-red" })
            Console.WriteLine("--- " + id + " {" + rules.Summary(id) + "}\n" + string.Join("\n", rules.Describe(id)));
    }

    static string FindCompendium()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
                if (Directory.Exists(Path.Combine(dir.FullName, "Compendium", "spells"))) return Path.Combine(dir.FullName, "Compendium");
        throw new DirectoryNotFoundException("Run from inside the repository.");
    }
}
