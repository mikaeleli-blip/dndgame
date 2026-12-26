using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>What a magic item or potion does beyond the numbers in the compendium. Lists are ids, separated by spaces.</summary>
    public sealed class ItemEffect
    {
        /// <summary>Advantage and disadvantage: skill.*, ability.* and "initiative" for checks; ability.* or "all" for saves.</summary>
        public string Checks, BadChecks, Saves, BadSaves;
        /// <summary>"skill.perception: advantage when it relies on sight". The player decides.</summary>
        public string CheckNote;
        /// <summary>"advantage against spells", on every saving throw.</summary>
        public string SaveNote;
        /// <summary>What it does to attacks and damage against the character; shown with the Armor Class and the hit points.</summary>
        public string Defense;
        /// <summary>The same, and only while a condition of the text holds.</summary>
        public int ArmorClass, HitPointsPerLevel, SpellAttack;
        /// <summary>Walking speed.</summary>
        public int SpeedTimes = 1, SpeedAtLeast;
        public bool NoArmorSlowdown;
        /// <summary>"fly 50 ft".</summary>
        public string Movement, Senses, Language, Resistance;
        /// <summary>Gear ids of weapons that the character is proficient with, and what is added to damage with them.</summary>
        public string Weapons;
        public int WeaponDamage;
        /// <summary>A d4 on attacks and saves.</summary>
        public bool Bless;
        /// <summary>1: a d4 more weapon damage, −1: a d4 less.</summary>
        public int Growth;
        /// <summary>Disadvantage on attacks with any other weapon.</summary>
        public bool Jealous;
        /// <summary>Invisible until an attack or a spell.</summary>
        public bool Invisible;
        /// <summary>For races other than this one only; and alignments: "good", "evil".</summary>
        public string NotForRace, OnlyFor;

        public static bool Lists(string ids, string id) => ids != null && Array.IndexOf(ids.Split(' '), id) >= 0;
    }

    /// <summary>An effect that counts now, with the item it comes from.</summary>
    public sealed class ActiveEffect
    {
        public string Name, ItemId;
        public ItemEffect Effect;
    }

    /// <summary>Something that is switched on and off, or drunk.</summary>
    public sealed class ItemToggle
    {
        public string On, Off, Note;
        /// <summary>Hours that it lasts, rounded up. 0: until it is switched off.</summary>
        public int Hours;
        /// <summary>Once a day, and only while the item is worn as armor or shield.</summary>
        public bool Daily, Worn;
        public ItemEffect Effect = new ItemEffect();
    }

    public sealed partial class CharacterRules
    {
        const string AgainstSpells = "advantage against spells", AgainstMagic = "advantage against spells and other magical effects";

        /// <summary>While attuned, worn, or (without either) carried.</summary>
        static readonly Dictionary<string, ItemEffect> Constant = new Dictionary<string, ItemEffect>
        {
            ["item.cloak-of-elvenkind"] = new ItemEffect { Checks = "skill.stealth", Defense = "Perception checks to see you have disadvantage, with the hood up" },
            ["item.boots-of-elvenkind"] = new ItemEffect { Checks = "skill.stealth" },
            ["item.cloak-of-the-bat"] = new ItemEffect { Checks = "skill.stealth" },
            ["item.rod-of-alertness"] = new ItemEffect { Checks = "skill.perception initiative" },
            ["item.eyes-of-the-eagle"] = new ItemEffect { CheckNote = "skill.perception: advantage when it relies on sight" },
            ["item.robe-of-eyes"] = new ItemEffect { CheckNote = "skill.perception: advantage when it relies on sight", Defense = "You see invisible creatures within 120 ft" },
            ["item.eyes-of-minute-seeing"] = new ItemEffect { CheckNote = "skill.investigation: advantage when it relies on sight within 1 foot" },
            ["item.gloves-of-swimming-and-climbing"] = new ItemEffect { CheckNote = "skill.athletics: +5 to climb or swim", Movement = "climbing and swimming cost no extra movement" },
            ["item.belt-of-dwarvenkind"] = new ItemEffect { CheckNote = "skill.persuasion: advantage with dwarves", SaveNote = "advantage against poison", Language = "Dwarvish", NotForRace = "race.dwarf" },
            ["item.mantle-of-spell-resistance"] = new ItemEffect { SaveNote = AgainstSpells },
            ["item.robe-of-the-archmagi"] = new ItemEffect { SaveNote = AgainstMagic },
            ["item.holy-avenger"] = new ItemEffect { SaveNote = AgainstMagic + ", for friends within 10 ft too" },
            ["item.staff-of-the-magi"] = new ItemEffect { SaveNote = AgainstSpells },
            ["item.spellguard-shield"] = new ItemEffect { SaveNote = AgainstMagic, Defense = "Spell attacks against you have disadvantage" },
            ["item.scarab-of-protection"] = new ItemEffect { SaveNote = AgainstSpells },
            ["item.ring-of-spell-turning"] = new ItemEffect { SaveNote = "advantage against a spell that targets only you; on a 20 it turns back on the caster, up to 7th level" },
            ["item.necklace-of-adaptation"] = new ItemEffect { SaveNote = "advantage against harmful gases and vapors", Movement = "breathe anywhere" },
            ["item.cloak-of-displacement"] = new ItemEffect { Defense = "Attacks against you have disadvantage, until you take damage; again from your next turn on" },
            ["item.adamantine-armor"] = new ItemEffect { Defense = "A critical hit against you is a normal hit" },
            ["item.arrow-catching-shield"] = new ItemEffect { Defense = "Armor Class +2 against ranged attacks" },
            ["item.shield-of-missile-attraction"] = new ItemEffect { Defense = "Half damage from ranged weapon attacks. The curse draws those aimed within 10 ft of you" },
            ["item.armor-of-invulnerability"] = new ItemEffect { Defense = "Half damage from everything that is not magical" },
            ["item.brooch-of-shielding"] = new ItemEffect { Defense = "No damage from Magic Missile" },
            ["item.berserker-axe"] = new ItemEffect { HitPointsPerLevel = 1, Jealous = true },
            ["item.bracers-of-archery"] = new ItemEffect { Weapons = "gear.longbow gear.shortbow", WeaponDamage = 2 },
            ["item.boots-of-striding-and-springing"] = new ItemEffect { SpeedAtLeast = 30, NoArmorSlowdown = true, Movement = "jump three times as far" },
            ["item.boots-of-the-winterlands"] = new ItemEffect { Movement = "ice and snow do not slow you" },
            ["item.ring-of-free-action"] = new ItemEffect { Movement = "difficult terrain does not slow you" },
            ["item.ring-of-water-walking"] = new ItemEffect { Movement = "walk on liquids" },
            ["item.ring-of-feather-falling"] = new ItemEffect { Movement = "fall 60 ft per round, without damage" },
            ["item.demon-armor"] = new ItemEffect { Language = "Abyssal", SaveNote = "disadvantage against demons" },
            ["item.talisman-of-pure-good"] = new ItemEffect { SpellAttack = 2, OnlyFor = "good" },
            ["item.talisman-of-ultimate-evil"] = new ItemEffect { SpellAttack = 2, OnlyFor = "evil" },
            ["item.periapt-of-health"] = new ItemEffect { Defense = "Immune to disease" },
            ["item.ring-of-warmth"] = new ItemEffect { Defense = "Unharmed by cold down to −50 °F" },
            ["item.periapt-of-wound-closure"] = new ItemEffect { Defense = "At 0 hit points you are stable at the start of your turn, and hit dice heal double" },
            ["item.ring-of-mind-shielding"] = new ItemEffect { Defense = "No magic reads your thoughts, tells if you lie or knows your alignment" },
            ["item.amulet-of-proof-against-detection-and-location"] = new ItemEffect { Defense = "Hidden from divination magic" },
            ["item.ioun-stone-of-awareness"] = new ItemEffect { Defense = "You cannot be surprised" },
            ["item.ioun-stone-of-sustenance"] = new ItemEffect { Defense = "You need no food or drink" },
        };

        /// <summary>Switched on with a button on the item, or drunk.</summary>
        static readonly Dictionary<string, ItemToggle> Toggles = new Dictionary<string, ItemToggle>
        {
            ["item.boots-of-speed"] = new ItemToggle { On = "Click the heels", Off = "Click again", Hours = 1, Note = "10 minutes in all, then they need a long rest.", Effect = new ItemEffect { SpeedTimes = 2, Defense = "Opportunity attacks against you have disadvantage" } },
            ["item.cloak-of-the-bat"] = new ItemToggle { On = "Fly", Off = "Land", Hours = 1, Note = "In dim light or darkness, with both hands on the cloak.", Effect = new ItemEffect { Movement = "fly 40 ft" } },
            ["item.ring-of-invisibility"] = new ItemToggle { On = "Turn invisible", Off = "Become visible", Effect = new ItemEffect { Invisible = true } },
            ["item.potion-of-invisibility"] = new ItemToggle { Hours = 1, Effect = new ItemEffect { Invisible = true } },
            ["item.animated-shield"] = new ItemToggle { On = "Animate", Off = "Take it in hand", Hours = 1, Worn = true, Note = "A bonus action, for 1 minute. It protects you and leaves your hands free." },
            ["item.wings-of-flying"] = new ItemToggle { On = "Spread the wings", Off = "Fold the wings", Hours = 1, Note = "For 1 hour. Then they need 1d12 hours of rest.", Effect = new ItemEffect { Movement = "fly 60 ft" } },
            ["item.broom-of-flying"] = new ItemToggle { On = "Mount", Off = "Dismount", Note = "It carries 400 pounds; above 200 it flies 30 feet.", Effect = new ItemEffect { Movement = "fly 50 ft on the broom" } },
            ["item.carpet-of-flying-3x5"] = Carpet(80), ["item.carpet-of-flying-4x6"] = Carpet(60), ["item.carpet-of-flying-5x7"] = Carpet(40), ["item.carpet-of-flying-6x9"] = Carpet(30),
            ["item.potion-of-speed"] = new ItemToggle { Hours = 1, Note = "Haste for 1 minute: one more action each turn, for one attack, Dash, Disengage, Hide or Use an Object. When it ends you cannot move or act until after your next turn.",
                Effect = new ItemEffect { ArmorClass = 2, SpeedTimes = 2, Saves = "ability.dex" } },
            ["item.potion-of-heroism"] = new ItemToggle { Hours = 1, Effect = new ItemEffect { Bless = true } },
            ["item.potion-of-growth"] = new ItemToggle { Hours = 4, Note = "You are one size larger.", Effect = new ItemEffect { Growth = 1, Checks = "ability.str", Saves = "ability.str" } },
            ["item.potion-of-diminution"] = new ItemToggle { Hours = 4, Note = "You are one size smaller.", Effect = new ItemEffect { Growth = -1, BadChecks = "ability.str", BadSaves = "ability.str" } },
            ["item.oil-of-sharpness"] = new ItemToggle { Hours = 1 },
            ["item.armor-of-invulnerability"] = new ItemToggle { On = "Become immune", Off = "End it", Hours = 1, Daily = true, Worn = true, Note = "For 10 minutes, once a day.", Effect = new ItemEffect { Defense = "No damage from anything that is not magical" } },
            ["item.gem-of-brightness"] = new ItemToggle { On = "Shed light", Off = "Put out the light", Note = "Bright light for 30 feet, dim light for 30 more." },
            ["item.immovable-rod"] = new ItemToggle { On = "Fix in place", Off = "Release", Note = "It holds up to 8,000 pounds. A DC 30 Strength check moves it 10 feet." },
        };

        static ItemToggle Carpet(int feet) => new ItemToggle { On = "Fly", Off = "Land", Note = "It flies at half speed with more than half of its load.", Effect = new ItemEffect { Movement = "fly " + feet + " ft on the carpet" } };

        /// <summary>Bags that take the weight of what is in them: what they weigh, and how much they hold.</summary>
        static readonly Dictionary<string, (double weight, double holds)> Bags = new Dictionary<string, (double, double)>
        {
            ["item.bag-of-holding"] = (15, 500), ["item.handy-haversack"] = (5, 120), ["item.efficient-quiver"] = (2, 0),
        };
        const string Quiver = "item.efficient-quiver", Oil = "item.oil-of-sharpness", Resisting = "item.armor-of-resistance", Vulnerable = "item.armor-of-vulnerability", Hammer = "item.hammer-of-thunderbolts";

        /// <summary>For the tests: magic items that this file knows by name.</summary>
        public static IEnumerable<string> ItemsWithEffects => Constant.Keys.Concat(Toggles.Keys).Concat(Bags.Keys).Concat(new[] { Resisting, Vulnerable, Hammer, Oil, "item.potion-of-poison" }).Distinct();
        public static ItemToggle ToggleOf(ItemInfo i) => i?.Magic != null && Toggles.TryGetValue(i.Magic.Id, out var t) ? t : null;
        public static ItemEffect EffectOf(ItemInfo i) => i?.Magic != null && Constant.TryGetValue(i.Magic.Id, out var e) ? e : null;
        public static bool IsBag(string id) => id != null && Bags.ContainsKey(id);

        /// <summary>The dice that decide, once, what the item is when it is found, or null.</summary>
        public static string FoundDice(ItemInfo i) => i?.Magic == null ? null : i.Is(Resisting) ? "1d10" : i.Is(Vulnerable) ? "1d3" : null;
        static readonly string[] Resisted = { "acid", "cold", "fire", "force", "lightning", "necrotic", "poison", "psychic", "radiant", "thunder" }, Struck = { "bludgeoning", "piercing", "slashing" };

        /// <summary>"Resistance to fire damage", from the roll when it was found.</summary>
        public string KindOfArmor(ItemInfo i, CharacterInventory inventory)
        {
            if (FoundDice(i) == null || inventory?.Charges == null || !inventory.Charges.TryGetValue(i.Id, out int roll)) return null;
            var types = i.Is(Resisting) ? Resisted : Struck;
            return types[Math.Max(0, Math.Min(types.Length - 1, roll - 1))];
        }

        // ---------- Into the sheet ----------
        /// <summary>Of the items that count now. Armor and shield come later, when it is known what is worn.</summary>
        void FillEffects(CharacterDraft d, CharacterSheet s, List<ItemInfo> active, List<string> working)
        {
            foreach (var i in active) if (EffectOf(i) is ItemEffect e && Suits(d, e)) Count(s, i, e);
            foreach (var id in working) if (ToggleOf(Item(id)) is ItemToggle t && !t.Worn) Count(s, Item(id), t.Effect);
        }

        void FillWornEffects(CharacterDraft d, CharacterSheet s, IEnumerable<ItemInfo> worn, CharacterInventory inventory, List<string> working)
        {
            foreach (var i in worn)
            {
                if (EffectOf(i) is ItemEffect e) Count(s, i, e);
                if (working.Contains(i.Id) && ToggleOf(i) is ItemToggle t) Count(s, i, t.Effect);
                if (KindOfArmor(i, inventory) is string type && !s.Resistances.Contains(type)) s.Resistances.Add(type);
                if (i.Is(Vulnerable) && KindOfArmor(i, inventory) is string own)
                    Count(s, i, new ItemEffect { Defense = "Cursed: double damage from " + string.Join(" and ", Struck.Where(x => x != own)) });
            }
            foreach (var x in s.Effects)
            {
                var e = x.Effect;
                if (e.Defense != null) s.Defenses.Add(x.Name + ": " + char.ToLowerInvariant(e.Defense[0]) + e.Defense.Substring(1));
                if (e.Movement != null && !s.Movement.Contains(e.Movement)) s.Movement.Add(e.Movement);
                if (e.Senses != null && !s.Senses.Contains(e.Senses)) s.Senses.Add(e.Senses);
                if (e.Language != null && !s.Languages.Contains(e.Language)) s.Languages.Add(e.Language);
                if (e.ArmorClass != 0)
                {
                    s.ArmorClass += e.ArmorClass;
                    s.ArmorClassNote += " + " + x.Name + " " + e.ArmorClass;
                }
            }
        }

        /// <summary>After armor, class and race: at least so much, then doubled.</summary>
        static void QuickenSpeed(CharacterSheet s)
        {
            foreach (var x in s.Effects) s.Speed = Math.Max(s.Speed, x.Effect.SpeedAtLeast);
            foreach (var x in s.Effects) s.Speed *= x.Effect.SpeedTimes;
        }

        static void Count(CharacterSheet s, ItemInfo i, ItemEffect e) => s.Effects.Add(new ActiveEffect { Name = i.Magic.Name, ItemId = i.Id, Effect = e });

        bool Suits(CharacterDraft d, ItemEffect e)
        {
            if (e.NotForRace != null && d.RaceId == e.NotForRace) return false;
            if (e.OnlyFor == null) return true;
            return (d.ClassId == "class.cleric" || d.ClassId == "class.paladin") && d.AlignmentId != null && d.AlignmentId.EndsWith(e.OnlyFor, StringComparison.Ordinal);
        }

        /// <summary>What was switched on or drunk, without what is no longer there.</summary>
        List<string> Working(CharacterDraft d, CharacterInventory inventory) => Safe(d.Play?.Potions).Where(id => Item(id) is ItemInfo i && i.Magic != null
            && (i.Kind == "potion" || Carried(inventory, id) && (!i.NeedsAttunement || Safe(inventory.Attuned).Contains(id)))).Distinct().ToList();

        static bool Carried(CharacterInventory inventory, string id) => inventory?.Changes != null && inventory.Changes.TryGetValue(id, out int n) && n > 0;

        /// <summary>The bags lighten everything that is neither worn nor held.</summary>
        double InBags(CharacterSheet s, CharacterInventory inventory)
        {
            double holds = s.Items.Where(i => IsBag(i.Id)).Sum(i => Bags[i.Id].holds * i.Quantity), shots = s.Items.Any(i => i.Id == Quiver) ? 3 : 0;
            if (holds + shots == 0) return 0;
            bool Fits(ItemLine i) => !IsBag(i.Id) && !i.Worn && !i.Attuned && !Safe(inventory?.Held).Contains(i.Id) && Item(i.Id).Kind != "mounts-and-vehicles" && (i.PutAway || !Item(i.Id).IsWeapon) && Item(i.Id).Kind != "armor";
            bool Shot(ItemLine i) => Item(i.Id).Base?.GearCategory == "Ammunition";
            double arrows = Math.Min(shots, s.Items.Where(Shot).Sum(i => i.WeightLb ?? 0));
            return arrows + Math.Min(holds, s.Items.Where(Fits).Sum(i => i.WeightLb ?? 0) - (holds > 0 ? arrows : 0));
        }
    }
}
