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
  return item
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

export function build({read, write, doc}) {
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
