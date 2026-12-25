using System.Collections.Generic;

namespace Adventure.Characters.UI
{
    /// <summary>Our own short lines about the classes and their level 1 features (rules: D&amp;D 5e 2014, SRD 5.1).
    /// What is not here, homebrew for one, shows the compendium's summary.</summary>
    internal static class ClassWords
    {
        public static string Of(string id) => Lines.TryGetValue(id ?? "", out var line) ? line : null;

        static readonly Dictionary<string, string> Lines = new Dictionary<string, string>
        {
            ["class.barbarian"] = "Anger is your armor. You rage through blows that would drop anyone else and hit back harder.",
            ["class.bard"] = "Your art is magic. You lift your friends, beguile your foes and know a little of everything.",
            ["class.cleric"] = "You carry the power of a god into the world: healing for the wounded, ruin for the wicked, and armor enough for both.",
            ["class.druid"] = "Nature answers when you call. You cast with root, storm and flame, and will one day walk as a beast.",
            ["class.fighter"] = "Master of every weapon and every suit of armor. You choose a style, train harder than anyone and outlast them all.",
            ["class.monk"] = "Your body is the weapon. Quick, unarmored and hard to pin down, you strike twice while others draw.",
            ["class.paladin"] = "A warrior bound by an oath. Heavy armor, a healing touch, and holy magic from level 2.",
            ["class.ranger"] = "Hunter of the wild places. You know your prey and your land, and never lose a trail. Magic follows at level 2.",
            ["class.rogue"] = "One good hit in the right place. You live by skill, stealth and locks that open for you.",
            ["class.sorcerer"] = "You never studied magic: you were born with it. Few spells, but they are part of you.",
            ["class.warlock"] = "You struck a bargain with something vast. It lends you few spell slots, but they return after a short rest.",
            ["class.wizard"] = "Magic as a science. You bend the world with formulas from your own spellbook, and every page you add makes you stronger.",

            ["feature.rage"] = "Twice per long rest, for up to a minute: +2 damage with Strength melee attacks, and half damage from weapons.",
            ["feature.barbarian-unarmored-defense"] = "Without armor your AC is 10 + Dex + Con. A shield still counts.",
            ["feature.spellcasting-bard"] = "Two cantrips, four level 1 spells and two spell slots. You choose them in the Spells step.",
            ["feature.bardic-inspiration-d6"] = "As a bonus action, give an ally a d6 to add to one roll. As many times per long rest as your Cha modifier.",
            ["feature.spellcasting-cleric"] = "Three cantrips and two spell slots. Each day you prepare Wis modifier + 1 spells from the whole cleric list.",
            ["feature.divine-domain"] = "The side of your god that you serve. It adds spells and powers.",
            ["feature.domain-spells-1"] = "Your domain's spells are always prepared and do not count against your limit.",
            ["feature.bonus-proficiency"] = "You are trained in heavy armor.",
            ["feature.disciple-of-life"] = "Your healing spells of level 1 and up restore 2 + the spell's level more hit points.",
            ["feature.spellcasting-druid"] = "Two cantrips and two spell slots. Each day you prepare Wis modifier + 1 spells from the whole druid list.",
            ["feature.druidic"] = "The druids' secret language. You can leave hidden messages that other druids notice at once.",
            ["feature.fighter-fighting-style"] = "One way of fighting that you do better than others. Choose it below.",
            ["feature.second-wind"] = "As a bonus action, regain 1d10 + your fighter level hit points. Once per short rest.",
            ["feature.monk-unarmored-defense"] = "Without armor or shield your AC is 10 + Dex + Wis.",
            ["feature.martial-arts"] = "Unarmed strikes and monk weapons use Dexterity and deal at least 1d4. After such an attack, strike unarmed as a bonus action.",
            ["feature.divine-sense"] = "As an action, sense celestials, fiends and undead within 60 feet. 1 + Cha modifier times per long rest.",
            ["feature.lay-on-hands"] = "A pool of 5 hit points per paladin level to heal with your touch. 5 of them cure a disease or a poison.",
            ["feature.favored-enemy-1-type"] = "Advantage on tracking one kind of enemy and on recalling facts about it, and one of its languages, if it speaks any.",
            ["feature.natural-explorer-1-terrain-type"] = "In one kind of terrain you travel fast, never get lost and find twice the food.",
            ["feature.rogue-expertise-1"] = "Two of your skills, or one and thieves' tools, count your proficiency bonus twice.",
            ["feature.sneak-attack"] = "Once per turn, +1d6 damage with a finesse or ranged weapon when you have advantage, or an ally is next to the target.",
            ["feature.thieves-cant"] = "The secret talk and signs of thieves, hidden in ordinary conversation.",
            ["feature.spellcasting-sorcerer"] = "Four cantrips, two level 1 spells and two spell slots. You choose them in the Spells step.",
            ["feature.sorcerous-origin"] = "Where your magic comes from. It adds powers of its own.",
            ["feature.dragon-ancestor"] = "The dragon in your blood. You know Draconic, and proficiency counts twice on Charisma checks with dragons.",
            ["feature.draconic-resilience"] = "+1 hit point per sorcerer level, and without armor your AC is 13 + Dex.",
            ["feature.otherworldly-patron"] = "The being you made your pact with. It adds spells and powers.",
            ["feature.pact-magic"] = "Two cantrips, two level 1 spells and one spell slot, which returns after a short rest.",
            ["feature.dark-ones-blessing"] = "When you bring a hostile creature to 0 hit points, gain Cha modifier + warlock level temporary hit points.",
            ["feature.spellcasting-wizard"] = "Your spellbook starts with six level 1 spells. You choose them, and three cantrips, in the Spells step.",
            ["feature.arcane-recovery"] = "Once per day, after a short rest, regain spell slots worth half your wizard level, rounded up.",
        };
    }
}
