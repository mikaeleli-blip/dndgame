// Render the normalized feature data with permanent anchors independent of display names.
function slug(id) {
  return id.split('.')[1]
}

function featureLink(f) {
  return '[' + f.name + '](#feature-' + slug(f.id) + ')'
}

function spellLink(s) {
  const anchor = s.name.toLowerCase().replaceAll(' ', '-').replace(/['/]/g, '')
  return '[' + s.name + '](../../spells/level-' + s.level + '.md#' + anchor + ')'
}

function spellSections(c, sub, spells, features) {
  const sections = ['## Spell list',
    'These are the base ' + c.name.toLowerCase() + ' spells in SRD 5.1. Follow a spell for its casting requirements and full text.']
  for (let i = 0; i <= 9; i++) {
    const list = spells.filter(s => s.level === i && s.classIds.includes(c.id))
    if (list.length) sections.push('### ' + (i ? 'Spell level ' + i : 'Cantrips'), list.map(spellLink).join(' · '))
  }
  if (sub.spells) {
    sections.push('## Subclass spells', {
      'subclass.life': 'Life Domain spells are always prepared and do not count toward your preparation limit.',
      'subclass.land': 'Use one terrain list. These circle spells are always prepared and do not count toward your preparation limit.',
      'subclass.devotion': 'Oath of Devotion spells are always prepared and do not count toward your preparation limit.',
      'subclass.fiend': 'The Fiend expands the list you can learn from. Choose these spells as part of your normal spells known.'
    }[sub.id])
    const groups = new Map()
    for (const {prerequisites, spell} of sub.spells) {
      const level = prerequisites.find(id => id.startsWith('level.')).split('-').at(-1)
      const terrain = features.find(f => prerequisites.includes(f.id))
      const key = (terrain ? terrain.name.split(': ')[1] + ' | ' : '') + level
      if (!groups.has(key)) groups.set(key, [])
      groups.get(key).push(spellLink(spells.find(s => s.id === spell)))
    }
    const land = sub.id === 'subclass.land'
    sections.push([
      '| ' + (land ? 'Terrain | ' : '') + c.name + ' level | Spells |',
      '| ' + (land ? '--- | ' : '') + '---: | --- |',
      ...[...groups].map(([key, links]) => '| ' + key + ' | ' + links.join(' · ') + ' |')
    ].join('\n'))
  }
  return sections
}

export function build({ load, doc }) {
  const spells = Array.from({length: 10}, (_, i) => load('spells/level-' + i + '.json')).flat()
  const subclasses = load('characters/subclasses.json')
  for (const c of load('characters/classes.json')) {
    const key = slug(c.id)
    const features = load('characters/features/' + key + '.json')
    const sub = subclasses.find(s => s.class === c.id)
    const find = id => features.find(f => f.id === id)
    const top = features.filter(f => !f.parent)
    const nav = ['[' + c.name + ' progression](' + key + '.md)', '[Classes](README.md)',
      '[Feature data](../features/' + key + '.json)', '[Sources](../../SOURCES.md)']
    if (c.spellcasting) nav.push('[Spellcasting rules](#casting)', '[Spell list](#spell-list)')
    if (sub.spells) nav.push('[Subclass spells](#subclass-spells)')
    const sections = ['# ' + c.name + ' features', nav.join(' · '),
      'Use your ' + c.name.toLowerCase() + ' level for these features. Entries marked **' + sub.name +
      '** apply only to that subclass. Choose among options according to the parent feature and its prerequisites.']
    const levels = [...new Set(top.map(f => f.level))]
    sections.push(['| Level | Class features | ' + sub.name + ' |', '| ---: | --- | --- |',
      ...levels.map(n => {
        const group = top.filter(f => f.level === n)
        const links = isSub => group.filter(f => !!f.subclass === isSub).map(featureLink).join(' · ') || '—'
        return '| ' + n + ' | ' + links(false) + ' | ' + links(true) + ' |'
      })].join('\n'))
    const seen = new Map()
    function render(f) {
      const heading = (f.parent ? '### ' : '## ') + f.name
      sections.push('<a name="feature-' + slug(f.id) + '"></a>\n\n' + heading)
      const prereqs = f.prerequisites.filter(p => p.type !== 'level').map(p =>
        p.spell ? spellLink(spells.find(s => s.id === p.spell)) : featureLink(find(p.feature)))
      const tags = ['Level ' + f.level]
      if (f.subclass) tags.push('**' + sub.name + '**')
      if (f.parent) tags.push('Option for ' + featureLink(find(f.parent)))
      if (prereqs.length) tags.push('Requires ' + prereqs.join(' and '))
      sections.push(tags.join(' · '))
      const prose = f.description.join('\n\n').replaceAll('|\n\n|', '|\n|')
      if (seen.has(prose)) {
        const earlier = seen.get(prose)
        sections.push('See ' + featureLink(earlier) + ' (level ' + earlier.level + ') for the shared rule.')
      } else {
        sections.push(prose)
        seen.set(prose, f)
      }
      if (f.reference === c.id && c.spellcasting) sections.push('[Casting and preparation](#casting) · [Spell list](#spell-list)')
      if (f.id === 'feature.frenzy') sections.push('[Exhaustion levels](../../rules/conditions.md#exhaustion)')
      if (f.id === 'feature.flexible-casting-creating-spell-slots') {
        const costs = load('characters/levels/sorcerer.json').find(r => r.level === 2).classSpecific.creatingSpellSlots
        sections.push(['| Spell slot level | Sorcery points |', '| ---: | ---: |',
          ...costs.map(x => '| ' + x.spellSlotLevel + ' | ' + x.sorceryPointCost + ' |')].join('\n'))
      }
      const options = features.filter(o => o.parent === f.id)
      if (options.length) sections.push(options.map(featureLink).join(' · '))
      for (const option of options) render(option)
    }
    for (const f of top) render(f)
    if (c.spellcasting) {
      sections.push('## Casting')
      for (const topic of c.spellcasting.info) sections.push('### ' + topic.name, topic.description.join('\n\n'))
      sections.push(...spellSections(c, sub, spells, features))
    }
    sections.push('[' + c.name + ' progression](' + key + '.md) · [All classes](README.md)')
    doc('characters/classes/' + key + '-features.md', sections.join('\n\n'))
  }
}
