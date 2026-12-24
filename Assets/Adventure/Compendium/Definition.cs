using System.Collections.Generic;
using Newtonsoft.Json;

namespace Adventure.Data
{
    /// <summary>
    /// One entry of the compendium (Compendium/**/*.json). The id is "kind.name" ("spell.fireball", "gear.longsword");
    /// the part before the dot says which C# type it is. Any string value shaped like an id is a reference to another
    /// entry and must resolve. C# fields are PascalCase, JSON keys the same name in camelCase.
    /// </summary>
    public abstract class Definition
    {
        public string Id;
        public string Name;

        /// <summary>The compendium file it came from, relative to the Compendium folder (set by the loader).</summary>
        [JsonIgnore] public string File;

        /// <summary>"spell" for "spell.fireball".</summary>
        public string Kind => KindOf(Id);

        public static string KindOf(string id)
        {
            int dot = id?.IndexOf('.') ?? -1;
            return dot > 0 ? id.Substring(0, dot) : "";
        }

        public override string ToString() => Name ?? Id;
    }

    /// <summary>A price or an amount of coins: { "quantity": 15, "unit": "gp" }.</summary>
    public sealed class Cost
    {
        public int Quantity;
        /// <summary>cp, sp, ep, gp or pp.</summary>
        public string Unit;

        /// <summary>Value in copper pieces (1 pp = 10 gp = 20 ep = 100 sp = 1000 cp).</summary>
        public long ToCopper()
        {
            switch (Unit)
            {
                case "cp": return Quantity;
                case "sp": return Quantity * 10L;
                case "ep": return Quantity * 50L;
                case "gp": return Quantity * 100L;
                case "pp": return Quantity * 1000L;
                default: throw new System.FormatException("Unknown coin '" + Unit + "'");
            }
        }

        public override string ToString() => Quantity + " " + Unit;
    }

    /// <summary>An amount of time: { "amount": 1, "unit": "action" }, { "amount": 10, "unit": "minute" }.
    /// Units: action, bonus-action, reaction, round, minute, hour, day.</summary>
    public sealed class TimeAmount
    {
        public int Amount;
        public string Unit;
        public override string ToString() => Amount + " " + Unit;
    }

    /// <summary>
    /// An area of effect in feet. Type: sphere, cube, cylinder, line, cone. Size = radius (sphere, cylinder),
    /// side (cube) or length (line, cone). WidthFt for lines, HeightFt for cylinders.
    /// </summary>
    public sealed class AreaOfEffect
    {
        public string Type;
        public int Size;
        public int? WidthFt;
        public int? HeightFt;
    }

    /// <summary>"Choose N from ..." as stored in the compendium (5e-bits option sets).</summary>
    public sealed class Choice
    {
        public string Description;
        public int Choose;
        /// <summary>What is chosen: equipment, proficiencies, languages, feature, spell, ideals ...</summary>
        public string Type;
        public OptionSet From;
    }

    public sealed class OptionSet
    {
        /// <summary>options_array (pick from Options), equipment_category (any gear in EquipmentCategory),
        /// resource_list (any entry of Collection, e.g. all languages).</summary>
        public string OptionSetType;
        public List<Option> Options;
        /// <summary>A category.* id (equipment_category sets).</summary>
        public string EquipmentCategory;
        /// <summary>Kind of entries to choose from (resource_list sets).</summary>
        public string Collection;
    }

    /// <summary>
    /// One option. Which fields are set depends on OptionType:
    /// reference (Item), counted_reference (Count + Of, optional Prerequisites), choice (Choice, a nested choice),
    /// multiple (Items, all of them), string (Text), ideal (Description + Alignments),
    /// ability_bonus (AbilityScore + Bonus), score_prerequisite (AbilityScore + MinimumScore).
    /// </summary>
    public sealed class Option
    {
        public string OptionType;
        public string Item;
        public int? Count;
        public string Of;
        public List<OptionPrerequisite> Prerequisites;
        public Choice Choice;
        public List<Option> Items;
        [JsonProperty("string")] public string Text;
        public string Description;
        public List<string> Alignments;
        public string AbilityScore;
        public int? Bonus;
        public int? MinimumScore;
    }

    public sealed class OptionPrerequisite
    {
        /// <summary>"proficiency".</summary>
        public string Type;
        public string Proficiency;
    }

    /// <summary>A choice whose options are plain text (favored enemy types, favored terrains).</summary>
    public sealed class TextChoice
    {
        public string Description;
        public int Choose;
        public string Type;
        public TextOptionSet From;
    }

    public sealed class TextOptionSet
    {
        public string OptionSetType;
        public List<string> Options = new List<string>();
    }

    /// <summary>"Ability score of at least N": { "abilityScore": "ability.str", "minimumScore": 13 }.</summary>
    public sealed class ScorePrerequisite
    {
        public string AbilityScore;
        public int MinimumScore;
    }

    /// <summary>{ "abilityScore": "ability.con", "bonus": 2 }.</summary>
    public sealed class AbilityBonus
    {
        public string AbilityScore;
        public int Bonus;
    }

    /// <summary>A fixed item in a starting kit: { "equipment": "gear.explorers-pack", "quantity": 1 }.</summary>
    public sealed class StartingItem
    {
        public string Equipment;
        public int Quantity;
    }
}
