using System.Collections.Generic;

namespace Adventure.Characters.UI
{
    /// <summary>Our own short lines about the races, their traits and the backgrounds (rules: D&amp;D 5e 2014, SRD 5.1).
    /// What is not here, homebrew for one, shows the compendium's words.</summary>
    internal static class RaceWords
    {
        public static string Of(string id) => Lines.TryGetValue(id ?? "", out var line) ? line : null;

        /// <summary>What the Bio slide suggests: age, height, weight, and a sentence about how long they live. Null for others.</summary>
        public static (string age, string height, string weight, string life)? Body(string raceId) =>
            Bodies.TryGetValue(raceId ?? "", out var body) ? body : ((string, string, string, string)?)null;

        static readonly Dictionary<string, (string, string, string, string)> Bodies = new Dictionary<string, (string, string, string, string)>
        {
            ["race.dwarf"] = ("50 to 350 years", "4 to 5 feet", "about 150 lb", "Dwarves count as young until they are 50 and live about 350 years."),
            ["race.elf"] = ("100 to 750 years", "5 to 6 feet", null, "Elves come of age around 100 and can live to 750."),
            ["race.halfling"] = ("20 to 150 years", "about 3 feet", "about 40 lb", "Halflings are grown at 20 and often live to 150."),
            ["race.human"] = ("18 to 90 years", "5 to 6 feet", null, "Humans are grown in their late teens and live less than a century."),
            ["race.dragonborn"] = ("15 to 80 years", "over 6 feet", "about 250 lb", "Dragonborn are grown by 15 and live to around 80."),
            ["race.gnome"] = ("40 to 450 years", "3 to 4 feet", "about 40 lb", "Gnomes settle down around 40 and can see almost 500 years."),
            ["race.half-elf"] = ("20 to 180 years", "5 to 6 feet", null, "Half-elves are grown around 20 and often pass 180."),
            ["race.half-orc"] = ("14 to 75 years", "5 feet or more", null, "Half-orcs are grown around 14 and rarely live past 75."),
            ["race.tiefling"] = ("18 to 95 years", "5 to 6 feet", null, "Tieflings grow up as fast as humans and live a few years longer."),
        };

        static readonly Dictionary<string, string> Lines = new Dictionary<string, string>
        {
            ["race.dwarf"] = "As stubborn as the stone they carve. Dwarves keep their oaths, their grudges and the best forges under the mountains.",
            ["race.elf"] = "Long-lived and graceful, at home between silver trees and starlight.",
            ["race.halfling"] = "Small folk with warm hearths and light feet. Trouble finds them now and then, and luck gets them out again.",
            ["race.human"] = "Restless and quick to learn, always one harbor further. What others do in centuries, humans try before supper.",
            ["race.dragonborn"] = "Proud heirs of dragons, with scales for skin and a breath that kills. Honor and clan come before life itself.",
            ["race.gnome"] = "Bright eyes, busy hands and a question for everything. Gnomes find the world far too interesting to be afraid of it.",
            ["race.half-elf"] = "Between two worlds and at ease in many. They have an elf's grace, a human's drive and a way with people.",
            ["race.half-orc"] = "Strong, scarred and very hard to stop. Half-orcs feel everything deeply, and fight the same way.",
            ["race.tiefling"] = "An old bargain left them horns, embers in the blood and the stares of strangers. What they make of it is their own choice.",
            ["subrace.hill-dwarf"] = "Hill dwarves are the hardiest of all.",
            ["subrace.high-elf"] = "High elves study magic as others learn to walk.",
            ["subrace.lightfoot-halfling"] = "Lightfoots are the friendliest, and the hardest to spot.",
            ["subrace.rock-gnome"] = "Rock gnomes would rather take a thing apart than leave it be.",

            ["trait.darkvision"] = "See 60 feet in the dark, in shades of gray.",
            ["trait.fey-ancestry"] = "Advantage against being charmed, and magic can\u2019t put you to sleep.",
            ["trait.trance"] = "Four hours of meditation replace a night\u2019s sleep.",
            ["trait.keen-senses"] = "You are proficient in Perception.",
            ["trait.elf-weapon-training"] = "Longsword, shortsword, shortbow and longbow.",
            ["trait.high-elf-cantrip"] = "Choose one wizard cantrip. You cast it with Intelligence.",
            ["trait.extra-language"] = "Choose one language to speak, read and write.",
            ["trait.dwarven-resilience"] = "Advantage on saves against poison, and half damage from it.",
            ["trait.stonecunning"] = "Twice your proficiency bonus on History checks about stonework.",
            ["trait.dwarven-combat-training"] = "Battleaxe, handaxe, light hammer and warhammer.",
            ["trait.dwarven-toughness"] = "One more hit point at every level.",
            ["trait.tool-proficiency"] = "Choose the craft you learned at home.",
            ["trait.brave"] = "Advantage on saves against being frightened.",
            ["trait.halfling-nimbleness"] = "Move through the space of anyone larger than you.",
            ["trait.lucky"] = "Reroll a 1 on attack rolls, ability checks and saving throws.",
            ["trait.naturally-stealthy"] = "Hide behind any creature that is larger than you.",
            ["trait.draconic-ancestry"] = "Choose your dragon. It decides your breath and what you resist.",
            ["trait.breath-weapon"] = "Once per rest, 2d6 damage to all in the area. A save halves it.",
            ["trait.damage-resistance"] = "Half damage from your dragon\u2019s element.",
            ["trait.gnome-cunning"] = "Advantage on Int, Wis and Cha saves against magic.",
            ["trait.artificers-lore"] = "Twice your proficiency bonus on History checks about magic items, alchemy and machines.",
            ["trait.tinker"] = "Tinker\u2019s tools, and the small clockwork devices you build with them.",
            ["trait.skill-versatility"] = "Choose two skills to be proficient in.",
            ["trait.savage-attacks"] = "One more weapon die on a critical hit in melee.",
            ["trait.relentless-endurance"] = "Once per long rest, drop to 1 hit point instead of 0.",
            ["trait.menacing"] = "You are proficient in Intimidation.",
            ["trait.hellish-resistance"] = "Half damage from fire.",
            ["trait.infernal-legacy"] = "The Thaumaturgy cantrip now, and more dark magic at levels 3 and 5.",

            ["background.acolyte"] = "You grew up in the service of a temple, between lamps, hymns and holy days. Its doors are still open to you.",
            ["background.criminal"] = "You lived by quick fingers and quicker exits. Somewhere there is a door you still cannot walk past.",
            ["background.sage"] = "You spent your years among shelves and candle ends, chasing one question through a thousand pages.",
            ["background.soldier"] = "You marched, you held the line, and you came home. Not all of you did.",
            ["background.survivor"] = "Everyone else died and you did not. You have been asking why ever since.",
            ["background.grave-keeper"] = "You dug the graves, lit the lamps and kept the dead company. They were never the frightening ones.",
            ["background.runaway-noble"] = "You climbed out of a high window with a ring, a good coat and no plan at all.",
            ["background.bonesetter"] = "You set bones, stitched wounds and learned what a body can live through. It is more than most people think.",
            ["background.failed-apprentice"] = "A wizard taught you, until the day of the accident. You left with half a spell and singed sleeves.",
            ["background.caravan-guard"] = "You walked beside the wagons from one end of the land to the other, and watched every hill on the way.",
            ["background.dragons-captive"] = "A dragon kept you for years, among its gold and its moods. Then one day you got out.",
            ["background.witchs-child"] = "You were raised deep in the woods by someone the village feared. They were not entirely wrong.",
            ["background.tomb-robber"] = "You opened a grave that should have stayed shut. You took what was in it anyway.",
            ["background.pit-fighter"] = "You bled in the sand for a cheering crowd, until you had won enough to buy yourself free.",
            ["background.disgraced-squire"] = "Your knight died, and people say it was your fault. You kept the shield.",
        };
    }
}
