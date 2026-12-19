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
  spell: 319, gear: 237, item: 366, class: 12, subclass: 12, level: 290, feature: 407,
  school: 8, condition: 15, property: 11, ability: 6, damage: 13, skill: 18
})) assert.equal(totals[kind], count, kind)
assert.equal(byId.get('gear.longsword').damage.dice, '1d8')
assert.equal(byId.get('gear.shield').armorClass.bonus, 2)
assert.equal(byId.get('item.potion-of-healing-common').cost.quantity, 50)
assert(byId.get('spell.guardian-of-faith').subclassIds.includes('subclass.life'))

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
      assert(titles.includes(fragment), file + ' missing ' + href)
    }
    links++
  }
}
console.log('Verified', byId.size, 'definitions,', refs, 'references and', links, 'local links.')
