using System.Collections.Generic;

namespace Adventure.Characters
{
    /// <summary>
    /// Numbers the SRD 5.1 does not contain. The compendium has no ability score generation and no starting gold by
    /// class, so these are the game's own settings: change them here.
    /// </summary>
    public static class BuilderNumbers
    {
        public static readonly int[] StandardArray = { 15, 14, 13, 12, 10, 8 };

        public const int PointBuyBudget = 27, PointBuyMin = 8, PointBuyMax = 15;
        /// <summary>Cost of a score from 8 to 15 (index 0 = 8).</summary>
        static readonly int[] PointCosts = { 0, 1, 2, 3, 4, 5, 7, 9 };
        public static int PointCost(int score) => PointCosts[score - PointBuyMin];

        public const int CustomMin = 3, CustomMax = 18;
        /// <summary>Highest score a character can have at creation, racial bonuses included.</summary>
        public const int ScoreCap = 20;

        /// <summary>Starting gold (gp) for players who buy their own gear: our own flat numbers, not a rulebook table.</summary>
        public static readonly IReadOnlyDictionary<string, int> StartingGold = new Dictionary<string, int>
        {
            ["class.barbarian"] = 75, ["class.bard"] = 125, ["class.cleric"] = 125, ["class.druid"] = 75,
            ["class.fighter"] = 150, ["class.monk"] = 25, ["class.paladin"] = 150, ["class.ranger"] = 150,
            ["class.rogue"] = 100, ["class.sorcerer"] = 75, ["class.warlock"] = 100, ["class.wizard"] = 100,
        };
        /// <summary>For classes missing above (homebrew).</summary>
        public const int DefaultStartingGold = 100;

        /// <summary>Pounds a character can carry for each point of Strength (this one is in the SRD).</summary>
        public const int CarryPerStrength = 15;
    }
}
