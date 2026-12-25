using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>
    /// One kind of thing that can be carried. Its id is a gear.* or item.* id; where the magic item leaves something open the
    /// id says what it is, after a bar: "item.weapon-1|gear.longsword", "item.spell-scroll-3rd|spell.fireball".
    /// </summary>
    public sealed class ItemInfo
    {
        public string Id, Name;
        /// <summary>One of CharacterRules.StockOrder.</summary>
        public string Kind;
        /// <summary>Null for ordinary gear.</summary>
        public MagicItem Magic;
        /// <summary>The gear itself, or the weapon, armor or ammunition a magic item is made from. May be null.</summary>
        public Gear Base;
        /// <summary>For spell scrolls.</summary>
        public Spell Spell;

        public bool IsWeapon => Base != null && Base.IsWeapon;
        public bool NeedsAttunement => Magic != null && Magic.RequiresAttunement;
        public bool Is(string magicId) => Magic?.Id == magicId;
    }

    // What can be carried: gear and magic items. How it is worn and used is in CharacterSession.
    public sealed partial class CharacterRules
    {
        public static readonly string[] StockOrder = { "weapon", "armor", "potion", "magic", "adventuring-gear", "tools", "mounts-and-vehicles" };

        /// <summary>For the tests: magic items that the code knows by name.</summary>
        public static IEnumerable<string> ItemsByName => Exceptions.ItemsByName;

        // ---------- Ids ----------
        readonly Dictionary<string, ItemInfo> items = new Dictionary<string, ItemInfo>();

        /// <summary>Null for an id that cannot be carried: unknown, or a magic item that is not said precisely enough (see Forms).</summary>
        public ItemInfo Item(string id)
        {
            if (id == null) return null;
            if (!items.TryGetValue(id, out var item)) items[id] = item = MakeItem(id);
            return item;
        }

        ItemInfo MakeItem(string id)
        {
            int bar = id.IndexOf('|');
            string of = bar < 0 ? null : id.Substring(bar + 1);
            var def = Data.Find(bar < 0 ? id : id.Substring(0, bar));
            if (def is Gear gear) return of != null ? null : new ItemInfo { Id = id, Name = gear.Name, Kind = gear.Category, Base = gear };
            if (!(def is MagicItem m) || m.VariantIds.Count > 0) return null;
            var item = new ItemInfo { Id = id, Name = m.Name, Magic = m, Kind = KindOf(m) };
            if (m.Category == "scroll")
            {
                item.Spell = Data.Find(of) as Spell;
                if (item.Spell == null || item.Spell.Level != m.SpellLevel) return null;
                item.Name = "Scroll of " + item.Spell.Name;
                return item;
            }
            var bases = BasesOf(m);
            if (of != null && !bases.Contains(of) || of == null && bases.Count > 1) return null;
            if (bases.Count == 0) return item;
            item.Base = (Gear)Data.Find(of ?? bases[0]);
            // "Weapon, +1" → "Longsword +1"; "Flame Tongue" → "Flame Tongue (longsword)".
            var plus = Regex.Match(m.Name, @", (\+\d)$");
            if (plus.Success) item.Name = Natural(item.Base.Name) + " " + plus.Groups[1].Value;
            else if (bases.Count > 1) item.Name = m.Name + " (" + Natural(item.Base.Name).ToLowerInvariant() + ")";
            return item;
        }

        static string KindOf(MagicItem m) => m.Category == "weapon" || m.Category == "armor" ? m.Category : m.Category == "ammunition" ? "adventuring-gear"
            : m.Category == "potion" || m.Category == "scroll" || m.Consumable && m.Charges == null ? "potion" : "magic";

        /// <summary>"Crossbow, light" → "Light crossbow".</summary>
        static string Natural(string name)
        {
            int comma = name.IndexOf(", ", StringComparison.Ordinal);
            return comma < 0 ? name : char.ToUpperInvariant(name[comma + 2]) + name.Substring(comma + 3) + " " + name.Substring(0, comma).ToLowerInvariant();
        }

        static readonly string[] Swords = { "gear.longsword", "gear.shortsword", "gear.greatsword", "gear.rapier", "gear.scimitar" }, Axes = { "gear.battleaxe", "gear.greataxe", "gear.handaxe" };

        /// <summary>The gear a magic weapon, armor, shield, ammunition or staff can be made from.</summary>
        List<string> BasesOf(MagicItem m)
        {
            IEnumerable<string> Where(Func<Gear, bool> test) => Data.Gear.Where(test).Select(g => g.Id);
            if (m.Category == "staff") return m.Description.Any(t => t.Contains("quarterstaff")) ? new List<string> { "gear.quarterstaff" } : new List<string>();
            if (m.Id == "item.rod-of-lordly-might") return new List<string> { "gear.mace" };
            switch (m.BaseType)
            {
                case null: return new List<string>();
                case "any": return Where(g => g.IsWeapon).ToList();
                case "any sword": return Swords.ToList();
                case "any sword that deals slashing damage": return Swords.Where(id => (Data.Find(id) as Gear)?.Damage?.TypeId == "damage.slashing").ToList();
                case "any axe": return Axes.ToList();
                case "any axe or sword": return Axes.Concat(Swords).ToList();
                case "any ammunition": return Where(g => g.GearCategory == "Ammunition").ToList();
                case "light, medium, or heavy": return Where(g => g.IsArmor && !IsShield(g)).ToList();
                case "medium or heavy, but not hide": return Where(g => (g.ArmorCategory == "Medium" || g.ArmorCategory == "Heavy") && g.Id != "gear.hide-armor").ToList();
                default: return Where(g => (g.IsWeapon || g.IsArmor || g.GearCategory == "Ammunition") && g.Name.StartsWith(m.BaseType, StringComparison.OrdinalIgnoreCase)).Take(1).ToList();
            }
        }

        /// <summary>Every precise id of a gear.* or item.* id, for loot: all swords a Flame Tongue can be, all spells of a scroll's level.</summary>
        public IReadOnlyList<string> Forms(string id)
        {
            if (Item(id) != null) return new[] { id };
            if (!(Data.Find(id) is MagicItem m)) return Array.Empty<string>();
            if (m.VariantIds.Count > 0) return m.VariantIds.SelectMany(Forms).ToList();
            return (m.Category == "scroll" ? Data.Spells.Where(s => s.Level == m.SpellLevel).Select(s => s.Id) : BasesOf(m)).Select(x => id + "|" + x).ToList();
        }

        List<Definition> stock;
        /// <summary>Everything there is to find or buy, by kind. Not every id can be carried as it is: ask Forms.</summary>
        public IReadOnlyList<Definition> Stock() => stock ?? (stock = Shop().Cast<Definition>().Concat(Data.MagicItems.Where(m => m.VariantIds.Count == 0))
            .OrderBy(d => Array.IndexOf(StockOrder, KindOfItem(d.Id))).ToList()); // OrderBy keeps the order within a kind

        /// <summary>One of StockOrder.</summary>
        public string KindOfItem(string id) => Item(id)?.Kind ?? (Data.Find(id) is MagicItem m ? KindOf(m) : "adventuring-gear");

        /// <summary>The compendium id whose picture shows it; magic items have none of their own.</summary>
        public string IconOf(string id)
        {
            var item = Item(id);
            if (item?.Magic == null && Data.Find(id) is MagicItem open) item = new ItemInfo { Magic = open, Kind = KindOf(open), Base = Data.Find(BasesOf(open).FirstOrDefault()) as Gear };
            if (item?.Magic == null) return id;
            if (item.Base != null && item.Magic.Category != "staff") return item.Base.Id;
            string name = item.Magic.Id;
            foreach (var (word, gear) in Pictures) if (name.Contains(word)) return "gear." + gear;
            return "gear." + (item.Magic.Category == "potion" ? "antitoxin-vial" : "crystal");
        }

        static readonly (string word, string gear)[] Pictures =
        {
            ("scroll", "case-map-or-scroll"), ("wand", "wand"), ("staff", "staff"), ("rod", "rod"), ("ring-", "signet-ring"), ("oil", "oil-flask"), ("potion", "antitoxin-vial"), ("philter", "vial"),
            ("cloak", "robes"), ("cape", "robes"), ("robe", "robes"), ("mantle", "robes"), ("wings", "robes"), ("boots", "clothes-travelers"), ("slippers", "clothes-travelers"), ("gloves", "clothes-fine"), ("gauntlets", "clothes-fine"),
            ("belt", "clothes-fine"), ("bracers", "clothes-fine"), ("hat", "clothes-costume"), ("helm", "clothes-costume"), ("headband", "clothes-costume"), ("circlet", "clothes-costume"),
            ("amulet", "amulet"), ("necklace", "amulet"), ("medallion", "amulet"), ("periapt", "amulet"), ("scarab", "amulet"), ("talisman", "amulet"), ("brooch", "amulet"), ("bag", "pouch"), ("haversack", "backpack"),
            ("manual", "book"), ("tome", "book"), ("deck", "playing-card-set"), ("horn", "horn"), ("pipes", "pan-flute"), ("orb", "orb"), ("ball", "orb"), ("lantern", "lantern-hooded"), ("rope", "rope-silk-50-feet"),
            ("bottle", "bottle-glass"), ("flask", "flask-or-tankard"), ("decanter", "jug-or-pitcher"), ("candle", "candle"), ("mirror", "mirror-steel"), ("goggles", "magnifying-glass"), ("eyes", "magnifying-glass"),
            ("figurine", "totem"), ("dust", "little-bag-of-sand"), ("chime", "bell"), ("censer", "censer"), ("ointment", "healers-kit"), ("glue", "vial"), ("solvent", "vial"), ("shackles", "manacles"), ("quiver", "quiver"),
            ("horseshoes", "totem"), ("fan", "clothes-fine"), ("beans", "pouch"),
        };

        // ---------- Price and weight ----------
        /// <summary>How many come for the price: 20 arrows, 1 sword.</summary>
        public int BundleOf(string id) => Item(id)?.Magic != null ? 1 : Math.Max(1, (Data.Find(id) as Gear)?.BundleSize ?? 1);

        /// <summary>In copper, for one bundle. Null = not for sale: nearly all magic items.</summary>
        public long? PriceOf(string id)
        {
            var item = Item(id);
            if (item == null) return null;
            if (item.Magic == null) return IsForSale(item.Base) ? item.Base.Cost.ToCopper() : (long?)null;
            var cost = item.Magic.Cost;
            return cost != null && Array.IndexOf(Coins, cost.Unit) >= 0 ? cost.ToCopper() : (long?)null;
        }

        /// <summary>In copper, for so many pieces, rounded down.</summary>
        public long WorthOf(string id, int pieces) => (PriceOf(id) ?? 0) * pieces / BundleOf(id);

        /// <summary>Of one piece; a pack weighs what its contents weigh. Null when unknown.</summary>
        double? PieceWeight(string id)
        {
            var item = Item(id);
            var g = item?.Base;
            if (item?.Magic?.WeightLb != null) return item.Magic.WeightLb;
            if (g == null) return null;
            if (item.Is(Exceptions.MithralArmor)) return g.WeightLb; // lighter in the story, not in the numbers
            if (g.WeightLb is double w) return w / Math.Max(1, g.BundleSize ?? 1);
            return Safe(g.Contents).Count == 0 ? null : g.Contents.Aggregate((double?)0, (sum, i) => sum + PieceWeight(i.GearId) * i.Quantity);
        }

        // ---------- Wearing and attuning ----------
        /// <summary>Why this character never wears it (druids and metal), or null.</summary>
        public string WhyNotWorn(CharacterDraft d, string id) => Data.Find(d.ClassId) is CharacterClass c && c.ArmorRestriction != null
            && Item(id) is ItemInfo i && i.Kind == "armor" && !Exceptions.NonMetalArmor.Contains(i.Base?.Id) ? c.ArmorRestriction : null;

        public bool IsProficient(CharacterDraft d, string gearId) => Resolve(d).GearProficiency.Contains(gearId) || Data.Find(gearId) is Gear g && !g.IsWeapon && !g.IsArmor;

        /// <summary>A worn piece that is a shield, and not body armor.</summary>
        public bool IsShield(string id) => IsShield(Item(id)?.Base);

        /// <summary>"Only for a sorcerer, warlock, or wizard" when this character cannot attune to it, or null. What the sheet cannot know (alignment is free text to argue about) is allowed.</summary>
        public string WhyNotAttuned(CharacterDraft d, string id)
        {
            string only = Item(id)?.Magic?.AttunementCondition;
            if (only == null || !only.StartsWith("by a", StringComparison.Ordinal)) return null;
            string why = "Only for " + only.Substring(3);
            var a = Resolve(d);
            if (only == "by a spellcaster") return CastsAt(a.Class, a.Level) ? null : why;
            if (only == "by a dwarf") return a.Race?.Id == "race.dwarf" ? null : why;
            var alignment = Data.Find(d.AlignmentId);
            if (only.EndsWith(" alignment", StringComparison.Ordinal))
                return alignment == null || alignment.Id.EndsWith(only.Contains("evil") ? "evil" : "good", StringComparison.Ordinal) ? null : why;
            return a.Class != null && only.Contains(a.Class.Name.ToLowerInvariant()) ? null : why;
        }

        /// <summary>
        /// The magic items whose gifts count now: attuned (a weapon only while it is ready), worn without attunement, and
        /// potions that still work. Magic armor and shields are not here: FillArmor adds them when they are worn.
        /// </summary>
        List<ItemInfo> ActiveItems(CharacterInventory inventory, List<string> potions)
        {
            bool Carried(string id) => inventory.Changes != null && inventory.Changes.TryGetValue(id, out int n) && n > 0;
            var ids = inventory == null ? Enumerable.Empty<string>() : Safe(inventory.Attuned).Where(id => Item(id)?.IsWeapon != true || Safe(inventory.PutAway).Contains(id) == false)
                .Concat(Safe(inventory.Wearing).Where(id => Item(id)?.NeedsAttunement == false)).Distinct().Where(Carried);
            return ids.Concat(Safe(potions)).Select(Item).Where(i => i?.Magic != null && i.Kind != "armor").ToList();
        }

        int? ItemScore(int? own, string abilityId, CharacterInventory inventory, List<ItemInfo> active)
        {
            if (!(own is int score)) return own;
            foreach (var id in Safe(inventory?.Studied))
                foreach (var x in Safe(Item(id)?.Magic?.AbilityScores)) if (x.AbilityId == abilityId) score += x.Increase ?? 0;
            var gifts = active.SelectMany(i => Safe(i.Magic.AbilityScores)).Where(x => x.AbilityId == abilityId).ToList();
            foreach (var x in gifts) if (x.Increase is int more && score < (x.Maximum ?? 30)) score = Math.Min(x.Maximum ?? 30, score + more);
            foreach (var x in gifts) if (x.SetTo is int to) score = Math.Max(score, to);
            return Math.Min(30, score);
        }

        void FillItemGifts(CharacterSheet s, List<ItemInfo> active)
        {
            void Add(List<string> list, string text) { if (text != null && !list.Contains(text)) list.Add(text); }
            foreach (var m in active.Select(i => i.Magic))
            {
                foreach (var id in Safe(m.DamageResistances)) Add(s.Resistances, NameOf(id)?.ToLowerInvariant());
                foreach (var id in Safe(m.DamageImmunities)) Add(s.Immunities, NameOf(id)?.ToLowerInvariant());
                foreach (var id in Safe(m.ConditionImmunities)) s.ConditionImmunities.Add(id);
                foreach (var x in Safe(m.Speeds)) Add(s.Movement, x.Mode + " " + (x.EqualsWalking ? s.Speed : x.SpeedFt ?? 0) + " ft" + (x.Hover ? ", hover" : ""));
                foreach (var x in Safe(m.Senses)) Add(s.Senses, x.Sense + " " + x.RangeFt + " ft");
            }
        }

        // ---------- Words ----------
        string MagicSummary(ItemInfo i)
        {
            string facts = i.Spell != null ? "Level " + i.Spell.Level + " spell" : i.Magic.HealingDice != null ? "Heals " + i.Magic.HealingDice : i.Base != null ? GearSummary(i.Base) : null;
            if (i.Spell?.IsCantrip == true) facts = "Cantrip";
            return Join(" \u00b7 ", facts, i.Magic.Rarity, i.NeedsAttunement ? "requires attunement" : null);
        }

        IEnumerable<string> DescribeItem(ItemInfo i)
        {
            var text = new List<string>(Safe(i.Magic.Description));
            if (i.Magic.AttunementCondition != null && i.NeedsAttunement) text.Insert(0, "Attunement " + i.Magic.AttunementCondition + ".");
            if (i.Spell != null) text.AddRange(Describe(i.Spell.Id));
            else if (i.Base != null) text.AddRange(Describe(i.Base.Id));
            return text;
        }
    }
}
