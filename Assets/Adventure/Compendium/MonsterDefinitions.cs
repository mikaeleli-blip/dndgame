using System.Collections.Generic;

namespace Adventure.Data
{
    /// <summary>
    /// monster.* — SRD monsters and NPCs (Compendium/monsters/cr-*.json). A stat block as data: everything a combat
    /// system needs is in fields; Description on each trait/action keeps the SRD text as the authority.
    /// </summary>
    public sealed class Monster : Definition
    {
        /// <summary>Tiny, Small, Medium, Large, Huge, Gargantuan.</summary>
        public string Size;
        /// <summary>aberration, beast, celestial, construct, dragon, elemental, fey, fiend, giant, humanoid,
        /// monstrosity, ooze, plant, undead. A swarm has the type of its members (beast) and SwarmOf set.</summary>
        public string Type;
        /// <summary>As written: "goblinoid", "demon", "any race", "shapechanger".</summary>
        public string Subtype;
        /// <summary>Size of the creatures a swarm is made of ("Tiny"); null for non-swarms.</summary>
        public string SwarmOf;
        /// <summary>As written: "neutral evil", "unaligned", "any alignment".</summary>
        public string Alignment;
        public List<MonsterArmorClass> ArmorClass = new List<MonsterArmorClass>();
        public int HitPoints;
        /// <summary>"2d6" — the creature's hit dice.</summary>
        public string HitDice;
        /// <summary>"2d6" or "18d10+36" — the full hit point roll including Constitution.</summary>
        public string HitPointsRoll;
        public MonsterSpeed Speed;
        public AbilityScores AbilityScores;
        public List<AbilityValue> SavingThrows = new List<AbilityValue>();
        public List<SkillValue> Skills = new List<SkillValue>();
        public List<DamageModifier> DamageVulnerabilities = new List<DamageModifier>();
        public List<DamageModifier> DamageResistances = new List<DamageModifier>();
        public List<DamageModifier> DamageImmunities = new List<DamageModifier>();
        /// <summary>condition.* ids.</summary>
        public List<string> ConditionImmunities = new List<string>();
        public MonsterSenses Senses;
        /// <summary>As written: "Common, Goblin", "understands Common but can't speak", "—".</summary>
        public string Languages;
        public int? TelepathyFt;
        /// <summary>0, 0.125, 0.25, 0.5, 1, 2 ... 30.</summary>
        public double ChallengeRating;
        public int ProficiencyBonus;
        public int Xp;
        /// <summary>Lore paragraphs some SRD entries have (dragons, demons ...).</summary>
        public List<string> Description;
        /// <summary>Special traits (Pack Tactics, Nimble Escape, Spellcasting ...).</summary>
        public List<MonsterAbility> Traits = new List<MonsterAbility>();
        public List<MonsterAbility> Actions = new List<MonsterAbility>();
        public List<MonsterAbility> Reactions = new List<MonsterAbility>();
        public List<MonsterAbility> LegendaryActions;
        /// <summary>Legendary actions per round (3 for every SRD creature); null when it has none.</summary>
        public int? LegendaryActionsPerRound;
        /// <summary>Spellcasting or Innate Spellcasting, parsed from the trait of that name.</summary>
        public List<MonsterSpellcasting> Spellcasting;

        public bool IsSwarm => SwarmOf != null;
        public int ArmorClassValue => ArmorClass.Count > 0 ? ArmorClass[0].Value : 10;
    }

    public sealed class MonsterArmorClass
    {
        public int Value;
        /// <summary>dex, natural, armor, spell, condition.</summary>
        public string Type;
        /// <summary>gear.* ids of the armor and shield worn (Type armor).</summary>
        public List<string> ArmorIds;
        /// <summary>Anything else written in the parentheses ("with mage armor", "in bear form").</summary>
        public string Note;
    }

    /// <summary>Speeds in feet. Walk is 0 for creatures that can't walk.</summary>
    public sealed class MonsterSpeed
    {
        public int WalkFt;
        public int? FlyFt;
        public int? SwimFt;
        public int? ClimbFt;
        public int? BurrowFt;
        public bool Hover;
    }

    public sealed class AbilityScores
    {
        public int Str, Dex, Con, Int, Wis, Cha;

        /// <summary>Score by ability id ("ability.dex") or short name ("dex").</summary>
        public int Get(string ability)
        {
            switch (ability.Substring(ability.IndexOf('.') + 1))
            {
                case "str": return Str;
                case "dex": return Dex;
                case "con": return Con;
                case "int": return Int;
                case "wis": return Wis;
                case "cha": return Cha;
                default: throw new System.ArgumentException("Unknown ability " + ability);
            }
        }
    }

    /// <summary>A saving throw bonus: { "abilityId": "ability.dex", "bonus": 4 }.</summary>
    public sealed class AbilityValue
    {
        public string AbilityId;
        public int Bonus;
    }

    /// <summary>A skill bonus: { "skillId": "skill.stealth", "bonus": 6 }.</summary>
    public sealed class SkillValue
    {
        public string SkillId;
        public int Bonus;
    }

    /// <summary>
    /// One vulnerability/resistance/immunity line: damage types plus the condition as written, e.g.
    /// { "typeIds": ["damage.bludgeoning", "damage.piercing", "damage.slashing"], "note": "from nonmagical attacks" }.
    /// </summary>
    public sealed class DamageModifier
    {
        public List<string> TypeIds = new List<string>();
        public string Note;
        /// <summary>Damage from spells, of any type (the archmage's resistance to "damage from spells"). TypeIds is
        /// empty then.</summary>
        public bool FromSpells;
    }

    public sealed class MonsterSenses
    {
        public int? DarkvisionFt;
        public int? BlindsightFt;
        /// <summary>"blind beyond this radius".</summary>
        public bool BlindBeyond;
        public int? TremorsenseFt;
        public int? TruesightFt;
        public int PassivePerception;
    }

    /// <summary>A trait, action, reaction or legendary action.</summary>
    public sealed class MonsterAbility
    {
        /// <summary>The plain name: "Claw" for "Claw (Oni Form Only)", whose form is in <see cref="Forms"/>.</summary>
        public string Name;
        /// <summary>The forms it is limited to, lower case as written: ["oni"] for "(Oni Form Only)", ["bat", "vampire"]
        /// for "(Bat or Vampire Form Only)". Null when every form has it.</summary>
        public List<string> Forms;
        public string Description;
        public MonsterAttack Attack;
        /// <summary>Damage on a hit (attacks), or dealt without a saving throw (a Charge trait's extra damage).
        /// Several entries are added together (1d6+2 piercing plus 2d6 poison). Damage that a saving throw decides
        /// (a poisoned sting, a breath weapon) is in <see cref="MonsterSave.Damage"/>.</summary>
        public List<MonsterDamage> Damage;
        /// <summary>Alternative damage, e.g. the two-handed versatile roll or "or 1d8+2 if used with two hands".</summary>
        public List<MonsterDamage> AlternativeDamage;
        public MonsterSave Save;
        public AreaOfEffect AreaOfEffect;
        public MonsterUsage Usage;
        public Multiattack Multiattack;
        /// <summary>Legendary actions: how many of the round's legendary actions it costs (default 1).</summary>
        public int? Cost;
        /// <summary>"Uses one of the following": each option is resolved on its own (a metallic dragon's Breath
        /// Weapons). Usage stays on this ability and is shared.</summary>
        public List<MonsterAbility> Options;
    }

    public sealed class MonsterAttack
    {
        /// <summary>melee-weapon, ranged-weapon, melee-or-ranged-weapon, melee-spell, ranged-spell.</summary>
        public string Kind;
        public int Bonus;
        public int? ReachFt;
        public DistanceRange RangeFt;
        /// <summary>As written: "one target", "one creature".</summary>
        public string Targets;
    }

    public sealed class MonsterDamage
    {
        /// <summary>"1d6+2" (as in the source; may be a flat number "1").</summary>
        public string Dice;
        /// <summary>The average written in the stat block (5 for "5 (1d6 + 2)").</summary>
        public int? Average;
        /// <summary>damage.* id; null when the text names no type (Sneak Attack's extra damage has the attack's type).</summary>
        public string TypeId;
    }

    public sealed class MonsterSave
    {
        public string AbilityId;
        public int Dc;
        /// <summary>none, half, other.</summary>
        public string OnSuccess;
        /// <summary>Damage on a failed save (half on a success when OnSuccess is half). For an attack this comes
        /// after the hit damage: the Sting's 1 piercing is Damage, its 1d8 poison on a failed save is here.</summary>
        public List<MonsterDamage> Damage;
    }

    /// <summary>
    /// Limited use: recharge (RechargeOn = lowest d6 roll that recharges it, 5 for "Recharge 5–6"),
    /// per-day (Times), per-rest (Rest: "short rest", "long rest").
    /// </summary>
    public sealed class MonsterUsage
    {
        /// <summary>recharge, per-day, per-rest.</summary>
        public string Type;
        public int? RechargeOn;
        public int? Times;
        public List<string> Rest;
    }

    /// <summary>What a Multiattack does: Attacks all happen; Options are alternative sets ("or ..."). A part the
    /// creature may skip or that depends on something ("can use its Frightful Presence", "if that attack hits") is in one
    /// set and left out of another; the description says when it applies.</summary>
    public sealed class Multiattack
    {
        public List<MultiattackPart> Attacks = new List<MultiattackPart>();
        public List<List<MultiattackPart>> Options;
    }

    public sealed class MultiattackPart
    {
        /// <summary>Name of one of the creature's actions ("Bite"), or with <see cref="CastSpell"/> the name of its
        /// spellcasting trait ("Innate Spellcasting").</summary>
        public string Action;
        public int Count;
        /// <summary>The part casts a spell from the trait named in Action (the glabrezu's "casts one spell").</summary>
        public bool CastSpell;
    }

    public sealed class MonsterSpellcasting
    {
        /// <summary>The trait name: "Spellcasting" or "Innate Spellcasting".</summary>
        public string Name;
        public bool Innate;
        public string AbilityId;
        public int? SaveDc;
        public int? AttackBonus;
        public int? CasterLevel;
        /// <summary>Spellcasting class as written ("cleric", "wizard"), if any.</summary>
        public string SpellcastingClass;
        /// <summary>Spell slots by spell level: { "1": 3, "2": 2 }.</summary>
        public Dictionary<int, int> Slots;
        public List<MonsterSpell> Spells = new List<MonsterSpell>();
    }

    public sealed class MonsterSpell
    {
        public string SpellId;
        public int Level;
        /// <summary>For innate spells: at-will or per-day with Times.</summary>
        public MonsterUsage Usage;
        public bool AtWill;
    }
}
