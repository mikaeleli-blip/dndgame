using System.Collections.Generic;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>
    /// The numbers and lists derived from a draft (CharacterRules.Compute). Safe to compute for an unfinished draft:
    /// what is not chosen yet is null, 0 or empty. Not saved.
    /// </summary>
    public sealed class CharacterSheet
    {
        public string Name, Race, Class, Subclass, Background, Alignment, Size;
        public int Level, ProficiencyBonus;
        /// <summary>Strength … Charisma, always six.</summary>
        public List<AbilityLine> Abilities = new List<AbilityLine>();
        /// <summary>All 18, alphabetical.</summary>
        public List<SkillLine> Skills = new List<SkillLine>();
        public int HitPoints, HitDie, ArmorClass, Initiative, Speed, PassivePerception;
        /// <summary>"Chain mail 16 + shield 2 + Defense 1".</summary>
        public string ArmorClassNote;
        /// <summary>Things to know, e.g. "Not proficient with chain mail", "Disadvantage on Stealth", "Speed −10: Strength 15 needed".</summary>
        public List<string> Warnings = new List<string>();
        public List<AttackLine> Attacks = new List<AttackLine>();
        public List<string> ArmorProficiencies = new List<string>();
        public List<string> WeaponProficiencies = new List<string>();
        public List<string> ToolProficiencies = new List<string>();
        public List<string> Languages = new List<string>();
        /// <summary>Racial traits, class and subclass features (the chosen options included), background feature.</summary>
        public List<FeatureLine> Features = new List<FeatureLine>();
        public List<ItemLine> Items = new List<ItemLine>();
        /// <summary>Money left, in copper pieces.</summary>
        public long Copper;
        /// <summary>Weight on the character: animals and vehicles are not counted. Capacity is null without a Strength score.</summary>
        public double CarriedLb;
        public int? CapacityLb;
        /// <summary>Worn armor or shield without proficiency: disadvantage with Strength and Dexterity, and no spells. Or null.</summary>
        public string Untrained;
        /// <summary>Null when the character cannot cast class spells.</summary>
        public SpellcastingBlock Spellcasting;
        /// <summary>Spells from race (high elf cantrip, thaumaturgy), with their own ability.</summary>
        public List<SpellLine> RacialSpells = new List<SpellLine>();
        /// <summary>Filled from the free text, or else from the background choices.</summary>
        public string Personality, Ideals, Bonds, Flaws;

        // For rolling (CharacterSession).
        /// <summary>feature.* and trait.* ids the character has.</summary>
        public HashSet<string> FeatureIds = new HashSet<string>();
        /// <summary>The class's columns of the level table (rages, ki points...). May be null.</summary>
        public ClassSpecific LevelTable;
        /// <summary>The dragonborn's, or null.</summary>
        public BreathWeapon BreathWeapon;
        /// <summary>Weapon attacks are critical from this number on the die.</summary>
        public int CriticalFrom = 20;
    }

    public sealed class AbilityLine
    {
        public string Id, Name, FullName;
        /// <summary>Null = not assigned yet.</summary>
        public int? Base;
        public int RacialBonus;
        /// <summary>Base + bonus, or null.</summary>
        public int? Score;
        public int Modifier, Save;
        /// <summary>Points from Ability Score Improvements.</summary>
        public int Raised;
        /// <summary>Half the proficiency bonus on checks without a skill (Jack of All Trades, Remarkable Athlete).</summary>
        public int CheckBonus;
        public bool SaveProficient;
    }

    public sealed class SkillLine
    {
        public string Id, Name, AbilityName;
        public bool Proficient, Expertise;
        public int Modifier;
        /// <summary>Why checks with it have disadvantage ("Chain Mail"), or null.</summary>
        public string Disadvantage;
    }

    public sealed class AttackLine
    {
        public string Name;
        /// <summary>gear.* ids; null for the unarmed strike and weapons without ammunition.</summary>
        public string GearId, AmmunitionId;
        public int AttackBonus;
        /// <summary>"1d8+3 slashing" ("1d10+3 two-handed" in Note).</summary>
        public string Damage;
        public string Note;
        public bool Proficient;
        /// <summary>Damage dice without the ability modifier ("1d8", "1"), in one hand and in two; null when there are none.</summary>
        public string Dice, TwoHandedDice;
        public int DamageModifier;
        /// <summary>"slashing", or null.</summary>
        public string DamageType;
        /// <summary>The ability used: ability.str or ability.dex.</summary>
        public string AbilityId;
        public bool Melee, Weapon, Finesse, TwoHanded;
        /// <summary>Why attacks with it have disadvantage, or null.</summary>
        public string Disadvantage;
    }

    public sealed class FeatureLine
    {
        public string Name, Source, RefId;
        public List<string> Description = new List<string>();
    }

    public sealed class ItemLine
    {
        public string Id, Name;
        public int Quantity;
        /// <summary>Worn armor or shield counted in the Armor Class.</summary>
        public bool Worn;
        /// <summary>A weapon that is put away: no attack for it.</summary>
        public bool PutAway;
        /// <summary>Total weight, or null when unknown.</summary>
        public double? WeightLb;
    }

    public sealed class SpellcastingBlock
    {
        public string AbilityName;
        public int SaveDc, AttackBonus;
        /// <summary>Slots[1] = level 1 slots. Pact Magic slots for warlocks.</summary>
        public int[] Slots = new int[10];
        public bool PactMagic;
        public List<SpellLine> Cantrips = new List<SpellLine>();
        /// <summary>Known (bard, sorcerer, warlock) or prepared (cleric, druid, wizard) spells, domain spells included.</summary>
        public List<SpellLine> Spells = new List<SpellLine>();
        /// <summary>Wizard only: everything in the book.</summary>
        public List<SpellLine> Spellbook = new List<SpellLine>();
        /// <summary>Cast without a slot: Mystic Arcanum, Spell Mastery, Signature Spells, rituals of a warlock's tome.</summary>
        public List<SpellLine> Special = new List<SpellLine>();
    }

    public sealed class SpellLine
    {
        public string Id, Name;
        public int Level;
        /// <summary>Castable this once without a slot: "short-rest" or "long-rest" brings it back. Null for slots.</summary>
        public string OncePer;
        /// <summary>For OncePer: the level it is cast at.</summary>
        public int CastLevel;
        public bool AtWill, RitualOnly;
        /// <summary>The ability it is cast with.</summary>
        public string AbilityId;
        /// <summary>"Life domain, always prepared", "High Elf, Intelligence" or null.</summary>
        public string Note;
    }
}
