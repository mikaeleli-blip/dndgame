using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Ability scores and buying gear.
    public sealed partial class CharacterRules
    {
        // ---------- Ability scores ----------
        /// <summary>Switch method. Clears the scores (PointBuy starts at 8s, Custom at 10s); keeps earlier dice rolls.</summary>
        public void SetAbilityMethod(CharacterDraft d, AbilityMethod method)
        {
            d.AbilityMethod = method;
            d.BaseScores = new Dictionary<string, int>();
            if (method == AbilityMethod.PointBuy || method == AbilityMethod.Custom)
                foreach (var a in Data.Abilities) d.BaseScores[a.Id] = method == AbilityMethod.PointBuy ? BuilderNumbers.PointBuyMin : 10;
            Prune(d);
        }

        /// <summary>Roll 4d6 six times (die returns 1–6) and clear the assigned scores. Also switches the method to Roll.</summary>
        public void RollAbilities(CharacterDraft d, Func<int> die)
        {
            if (die == null) throw new ArgumentNullException(nameof(die));
            var rolls = new List<int[]>();
            for (int i = 0; i < 6; i++)
            {
                var dice = new int[4];
                for (int j = 0; j < 4; j++)
                {
                    dice[j] = die();
                    if (dice[j] < 1 || dice[j] > 6) throw new ArgumentOutOfRangeException(nameof(die), dice[j], "A d6 face must be between 1 and 6.");
                }
                rolls.Add(dice);
            }
            d.AbilityMethod = AbilityMethod.Roll;
            d.Rolls = rolls;
            d.BaseScores = new Dictionary<string, int>();
            Prune(d);
        }

        /// <summary>The six values to hand out (StandardArray, or Rolls with the lowest die dropped), highest first; empty for the other methods.</summary>
        public IReadOnlyList<int> ScorePool(CharacterDraft d)
        {
            if (d.AbilityMethod == AbilityMethod.StandardArray) return BuilderNumbers.StandardArray;
            if (d.AbilityMethod != AbilityMethod.Roll || !RollsOk(d)) return Array.Empty<int>();
            return d.Rolls.Select(r => r.Sum() - r.Min()).OrderByDescending(v => v).ToList();
        }

        static bool RollsOk(CharacterDraft d) =>
            d.Rolls != null && d.Rolls.Count == 6 && d.Rolls.All(r => r != null && r.Length == 4 && r.All(f => f >= 1 && f <= 6));

        static bool UsesPool(CharacterDraft d) => d.AbilityMethod == AbilityMethod.StandardArray || d.AbilityMethod == AbilityMethod.Roll;

        /// <summary>
        /// Set a base score; null clears it. From a pool: when the value's copies are all used, it swaps with the ability
        /// that has it. PointBuy/Custom: refuses values out of range or over budget. Returns true when the draft changed.
        /// </summary>
        public bool SetScore(CharacterDraft d, string abilityId, int? value)
        {
            if (!(Data.Find(abilityId) is Ability)) return false;
            if (d.BaseScores == null) d.BaseScores = new Dictionary<string, int>();
            var scores = d.BaseScores;
            int? old = scores.TryGetValue(abilityId, out int current) ? current : (int?)null;
            if (old == value) return false;

            if (value is int v)
            {
                if (UsesPool(d))
                {
                    int copies = ScorePool(d).Count(p => p == v);
                    if (copies == 0) return false;
                    var holders = scores.Where(s => s.Key != abilityId && s.Value == v).Select(s => s.Key).ToList();
                    if (holders.Count >= copies)
                    {
                        if (old is int back) scores[holders[0]] = back;
                        else scores.Remove(holders[0]);
                    }
                }
                else if (d.AbilityMethod == AbilityMethod.PointBuy)
                {
                    if (v < BuilderNumbers.PointBuyMin || v > BuilderNumbers.PointBuyMax) return false;
                    int cost = BuilderNumbers.PointCost(v) - PointCost(old);
                    if (cost > 0 && cost > PointsLeft(d)) return false;
                }
                else if (v < BuilderNumbers.CustomMin || v > BuilderNumbers.CustomMax) return false;
                scores[abilityId] = v;
            }
            else scores.Remove(abilityId);
            Prune(d);
            return true;
        }

        static int PointCost(int? score) => score is int s
            ? BuilderNumbers.PointCost(Math.Min(BuilderNumbers.PointBuyMax, Math.Max(BuilderNumbers.PointBuyMin, s))) : 0;

        /// <summary>Point-buy points not spent yet; 0 for the other methods.</summary>
        public int PointsLeft(CharacterDraft d) => d.AbilityMethod != AbilityMethod.PointBuy ? 0
            : BuilderNumbers.PointBuyBudget - (d.BaseScores == null ? 0 : d.BaseScores.Values.Sum(v => PointCost(v)));

        // ---------- Buying gear ----------
        /// <summary>Choices and purchases of the other mode are kept (and ignored), so switching back loses nothing.</summary>
        public void SetEquipmentMode(CharacterDraft d, EquipmentMode mode)
        {
            if (!d.Started) d.EquipmentMode = mode;
            Prune(d);
        }

        /// <summary>In gp; 0 without a class.</summary>
        public int StartingGold(CharacterDraft d) => !(Data.Find(d.ClassId) is CharacterClass) ? 0
            : BuilderNumbers.StartingGold.TryGetValue(d.ClassId, out int gold) ? gold : BuilderNumbers.DefaultStartingGold;

        /// <summary>Copper left to spend (Gold mode).</summary>
        public long CopperLeft(CharacterDraft d)
        {
            long left = StartingGold(d) * 100L;
            if (d.Purchases != null)
                foreach (var p in d.Purchases)
                    if (p.Value > 0 && Data.Find(p.Key) is Gear g && IsForSale(g)) left -= g.Cost.ToCopper() * p.Value;
            return left;
        }

        static bool IsForSale(Gear g) => g?.Cost != null && Array.IndexOf(Coins, g.Cost.Unit) >= 0 && g.VehicleCategory != "Waterborne Vehicles";
        static readonly string[] Coins = { "cp", "sp", "ep", "gp", "pp" };

        List<Gear> shop;
        /// <summary>Gear that can be bought: has a price; no ships, sorted by category then name.</summary>
        public IReadOnlyList<Gear> Shop() => shop ?? (shop = Data.Gear.Where(IsForSale)
            .OrderBy(g => g.Category, StringComparer.Ordinal).ThenBy(g => g.Name, StringComparer.OrdinalIgnoreCase).ToList());

        /// <summary>Buy (+1) or return (−1). False when it costs too much or there is none to return.</summary>
        public bool Buy(CharacterDraft d, string gearId, int change)
        {
            if (change == 0 || d.Started || !(Data.Find(gearId) is Gear g) || !IsForSale(g)) return false;
            if (d.Purchases == null) d.Purchases = new Dictionary<string, int>();
            d.Purchases.TryGetValue(gearId, out int have);
            long now = (long)Math.Max(0, have) + change;
            if (now < 0 || now > int.MaxValue || (change > 0 && g.Cost.ToCopper() * change > CopperLeft(d))) return false;
            if (now == 0) d.Purchases.Remove(gearId);
            else d.Purchases[gearId] = (int)now;
            Prune(d);
            return true;
        }
    }
}
