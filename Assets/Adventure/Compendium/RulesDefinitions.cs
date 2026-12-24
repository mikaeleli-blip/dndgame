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
        /// <summary>The reaction's trigger, for reaction spells.</summary>
        public string ReactionTrigger;
        /// <summary>As written: "150 feet", "Self", "Touch".</summary>
        public string Range;
        /// <summary>"V", "S", "M".</summary>
        public List<string> Components = new List<string>();
        public string Material;
        public bool Ritual;
        public bool Concentration;
        /// <summary>As written: "Instantaneous", "Up to 1 minute".</summary>
        public string Duration;
        /// <summary>"melee" / "ranged" spell attacks.</summary>
        public List<string> AttackTypes = new List<string>();
        public List<string> SaveAbilityIds = new List<string>();
        public List<string> DamageTypeIds = new List<string>();
        public List<string> Description = new List<string>();
        public List<string> HigherLevels = new List<string>();

        public bool IsCantrip => Level == 0;
        public bool HasComponent(string c) => Components.Contains(c);
    }
}
