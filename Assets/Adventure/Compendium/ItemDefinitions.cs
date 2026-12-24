using System.Collections.Generic;

namespace Adventure.Data
{
    /// <summary>
    /// gear.* — mundane equipment (equipment/*.json): weapons, armor and shields, adventuring gear, tools, mounts and
    /// vehicles. Which optional fields are set depends on Category.
    /// </summary>
    public sealed class Gear : Definition
    {
        /// <summary>weapon, armor, adventuring-gear, tools, mounts-and-vehicles.</summary>
        public string Category;
        /// <summary>Null when the SRD gives no price.</summary>
        public Cost Cost;
        public double? WeightLb;
        public List<string> Description;

        // Adventuring gear
        /// <summary>Standard Gear, Ammunition, Arcane Foci, Druidic Foci, Holy Symbols, Equipment Packs, Kits.</summary>
        public string GearCategory;
        /// <summary>How many come for the price (20 arrows).</summary>
        public int? BundleSize;
        /// <summary>Contents of an equipment pack.</summary>
        public List<PackItem> Contents;
        /// <summary>Container capacity as written ("1 cu ft / 30 lb, plus external straps").</summary>
        public string Capacity;
        /// <summary>Uses of a kit (healer's kit: 10).</summary>
        public int? Uses;

        // Armor
        /// <summary>Light, Medium, Heavy, Shield.</summary>
        public string ArmorCategory;
        public ArmorClass ArmorClass;
        public int? StrengthMinimum;
        public bool? StealthDisadvantage;
        public string DonTime;
        public string DoffTime;

        // Weapons
        /// <summary>Simple or Martial.</summary>
        public string WeaponCategory;
        /// <summary>Melee or Ranged.</summary>
        public string WeaponRange;
        public List<string> PropertyIds;
        public WeaponDamage Damage;
        public WeaponDamage TwoHandedDamage;
        public int? BaseReachFt;
        public DistanceRange RangeFt;
        public DistanceRange ThrownRangeFt;
        public string AmmunitionId;
        public List<string> Special;

        // Tools
        /// <summary>Artisan's Tools, Gaming Sets, Musical Instrument, Other Tools.</summary>
        public string ToolCategory;

        // Mounts and vehicles
        /// <summary>Mounts and Other Animals, Tack, Harness, and Drawn Vehicles, Waterborne Vehicles.</summary>
        public string VehicleCategory;
        public Speed Speed;
        public int? CarryingCapacityLb;
        /// <summary>Barding: the gear.* armor it is made from.</summary>
        public string ArmorId;

        public bool IsWeapon => Category == "weapon";
        public bool IsArmor => Category == "armor";
        public bool HasProperty(string propertyId) => PropertyIds != null && PropertyIds.Contains(propertyId);
    }

    public sealed class PackItem
    {
        public string GearId;
        public int Quantity;
    }

    /// <summary>Base is set for armor, Bonus for shields. MaxDexterityBonus null = no cap.</summary>
    public sealed class ArmorClass
    {
        public int? Base;
        public bool? AddDexterity;
        public int? MaxDexterityBonus;
        public int? Bonus;
    }

    public sealed class WeaponDamage
    {
        public string Dice;
        /// <summary>damage.* id.</summary>
        public string TypeId;
    }

    /// <summary>Normal and long range in feet.</summary>
    public sealed class DistanceRange
    {
        public int Normal;
        public int Long;
    }

    /// <summary>Speed of a mount or vehicle: { "quantity": 60, "unit": "ft/round" } or { "quantity": 3, "unit": "mph" }.</summary>
    public sealed class Speed
    {
        public double Quantity;
        public string Unit;
    }

    /// <summary>item.* — magic items (items/*.json). Variants (+1, +2, +3) point to a parent with shared rules.</summary>
    public sealed class MagicItem : Definition
    {
        /// <summary>armor, weapon, ammunition, potion, ring, rod, scroll, staff, wand, wondrous-items.</summary>
        public string Category;
        /// <summary>Common, Uncommon, Rare, Very Rare, Legendary, Artifact, Varies.</summary>
        public string Rarity;
        /// <summary>none, required or partial.</summary>
        public string Attunement;
        public string AttunementCondition;
        public string ParentId;
        public List<string> VariantIds = new List<string>();
        /// <summary>The base item as written: "any sword", "plate", "medium or heavy, but not hide".</summary>
        public string BaseType;
        public Cost Cost;
        public double? WeightLb;
        /// <summary>Spell scrolls: the spell level, save DC and attack bonus.</summary>
        public int? SpellLevel;
        public int? SaveDc;
        public int? AttackBonus;
        public List<string> Description = new List<string>();

        public bool RequiresAttunement => Attunement == "required";
    }
}
