# Magic items

240 main entries and 126 named variants. Follow an item link to its JSON record. The arrow marks a variant of the preceding main entry.

[Sources and license](../SOURCES.md) · [Mundane equipment](../equipment/)

## Design notes

- Use the stable `id` for inventories. Names can repeat, as with the Potion of Healing family and its common form.
- `variantIds` lists the choices. Each variant links back through `parentId`. Consult the parent for shared rules. The standard Crystal Ball also works as a standalone item.
- `baseType` describes compatible equipment. `attunement` is none, required or partial. Check `attunementCondition` for restrictions and the description for exceptions.
- Keep current charges, bearer, chosen spell and other instance details separate from these definitions. Scrolls record level, save DC and attack bonus. No effects are executed.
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
| [↳ Ammunition, +1](ammunition.json#L19) | Uncommon | none |  |
| [↳ Ammunition, +2](ammunition.json#L32) | Rare | none |  |
| [↳ Ammunition, +3](ammunition.json#L45) | Very Rare | none |  |
| [Arrow of Slaying](ammunition.json#L58) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Armor

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Adamantine Armor](armor.json#L2) | Uncommon | none |  |
| [Animated Shield](armor.json#L15) | Very Rare | required |  |
| [Armor of Invulnerability](armor.json#L28) | Legendary | required |  |
| [Armor of Resistance](armor.json#L41) | Rare | required |  |
| [Armor of Vulnerability](armor.json#L66) | Rare | required |  |
| [Armor, +1, +2, or +3](armor.json#L80) | Varies | none | 3 |
| [↳ Armor, +1](armor.json#L97) | Rare | none |  |
| [↳ Armor, +2](armor.json#L110) | Very Rare | none |  |
| [↳ Armor, +3](armor.json#L123) | Legendary | none |  |
| [Arrow-Catching Shield](armor.json#L136) | Rare | required |  |
| [Demon Armor](armor.json#L149) | Very Rare | required |  |
| [Dragon Scale Mail](armor.json#L163) | Very Rare | required | 10 |
| [↳ Black Dragon Scale Mail](armor.json#L201) | Very Rare | required |  |
| [↳ Blue Dragon Scale Mail](armor.json#L216) | Very Rare | required |  |
| [↳ Brass Dragon Scale Mail](armor.json#L231) | Very Rare | required |  |
| [↳ Bronze Dragon Scale Mail](armor.json#L246) | Very Rare | required |  |
| [↳ Copper Dragon Scale Mail](armor.json#L261) | Very Rare | required |  |
| [↳ Gold Dragon Scale Mail](armor.json#L276) | Very Rare | required |  |
| [↳ Green Dragon Scale Mail](armor.json#L291) | Very Rare | required |  |
| [↳ Red Dragon Scale Mail](armor.json#L306) | Very Rare | required |  |
| [↳ Silver Dragon Scale Mail](armor.json#L321) | Very Rare | required |  |
| [↳ White Dragon Scale Mail](armor.json#L336) | Very Rare | required |  |
| [Dwarven Plate](armor.json#L351) | Very Rare | none |  |
| [Elven Chain](armor.json#L364) | Rare | none |  |
| [Glamoured Studded Leather Armor](armor.json#L377) | Rare | none |  |
| [Mithral Armor](armor.json#L390) | Uncommon | none |  |
| [Plate Armor of Etherealness](armor.json#L403) | Legendary | required |  |
| [Shield of Missile Attraction](armor.json#L416) | Rare | required |  |
| [Shield, +1, +2, or +3](armor.json#L430) | Varies | none | 3 |
| [↳ Shield, +1](armor.json#L447) | Uncommon | none |  |
| [↳ Shield, +2](armor.json#L460) | Rare | none |  |
| [↳ Shield, +3](armor.json#L473) | Very Rare | none |  |
| [Spellguard Shield](armor.json#L486) | Very Rare | required |  |

[Back to categories](#browse-by-category)

## Potions

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Oil of Etherealness](potions.json#L2) | Rare | none |  |
| [Oil of Sharpness](potions.json#L14) | Very Rare | none |  |
| [Oil of Slipperiness](potions.json#L26) | Uncommon | none |  |
| [Philter of Love](potions.json#L39) | Uncommon | none |  |
| [Potion of Animal Friendship](potions.json#L51) | Uncommon | none |  |
| [Potion of Clairvoyance](potions.json#L63) | Rare | none |  |
| [Potion of Climbing](potions.json#L75) | Common | none |  |
| [Potion of Diminution](potions.json#L87) | Rare | none |  |
| [Potion of Flying](potions.json#L99) | Very Rare | none |  |
| [Potion of Gaseous Form](potions.json#L111) | Rare | none |  |
| [Potion of Giant Strength](potions.json#L123) | Varies | none | 6 |
| [↳ Potion of Hill Giant Strength](potions.json#L150) | Uncommon | none |  |
| [↳ Potion of Frost Giant Strength](potions.json#L163) | Rare | none |  |
| [↳ Potion of Stone Giant Strength](potions.json#L176) | Rare | none |  |
| [↳ Potion of Fire Giant Strength](potions.json#L189) | Rare | none |  |
| [↳ Potion of Cloud Giant Strength](potions.json#L202) | Very Rare | none |  |
| [↳ Potion of Storm Giant Strength](potions.json#L215) | Legendary | none |  |
| [Potion of Growth](potions.json#L228) | Uncommon | none |  |
| [Potion of Healing](potions.json#L240) | Varies | none | 4 |
| [↳ Potion of Healing](potions.json#L264) | Common | none |  |
| [↳ Potion of Greater Healing](potions.json#L281) | Uncommon | none |  |
| [↳ Potion of Superior Healing](potions.json#L293) | Rare | none |  |
| [↳ Potion of Supreme Healing](potions.json#L305) | Very Rare | none |  |
| [Potion of Heroism](potions.json#L317) | Rare | none |  |
| [Potion of Invisibility](potions.json#L329) | Very Rare | none |  |
| [Potion of Mind Reading](potions.json#L341) | Rare | none |  |
| [Potion of Poison](potions.json#L353) | Uncommon | none |  |
| [Potion of Resistance](potions.json#L366) | Uncommon | none | 10 |
| [↳ Potion of Acid Resistance](potions.json#L401) | Uncommon | none |  |
| [↳ Potion of Cold Resistance](potions.json#L413) | Uncommon | none |  |
| [↳ Potion of Fire Resistance](potions.json#L425) | Uncommon | none |  |
| [↳ Potion of Force Resistance](potions.json#L437) | Uncommon | none |  |
| [↳ Potion of Lightning Resistance](potions.json#L449) | Uncommon | none |  |
| [↳ Potion of Necrotic Resistance](potions.json#L461) | Uncommon | none |  |
| [↳ Potion of Poison Resistance](potions.json#L473) | Uncommon | none |  |
| [↳ Potion of Psychic Resistance](potions.json#L485) | Uncommon | none |  |
| [↳ Potion of Radiant Resistance](potions.json#L497) | Uncommon | none |  |
| [↳ Potion of Thunder Resistance](potions.json#L509) | Uncommon | none |  |
| [Potion of Speed](potions.json#L521) | Very Rare | none |  |
| [Potion of Water Breathing](potions.json#L533) | Uncommon | none |  |

[Back to categories](#browse-by-category)

## Rings

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Ring of Animal Influence](rings.json#L2) | Rare | none |  |
| [Ring of Djinni Summoning](rings.json#L17) | Legendary | required |  |
| [Ring of Elemental Command](rings.json#L31) | Legendary | required | 4 |
| [↳ Ring of Air Elemental Command](rings.json#L68) | Legendary | required |  |
| [↳ Ring of Earth Elemental Command](rings.json#L87) | Legendary | required |  |
| [↳ Ring of Fire Elemental Command](rings.json#L106) | Legendary | required |  |
| [↳ Ring of Water Elemental Command](rings.json#L124) | Legendary | required |  |
| [Ring of Evasion](rings.json#L142) | Rare | required |  |
| [Ring of Feather Falling](rings.json#L154) | Rare | required |  |
| [Ring of Free Action](rings.json#L166) | Rare | required |  |
| [Ring of Invisibility](rings.json#L178) | Legendary | required |  |
| [Ring of Jumping](rings.json#L190) | Uncommon | required |  |
| [Ring of Mind Shielding](rings.json#L202) | Uncommon | required |  |
| [Ring of Protection](rings.json#L216) | Rare | required |  |
| [Ring of Regeneration](rings.json#L228) | Very Rare | required |  |
| [Ring of Resistance](rings.json#L240) | Rare | required | 10 |
| [↳ Ring of Acid Resistance](rings.json#L275) | Rare | required |  |
| [↳ Ring of Cold Resistance](rings.json#L287) | Rare | required |  |
| [↳ Ring of Fire Resistance](rings.json#L299) | Rare | required |  |
| [↳ Ring of Force Resistance](rings.json#L311) | Rare | required |  |
| [↳ Ring of Lightning Resistance](rings.json#L323) | Rare | required |  |
| [↳ Ring of Necrotic Resistance](rings.json#L335) | Rare | required |  |
| [↳ Ring of Poison Resistance](rings.json#L347) | Rare | required |  |
| [↳ Ring of Psychic Resistance](rings.json#L359) | Rare | required |  |
| [↳ Ring of Radiant Resistance](rings.json#L371) | Rare | required |  |
| [↳ Ring of Thunder Resistance](rings.json#L383) | Rare | required |  |
| [Ring of Shooting Stars](rings.json#L395) | Very Rare | required outdoors at night |  |
| [Ring of Spell Storing](rings.json#L420) | Rare | required |  |
| [Ring of Spell Turning](rings.json#L434) | Legendary | required |  |
| [Ring of Swimming](rings.json#L446) | Uncommon | none |  |
| [Ring of Telekinesis](rings.json#L458) | Very Rare | required |  |
| [Ring of the Ram](rings.json#L470) | Rare | required |  |
| [Ring of Three Wishes](rings.json#L483) | Legendary | none |  |
| [Ring of Warmth](rings.json#L495) | Uncommon | required |  |
| [Ring of Water Walking](rings.json#L507) | Uncommon | none |  |
| [Ring of X-ray Vision](rings.json#L519) | Rare | required |  |

[Back to categories](#browse-by-category)

## Rods

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Immovable Rod](rods.json#L2) | Uncommon | none |  |
| [Rod of Absorption](rods.json#L14) | Very Rare | required |  |
| [Rod of Alertness](rods.json#L29) | Very Rare | required |  |
| [Rod of Lordly Might](rods.json#L45) | Legendary | required |  |
| [Rod of Rulership](rods.json#L67) | Rare | required |  |
| [Rod of Security](rods.json#L79) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Scrolls

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Spell Scroll](scrolls.json#L2) | Varies | none | 10 |
| [↳ Spell Scroll (Cantrip)](scrolls.json#L41) | Common | none |  |
| [↳ Spell Scroll (1st)](scrolls.json#L58) | Common | none |  |
| [↳ Spell Scroll (2nd)](scrolls.json#L76) | Uncommon | none |  |
| [↳ Spell Scroll (3rd)](scrolls.json#L94) | Uncommon | none |  |
| [↳ Spell Scroll (4th)](scrolls.json#L112) | Rare | none |  |
| [↳ Spell Scroll (5th)](scrolls.json#L130) | Rare | none |  |
| [↳ Spell Scroll (6th)](scrolls.json#L148) | Very Rare | none |  |
| [↳ Spell Scroll (7th)](scrolls.json#L166) | Very Rare | none |  |
| [↳ Spell Scroll (8th)](scrolls.json#L184) | Very Rare | none |  |
| [↳ Spell Scroll (9th)](scrolls.json#L202) | Legendary | none |  |

[Back to categories](#browse-by-category)

## Staves

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Staff of Charming](staves.json#L2) | Rare | required by a bard, cleric, druid, sorcerer, warlock, or wizard |  |
| [Staff of Fire](staves.json#L17) | Very Rare | required by a druid, sorcerer, warlock, or wizard |  |
| [Staff of Frost](staves.json#L32) | Very Rare | required by a druid, sorcerer, warlock, or wizard |  |
| [Staff of Healing](staves.json#L47) | Rare | required by a bard, cleric, or druid |  |
| [Staff of Power](staves.json#L61) | Very Rare | required by a sorcerer, warlock, or wizard |  |
| [Staff of Striking](staves.json#L84) | Very Rare | required |  |
| [Staff of Swarming Insects](staves.json#L97) | Rare | required by a bard, cleric, druid, sorcerer, warlock, or wizard |  |
| [Staff of the Magi](staves.json#L112) | Legendary | required by a sorcerer, warlock, or wizard |  |
| [Staff of the Python](staves.json#L136) | Uncommon | required by a cleric, druid, or warlock |  |
| [Staff of the Woodlands](staves.json#L151) | Rare | required by a druid |  |
| [Staff of Thunder and Lightning](staves.json#L168) | Very Rare | required |  |
| [Staff of Withering](staves.json#L185) | Rare | required by a cleric, druid, or warlock |  |

[Back to categories](#browse-by-category)

## Wands

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Wand of Binding](wands.json#L2) | Rare | required by a spellcaster |  |
| [Wand of Enemy Detection](wands.json#L17) | Rare | required |  |
| [Wand of Fear](wands.json#L30) | Rare | required |  |
| [Wand of Fireballs](wands.json#L44) | Rare | required by a spellcaster |  |
| [Wand of Lightning Bolts](wands.json#L58) | Rare | required by a spellcaster |  |
| [Wand of Magic Detection](wands.json#L72) | Uncommon | none |  |
| [Wand of Magic Missiles](wands.json#L84) | Uncommon | none |  |
| [Wand of Paralysis](wands.json#L97) | Rare | required by a spellcaster |  |
| [Wand of Polymorph](wands.json#L111) | Very Rare | required by a spellcaster |  |
| [Wand of Secrets](wands.json#L125) | Uncommon | none |  |
| [Wand of the War Mage, +1, +2, or +3](wands.json#L137) | Varies | required by a spellcaster | 3 |
| [↳ Wand of the War Mage, +1](wands.json#L154) | Uncommon | required by a spellcaster |  |
| [↳ Wand of the War Mage, +2](wands.json#L167) | Rare | required by a spellcaster |  |
| [↳ Wand of the War Mage, +3](wands.json#L180) | Very Rare | required by a spellcaster |  |
| [Wand of Web](wands.json#L193) | Uncommon | required by a spellcaster |  |
| [Wand of Wonder](wands.json#L207) | Rare | required by a spellcaster |  |

[Back to categories](#browse-by-category)

## Weapons

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Berserker Axe](weapons.json#L2) | Rare | required |  |
| [Dagger of Venom](weapons.json#L17) | Rare | none |  |
| [Dancing Sword](weapons.json#L31) | Very Rare | required |  |
| [Defender](weapons.json#L46) | Legendary | required |  |
| [Dragon Slayer](weapons.json#L60) | Rare | none |  |
| [Dwarven Thrower](weapons.json#L74) | Very Rare | required by a dwarf |  |
| [Flame Tongue](weapons.json#L88) | Rare | required |  |
| [Frost Brand](weapons.json#L101) | Very Rare | required |  |
| [Giant Slayer](weapons.json#L116) | Rare | none |  |
| [Hammer of Thunderbolts](weapons.json#L130) | Legendary | partial Giant's Bane and charges require attunement while wearing both a belt of giant strength and gauntlets of ogre power. |  |
| [Holy Avenger](weapons.json#L146) | Legendary | required by a paladin |  |
| [Javelin of Lightning](weapons.json#L161) | Uncommon | none |  |
| [Luck Blade](weapons.json#L175) | Legendary | required |  |
| [Mace of Disruption](weapons.json#L190) | Rare | required |  |
| [Mace of Smiting](weapons.json#L204) | Rare | none |  |
| [Mace of Terror](weapons.json#L218) | Rare | required |  |
| [Nine Lives Stealer](weapons.json#L232) | Very Rare | required |  |
| [Oathbow](weapons.json#L246) | Very Rare | required |  |
| [Scimitar of Speed](weapons.json#L261) | Very Rare | required |  |
| [Sun Blade](weapons.json#L274) | Rare | required |  |
| [Sword of Life Stealing](weapons.json#L289) | Rare | required |  |
| [Sword of Sharpness](weapons.json#L302) | Very Rare | required |  |
| [Sword of Wounding](weapons.json#L317) | Rare | required |  |
| [Trident of Fish Command](weapons.json#L331) | Uncommon | required |  |
| [Vicious Weapon](weapons.json#L344) | Rare | none |  |
| [Vorpal Sword](weapons.json#L357) | Legendary | required |  |
| [Weapon, +1, +2, or +3](weapons.json#L371) | Varies | none | 3 |
| [↳ Weapon, +1](weapons.json#L388) | Uncommon | none |  |
| [↳ Weapon, +2](weapons.json#L401) | Rare | none |  |
| [↳ Weapon, +3](weapons.json#L414) | Very Rare | none |  |

[Back to categories](#browse-by-category)

## Wondrous items

| Item | Rarity | Attunement | Variants |
| --- | --- | --- | ---: |
| [Amulet of Health](wondrous-items.json#L2) | Rare | required |  |
| [Amulet of Proof against Detection and Location](wondrous-items.json#L14) | Uncommon | required |  |
| [Amulet of the Planes](wondrous-items.json#L26) | Very Rare | required |  |
| [Apparatus of the Crab](wondrous-items.json#L38) | Legendary | none |  |
| [Bag of Beans](wondrous-items.json#L71) | Rare | none |  |
| [Bag of Devouring](wondrous-items.json#L99) | Very Rare | none |  |
| [Bag of Holding](wondrous-items.json#L114) | Uncommon | none |  |
| [Bag of Tricks](wondrous-items.json#L128) | Uncommon | none | 3 |
| [↳ Gray Bag of Tricks](wondrous-items.json#L180) | Uncommon | none |  |
| [↳ Rust Bag of Tricks](wondrous-items.json#L206) | Uncommon | none |  |
| [↳ Tan Bag of Tricks](wondrous-items.json#L232) | Uncommon | none |  |
| [Bead of Force](wondrous-items.json#L258) | Rare | none |  |
| [Belt of Dwarvenkind](wondrous-items.json#L272) | Rare | required |  |
| [Belt of Giant Strength](wondrous-items.json#L290) | Varies | required | 6 |
| [↳ Belt of Hill Giant Strength](wondrous-items.json#L317) | Rare | required |  |
| [↳ Belt of Stone Giant Strength](wondrous-items.json#L329) | Very Rare | required |  |
| [↳ Belt of Frost Giant Strength](wondrous-items.json#L341) | Very Rare | required |  |
| [↳ Belt of Fire Giant Strength](wondrous-items.json#L353) | Very Rare | required |  |
| [↳ Belt of Cloud Giant Strength](wondrous-items.json#L365) | Legendary | required |  |
| [↳ Belt of Storm Giant Strength](wondrous-items.json#L377) | Legendary | required |  |
| [Boots of Elvenkind](wondrous-items.json#L389) | Uncommon | none |  |
| [Boots of Levitation](wondrous-items.json#L401) | Rare | required |  |
| [Boots of Speed](wondrous-items.json#L413) | Rare | required |  |
| [Boots of Striding and Springing](wondrous-items.json#L426) | Uncommon | required |  |
| [Boots of the Winterlands](wondrous-items.json#L438) | Uncommon | required |  |
| [Bowl of Commanding Water Elementals](wondrous-items.json#L453) | Rare | none |  |
| [Bracers of Archery](wondrous-items.json#L466) | Uncommon | required |  |
| [Bracers of Defense](wondrous-items.json#L478) | Rare | required |  |
| [Brazier of Commanding Fire Elementals](wondrous-items.json#L490) | Rare | none |  |
| [Brooch of Shielding](wondrous-items.json#L503) | Uncommon | required |  |
| [Broom of Flying](wondrous-items.json#L515) | Uncommon | none |  |
| [Candle of Invocation](wondrous-items.json#L528) | Very Rare | required |  |
| [Cape of the Mountebank](wondrous-items.json#L554) | Rare | none |  |
| [Carpet of Flying](wondrous-items.json#L567) | Very Rare | none | 4 |
| [↳ Carpet of Flying (3 ft. × 5 ft.)](wondrous-items.json#L592) | Very Rare | none |  |
| [↳ Carpet of Flying (4 ft. × 6 ft.)](wondrous-items.json#L605) | Very Rare | none |  |
| [↳ Carpet of Flying (5 ft. × 7 ft.)](wondrous-items.json#L618) | Very Rare | none |  |
| [↳ Carpet of Flying (6 ft. × 9 ft.)](wondrous-items.json#L631) | Very Rare | none |  |
| [Censer of Controlling Air Elementals](wondrous-items.json#L644) | Rare | none |  |
| [Chime of Opening](wondrous-items.json#L657) | Rare | none |  |
| [Circlet of Blasting](wondrous-items.json#L670) | Uncommon | none |  |
| [Cloak of Arachnida](wondrous-items.json#L682) | Very Rare | required |  |
| [Cloak of Displacement](wondrous-items.json#L699) | Rare | required |  |
| [Cloak of Elvenkind](wondrous-items.json#L711) | Uncommon | required |  |
| [Cloak of Protection](wondrous-items.json#L723) | Uncommon | required |  |
| [Cloak of the Bat](wondrous-items.json#L735) | Rare | required |  |
| [Cloak of the Manta Ray](wondrous-items.json#L748) | Uncommon | none |  |
| [Crystal Ball](wondrous-items.json#L760) | Very Rare | required | 3 |
| [↳ Crystal Ball of Mind Reading](wondrous-items.json#L780) | Legendary | required |  |
| [↳ Crystal Ball of Telepathy](wondrous-items.json#L793) | Legendary | required |  |
| [↳ Crystal Ball of True Seeing](wondrous-items.json#L806) | Legendary | required |  |
| [Cube of Force](wondrous-items.json#L819) | Rare | required |  |
| [Cubic Gate](wondrous-items.json#L850) | Legendary | none |  |
| [Decanter of Endless Water](wondrous-items.json#L864) | Uncommon | none |  |
| [Deck of Illusions](wondrous-items.json#L880) | Uncommon | none |  |
| [Deck of Many Things](wondrous-items.json#L930) | Legendary | none |  |
| [Dimensional Shackles](wondrous-items.json#L985) | Rare | none |  |
| [Dust of Disappearance](wondrous-items.json#L998) | Uncommon | none |  |
| [Dust of Dryness](wondrous-items.json#L1010) | Uncommon | none |  |
| [Dust of Sneezing and Choking](wondrous-items.json#L1024) | Uncommon | none |  |
| [Efficient Quiver](wondrous-items.json#L1037) | Uncommon | none |  |
| [Efreeti Bottle](wondrous-items.json#L1050) | Very Rare | none |  |
| [Elemental Gem](wondrous-items.json#L1068) | Uncommon | none | 4 |
| [↳ Air Elemental Gem](wondrous-items.json#L1091) | Uncommon | none |  |
| [↳ Earth Elemental Gem](wondrous-items.json#L1103) | Uncommon | none |  |
| [↳ Fire Elemental Gem](wondrous-items.json#L1115) | Uncommon | none |  |
| [↳ Water Elemental Gem](wondrous-items.json#L1127) | Uncommon | none |  |
| [Eversmoking Bottle](wondrous-items.json#L1139) | Uncommon | none |  |
| [Eyes of Charming](wondrous-items.json#L1152) | Uncommon | required |  |
| [Eyes of Minute Seeing](wondrous-items.json#L1164) | Uncommon | none |  |
| [Eyes of the Eagle](wondrous-items.json#L1176) | Uncommon | required |  |
| [Feather Token](wondrous-items.json#L1188) | Rare | none | 6 |
| [↳ Anchor Feather Token](wondrous-items.json#L1222) | Rare | none |  |
| [↳ Bird Feather Token](wondrous-items.json#L1235) | Rare | none |  |
| [↳ Fan Feather Token](wondrous-items.json#L1248) | Rare | none |  |
| [↳ Swan Boat Feather Token](wondrous-items.json#L1261) | Rare | none |  |
| [↳ Tree Feather Token](wondrous-items.json#L1274) | Rare | none |  |
| [↳ Whip Feather Token](wondrous-items.json#L1287) | Rare | none |  |
| [Figurine of Wondrous Power](wondrous-items.json#L1301) | Varies | none | 9 |
| [↳ Bronze Griffon Figurine of Wondrous Power](wondrous-items.json#L1348) | Rare | none |  |
| [↳ Ebony Fly Figurine of Wondrous Power](wondrous-items.json#L1363) | Rare | none |  |
| [↳ Golden Lions Figurine of Wondrous Power](wondrous-items.json#L1388) | Rare | none |  |
| [↳ Ivory Goats Figurine of Wondrous Power](wondrous-items.json#L1403) | Rare | none |  |
| [↳ Marble Elephant Figurine of Wondrous Power](wondrous-items.json#L1421) | Rare | none |  |
| [↳ Obsidian Steed Figurine of Wondrous Power](wondrous-items.json#L1436) | Very Rare | none |  |
| [↳ Onyx Dog Figurine of Wondrous Power](wondrous-items.json#L1452) | Rare | none |  |
| [↳ Serpentine Owl Figurine of Wondrous Power](wondrous-items.json#L1467) | Rare | none |  |
| [↳ Silver Raven Figurine of Wondrous Power](wondrous-items.json#L1482) | Uncommon | none |  |
| [Folding Boat](wondrous-items.json#L1497) | Rare | none |  |
| [Gauntlets of Ogre Power](wondrous-items.json#L1513) | Uncommon | required |  |
| [Gem of Brightness](wondrous-items.json#L1525) | Uncommon | none |  |
| [Gem of Seeing](wondrous-items.json#L1541) | Rare | required |  |
| [Gloves of Missile Snaring](wondrous-items.json#L1554) | Uncommon | required |  |
| [Gloves of Swimming and Climbing](wondrous-items.json#L1566) | Uncommon | required |  |
| [Goggles of Night](wondrous-items.json#L1578) | Uncommon | none |  |
| [Handy Haversack](wondrous-items.json#L1590) | Rare | none |  |
| [Hat of Disguise](wondrous-items.json#L1605) | Uncommon | required |  |
| [Headband of Intellect](wondrous-items.json#L1617) | Uncommon | required |  |
| [Helm of Brilliance](wondrous-items.json#L1629) | Very Rare | required |  |
| [Helm of Comprehending Languages](wondrous-items.json#L1647) | Uncommon | none |  |
| [Helm of Telepathy](wondrous-items.json#L1659) | Uncommon | required |  |
| [Helm of Teleportation](wondrous-items.json#L1672) | Rare | required |  |
| [Horn of Blasting](wondrous-items.json#L1685) | Rare | none |  |
| [Horn of Valhalla](wondrous-items.json#L1698) | Varies | none | 4 |
| [↳ Silver Horn of Valhalla](wondrous-items.json#L1723) | Rare | none |  |
| [↳ Brass Horn of Valhalla](wondrous-items.json#L1736) | Rare | none |  |
| [↳ Bronze Horn of Valhalla](wondrous-items.json#L1749) | Very Rare | none |  |
| [↳ Iron Horn of Valhalla](wondrous-items.json#L1762) | Legendary | none |  |
| [Horseshoes of a Zephyr](wondrous-items.json#L1775) | Very Rare | none |  |
| [Horseshoes of Speed](wondrous-items.json#L1787) | Rare | none |  |
| [Instant Fortress](wondrous-items.json#L1799) | Rare | none |  |
| [Ioun Stone](wondrous-items.json#L1815) | Varies | required | 14 |
| [↳ Ioun Stone of Absorption](wondrous-items.json#L1862) | Very Rare | required |  |
| [↳ Ioun Stone of Agility](wondrous-items.json#L1878) | Very Rare | required |  |
| [↳ Ioun Stone of Awareness](wondrous-items.json#L1893) | Rare | required |  |
| [↳ Ioun Stone of Fortitude](wondrous-items.json#L1908) | Very Rare | required |  |
| [↳ Ioun Stone of Greater Absorption](wondrous-items.json#L1923) | Legendary | required |  |
| [↳ Ioun Stone of Insight](wondrous-items.json#L1939) | Very Rare | required |  |
| [↳ Ioun Stone of Intellect](wondrous-items.json#L1954) | Very Rare | required |  |
| [↳ Ioun Stone of Leadership](wondrous-items.json#L1969) | Very Rare | required |  |
| [↳ Ioun Stone of Mastery](wondrous-items.json#L1984) | Legendary | required |  |
| [↳ Ioun Stone of Protection](wondrous-items.json#L1999) | Rare | required |  |
| [↳ Ioun Stone of Regeneration](wondrous-items.json#L2014) | Legendary | required |  |
| [↳ Ioun Stone of Reserve](wondrous-items.json#L2029) | Rare | required |  |
| [↳ Ioun Stone of Strength](wondrous-items.json#L2046) | Very Rare | required |  |
| [↳ Ioun Stone of Sustenance](wondrous-items.json#L2061) | Rare | required |  |
| [Iron Bands of Binding](wondrous-items.json#L2076) | Rare | none |  |
| [Iron Flask](wondrous-items.json#L2091) | Legendary | none |  |
| [Lantern of Revealing](wondrous-items.json#L2127) | Uncommon | none |  |
| [Mantle of Spell Resistance](wondrous-items.json#L2139) | Rare | required |  |
| [Manual of Bodily Health](wondrous-items.json#L2151) | Very Rare | none |  |
| [Manual of Gainful Exercise](wondrous-items.json#L2163) | Very Rare | none |  |
| [Manual of Golems](wondrous-items.json#L2175) | Very Rare | none | 4 |
| [↳ Manual of Clay Golems](wondrous-items.json#L2200) | Very Rare | none |  |
| [↳ Manual of Flesh Golems](wondrous-items.json#L2214) | Very Rare | none |  |
| [↳ Manual of Iron Golems](wondrous-items.json#L2228) | Very Rare | none |  |
| [↳ Manual of Stone Golems](wondrous-items.json#L2242) | Very Rare | none |  |
| [Manual of Quickness of Action](wondrous-items.json#L2256) | Very Rare | none |  |
| [Marvelous Pigments](wondrous-items.json#L2268) | Very Rare | none |  |
| [Medallion of Thoughts](wondrous-items.json#L2284) | Uncommon | required |  |
| [Mirror of Life Trapping](wondrous-items.json#L2296) | Very Rare | none |  |
| [Necklace of Adaptation](wondrous-items.json#L2314) | Uncommon | required |  |
| [Necklace of Fireballs](wondrous-items.json#L2326) | Rare | none |  |
| [Necklace of Prayer Beads](wondrous-items.json#L2339) | Rare | required by a cleric, druid, or paladin |  |
| [Orb of Dragonkind](wondrous-items.json#L2361) | Artifact | required |  |
| [Pearl of Power](wondrous-items.json#L2386) | Uncommon | required by a spellcaster |  |
| [Periapt of Health](wondrous-items.json#L2399) | Uncommon | none |  |
| [Periapt of Proof against Poison](wondrous-items.json#L2411) | Rare | none |  |
| [Periapt of Wound Closure](wondrous-items.json#L2423) | Uncommon | required |  |
| [Pipes of Haunting](wondrous-items.json#L2435) | Uncommon | none |  |
| [Pipes of the Sewers](wondrous-items.json#L2447) | Uncommon | required |  |
| [Portable Hole](wondrous-items.json#L2461) | Rare | none |  |
| [Restorative Ointment](wondrous-items.json#L2477) | Uncommon | none |  |
| [Robe of Eyes](wondrous-items.json#L2490) | Rare | required |  |
| [Robe of Scintillating Colors](wondrous-items.json#L2507) | Very Rare | required |  |
| [Robe of Stars](wondrous-items.json#L2519) | Very Rare | required |  |
| [Robe of the Archmagi](wondrous-items.json#L2533) | Legendary | required by a sorcerer, warlock, or wizard |  |
| [Robe of Useful Items](wondrous-items.json#L2550) | Uncommon | none |  |
| [Rope of Climbing](wondrous-items.json#L2584) | Uncommon | none |  |
| [Rope of Entanglement](wondrous-items.json#L2598) | Rare | none |  |
| [Scarab of Protection](wondrous-items.json#L2612) | Legendary | required |  |
| [Slippers of Spider Climbing](wondrous-items.json#L2626) | Uncommon | required |  |
| [Sovereign Glue](wondrous-items.json#L2638) | Legendary | none |  |
| [Sphere of Annihilation](wondrous-items.json#L2651) | Legendary | none |  |
| [Stone of Controlling Earth Elementals](wondrous-items.json#L2672) | Rare | none |  |
| [Stone of Good Luck (Luckstone)](wondrous-items.json#L2684) | Uncommon | required |  |
| [Talisman of Pure Good](wondrous-items.json#L2696) | Legendary | required by a creature of good alignment |  |
| [Talisman of the Sphere](wondrous-items.json#L2711) | Legendary | required |  |
| [Talisman of Ultimate Evil](wondrous-items.json#L2723) | Legendary | required by a creature of evil alignment |  |
| [Tome of Clear Thought](wondrous-items.json#L2738) | Very Rare | none |  |
| [Tome of Leadership and Influence](wondrous-items.json#L2750) | Very Rare | none |  |
| [Tome of Understanding](wondrous-items.json#L2762) | Very Rare | none |  |
| [Universal Solvent](wondrous-items.json#L2774) | Legendary | none |  |
| [Well of Many Worlds](wondrous-items.json#L2786) | Legendary | none |  |
| [Wind Fan](wondrous-items.json#L2799) | Uncommon | none |  |
| [Winged Boots](wondrous-items.json#L2811) | Uncommon | required |  |
| [Wings of Flying](wondrous-items.json#L2824) | Rare | required |  |

[Back to categories](#browse-by-category)
