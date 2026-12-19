import assert from 'node:assert/strict'

// Extra fields from the SRD 5.1 equipment tables, pp. 63–72.
const armorTimes = {
  Light: ['1 minute', '1 minute'], Medium: ['5 minutes', '1 minute'],
  Heavy: ['10 minutes', '5 minutes'], Shield: ['1 action', '1 action']
}
const ammunition = {
  shortbow: 'arrow', longbow: 'arrow', sling: 'sling-bullet', blowgun: 'blowgun-needle',
  'crossbow-hand': 'crossbow-bolt', 'crossbow-light': 'crossbow-bolt', 'crossbow-heavy': 'crossbow-bolt'
}
const storage = {
  backpack: '1 cu ft / 30 lb, plus external straps', barrel: '40 gal or 4 cu ft',
  basket: '2 cu ft / 40 lb', 'bottle-glass': '1.5 pints', bucket: '3 gal or 0.5 cu ft',
  chest: '12 cu ft / 300 lb', 'flask-or-tankard': '1 pint', 'jug-or-pitcher': '1 gal',
  'pot-iron': '1 gal', pouch: '0.2 cu ft / 6 lb', sack: '1 cu ft / 30 lb',
  vial: '4 fl oz', waterskin: '4 pints', quiver: '20 arrows',
  'case-crossbow-bolt': '20 crossbow bolts', 'case-map-or-scroll': '10 paper or 5 parchment sheets'
}

function damage(d) {
  return { dice: d.damage_dice, typeId: 'damage.' + d.damage_type.index }
}

function convert(g, source) {
  const item = {
    id: 'gear.' + g.index, name: g.name, category: g.equipment_category.index,
    cost: g.cost.quantity ? g.cost : null, weightLb: g.weight ?? null
  }
  if (g.desc?.length) item.description = g.desc
  if (g.gear_category) item.gearCategory = g.gear_category.name
  if (g.tool_category) item.toolCategory = g.tool_category
  if (g.vehicle_category) item.vehicleCategory = g.vehicle_category
  if (g.speed) item.speed = g.speed
  if (g.capacity) item.carryingCapacityLb = Number(g.capacity.replace(',', '').replace(' lb.', ''))
  if (storage[g.index]) item.capacity = storage[g.index]
  if (g.quantity) item.bundleSize = g.quantity
  if (g.index === 'healers-kit') item.uses = 10
  if (g.contents) item.contents = g.contents.map(c => ({ gearId: 'gear.' + c.item.index, quantity: c.quantity }))

  if (g.weapon_category) {
    item.weaponCategory = g.weapon_category
    item.weaponRange = g.weapon_range
    item.propertyIds = g.properties.map(p => 'property.' + p.index)
    if (g.damage) item.damage = damage(g.damage)
    if (g.two_handed_damage) item.twoHandedDamage = damage(g.two_handed_damage)
    if (g.weapon_range === 'Melee') item.baseReachFt = g.range.normal
    if (g.weapon_range === 'Ranged') item.rangeFt = g.range
    if (g.throw_range) item.thrownRangeFt = g.throw_range
    if (g.special) item.special = g.special
    if (ammunition[g.index]) item.ammunitionId = 'gear.' + ammunition[g.index]
  }
  if (g.armor_category) {
    item.armorCategory = g.armor_category
    const ac = g.armor_class
    item.armorClass = g.armor_category === 'Shield'
      ? { bonus: ac.base }
      : { base: ac.base, addDexterity: ac.dex_bonus, maxDexterityBonus: ac.max_bonus ?? null }
    item.strengthMinimum = g.str_minimum
    item.stealthDisadvantage = g.stealth_disadvantage
    ;[item.donTime, item.doffTime] = armorTimes[g.armor_category]
  }

  // Restore table lots, rate and weight where source entries diverge.
  if (g.index === 'spike-iron' || g.index === 'caltrops') {
    item.cost = { quantity: 1, unit: 'gp' }
    item.bundleSize = g.index === 'spike-iron' ? 10 : 20
  }
  if (g.index === 'saddle-exotic') item.weightLb = 40
  if (g.index === 'rowboat') item.weightLb = 100
  if (g.index.startsWith('barding-')) {
    const key = g.index.slice('barding-'.length)
    const armor = source.get(key) ?? source.get(key + '-armor')
    assert(armor?.armor_category, g.index)
    item.armorId = 'gear.' + armor.index
    item.cost = { quantity: 4 * armor.cost.quantity, unit: armor.cost.unit }
    item.weightLb = 2 * armor.weight
  }
  return item
}

function section(g) {
  switch (g.category) {
    case 'weapon': return 'weapons'
    case 'armor': return 'armor'
    case 'tools': return 'tools'
    case 'adventuring-gear':
      if (g.contents) return 'packs'
      if (g.gearCategory === 'Ammunition') return 'ammunition'
      if (g.gearCategory === 'Kits') return 'kits'
      if (g.gearCategory === 'Standard Gear') return 'supplies'
      return 'foci'
    case 'mounts-and-vehicles':
      if (g.armorId) return 'barding'
      if (g.carryingCapacityLb) return 'mounts'
      if (g.speed) return 'ships'
      return 'transport'
    default: throw new Error(g.id)
  }
}

function acText({ bonus, base, addDexterity, maxDexterityBonus }) {
  if (bonus) return '+' + bonus
  if (!addDexterity) return base
  return base + ' + Dex' + (maxDexterityBonus ? ' (max +' + maxDexterityBonus + ')' : '')
}

function indexPage(groups, byId) {
  const name = id => byId.get(id).name
  const sections = {
    weapons: ['Weapons', ['Training', 'Attack', 'Damage', 'Range (ft)', 'Properties'], g => {
      const range = g.rangeFt ?? g.thrownRangeFt
      const dice = g.damage?.dice + (g.twoHandedDamage ? '/' + g.twoHandedDamage.dice : '')
      return [g.weaponCategory, g.weaponRange, g.damage ? dice + ' ' + g.damage.typeId.slice(7) : 'Special',
        range ? range.normal + '/' + range.long : '—', g.propertyIds.map(name).join(', ') || '—']
    }],
    armor: ['Armor and shields', ['Type', 'AC', 'Str', 'Stealth', 'Don / doff'], g =>
      [g.armorCategory, acText(g.armorClass), g.strengthMinimum || '—',
        g.stealthDisadvantage ? 'Disadvantage' : '—', g.donTime + ' / ' + g.doffTime]],
    ammunition: ['Ammunition', ['Per lot', 'Used by'], g => [g.bundleSize,
      groups.weapons.filter(w => w.ammunitionId === g.id).map(w => w.name).join(' · ')]],
    packs: ['Starting packs', ['Contents'], g => [g.contents.map(c =>
      (c.quantity > 1 ? c.quantity + ' × ' : '') + name(c.gearId)).join(' · ')]],
    supplies: ['Adventuring supplies', ['Lot or capacity'], g => [g.bundleSize ?? g.capacity ?? '—']],
    foci: ['Spellcasting foci', ['Family'], g => [g.gearCategory]],
    kits: ['Kits'], tools: ['Tools and instruments', ['Family'], g => [g.toolCategory]],
    mounts: ['Mounts', ['Speed (ft per round)', 'Capacity (lb)'], g => [g.speed.quantity, g.carryingCapacityLb]],
    barding: ['Barding', ['Armor equivalent'], g => [name(g.armorId)]],
    transport: ['Tack and land transport'], ships: ['Waterborne vehicles', ['Speed (mph)'], g => [g.speed.quantity]]
  }
  const lines = ['# Equipment', '',
    '[Compendium](../README.md) · [Sources and license](../SOURCES.md) · [Weapon properties](properties.json)', '',
    Object.entries(sections).map(([file, [title]]) => '[' + title + '](#' + title.toLowerCase().replaceAll(' ', '-') + ')').join(' · '), '',
    '## Reading the tables', '',
    '- Prices and weights cover a whole lot. A pack price covers its listed contents. Count the contents once when calculating weight. The waterskin weight assumes it is full.',
    '- A dash means the value is unavailable or inapplicable. Pack-only components have a null price. A weight of zero represents a dash in the source table.',
    '- A weapon’s second damage value applies to a versatile two-handed melee attack. Range gives normal and long distances for shots or throws. Reach adds 5 ft to base melee reach. Monk marks class eligibility. See the lance and net records for special rules.',
    '- A shield adds its bonus to AC. A Strength minimum governs the heavy armor speed penalty. Barding uses the linked armor at four times its price and twice its weight.',
    '- The common [Potion of Healing](../items/potions.json) appears under magic items as `item.potion-of-healing-common`. Its adventuring gear price is 50 gp and its weight is 0.5 lb.',
    '', '## Design notes', '',
    'Use the gear ID for an inventory reference. Track quantity, remaining uses, owner and equipped state on the individual inventory entry. For example, buying arrows gives 20 shots for 1 gp. A longbow points to the arrow record through `ammunitionId`. A weapon with the thrown property uses the weapon itself.',
    '', 'The conversion restores the listed lots for iron spikes and caltrops, the exotic saddle and rowboat weights, and the ring mail barding price. It also includes container capacities and armor change times from the SRD tables.', '']
  for (const [file, [title, fields = [], values = () => []]] of Object.entries(sections)) {
    const headers = ['Item', 'Cost', 'lb', ...fields]
    lines.push('## ' + title, '', '[View ' + groups[file].length + ' records](' + file + '.json)', '',
      '| ' + headers.join(' | ') + ' |', '| ' + headers.map(() => '---').join(' | ') + ' |')
    for (const g of groups[file]) {
      const price = g.cost ? g.cost.quantity + ' ' + g.cost.unit : '—'
      lines.push('| ' + [g.name, price, g.weightLb ?? '—', ...values(g)].join(' | ') + ' |')
    }
    lines.push('')
  }
  return lines.join('\n')
}

export function build({ read, write, doc }) {
  const rows = read('Equipment')
  const source = new Map(rows.map(g => [g.index, g]))
  assert.equal(source.size, rows.length)
  const gear = Array.from(source.values(), g => convert(g, source))
  const properties = read('Weapon-Properties').map(p => ({
    id: 'property.' + p.index, name: p.name, description: p.desc
  }))
  const byId = new Map([...gear, ...properties].map(g => [g.id, g]))
  const groups = Object.groupBy(gear, section)
  assert.equal(gear.length, 237)
  assert.equal(byId.size, 248)
  const damageIds = new Set(read('Damage-Types').map(d => 'damage.' + d.index))
  for (const g of groups.weapons) {
    for (const d of [g.damage, g.twoHandedDamage]) {
      if (d) assert(damageIds.has(d.typeId), g.id)
    }
    assert(g.propertyIds.every(id => byId.has(id)), g.id)
    assert.equal(g.propertyIds.includes('property.ammunition'), groups.ammunition.some(a => a.id === g.ammunitionId), g.id)
    assert.equal(g.propertyIds.includes('property.versatile'), !!g.twoHandedDamage, g.id)
    assert.equal(g.propertyIds.includes('property.thrown'), !!g.thrownRangeFt, g.id)
  }
  for (const pack of groups.packs) {
    for (const c of pack.contents) {
      assert(byId.has(c.gearId) && !byId.get(c.gearId).contents, pack.id)
      assert(Number.isInteger(c.quantity) && c.quantity > 0, pack.id)
    }
  }
  for (const [file, records] of Object.entries({ ...groups, properties })) {
    write('equipment/' + file + '.json', records)
  }
  doc('equipment/README.md', indexPage(groups, byId))
}
