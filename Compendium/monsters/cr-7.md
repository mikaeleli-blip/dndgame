# Challenge 7

[Monsters](README.md) · [Data](cr-7.json) · [Credits](../SOURCES.md)

Monster | Type | AC | HP | Speed
---|---|---:|---:|---
[Giant Ape](#giant-ape) | Huge beast | 12 | 157 | 40 ft., climb 40 ft.
[Oni](#oni) | Large giant | 16 | 110 | 30 ft., fly 30 ft.
[Shield Guardian](#shield-guardian) | Large construct | 17 | 142 | 30 ft.
[Stone Giant](#stone-giant) | Huge giant | 17 | 126 | 40 ft.
[Young Black Dragon](#young-black-dragon) | Large dragon | 18 | 127 | 40 ft., fly 80 ft., swim 40 ft.
[Young Copper Dragon](#young-copper-dragon) | Large dragon | 17 | 119 | 40 ft., climb 40 ft., fly 80 ft.

## Giant Ape

Huge beast, unaligned · `monster.giant-ape`

- **Armor Class** 12
- **Hit Points** 157 (15d12 + 60)
- **Speed** 40 ft., climb 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
23 (+6) | 14 (+2) | 18 (+4) | 7 (−2) | 12 (+1) | 7 (−2)

- **Skills** Athletics +9, Perception +4
- **Senses** passive Perception 14
- **Languages** —
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

**Actions**

***Multiattack.*** The ape makes two fist attacks.

***Fist.*** *Melee Weapon Attack:* +9 to hit, reach 10 ft., one target. *Hit:* 22 (3d10 + 6) bludgeoning damage.

***Rock.*** *Ranged Weapon Attack:* +9 to hit, range 50/100 ft., one target. *Hit:* 30 (7d6 + 6) bludgeoning damage.

## Oni

Large giant, lawful evil · `monster.oni`

- **Armor Class** 16 (chain mail)
- **Hit Points** 110 (13d10 + 39)
- **Speed** 30 ft., fly 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 11 (+0) | 16 (+3) | 14 (+2) | 12 (+1) | 15 (+2)

- **Saving Throws** Dex +3, Con +6, Wis +4, Cha +5
- **Skills** Arcana +5, Deception +8, Perception +4
- **Senses** darkvision 60 ft., passive Perception 14
- **Languages** Common, Giant
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

***Innate Spellcasting.*** The oni's innate spellcasting ability is Charisma (spell save DC 13). The oni can innately cast the following spells, requiring no material components:

- At will: [darkness](../spells/level-2.md#darkness), [invisibility](../spells/level-2.md#invisibility)
- 1/day each: [charm person](../spells/level-1.md#charm-person), [cone of cold](../spells/level-5.md#cone-of-cold), [gaseous form](../spells/level-3.md#gaseous-form), [sleep](../spells/level-1.md#sleep)

***Magic Weapons.*** The oni's weapon attacks are magical.

***Regeneration.*** The oni regains 10 hit points at the start of its turn if it has at least 1 hit point.

**Actions**

***Multiattack.*** The oni makes two attacks, either with its claws or its glaive.

***Claw (Oni Form Only).*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 8 (1d8 + 4) slashing damage.

***Glaive.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one target. *Hit:* 15 (2d10 + 4) slashing damage, or 9 (1d10 + 4) slashing damage in Small or Medium form.

***Change Shape.*** The oni magically polymorphs into a Small or Medium humanoid, into a Large giant, or back into its true form. Other than its size, its statistics are the same in each form. The only equipment that is transformed is its glaive, which shrinks so that it can be wielded in humanoid form. If the oni dies, it reverts to its true form, and its glaive reverts to its normal size.

## Shield Guardian

Large construct, unaligned · `monster.shield-guardian`

- **Armor Class** 17 (natural armor)
- **Hit Points** 142 (15d10 + 60)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 8 (−1) | 18 (+4) | 7 (−2) | 10 (+0) | 3 (−4)

- **Damage Immunities** poison
- **Condition Immunities** charmed, exhaustion, frightened, paralyzed, poisoned
- **Senses** blindsight 10 ft., darkvision 60 ft., passive Perception 10
- **Languages** understands commands given in any language but can't speak
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

***Bound.*** The shield guardian is magically bound to an amulet. As long as the guardian and its amulet are on the same plane of existence, the amulet's wearer can telepathically call the guardian to travel to it, and the guardian knows the distance and direction to the amulet. If the guardian is within 60 feet of the amulet's wearer, half of any damage the wearer takes (rounded up) is transferred to the guardian.

***Regeneration.*** The shield guardian regains 10 hit points at the start of its turn if it has at least 1 hit. point.

***Spell Storing.*** A spellcaster who wears the shield guardian's amulet can cause the guardian to store one spell of 4th level or lower. To do so, the wearer must cast the spell on the guardian. The spell has no effect but is stored within the guardian. When commanded to do so by the wearer or when a situation arises that was predefined by the spellcaster, the guardian casts the stored spell with any parameters set by the original caster, requiring no components. When the spell is cast or a new spell is stored, any previously stored spell is lost.

**Actions**

***Multiattack.*** The guardian makes two fist attacks.

***Fist.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) bludgeoning damage.

**Reactions**

***Shield.*** When a creature makes an attack against the wearer of the guardian's amulet, the guardian grants a +2 bonus to the wearer's AC if the guardian is within 5 feet of the wearer.

## Stone Giant

Huge giant, neutral · `monster.stone-giant`

- **Armor Class** 17 (natural armor)
- **Hit Points** 126 (11d12 + 55)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
23 (+6) | 15 (+2) | 20 (+5) | 10 (+0) | 12 (+1) | 9 (−1)

- **Saving Throws** Dex +5, Con +8, Wis +4
- **Skills** Athletics +12, Perception +4
- **Senses** darkvision 60 ft., passive Perception 14
- **Languages** Giant
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

***Stone Camouflage.*** The giant has advantage on Dexterity (Stealth) checks made to hide in rocky terrain.

**Actions**

***Multiattack.*** The giant makes two greatclub attacks.

***Greatclub.*** *Melee Weapon Attack:* +9 to hit, reach 15 ft., one target. *Hit:* 19 (3d8 + 6) bludgeoning damage.

***Rock.*** *Ranged Weapon Attack:* +9 to hit, range 60/240 ft., one target. *Hit:* 28 (4d10 + 6) bludgeoning damage. If the target is a creature, it must succeed on a DC 17 Strength saving throw or be knocked prone.

**Reactions**

***Rock Catching.*** If a rock or similar object is hurled at the giant, the giant can, with a successful DC 10 Dexterity saving throw, catch the missile and take no bludgeoning damage from it.

## Young Black Dragon

Large dragon, chaotic evil · `monster.young-black-dragon`

- **Armor Class** 18 (natural armor)
- **Hit Points** 127 (15d10 + 45)
- **Speed** 40 ft., fly 80 ft., swim 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 14 (+2) | 17 (+3) | 12 (+1) | 11 (+0) | 15 (+2)

- **Saving Throws** Dex +5, Con +6, Wis +3, Cha +5
- **Skills** Perception +6, Stealth +5
- **Damage Immunities** acid
- **Senses** blindsight 30 ft., darkvision 120 ft., passive Perception 16
- **Languages** Common, Draconic
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

***Amphibious.*** The dragon can breathe air and water.

**Actions**

***Multiattack.*** The dragon makes three attacks: one with its bite and two with its claws.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one target. *Hit:* 15 (2d10 + 4) piercing damage plus 4 (1d8) acid damage.

***Claw.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) slashing damage.

***Acid Breath (Recharge 5–6).*** The dragon exhales acid in a 30-foot line that is 5 feet wide. Each creature in that line must make a DC 14 Dexterity saving throw, taking 49 (11d8) acid damage on a failed save, or half as much damage on a successful one.

## Young Copper Dragon

Large dragon, chaotic good · `monster.young-copper-dragon`

- **Armor Class** 17 (natural armor)
- **Hit Points** 119 (14d10 + 42)
- **Speed** 40 ft., climb 40 ft., fly 80 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 12 (+1) | 17 (+3) | 16 (+3) | 13 (+1) | 15 (+2)

- **Saving Throws** Dex +4, Con +6, Wis +4, Cha +5
- **Skills** Deception +5, Perception +7, Stealth +4
- **Damage Immunities** acid
- **Senses** blindsight 30 ft., darkvision 120 ft., passive Perception 17
- **Languages** Common, Draconic
- **Challenge** 7 (2,900 XP) · **Proficiency Bonus** +3

**Actions**

***Multiattack.*** The dragon makes three attacks: one with its bite and two with its claws.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one target. *Hit:* 15 (2d10 + 4) piercing damage.

***Claw.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) slashing damage.

***Breath Weapons (Recharge 5–6).*** The dragon uses one of the following breath weapons.

*Acid Breath.* The dragon exhales acid in a 40-foot line that is 5 feet wide. Each creature in that line must make a DC 14 Dexterity saving throw, taking 40 (9d8) acid damage on a failed save, or half as much damage on a successful one.

*Slowing Breath.* The dragon exhales gas in a 30-foot cone. Each creature in that area must succeed on a DC 14 Constitution saving throw. On a failed save, the creature can't use reactions, its speed is halved, and it can't make more than one attack on its turn. In addition, the creature can use either an action or a bonus action on its turn, but not both. These effects last for 1 minute. The creature can repeat the saving throw at the end of each of its turns, ending the effect on itself with a successful save.
