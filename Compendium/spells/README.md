# Spellbook

319 spells from the 2014 rules. Choose a level to read the spell cards or open its JSON for game data. [Sources and credits](../SOURCES.md)

Spell level | Spells | Rituals | Concentration | Data
---|---:|---:|---:|---
[Cantrips](level-0.md) | 24 | 0 | 4 | [JSON](level-0.json)
[Level 1](level-1.md) | 49 | 11 | 16 | [JSON](level-1.json)
[Level 2](level-2.md) | 54 | 6 | 26 | [JSON](level-2.json)
[Level 3](level-3.md) | 42 | 5 | 18 | [JSON](level-3.json)
[Level 4](level-4.md) | 31 | 1 | 17 | [JSON](level-4.json)
[Level 5](level-5.md) | 37 | 4 | 16 | [JSON](level-5.json)
[Level 6](level-6.md) | 31 | 2 | 11 | [JSON](level-6.json)
[Level 7](level-7.md) | 20 | 0 | 5 | [JSON](level-7.json)
[Level 8](level-8.md) | 16 | 0 | 8 | [JSON](level-8.json)
[Level 9](level-9.md) | 15 | 0 | 5 | [JSON](level-9.json)

## Schools

[School data](schools.json)

**Abjuration** — Abjuration spells are protective in nature, though some of them have aggressive uses. They create magical barriers, negate harmful effects, harm trespassers, or banish creatures to other planes of existence.

**Conjuration** — Conjuration spells involve the transportation of objects and creatures from one location to another. Some spells summon creatures or objects to the caster's side, whereas others allow the caster to teleport to another location. Some conjurations create objects or effects out of nothing.

**Divination** — Divination spells reveal information, whether in the form of secrets long forgotten, glimpses of the future, the locations of hidden things, the truth behind illusions, or visions of distant people or places.

**Enchantment** — Enchantment spells affect the minds of others, influencing or controlling their behavior. Such spells can make enemies see the caster as a friend, force creatures to take a course of action, or even control another creature like a puppet.

**Evocation** — Evocation spells manipulate magical energy to produce a desired effect. Some call up blasts of fire or lightning. Others channel positive energy to heal wounds.

**Illusion** — Illusion spells deceive the senses or minds of others. They cause people to see things that are not there, to miss things that are there, to hear phantom noises, or to remember things that never happened. Some illusions create phantom images that any creature can see, but the most insidious illusions plant an image directly in the mind of a creature.

**Necromancy** — Necromancy spells manipulate the energies of life and death. Such spells can grant an extra reserve of life force, drain the life energy from another creature, create the undead, or even bring the dead back to life.

**Transmutation** — Transmutation spells change the properties of a creature, object, or environment. They might turn an enemy into a harmless creature, bolster the strength of an ally, make an object move at the caster's command, or enhance a creature's innate healing abilities to rapidly recover from injury.

## Reading a spell record

- Use the stable `id` for references. A cantrip has level 0. The two flags `ritual` and `concentration` are independent.
- `classIds` lists base spell lists. `subclassIds` links named subclass spell tables. Availability may depend on level, terrain or other choices. General features such as Magical Secrets are separate.
- Components use V for verbal, S for somatic and M for material. Keep the material text with the components to preserve costs and consumption. Reaction spells include their trigger.
- `description` and `higherLevels` preserve rules, choices, dice and tables as ordered Markdown lines. Cantrip scaling can appear in the description.
- `attackTypes`, `saveAbilityIds` and `damageTypeIds` are search tags for terms mentioned in the text. A resistance may also mention damage. Empty lists do not rule out indirect effects.
- Keep targeting, saving throws and damage resolution outside the catalog. For example, Eldritch Blast gains beams and Fire Bolt gains damage dice. Their scaling requires different handling.
- Structured fields repeat the text as data: `casting`, `rangeKind` and `rangeFt`, `areaOfEffect` (feet), `durationKind` and `durationTime`, `saveSuccess`, `materialCost` and `materialConsumed`. `damage` lists dice by slot level or by character level, with `instances` for darts, rays and beams. `healing`, `temporaryHitPoints` and `hitPointMaximumIncrease` use the same tables. `MOD` means the spellcasting ability modifier. A missing field means the text is the only source.
