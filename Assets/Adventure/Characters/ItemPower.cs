using System.Collections.Generic;
using System.Linq;

namespace Adventure.Characters
{
    /// <summary>A button on a magic item: what it costs, what it rolls and what the enemies roll.</summary>
    public sealed class ItemPower
    {
        public string Label;
        /// <summary>Charges for one use, and the most that can be put into it.</summary>
        public int Cost, Most;
        /// <summary>Uses until the next long rest. 0: no limit.</summary>
        public int PerDay;
        /// <summary>Long rests until it works again (a horn of Valhalla: 7).</summary>
        public int Days;
        /// <summary>Uses in the item, or dice for them, when the compendium has no charges for it. After the last one it is gone.</summary>
        public string Pool;
        /// <summary>One piece of it is used up.</summary>
        public bool Gone;
        /// <summary>"DC 15 Constitution save", what a success does, and whether the damage is halved.</summary>
        public string Save;
        public bool Half;
        /// <summary>Damage or healing, "2d10", and its name; with Most it is rolled once for each charge.</summary>
        public string Dice, Kind;
        /// <summary>To hit. Dexterity: the character's own modifier and proficiency.</summary>
        public int? ToHit;
        public bool Dexterity;
        /// <summary>One line for the headline and the rest.</summary>
        public string Head, Text;
        /// <summary>A row of the table in the item's description.</summary>
        public bool Table;
        /// <summary>Points for the character, not for a target.</summary>
        public bool Heals;
        public bool Reaction;

        static ItemPower P(string label, string text = null, int cost = 0, int most = 0, int day = 0, int days = 0, string save = null, bool half = false, string dice = null, string kind = null, int? hit = null, string head = null) =>
            new ItemPower { Label = label, Text = text, Cost = cost, Most = most, PerDay = day, Days = days, Save = save, Half = half, Dice = dice, Kind = kind, ToHit = hit, Head = head };

        static ItemPower Summon(string what, int days = 0, int day = 0, string dice = null, string text = null) => new ItemPower { Label = "Summon", Head = what, Days = days, PerDay = day, Dice = dice, Kind = dice == null ? null : "berserkers for 1 hour", Text = text };
        static ItemPower Figurine(string creature, int days, string time) => new ItemPower { Label = "Bring to life", Head = creature, Days = days, Text = "For up to " + time + ". It is friendly and does what you say." };
        static readonly ItemPower Tricks = new ItemPower { Label = "Pull out an animal", Table = true, PerDay = 3, Text = "It appears within 20 feet, is friendly to you, and is gone at the next dawn." };
        const string Frightened = "Frightened for 1 minute; a new save at the end of each of its turns.", Again = "A new save at the end of each of its turns.";

        /// <summary>By the id of the magic item. Numbers as in the item's text: the tests look for them there.</summary>
        public static readonly Dictionary<string, ItemPower[]> Of = new Dictionary<string, ItemPower[]>
        {
            // Rings
            ["item.ring-of-the-ram"] = new[] { P("Ram", "It is pushed 5 feet away for each charge. Range 60 feet.", 1, 3, dice: "2d10", kind: "force damage", hit: 7), P("Break an object", "A Strength check with +5 for each charge.", 1, 3) },
            ["item.ring-of-evasion"] = new[] { new ItemPower { Label = "Succeed on the save", Cost = 1, Reaction = true, Head = "The Dexterity save succeeds" } },
            ["item.ring-of-shooting-stars"] = new[]
            {
                P("Shooting star", "A 15-foot cube within 60 feet of you, for each charge.", 1, 3, save: "DC 15 Dexterity save", half: true, dice: "5d4", kind: "fire damage"),
                P("4 lightning spheres", "Each within 120 feet. You concentrate, up to 1 minute.", 2, save: "DC 15 Dexterity save", half: true, dice: "2d4", kind: "lightning damage, each"),
                P("3 spheres", "Each within 120 feet. You concentrate, up to 1 minute.", 2, save: "DC 15 Dexterity save", half: true, dice: "2d6", kind: "lightning damage, each"),
                P("2 spheres", "Each within 120 feet. You concentrate, up to 1 minute.", 2, save: "DC 15 Dexterity save", half: true, dice: "5d4", kind: "lightning damage, each"),
                P("1 sphere", "Within 120 feet. You concentrate, up to 1 minute.", 2, save: "DC 15 Dexterity save", half: true, dice: "4d12", kind: "lightning damage"),
            },
            ["item.ring-of-regeneration"] = new[] { new ItemPower { Label = "10 minutes pass", Dice = "1d6", Kind = "hit points", Heals = true } },
            ["item.ring-of-x-ray-vision"] = new[] { P("Look through matter", "For 1 minute, 30 feet far: 1 foot of stone, 1 inch of metal, 3 feet of wood or dirt.") },
            ["item.ring-of-djinni-summoning"] = new[] { Summon("A djinni", day: 1, text: "Within 120 feet, for up to 1 hour while you concentrate. Then it needs 24 hours.") },
            // Wands, staffs and rods
            ["item.wand-of-fear"] = new[]
            {
                P("Command", "Flee or grovel, as with the Command spell.", 1, save: "DC 15 Wisdom save"),
                P("Cone of fear", "Every creature in a 60-foot cone. " + Frightened, 2, save: "DC 15 Wisdom save"),
            },
            ["item.wand-of-paralysis"] = new[] { P("Blue ray", "One creature within 60 feet. Paralyzed for 1 minute. " + Again, 1, save: "DC 15 Constitution save") },
            ["item.wand-of-enemy-detection"] = new[] { P("Find enemies", "For 1 minute you know the direction of the nearest hostile creature within 60 feet.", 1) },
            ["item.wand-of-secrets"] = new[] { P("Find secrets", "It points at the nearest secret door or trap within 30 feet.", 1) },
            ["item.wand-of-binding"] = new[] { new ItemPower { Label = "Assisted escape", Cost = 1, Reaction = true, Head = "Advantage", Text = "On a save against being paralyzed or restrained, or on a check to escape a grapple." } },
            ["item.wand-of-wonder"] = new[] { new ItemPower { Label = "Wave it", Cost = 1, Table = true, Text = "Spells from the wand have a save DC of 15 and a range of 120 feet." } },
            ["item.staff-of-swarming-insects"] = new[] { P("Insect cloud", "30 feet around you for 10 minutes: heavily obscured for everyone but you.", 1) },
            ["item.staff-of-charming"] = new[]
            {
                new ItemPower { Label = "Resist a charm", PerDay = 1, Head = "The failed save succeeds", Text = "Against an enchantment spell that targets only you." },
                new ItemPower { Label = "Turn it back", Cost = 1, Reaction = true, Head = "The spell hits its caster", Text = "After your save against an enchantment spell that targets only you." },
            },
            ["item.staff-of-thunder-and-lightning"] = new[]
            {
                P("Lightning strike", "A line 5 feet wide and 120 feet long.", day: 1, save: "DC 17 Dexterity save", half: true, dice: "9d6", kind: "lightning damage"),
                P("Thunderclap", "Everyone else within 60 feet; deafened for 1 minute on a failed save.", day: 1, save: "DC 17 Constitution save", half: true, dice: "2d6", kind: "thunder damage"),
            },
            ["item.staff-of-power"] = new[] { P("Break the staff", "Retributive strike: 50 percent that you are gone to another plane; otherwise you take 16 × the charges. Others within 30 feet: 8 × the charges up to 10 feet away, 6 × up to 20, 4 × up to 30.", save: "DC 17 Dexterity save", half: true) },
            ["item.staff-of-the-magi"] = new[]
            {
                P("Break the staff", "Retributive strike: 50 percent that you are gone to another plane; otherwise you take 16 × the charges. Others within 30 feet: 8 × the charges up to 10 feet away, 6 × up to 20, 4 × up to 30.", save: "DC 17 Dexterity save", half: true),
            },
            ["item.staff-of-the-python"] = new[] { new ItemPower { Label = "Throw it down", Head = "A giant constrictor snake", Text = "It does what you say. At 0 hit points it dies, and the staff is destroyed. A bonus action turns it back." } },
            ["item.rod-of-rulership"] = new[] { P("Command obedience", "Everyone you choose within 120 feet. Charmed for 8 hours, until you harm it.", day: 1, save: "DC 15 Wisdom save") },
            ["item.rod-of-alertness"] = new[] { new ItemPower { Label = "Protective aura", PerDay = 1, Head = "+1 for 10 minutes", Text = "Planted in the ground, it gives you and your friends within 60 feet +1 to Armor Class and saves, and you sense invisible enemies." } },
            ["item.rod-of-security"] = new[] { P("Open the paradise", "You and up to 199 willing creatures. Everyone regains hit points as if spending 1 hit die for each hour there.", days: 10) },
            ["item.rod-of-lordly-might"] = new[]
            {
                P("Drain life", "On a hit with the rod; you regain half of it.", day: 1, save: "DC 17 Constitution save", dice: "4d6", kind: "necrotic damage"),
                P("Paralyze", "On a hit with the rod: paralyzed for 1 minute. " + Again, day: 1, save: "DC 17 Strength save"),
                P("Terrify", "Everyone you choose within 30 feet. " + Frightened, day: 1, save: "DC 17 Wisdom save"),
            },
            // Weapons and armor
            ["item.mace-of-terror"] = new[] { P("Wave of terror", "Everyone you choose within 30 feet. " + Frightened, 1, save: "DC 15 Wisdom save") },
            ["item.hammer-of-thunderbolts"] = new[] { P("Thunderclap", "When you hurl it (range 20/60) and hit: the target and everyone within 30 feet of it. Stunned until the end of your next turn.", 1, save: "DC 17 Constitution save") },
            ["item.javelin-of-lightning"] = new[] { P("Lightning bolt", "A line 5 feet wide to the target, up to 120 feet away. Then attack the target: on a hit it takes the javelin's damage and 4d6 lightning.", day: 1, save: "DC 13 Dexterity save", half: true, dice: "4d6", kind: "lightning damage") },
            ["item.dancing-sword"] = new[] { P("Let it dance", "A bonus action: it flies up to 30 feet and attacks with your bonus. After the fourth attack it comes back to your hand.") },
            ["item.frost-brand"] = new[] { P("Put out flames", "When you draw it: all nonmagical flames within 30 feet. Once an hour.") },
            ["item.plate-armor-of-etherealness"] = new[] { P("Become ethereal", "For 10 minutes, or until you take the armor off or end it with an action.", day: 1) },
            // Wondrous items
            ["item.horn-of-blasting"] = new[] { P("Blow the horn", "A 30-foot cone; deafened for 1 minute on a failed save. Glass and crystal take 10d6.", save: "DC 15 Constitution save", half: true, dice: "5d6", kind: "thunder damage") },
            ["item.gem-of-brightness"] = new[]
            {
                P("Beam", "One creature within 60 feet. Blinded for 1 minute. " + Again, 1, save: "DC 15 Constitution save"),
                P("Flare", "Everyone in a 30-foot cone. Blinded for 1 minute. " + Again, 5, save: "DC 15 Constitution save"),
            },
            ["item.gem-of-seeing"] = new[] { P("Look through it", "Truesight 120 feet far, for 10 minutes.", 1) },
            ["item.robe-of-scintillating-colors"] = new[] { P("Dazzle", "Until the end of your next turn attacks against you have disadvantage. Whoever sees you within 30 feet: stunned until then.", 1, save: "DC 15 Wisdom save") },
            ["item.pipes-of-haunting"] = new[] { P("Play", "Everyone within 30 feet who hears it. " + Frightened + " You must be proficient with wind instruments.", 1, save: "DC 15 Wisdom save") },
            ["item.pipes-of-the-sewers"] = new[] { P("Call rats", "One swarm of rats for each charge, if there are enough within half a mile. You must be proficient with wind instruments.", 1, 3) },
            ["item.talisman-of-pure-good"] = new[] { P("Open the ground", "One creature within 120 feet that stands on the ground. If it is evil it falls into the fissure and is destroyed.", 1, save: "DC 20 Dexterity save") },
            ["item.talisman-of-ultimate-evil"] = new[] { P("Open the ground", "One creature within 120 feet that stands on the ground. If it is good it falls into the fissure and is destroyed.", 1, save: "DC 20 Dexterity save") },
            ["item.scarab-of-protection"] = new[] { new ItemPower { Label = "Succeed on the save", Cost = 1, Reaction = true, Head = "The failed save succeeds", Text = "Against a necromancy spell or a harmful effect of the undead." } },
            ["item.cube-of-force"] = new[]
            {
                P("Face 1", "Gases, wind and fog cannot pass, for 1 minute.", 1), P("Face 2", "Nothing that is not alive can pass, for 1 minute.", 2), P("Face 3", "Nothing alive can pass, for 1 minute.", 3),
                P("Face 4", "Spells cannot pass, for 1 minute.", 4), P("Face 5", "Nothing can pass, for 1 minute.", 5),
            },
            ["item.iron-bands-of-binding"] = new[] { new ItemPower { Label = "Throw", PerDay = 1, Dexterity = true, Text = "A Huge or smaller creature within 60 feet: restrained until you say the word. A DC 20 Strength check breaks the bands." } },
            ["item.bead-of-force"] = new[] { new ItemPower { Label = "Throw", Gone = true, Save = "DC 15 Dexterity save", Dice = "5d4", Kind = "force damage", Text = "Everyone within 10 feet of it, up to 60 feet away. Who fails is shut in a sphere of force for 1 minute." } },
            ["item.rope-of-entanglement"] = new[] { P("Entangle", "One creature within 20 feet: restrained. A DC 15 Strength or Dexterity check frees it.", save: "DC 15 Dexterity save") },
            ["item.dust-of-sneezing-and-choking"] = new[] { new ItemPower { Label = "Throw the dust", Gone = true, Save = "DC 15 Constitution save", Text = "You and everyone within 30 feet: incapacitated and suffocating. " + Again } },
            ["item.feather-token-whip"] = new[] { P("Whip", "For 1 hour. A bonus action attacks a creature within 10 feet of it; put the token away afterwards.", dice: "1d6 + 5", kind: "force damage", hit: 9) },
            ["item.gloves-of-missile-snaring"] = new[] { new ItemPower { Label = "Catch a missile", Reaction = true, Dice = "1d10", Kind = "less damage", Dexterity = true, Text = "With a free hand. At 0 damage you catch it." } },
            ["item.ioun-stone-of-regeneration"] = new[] { new ItemPower { Label = "An hour passes", Dice = "15", Kind = "hit points", Heals = true } },
            ["item.pearl-of-power"] = new[] { P("Regain a slot", day: 1) },
            ["item.chime-of-opening"] = new[] { new ItemPower { Label = "Strike", Pool = "10", Text = "One lock or latch within 120 feet opens. Everyone within 300 feet hears it." } },
            ["item.decanter-of-endless-water"] = new[] { P("Stream", "1 gallon of water."), P("Fountain", "5 gallons of water."), P("Geyser", "30 gallons, 30 feet far. A creature falls prone on a failed save.", save: "DC 13 Strength save", dice: "1d4", kind: "bludgeoning damage") },
            ["item.eversmoking-bottle"] = new[] { P("Open it", "Thick smoke for 60 feet around, 10 feet more each minute, up to 120 feet: heavily obscured.") },
            ["item.horn-of-valhalla-silver"] = new[] { Summon("Berserkers", 7, 0, "2d4 + 2") }, ["item.horn-of-valhalla-brass"] = new[] { Summon("Berserkers", 7, 0, "3d4 + 3", "You must be proficient with all simple weapons, or they attack you.") },
            ["item.horn-of-valhalla-bronze"] = new[] { Summon("Berserkers", 7, 0, "4d4 + 4", "You must be proficient with medium armor, or they attack you.") }, ["item.horn-of-valhalla-iron"] = new[] { Summon("Berserkers", 7, 0, "5d4 + 5", "You must be proficient with all martial weapons, or they attack you.") },
            ["item.bowl-of-commanding-water-elementals"] = new[] { Summon("A water elemental", day: 1, text: "As with the spell Conjure Elemental. The bowl must be full of water.") }, ["item.brazier-of-commanding-fire-elementals"] = new[] { Summon("A fire elemental", day: 1, text: "As with the spell Conjure Elemental, while a fire burns in it.") },
            ["item.censer-of-controlling-air-elementals"] = new[] { Summon("An air elemental", day: 1, text: "As with the spell Conjure Elemental, while incense burns in it.") }, ["item.stone-of-controlling-earth-elementals"] = new[] { Summon("An earth elemental", day: 1, text: "As with the spell Conjure Elemental. The stone must touch the ground.") },
            ["item.figurine-of-wondrous-power-bronze-griffon"] = new[] { Figurine("A griffon", 5, "6 hours") }, ["item.figurine-of-wondrous-power-ebony-fly"] = new[] { Figurine("A giant fly", 2, "12 hours") },
            ["item.figurine-of-wondrous-power-golden-lions"] = new[] { Figurine("A lion", 7, "1 hour") }, ["item.figurine-of-wondrous-power-marble-elephant"] = new[] { Figurine("An elephant", 7, "24 hours") },
            ["item.figurine-of-wondrous-power-obsidian-steed"] = new[] { Figurine("A nightmare", 5, "24 hours") }, ["item.figurine-of-wondrous-power-onyx-dog"] = new[] { Figurine("A mastiff", 7, "6 hours") },
            ["item.figurine-of-wondrous-power-serpentine-owl"] = new[] { Figurine("A giant owl", 2, "8 hours") }, ["item.figurine-of-wondrous-power-silver-raven"] = new[] { Figurine("A raven", 2, "12 hours") },
            ["item.bag-of-tricks-gray"] = new[] { Tricks }, ["item.bag-of-tricks-rust"] = new[] { Tricks }, ["item.bag-of-tricks-tan"] = new[] { Tricks },
            ["item.bag-of-beans"] = new[] { new ItemPower { Label = "Plant a bean", Table = true, Pool = "3d4", Text = "One minute after it was planted and watered." } },
            ["item.deck-of-illusions"] = new[] { new ItemPower { Label = "Draw a card", Table = true, Text = "Thrown to the ground within 30 feet, it becomes the illusion." } },
            ["item.deck-of-many-things"] = new[] { new ItemPower { Label = "Draw a card", Table = true, Text = "Say first how many you will draw. The effect of the card comes at once." } },
            ["item.efreeti-bottle"] = new[] { new ItemPower { Label = "Open it", Table = true, PerDay = 1 } },
            ["item.iron-flask"] = new[] { new ItemPower { Label = "Who is in it", Table = true, Text = "The flask can trap a creature from another plane within 60 feet: a DC 17 Wisdom save." } },
            ["item.robe-of-useful-items"] = new[] { new ItemPower { Label = "Pull off a patch", Table = true, Pool = "4d4", Text = "It becomes the real thing." } },
        };

        /// <summary>More on a hit, for charges or once a day: a button on the card of the attack.</summary>
        public static readonly Dictionary<string, ItemPower[]> OnHit = new Dictionary<string, ItemPower[]>
        {
            ["item.staff-of-power"] = new[] { P("Power strike", null, 1, dice: "1d6", kind: "force damage") },
            ["item.staff-of-striking"] = new[] { P("Striking", null, 1, 3, dice: "1d6", kind: "force damage") },
            ["item.staff-of-withering"] = new[] { P("Wither", "Or disadvantage for 1 hour on Strength and Constitution checks and saves.", 1, save: "DC 15 Constitution save", dice: "2d10", kind: "necrotic damage") },
            ["item.staff-of-thunder-and-lightning"] = new[]
            {
                P("Lightning", null, day: 1, dice: "2d6", kind: "lightning damage"),
                P("Thunder", "Or stunned until the end of your next turn.", day: 1, save: "DC 17 Constitution save"),
            },
            ["item.dagger-of-venom"] = new[] { P("Venom", "Or the poison damage, and poisoned for 1 minute. Coating the blade takes an action.", day: 1, save: "DC 15 Constitution save", dice: "2d10", kind: "poison damage") },
            ["item.arrow-of-slaying"] = new[] { P("Slaying", "Only a creature of its kind: half as much on a success.", save: "DC 17 Constitution save", dice: "6d10", kind: "piercing damage") },
        };

        /// <summary>Notes on the card of an attack: always, or on a 20 only.</summary>
        public static readonly Dictionary<string, (bool onTwenty, string note)> HitNotes = new Dictionary<string, (bool, string)>
        {
            ["item.sword-of-wounding"] = (false, "Once per turn it can wound: 1d4 necrotic damage at the start of each of the target's turns, until a DC 15 Constitution save."),
            ["item.mace-of-disruption"] = (false, "A fiend or undead left with 25 hit points or fewer: DC 15 Wisdom save or destroyed."),
            ["item.scimitar-of-speed"] = (false, "One more attack with it as a bonus action on each of your turns."),
            ["item.defender"] = (false, "Up to 3 of its bonus can go to your Armor Class until your next turn."),
            ["item.oathbow"] = (false, "Against the sworn enemy: advantage, no cover, no disadvantage for long range."),
            ["item.dwarven-thrower"] = (false, "Thrown (20/60) it flies back. A giant takes 2d8 more instead of 1d8."),
            ["item.vorpal-sword"] = (true, "The head comes off. A creature that cannot lose it takes 6d8 slashing damage more."),
            ["item.nine-lives-stealer"] = (true, "Below 100 hit points: DC 15 Constitution save or slain. Then use a charge."),
            ["item.sword-of-sharpness"] = (true, "Roll another d20: on a 20 a limb comes off."),
            ["item.hammer-of-thunderbolts"] = (true, "A giant: DC 17 Constitution save or it dies."),
            ["item.dragon-slayer"] = (false, "Dragons take 3d6 more."), ["item.giant-slayer"] = (false, "A giant that is hit: DC 15 Strength save or it falls prone."),
            ["item.mace-of-smiting"] = (true, "A construct takes 4d6 more instead of 2d6."),
        };

        /// <summary>What only the game or the story can decide. The item card shows the text.</summary>
        public static readonly HashSet<string> TextOnly = new HashSet<string>(("apparatus-of-the-crab bag-of-devouring dimensional-shackles folding-boat horseshoes-of-a-zephyr horseshoes-of-speed instant-fortress ioun-stone-of-absorption ioun-stone-of-greater-absorption"
            + " ioun-stone-of-reserve ring-of-spell-storing rod-of-absorption lantern-of-revealing manual-of-golems-clay manual-of-golems-flesh manual-of-golems-iron manual-of-golems-stone marvelous-pigments mirror-of-life-trapping portable-hole"
            + " rope-of-climbing sovereign-glue universal-solvent sphere-of-annihilation talisman-of-the-sphere well-of-many-worlds dust-of-disappearance dust-of-dryness feather-token-anchor feather-token-bird feather-token-fan feather-token-swan-boat"
            + " feather-token-tree figurine-of-wondrous-power-ivory-goats philter-of-love potion-of-water-breathing mithral-armor").Split(' ').Select(x => "item." + x));
    }
}
