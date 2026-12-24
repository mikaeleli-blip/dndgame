using System.Collections.Generic;

namespace Adventure.Data
{
    /// <summary>class.* (characters/classes.json). The level table is in ClassLevel entries (level.wizard-1 … -20).</summary>
    public sealed class CharacterClass : Definition
    {
        public int HitDie;
        public List<Choice> ProficiencyChoices = new List<Choice>();
        /// <summary>proficiency.* ids granted at level 1.</summary>
        public List<string> Proficiencies = new List<string>();
        /// <summary>ability.* ids.</summary>
        public List<string> SavingThrows = new List<string>();
        public List<StartingItem> StartingEquipment = new List<StartingItem>();
        public List<Choice> StartingEquipmentOptions = new List<Choice>();
        public MultiClassing MultiClassing;
        public List<string> Subclasses = new List<string>();
        /// <summary>Null for classes without spellcasting.</summary>
        public ClassSpellcasting Spellcasting;
        public string ArmorRestriction;
    }

    public sealed class MultiClassing
    {
        /// <summary>All required.</summary>
        public List<ScorePrerequisite> Prerequisites;
        /// <summary>One of these is enough (fighter: Str 13 or Dex 13).</summary>
        public Choice PrerequisiteOptions;
        public List<string> Proficiencies = new List<string>();
        public List<Choice> ProficiencyChoices;
    }

    public sealed class ClassSpellcasting
    {
        /// <summary>Class level at which spellcasting starts.</summary>
        public int Level;
        /// <summary>ability.* id.</summary>
        public string SpellcastingAbility;
        public List<SpellcastingInfo> Info = new List<SpellcastingInfo>();
    }

    public sealed class SpellcastingInfo
    {
        public string Name;
        public List<string> Description = new List<string>();
    }

    /// <summary>subclass.* (characters/subclasses.json).</summary>
    public sealed class Subclass : Definition
    {
        public string Class;
        public string SubclassFlavor;
        public List<string> Description = new List<string>();
        /// <summary>Always-prepared subclass spells and what unlocks them (level.* or feature.* ids).</summary>
        public List<SubclassSpell> Spells;
    }

    public sealed class SubclassSpell
    {
        public List<string> Prerequisites = new List<string>();
        public string Spell;
    }

    /// <summary>
    /// level.* — one row of a class's level table (level.wizard-5) or a subclass's (Subclass set, fewer fields).
    /// </summary>
    public sealed class ClassLevel : Definition
    {
        public int Level;
        public string Class;
        public string Subclass;
        /// <summary>Ability Score Improvements gained so far (cumulative).</summary>
        public int? AbilityScoreBonuses;
        public int? ProfBonus;
        /// <summary>feature.* ids gained at this level.</summary>
        public List<string> Features = new List<string>();
        public LevelSpellcasting Spellcasting;
        public ClassSpecific ClassSpecific;
        public SubclassSpecific SubclassSpecific;
    }

    /// <summary>Spell slots per spell level at this class level. Warlock slots here are Pact Magic slots.</summary>
    public sealed class LevelSpellcasting
    {
        public int? CantripsKnown;
        public int? SpellsKnown;
        public int SpellSlotsLevel1, SpellSlotsLevel2, SpellSlotsLevel3, SpellSlotsLevel4, SpellSlotsLevel5;
        public int? SpellSlotsLevel6, SpellSlotsLevel7, SpellSlotsLevel8, SpellSlotsLevel9;

        /// <summary>Slots of one spell level (1–9).</summary>
        public int Slots(int spellLevel)
        {
            switch (spellLevel)
            {
                case 1: return SpellSlotsLevel1;
                case 2: return SpellSlotsLevel2;
                case 3: return SpellSlotsLevel3;
                case 4: return SpellSlotsLevel4;
                case 5: return SpellSlotsLevel5;
                case 6: return SpellSlotsLevel6 ?? 0;
                case 7: return SpellSlotsLevel7 ?? 0;
                case 8: return SpellSlotsLevel8 ?? 0;
                case 9: return SpellSlotsLevel9 ?? 0;
                default: throw new System.ArgumentOutOfRangeException(nameof(spellLevel));
            }
        }
    }

    /// <summary>The class-specific columns of a level table. Only the owning class's fields are set.</summary>
    public sealed class ClassSpecific
    {
        // Barbarian
        /// <summary>Null at level 20 (UnlimitedRages).</summary>
        public int? RageCount;
        public bool? UnlimitedRages;
        public int? RageDamageBonus;
        public int? BrutalCriticalDice;
        // Bard
        public int? BardicInspirationDie;
        public int? SongOfRestDie;
        public int? MagicalSecretsMax5, MagicalSecretsMax7, MagicalSecretsMax9;
        // Cleric
        public int? ChannelDivinityCharges;
        public double? DestroyUndeadCr;
        // Druid
        public double? WildShapeMaxCr;
        public bool? WildShapeSwim;
        public bool? WildShapeFly;
        // Fighter
        public int? ActionSurges;
        public int? IndomitableUses;
        public int? ExtraAttacks;
        // Monk
        public DiceSpec MartialArts;
        public int? KiPoints;
        public int? UnarmoredMovement;
        // Paladin
        public int? AuraRange;
        // Ranger
        public int? FavoredEnemies;
        public int? FavoredTerrain;
        // Rogue
        public DiceSpec SneakAttack;
        // Sorcerer
        public int? SorceryPoints;
        public int? MetamagicKnown;
        public List<SpellSlotCost> CreatingSpellSlots;
        // Warlock
        public int? InvocationsKnown;
        public int? MysticArcanumLevel6, MysticArcanumLevel7, MysticArcanumLevel8, MysticArcanumLevel9;
        // Wizard
        public int? ArcaneRecoveryLevels;
    }

    public sealed class SubclassSpecific
    {
        public int? AdditionalMagicalSecretsMaxLvl;
        public int? AuraRange;
    }

    /// <summary>{ "diceCount": 3, "diceValue": 6 } = 3d6.</summary>
    public sealed class DiceSpec
    {
        public int DiceCount;
        public int DiceValue;
        public override string ToString() => DiceCount + "d" + DiceValue;
    }

    public sealed class SpellSlotCost
    {
        public int SpellSlotLevel;
        public int SorceryPointCost;
    }

    /// <summary>feature.* — class and subclass features (characters/features/*.json).</summary>
    public sealed class ClassFeature : Definition
    {
        public string Class;
        public string Subclass;
        public int Level;
        /// <summary>The feature this is an option of (a Fighting Style, an Eldritch Invocation ...).</summary>
        public string Parent;
        public List<FeaturePrerequisite> Prerequisites = new List<FeaturePrerequisite>();
        public List<string> Description = new List<string>();
        /// <summary>The class or subclass whose rules this feature points to (class.bard for Spellcasting).</summary>
        public string Reference;
        public FeatureSpecific FeatureSpecific;
    }

    public sealed class FeaturePrerequisite
    {
        /// <summary>level, spell or feature.</summary>
        public string Type;
        public int? Level;
        public string Spell;
        public string Feature;
    }

    public sealed class FeatureSpecific
    {
        public Choice SubfeatureOptions;
        public Choice ExpertiseOptions;
        public TextChoice EnemyTypeOptions;
        public TextChoice TerrainTypeOptions;
        /// <summary>feature.* ids of the Eldritch Invocations.</summary>
        public List<string> Invocations;
    }

    /// <summary>race.* (characters/races.json).</summary>
    public sealed class Race : Definition
    {
        /// <summary>Walking speed in feet.</summary>
        public int Speed;
        public bool? HeavyArmorSpeedPenalty;
        public List<AbilityBonus> AbilityBonuses = new List<AbilityBonus>();
        public Choice AbilityBonusOptions;
        public string Age;
        /// <summary>Medium or Small.</summary>
        public string Size;
        public string SizeDescription;
        public List<string> Languages = new List<string>();
        public Choice LanguageOptions;
        public string LanguageDesc;
        public List<string> Traits = new List<string>();
        public List<string> Subraces = new List<string>();
    }

    /// <summary>subrace.* (characters/subraces.json).</summary>
    public sealed class Subrace : Definition
    {
        public string Race;
        public List<AbilityBonus> AbilityBonuses = new List<AbilityBonus>();
        public List<string> RacialTraits = new List<string>();
    }

    /// <summary>trait.* — racial traits (characters/traits.json).</summary>
    public sealed class RacialTrait : Definition
    {
        public List<string> Races = new List<string>();
        public List<string> Subraces = new List<string>();
        /// <summary>The trait this is an option of (each Draconic Ancestry).</summary>
        public string Parent;
        public List<string> Description = new List<string>();
        public List<string> Proficiencies = new List<string>();
        public Choice ProficiencyChoices;
        public Choice LanguageOptions;
        public TraitSpecific TraitSpecific;
    }

    public sealed class TraitSpecific
    {
        public Choice SubtraitOptions;
        public Choice SpellOptions;
        public string SpellcastingAbility;
        public List<TraitSpell> Spells;
        public string DamageType;
        public BreathWeapon BreathWeapon;
    }

    /// <summary>A spell a trait grants (tiefling Infernal Legacy).</summary>
    public sealed class TraitSpell
    {
        public int CharacterLevel;
        public string Spell;
        public int CastLevel;
        /// <summary>"at will", "once per long rest".</summary>
        public string Usage;
    }

    public sealed class BreathWeapon
    {
        public string Name;
        public string Description;
        public TraitArea AreaOfEffect;
        public Usage Usage;
        public TraitDc Dc;
        public List<LeveledDamage> Damage = new List<LeveledDamage>();
    }

    /// <summary>Area: Size is the length (line, cone) or radius in feet; WidthFt for lines.</summary>
    public sealed class TraitArea
    {
        public string Type;
        public int Size;
        public int? WidthFt;
    }

    public sealed class Usage
    {
        /// <summary>"per rest".</summary>
        public string Type;
        public int Times;
        /// <summary>What restores it: "short rest", "long rest".</summary>
        public List<string> Recharge = new List<string>();
    }

    public sealed class TraitDc
    {
        /// <summary>ability.* the save uses.</summary>
        public string DcType;
        /// <summary>none, half.</summary>
        public string SuccessType;
        /// <summary>ability.* the DC is based on.</summary>
        public string SourceAbility;
    }

    /// <summary>Damage that grows with character level: { "1": "2d6", "6": "3d6", ... }.</summary>
    public sealed class LeveledDamage
    {
        public string DamageType;
        public Dictionary<int, string> DamageAtCharacterLevel = new Dictionary<int, string>();

        /// <summary>The dice for a character of this level.</summary>
        public string DiceAt(int characterLevel)
        {
            string best = null;
            int bestLevel = int.MinValue;
            foreach (var kv in DamageAtCharacterLevel)
                if (kv.Key <= characterLevel && kv.Key > bestLevel) { best = kv.Value; bestLevel = kv.Key; }
            return best;
        }
    }

    /// <summary>background.* (characters/backgrounds.json).</summary>
    public sealed class Background : Definition
    {
        public List<string> StartingProficiencies = new List<string>();
        public Choice LanguageOptions;
        public List<StartingItem> StartingEquipment = new List<StartingItem>();
        public Cost StartingGold;
        public List<Choice> StartingEquipmentOptions = new List<Choice>();
        public BackgroundFeature Feature;
        public Choice PersonalityTraits;
        public Choice Ideals;
        public Choice Bonds;
        public Choice Flaws;
    }

    public sealed class BackgroundFeature
    {
        public string Name;
        public List<string> Description = new List<string>();
    }

    /// <summary>feat.* (characters/feats.json).</summary>
    public sealed class Feat : Definition
    {
        public List<ScorePrerequisite> Prerequisites = new List<ScorePrerequisite>();
        public List<string> Description = new List<string>();
    }

    /// <summary>proficiency.* (characters/proficiencies.json).</summary>
    public sealed class Proficiency : Definition
    {
        /// <summary>Armor, Weapons, Artisan's Tools, Gaming Sets, Musical Instruments, Other, Vehicles, Saving Throws, Skills.</summary>
        public string Type;
        public List<string> Classes = new List<string>();
        public List<string> Races = new List<string>();
        /// <summary>What it covers: a gear.*, category.*, skill.* or ability.* id.</summary>
        public string Reference;
    }
}
