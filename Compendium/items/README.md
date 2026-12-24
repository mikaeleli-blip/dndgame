# Magic items

240 main entries and 126 named variants. Follow an item link to its JSON record. The arrow marks a variant of the preceding main entry.

[Sources and license](../SOURCES.md) · [Mundane equipment](../equipment/)

## Design notes

- Use the stable `id` for inventories. Names can repeat, as with the Potion of Healing family and its common form.
- `variantIds` lists the choices. Each variant links back through `parentId`. Consult the parent for shared rules. The standard Crystal Ball also works as a standalone item.
- `baseType` describes compatible equipment. `attunement` is none, required or partial. Check `attunementCondition` for restrictions and the description for exceptions.
- Keep current charges, bearer, chosen spell and other instance details separate from these definitions. Scrolls record level, save DC and attack bonus. No effects are executed.
- Optional mechanics sit beside the text: `charges`, `spells`, `spellEffectIds`, `bonuses`, `abilityScores`, `damageResistances`, `damageImmunities`, `conditionImmunities`, `speeds`, `senses`, `healingDice`, `consumable` and `cursed`. They record only what an item grants without a condition. The description stays the authority.
- Descriptions retain source paragraphs and table rows. Prices and weights are absent where unspecified.

The SRD 5.1 corrections cover the common healing potion price and weight, Mithral Armor eligibility (p. 231), enhanced shields and the interruption and sixth-level statistics for scrolls (p. 242), and the rarities of the Staff of Swarming Insects and Staff of the Python (pp. 244–245).

## Browse by category

| Category | Main entries | Variants | Data |
| --- | ---: | ---: | --- |
| [Ammunition](#ammunition) | 2 | 3 | [JSON](ammunition.json) |
| [Armor](#armor) | 17 | 16 | [JSON](armor.json) |
| [Potions](#potions) | 20 | 20 | [JSON](potions.json) |
| [Rings](#rings) | 22 | 14 | [JSON](rings.json) |
| [Rods](#rods) | 6 | 0 | [JSON](rods.json) |
| [Scrolls](#scrolls) | 1 | 10 | [JSON](scrolls.json) |
| [Staves](#staves) | 12 | 0 | [JSON](staves.json) |
| [Wands](#wands) | 13 | 3 | [JSON](wands.json) |
| [Weapons](#weapons) | 27 | 3 | [JSON](weapons.json) |
| [Wondrous items](#wondrous-items) | 120 | 57 | [JSON](wondrous-items.json) |

## Ammunition

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Ammunition, +1, +2, or +3](ammunition.json#L2) | Varies | none | 3 |
| [↳ Ammunition, +1](ammunition.json#L20) | Uncommon | none |  |
| [↳ Ammunition, +2](ammunition.json#L38) | Rare | none |  |
| [↳ Ammunition, +3](ammunition.json#L56) | Very Rare | none |  |
| [Arrow of Slaying](ammunition.json#L74) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Armor

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Adamantine Armor](armor.json#L2) | Uncommon | none |  |
| [Animated Shield](armor.json#L15) | Very Rare | required |  |
| [Armor of Invulnerability](armor.json#L28) | Legendary | required |  |
| [Armor of Resistance](armor.json#L41) | Rare | required |  |
| [Armor of Vulnerability](armor.json#L66) | Rare | required |  |
| [Armor, +1, +2, or +3](armor.json#L81) | Varies | none | 3 |
| [↳ Armor, +1](armor.json#L98) | Rare | none |  |
| [↳ Armor, +2](armor.json#L114) | Very Rare | none |  |
| [↳ Armor, +3](armor.json#L130) | Legendary | none |  |
| [Arrow-Catching Shield](armor.json#L146) | Rare | required |  |
| [Demon Armor](armor.json#L159) | Very Rare | required |  |
| [Dragon Scale Mail](armor.json#L177) | Very Rare | required | 10 |
| [↳ Black Dragon Scale Mail](armor.json#L218) | Very Rare | required |  |
| [↳ Blue Dragon Scale Mail](armor.json#L239) | Very Rare | required |  |
| [↳ Brass Dragon Scale Mail](armor.json#L260) | Very Rare | required |  |
| [↳ Bronze Dragon Scale Mail](armor.json#L281) | Very Rare | required |  |
| [↳ Copper Dragon Scale Mail](armor.json#L302) | Very Rare | required |  |
| [↳ Gold Dragon Scale Mail](armor.json#L323) | Very Rare | required |  |
| [↳ Green Dragon Scale Mail](armor.json#L344) | Very Rare | required |  |
| [↳ Red Dragon Scale Mail](armor.json#L365) | Very Rare | required |  |
| [↳ Silver Dragon Scale Mail](armor.json#L386) | Very Rare | required |  |
| [↳ White Dragon Scale Mail](armor.json#L407) | Very Rare | required |  |
| [Dwarven Plate](armor.json#L428) | Very Rare | none |  |
| [Elven Chain](armor.json#L444) | Rare | none |  |
| [Glamoured Studded Leather Armor](armor.json#L460) | Rare | none |  |
| [Mithral Armor](armor.json#L476) | Uncommon | none |  |
| [Plate Armor of Etherealness](armor.json#L489) | Legendary | required |  |
| [Shield of Missile Attraction](armor.json#L505) | Rare | required |  |
| [Shield, +1, +2, or +3](armor.json#L520) | Varies | none | 3 |
| [↳ Shield, +1](armor.json#L537) | Uncommon | none |  |
| [↳ Shield, +2](armor.json#L553) | Rare | none |  |
| [↳ Shield, +3](armor.json#L569) | Very Rare | none |  |
| [Spellguard Shield](armor.json#L585) | Very Rare | required |  |

[Back to categories](#browse-by-category)

## Potions

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Oil of Etherealness](potions.json#L2) | Rare | none |  |
| [Oil of Sharpness](potions.json#L18) | Very Rare | none |  |
| [Oil of Slipperiness](potions.json#L31) | Uncommon | none |  |
| [Philter of Love](potions.json#L49) | Uncommon | none |  |
| [Potion of Animal Friendship](potions.json#L62) | Uncommon | none |  |
| [Potion of Clairvoyance](potions.json#L82) | Rare | none |  |
| [Potion of Climbing](potions.json#L98) | Common | none |  |
| [Potion of Diminution](potions.json#L117) | Rare | none |  |
| [Potion of Flying](potions.json#L133) | Very Rare | none |  |
| [Potion of Gaseous Form](potions.json#L153) | Rare | none |  |
| [Potion of Giant Strength](potions.json#L169) | Varies | none | 6 |
| [↳ Potion of Hill Giant Strength](potions.json#L197) | Uncommon | none |  |
| [↳ Potion of Frost Giant Strength](potions.json#L217) | Rare | none |  |
| [↳ Potion of Stone Giant Strength](potions.json#L237) | Rare | none |  |
| [↳ Potion of Fire Giant Strength](potions.json#L257) | Rare | none |  |
| [↳ Potion of Cloud Giant Strength](potions.json#L277) | Very Rare | none |  |
| [↳ Potion of Storm Giant Strength](potions.json#L297) | Legendary | none |  |
| [Potion of Growth](potions.json#L317) | Uncommon | none |  |
| [Potion of Healing](potions.json#L333) | Varies | none | 4 |
| [↳ Potion of Healing](potions.json#L358) | Common | none |  |
| [↳ Potion of Greater Healing](potions.json#L377) | Uncommon | none |  |
| [↳ Potion of Superior Healing](potions.json#L391) | Rare | none |  |
| [↳ Potion of Supreme Healing](potions.json#L405) | Very Rare | none |  |
| [Potion of Heroism](potions.json#L419) | Rare | none |  |
| [Potion of Invisibility](potions.json#L435) | Very Rare | none |  |
| [Potion of Mind Reading](potions.json#L448) | Rare | none |  |
| [Potion of Poison](potions.json#L464) | Uncommon | none |  |
| [Potion of Resistance](potions.json#L478) | Uncommon | none | 10 |
| [↳ Potion of Acid Resistance](potions.json#L514) | Uncommon | none |  |
| [↳ Potion of Cold Resistance](potions.json#L530) | Uncommon | none |  |
| [↳ Potion of Fire Resistance](potions.json#L546) | Uncommon | none |  |
| [↳ Potion of Force Resistance](potions.json#L562) | Uncommon | none |  |
| [↳ Potion of Lightning Resistance](potions.json#L578) | Uncommon | none |  |
| [↳ Potion of Necrotic Resistance](potions.json#L594) | Uncommon | none |  |
| [↳ Potion of Poison Resistance](potions.json#L610) | Uncommon | none |  |
| [↳ Potion of Psychic Resistance](potions.json#L626) | Uncommon | none |  |
| [↳ Potion of Radiant Resistance](potions.json#L642) | Uncommon | none |  |
| [↳ Potion of Thunder Resistance](potions.json#L658) | Uncommon | none |  |
| [Potion of Speed](potions.json#L674) | Very Rare | none |  |
| [Potion of Water Breathing](potions.json#L690) | Uncommon | none |  |

[Back to categories](#browse-by-category)

## Rings

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Ring of Animal Influence](rings.json#L2) | Rare | none |  |
| [Ring of Djinni Summoning](rings.json#L38) | Legendary | required |  |
| [Ring of Elemental Command](rings.json#L52) | Legendary | required | 4 |
| [↳ Ring of Air Elemental Command](rings.json#L94) | Legendary | required |  |
| [↳ Ring of Earth Elemental Command](rings.json#L125) | Legendary | required |  |
| [↳ Ring of Fire Elemental Command](rings.json#L156) | Legendary | required |  |
| [↳ Ring of Water Elemental Command](rings.json#L189) | Legendary | required |  |
| [Ring of Evasion](rings.json#L219) | Rare | required |  |
| [Ring of Feather Falling](rings.json#L236) | Rare | required |  |
| [Ring of Free Action](rings.json#L248) | Rare | required |  |
| [Ring of Invisibility](rings.json#L260) | Legendary | required |  |
| [Ring of Jumping](rings.json#L272) | Uncommon | required |  |
| [Ring of Mind Shielding](rings.json#L290) | Uncommon | required |  |
| [Ring of Protection](rings.json#L304) | Rare | required |  |
| [Ring of Regeneration](rings.json#L320) | Very Rare | required |  |
| [Ring of Resistance](rings.json#L332) | Rare | required | 10 |
| [↳ Ring of Acid Resistance](rings.json#L367) | Rare | required |  |
| [↳ Ring of Cold Resistance](rings.json#L382) | Rare | required |  |
| [↳ Ring of Fire Resistance](rings.json#L397) | Rare | required |  |
| [↳ Ring of Force Resistance](rings.json#L412) | Rare | required |  |
| [↳ Ring of Lightning Resistance](rings.json#L427) | Rare | required |  |
| [↳ Ring of Necrotic Resistance](rings.json#L442) | Rare | required |  |
| [↳ Ring of Poison Resistance](rings.json#L457) | Rare | required |  |
| [↳ Ring of Psychic Resistance](rings.json#L472) | Rare | required |  |
| [↳ Ring of Radiant Resistance](rings.json#L487) | Rare | required |  |
| [↳ Ring of Thunder Resistance](rings.json#L502) | Rare | required |  |
| [Ring of Shooting Stars](rings.json#L517) | Very Rare | required outdoors at night |  |
| [Ring of Spell Storing](rings.json#L561) | Rare | required |  |
| [Ring of Spell Turning](rings.json#L575) | Legendary | required |  |
| [Ring of Swimming](rings.json#L587) | Uncommon | none |  |
| [Ring of Telekinesis](rings.json#L605) | Very Rare | required |  |
| [Ring of the Ram](rings.json#L623) | Rare | required |  |
| [Ring of Three Wishes](rings.json#L641) | Legendary | none |  |
| [Ring of Warmth](rings.json#L662) | Uncommon | required |  |
| [Ring of Water Walking](rings.json#L677) | Uncommon | none |  |
| [Ring of X-ray Vision](rings.json#L689) | Rare | required |  |

[Back to categories](#browse-by-category)

## Rods

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Immovable Rod](rods.json#L2) | Uncommon | none |  |
| [Rod of Absorption](rods.json#L14) | Very Rare | required |  |
| [Rod of Alertness](rods.json#L29) | Very Rare | required |  |
| [Rod of Lordly Might](rods.json#L59) | Legendary | required |  |
| [Rod of Rulership](rods.json#L85) | Rare | required |  |
| [Rod of Security](rods.json#L97) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Scrolls

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Spell Scroll](scrolls.json#L2) | Varies | none | 10 |
| [↳ Spell Scroll (Cantrip)](scrolls.json#L42) | Common | none |  |
| [↳ Spell Scroll (1st)](scrolls.json#L60) | Common | none |  |
| [↳ Spell Scroll (2nd)](scrolls.json#L79) | Uncommon | none |  |
| [↳ Spell Scroll (3rd)](scrolls.json#L98) | Uncommon | none |  |
| [↳ Spell Scroll (4th)](scrolls.json#L117) | Rare | none |  |
| [↳ Spell Scroll (5th)](scrolls.json#L136) | Rare | none |  |
| [↳ Spell Scroll (6th)](scrolls.json#L155) | Very Rare | none |  |
| [↳ Spell Scroll (7th)](scrolls.json#L174) | Very Rare | none |  |
| [↳ Spell Scroll (8th)](scrolls.json#L193) | Very Rare | none |  |
| [↳ Spell Scroll (9th)](scrolls.json#L212) | Legendary | none |  |

[Back to categories](#browse-by-category)

## Staves

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Staff of Charming](staves.json#L2) | Rare | required by a bard, cleric, druid, sorcerer, warlock, or wizard |  |
| [Staff of Fire](staves.json#L43) | Very Rare | required by a druid, sorcerer, warlock, or wizard |  |
| [Staff of Frost](staves.json#L87) | Very Rare | required by a druid, sorcerer, warlock, or wizard |  |
| [Staff of Healing](staves.json#L136) | Rare | required by a bard, cleric, or druid |  |
| [Staff of Power](staves.json#L179) | Very Rare | required by a sorcerer, warlock, or wizard |  |
| [Staff of Striking](staves.json#L263) | Very Rare | required |  |
| [Staff of Swarming Insects](staves.json#L289) | Rare | required by a bard, cleric, druid, sorcerer, warlock, or wizard |  |
| [Staff of the Magi](staves.json#L325) | Legendary | required by a sorcerer, warlock, or wizard |  |
| [Staff of the Python](staves.json#L452) | Uncommon | required by a cleric, druid, or warlock |  |
| [Staff of the Woodlands](staves.json#L467) | Rare | required by a druid |  |
| [Staff of Thunder and Lightning](staves.json#L539) | Very Rare | required |  |
| [Staff of Withering](staves.json#L560) | Rare | required by a cleric, druid, or warlock |  |

[Back to categories](#browse-by-category)

## Wands

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Wand of Binding](wands.json#L2) | Rare | required by a spellcaster |  |
| [Wand of Enemy Detection](wands.json#L38) | Rare | required |  |
| [Wand of Fear](wands.json#L60) | Rare | required |  |
| [Wand of Fireballs](wands.json#L86) | Rare | required by a spellcaster |  |
| [Wand of Lightning Bolts](wands.json#L118) | Rare | required by a spellcaster |  |
| [Wand of Magic Detection](wands.json#L150) | Uncommon | none |  |
| [Wand of Magic Missiles](wands.json#L173) | Uncommon | none |  |
| [Wand of Paralysis](wands.json#L203) | Rare | required by a spellcaster |  |
| [Wand of Polymorph](wands.json#L226) | Very Rare | required by a spellcaster |  |
| [Wand of Secrets](wands.json#L256) | Uncommon | none |  |
| [Wand of the War Mage, +1, +2, or +3](wands.json#L273) | Varies | required by a spellcaster | 3 |
| [↳ Wand of the War Mage, +1](wands.json#L290) | Uncommon | required by a spellcaster |  |
| [↳ Wand of the War Mage, +2](wands.json#L306) | Rare | required by a spellcaster |  |
| [↳ Wand of the War Mage, +3](wands.json#L322) | Very Rare | required by a spellcaster |  |
| [Wand of Web](wands.json#L338) | Uncommon | required by a spellcaster |  |
| [Wand of Wonder](wands.json#L368) | Rare | required by a spellcaster |  |

[Back to categories](#browse-by-category)

## Weapons

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Berserker Axe](weapons.json#L2) | Rare | required |  |
| [Dagger of Venom](weapons.json#L22) | Rare | none |  |
| [Dancing Sword](weapons.json#L40) | Very Rare | required |  |
| [Defender](weapons.json#L55) | Legendary | required |  |
| [Dragon Slayer](weapons.json#L73) | Rare | none |  |
| [Dwarven Thrower](weapons.json#L91) | Very Rare | required by a dwarf |  |
| [Flame Tongue](weapons.json#L109) | Rare | required |  |
| [Frost Brand](weapons.json#L122) | Very Rare | required |  |
| [Giant Slayer](weapons.json#L140) | Rare | none |  |
| [Hammer of Thunderbolts](weapons.json#L158) | Legendary | partial Giant's Bane and charges require attunement while wearing both a belt of giant strength and gauntlets of ogre power. |  |
| [Holy Avenger](weapons.json#L183) | Legendary | required by a paladin |  |
| [Javelin of Lightning](weapons.json#L202) | Uncommon | none |  |
| [Luck Blade](weapons.json#L216) | Legendary | required |  |
| [Mace of Disruption](weapons.json#L246) | Rare | required |  |
| [Mace of Smiting](weapons.json#L260) | Rare | none |  |
| [Mace of Terror](weapons.json#L278) | Rare | required |  |
| [Nine Lives Stealer](weapons.json#L297) | Very Rare | required |  |
| [Oathbow](weapons.json#L318) | Very Rare | required |  |
| [Scimitar of Speed](weapons.json#L333) | Very Rare | required |  |
| [Sun Blade](weapons.json#L350) | Rare | required |  |
| [Sword of Life Stealing](weapons.json#L369) | Rare | required |  |
| [Sword of Sharpness](weapons.json#L382) | Very Rare | required |  |
| [Sword of Wounding](weapons.json#L397) | Rare | required |  |
| [Trident of Fish Command](weapons.json#L411) | Uncommon | required |  |
| [Vicious Weapon](weapons.json#L436) | Rare | none |  |
| [Vorpal Sword](weapons.json#L449) | Legendary | required |  |
| [Weapon, +1, +2, or +3](weapons.json#L467) | Varies | none | 3 |
| [↳ Weapon, +1](weapons.json#L484) | Uncommon | none |  |
| [↳ Weapon, +2](weapons.json#L501) | Rare | none |  |
| [↳ Weapon, +3](weapons.json#L518) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Wondrous items

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Amulet of Health](wondrous-items.json#L2) | Rare | required |  |
| [Amulet of Proof against Detection and Location](wondrous-items.json#L20) | Uncommon | required |  |
| [Amulet of the Planes](wondrous-items.json#L32) | Very Rare | required |  |
| [Apparatus of the Crab](wondrous-items.json#L49) | Legendary | none |  |
| [Bag of Beans](wondrous-items.json#L82) | Rare | none |  |
| [Bag of Devouring](wondrous-items.json#L111) | Very Rare | none |  |
| [Bag of Holding](wondrous-items.json#L126) | Uncommon | none |  |
| [Bag of Tricks](wondrous-items.json#L140) | Uncommon | none | 3 |
| [↳ Gray Bag of Tricks](wondrous-items.json#L192) | Uncommon | none |  |
| [↳ Rust Bag of Tricks](wondrous-items.json#L218) | Uncommon | none |  |
| [↳ Tan Bag of Tricks](wondrous-items.json#L244) | Uncommon | none |  |
| [Bead of Force](wondrous-items.json#L270) | Rare | none |  |
| [Belt of Dwarvenkind](wondrous-items.json#L285) | Rare | required |  |
| [Belt of Giant Strength](wondrous-items.json#L313) | Varies | required | 6 |
| [↳ Belt of Hill Giant Strength](wondrous-items.json#L340) | Rare | required |  |
| [↳ Belt of Stone Giant Strength](wondrous-items.json#L358) | Very Rare | required |  |
| [↳ Belt of Frost Giant Strength](wondrous-items.json#L376) | Very Rare | required |  |
| [↳ Belt of Fire Giant Strength](wondrous-items.json#L394) | Very Rare | required |  |
| [↳ Belt of Cloud Giant Strength](wondrous-items.json#L412) | Legendary | required |  |
| [↳ Belt of Storm Giant Strength](wondrous-items.json#L430) | Legendary | required |  |
| [Boots of Elvenkind](wondrous-items.json#L448) | Uncommon | none |  |
| [Boots of Levitation](wondrous-items.json#L460) | Rare | required |  |
| [Boots of Speed](wondrous-items.json#L478) | Rare | required |  |
| [Boots of Striding and Springing](wondrous-items.json#L491) | Uncommon | required |  |
| [Boots of the Winterlands](wondrous-items.json#L503) | Uncommon | required |  |
| [Bowl of Commanding Water Elementals](wondrous-items.json#L521) | Rare | none |  |
| [Bracers of Archery](wondrous-items.json#L537) | Uncommon | required |  |
| [Bracers of Defense](wondrous-items.json#L549) | Rare | required |  |
| [Brazier of Commanding Fire Elementals](wondrous-items.json#L561) | Rare | none |  |
| [Brooch of Shielding](wondrous-items.json#L577) | Uncommon | required |  |
| [Broom of Flying](wondrous-items.json#L592) | Uncommon | none |  |
| [Candle of Invocation](wondrous-items.json#L605) | Very Rare | required |  |
| [Cape of the Mountebank](wondrous-items.json#L637) | Rare | none |  |
| [Carpet of Flying](wondrous-items.json#L656) | Very Rare | none | 4 |
| [↳ Carpet of Flying (3 ft. × 5 ft.)](wondrous-items.json#L681) | Very Rare | none |  |
| [↳ Carpet of Flying (4 ft. × 6 ft.)](wondrous-items.json#L694) | Very Rare | none |  |
| [↳ Carpet of Flying (5 ft. × 7 ft.)](wondrous-items.json#L707) | Very Rare | none |  |
| [↳ Carpet of Flying (6 ft. × 9 ft.)](wondrous-items.json#L720) | Very Rare | none |  |
| [Censer of Controlling Air Elementals](wondrous-items.json#L733) | Rare | none |  |
| [Chime of Opening](wondrous-items.json#L749) | Rare | none |  |
| [Circlet of Blasting](wondrous-items.json#L762) | Uncommon | none |  |
| [Cloak of Arachnida](wondrous-items.json#L781) | Very Rare | required |  |
| [Cloak of Displacement](wondrous-items.json#L814) | Rare | required |  |
| [Cloak of Elvenkind](wondrous-items.json#L826) | Uncommon | required |  |
| [Cloak of Protection](wondrous-items.json#L838) | Uncommon | required |  |
| [Cloak of the Bat](wondrous-items.json#L854) | Rare | required |  |
| [Cloak of the Manta Ray](wondrous-items.json#L873) | Uncommon | none |  |
| [Crystal Ball](wondrous-items.json#L891) | Very Rare | required | 3 |
| [↳ Crystal Ball of Mind Reading](wondrous-items.json#L917) | Legendary | required |  |
| [↳ Crystal Ball of Telepathy](wondrous-items.json#L940) | Legendary | required |  |
| [↳ Crystal Ball of True Seeing](wondrous-items.json#L964) | Legendary | required |  |
| [Cube of Force](wondrous-items.json#L983) | Rare | required |  |
| [Cubic Gate](wondrous-items.json#L1019) | Legendary | none |  |
| [Decanter of Endless Water](wondrous-items.json#L1049) | Uncommon | none |  |
| [Deck of Illusions](wondrous-items.json#L1065) | Uncommon | none |  |
| [Deck of Many Things](wondrous-items.json#L1115) | Legendary | none |  |
| [Dimensional Shackles](wondrous-items.json#L1170) | Rare | none |  |
| [Dust of Disappearance](wondrous-items.json#L1183) | Uncommon | none |  |
| [Dust of Dryness](wondrous-items.json#L1196) | Uncommon | none |  |
| [Dust of Sneezing and Choking](wondrous-items.json#L1211) | Uncommon | none |  |
| [Efficient Quiver](wondrous-items.json#L1225) | Uncommon | none |  |
| [Efreeti Bottle](wondrous-items.json#L1238) | Very Rare | none |  |
| [Elemental Gem](wondrous-items.json#L1256) | Uncommon | none | 4 |
| [↳ Air Elemental Gem](wondrous-items.json#L1283) | Uncommon | none |  |
| [↳ Earth Elemental Gem](wondrous-items.json#L1299) | Uncommon | none |  |
| [↳ Fire Elemental Gem](wondrous-items.json#L1315) | Uncommon | none |  |
| [↳ Water Elemental Gem](wondrous-items.json#L1331) | Uncommon | none |  |
| [Eversmoking Bottle](wondrous-items.json#L1347) | Uncommon | none |  |
| [Eyes of Charming](wondrous-items.json#L1360) | Uncommon | required |  |
| [Eyes of Minute Seeing](wondrous-items.json#L1384) | Uncommon | none |  |
| [Eyes of the Eagle](wondrous-items.json#L1396) | Uncommon | required |  |
| [Feather Token](wondrous-items.json#L1408) | Rare | none | 6 |
| [↳ Anchor Feather Token](wondrous-items.json#L1443) | Rare | none |  |
| [↳ Bird Feather Token](wondrous-items.json#L1457) | Rare | none |  |
| [↳ Fan Feather Token](wondrous-items.json#L1471) | Rare | none |  |
| [↳ Swan Boat Feather Token](wondrous-items.json#L1485) | Rare | none |  |
| [↳ Tree Feather Token](wondrous-items.json#L1499) | Rare | none |  |
| [↳ Whip Feather Token](wondrous-items.json#L1513) | Rare | none |  |
| [Figurine of Wondrous Power](wondrous-items.json#L1528) | Varies | none | 9 |
| [↳ Bronze Griffon Figurine of Wondrous Power](wondrous-items.json#L1575) | Rare | none |  |
| [↳ Ebony Fly Figurine of Wondrous Power](wondrous-items.json#L1590) | Rare | none |  |
| [↳ Golden Lions Figurine of Wondrous Power](wondrous-items.json#L1615) | Rare | none |  |
| [↳ Ivory Goats Figurine of Wondrous Power](wondrous-items.json#L1630) | Rare | none |  |
| [↳ Marble Elephant Figurine of Wondrous Power](wondrous-items.json#L1648) | Rare | none |  |
| [↳ Obsidian Steed Figurine of Wondrous Power](wondrous-items.json#L1663) | Very Rare | none |  |
| [↳ Onyx Dog Figurine of Wondrous Power](wondrous-items.json#L1679) | Rare | none |  |
| [↳ Serpentine Owl Figurine of Wondrous Power](wondrous-items.json#L1694) | Rare | none |  |
| [↳ Silver Raven Figurine of Wondrous Power](wondrous-items.json#L1709) | Uncommon | none |  |
| [Folding Boat](wondrous-items.json#L1730) | Rare | none |  |
| [Gauntlets of Ogre Power](wondrous-items.json#L1746) | Uncommon | required |  |
| [Gem of Brightness](wondrous-items.json#L1764) | Uncommon | none |  |
| [Gem of Seeing](wondrous-items.json#L1783) | Rare | required |  |
| [Gloves of Missile Snaring](wondrous-items.json#L1801) | Uncommon | required |  |
| [Gloves of Swimming and Climbing](wondrous-items.json#L1813) | Uncommon | required |  |
| [Goggles of Night](wondrous-items.json#L1825) | Uncommon | none |  |
| [Handy Haversack](wondrous-items.json#L1843) | Rare | none |  |
| [Hat of Disguise](wondrous-items.json#L1858) | Uncommon | required |  |
| [Headband of Intellect](wondrous-items.json#L1876) | Uncommon | required |  |
| [Helm of Brilliance](wondrous-items.json#L1894) | Very Rare | required |  |
| [Helm of Comprehending Languages](wondrous-items.json#L1930) | Uncommon | none |  |
| [Helm of Telepathy](wondrous-items.json#L1948) | Uncommon | required |  |
| [Helm of Teleportation](wondrous-items.json#L1972) | Rare | required |  |
| [Horn of Blasting](wondrous-items.json#L1996) | Rare | none |  |
| [Horn of Valhalla](wondrous-items.json#L2009) | Varies | none | 4 |
| [↳ Silver Horn of Valhalla](wondrous-items.json#L2034) | Rare | none |  |
| [↳ Brass Horn of Valhalla](wondrous-items.json#L2047) | Rare | none |  |
| [↳ Bronze Horn of Valhalla](wondrous-items.json#L2060) | Very Rare | none |  |
| [↳ Iron Horn of Valhalla](wondrous-items.json#L2073) | Legendary | none |  |
| [Horseshoes of a Zephyr](wondrous-items.json#L2086) | Very Rare | none |  |
| [Horseshoes of Speed](wondrous-items.json#L2098) | Rare | none |  |
| [Instant Fortress](wondrous-items.json#L2110) | Rare | none |  |
| [Ioun Stone](wondrous-items.json#L2126) | Varies | required | 14 |
| [↳ Ioun Stone of Absorption](wondrous-items.json#L2173) | Very Rare | required |  |
| [↳ Ioun Stone of Agility](wondrous-items.json#L2189) | Very Rare | required |  |
| [↳ Ioun Stone of Awareness](wondrous-items.json#L2211) | Rare | required |  |
| [↳ Ioun Stone of Fortitude](wondrous-items.json#L2226) | Very Rare | required |  |
| [↳ Ioun Stone of Greater Absorption](wondrous-items.json#L2248) | Legendary | required |  |
| [↳ Ioun Stone of Insight](wondrous-items.json#L2264) | Very Rare | required |  |
| [↳ Ioun Stone of Intellect](wondrous-items.json#L2286) | Very Rare | required |  |
| [↳ Ioun Stone of Leadership](wondrous-items.json#L2308) | Very Rare | required |  |
| [↳ Ioun Stone of Mastery](wondrous-items.json#L2330) | Legendary | required |  |
| [↳ Ioun Stone of Protection](wondrous-items.json#L2348) | Rare | required |  |
| [↳ Ioun Stone of Regeneration](wondrous-items.json#L2366) | Legendary | required |  |
| [↳ Ioun Stone of Reserve](wondrous-items.json#L2381) | Rare | required |  |
| [↳ Ioun Stone of Strength](wondrous-items.json#L2398) | Very Rare | required |  |
| [↳ Ioun Stone of Sustenance](wondrous-items.json#L2420) | Rare | required |  |
| [Iron Bands of Binding](wondrous-items.json#L2435) | Rare | none |  |
| [Iron Flask](wondrous-items.json#L2450) | Legendary | none |  |
| [Lantern of Revealing](wondrous-items.json#L2486) | Uncommon | none |  |
| [Mantle of Spell Resistance](wondrous-items.json#L2498) | Rare | required |  |
| [Manual of Bodily Health](wondrous-items.json#L2510) | Very Rare | none |  |
| [Manual of Gainful Exercise](wondrous-items.json#L2529) | Very Rare | none |  |
| [Manual of Golems](wondrous-items.json#L2548) | Very Rare | none | 4 |
| [↳ Manual of Clay Golems](wondrous-items.json#L2574) | Very Rare | none |  |
| [↳ Manual of Flesh Golems](wondrous-items.json#L2589) | Very Rare | none |  |
| [↳ Manual of Iron Golems](wondrous-items.json#L2604) | Very Rare | none |  |
| [↳ Manual of Stone Golems](wondrous-items.json#L2619) | Very Rare | none |  |
| [Manual of Quickness of Action](wondrous-items.json#L2634) | Very Rare | none |  |
| [Marvelous Pigments](wondrous-items.json#L2653) | Very Rare | none |  |
| [Medallion of Thoughts](wondrous-items.json#L2670) | Uncommon | required |  |
| [Mirror of Life Trapping](wondrous-items.json#L2694) | Very Rare | none |  |
| [Necklace of Adaptation](wondrous-items.json#L2712) | Uncommon | required |  |
| [Necklace of Fireballs](wondrous-items.json#L2724) | Rare | none |  |
| [Necklace of Prayer Beads](wondrous-items.json#L2750) | Rare | required by a cleric, druid, or paladin |  |
| [Orb of Dragonkind](wondrous-items.json#L2803) | Artifact | required |  |
| [Pearl of Power](wondrous-items.json#L2860) | Uncommon | required by a spellcaster |  |
| [Periapt of Health](wondrous-items.json#L2873) | Uncommon | none |  |
| [Periapt of Proof against Poison](wondrous-items.json#L2885) | Rare | none |  |
| [Periapt of Wound Closure](wondrous-items.json#L2903) | Uncommon | required |  |
| [Pipes of Haunting](wondrous-items.json#L2915) | Uncommon | none |  |
| [Pipes of the Sewers](wondrous-items.json#L2932) | Uncommon | required |  |
| [Portable Hole](wondrous-items.json#L2951) | Rare | none |  |
| [Restorative Ointment](wondrous-items.json#L2967) | Uncommon | none |  |
| [Robe of Eyes](wondrous-items.json#L2982) | Rare | required |  |
| [Robe of Scintillating Colors](wondrous-items.json#L3005) | Very Rare | required |  |
| [Robe of Stars](wondrous-items.json#L3022) | Very Rare | required |  |
| [Robe of the Archmagi](wondrous-items.json#L3051) | Legendary | required by a sorcerer, warlock, or wizard |  |
| [Robe of Useful Items](wondrous-items.json#L3072) | Uncommon | none |  |
| [Rope of Climbing](wondrous-items.json#L3106) | Uncommon | none |  |
| [Rope of Entanglement](wondrous-items.json#L3120) | Rare | none |  |
| [Scarab of Protection](wondrous-items.json#L3134) | Legendary | required |  |
| [Slippers of Spider Climbing](wondrous-items.json#L3151) | Uncommon | required |  |
| [Sovereign Glue](wondrous-items.json#L3169) | Legendary | none |  |
| [Sphere of Annihilation](wondrous-items.json#L3183) | Legendary | none |  |
| [Stone of Controlling Earth Elementals](wondrous-items.json#L3204) | Rare | none |  |
| [Stone of Good Luck (Luckstone)](wondrous-items.json#L3219) | Uncommon | required |  |
| [Talisman of Pure Good](wondrous-items.json#L3235) | Legendary | required by a creature of good alignment |  |
| [Talisman of the Sphere](wondrous-items.json#L3253) | Legendary | required |  |
| [Talisman of Ultimate Evil](wondrous-items.json#L3265) | Legendary | required by a creature of evil alignment |  |
| [Tome of Clear Thought](wondrous-items.json#L3283) | Very Rare | none |  |
| [Tome of Leadership and Influence](wondrous-items.json#L3302) | Very Rare | none |  |
| [Tome of Understanding](wondrous-items.json#L3321) | Very Rare | none |  |
| [Universal Solvent](wondrous-items.json#L3340) | Legendary | none |  |
| [Well of Many Worlds](wondrous-items.json#L3353) | Legendary | none |  |
| [Wind Fan](wondrous-items.json#L3366) | Uncommon | none |  |
| [Winged Boots](wondrous-items.json#L3384) | Uncommon | required |  |
| [Wings of Flying](wondrous-items.json#L3403) | Rare | required |  |

[Back to categories](#browse-by-category)
