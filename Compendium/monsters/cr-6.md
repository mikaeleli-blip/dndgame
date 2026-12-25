# Challenge 6

[Monsters](README.md) · [Data](cr-6.json) · [Credits](../SOURCES.md)

Monster | Type | AC | HP | Speed
---|---|---:|---:|---
[Chimera](#chimera) | Large monstrosity | 14 | 114 | 30 ft., fly 60 ft.
[Drider](#drider) | Large monstrosity | 19 | 123 | 30 ft., climb 30 ft.
[Invisible Stalker](#invisible-stalker) | Medium elemental | 14 | 104 | 50 ft., fly 50 ft. (hover)
[Mage](#mage) | Medium humanoid (any race) | 12 | 40 | 30 ft.
[Mammoth](#mammoth) | Huge beast | 13 | 126 | 40 ft.
[Medusa](#medusa) | Medium monstrosity | 15 | 127 | 30 ft.
[Vrock](#vrock) | Large fiend (demon) | 15 | 104 | 40 ft., fly 60 ft.
[Wyvern](#wyvern) | Large dragon | 13 | 110 | 20 ft., fly 80 ft.
[Young Brass Dragon](#young-brass-dragon) | Large dragon | 17 | 110 | 40 ft., burrow 20 ft., fly 80 ft.
[Young White Dragon](#young-white-dragon) | Large dragon | 17 | 133 | 40 ft., burrow 20 ft., fly 80 ft., swim 40 ft.

## Chimera

Large monstrosity, chaotic evil · `monster.chimera`

- **Armor Class** 14 (natural armor)
- **Hit Points** 114 (12d10 + 48)
- **Speed** 30 ft., fly 60 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 11 (+0) | 19 (+4) | 3 (−4) | 14 (+2) | 10 (+0)

- **Skills** Perception +8
- **Senses** darkvision 60 ft., passive Perception 18
- **Languages** understands Draconic but can't speak
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

**Actions**

***Multiattack.*** The chimera makes three attacks: one with its bite, one with its horns, and one with its claws. When its fire breath is available, it can use the breath in place of its bite or horns.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) piercing damage.

***Horns.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 10 (1d12 + 4) bludgeoning damage.

***Claws.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) slashing damage.

***Fire Breath (Recharge 5–6).*** The dragon head exhales fire in a 15-foot cone. Each creature in that area must make a DC 15 Dexterity saving throw, taking 31 (7d8) fire damage on a failed save, or half as much damage on a successful one.

## Drider

Large monstrosity, chaotic evil · `monster.drider`

- **Armor Class** 19 (natural armor)
- **Hit Points** 123 (13d10 + 52)
- **Speed** 30 ft., climb 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 16 (+3) | 18 (+4) | 13 (+1) | 14 (+2) | 12 (+1)

- **Skills** Perception +5, Stealth +9
- **Senses** darkvision 120 ft., passive Perception 15
- **Languages** Elvish, Undercommon
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Fey Ancestry.*** The drider has advantage on saving throws against being charmed, and magic can't put the drider to sleep.

***Innate Spellcasting.*** The drider's innate spellcasting ability is Wisdom (spell save DC 13). The drider can innately cast the following spells, requiring no material components:

- At will: [dancing lights](../spells/level-0.md#dancing-lights)
- 1/day each: [darkness](../spells/level-2.md#darkness), [faerie fire](../spells/level-1.md#faerie-fire)

***Spider Climb.*** The drider can climb difficult surfaces, including upside down on ceilings, without needing to make an ability check.

***Sunlight Sensitivity.*** While in sunlight, the drider has disadvantage on attack rolls, as well as on Wisdom (Perception) checks that rely on sight.

***Web Walker.*** The drider ignores movement restrictions caused by webbing.

**Actions**

***Multiattack.*** The drider makes three attacks, either with its longsword or its longbow. It can replace one of those attacks with a bite attack.

***Bite.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one creature. *Hit:* 2 (1d4) piercing damage plus 9 (2d8) poison damage.

***Longsword.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 7 (1d8 + 3) slashing damage, or 8 (1d10 + 3) slashing damage if used with two hands.

***Longbow.*** *Ranged Weapon Attack:* +6 to hit, range 150/600 ft., one target. *Hit:* 7 (1d8 + 3) piercing damage plus 4 (1d8) poison damage.

## Invisible Stalker

Medium elemental, neutral · `monster.invisible-stalker`

- **Armor Class** 14
- **Hit Points** 104 (16d8 + 32)
- **Speed** 50 ft., fly 50 ft. (hover)

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 19 (+4) | 14 (+2) | 10 (+0) | 15 (+2) | 11 (+0)

- **Skills** Perception +8, Stealth +10
- **Damage Resistances** bludgeoning, piercing, and slashing from nonmagical attacks
- **Damage Immunities** poison
- **Condition Immunities** exhaustion, grappled, paralyzed, petrified, poisoned, prone, restrained, unconscious
- **Senses** darkvision 60 ft., passive Perception 18
- **Languages** Auran, understands Common but doesn't speak it
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Invisibility.*** The stalker is invisible.

***Faultless Tracker.*** The stalker is given a quarry by its summoner. The stalker knows the direction and distance to its quarry as long as the two of them are on the same plane of existence. The stalker also knows the location of its summoner.

**Actions**

***Multiattack.*** The stalker makes two slam attacks.

***Slam.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 10 (2d6 + 3) bludgeoning damage.

## Mage

Medium humanoid (any race), any alignment · `monster.mage`

Mages spend their lives in the study and practice of magic. Good-aligned mages offer counsel to nobles and others in power, while evil mages dwell in isolated sites to perform unspeakable experiments without interference.

- **Armor Class** 12 (15 with mage armor)
- **Hit Points** 40 (9d8)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
9 (−1) | 14 (+2) | 11 (+0) | 17 (+3) | 12 (+1) | 11 (+0)

- **Saving Throws** Int +6, Wis +4
- **Skills** Arcana +6, History +6
- **Senses** passive Perception 11
- **Languages** any four languages
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Spellcasting.*** The mage is a 9th-level spellcaster. Its spellcasting ability is Intelligence (spell save DC 14, +6 to hit with spell attacks). The mage has the following wizard spells prepared:

- Cantrips (at will): [fire bolt](../spells/level-0.md#fire-bolt), [light](../spells/level-0.md#light), [mage hand](../spells/level-0.md#mage-hand), [prestidigitation](../spells/level-0.md#prestidigitation)
- 1st level (4 slots): [detect magic](../spells/level-1.md#detect-magic), [mage armor](../spells/level-1.md#mage-armor), [magic missile](../spells/level-1.md#magic-missile), [shield](../spells/level-1.md#shield)
- 2nd level (3 slots): [misty step](../spells/level-2.md#misty-step), [suggestion](../spells/level-2.md#suggestion)
- 3rd level (3 slots): [counterspell](../spells/level-3.md#counterspell), [fireball](../spells/level-3.md#fireball), [fly](../spells/level-3.md#fly)
- 4th level (3 slots): [greater invisibility](../spells/level-4.md#greater-invisibility), [ice storm](../spells/level-4.md#ice-storm)
- 5th level (1 slot): [cone of cold](../spells/level-5.md#cone-of-cold)

**Actions**

***Dagger.*** *Melee or Ranged Weapon Attack:* +5 to hit, reach 5 ft. or range 20/60 ft., one target. *Hit:* 4 (1d4 + 2) piercing damage.

## Mammoth

Huge beast, unaligned · `monster.mammoth`

A mammoth is an elephantine creature with thick fur and long tusks. Stockier and fiercer than normal elephants, mammoths inhabit a wide range of climes, from subarctic to subtropical.

- **Armor Class** 13 (natural armor)
- **Hit Points** 126 (11d12 + 55)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
24 (+7) | 9 (−1) | 21 (+5) | 3 (−4) | 11 (+0) | 6 (−2)

- **Senses** passive Perception 10
- **Languages** —
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Trampling Charge.*** If the mammoth moves at least 20 ft. straight toward a creature and then hits it with a gore attack on the same turn, that target must succeed on a DC 18 Strength saving throw or be knocked prone. If the target is prone, the mammoth can make one stomp attack against it as a bonus action.

**Actions**

***Gore.*** *Melee Weapon Attack:* +10 to hit, reach 10 ft., one target. *Hit:* 25 (4d8 + 7) piercing damage.

***Stomp.*** *Melee Weapon Attack:* +10 to hit, reach 5 ft., one prone creature. *Hit:* 29 (4d10 + 7) bludgeoning damage.

## Medusa

Medium monstrosity, lawful evil · `monster.medusa`

- **Armor Class** 15 (natural armor)
- **Hit Points** 127 (17d8 + 51)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
10 (+0) | 15 (+2) | 16 (+3) | 12 (+1) | 13 (+1) | 15 (+2)

- **Skills** Deception +5, Insight +4, Perception +4, Stealth +5
- **Senses** darkvision 60 ft., passive Perception 14
- **Languages** Common
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Petrifying Gaze.*** When a creature that can see the medusa's eyes starts its turn within 30 ft. of the medusa, the medusa can force it to make a DC 14 Constitution saving throw if the medusa isn't incapacitated and can see the creature. If the saving throw fails by 5 or more, the creature is instantly petrified. Otherwise, a creature that fails the save begins to turn to stone and is restrained. The restrained creature must repeat the saving throw at the end of its next turn, becoming petrified on a failure or ending the effect on a success. The petrification lasts until the creature is freed by the greater restoration spell or other magic.

Unless surprised, a creature can avert its eyes to avoid the saving throw at the start of its turn. If the creature does so, it can't see the medusa until the start of its next turn, when it can avert its eyes again. If the creature looks at the medusa in the meantime, it must immediately make the save.

If the medusa sees itself reflected on a polished surface within 30 ft. of it and in an area of bright light, the medusa is, due to its curse, affected by its own gaze.

**Actions**

***Multiattack.*** The medusa makes either three melee attacks--one with its snake hair and two with its shortsword--or two ranged attacks with its longbow.

***Snake Hair.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one creature. *Hit:* 4 (1d4 + 2) piercing damage plus 14 (4d6) poison damage.

***Shortsword.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 5 (1d6 + 2) piercing damage.

***Longbow.*** *Ranged Weapon Attack:* +5 to hit, range 150/600 ft., one target. *Hit:* 6 (1d8 + 2) piercing damage plus 7 (2d6) poison damage.

## Vrock

Large fiend (demon), chaotic evil · `monster.vrock`

- **Armor Class** 15 (natural armor)
- **Hit Points** 104 (11d10 + 44)
- **Speed** 40 ft., fly 60 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
17 (+3) | 15 (+2) | 18 (+4) | 8 (−1) | 13 (+1) | 8 (−1)

- **Saving Throws** Dex +5, Wis +4, Cha +2
- **Damage Resistances** cold, fire, lightning; bludgeoning, piercing, and slashing from nonmagical attacks
- **Damage Immunities** poison
- **Condition Immunities** poisoned
- **Senses** darkvision 120 ft., passive Perception 11
- **Languages** Abyssal, telepathy 120 ft.
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Magic Resistance.*** The vrock has advantage on saving throws against spells and other magical effects.

**Actions**

***Multiattack.*** The vrock makes two attacks: one with its beak and one with its talons.

***Beak.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 10 (2d6 + 3) piercing damage.

***Talons.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 14 (2d10 + 3) slashing damage.

***Spores (Recharge 6).*** A 15-foot-radius cloud of toxic spores extends out from the vrock. The spores spread around corners. Each creature in that area must succeed on a DC 14 Constitution saving throw or become poisoned. While poisoned in this way, a target takes 5 (1d10) poison damage at the start of each of its turns. A target can repeat the saving throw at the end of each of its turns, ending the effect on itself on a success. Emptying a vial of holy water on the target also ends the effect on it.

***Stunning Screech (1/Day).*** The vrock emits a horrific screech. Each creature within 20 feet of it that can hear it and that isn't a demon must succeed on a DC 14 Constitution saving throw or be stunned until the end of the vrock's next turn.

## Wyvern

Large dragon, unaligned · `monster.wyvern`

- **Armor Class** 13 (natural armor)
- **Hit Points** 110 (13d10 + 39)
- **Speed** 20 ft., fly 80 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 10 (+0) | 16 (+3) | 5 (−3) | 12 (+1) | 6 (−2)

- **Skills** Perception +4
- **Senses** darkvision 60 ft., passive Perception 14
- **Languages** —
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

**Actions**

***Multiattack.*** The wyvern makes two attacks: one with its bite and one with its stinger. While flying, it can use its claws in place of one other attack.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one creature. *Hit:* 11 (2d6 + 4) piercing damage.

***Claws.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 13 (2d8 + 4) slashing damage.

***Stinger.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one creature. *Hit:* 11 (2d6 + 4) piercing damage. The target must make a DC 15 Constitution saving throw, taking 24 (7d6) poison damage on a failed save, or half as much damage on a successful one.

## Young Brass Dragon

Large dragon, chaotic good · `monster.young-brass-dragon`

- **Armor Class** 17 (natural armor)
- **Hit Points** 110 (13d10 + 39)
- **Speed** 40 ft., burrow 20 ft., fly 80 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 10 (+0) | 17 (+3) | 12 (+1) | 11 (+0) | 15 (+2)

- **Saving Throws** Dex +3, Con +6, Wis +3, Cha +5
- **Skills** Perception +6, Persuasion +5, Stealth +3
- **Damage Immunities** fire
- **Senses** blindsight 30 ft., darkvision 120 ft., passive Perception 16
- **Languages** Common, Draconic
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

**Actions**

***Multiattack.*** The dragon makes three attacks: one with its bite and two with its claws.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one target. *Hit:* 15 (2d10 + 4) piercing damage.

***Claw.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) slashing damage.

***Breath Weapons (Recharge 5–6).*** The dragon uses one of the following breath weapons.

*Fire Breath.* The dragon exhales fire in a 40-foot line that is 5 feet wide. Each creature in that line must make a DC 14 Dexterity saving throw, taking 42 (12d6) fire damage on a failed save, or half as much damage on a successful one.

*Sleep Breath.* The dragon exhales sleep gas in a 30-foot cone. Each creature in that area must succeed on a DC 14 Constitution saving throw or fall unconscious for 5 minutes. This effect ends for a creature if the creature takes damage or someone uses an action to wake it.

## Young White Dragon

Large dragon, chaotic evil · `monster.young-white-dragon`

- **Armor Class** 17 (natural armor)
- **Hit Points** 133 (14d10 + 56)
- **Speed** 40 ft., burrow 20 ft., fly 80 ft., swim 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 10 (+0) | 18 (+4) | 6 (−2) | 11 (+0) | 12 (+1)

- **Saving Throws** Dex +3, Con +7, Wis +3, Cha +4
- **Skills** Perception +6, Stealth +3
- **Damage Immunities** cold
- **Senses** blindsight 30 ft., darkvision 120 ft., passive Perception 16
- **Languages** Common, Draconic
- **Challenge** 6 (2,300 XP) · **Proficiency Bonus** +3

***Ice Walk.*** The dragon can move across and climb icy surfaces without needing to make an ability check. Additionally, difficult terrain composed of ice or snow doesn't cost it extra movement.

**Actions**

***Multiattack.*** The dragon makes three attacks: one with its bite and two with its claws.

***Bite.*** *Melee Weapon Attack:* +7 to hit, reach 10 ft., one target. *Hit:* 15 (2d10 + 4) piercing damage plus 4 (1d8) cold damage.

***Claw.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) slashing damage.

***Cold Breath (Recharge 5–6).*** The dragon exhales an icy blast in a 30-foot cone. Each creature in that area must make a DC 15 Constitution saving throw, taking 45 (10d8) cold damage on a failed save, or half as much damage on a successful one.
