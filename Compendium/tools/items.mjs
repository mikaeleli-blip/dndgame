import assert from 'node:assert/strict'

const sections = {
  ammunition: 'Ammunition', armor: 'Armor', potion: 'Potions', ring: 'Rings',
  rod: 'Rods', scroll: 'Scrolls', staff: 'Staves', wand: 'Wands',
  weapon: 'Weapons', 'wondrous-items': 'Wondrous items'
}

// SRD 5.1 p. 242. The transcript omits this family.
function shields() {
  const variants = ['Uncommon', 'Rare', 'Very Rare'].map((rarity, i) => ({
    index: 'shield-' + (i + 1), name: 'Shield, +' + (i + 1),
    equipment_category: {index: 'armor'}, rarity: {name: rarity},
    variant: true, variants: [],
    desc: ['Armor (shield), ' + rarity.toLowerCase(),
      `Holding this shield adds +${i + 1} to your AC on top of the shield's normal bonus.`]
  }))
  return [{
    index: 'shield', name: 'Shield, +1, +2, or +3',
    equipment_category: {index: 'armor'}, rarity: {name: 'Varies'},
    variant: false, variants: variants.map(({index}) => ({index})),
    desc: ['Armor (shield), uncommon (+1), rare (+2), or very rare (+3)',
      "Holding the shield adds the listed bonus to AC in addition to the shield's normal bonus."]
  }, ...variants]
}

function convert(row, parent) {
  const {index, name, variants} = row
  const category = row.equipment_category.index
  const [header, ...description] = row.desc
  const rarity = ({
    'staff-of-swarming-insects': 'Rare', 'staff-of-the-python': 'Uncommon'
  })[index] ?? row.rarity.name
  const requirement = header.match(/\(requires attunement(.*?)\)/i)
  const item = {
    id: 'item.' + index, name, category, rarity,
    attunement: requirement ? 'required' : 'none',
    parentId: parent ? 'item.' + parent : null,
    variantIds: variants.map(v => 'item.' + v.index),
    description
  }
  if (requirement?.[1]) item.attunementCondition = requirement[1].trim()
  if (index === 'hammer-of-thunderbolts') {
    item.attunement = 'partial'
    item.attunementCondition = "Giant's Bane and charges require attunement while wearing both a belt of giant strength and gauntlets of ogre power."
  }
  const base = header.match(/^(?:Weapon|Armor) \((.*?)\)/)
  if (base) item.baseType = index === 'mithral-armor' ? 'medium or heavy, but not hide' : base[1]
  if (category === 'scroll') {
    description[0] = description[0].replace('casting is uninterrupted', 'casting is interrupted')
    if (parent) {
      item.spellLevel = index === 'spell-scroll-cantrip' ? 0 : Number(index.at(-3))
      item.saveDc = [13, 13, 13, 15, 15, 17, 17, 18, 18, 19][item.spellLevel]
      item.attackBonus = item.saveDc - 8
      description[2] = `Spell level ${item.spellLevel}. Save DC ${item.saveDc}. Spell attack bonus +${item.attackBonus}.`
    }
  }
  if (index === 'potion-of-healing-common') {
    item.cost = {quantity: 50, unit: 'gp'}
    item.weightLb = 0.5
  }
  return Object.assign(item, mechanics(index, item))
}

// ---------- Structured mechanics ----------
// Optional fields beside the text, for game code to read later. The description stays the authority and nothing is
// executed. Regular wording (charges, "cast one of the following spells") is parsed. The rest is listed by hand
// below, and every value is checked against the item's own text. A property that waits on something the record
// can't know (a ring power unlocked by slaying an elemental, a bonus only against ranged attacks, resistance while
// the helm still has a ruby) stays text only.

const abilityIds = {
  Strength: 'ability.str', Dexterity: 'ability.dex', Constitution: 'ability.con',
  Intelligence: 'ability.int', Wisdom: 'ability.wis', Charisma: 'ability.cha'
}
let spellIds // lower-case spell name -> spell id, filled by build()

function spellId(name) {
  const id = spellIds.get(name.toLowerCase())
  assert(id, 'Spell not in the SRD set: ' + name)
  return id
}

const first = (re, text) => text.match(re)?.[1]
const plus = (re, text) => Number(first(re, text))

// Expendable charges. Stars and beads that work the same way are entered by hand.
const chargesByHand = {
  'necklace-of-fireballs': [{maxDice: '1d6 + 3'}, 'This necklace has 1d6 + 3 beads'],
  'robe-of-stars': [{max: 6, regainDice: '1d6', regainAt: 'dusk'}, 'Six stars', 'Daily at dusk, 1d6 removed stars reappear']
}
// The figurine's 24 charges belong to one of the three ivory goats.
const noCharges = new Set(['figurine-of-wondrous-power', 'figurine-of-wondrous-power-ivory-goats'])

function chargesOf(index, text) {
  if (chargesByHand[index]) {
    const [charges, ...evidence] = chargesByHand[index]
    for (const words of evidence) assert(text.includes(words), index + ' charges')
    return charges
  }
  if (noCharges.has(index)) return undefined
  const charges = {}
  const max = first(/\b(?:has|have|starts with) (\d+) charges\b/, text) ?? first(/\b1 of its (\d+) charges\b/, text)
  const dice = first(/\bhas (\d+d\d+ [+-] \d+) charges\b/, text)
  if (max) charges.max = Number(max)
  else if (dice) charges.maxDice = dice
  else return undefined
  let m
  // \s: the helm of teleportation's transcript breaks this sentence across two paragraphs.
  if ((m = text.match(/\bregains? (\d+d\d+(?: \+ \d+)?)\s+expended charges daily at (dawn|dusk)\b/))) {
    charges.regainDice = m[1]
    charges.regainAt = m[2]
  } else if ((m = text.match(/\bregain all expended charges daily at (dawn|dusk)\b/))) {
    charges.regainAll = true
    charges.regainAt = m[1]
  }
  if ((m = text.match(/last charge, roll a d(\d+)\. On a (\d+), ([^.]*)\./))) {
    const roll = {die: Number(m[1]), on: Number(m[2])}
    if (/destroy|lost forever/.test(m[3])) charges.destroyRoll = roll
    else if (/becomes a nonmagical/.test(m[3])) charges.nonmagicalRoll = roll
  }
  return charges
}

// "cast one of the following spells (save DC 17): hold monster (5 charges) or hold person (2 charges)."
function listedSpells(index, text) {
  const spells = []
  for (const [, intro, list] of text.matchAll(/cast one of the following spells([^:\n]*): ([^.\n]+)\./g)) {
    const shared = {}
    if (/without using any charges/.test(intro)) shared.chargeCost = 0
    const dc = first(/\(save DC (\d+)\)/, intro)
    if (dc) shared.saveDc = Number(dc)
    if (/using your spell save DC/.test(intro)) shared.wielderSpellcasting = true
    const gems = /as a component/.test(intro) // helm of brilliance: the note names the gem used up
    // Split at commas outside parentheses, then at "or"/"and" after a closing parenthesis ("A (2 charges) or B").
    const parts = []
    let depth = 0, start = 0
    for (let i = 0; i <= list.length; i++) {
      if (list[i] === '(') depth++
      if (list[i] === ')') depth--
      if (i === list.length || (list[i] === ',' && !depth)) {
        parts.push(...list.slice(start, i).trim().replace(/^(?:or|and) /, '').split(/(?<=\)) (?:or|and) /))
        start = i + 1
      }
    }
    for (const part of parts) {
      const [, name, note] = part.match(/^(.+?)(?: \((.+)\))?$/)
      const spell = {name, ...shared}
      let n
      if (!note || gems) {
        // no cost written
      } else if ((n = note.match(/^(\d+) charges?$/))) {
        spell.chargeCost = Number(n[1])
      } else if ((n = note.match(/^(\d)(?:st|nd|rd|th)-level version, (\d+) charges$/))) {
        spell.castLevel = Number(n[1])
        spell.chargeCost = Number(n[2])
      } else if ((n = note.match(/^(\d+) charge per spell level, up to (\d)(?:st|nd|rd|th)$/))) {
        Object.assign(spell, {chargeCost: Number(n[1]), castLevel: 1, extraChargesRaiseLevel: true, maxCastLevel: Number(n[2])})
      } else {
        throw Error(index + ': unknown spell note ' + note)
      }
      spells.push(spell)
    }
  }
  return spells
}

// Spells cast in other wording. A spell without chargeCost, atWill or usesPerDay has its limit in the text only.
const charge = (n = 1) => ({chargeCost: n})
const scaling = (castLevel, saveDc) => ({chargeCost: 1, castLevel, extraChargesRaiseLevel: true, ...(saveDc && {saveDc})})
const spellsByHand = {
  'staff-of-charming': [['charm person', 'command', 'comprehend languages'], {...charge(), wielderSpellcasting: true}],
  'staff-of-the-woodlands': [['pass without trace'], {chargeCost: 0}],
  'wand-of-fireballs': [['fireball'], scaling(3, 15)],
  'wand-of-lightning-bolts': [['lightning bolt'], scaling(3, 15)],
  'wand-of-magic-missiles': [['magic missile'], scaling(1)],
  'wand-of-magic-detection': [['detect magic'], charge()],
  'wand-of-polymorph': [['polymorph'], {...charge(), saveDc: 15}],
  'wand-of-web': [['web'], {...charge(), saveDc: 15}],
  'ring-of-animal-influence': [['animal friendship', 'fear'], {...charge(), saveDc: 13}, ['speak with animals'], charge()],
  'ring-of-elemental-command-air': [['dominate monster'], {...charge(2), saveDc: 17}],
  'ring-of-elemental-command-earth': [['dominate monster'], {...charge(2), saveDc: 17}],
  'ring-of-elemental-command-fire': [['dominate monster'], {...charge(2), saveDc: 17}],
  'ring-of-elemental-command-water': [['dominate monster'], {...charge(2), saveDc: 17}],
  'ring-of-jumping': [['jump'], {atWill: true}],
  'ring-of-shooting-stars': [['dancing lights', 'light'], {atWill: true}, ['faerie fire'], charge()],
  'ring-of-telekinesis': [['telekinesis'], {atWill: true}],
  'ring-of-three-wishes': [['wish'], charge()],
  'luck-blade': [['wish'], {...charge(), usesPerDay: 1}],
  'trident-of-fish-command': [['dominate beast'], {...charge(), saveDc: 15}],
  'orb-of-dragonkind': [['detect magic'], {chargeCost: 0}],
  'amulet-of-the-planes': [['plane shift'], {}],
  'boots-of-levitation': [['levitate'], {atWill: true}],
  'candle-of-invocation': [['gate'], {}],
  'cape-of-the-mountebank': [['dimension door'], {usesPerDay: 1}],
  'circlet-of-blasting': [['scorching ray'], {attackBonus: 5, usesPerDay: 1}],
  'cloak-of-arachnida': [['web'], {saveDc: 13, usesPerDay: 1}],
  'cloak-of-the-bat': [['polymorph'], {usesPerDay: 1}],
  'crystal-ball': [['scrying'], {saveDc: 17}],
  'crystal-ball-of-mind-reading': [['scrying', 'detect thoughts'], {saveDc: 17}],
  'crystal-ball-of-telepathy': [['scrying'], {saveDc: 17}, ['suggestion'], {saveDc: 17, usesPerDay: 1}],
  'crystal-ball-of-true-seeing': [['scrying'], {saveDc: 17}],
  'cubic-gate': [['gate'], charge(), ['plane shift'], {...charge(), saveDc: 17}],
  'eyes-of-charming': [['charm person'], {...charge(), saveDc: 13}],
  'figurine-of-wondrous-power-silver-raven': [['animal messenger'], {atWill: true}],
  'hat-of-disguise': [['disguise self'], {atWill: true}],
  'helm-of-comprehending-languages': [['comprehend languages'], {atWill: true}],
  'helm-of-telepathy': [['detect thoughts'], {saveDc: 13}, ['suggestion'], {saveDc: 13, usesPerDay: 1}],
  'helm-of-teleportation': [['teleport'], charge()],
  'medallion-of-thoughts': [['detect thoughts'], {...charge(), saveDc: 13}],
  'necklace-of-fireballs': [['fireball'], scaling(3, 15)],
  'necklace-of-prayer-beads': [['bless'], {}, ['cure wounds'], {castLevel: 2}, ['lesser restoration', 'greater restoration',
    'branding smite', 'planar ally', 'wind walk'], {}],
  'potion-of-animal-friendship': [['animal friendship'], {saveDc: 13, atWill: true}],
  'robe-of-stars': [['magic missile'], {chargeCost: 1, castLevel: 5}],
  'wind-fan': [['gust of wind'], {saveDc: 13}]
}
const ownSpellcasting = new Set(['necklace-of-prayer-beads']) // "using your spell save DC if a save is necessary"

function spellsOf(index, text) {
  const found = listedSpells(index, text)
  const hand = spellsByHand[index] ?? []
  for (let i = 0; i < hand.length; i += 2) {
    for (const name of hand[i]) found.push({name, ...hand[i + 1]})
  }
  if (!found.length) return undefined
  const order = ['chargeCost', 'castLevel', 'maxCastLevel', 'extraChargesRaiseLevel', 'saveDc', 'attackBonus',
    'wielderSpellcasting', 'atWill', 'usesPerDay']
  const lower = text.toLowerCase()
  return found.map(spell => {
    assert(lower.includes(spell.name.toLowerCase()), index + ' does not name ' + spell.name)
    if (spell.saveDc) assert(new RegExp(`save DC (?:of )?${spell.saveDc}\\b`).test(text), index + ' DC')
    if (spell.attackBonus) assert(text.includes('+' + spell.attackBonus), index + ' attack bonus')
    if (ownSpellcasting.has(index)) spell.wielderSpellcasting = true
    const out = {spellId: spellId(spell.name)}
    for (const key of order) if (key in spell) out[key] = spell[key]
    return out
  })
}

// Spells whose effect the item reproduces without casting them ("gain the effect of the haste spell").
const spellEffects = {
  'plate-armor-of-etherealness': ['etherealness'], 'oil-of-etherealness': ['etherealness'],
  'oil-of-slipperiness': ['freedom of movement', 'grease'], 'potion-of-clairvoyance': ['clairvoyance'],
  'potion-of-diminution': ['enlarge/reduce'], 'potion-of-growth': ['enlarge/reduce'],
  'potion-of-gaseous-form': ['gaseous form'], 'potion-of-heroism': ['bless'],
  'potion-of-mind-reading': ['detect thoughts'], 'potion-of-speed': ['haste'], 'wand-of-fear': ['command'],
  'bowl-of-commanding-water-elementals': ['conjure elemental'], 'brazier-of-commanding-fire-elementals': ['conjure elemental'],
  'censer-of-controlling-air-elementals': ['conjure elemental'], 'stone-of-controlling-earth-elementals': ['conjure elemental'],
  'elemental-gem': ['conjure elemental']
}

// Flat bonuses while the item is worn, held or (for attack and damage) used as the weapon or ammunition.
const weapon = n => ({attack: n, damage: n})
const bonusesByHand = {
  'demon-armor': {armorClass: 1}, 'dwarven-plate': {armorClass: 2}, 'elven-chain': {armorClass: 1},
  'glamoured-studded-leather-armor': {armorClass: 1},
  'ring-of-protection': {armorClass: 1, savingThrows: 1}, 'cloak-of-protection': {armorClass: 1, savingThrows: 1},
  'ioun-stone-of-protection': {armorClass: 1}, 'ioun-stone-of-mastery': {proficiencyBonus: 1},
  'robe-of-stars': {savingThrows: 1}, 'stone-of-good-luck-luckstone': {savingThrows: 1, abilityChecks: 1},
  'robe-of-the-archmagi': {spellAttack: 2, spellSaveDc: 2},
  'staff-of-power': {...weapon(2), armorClass: 2, savingThrows: 2, spellAttack: 2},
  'staff-of-the-magi': {...weapon(2), spellAttack: 2}, 'staff-of-the-woodlands': {...weapon(2), spellAttack: 2},
  'staff-of-striking': weapon(3), 'staff-of-thunder-and-lightning': weapon(2), 'rod-of-lordly-might': weapon(3),
  'berserker-axe': weapon(1), 'dagger-of-venom': weapon(1), defender: weapon(3), 'dragon-slayer': weapon(1),
  'dwarven-thrower': weapon(3), 'giant-slayer': weapon(1), 'hammer-of-thunderbolts': weapon(1), 'holy-avenger': weapon(3),
  'luck-blade': {...weapon(1), savingThrows: 1}, 'mace-of-smiting': weapon(1), 'nine-lives-stealer': weapon(2),
  'scimitar-of-speed': weapon(2), 'sun-blade': weapon(2), 'vorpal-sword': weapon(3)
}

function bonusesOf(index, parent, text) {
  let bonuses = bonusesByHand[index]
  if (['item.weapon', 'item.ammunition'].includes(parent)) bonuses = weapon(plus(/\+(\d) bonus to attack and damage rolls/, text))
  if (parent === 'item.armor' || index.startsWith('dragon-scale-mail')) bonuses = {armorClass: plus(/\+(\d) bonus to AC/, text)}
  if (parent === 'item.shield') bonuses = {armorClass: plus(/adds \+(\d) to your AC/, text)}
  if (parent === 'item.wand-of-the-war-mage') bonuses = {spellAttack: plus(/\+(\d) bonus to spell attack rolls/, text)}
  for (const value of Object.values(bonuses ?? {})) {
    assert(value > 0 && new RegExp(`\\+${value}\\b|increases? by ${value}\\b`).test(text), index + ' bonus')
  }
  return bonuses
}

function abilityScoresOf(index, text) {
  let m
  if (/^ioun-stone$|giant-strength$/.test(index)) return undefined // parents: each variant has its own score
  if ((m = text.match(/^Your (\w+) score is (\d+) while you wear/))) return [{abilityId: abilityIds[m[1]], setTo: Number(m[2])}]
  if ((m = text.match(/your (Strength) score changes to (?:a )?(\d+)\b/))) return [{abilityId: abilityIds[m[1]], setTo: Number(m[2])}]
  if ((m = text.match(/Your (\w+) score increases by (\d+), to a maximum of (\d+)/))) {
    return [{abilityId: abilityIds[m[1]], increase: Number(m[2]), maximum: Number(m[3])}]
  }
  if ((m = text.match(/your (\w+) score increases by (\d+), as does your maximum for that score/))) {
    return [{abilityId: abilityIds[m[1]], increase: Number(m[2]), maximumIncrease: Number(m[2])}]
  }
}

// Resistance the item grants outright. Family variants name their type in the same sentence.
const resistanceByHand = {
  'ring-of-warmth': 'cold', 'staff-of-fire': 'fire', 'staff-of-frost': 'cold', 'frost-brand': 'fire',
  'boots-of-the-winterlands': 'cold', 'brooch-of-shielding': 'force', 'cloak-of-arachnida': 'poison',
  'ring-of-elemental-command-fire': 'fire',
  // Only non-dwarves gain it, but dwarves already resist poison damage.
  'belt-of-dwarvenkind': 'poison'
}
const resistanceFamilies = ['item.ring-of-resistance', 'item.potion-of-resistance', 'item.dragon-scale-mail']

function resistancesOf(index, parent, text) {
  const type = resistanceByHand[index] ?? (resistanceFamilies.includes(parent) ? first(/resistance to (\w+) damage/, text) : null)
  if (!type) return undefined
  assert(new RegExp('resistance (?:to|against) ' + type + ' damage', 'i').test(text), index + ' resistance')
  return ['damage.' + type]
}

const speedsByHand = {
  'winged-boots': [{mode: 'fly', equalsWalking: true}], 'wings-of-flying': [{mode: 'fly', speedFt: 60}],
  'potion-of-flying': [{mode: 'fly', equalsWalking: true, hover: true}], 'potion-of-climbing': [{mode: 'climb', equalsWalking: true}],
  'ring-of-swimming': [{mode: 'swim', speedFt: 40}], 'cloak-of-the-manta-ray': [{mode: 'swim', speedFt: 60}],
  'cloak-of-arachnida': [{mode: 'climb', equalsWalking: true}], 'slippers-of-spider-climbing': [{mode: 'climb', equalsWalking: true}]
}
const modeWords = {fly: 'flying', climb: 'climbing', swim: 'swimming'}
const sensesByHand = {
  'goggles-of-night': [{sense: 'darkvision', rangeFt: 60}], 'robe-of-eyes': [{sense: 'darkvision', rangeFt: 120}]
}

const consumableItems = new Set([
  'bead-of-force', 'dust-of-disappearance', 'dust-of-dryness', 'dust-of-sneezing-and-choking', 'feather-token',
  'elemental-gem', 'necklace-of-fireballs', 'restorative-ointment', 'sovereign-glue', 'universal-solvent',
  'marvelous-pigments', 'candle-of-invocation', 'manual-of-golems', 'bag-of-beans'
])

function mechanics(index, item) {
  const text = item.description.join('\n')
  const family = item.parentId?.slice(5)
  const out = {}
  const charges = chargesOf(index, text)
  if (charges) out.charges = charges
  const spells = spellsOf(index, text)
  if (spells) out.spells = spells
  const effects = spellEffects[index] ?? spellEffects[family]
  if (effects) {
    for (const name of effects) assert(text.includes(name + ' spell'), index + ' ' + name)
    out.spellEffectIds = effects.map(spellId)
  }
  const bonuses = bonusesOf(index, item.parentId, text)
  if (bonuses) out.bonuses = bonuses
  const scores = abilityScoresOf(index, text)
  if (scores) {
    assert(scores.every(s => s.abilityId), index)
    out.abilityScores = scores
  }
  const resist = resistancesOf(index, item.parentId, text)
  if (resist) out.damageResistances = resist
  if (index === 'periapt-of-proof-against-poison') {
    assert(text.includes('immune to the poisoned condition and have immunity to poison damage'))
    out.damageImmunities = ['damage.poison']
    out.conditionImmunities = ['condition.poisoned']
  }
  const speeds = speedsByHand[index]
  if (speeds) {
    for (const s of speeds) {
      assert(text.includes(modeWords[s.mode] + ' speed') && (!s.speedFt || text.includes(s.speedFt + ' feet')), index)
    }
    out.speeds = speeds
  }
  const senses = sensesByHand[index]
  if (senses) {
    for (const s of senses) assert(text.includes(`${s.sense} out to a range of ${s.rangeFt} feet`), index)
    out.senses = senses
  }
  const healing = first(/\bregains? (\d+d\d+ \+ \d+) hit points/, text)
  if (healing && (family === 'potion-of-healing' || index === 'restorative-ointment')) out.healingDice = healing
  if (['potion', 'scroll', 'ammunition'].includes(item.category) || consumableItems.has(index) || consumableItems.has(family)) {
    out.consumable = true
  }
  if (/\*\*\*Curse\.\*\*\*/.test(text)) out.cursed = true
  return out
}

function table(file, rows) {
  const lines = [
    '| Item | Rarity | Attunement | Variants |',
    '| --- | --- | --- | ---: |'
  ]
  let line = 2
  for (const item of rows) {
    const condition = item.attunementCondition ? ' ' + item.attunementCondition : ''
    const label = item.parentId ? '↳ ' + item.name : item.name
    lines.push(`| [${label}](${file}#L${line}) | ${item.rarity} | ${item.attunement}${condition} | ${item.variantIds.length || ''} |`)
    line += JSON.stringify(item, null, 2).split('\n').length
  }
  return lines.join('\n')
}

export function build({read, write, doc, load}) {
  spellIds = new Map(Array.from({length: 10}, (_, n) => load(`spells/level-${n}.json`)).flat()
    .map(spell => [spell.name.toLowerCase(), spell.id]))
  const source = [...read('Magic-Items'), ...shields()]
  const parents = new Map()
  for (const row of source) {
    for (const variant of row.variants) {
      assert(!parents.has(variant.index), 'Duplicate variant ' + variant.index)
      parents.set(variant.index, row.index)
    }
  }
  const entries = new Map()
  for (const row of source) {
    assert.equal(row.variant, parents.has(row.index), row.index)
    const item = convert(row, parents.get(row.index))
    assert(!entries.has(item.id) && item.name && item.description.length && sections[item.category], item.id)
    entries.set(item.id, item)
  }
  const roots = [...entries.values()].filter(i => !i.parentId)
  const index = [
    '# Magic items',
    `${roots.length} main entries and ${parents.size} named variants. Follow an item link to its JSON record. The arrow marks a variant of the preceding main entry.`,
    '[Sources and license](../SOURCES.md) · [Mundane equipment](../equipment/)',
    '## Design notes',
    [
      '- Use the stable `id` for inventories. Names can repeat, as with the Potion of Healing family and its common form.',
      '- `variantIds` lists the choices. Each variant links back through `parentId`. Consult the parent for shared rules. The standard Crystal Ball also works as a standalone item.',
      '- `baseType` describes compatible equipment. `attunement` is none, required or partial. Check `attunementCondition` for restrictions and the description for exceptions.',
      '- Keep current charges, bearer, chosen spell and other instance details separate from these definitions. Scrolls record level, save DC and attack bonus. No effects are executed.',
      '- Optional mechanics sit beside the text: `charges`, `spells`, `spellEffectIds`, `bonuses`, `abilityScores`, `damageResistances`, `damageImmunities`, `conditionImmunities`, `speeds`, `senses`, `healingDice`, `consumable` and `cursed`. They record only what an item grants without a condition. The description stays the authority.',
      '- Descriptions retain source paragraphs and table rows. Prices and weights are absent where unspecified.'
    ].join('\n'),
    'The SRD 5.1 corrections cover the common healing potion price and weight, Mithral Armor eligibility (p. 231), enhanced shields and the interruption and sixth-level statistics for scrolls (p. 242), and the rarities of the Staff of Swarming Insects and Staff of the Python (pp. 244–245).',
    '## Browse by category',
    '| Category | Main entries | Variants | Data |\n| --- | ---: | ---: | --- |'
  ]
  const tables = []
  let total = 0
  for (const [category, title] of Object.entries(sections)) {
    const slug = title.toLowerCase().replaceAll(' ', '-')
    const file = slug + '.json'
    const main = roots.filter(i => i.category === category).sort((a, b) => a.name.localeCompare(b.name, 'en'))
    const rows = main.flatMap(i => [i, ...i.variantIds.map(id => {
      const child = entries.get(id)
      assert(child?.parentId === i.id && child.category === category && !child.variantIds.length, id)
      return child
    })])
    total += rows.length
    write('items/' + file, rows)
    index[index.length - 1] += `\n| [${title}](#${slug}) | ${main.length} | ${rows.length - main.length} | [JSON](${file}) |`
    tables.push('## ' + title, table(file, rows), '[Back to categories](#browse-by-category)')
  }
  assert.equal(total, source.length)
  doc('items/README.md', [...index, ...tables].join('\n\n'))
}
