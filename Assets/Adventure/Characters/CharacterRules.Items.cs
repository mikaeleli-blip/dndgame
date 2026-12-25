using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // What can be carried, bought and sold while playing: all gear, and the potions of healing.
    public sealed partial class CharacterRules
    {
        static bool IsItem(Definition def) => def is Gear || IsPotion(def);

        /// <summary>A potion that heals; the other magic items are not in the game yet.</summary>
        public static bool IsPotion(Definition def) => def is MagicItem m && m.Category == "potion" && m.HealingDice != null;

        List<Definition> stock;
        /// <summary>Everything that can be bought or taken: weapons, armor, potions, adventuring gear, tools, then animals and vehicles.</summary>
        public IReadOnlyList<Definition> Stock() => stock ?? (stock = Shop().Cast<Definition>()
            .Concat(Data.MagicItems.Where(IsPotion).OrderBy(m => DiceText.Parse(m.HealingDice).Flat))
            .OrderBy(d => Array.IndexOf(StockOrder, KindOfItem(d.Id))).ToList()); // OrderBy keeps the order within a kind

        public static readonly string[] StockOrder = { "weapon", "armor", "potion", "adventuring-gear", "tools", "mounts-and-vehicles" };

        /// <summary>One of StockOrder.</summary>
        public string KindOfItem(string id) => Data.Find(id) is Gear g ? g.Category : "potion";

        /// <summary>How many come for the price: 20 arrows, 1 sword.</summary>
        public int BundleOf(string id) => Math.Max(1, (Data.Find(id) as Gear)?.BundleSize ?? 1);

        /// <summary>In copper, for one bundle. Null = not for sale.</summary>
        public long? PriceOf(string id)
        {
            var def = Data.Find(id);
            if (def is Gear g) return IsForSale(g) ? g.Cost.ToCopper() : (long?)null;
            return IsPotion(def) && def is MagicItem m && m.Cost != null && Array.IndexOf(Coins, m.Cost.Unit) >= 0 ? m.Cost.ToCopper() : (long?)null;
        }

        /// <summary>In copper, for so many pieces, rounded down.</summary>
        public long WorthOf(string id, int pieces) => (PriceOf(id) ?? 0) * pieces / BundleOf(id);

        /// <summary>Of one piece; a pack weighs what its contents weigh. Null when unknown.</summary>
        double? PieceWeight(string id)
        {
            var def = Data.Find(id);
            if (def is MagicItem m) return m.WeightLb;
            if (!(def is Gear g)) return null;
            if (g.WeightLb is double w) return w / BundleOf(id);
            return Safe(g.Contents).Count == 0 ? null : g.Contents.Aggregate((double?)0, (sum, i) => sum + PieceWeight(i.GearId) * i.Quantity);
        }

        /// <summary>Why this character never wears it (druids and metal), or null.</summary>
        public string WhyNotWorn(CharacterDraft d, string id) => Data.Find(d.ClassId) is CharacterClass c && c.ArmorRestriction != null
            && Data.Find(id) is Gear g && g.IsArmor && !Exceptions.NonMetalArmor.Contains(id) ? c.ArmorRestriction : null;

        /// <summary>A worn piece that is a shield, and not body armor.</summary>
        public bool IsShield(string id) => Data.Find(id) is Gear g && IsShield(g);
    }
}
