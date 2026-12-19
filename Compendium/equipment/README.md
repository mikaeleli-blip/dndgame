# Equipment

[Compendium](../README.md) · [Sources and license](../SOURCES.md) · [Weapon properties](properties.json)

[Weapons](#weapons) · [Armor and shields](#armor-and-shields) · [Ammunition](#ammunition) · [Starting packs](#starting-packs) · [Adventuring supplies](#adventuring-supplies) · [Spellcasting foci](#spellcasting-foci) · [Kits](#kits) · [Tools and instruments](#tools-and-instruments) · [Mounts](#mounts) · [Barding](#barding) · [Tack and land transport](#tack-and-land-transport) · [Waterborne vehicles](#waterborne-vehicles)

## Reading the tables

- Prices and weights cover a whole lot. A pack price covers its listed contents. Count the contents once when calculating weight. The waterskin weight assumes it is full.
- A dash means the value is unavailable or inapplicable. Pack-only components have a null price. A weight of zero represents a dash in the source table.
- A weapon’s second damage value applies to a versatile two-handed melee attack. Range gives normal and long distances for shots or throws. Reach adds 5 ft to base melee reach. Monk marks class eligibility. See the lance and net records for special rules.
- A shield adds its bonus to AC. A Strength minimum governs the heavy armor speed penalty. Barding uses the linked armor at four times its price and twice its weight.
- The common [Potion of Healing](../items/potions.json) appears under magic items as `item.potion-of-healing-common`. Its adventuring gear price is 50 gp and its weight is 0.5 lb.

## Design notes

Use the gear ID for an inventory reference. Track quantity, remaining uses, owner and equipped state on the individual inventory entry. For example, buying arrows gives 20 shots for 1 gp. A longbow points to the arrow record through `ammunitionId`. A weapon with the thrown property uses the weapon itself.

The conversion restores the listed lots for iron spikes and caltrops, the exotic saddle and rowboat weights, and the ring mail barding price. It also includes container capacities and armor change times from the SRD tables.

## Weapons

[View 37 records](weapons.json)

| Item | Cost | lb | Training | Attack | Damage | Range (ft) | Properties |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Club | 1 sp | 2 | Simple | Melee | 1d4 bludgeoning | — | Light, Monk |
| Dagger | 2 gp | 1 | Simple | Melee | 1d4 piercing | 20/60 | Finesse, Light, Thrown, Monk |
| Greatclub | 2 sp | 10 | Simple | Melee | 1d8 bludgeoning | — | Two-Handed |
| Handaxe | 5 gp | 2 | Simple | Melee | 1d6 slashing | 20/60 | Light, Thrown, Monk |
| Javelin | 5 sp | 2 | Simple | Melee | 1d6 piercing | 30/120 | Thrown, Monk |
| Light hammer | 2 gp | 2 | Simple | Melee | 1d4 bludgeoning | 20/60 | Light, Thrown, Monk |
| Mace | 5 gp | 4 | Simple | Melee | 1d6 bludgeoning | — | Monk |
| Quarterstaff | 2 sp | 4 | Simple | Melee | 1d6/1d8 bludgeoning | — | Versatile, Monk |
| Sickle | 1 gp | 2 | Simple | Melee | 1d4 slashing | — | Light, Monk |
| Spear | 1 gp | 3 | Simple | Melee | 1d6/1d8 piercing | 20/60 | Thrown, Versatile, Monk |
| Crossbow, light | 25 gp | 5 | Simple | Ranged | 1d8 piercing | 80/320 | Ammunition, Loading, Two-Handed |
| Dart | 5 cp | 0.25 | Simple | Ranged | 1d4 piercing | 20/60 | Finesse, Thrown |
| Shortbow | 25 gp | 2 | Simple | Ranged | 1d6 piercing | 80/320 | Ammunition, Two-Handed |
| Sling | 1 sp | 0 | Simple | Ranged | 1d4 bludgeoning | 30/120 | Ammunition |
| Battleaxe | 10 gp | 4 | Martial | Melee | 1d8/1d10 slashing | — | Versatile |
| Flail | 10 gp | 2 | Martial | Melee | 1d8 bludgeoning | — | — |
| Glaive | 20 gp | 6 | Martial | Melee | 1d10 slashing | — | Heavy, Reach, Two-Handed |
| Greataxe | 30 gp | 7 | Martial | Melee | 1d12 slashing | — | Heavy, Two-Handed |
| Greatsword | 50 gp | 6 | Martial | Melee | 2d6 slashing | — | Heavy, Two-Handed |
| Halberd | 20 gp | 6 | Martial | Melee | 1d10 slashing | — | Heavy, Reach, Two-Handed |
| Lance | 10 gp | 6 | Martial | Melee | 1d12 piercing | — | Reach, Special |
| Longsword | 15 gp | 3 | Martial | Melee | 1d8/1d10 slashing | — | Versatile |
| Maul | 10 gp | 10 | Martial | Melee | 2d6 bludgeoning | — | Heavy, Two-Handed |
| Morningstar | 15 gp | 4 | Martial | Melee | 1d8 piercing | — | — |
| Pike | 5 gp | 18 | Martial | Melee | 1d10 piercing | — | Heavy, Reach, Two-Handed |
| Rapier | 25 gp | 2 | Martial | Melee | 1d8 piercing | — | Finesse |
| Scimitar | 25 gp | 3 | Martial | Melee | 1d6 slashing | — | Finesse, Light |
| Shortsword | 10 gp | 2 | Martial | Melee | 1d6 piercing | — | Finesse, Light, Monk |
| Trident | 5 gp | 4 | Martial | Melee | 1d6/1d8 piercing | 20/60 | Thrown, Versatile |
| War pick | 5 gp | 2 | Martial | Melee | 1d8 piercing | — | — |
| Warhammer | 15 gp | 2 | Martial | Melee | 1d8/1d10 bludgeoning | — | Versatile |
| Whip | 2 gp | 3 | Martial | Melee | 1d4 slashing | — | Finesse, Reach |
| Blowgun | 10 gp | 1 | Martial | Ranged | 1 piercing | 25/100 | Ammunition, Loading |
| Crossbow, hand | 75 gp | 3 | Martial | Ranged | 1d6 piercing | 30/120 | Ammunition, Light, Loading |
| Crossbow, heavy | 50 gp | 18 | Martial | Ranged | 1d10 piercing | 100/400 | Ammunition, Heavy, Loading, Two-Handed |
| Longbow | 50 gp | 2 | Martial | Ranged | 1d8 piercing | 150/600 | Ammunition, Heavy, Two-Handed |
| Net | 1 gp | 3 | Martial | Ranged | Special | 5/15 | Thrown, Special |

## Armor and shields

[View 13 records](armor.json)

| Item | Cost | lb | Type | AC | Str | Stealth | Don / doff |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Padded Armor | 5 gp | 8 | Light | 11 + Dex | — | Disadvantage | 1 minute / 1 minute |
| Leather Armor | 10 gp | 10 | Light | 11 + Dex | — | — | 1 minute / 1 minute |
| Studded Leather Armor | 45 gp | 13 | Light | 12 + Dex | — | — | 1 minute / 1 minute |
| Hide Armor | 10 gp | 12 | Medium | 12 + Dex (max +2) | — | — | 5 minutes / 1 minute |
| Chain Shirt | 50 gp | 20 | Medium | 13 + Dex (max +2) | — | — | 5 minutes / 1 minute |
| Scale Mail | 50 gp | 45 | Medium | 14 + Dex (max +2) | — | Disadvantage | 5 minutes / 1 minute |
| Breastplate | 400 gp | 20 | Medium | 14 + Dex (max +2) | — | — | 5 minutes / 1 minute |
| Half Plate Armor | 750 gp | 40 | Medium | 15 + Dex (max +2) | — | Disadvantage | 5 minutes / 1 minute |
| Ring Mail | 30 gp | 40 | Heavy | 14 | — | Disadvantage | 10 minutes / 5 minutes |
| Chain Mail | 75 gp | 55 | Heavy | 16 | 13 | Disadvantage | 10 minutes / 5 minutes |
| Splint Armor | 200 gp | 60 | Heavy | 17 | 15 | Disadvantage | 10 minutes / 5 minutes |
| Plate Armor | 1500 gp | 65 | Heavy | 18 | 15 | Disadvantage | 10 minutes / 5 minutes |
| Shield | 10 gp | 6 | Shield | +2 | — | — | 1 action / 1 action |

## Ammunition

[View 4 records](ammunition.json)

| Item | Cost | lb | Per lot | Used by |
| --- | --- | --- | --- | --- |
| Arrow | 1 gp | 1 | 20 | Shortbow · Longbow |
| Blowgun needle | 1 gp | 1 | 50 | Blowgun |
| Crossbow bolt | 1 gp | 1.5 | 20 | Crossbow, light · Crossbow, hand · Crossbow, heavy |
| Sling bullet | 4 cp | 1.5 | 20 | Sling |

## Starting packs

[View 7 records](packs.json)

| Item | Cost | lb | Contents |
| --- | --- | --- | --- |
| Burglar's Pack | 16 gp | — | Backpack · Ball bearings (bag of 1,000) · String (10 feet) · Bell · 5 × Candle · Crowbar · Hammer · 10 × Piton · Lantern, hooded · 2 × Oil (flask) · 5 × Rations (1 day) · Tinderbox · Waterskin · Rope, hempen (50 feet) |
| Diplomat's Pack | 39 gp | — | Chest · 2 × Case, map or scroll · Clothes, fine · Ink (1 ounce bottle) · Ink pen · Lamp · 2 × Oil (flask) · 5 × Paper (one sheet) · Perfume (vial) · Sealing wax · Soap |
| Dungeoneer's Pack | 12 gp | — | Backpack · Crowbar · Hammer · 10 × Piton · 10 × Torch · Tinderbox · 10 × Rations (1 day) · Waterskin · Rope, hempen (50 feet) |
| Entertainer's Pack | 40 gp | — | Backpack · Bedroll · 2 × Clothes, costume · 5 × Candle · 5 × Rations (1 day) · Waterskin · Disguise Kit |
| Explorer's Pack | 10 gp | — | Backpack · Bedroll · Mess Kit · Tinderbox · 10 × Torch · 10 × Rations (1 day) · Waterskin · Rope, hempen (50 feet) |
| Priest's Pack | 19 gp | — | Backpack · Blanket · 10 × Candle · Tinderbox · 2 × Rations (1 day) · Waterskin · Alms box · 2 × Block of incense · Censer · Vestments |
| Scholar's Pack | 40 gp | — | Backpack · Book · Ink (1 ounce bottle) · Ink pen · 10 × Parchment (one sheet) · Little bag of sand · Small knife |

## Adventuring supplies

[View 86 records](supplies.json)

| Item | Cost | lb | Lot or capacity |
| --- | --- | --- | --- |
| Abacus | 2 gp | 2 | — |
| Acid (vial) | 25 gp | 1 | — |
| Alchemist's fire (flask) | 50 gp | 1 | — |
| Alms box | — | 0 | — |
| Block of incense | — | 0 | — |
| Censer | — | 0 | — |
| Antitoxin (vial) | 50 gp | 0 | — |
| Backpack | 2 gp | 5 | 1 cu ft / 30 lb, plus external straps |
| Ball bearings (bag of 1,000) | 1 gp | 2 | — |
| Barrel | 2 gp | 70 | 40 gal or 4 cu ft |
| Basket | 4 sp | 2 | 2 cu ft / 40 lb |
| Bedroll | 1 gp | 7 | — |
| Bell | 1 gp | 0 | — |
| Blanket | 5 sp | 3 | — |
| Block and tackle | 1 gp | 5 | — |
| Book | 25 gp | 5 | — |
| Bottle, glass | 2 gp | 2 | 1.5 pints |
| Bucket | 5 cp | 2 | 3 gal or 0.5 cu ft |
| Caltrops | 1 gp | 2 | 20 |
| Candle | 1 cp | 0 | — |
| Case, crossbow bolt | 1 gp | 1 | 20 crossbow bolts |
| Case, map or scroll | 1 gp | 1 | 10 paper or 5 parchment sheets |
| Chain (10 feet) | 5 gp | 10 | — |
| Chalk (1 piece) | 1 cp | 0 | — |
| Chest | 5 gp | 25 | 12 cu ft / 300 lb |
| Clothes, common | 5 sp | 3 | — |
| Clothes, costume | 5 gp | 4 | — |
| Clothes, fine | 15 gp | 6 | — |
| Clothes, traveler's | 2 gp | 4 | — |
| Component pouch | 25 gp | 2 | — |
| Crowbar | 2 gp | 5 | — |
| Fishing tackle | 1 gp | 4 | — |
| Flask or tankard | 2 cp | 1 | 1 pint |
| Grappling hook | 2 gp | 4 | — |
| Hammer | 1 gp | 3 | — |
| Hammer, sledge | 2 gp | 10 | — |
| Holy water (flask) | 25 gp | 1 | — |
| Hourglass | 25 gp | 1 | — |
| Hunting trap | 5 gp | 25 | — |
| Ink (1 ounce bottle) | 10 gp | 0 | — |
| Ink pen | 2 cp | 0 | — |
| Jug or pitcher | 2 cp | 4 | 1 gal |
| Ladder (10-foot) | 1 sp | 25 | — |
| Lamp | 5 sp | 1 | — |
| Lantern, bullseye | 10 gp | 2 | — |
| Lantern, hooded | 5 gp | 2 | — |
| Little bag of sand | — | 0 | — |
| Lock | 10 gp | 1 | — |
| Magnifying glass | 100 gp | 0 | — |
| Manacles | 2 gp | 6 | — |
| Mirror, steel | 5 gp | 0.5 | — |
| Oil (flask) | 1 sp | 1 | — |
| Paper (one sheet) | 2 sp | 0 | — |
| Parchment (one sheet) | 1 sp | 0 | — |
| Perfume (vial) | 5 gp | 0 | — |
| Pick, miner's | 2 gp | 10 | — |
| Piton | 5 cp | 0.25 | — |
| Poison, basic (vial) | 100 gp | 0 | — |
| Pole (10-foot) | 5 cp | 7 | — |
| Pot, iron | 2 gp | 10 | 1 gal |
| Pouch | 5 sp | 1 | 0.2 cu ft / 6 lb |
| Quiver | 1 gp | 1 | 20 arrows |
| Ram, portable | 4 gp | 35 | — |
| Rations (1 day) | 5 sp | 2 | — |
| Robes | 1 gp | 4 | — |
| Rope, hempen (50 feet) | 1 gp | 10 | — |
| Rope, silk (50 feet) | 10 gp | 5 | — |
| Sack | 1 cp | 0.5 | 1 cu ft / 30 lb |
| Scale, merchant's | 5 gp | 3 | — |
| Sealing wax | 5 sp | 0 | — |
| Shovel | 2 gp | 5 | — |
| Signal whistle | 5 cp | 0 | — |
| Signet ring | 5 gp | 0 | — |
| Small knife | — | 0 | — |
| Soap | 2 cp | 0 | — |
| Spellbook | 50 gp | 3 | — |
| Spike, iron | 1 gp | 5 | 10 |
| Spyglass | 1000 gp | 1 | — |
| String (10 feet) | — | 0 | — |
| Tent, two-person | 2 gp | 20 | — |
| Tinderbox | 5 sp | 1 | — |
| Torch | 1 cp | 1 | — |
| Vestments | — | 0 | — |
| Vial | 1 gp | 0 | 4 fl oz |
| Waterskin | 2 sp | 5 | 4 pints |
| Whetstone | 1 cp | 1 | — |

## Spellcasting foci

[View 12 records](foci.json)

| Item | Cost | lb | Family |
| --- | --- | --- | --- |
| Amulet | 5 gp | 1 | Holy Symbols |
| Crystal | 10 gp | 1 | Arcane Foci |
| Orb | 20 gp | 3 | Arcane Foci |
| Rod | 10 gp | 2 | Arcane Foci |
| Staff | 5 gp | 4 | Arcane Foci |
| Wand | 10 gp | 1 | Arcane Foci |
| Sprig of mistletoe | 1 gp | 0 | Druidic Foci |
| Totem | 1 gp | 0 | Druidic Foci |
| Wooden staff | 5 gp | 4 | Druidic Foci |
| Yew wand | 10 gp | 1 | Druidic Foci |
| Emblem | 5 gp | 0 | Holy Symbols |
| Reliquary | 5 gp | 2 | Holy Symbols |

## Kits

[View 7 records](kits.json)

| Item | Cost | lb |
| --- | --- | --- |
| Climber's Kit | 25 gp | 12 |
| Disguise Kit | 25 gp | 3 |
| Forgery Kit | 15 gp | 5 |
| Herbalism Kit | 5 gp | 3 |
| Healer's Kit | 5 gp | 3 |
| Mess Kit | 2 sp | 1 |
| Poisoner's Kit | 50 gp | 2 |

## Tools and instruments

[View 31 records](tools.json)

| Item | Cost | lb | Family |
| --- | --- | --- | --- |
| Alchemist's Supplies | 50 gp | 8 | Artisan's Tools |
| Brewer's Supplies | 20 gp | 9 | Artisan's Tools |
| Calligrapher's Supplies | 10 gp | 5 | Artisan's Tools |
| Carpenter's Tools | 8 gp | 6 | Artisan's Tools |
| Cartographer's Tools | 15 gp | 6 | Artisan's Tools |
| Cobbler's Tools | 5 gp | 5 | Artisan's Tools |
| Cook's utensils | 1 gp | 8 | Artisan's Tools |
| Glassblower's Tools | 30 gp | 5 | Artisan's Tools |
| Jeweler's Tools | 25 gp | 2 | Artisan's Tools |
| Leatherworker's Tools | 5 gp | 5 | Artisan's Tools |
| Mason's Tools | 10 gp | 8 | Artisan's Tools |
| Painter's Supplies | 10 gp | 5 | Artisan's Tools |
| Potter's Tools | 10 gp | 3 | Artisan's Tools |
| Smith's Tools | 20 gp | 8 | Artisan's Tools |
| Tinker's Tools | 50 gp | 10 | Artisan's Tools |
| Weaver's Tools | 1 gp | 5 | Artisan's Tools |
| Woodcarver's Tools | 1 gp | 5 | Artisan's Tools |
| Dice Set | 1 sp | 0 | Gaming Sets |
| Playing Card Set | 5 sp | 0 | Gaming Sets |
| Bagpipes | 30 gp | 6 | Musical Instrument |
| Drum | 6 gp | 3 | Musical Instrument |
| Dulcimer | 25 gp | 10 | Musical Instrument |
| Flute | 2 gp | 1 | Musical Instrument |
| Lute | 35 gp | 2 | Musical Instrument |
| Lyre | 30 gp | 2 | Musical Instrument |
| Horn | 3 gp | 2 | Musical Instrument |
| Pan flute | 12 gp | 2 | Musical Instrument |
| Shawm | 2 gp | 1 | Musical Instrument |
| Viol | 30 gp | 1 | Musical Instrument |
| Navigator's Tools | 25 gp | 2 | Other Tools |
| Thieves' Tools | 25 gp | 1 | Other Tools |

## Mounts

[View 9 records](mounts.json)

| Item | Cost | lb | Speed (ft per round) | Capacity (lb) |
| --- | --- | --- | --- | --- |
| Camel | 50 gp | — | 50 | 480 |
| Donkey | 8 gp | — | 40 | 420 |
| Mule | 8 gp | — | 40 | 420 |
| Elephant | 200 gp | — | 40 | 1320 |
| Horse, draft | 50 gp | — | 40 | 540 |
| Horse, riding | 75 gp | — | 60 | 480 |
| Mastiff | 25 gp | — | 40 | 195 |
| Pony | 30 gp | — | 40 | 225 |
| Warhorse | 400 gp | — | 60 | 540 |

## Barding

[View 12 records](barding.json)

| Item | Cost | lb | Armor equivalent |
| --- | --- | --- | --- |
| Barding: Padded | 20 gp | 16 | Padded Armor |
| Barding: Leather | 40 gp | 20 | Leather Armor |
| Barding: Studded Leather | 180 gp | 26 | Studded Leather Armor |
| Barding: Hide | 40 gp | 24 | Hide Armor |
| Barding: Chain shirt | 200 gp | 40 | Chain Shirt |
| Barding: Scale mail | 200 gp | 90 | Scale Mail |
| Barding: Breastplate | 1600 gp | 40 | Breastplate |
| Barding: Half plate | 3000 gp | 80 | Half Plate Armor |
| Barding: Ring mail | 120 gp | 80 | Ring Mail |
| Barding: Chain mail | 300 gp | 110 | Chain Mail |
| Barding: Splint | 800 gp | 120 | Splint Armor |
| Barding: Plate | 6000 gp | 130 | Plate Armor |

## Tack and land transport

[View 13 records](transport.json)

| Item | Cost | lb |
| --- | --- | --- |
| Bit and bridle | 2 gp | 1 |
| Carriage | 100 gp | 600 |
| Cart | 15 gp | 200 |
| Chariot | 250 gp | 100 |
| Animal Feed (1 day) | 5 cp | 10 |
| Saddle, Exotic | 60 gp | 40 |
| Saddle, Military | 20 gp | 30 |
| Saddle, Pack | 5 gp | 15 |
| Saddle, Riding | 10 gp | 25 |
| Saddlebags | 4 gp | 8 |
| Sled | 20 gp | 300 |
| Stabling (1 day) | 5 sp | 0 |
| Wagon | 35 gp | 400 |

## Waterborne vehicles

[View 6 records](ships.json)

| Item | Cost | lb | Speed (mph) |
| --- | --- | --- | --- |
| Galley | 30000 gp | — | 4 |
| Keelboat | 3000 gp | — | 1 |
| Longship | 10000 gp | — | 3 |
| Rowboat | 50 gp | 100 | 1.5 |
| Sailing ship | 10000 gp | — | 2 |
| Warship | 25000 gp | — | 2.5 |
