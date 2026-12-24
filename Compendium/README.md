# Adventure compendium

**Fifth edition • 2014 • SRD 5.1**
Open a section to browse the rules on GitHub. Each catalog includes JSON for later game development.

| Section | Inside | Try it |
| --- | --- | --- |
| [Rules](rules/README.md) | Checks, combat, travel, rests, hazards, spellcasting, gear and conditions | [Rolling a d20](rules/d20.md) · [Quick reference](rules/quick-reference.md) · [Damage and healing](rules/combat.md#damage-and-healing) |
| [Spellbook](spells/README.md) | 319 spell cards, from cantrips through level 9, and eight schools | [Fireball](spells/level-3.md#fireball) · [Shield](spells/level-1.md#shield) |
| [Equipment](equipment/README.md) | 237 entries including 37 weapons, 13 armor and shield options, packs, tools, mounts and vehicles | [Weapons](equipment/README.md#weapons) · [Armor](equipment/README.md#armor-and-shields) |
| [Magic items](items/README.md) | 240 main entries and 126 variants, with rarity and attunement | [Potions](items/README.md#potions) · [Wands](items/README.md#wands) |
| [Races](characters/races/README.md) | 9 races, 4 subraces, ability increases, languages, traits and character choices | [Dragonborn ancestry](characters/races/dragonborn.md#draconic-ancestry) · [High Elf](characters/races/elf.md#high-elf) |
| [Classes](characters/classes/README.md) | 12 classes and 12 subclasses, starting loadouts, levels 1–20, resources and spell lists | [Wizard progression](characters/classes/wizard.md#progression) · [Fighter features](characters/classes/fighter-features.md) |
| [Monsters](monsters/README.md) | 138 SRD monsters and NPCs up to challenge rating 1, as stat block cards and data | [Goblin](monsters/cr-1-4.md#goblin) · [Brown Bear](monsters/cr-1.md#brown-bear) |
| [Character data](characters/README.md) | Linked definitions, backgrounds, feats and proficiencies | [Class data](characters/classes.json) · [Race data](characters/races.json) |

This is a design reference. It sits outside Unity's Assets folder. The map runs independently. Spell effects, combat, inventory state, campaign geography and religions are outside this data layer. Coverage follows the open SRD selection, without the setting appendix. Monsters so far go up to challenge rating 1 (`MAX_CR` in [monsters.mjs](tools/monsters.mjs)). See [sources, changes and licenses](SOURCES.md).

## Use the data

Each JSON file is an array of definitions. Resolve references by exact `id` across files. Names are display text. For example, `spell.shield`, `gear.shield` and `item.shield` identify a spell, mundane gear and a family of enchanted shields. Never infer a rule from a shared display name.

- **Spell detail** displays the casting requirements and text together. Use tags for search. Read the higher-level text before designing a scaled effect.
- **Inventory** would store a definition ID plus quantity, owner and any changing state. A pack's contents use gear IDs. A specific magic item may point to a parent for common rules.
- **Character options** reference classes, levels, features, proficiencies and equipment choices. Follow the prerequisites on subclass spells before treating a spell as available.
- **Structured fields** sit next to the text for game code: spells have `casting`, `rangeKind`/`rangeFt`, `areaOfEffect`, `durationKind`/`durationTime`, `saveSuccess`, `damage` and `healing` by slot or character level, and `materialCost`. Magic items have `charges`, `spells`, `bonuses`, `abilityScores`, resistances and `consumable`. Class features have `activation`, `uses`, `resource` and `spends`, and racial traits have `darkvisionFt`, `damageResistances` and `saveAdvantages`. A field is present only where the text is unambiguous. The description remains the authority. See the [spellbook](spells/README.md) and [magic items](items/README.md) notes.

All measurements retain the tabletop units. The map uses kilometers. No conversion or map placement happens here.

## Maintain the collection

From the repository root with Node.js 24, run `node Compendium/tools/check.mjs` offline. No packages are required.

To regenerate, make changes in [tools](tools/) and use a separate checkout of the pinned transcription. This rewrites generated JSON, chapter text and indexes. Keep hand-authored guides and notices under version control.

```sh
git clone https://github.com/5e-bits/5e-database.git ../5e-database
git -C ../5e-database checkout a6212beb4b278917c2cff41c2b04c4ef4f3e0d6f
node Compendium/tools/build.mjs ../5e-database
node Compendium/tools/check.mjs
git diff -- Compendium
```

To rebuild one section, append `rules`, `equipment`, `items`, `spells`, `features`, `classes` or `monsters` to the build command. The rules step includes character data. Rebuild the two class guide steps (`features classes`) after their character, equipment or spell data changes. Race guides are hand-authored.
