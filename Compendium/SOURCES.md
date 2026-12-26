# Sources and reuse

## Rules text and tables

This work includes material taken from the System Reference Document 5.1 (“SRD 5.1”) by Wizards of the Coast LLC and available at https://dnd.wizards.com/resources/systems-reference-document. The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License available at https://creativecommons.org/licenses/by/4.0/legalcode.

This work includes material from the System Reference Document 5.2.1 (“SRD 5.2.1”) by Wizards of the Coast LLC, available at https://www.dndbeyond.com/srd. The SRD 5.2.1 is licensed under the Creative Commons Attribution 4.0 International License, available at https://creativecommons.org/licenses/by/4.0/legalcode.

From SRD 5.2.1 come only the names, skills, tools and starting gear of the Criminal, Sage and Soldier backgrounds. Everything else from Wizards is SRD 5.1. Both notices belong on the credits page of the game.

[Official English SRD 5.1 PDF](https://media.dndbeyond.com/compendium-images/srd/5.1/SRD_CC_v5.1.pdf) · [Version guide](https://www.dndbeyond.com/srd)

## Structured transcription

The import uses the English 2014 files in [5e-bits/5e-database at a6212be](https://github.com/5e-bits/5e-database/tree/a6212beb4b278917c2cff41c2b04c4ef4f3e0d6f/src/2014/en). See the [included MIT notice](5e-bits-LICENSE.txt) for the database. The SRD material retains the attribution above. No third-party illustrations, audio or API services are included.

## Changes

The [d20 reference](rules/d20.md) and the accompanying Unity roller adapt the SRD 5.1 rules on ability scores, combat and saving throws. The examples, interface and implementation are original to this project.

Structured spell, item, feature and trait fields are derived from the database's structured data and from unambiguous SRD text. Hand-checked corrections include the areas of Flame Strike, Fire Storm, Move Earth and Storm of Vengeance, the save outcome of Dominate Person, missing higher-level damage rows, and per-dart Magic Missile damage. See [spells.mjs](tools/spells.mjs), [items.mjs](tools/items.mjs) and [characters.mjs](tools/characters.mjs).

The collection reorganizes and adapts that material into local identifiers, typed relationships, level and category groups, Markdown guides and design notes. It excludes the setting appendix. All SRD monster stat blocks are included (334 entries: lycanthropes and the vampire have one per form); [monsters.mjs](tools/monsters.mjs) records the corrections to their transcription (XP, condition immunities, skills, passive Perception, armor class, the kraken's attack bonus, the assassin's Sneak Attack average, the drider's Dancing Lights level, multiattack parts and text typos). Abilities limited to a form ("Claw (Oni Form Only)") keep the plain name with the forms listed. A saving throw the creature itself makes, such as to keep a swallowed target, is left out of the save fields. The quick reference includes original examples. Corrections to the transcription include the Life Domain's Guardian of Faith, equipment lots and weights, missing magic shields, spell metadata and several item statistics. See the [conversion scripts](tools/) for the specific changes.

The [race](characters/races/README.md) and [class](characters/classes/README.md) guides draw on SRD 5.1 pp. 3–59. They summarize mechanics and include worked examples. Class references also reproduce feature rules and link to spell cards. The character data omits racial alignment defaults and replaces subclass flavor text with mechanical summaries. The [character corrections](tools/characters.mjs) include dwarf speed, breath weapon widths, starting quivers, Circle Spells, rage uses, Wild Shape, rogue improvements, Metamagic and invocations.

The [backgrounds](characters/backgrounds.json) come from [backgrounds.mjs](tools/backgrounds.mjs). Acolyte keeps its SRD 5.1 personality tables, gets the book, vestments and incense the transcription left out, and has a new feature in place of Shelter of the Faithful. Criminal, Sage and Soldier leave out the ability scores and feats of SRD 5.2.1, add a language, and the Soldier's gaming set is a dice set. Their perks and personality tables are original to this project, and so are the other eleven backgrounds.

Keep these notices with reused content and note further adaptations. Check the official document for disputed details before implementing gameplay. This collection has structural checks and selected comparisons with the SRD. Individual descriptions have not all been proofread.
