using System.Collections.Generic;

namespace Adventure.Characters.UI
{
    /// <summary>What each class uses its abilities for, most important first; our own words (rules: D&amp;D 5e 2014, SRD 5.1).
    /// "{spells}" becomes the save DC and attack bonus. The slide adds the saving throws, and makes a list for other classes.</summary>
    internal static class AbilitiesWords
    {
        const string Life = "Hit points.", Focus = "Hit points, and keeping a spell going when you are hurt.",
            Quick = "Armor Class and initiative.", Unarmored = "Armor Class and initiative. You wear no armor.";

        public static IReadOnlyList<(string ability, string words)> Of(string classId) => Lines.TryGetValue(classId ?? "", out var list) ? list : null;

        static readonly Dictionary<string, (string, string)[]> Lines = new Dictionary<string, (string, string)[]>
        {
            ["class.barbarian"] = new[] { ("ability.str", "Your attacks and damage, and what rage makes stronger."), ("ability.con", "Hit points, and Armor Class when you wear no armor."), ("ability.dex", Quick) },
            ["class.bard"] = new[] { ("ability.cha", "{spells}"), ("ability.dex", Quick + " Attacks with light blades and bows."), ("ability.con", Focus) },
            ["class.cleric"] = new[] { ("ability.wis", "{spells}"), ("ability.con", Focus), ("ability.str", "Attacks with a mace or hammer, and the heaviest armor.") },
            ["class.druid"] = new[] { ("ability.wis", "{spells}"), ("ability.con", Focus), ("ability.dex", Quick) },
            ["class.fighter"] = new[] { ("ability.str", "Attacks and damage in melee, and heavy armor."), ("ability.dex", "The other way to fight: bows and light blades. Also initiative."), ("ability.con", Life) },
            ["class.monk"] = new[] { ("ability.dex", "Your attacks and damage, Armor Class and initiative."), ("ability.wis", "Armor Class, as you wear no armor."), ("ability.con", Life) },
            ["class.paladin"] = new[] { ("ability.str", "Your attacks and damage, and heavy armor."), ("ability.cha", "Your sense for good and evil, and spells from level 2."), ("ability.con", Life) },
            ["class.ranger"] = new[] { ("ability.dex", "Attacks with bows and light blades, Armor Class and initiative."), ("ability.wis", "Perception and survival, and spells from level 2."), ("ability.con", Life) },
            ["class.rogue"] = new[] { ("ability.dex", "Your attacks and damage, stealth, locks, Armor Class and initiative."), ("ability.con", Life), ("ability.int", "Investigation: traps, clues and hidden doors.") },
            ["class.sorcerer"] = new[] { ("ability.cha", "{spells}"), ("ability.con", Focus), ("ability.dex", Unarmored) },
            ["class.warlock"] = new[] { ("ability.cha", "{spells}"), ("ability.con", Focus), ("ability.dex", Quick) },
            ["class.wizard"] = new[] { ("ability.int", "{spells}"), ("ability.dex", Unarmored), ("ability.con", Focus) },
        };
    }
}
