# Character options

[Compendium](../README.md) · [Source and license](../SOURCES.md)

**2014 SRD 5.1** · [Compare races](races/README.md) · [Compare classes](classes/README.md) · [Advancement rules](../rules/quick-reference.md#advance-a-character)

These rules describe possible character builds. They leave campaign availability, cultures, history and beliefs to the setting.

## Races and subraces

[Dwarf](races/dwarf.md) (Hill Dwarf) · [Elf](races/elf.md) (High Elf) · [Halfling](races/halfling.md) (Lightfoot Halfling) · [Human](races/human.md) · [Dragonborn](races/dragonborn.md) · [Gnome](races/gnome.md) (Rock Gnome) · [Half-Elf](races/half-elf.md) · [Half-Orc](races/half-orc.md) · [Tiefling](races/tiefling.md)

## Classes and subclasses

Open a class for starting choices and progression. The feature guides include optional abilities, prerequisites and spell lists where applicable. For data, combine the [class](classes.json) level with the applicable [subclass](subclasses.json) row at that level. A subclass row adds features to the base level.

| Class | Hit die | Saves | SRD subclass | Levels | Features |
|---|---|---|---|---|---|
| [Barbarian](classes/barbarian.md) | d12 | STR / CON | Berserker | [1–20](levels/barbarian.json) | [Features](classes/barbarian-features.md) |
| [Bard](classes/bard.md) | d8 | DEX / CHA | Lore | [1–20](levels/bard.json) | [Features](classes/bard-features.md) |
| [Cleric](classes/cleric.md) | d8 | WIS / CHA | Life | [1–20](levels/cleric.json) | [Features](classes/cleric-features.md) |
| [Druid](classes/druid.md) | d8 | INT / WIS | Land | [1–20](levels/druid.json) | [Features](classes/druid-features.md) |
| [Fighter](classes/fighter.md) | d10 | STR / CON | Champion | [1–20](levels/fighter.json) | [Features](classes/fighter-features.md) |
| [Monk](classes/monk.md) | d8 | STR / DEX | Open Hand | [1–20](levels/monk.json) | [Features](classes/monk-features.md) |
| [Paladin](classes/paladin.md) | d10 | WIS / CHA | Devotion | [1–20](levels/paladin.json) | [Features](classes/paladin-features.md) |
| [Ranger](classes/ranger.md) | d10 | STR / DEX | Hunter | [1–20](levels/ranger.json) | [Features](classes/ranger-features.md) |
| [Rogue](classes/rogue.md) | d8 | DEX / INT | Thief | [1–20](levels/rogue.json) | [Features](classes/rogue-features.md) |
| [Sorcerer](classes/sorcerer.md) | d6 | CON / CHA | Draconic | [1–20](levels/sorcerer.json) | [Features](classes/sorcerer-features.md) |
| [Warlock](classes/warlock.md) | d8 | WIS / CHA | Fiend | [1–20](levels/warlock.json) | [Features](classes/warlock-features.md) |
| [Wizard](classes/wizard.md) | d6 | INT / WIS | Evocation | [1–20](levels/wizard.json) | [Features](classes/wizard-features.md) |

## Building a character

Choose a [race](races.json), applicable [subrace](subraces.json) and [traits](traits.json). Look up [languages](languages.json), [alignments](alignments.json), [backgrounds](backgrounds.json) and [feats](feats.json). The backgrounds are four from the SRD (5.1 and 5.2.1) and eleven made for this game ([source](../tools/backgrounds.mjs)). The only SRD feat is Grappler. These are reference options for future character creation.

For [proficiencies](proficiencies.json) and equipment options, use [gear choices](gear-choices.json) to resolve categories into mundane gear IDs. A choice counts options, so a single option can contain a bundle. Resolve skill, saving throw and equipment proficiencies against their specific reference IDs.

Starting ammunition counts individual arrows or bolts. Store prices apply to the listed lot. A subclass spell may depend on a choice such as terrain. Consult the class text before granting abilities. No character or campaign state is stored here.
