// Source categories used for typed links in character options and progression.
const types = {
  'ability-scores': 'ability', 'damage-types': 'damage', skills: 'skill', alignments: 'alignment',
  'equipment-categories': 'category', equipment: 'gear', 'magic-items': 'item',
  classes: 'class', subclasses: 'subclass', features: 'feature', proficiencies: 'proficiency',
  spells: 'spell', races: 'race', subraces: 'subrace', traits: 'trait',
  languages: 'language', 'magic-schools': 'school'
}

function ref(url) {
  const [, , edition, type, key, section, level] = url.split('/')
  if (edition !== '2014' || !types[type] || !key) throw Error('Unknown reference ' + url)
  if (section === 'levels' && level) return 'level.' + key + '-' + level
  return types[type] + '.' + key
}

function convert(value) {
  if (typeof value === 'string' && value.startsWith('/api/')) return ref(value)
  if (!value || typeof value !== 'object') return value
  if (Array.isArray(value)) return value.map(convert)
  if (value.url && value.index) return ref(value.url)
  const out = {}
  for (const [key, field] of Object.entries(value)) {
    if (key === 'resource_list_url') {
      if (field !== '/api/2014/languages') throw Error(field)
      out.collection = 'languages'
    } else if (key !== 'class_levels' && key !== 'subclass_levels' &&
               !(key === 'spells' && typeof field === 'string')) {
      const label = key === 'desc' ? 'description' : key.replace(/_([a-z0-9])/g, (_, c) => c.toUpperCase())
      out[label] = convert(field)
    }
  }
  return out
}

const lists = [
  ['Ability-Scores', 'ability', 'rules/abilities'],
  ['Skills', 'skill', 'rules/skills'],
  ['Damage-Types', 'damage', 'rules/damage-types'],
  ['Conditions', 'condition', 'rules/conditions'],
  ['Classes', 'class'], ['Subclasses', 'subclass'], ['Races', 'race'], ['Subraces', 'subrace'],
  ['Traits', 'trait'], ['Proficiencies', 'proficiency'], ['Languages', 'language'],
  ['Alignments', 'alignment'], ['Backgrounds', 'background'], ['Feats', 'feat']
]

export function build({ read, write, doc }) {
  for (const [source, type, file] of [...lists, ['Levels', 'level'], ['Features', 'feature']]) {
    const records = read(source).map(({index, url, name, ...fields}) => ({
      id: type + '.' + index,
      name: name ?? (fields.subclass ?? fields.class).name + ' ' + fields.level,
      ...convert(fields)
    }))
    if (['level', 'feature'].includes(type)) {
      if (type === 'feature') {
        // Supreme Healing belongs to the Life domain (SRD 5.1, pp. 17–18).
        records.find(r => r.id === 'feature.supreme-healing').subclass = 'subclass.life'
      }
      for (const {index} of read('Classes')) {
        write('characters/' + source.toLowerCase() + '/' + index + '.json',
          records.filter(r => r.class === 'class.' + index).sort((a,b) => a.level - b.level))
      }
    } else write((file ?? 'characters/' + source.toLowerCase()) + '.json', records)
  }

  // Starting gear choices must never roll magic items from the general weapon category.
  const groups = read('Equipment-Categories').map(({index, name, equipment}) => ({
    id: 'category.' + index, name,
    gearIds: [...new Set(equipment.map(e => ref(e.url)).filter(id => id.startsWith('gear.')))]
  })).filter(group => group.gearIds.length)
  write('characters/gear-choices.json', groups)

  const sections = new Map(read('Rule-Sections').map(row => [row.index, row]))
  const credits = '\n\n[Rules index](README.md) · [Source and license](../SOURCES.md)'
  const toc = []
  for (const chapter of read('Rules')) {
    // The campaign's planes and religions are deliberately outside the rules layer.
    if (chapter.index === 'appendix') continue
    const file = chapter.index + '.md'
    const entries = chapter.subsections.map(s => sections.get(s.index))
    const links = entries.map(s => {
      const anchor = s.desc.split('\n')[0].replace(/^#+ /, '').toLowerCase().replace(/[^a-z0-9 ]/g, '').replaceAll(' ', '-')
      return '[' + s.name + '](' + file + '#' + anchor + ')'
    })
    toc.push('## [' + chapter.name + '](' + file + ')\n\n' + links.join(' · '))
    doc('rules/' + file, chapter.desc.trim() + '\n\n' + entries.map(s => s.desc.trim()).join('\n\n') + credits)
  }
  const conditions = read('Conditions').map(c => '## ' + c.name + '\n\n' + c.desc.join('\n\n'))
  doc('rules/conditions.md', '# Conditions\n\n' + conditions.join('\n\n') + credits)
  doc('rules/README.md', [
    '# Rules • 2014',
    '[Compendium](../README.md) · [Source and license](../SOURCES.md)',
    'Start with the [quick reference](quick-reference.md) for resolution examples, advancement and gear rules.',
    ...toc,
    '## Reference tables',
    '[Conditions and exhaustion](conditions.md) · [Abilities](abilities.json) · [Skills](skills.json) · [Damage types](damage-types.json) · [Condition data](conditions.json)'
  ].join('\n\n'))

  const classTable = read('Classes').map(c => {
    const sub = read('Subclasses').find(s => s.class.index === c.index)
    return '| ' + [c.name, 'd' + c.hit_die, c.saving_throws.map(s => s.name).join(' / '),
      sub.name, '[1–20](levels/' + c.index + '.json)', '[Features](features/' + c.index + '.json)'].join(' | ') + ' |'
  })
  doc('characters/README.md', [
    '# Character options',
    '[Compendium](../README.md) · [Source and license](../SOURCES.md)',
    'Use [classes](classes.json) for proficiencies, starting loadouts, choices and spellcasting. Combine a class level with any applicable [subclass](subclasses.json) row at that level. A subclass row adds features and does not replace the base level.',
    ['| Class | Hit die | Saves | SRD subclass | Levels | Features |', '|---|---|---|---|---|---|', ...classTable].join('\n'),
    '## Building a character',
    'Choose a [race](races.json), applicable [subrace](subraces.json) and [traits](traits.json). Look up [languages](languages.json), [alignments](alignments.json), [backgrounds](backgrounds.json) and [feats](feats.json). The SRD selection includes Acolyte and Grappler. These are reference options for future character creation.',
    'For [proficiencies](proficiencies.json) and equipment options, use [gear choices](gear-choices.json) to resolve categories into mundane gear IDs. A choice counts options, so a single option can contain a bundle. Resolve skill, saving throw and equipment proficiencies against their specific reference IDs.',
    'Feature prerequisites, level requirements and subclass spell restrictions are retained. A subclass listing may depend on another choice such as terrain. Consult the class text before granting abilities. No character or campaign state is stored here.'
  ].join('\n\n'))
}
