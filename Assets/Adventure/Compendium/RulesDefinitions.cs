using System.Collections.Generic;

namespace Adventure.Data
{
    /// <summary>ability.* — the six ability scores (rules/abilities.json).</summary>
    public sealed class Ability : Definition
    {
        public string FullName;
        public List<string> Description = new List<string>();
        /// <summary>skill.* ids that use this ability.</summary>
        public List<string> Skills = new List<string>();
    }

    /// <summary>skill.* (rules/skills.json).</summary>
    public sealed class Skill : Definition
    {
        public List<string> Description = new List<string>();
        /// <summary>ability.* id.</summary>
        public string AbilityScore;
    }

    /// <summary>condition.* (rules/conditions.json).</summary>
    public sealed class Condition : Definition
    {
        public List<string> Description = new List<string>();
    }

    /// <summary>damage.* — damage types (rules/damage-types.json).</summary>
    public sealed class DamageType : Definition
    {
        public List<string> Description = new List<string>();
    }

    /// <summary>school.* — schools of magic (spells/schools.json).</summary>
    public sealed class MagicSchool : Definition
    {
        public string Description;
    }

    /// <summary>property.* — weapon properties (equipment/properties.json).</summary>
    public sealed class WeaponProperty : Definition
    {
        public List<string> Description = new List<string>();
    }

    /// <summary>alignment.* (characters/alignments.json).</summary>
    public sealed class Alignment : Definition
    {
        public string Abbreviation;
        public string Description;
    }

    /// <summary>language.* (characters/languages.json).</summary>
    public sealed class Language : Definition
    {
        /// <summary>Standard or Exotic.</summary>
        public string Type;
        public List<string> TypicalSpeakers = new List<string>();
        public string Script;
        public string Description;
    }

    /// <summary>category.* — named groups of gear used by choices ("any martial melee weapon") (characters/gear-choices.json).</summary>
    public sealed class GearCategory : Definition
    {
        public List<string> GearIds = new List<string>();
    }

    /// <summary>spell.* (spells/level-N.json).</summary>
    public sealed class Spell : Definition
    {
        /// <summary>0 = cantrip.</summary>
        public int Level;
        public string SchoolId;
        public List<string> ClassIds = new List<string>();
        public List<string> SubclassIds = new List<string>();
        /// <summary>As written: "1 action", "1 bonus action", "1 reaction", "10 minutes".</summary>
        public string CastingTime;
        /// <summary>CastingTime as data (units action, bonus-action, reaction, minute, hour). Plant Growth's
        /// "1 action or 8 hours" gives the first.</summary>
        public TimeAmount Casting;
        /// <summary>The reaction's trigger, for reaction spells.</summary>
        public string ReactionTrigger;
        /// <summary>As written: "150 feet", "Self", "Touch".</summary>
        public string Range;
        /// <summary>self, touch, ranged (distance in RangeFt), sight, unlimited or special.</summary>
        public string RangeKind;
        /// <summary>Range in feet, for ranged spells (1 mile = 5280).</summary>
        public int? RangeFt;
        /// <summary>The spell's area (from a "Self (15-foot cone)" range or the 5e-bits area checked against the
        /// text). Null when there is no single area: walls with several shapes, size limits, square-foot areas.</summary>
        public AreaOfEffect AreaOfEffect;
        /// <summary>How many such areas, when more than one (Meteor Swarm 4 spheres, Fire Storm up to 10 cubes).</summary>
        public int? AreaCount;
        /// <summary>"V", "S", "M".</summary>
        public List<string> Components = new List<string>();
        public string Material;
        /// <summary>The value the material text names ("diamonds worth 300 gp"); a minimum where it says
        /// "at least". Null without a price, or with several prices or a price per creature or item.</summary>
        public Cost MaterialCost;
        /// <summary>The material text says the spell consumes the material (or its costly part).</summary>
        public bool MaterialConsumed;
        public bool Ritual;
        public bool Concentration;
        /// <summary>As written: "Instantaneous", "Up to 1 minute".</summary>
        public string Duration;
        /// <summary>instantaneous, timed (see DurationTime), until-dispelled, until-dispelled-or-triggered or special.</summary>
        public string DurationKind;
        /// <summary>Maximum duration of a timed spell (units round, minute, hour, day).</summary>
        public TimeAmount DurationTime;
        /// <summary>"melee" / "ranged" spell attacks.</summary>
        public List<string> AttackTypes = new List<string>();
        public List<string> SaveAbilityIds = new List<string>();
        /// <summary>What a successful save does: none (no effect), half (half damage) or other (see the text).
        /// Null for spells without a save, or where the text has several.</summary>
        public string SaveSuccess;
        public List<string> DamageTypeIds = new List<string>();
        /// <summary>Fixed damage rolls in the text, one per damage type dealt together (Ice Storm: bludgeoning and
        /// cold). Includes conditional and self damage (Dimension Door, Teleport mishaps). Empty where the type is
        /// a choice or the damage varies by option; the description is the authority.</summary>
        public List<SpellDamage> Damage = new List<SpellDamage>();
        /// <summary>Hit points regained.</summary>
        public SpellHitPoints Healing;
        /// <summary>Temporary hit points gained (False Life).</summary>
        public SpellHitPoints TemporaryHitPoints;
        /// <summary>Hit point maximum and current hit points both increase (Aid, Heroes' Feast).</summary>
        public SpellHitPoints HitPointMaximumIncrease;
        public List<string> Description = new List<string>();
        public List<string> HigherLevels = new List<string>();

        public bool IsCantrip => Level == 0;
        public bool HasComponent(string c) => Components.Contains(c);
    }

    /// <summary>
    /// Damage of one type a spell deals. Dice strings like "8d6", "10d6 + 40", "20" (flat) or "1d8 + MOD"
    /// (MOD = the caster's spellcasting ability modifier). A level missing from a table uses the nearest lower key.
    /// </summary>
    public sealed class SpellDamage
    {
        /// <summary>damage.* id.</summary>
        public string TypeId;
        /// <summary>Dice by spell slot level: every level from the spell's own to 9 when it scales.</summary>
        public Dictionary<int, string> AtSlotLevel;
        /// <summary>Cantrips: dice by character level (1, 5, 11, 17).</summary>
        public Dictionary<int, string> AtCharacterLevel;
        /// <summary>Separate darts, rays or beams, each dealing the dice and aimed on its own (Magic Missile,
        /// Scorching Ray, Eldritch Blast). Same keys as the dice table. Null = one.</summary>
        public Dictionary<int, int> Instances;
    }

    /// <summary>Hit points by slot level: { "1": "1d8 + MOD" } (MOD = spellcasting ability modifier).</summary>
    public sealed class SpellHitPoints
    {
        public Dictionary<int, string> AtSlotLevel = new Dictionary<int, string>();
        /// <summary>The amount is a total divided among the targets (Mass Heal), not per target.</summary>
        public bool Pool;
    }
}
