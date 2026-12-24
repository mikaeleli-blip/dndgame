// Build from a local 5e-bits checkout. See ../SOURCES.md for the pinned revision.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { dirname, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = fileURLToPath(new URL('../', import.meta.url))
const [source, ...requested] = process.argv.slice(2)
if (!source) throw Error('Pass the path to a 5e-database checkout')
const modules = ['rules', 'equipment', 'items', 'spells', 'features', 'classes', 'monsters']

function load(path) {
  return JSON.parse(readFileSync(resolve(root, path), 'utf8'))
}

function read(name) {
  const data = JSON.parse(readFileSync(resolve(source, 'src/2014/en', '5e-SRD-' + name + '.json'), 'utf8'))
  if (name === 'Subclasses') {
    // SRD 5.1, Life Domain Spells. The transcript omits one level 7 grant.
    const life = data.find(row => row.index === 'life')
    if (!life.spells.some(row => row.spell.index === 'guardian-of-faith')) {
      const deathWard = life.spells.find(row => row.spell.index === 'death-ward')
      life.spells.splice(life.spells.indexOf(deathWard) + 1, 0, {
        prerequisites: deathWard.prerequisites,
        spell: { index: 'guardian-of-faith', name: 'Guardian of Faith', url: '/api/2014/spells/guardian-of-faith' }
      })
    }
  }
  return data
}

function doc(path, text) {
  const target = resolve(root, path)
  mkdirSync(dirname(target), {recursive: true})
  writeFileSync(target, text.replace(/[ \t]+$/gm, '').trimEnd() + '\n')
}

function write(path, rows) {
  doc(path, JSON.stringify(rows, null, 2))
}

for (const name of requested.length ? requested : modules) {
  if (!modules.includes(name)) throw Error('Unknown section ' + name)
  const { build } = await import('./' + name + '.mjs')
  await build({read, write, doc, load})
  console.log('Built', name)
}
