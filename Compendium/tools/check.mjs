import assert from 'node:assert/strict'
import { readFileSync, readdirSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { posix } from 'node:path'

const root = fileURLToPath(new URL('../', import.meta.url))
const files = new Set(readdirSync(root, {recursive: true}).map(f => f.replaceAll('\\', '/')))
const cache = new Map()
function text(file) {
  if (!cache.has(file)) cache.set(file, readFileSync(root + file, 'utf8').replaceAll('\r\n', '\n'))
  return cache.get(file)
}

const byId = new Map()
const totals = {}
const idPattern = /^[a-z-]+\.[a-z0-9-]+$/
for (const file of files) {
  if (!file.endsWith('.json')) continue
  assert(!text(file).includes('/api/'), file)
  const rows = JSON.parse(text(file))
  assert(Array.isArray(rows) && rows.length, file)
  for (const r of rows) {
    assert(idPattern.test(r.id) && r.name?.trim(), file + ' ' + r.id)
    assert(!byId.has(r.id), 'Duplicate ' + r.id)
    byId.set(r.id, r)
    const type = r.id.split('.')[0]
    totals[type] = (totals[type] ?? 0) + 1
    if (type === 'spell') {
      assert.equal(file, 'spells/level-' + r.level + '.json')
      assert(r.schoolId && r.castingTime && r.duration && r.range && r.classIds.length && r.description.length, r.id)
      assert.equal(r.components.includes('M'), Boolean(r.material), r.id)
      assert.equal(r.castingTime.includes('reaction'), Boolean(r.reactionTrigger), r.id)
      assert(text(file.replace('.json', '.md')).includes('## ' + r.name + '\n'), r.id)
    }
  }
}

let refs = 0
function checkRefs(value, owner) {
  if (typeof value === 'string' && idPattern.test(value)) {
    assert(byId.has(value), owner + ' missing target ' + value)
    refs++
  } else if (value && typeof value === 'object') {
    for (const child of Object.values(value)) checkRefs(child, owner)
  }
}
for (const [id, row] of byId) {
  const {id: ignored, ...fields} = row
  checkRefs(fields, id)
  if (id.startsWith('level.')) {
    for (const feature of row.features) {
      const f = byId.get(feature)
      assert.equal(f.class, row.class, feature)
      assert.equal(f.subclass, row.subclass, feature)
      assert.equal(f.level, row.level, feature)
    }
  }
  if (id.startsWith('class.')) {
    for (let n = 1; n <= 20; n++) {
      const level = byId.get('level.' + id.slice(6) + '-' + n)
      assert.equal(level?.class, id)
      assert.equal(level.level, n)
      assert.equal(level.profBonus, 2 + Math.floor((n - 1) / 4), level.id)
    }
  }
  if (id.startsWith('subclass.')) {
    for (const grant of row.spells ?? []) assert(byId.get(grant.spell).subclassIds.includes(id), grant.spell)
  }
  if (id.startsWith('item.')) {
    assert(row.rarity && row.description.length && ['none', 'partial', 'required'].includes(row.attunement), id)
    if (row.parentId) assert(byId.get(row.parentId).variantIds.includes(id), id)
    for (const child of row.variantIds) assert.equal(byId.get(child).parentId, id)
  }
  if (id.startsWith('gear.')) {
    if (row.cost) assert(row.cost.quantity >= 0 && ['cp','sp','ep','gp','pp'].includes(row.cost.unit), id)
    for (const c of row.contents ?? []) assert(c.quantity > 0 && c.gearId.startsWith('gear.'), id)
  }
}

for (const [kind, count] of Object.entries({
  spell: 319, gear: 237, item: 366, class: 12, subclass: 12, level: 294, feature: 407,
  race: 9, subrace: 4, trait: 38, background: 15,
  school: 8, condition: 15, property: 11, ability: 6, damage: 13, skill: 18
})) assert.equal(totals[kind], count, kind)
assert.equal(byId.get('gear.longsword').damage.dice, '1d8')
assert.equal(byId.get('gear.shield').armorClass.bonus, 2)
assert.equal(byId.get('item.potion-of-healing-common').cost.quantity, 50)
assert(byId.get('spell.guardian-of-faith').subclassIds.includes('subclass.life'))

// Keep both directions of the character links usable for readers and future importers.
const entries = kind => [...byId.values()].filter(r => r.id.startsWith(kind + '.'))
const granted = new Set(entries('level').flatMap(r => r.features))
for (const f of entries('feature')) {
  const guide = text('characters/classes/' + f.class.slice(6) + '-features.md')
  const anchor = '<a name="feature-' + f.id.slice(8) + '"></a>'
  assert.equal(guide.split(anchor).length, 2, f.id)
  if (f.parent) assert.equal(byId.get(f.parent).class, f.class, f.id)
  else assert(granted.has(f.id), 'Unreachable ' + f.id)
  for (const req of f.prerequisites) {
    if (req.feature) assert(f.level >= byId.get(req.feature).level, f.id)
  }
}
for (const c of entries('class')) {
  const guide = text('characters/classes/' + c.id.slice(6) + '.md')
  const levels = [...guide.matchAll(/^\| (\d+) \| \+\d \|/gm)].map(m => Number(m[1]))
  assert.deepEqual(levels, Array.from({length: 20}, (_, i) => i + 1), c.id)
}
for (const r of entries('race')) {
  const guide = text('characters/races/' + r.id.slice(5) + '.md')
  assert(guide.startsWith('# ' + r.name + '\n'), r.id)
  assert(!('alignment' in r), r.id)
  for (const id of r.traits) assert(byId.get(id).races.includes(r.id), id)
  for (const id of r.subraces) {
    const sub = byId.get(id)
    assert.equal(sub.race, r.id)
    assert(guide.includes('## ' + sub.name), id)
    for (const trait of sub.racialTraits) assert(byId.get(trait).subraces.includes(id), trait)
  }
}
const ancestry = entries('trait').filter(t => t.parent === 'trait.draconic-ancestry')
assert.equal(ancestry.length, 10)
for (const t of ancestry) {
  const { areaOfEffect: area, dc } = t.traitSpecific.breathWeapon
  assert.equal(dc.sourceAbility, 'ability.con')
  assert.deepEqual(area.type === 'line' ? [area.widthFt, area.size] : [area.size],
    area.type === 'line' ? [5, 30] : [15], t.id)
}
assert.equal(byId.get('race.dwarf').heavyArmorSpeedPenalty, false)
assert(byId.get('class.ranger').startingEquipment.some(g => g.equipment === 'gear.quiver'))
assert(byId.get('class.rogue').startingEquipmentOptions[1].from.options[0].items.some(g => g.of === 'gear.quiver'))
assert.equal(byId.get('level.barbarian-20').classSpecific.unlimitedRages, true)
assert.equal(byId.get('level.druid-7').classSpecific.wildShapeMaxCr, 0.5)
assert.equal(byId.get('level.sorcerer-16').classSpecific.metamagicKnown, 3)
assert.equal(byId.get('level.warlock-4').classSpecific.invocationsKnown, 2)
assert.equal(byId.get('level.warlock-6').classSpecific.invocationsKnown, 3)
for (let n = 1; n <= 20; n++) {
  assert.equal(byId.get('level.rogue-' + n).abilityScoreBonuses, [4,8,10,12,16,19].filter(k => k <= n).length)
}

// Structured fields: they must agree with each other and with the level tables.
for (const r of entries('spell')) {
  assert(r.casting && r.rangeKind && r.durationKind, r.id)
  assert.equal(r.rangeKind === 'ranged', r.rangeFt > 0, r.id)
  assert.equal(r.durationKind === 'timed', Boolean(r.durationTime), r.id)
}
assert.equal(byId.get('spell.fireball').damage[0].atSlotLevel['9'], '14d6')
assert.equal(byId.get('spell.magic-missile').damage[0].instances['1'], 3)
assert.equal(byId.get('spell.revivify').materialCost.quantity, 300)
assert.deepEqual(byId.get('item.wand-of-fireballs').spells,
  [{spellId: 'spell.fireball', chargeCost: 1, castLevel: 3, extraChargesRaiseLevel: true, saveDc: 15}])
assert.equal(byId.get('item.wand-of-fireballs').charges.max, 7)
assert.equal(byId.get('item.belt-of-giant-strength-fire').abilityScores[0].setTo, 25)
for (const f of entries('feature')) {
  if (f.spends) {
    const pool = byId.get(f.spends.feature)
    assert(pool.uses || pool.resource, f.id)
    assert.equal(pool.class, f.class, f.id)
    assert(pool.level <= f.level, f.id)
  }
  for (const target of f.usesChange?.features ?? []) assert(byId.get(target).uses, f.id)
  for (const u of [f.uses, f.resource]) {
    if (!u?.countFrom || u.countFrom.includes('.') || u.countFrom === 'classLevel') continue
    const row = byId.get('level.' + f.class.slice(6) + '-' + f.level)
    assert(row.classSpecific?.[u.countFrom] > 0, f.id + ' ' + u.countFrom)
  }
}
assert.equal(byId.get('feature.rage').activation.unit, 'bonus-action')
assert.equal(byId.get('feature.rage').uses.countFrom, 'rageCount')
assert.equal(byId.get('feature.lay-on-hands').resource.multiplier, 5)
assert.equal(byId.get('trait.darkvision').darkvisionFt, 60)

// Monsters: one file per challenge rating, a card per monster, XP by rating, legendary actions as on the card,
// multiattacks name real actions (or the spellcasting trait for a spell).
const crFile = cr => 'monsters/cr-' + ({0.125: '1-8', 0.25: '1-4', 0.5: '1-2'}[cr] ?? String(cr)) + '.json'
const crXp = {0: [0, 10], 0.125: [25], 0.25: [50], 0.5: [100], 1: [200], 2: [450], 3: [700], 4: [1100], 5: [1800],
  6: [2300], 7: [2900], 8: [3900], 9: [5000], 10: [5900], 11: [7200], 12: [8400], 13: [10000], 14: [11500], 15: [13000],
  16: [15000], 17: [18000], 18: [20000], 19: [22000], 20: [25000], 21: [33000], 22: [41000], 23: [50000], 24: [62000],
  25: [75000], 26: [90000], 27: [105000], 28: [120000], 29: [135000], 30: [155000]}
for (const m of entries('monster')) {
  assert(text(crFile(m.challengeRating)).includes('"id": "' + m.id + '"'), m.id + ' in wrong file')
  const cards = text(crFile(m.challengeRating).replace('.json', '.md'))
  assert(cards.includes('## ' + m.name + '\n'), m.id + ' card')
  assert(crXp[m.challengeRating].includes(m.xp), m.id + ' xp ' + m.xp)
  assert.equal(Boolean(m.legendaryActions), Number.isInteger(m.legendaryActionsPerRound), m.id + ' legendary actions per round')
  const card = cards.slice(cards.indexOf('## ' + m.name + '\n')).split('\n## ')[0]
  const legendary = card.slice(card.indexOf('**Legendary Actions**'))
  for (const a of m.legendaryActions ?? []) {
    const costs = legendary.match(new RegExp('\\*\\*\\*' + a.name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&') + '(?: \\(Costs (\\d+) Actions\\))?\\.\\*\\*\\*'))
    assert(costs && Number(costs[1] ?? 1) === (a.cost ?? 1) && !a.description.includes('(Costs'), m.id + ' legendary cost ' + a.name)
  }
  const actions = new Set((m.actions ?? []).map(a => a.name))
  const casting = new Set((m.spellcasting ?? []).map(c => c.name))
  for (const a of m.actions ?? []) for (const part of [...a.multiattack?.attacks ?? [], ...(a.multiattack?.options ?? []).flat()])
    assert((part.castSpell ? casting : actions).has(part.action), m.id + ' multiattack ' + part.action)
}
assert.equal(entries('monster').length, 334)
assert.equal(byId.get('monster.goblin').armorClass[0].value, 15)
assert.equal(byId.get('monster.goblin').actions[0].damage[0].dice, '1d6+2')
assert.equal(byId.get('monster.brass-dragon-wyrmling').actions.find(a => a.name.startsWith('Breath')).options.length, 2)

let links = 0
for (const file of files) {
  if (!file.endsWith('.md')) continue
  for (const [, href] of text(file).matchAll(/\[[^\]\n]*\]\(([^)]+)\)/g)) {
    if (href.startsWith('https://')) continue
    const [path, fragment] = href.split('#')
    const dest = path ? posix.join(posix.dirname(file), path).replace(/\/$/, '') : file
    assert(files.has(dest), file + ' missing ' + href)
    if (fragment && dest.endsWith('.json')) {
      const start = Number(fragment.slice(1)) - 1
      assert.equal(text(dest).split('\n')[start]?.trim(), '{', href)
    } else if (fragment) {
      const titles = [...text(dest).matchAll(/^#+ (.+)$/gm)].map(m =>
        m[1].toLowerCase().replace(/[^a-z0-9 -]/g, '').replaceAll(' ', '-'))
      assert(titles.includes(fragment) || text(dest).includes('<a name="' + fragment + '"></a>'),
        file + ' missing ' + href)
    }
    links++
  }
}
console.log('Verified', byId.size, 'definitions,', refs, 'references and', links, 'local links.')
