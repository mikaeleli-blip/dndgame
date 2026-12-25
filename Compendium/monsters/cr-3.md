# Challenge 3

[Monsters](README.md) · [Data](cr-3.json) · [Credits](../SOURCES.md)

Monster | Type | AC | HP | Speed
---|---|---:|---:|---
[Basilisk](#basilisk) | Medium monstrosity | 12 | 52 | 20 ft.
[Bearded Devil](#bearded-devil) | Medium fiend (devil) | 13 | 52 | 30 ft.
[Blue Dragon Wyrmling](#blue-dragon-wyrmling) | Medium dragon | 17 | 52 | 30 ft., burrow 15 ft., fly 60 ft.
[Doppelganger](#doppelganger) | Medium monstrosity (shapechanger) | 14 | 52 | 30 ft.
[Giant Scorpion](#giant-scorpion) | Large beast | 15 | 52 | 40 ft.
[Gold Dragon Wyrmling](#gold-dragon-wyrmling) | Medium dragon | 17 | 60 | 30 ft., fly 60 ft., swim 30 ft.
[Green Hag](#green-hag) | Medium fey | 17 | 82 | 30 ft.
[Hell Hound](#hell-hound) | Medium fiend | 15 | 45 | 50 ft.
[Killer Whale](#killer-whale) | Huge beast | 12 | 90 | 0 ft., swim 60 ft.
[Knight](#knight) | Medium humanoid (any race) | 18 | 52 | 30 ft.
[Manticore](#manticore) | Large monstrosity | 14 | 68 | 30 ft., fly 50 ft.
[Minotaur](#minotaur) | Large monstrosity | 14 | 76 | 40 ft.
[Mummy](#mummy) | Medium undead | 11 | 58 | 20 ft.
[Nightmare](#nightmare) | Large fiend | 13 | 68 | 60 ft., fly 90 ft.
[Owlbear](#owlbear) | Large monstrosity | 13 | 59 | 40 ft.
[Phase Spider](#phase-spider) | Large monstrosity | 13 | 32 | 30 ft., climb 30 ft.
[Veteran](#veteran) | Medium humanoid (any race) | 17 | 58 | 30 ft.
[Werewolf, Human Form](#werewolf-human-form) | Medium humanoid (human) | 11 | 58 | 30 ft.
[Werewolf, Hybrid Form](#werewolf-hybrid-form) | Medium humanoid (human) | 12 | 58 | 30 ft.
[Werewolf, Wolf Form](#werewolf-wolf-form) | Medium humanoid (human) | 12 | 58 | 40 ft.
[Wight](#wight) | Medium undead | 14 | 45 | 30 ft.
[Winter Wolf](#winter-wolf) | Large monstrosity | 13 | 75 | 50 ft.

## Basilisk

Medium monstrosity, unaligned · `monster.basilisk`

- **Armor Class** 12 (natural armor)
- **Hit Points** 52 (8d8 + 16)
- **Speed** 20 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 8 (−1) | 15 (+2) | 2 (−4) | 8 (−1) | 7 (−2)

- **Senses** darkvision 60 ft., passive Perception 9
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Petrifying Gaze.*** If a creature starts its turn within 30 ft. of the basilisk and the two of them can see each other, the basilisk can force the creature to make a DC 12 Constitution saving throw if the basilisk isn't incapacitated. On a failed save, the creature magically begins to turn to stone and is restrained. It must repeat the saving throw at the end of its next turn. On a success, the effect ends. On a failure, the creature is petrified until freed by the greater restoration spell or other magic.

A creature that isn't surprised can avert its eyes to avoid the saving throw at the start of its turn. If it does so, it can't see the basilisk until the start of its next turn, when it can avert its eyes again. If it looks at the basilisk in the meantime, it must immediately make the save.

If the basilisk sees its reflection within 30 ft. of it in bright light, it mistakes itself for a rival and targets itself with its gaze.

**Actions**

***Bite.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 10 (2d6 + 3) piercing damage plus 7 (2d6) poison damage.

## Bearded Devil

Medium fiend (devil), lawful evil · `monster.bearded-devil`

- **Armor Class** 13 (natural armor)
- **Hit Points** 52 (8d8 + 16)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 15 (+2) | 15 (+2) | 9 (−1) | 11 (+0) | 11 (+0)

- **Saving Throws** Str +5, Con +4, Wis +2
- **Damage Resistances** cold; bludgeoning, piercing, and slashing from nonmagical attacks that aren't silvered
- **Damage Immunities** fire, poison
- **Condition Immunities** poisoned
- **Senses** darkvision 120 ft., passive Perception 10
- **Languages** Infernal, telepathy 120 ft.
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Devil's Sight.*** Magical darkness doesn't impede the devil's darkvision.

***Magic Resistance.*** The devil has advantage on saving throws against spells and other magical effects.

***Steadfast.*** The devil can't be frightened while it can see an allied creature within 30 feet of it.

**Actions**

***Multiattack.*** The devil makes two attacks: one with its beard and one with its glaive.

***Beard.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one creature. *Hit:* 6 (1d8 + 2) piercing damage, and the target must succeed on a DC 12 Constitution saving throw or be poisoned for 1 minute. While poisoned in this way, the target can't regain hit points. The target can repeat the saving throw at the end of each of its turns, ending the effect on itself on a success.

***Glaive.*** *Melee Weapon Attack:* +5 to hit, reach 10 ft., one target. *Hit:* 8 (1d10 + 3) slashing damage. If the target is a creature other than an undead or a construct, it must succeed on a DC 12 Constitution saving throw or lose 5 (1d10) hit points at the start of each of its turns due to an infernal wound. Each time the devil hits the wounded target with this attack, the damage dealt by the wound increases by 5 (1d10). Any creature can take an action to stanch the wound with a successful DC 12 Wisdom (Medicine) check. The wound also closes if the target receives magical healing.

## Blue Dragon Wyrmling

Medium dragon, lawful evil · `monster.blue-dragon-wyrmling`

- **Armor Class** 17 (natural armor)
- **Hit Points** 52 (8d8 + 16)
- **Speed** 30 ft., burrow 15 ft., fly 60 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
17 (+3) | 10 (+0) | 15 (+2) | 12 (+1) | 11 (+0) | 15 (+2)

- **Saving Throws** Dex +2, Con +4, Wis +2, Cha +4
- **Skills** Perception +4, Stealth +2
- **Damage Immunities** lightning
- **Senses** blindsight 10 ft., darkvision 60 ft., passive Perception 14
- **Languages** Draconic
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

**Actions**

***Bite.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 8 (1d10 + 3) piercing damage plus 3 (1d6) lightning damage.

***Lightning Breath (Recharge 5–6).*** The dragon exhales lightning in a 30-foot line that is 5 feet wide. Each creature in that line must make a DC 12 Dexterity saving throw, taking 22 (4d10) lightning damage on a failed save, or half as much damage on a successful one.

## Doppelganger

Medium monstrosity (shapechanger), unaligned · `monster.doppelganger`

- **Armor Class** 14
- **Hit Points** 52 (8d8 + 16)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
11 (+0) | 18 (+4) | 14 (+2) | 11 (+0) | 12 (+1) | 14 (+2)

- **Skills** Deception +6, Insight +3
- **Condition Immunities** charmed
- **Senses** darkvision 60 ft., passive Perception 11
- **Languages** Common
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Shapechanger.*** The doppelganger can use its action to polymorph into a Small or Medium humanoid it has seen, or back into its true form. Its statistics, other than its size, are the same in each form. Any equipment it is wearing or carrying isn't transformed. It reverts to its true form if it dies.

***Ambusher.*** In the first round of combat, the doppelganger has advantage on attack rolls against any creature it has surprised.

***Surprise Attack.*** If the doppelganger surprises a creature and hits it with an attack during the first round of combat, the target takes an extra 10 (3d6) damage from the attack.

**Actions**

***Multiattack.*** The doppelganger makes two melee attacks.

***Slam.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 7 (1d6 + 4) bludgeoning damage.

***Read Thoughts.*** The doppelganger magically reads the surface thoughts of one creature within 60 ft. of it. The effect can penetrate barriers, but 3 ft. of wood or dirt, 2 ft. of stone, 2 inches of metal, or a thin sheet of lead blocks it. While the target is in range, the doppelganger can continue reading its thoughts, as long as the doppelganger's concentration isn't broken (as if concentrating on a spell). While reading the target's mind, the doppelganger has advantage on Wisdom (Insight) and Charisma (Deception, Intimidation, and Persuasion) checks against the target.

## Giant Scorpion

Large beast, unaligned · `monster.giant-scorpion`

- **Armor Class** 15 (natural armor)
- **Hit Points** 52 (7d10 + 14)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 13 (+1) | 15 (+2) | 1 (−5) | 9 (−1) | 3 (−4)

- **Senses** blindsight 60 ft., passive Perception 9
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

**Actions**

***Claw.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one target. *Hit:* 6 (1d8 + 2) bludgeoning damage, and the target is grappled (escape DC 12). The scorpion has two claws, each of which can grapple only one target.

***Multiattack.*** The scorpion makes three attacks: two with its claws and one with its sting.

***Sting.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one creature. *Hit:* 7 (1d10 + 2) piercing damage, and the target must make a DC 12 Constitution saving throw, taking 22 (4d10) poison damage on a failed save, or half as much damage on a successful one.

## Gold Dragon Wyrmling

Medium dragon, lawful good · `monster.gold-dragon-wyrmling`

- **Armor Class** 17 (natural armor)
- **Hit Points** 60 (8d8 + 24)
- **Speed** 30 ft., fly 60 ft., swim 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 14 (+2) | 17 (+3) | 14 (+2) | 11 (+0) | 16 (+3)

- **Saving Throws** Dex +4, Con +5, Wis +2, Cha +5
- **Skills** Perception +4, Stealth +4
- **Damage Immunities** fire
- **Senses** blindsight 10 ft., darkvision 60 ft., passive Perception 14
- **Languages** Draconic
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Amphibious.*** The dragon can breathe air and water.

**Actions**

***Bite.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 9 (1d10 + 4) piercing damage.

***Breath Weapons (Recharge 5–6).*** The dragon uses one of the following breath weapons.

*Fire Breath.* The dragon exhales fire in a 15-foot cone. Each creature in that area must make a DC 13 Dexterity saving throw, taking 22 (4d10) fire damage on a failed save, or half as much damage on a successful one.

*Weakening Breath.* The dragon exhales gas in a 15-foot cone. Each creature in that area must succeed on a DC 13 Strength saving throw or have disadvantage on Strength-based attack rolls, Strength checks, and Strength saving throws for 1 minute. A creature can repeat the saving throw at the end of each of its turns, ending the effect on itself on a success.

## Green Hag

Medium fey, neutral evil · `monster.green-hag`

- **Armor Class** 17 (natural armor)
- **Hit Points** 82 (11d8 + 33)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 12 (+1) | 16 (+3) | 13 (+1) | 14 (+2) | 14 (+2)

- **Skills** Arcana +3, Deception +4, Perception +4, Stealth +3
- **Senses** darkvision 60 ft., passive Perception 14
- **Languages** Common, Draconic, Sylvan
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Amphibious.*** The hag can breathe air and water.

***Innate Spellcasting.*** The hag's innate spellcasting ability is Charisma (spell save DC 12). She can innately cast the following spells, requiring no material components:

- At will: [dancing lights](../spells/level-0.md#dancing-lights), [minor illusion](../spells/level-0.md#minor-illusion), [vicious mockery](../spells/level-0.md#vicious-mockery)

***Mimicry.*** The hag can mimic animal sounds and humanoid voices. A creature that hears the sounds can tell they are imitations with a successful DC 14 Wisdom (Insight) check.

**Actions**

***Claws.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 13 (2d8 + 4) slashing damage.

***Illusory Appearance.*** The hag covers herself and anything she is wearing or carrying with a magical illusion that makes her look like another creature of her general size and humanoid shape. The illusion ends if the hag takes a bonus action to end it or if she dies.

The changes wrought by this effect fail to hold up to physical inspection. For example, the hag could appear to have smooth skin, but someone touching her would feel her rough flesh. Otherwise, a creature must take an action to visually inspect the illusion and succeed on a DC 20 Intelligence (Investigation) check to discern that the hag is disguised.

***Invisible Passage.*** The hag magically turns invisible until she attacks or casts a spell, or until her concentration ends (as if concentrating on a spell). While invisible, she leaves no physical evidence of her passage, so she can be tracked only by magic. Any equipment she wears or carries is invisible with her.

## Hell Hound

Medium fiend, lawful evil · `monster.hell-hound`

- **Armor Class** 15 (natural armor)
- **Hit Points** 45 (7d8 + 14)
- **Speed** 50 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
17 (+3) | 12 (+1) | 14 (+2) | 6 (−2) | 13 (+1) | 6 (−2)

- **Skills** Perception +5
- **Damage Immunities** fire
- **Senses** darkvision 60 ft., passive Perception 15
- **Languages** understands Infernal but can't speak it
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Keen Hearing and Smell.*** The hound has advantage on Wisdom (Perception) checks that rely on hearing or smell.

***Pack Tactics.*** The hound has advantage on an attack roll against a creature if at least one of the hound's allies is within 5 ft. of the creature and the ally isn't incapacitated.

**Actions**

***Bite.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 7 (1d8 + 3) piercing damage plus 7 (2d6) fire damage.

***Fire Breath (Recharge 5–6).*** The hound exhales fire in a 15-foot cone. Each creature in that area must make a DC 12 Dexterity saving throw, taking 21 (6d6) fire damage on a failed save, or half as much damage on a successful one.

## Killer Whale

Huge beast, unaligned · `monster.killer-whale`

- **Armor Class** 12 (natural armor)
- **Hit Points** 90 (12d12 + 12)
- **Speed** 0 ft., swim 60 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
19 (+4) | 10 (+0) | 13 (+1) | 3 (−4) | 12 (+1) | 7 (−2)

- **Skills** Perception +3
- **Senses** blindsight 120 ft., passive Perception 13
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Echolocation.*** The whale can't use its blindsight while deafened.

***Hold Breath.*** The whale can hold its breath for 30 minutes.

***Keen Hearing.*** The whale has advantage on Wisdom (Perception) checks that rely on hearing.

**Actions**

***Bite.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 21 (5d6 + 4) piercing damage.

## Knight

Medium humanoid (any race), any alignment · `monster.knight`

Knights are warriors who pledge service to rulers, religious orders, and noble causes. A knight’s alignment determines the extent to which a pledge is honored. Whether undertaking a quest or patrolling a realm, a knight often travels with an entourage that includes squires and hirelings who are commoners.

- **Armor Class** 18 (plate armor)
- **Hit Points** 52 (8d8 + 16)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 11 (+0) | 14 (+2) | 11 (+0) | 11 (+0) | 15 (+2)

- **Saving Throws** Con +4, Wis +2
- **Senses** passive Perception 10
- **Languages** any one language (usually Common)
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Brave.*** The knight has advantage on saving throws against being frightened.

**Actions**

***Multiattack.*** The knight makes two melee attacks.

***Greatsword.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 10 (2d6 + 3) slashing damage.

***Heavy Crossbow.*** *Ranged Weapon Attack:* +2 to hit, range 100/400 ft., one target. *Hit:* 5 (1d10) piercing damage.

***Leadership (Recharges after a Short or Long Rest).*** For 1 minute, the knight can utter a special command or warning whenever a nonhostile creature that it can see within 30 ft. of it makes an attack roll or a saving throw. The creature can add a d4 to its roll provided it can hear and understand the knight. A creature can benefit from only one Leadership die at a time. This effect ends if the knight is incapacitated.

**Reactions**

***Parry.*** The knight adds 2 to its AC against one melee attack that would hit it. To do so, the knight must see the attacker and be wielding a melee weapon.

## Manticore

Large monstrosity, lawful evil · `monster.manticore`

- **Armor Class** 14 (natural armor)
- **Hit Points** 68 (8d10 + 24)
- **Speed** 30 ft., fly 50 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
17 (+3) | 16 (+3) | 17 (+3) | 7 (−2) | 12 (+1) | 8 (−1)

- **Senses** darkvision 60 ft., passive Perception 11
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Tail Spike Regrowth.*** The manticore has twenty-four tail spikes. Used spikes regrow when the manticore finishes a long rest.

**Actions**

***Multiattack.*** The manticore makes three attacks: one with its bite and two with its claws or three with its tail spikes.

***Bite.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 7 (1d8 + 3) piercing damage.

***Claw.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 6 (1d6 + 3) slashing damage.

***Tail Spike.*** *Ranged Weapon Attack:* +5 to hit, range 100/200 ft., one target. *Hit:* 7 (1d8 + 3) piercing damage.

## Minotaur

Large monstrosity, chaotic evil · `monster.minotaur`

- **Armor Class** 14 (natural armor)
- **Hit Points** 76 (9d10 + 27)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 11 (+0) | 16 (+3) | 6 (−2) | 16 (+3) | 9 (−1)

- **Skills** Perception +7
- **Senses** darkvision 60 ft., passive Perception 17
- **Languages** Abyssal
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Charge.*** If the minotaur moves at least 10 ft. straight toward a target and then hits it with a gore attack on the same turn, the target takes an extra 9 (2d8) piercing damage. If the target is a creature, it must succeed on a DC 14 Strength saving throw or be pushed up to 10 ft. away and knocked prone.

***Labyrinthine Recall.*** The minotaur can perfectly recall any path it has traveled.

***Reckless.*** At the start of its turn, the minotaur can gain advantage on all melee weapon attack rolls it makes during that turn, but attack rolls against it have advantage until the start of its next turn.

**Actions**

***Greataxe.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 17 (2d12 + 4) slashing damage.

***Gore.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 13 (2d8 + 4) piercing damage.

## Mummy

Medium undead, lawful evil · `monster.mummy`

- **Armor Class** 11 (natural armor)
- **Hit Points** 58 (9d8 + 18)
- **Speed** 20 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 8 (−1) | 15 (+2) | 6 (−2) | 10 (+0) | 12 (+1)

- **Saving Throws** Wis +2
- **Damage Vulnerabilities** fire
- **Damage Resistances** bludgeoning, piercing, and slashing from nonmagical attacks
- **Damage Immunities** necrotic, poison
- **Condition Immunities** charmed, exhaustion, frightened, paralyzed, poisoned
- **Senses** darkvision 60 ft., passive Perception 10
- **Languages** the languages it knew in life
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

**Actions**

***Multiattack.*** The mummy can use its Dreadful Glare and makes one attack with its rotting fist.

***Rotting Fist.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 10 (2d6 + 3) bludgeoning damage plus 10 (3d6) necrotic damage. If the target is a creature, it must succeed on a DC 12 Constitution saving throw or be cursed with mummy rot. The cursed target can't regain hit points, and its hit point maximum decreases by 10 (3d6) for every 24 hours that elapse. If the curse reduces the target's hit point maximum to 0, the target dies, and its body turns to dust. The curse lasts until removed by the remove curse spell or other magic.

***Dreadful Glare.*** The mummy targets one creature it can see within 60 ft. of it. If the target can see the mummy, it must succeed on a DC 11 Wisdom saving throw against this magic or become frightened until the end of the mummy's next turn. If the target fails the saving throw by 5 or more, it is also paralyzed for the same duration. A target that succeeds on the saving throw is immune to the Dreadful Glare of all mummies (but not mummy lords) for the next 24 hours.

## Nightmare

Large fiend, neutral evil · `monster.nightmare`

- **Armor Class** 13 (natural armor)
- **Hit Points** 68 (8d10 + 24)
- **Speed** 60 ft., fly 90 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 15 (+2) | 16 (+3) | 10 (+0) | 13 (+1) | 15 (+2)

- **Damage Immunities** fire
- **Senses** passive Perception 11
- **Languages** understands Abyssal, Common, and Infernal but can't speak
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Confer Fire Resistance.*** The nightmare can grant resistance to fire damage to anyone riding it.

***Illumination.*** The nightmare sheds bright light in a 10-foot radius and dim light for an additional 10 feet.

**Actions**

***Hooves.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 13 (2d8 + 4) bludgeoning damage plus 7 (2d6) fire damage.

***Ethereal Stride.*** The nightmare and up to three willing creatures within 5 feet of it magically enter the Ethereal Plane from the Material Plane, or vice versa.

## Owlbear

Large monstrosity, unaligned · `monster.owlbear`

- **Armor Class** 13 (natural armor)
- **Hit Points** 59 (7d10 + 21)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
20 (+5) | 12 (+1) | 17 (+3) | 3 (−4) | 12 (+1) | 7 (−2)

- **Skills** Perception +3
- **Senses** darkvision 60 ft., passive Perception 13
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Keen Sight and Smell.*** The owlbear has advantage on Wisdom (Perception) checks that rely on sight or smell.

**Actions**

***Multiattack.*** The owlbear makes two attacks: one with its beak and one with its claws.

***Beak.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one creature. *Hit:* 10 (1d10 + 5) piercing damage.

***Claws.*** *Melee Weapon Attack:* +7 to hit, reach 5 ft., one target. *Hit:* 14 (2d8 + 5) slashing damage.

## Phase Spider

Large monstrosity, unaligned · `monster.phase-spider`

A phase spider possesses the magical ability to phase in and out of the Ethereal Plane. It seems to appear out of nowhere and quickly vanishes after attacking. Its movement on the Ethereal Plane before coming back to the Material Plane makes it seem like it can teleport.

- **Armor Class** 13 (natural armor)
- **Hit Points** 32 (5d10 + 5)
- **Speed** 30 ft., climb 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 15 (+2) | 12 (+1) | 6 (−2) | 10 (+0) | 6 (−2)

- **Skills** Stealth +6
- **Senses** darkvision 60 ft., passive Perception 10
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Ethereal Jaunt.*** As a bonus action, the spider can magically shift from the Material Plane to the Ethereal Plane, or vice versa.

***Spider Climb.*** The spider can climb difficult surfaces, including upside down on ceilings, without needing to make an ability check.

***Web Walker.*** The spider ignores movement restrictions caused by webbing.

**Actions**

***Bite.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one creature. *Hit:* 7 (1d10 + 2) piercing damage, and the target must make a DC 11 Constitution saving throw, taking 18 (4d8) poison damage on a failed save, or half as much damage on a successful one. If the poison damage reduces the target to 0 hit points, the target is stable but poisoned for 1 hour, even after regaining hit points, and is paralyzed while poisoned in this way.

## Veteran

Medium humanoid (any race), any alignment · `monster.veteran`

Veterans are professional fighters that take up arms for pay or to protect something they believe in or value. Their ranks include soldiers retired from long service and warriors who never served anyone but themselves.

- **Armor Class** 17 (splint armor)
- **Hit Points** 58 (9d8 + 18)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
16 (+3) | 13 (+1) | 14 (+2) | 10 (+0) | 11 (+0) | 10 (+0)

- **Skills** Athletics +5, Perception +2
- **Senses** passive Perception 12
- **Languages** any one language (usually Common)
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

**Actions**

***Multiattack.*** The veteran makes two longsword attacks. If it has a shortsword drawn, it can also make a shortsword attack.

***Longsword.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 7 (1d8 + 3) slashing damage, or 8 (1d10 + 3) slashing damage if used with two hands.

***Shortsword.*** *Melee Weapon Attack:* +5 to hit, reach 5 ft., one target. *Hit:* 6 (1d6 + 3) piercing damage.

***Heavy Crossbow.*** *Ranged Weapon Attack:* +3 to hit, range 100/400 ft., one target. *Hit:* 6 (1d10 + 1) piercing damage.

## Werewolf, Human Form

Medium humanoid (human), chaotic evil · `monster.werewolf-human`

- **Armor Class** 11
- **Hit Points** 58 (9d8 + 18)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 13 (+1) | 14 (+2) | 10 (+0) | 11 (+0) | 10 (+0)

- **Skills** Perception +4
- **Damage Immunities** bludgeoning, piercing, and slashing from nonmagical attacks that aren't silvered
- **Senses** passive Perception 14
- **Languages** Common
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Shapechanger.*** The werewolf can use its action to polymorph into a wolf-humanoid hybrid or into a wolf, or back into its true form, which is humanoid. Its statistics, other than its AC, are the same in each form. Any equipment it is wearing or carrying isn't transformed. It reverts to its true form if it dies.

***Keen Hearing and Smell.*** The werewolf has advantage on Wisdom (Perception) checks that rely on hearing or smell.

**Actions**

***Multiattack.*** The werewolf makes two attacks: two with its spear (humanoid form) or one with its bite and one with its claws (hybrid form).

***Spear.*** *Melee or Ranged Weapon Attack:* +4 to hit, reach 5 ft. or range 20/60 ft., one creature. *Hit:* 5 (1d6 + 2) piercing damage, or 6 (1d8 + 2) piercing damage if used with two hands to make a melee attack.

## Werewolf, Hybrid Form

Medium humanoid (human), chaotic evil · `monster.werewolf-hybrid`

- **Armor Class** 12 (natural armor)
- **Hit Points** 58 (9d8 + 18)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 13 (+1) | 14 (+2) | 10 (+0) | 11 (+0) | 10 (+0)

- **Skills** Perception +4
- **Damage Immunities** bludgeoning, piercing, and slashing from nonmagical attacks that aren't silvered
- **Senses** passive Perception 14
- **Languages** Common
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Shapechanger.*** The werewolf can use its action to polymorph into a wolf-humanoid hybrid or into a wolf, or back into its true form, which is humanoid. Its statistics, other than its AC, are the same in each form. Any equipment it is wearing or carrying isn't transformed. It reverts to its true form if it dies.

***Keen Hearing and Smell.*** The werewolf has advantage on Wisdom (Perception) checks that rely on hearing or smell.

**Actions**

***Multiattack.*** The werewolf makes two attacks: two with its spear (humanoid form) or one with its bite and one with its claws (hybrid form).

***Bite.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one target. *Hit:* 6 (1d8 + 2) piercing damage. If the target is a humanoid, it must succeed on a DC 12 Constitution saving throw or be cursed with werewolf lycanthropy.

***Claws.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one creature. *Hit:* 7 (2d4 + 2) slashing damage.

## Werewolf, Wolf Form

Medium humanoid (human), chaotic evil · `monster.werewolf-wolf`

- **Armor Class** 12 (natural armor)
- **Hit Points** 58 (9d8 + 18)
- **Speed** 40 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 13 (+1) | 14 (+2) | 10 (+0) | 11 (+0) | 10 (+0)

- **Skills** Perception +4
- **Damage Immunities** bludgeoning, piercing, and slashing from nonmagical attacks that aren't silvered
- **Senses** passive Perception 14
- **Languages** —
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Shapechanger.*** The werewolf can use its action to polymorph into a wolf-humanoid hybrid or into a wolf, or back into its true form, which is humanoid. Its statistics, other than its AC, are the same in each form. Any equipment it is wearing or carrying isn't transformed. It reverts to its true form if it dies.

***Keen Hearing and Smell.*** The werewolf has advantage on Wisdom (Perception) checks that rely on hearing or smell.

**Actions**

***Bite.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one target. *Hit:* 6 (1d8 + 2) piercing damage. If the target is a humanoid, it must succeed on a DC 12 Constitution saving throw or be cursed with werewolf lycanthropy.

## Wight

Medium undead, neutral evil · `monster.wight`

- **Armor Class** 14 (studded leather armor)
- **Hit Points** 45 (6d8 + 18)
- **Speed** 30 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
15 (+2) | 14 (+2) | 16 (+3) | 10 (+0) | 13 (+1) | 15 (+2)

- **Skills** Perception +3, Stealth +4
- **Damage Resistances** necrotic; bludgeoning, piercing, and slashing from nonmagical attacks that aren't silvered
- **Damage Immunities** poison
- **Condition Immunities** exhaustion, poisoned
- **Senses** darkvision 60 ft., passive Perception 13
- **Languages** the languages it knew in life
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Sunlight Sensitivity.*** While in sunlight, the wight has disadvantage on attack rolls, as well as on Wisdom (Perception) checks that rely on sight.

**Actions**

***Multiattack.*** The wight makes two longsword attacks or two longbow attacks. It can use its Life Drain in place of one longsword attack.

***Life Drain.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one creature. *Hit:* 5 (1d6 + 2) necrotic damage. The target must succeed on a DC 13 Constitution saving throw or its hit point maximum is reduced by an amount equal to the damage taken. This reduction lasts until the target finishes a long rest. The target dies if this effect reduces its hit point maximum to 0.

A humanoid slain by this attack rises 24 hours later as a zombie under the wight's control, unless the humanoid is restored to life or its body is destroyed. The wight can have no more than twelve zombies under its control at one time.

***Longsword.*** *Melee Weapon Attack:* +4 to hit, reach 5 ft., one target. *Hit:* 6 (1d8 + 2) slashing damage, or 7 (1d10 + 2) slashing damage if used with two hands.

***Longbow.*** *Ranged Weapon Attack:* +4 to hit, range 150/600 ft., one target. *Hit:* 6 (1d8 + 2) piercing damage.

## Winter Wolf

Large monstrosity, neutral evil · `monster.winter-wolf`

The arctic-dwelling winter wolf is as large as a dire wolf but has snow-white fur and pale blue eyes. Frost giants use these evil creatures as guards and hunting companions, putting the wolves’ deadly breath weapon to use against their foes. Winter wolves communicate with one another using growls and barks, but they speak Common and Giant well enough to follow simple conversations.

- **Armor Class** 13 (natural armor)
- **Hit Points** 75 (10d10 + 20)
- **Speed** 50 ft.

STR | DEX | CON | INT | WIS | CHA
:-:|:-:|:-:|:-:|:-:|:-:
18 (+4) | 13 (+1) | 14 (+2) | 7 (−2) | 12 (+1) | 8 (−1)

- **Skills** Perception +5, Stealth +3
- **Damage Immunities** cold
- **Senses** passive Perception 15
- **Languages** Common, Giant, Winter Wolf
- **Challenge** 3 (700 XP) · **Proficiency Bonus** +2

***Keen Hearing and Smell.*** The wolf has advantage on Wisdom (Perception) checks that rely on hearing or smell.

***Pack Tactics.*** The wolf has advantage on an attack roll against a creature if at least one of the wolf's allies is within 5 ft. of the creature and the ally isn't incapacitated.

***Snow Camouflage.*** The wolf has advantage on Dexterity (Stealth) checks made to hide in snowy terrain.

**Actions**

***Bite.*** *Melee Weapon Attack:* +6 to hit, reach 5 ft., one target. *Hit:* 11 (2d6 + 4) piercing damage. If the target is a creature, it must succeed on a DC 14 Strength saving throw or be knocked prone.

***Cold Breath (Recharge 5–6).*** The wolf exhales a blast of freezing wind in a 15-foot cone. Each creature in that area must make a DC 12 Dexterity saving throw, taking 18 (4d8) cold damage on a failed save, or half as much damage on a successful one.
