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

        // Structured mechanics, all optional (null when absent). The description stays the authority; nothing here is
        // executed. Properties that depend on a condition (unlocked later, only against ranged attacks, only while a gem
        // remains) are text only.

        /// <summary>Expendable charges (wands, staffs, rings, some weapons and wondrous items). Stars on the robe of
        /// stars and beads on the necklace of fireballs are counted as charges.</summary>
        public ItemCharges Charges;
        /// <summary>Spells the item lets you cast, with their charge cost and fixed DC where the text gives them.</summary>
        public List<ItemSpell> Spells;
        /// <summary>spell.* ids whose effect the item reproduces without casting ("gain the effect of the haste
        /// spell", "as if you had cast conjure elemental").</summary>
        public List<string> SpellEffectIds;
        /// <summary>Flat bonuses while worn or held; Attack/Damage apply to attacks made with the item itself.</summary>
        public ItemBonuses Bonuses;
        /// <summary>Ability scores the item sets or raises.</summary>
        public List<ItemAbilityScore> AbilityScores;
        /// <summary>damage.* ids resisted while the item is worn or held (or for the potion's duration).</summary>
        public List<string> DamageResistances;
        /// <summary>damage.* ids.</summary>
        public List<string> DamageImmunities;
        /// <summary>condition.* ids.</summary>
        public List<string> ConditionImmunities;
        /// <summary>Movement modes the item grants (winged boots, ring of swimming, potion of flying).</summary>
        public List<ItemSpeed> Speeds;
        /// <summary>Senses the item grants (goggles of night: darkvision 60 ft).</summary>
        public List<ItemSense> Senses;
        /// <summary>Hit points regained: "2d4 + 2" (potions of healing, restorative ointment per dose).</summary>
        public string HealingDice;
        /// <summary>Used up when used: potions, oils, scrolls, ammunition, dusts, beads, feather tokens, elemental gems.</summary>
        public bool Consumable;
        public bool Cursed;
        /// <summary>No SRD 5.1 item is sentient; kept for added items.</summary>
        public bool Sentient;

        public bool RequiresAttunement => Attunement == "required";
    }

    /// <summary>
    /// Charges: Max, or MaxDice when the count is rolled once ("1d8 + 1"). RegainDice ("1d6 + 1") or RegainAll at
    /// RegainAt (dawn, dusk, long-rest); neither = never regains. DestroyRoll / NonmagicalRoll: after expending the last
    /// charge roll a d{Die}; on {On} the item is destroyed / becomes nonmagical.
    /// </summary>
    public sealed class ItemCharges
    {
        public int? Max;
        public string MaxDice;
        public string RegainDice;
        public bool RegainAll;
        /// <summary>dawn, dusk or long-rest.</summary>
        public string RegainAt;
        public ItemChargeRoll DestroyRoll;
        public ItemChargeRoll NonmagicalRoll;
    }

    /// <summary>{ "die": 20, "on": 1 }.</summary>
    public sealed class ItemChargeRoll
    {
        public int Die;
        public int On;
    }

    /// <summary>
    /// A spell cast from an item. ChargeCost null = no charges involved (0 = explicitly free on a charged item).
    /// CastLevel null = the spell's own level. ExtraChargesRaiseLevel: each extra charge raises the slot level by one,
    /// up to MaxCastLevel if set. SaveDc / AttackBonus fixed by the item; WielderSpellcasting = uses your own spell save
    /// DC, attack bonus and ability. AtWill, or UsesPerDay (regained at dawn); with neither, the limit is in the text.
    /// </summary>
    public sealed class ItemSpell
    {
        /// <summary>spell.* id.</summary>
        public string SpellId;
        public int? ChargeCost;
        public int? CastLevel;
        public int? MaxCastLevel;
        public bool ExtraChargesRaiseLevel;
        public int? SaveDc;
        public int? AttackBonus;
        public bool WielderSpellcasting;
        public bool AtWill;
        public int? UsesPerDay;
    }

    /// <summary>Flat bonuses; 0 = none.</summary>
    public sealed class ItemBonuses
    {
        /// <summary>Attack rolls made with this weapon, staff or ammunition.</summary>
        public int Attack;
        /// <summary>Damage rolls made with this weapon, staff or ammunition.</summary>
        public int Damage;
        public int ArmorClass;
        public int SavingThrows;
        public int AbilityChecks;
        public int SpellAttack;
        public int SpellSaveDc;
        public int ProficiencyBonus;
    }

    /// <summary>
    /// SetTo: the score becomes this unless already higher (gauntlets of ogre power: 19). Increase up to Maximum
    /// (ioun stone: +2, max 20). Increase with MaximumIncrease: the score and its maximum both rise (manuals and tomes).
    /// </summary>
    public sealed class ItemAbilityScore
    {
        /// <summary>ability.* id.</summary>
        public string AbilityId;
        public int? SetTo;
        public int? Increase;
        public int? Maximum;
        public int? MaximumIncrease;
    }

    /// <summary>Mode: fly, climb or swim. SpeedFt, or EqualsWalking (equal to your walking speed).</summary>
    public sealed class ItemSpeed
    {
        public string Mode;
        public int? SpeedFt;
        public bool EqualsWalking;
        public bool Hover;
    }

    /// <summary>Sense: darkvision. RangeFt in feet.</summary>
    public sealed class ItemSense
    {
        public string Sense;
        public int RangeFt;
    }
}
