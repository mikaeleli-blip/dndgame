import assert from 'node:assert/strict'

// Short rules explanations complement the full feature texts. Each resource
// function receives a base class level, never a subclass overlay.
const guides = {
  barbarian: {
    focus: 'Rage and close combat',
    path: 'Path of the Berserker',
    play: 'Enter Rage as a bonus action. Without heavy armor, gain advantage on Strength checks and saves, resist bludgeoning, piercing and slashing damage, and add Rage damage to Strength-based melee weapon attacks. Rage prevents spellcasting and concentration. Uses return on a long rest.',
    specialty: 'Frenzy allows one melee weapon attack as a bonus action on each turn after entering the rage. When that rage ends, gain one level of exhaustion.',
    columns: ['Rages', 'Rage damage', 'Brutal Critical dice'],
    values: (r, level) => [level === 20 ? 'Unlimited' : r.rageCount, '+' + r.rageDamageBonus, r.brutalCriticalDice]
  },
  bard: {
    focus: 'Inspiration and versatile skills',
    path: 'College of Lore',
    play: 'As a bonus action, give another creature within 60 feet that can hear you a Bardic Inspiration die. Within 10 minutes it can add the die to one check, attack roll or save before the outcome is announced. You have Charisma modifier uses (minimum one) per long rest. At level 5 a short rest also restores them.',
    specialty: 'Gain three skill proficiencies. Cutting Words spends your reaction and one inspiration use to reduce an eligible creature’s attack roll, ability check or damage roll. Additional Magical Secrets at level 6 gives two spells outside the known count.',
    casting: 'Learn spells as shown below. A musical instrument can serve as your focus. Known bard rituals can be cast as rituals. The regular Magical Secrets selections count toward spells known.',
    columns: ['Inspiration', 'Song of Rest'],
    values: r => ['d' + r.bardicInspirationDie, r.songOfRestDie && 'd' + r.songOfRestDie]
  },
  cleric: {
    focus: 'Prepared spells and Channel Divinity',
    path: 'Life Domain',
    play: 'At level 2, Channel Divinity lets you turn undead or use a domain option. All options share the same pool, which refreshes on a short or long rest. Destroy Undead applies when an undead creature within the listed challenge rating fails the turn save.',
    specialty: 'Gain heavy armor proficiency. Disciple of Life adds 2 + spell level to healing from a spell of level 1 or higher. Preserve Life distributes up to five times your cleric level in hit points, with a ceiling of half maximum HP per recipient.',
    casting: 'Prepare cleric level + Wisdom modifier spells (minimum one). Domain spells are always prepared for free. You can use a holy symbol and cast prepared cleric rituals as rituals.',
    columns: ['Channel Divinity', 'Destroy Undead max CR'],
    values: r => [r.channelDivinityCharges, r.destroyUndeadCr === 0.5 ? '½' : r.destroyUndeadCr]
  },
  druid: {
    focus: 'Wild Shape and prepared spells',
    path: 'Circle of the Land',
    play: 'From level 2, use an action to take the form of a beast you have seen. You have two uses per short or long rest until Archdruid grants unlimited uses at level 20. Each use lasts up to half your druid level in hours, rounded down. Casting is restricted in beast form, but concentration can continue.',
    specialty: 'Learn one extra druid cantrip beyond the table. Natural Recovery restores spell slots during a short rest once per long rest. Their combined levels can reach half your druid level rounded up, with each slot below level 6.',
    casting: 'Prepare druid level + Wisdom modifier spells (minimum one). Choose one land for circle spells, which are always prepared for free. You can use a druidic focus and cast prepared druid rituals as rituals.',
    columns: ['Wild Shape max CR', 'Excluded speeds'],
    values: r => [({0.25: '¼', 0.5: '½', 1: '1'})[r.wildShapeMaxCr] ?? '—',
      !r.wildShapeMaxCr ? '—' : !r.wildShapeSwim ? 'Swim, fly' : !r.wildShapeFly ? 'Fly' : 'None']
  },
  fighter: {
    focus: 'Weapon attacks and Action Surge',
    path: 'Champion',
    play: 'Second Wind restores 1d10 + fighter level HP as a bonus action. From level 2, Action Surge grants an extra action on your turn. Both refresh on a short or long rest. Even with two uses you can surge only once per turn. Indomitable rerolls a failed save and refreshes on a long rest.',
    specialty: 'Weapon attacks score critical hits on 19–20 starting at level 3 and on 18–20 starting at level 15. At level 10 choose a second, different Fighting Style.',
    columns: ['Attacks per Attack action', 'Action Surge', 'Indomitable'],
    values: r => [1 + r.extraAttacks, r.actionSurges, r.indomitableUses]
  },
  monk: {
    focus: 'Martial Arts, ki and mobility',
    path: 'Way of the Open Hand',
    play: 'Martial Arts lets you use Dexterity for unarmed strikes and monk weapons. You must wear no armor, use no shield and wield only monk weapons or be unarmed. Taking the Attack action with a monk weapon or unarmed strike enables a bonus unarmed strike. From level 2, Flurry of Blows costs 1 ki for two bonus-action strikes instead. Restore ki on a short or long rest with at least 30 minutes of meditation.',
    specialty: 'Each Flurry of Blows hit can knock the target prone on a failed Dexterity save, push it up to 15 feet on a failed Strength save, or deny reactions until the end of your next turn. Ki save DC equals 8 + proficiency bonus + Wisdom modifier.',
    columns: ['Martial Arts', 'Ki', 'Extra speed (ft)'],
    values: r => ['d' + r.martialArts.diceValue, r.kiPoints, r.unarmoredMovement]
  },
  paladin: {
    focus: 'Divine Smite, healing and auras',
    path: 'Oath of Devotion',
    play: 'Lay on Hands provides a pool of five HP per paladin level each long rest. From level 2, a melee weapon hit can spend a spell slot for Divine Smite. Start at 2d8 radiant damage for a level 1 slot and add 1d8 per higher slot level up to 5d8. Add another 1d8 against undead or fiends.',
    specialty: 'At level 3 choose Sacred Weapon or Turn the Unholy each time you use Channel Divinity. The shared use returns on a short or long rest. Aura of Devotion prevents charm for you and nearby friendly creatures while you are conscious.',
    casting: 'Prepare half your paladin level rounded down + Charisma modifier spells (minimum one). Oath spells are always prepared for free. You can use a holy symbol.',
    columns: ['Lay on Hands (HP)', 'Aura of Protection (ft)'],
    values: (r, level) => [level * 5, r.auraRange]
  },
  ranger: {
    focus: 'Tracking, exploration and weapon attacks',
    path: 'Hunter',
    play: 'Choose a favored enemy for tracking and knowledge checks and a favored terrain for exploration. In that terrain, double your proficiency bonus on related Intelligence or Wisdom checks using a proficient skill. Additional travel benefits apply after traveling for an hour or more in that terrain.',
    specialty: 'Choose one option at each Hunter milestone. At level 3 Colossus Slayer adds 1d8 once per turn against an injured target on a weapon hit, Giant Killer can grant a reaction attack and Horde Breaker can strike a second target.',
    casting: 'Learn spells as shown below. At each ranger level you can trade one known ranger spell for another ranger spell of a level you have slots for.',
    columns: ['Favored enemy choices', 'Favored terrains'],
    values: r => [r.favoredEnemies, r.favoredTerrain]
  },
  rogue: {
    focus: 'Expertise and Sneak Attack',
    path: 'Thief',
    play: 'Once per turn, a hit with a finesse or ranged weapon can deal Sneak Attack damage if you have advantage. You can also qualify without advantage when another enemy of the target is within 5 feet of it, that enemy is not incapacitated and you have no disadvantage. At level 2, Cunning Action allows Dash, Disengage or Hide as a bonus action.',
    specialty: 'Fast Hands adds Sleight of Hand, certain uses of thieves’ tools and the Use an Object action to Cunning Action. Second-Story Work removes the usual extra movement cost of climbing and improves running jumps.',
    columns: ['Sneak Attack'],
    values: r => [r.sneakAttack.diceCount + 'd' + r.sneakAttack.diceValue]
  },
  sorcerer: {
    focus: 'Metamagic and flexible spell slots',
    path: 'Draconic Bloodline',
    play: 'At level 2 Flexible Casting lets you turn a slot into sorcery points equal to its level or spend points to create a slot as a bonus action. Creating slots of levels 1 through 5 costs 2, 3, 5, 6 and 7 points respectively. A long rest restores points and removes created slots. Metamagic normally allows one option per spell.',
    specialty: 'Draconic Resilience adds 1 HP per sorcerer level, including level 1, to the base values below. While unarmored, your AC equals 13 + Dexterity modifier. Choose a dragon ancestor for the damage type used by Elemental Affinity.',
    casting: 'Learn spells as shown below. At each sorcerer level you can swap one known sorcerer spell for another of a level you have slots for. You can use an arcane focus.',
    columns: ['Sorcery points', 'Metamagic choices'],
    values: r => [r.sorceryPoints, r.metamagicKnown]
  },
  warlock: {
    focus: 'Pact Magic and invocations',
    path: 'The Fiend',
    play: 'Pact Magic slots all share one level and refresh on a short or long rest. At level 2 choose invocations, checking their prerequisites. At level 3 choose a Pact Boon. Mystic Arcanum grants one specific spell at each indicated level, each usable once per long rest without spending a slot.',
    specialty: 'Dark One’s Blessing grants temporary HP equal to warlock level + Charisma modifier (minimum one) when you reduce a hostile creature to 0 HP. Temporary HP do not stack.',
    casting: 'Learn spells as shown below. Fiend spells expand your available choices and must be learned to use them through Pact Magic. You can use an arcane focus.',
    columns: ['Invocations', 'Arcanum levels'],
    values: r => [r.invocationsKnown, [6, 7, 8, 9].filter(n => r['mysticArcanumLevel' + n]).join(', ') || '—']
  },
  wizard: {
    focus: 'Spellbook preparation and rituals',
    path: 'School of Evocation',
    play: 'Begin with six level 1 wizard spells in your spellbook. Add two eligible wizard spells each wizard level after the first. Once per day, finish a short rest to recover expended slots up to the combined level shown below. No recovered slot may be level 6 or higher.',
    specialty: 'Evocation Savant halves the time and gold needed to copy evocation spells. Sculpt Spells protects up to 1 + spell level other creatures you can see when casting an evocation that affects them. They automatically save and take no damage if a successful save would normally halve it.',
    casting: 'Prepare wizard level + Intelligence modifier spells (minimum one) from your spellbook. You can cast wizard rituals from the book without preparing them. You can use an arcane focus.',
    columns: ['Arcane Recovery levels'],
    values: r => [r.arcaneRecoveryLevels]
  }
}

const key = id => id.split('.')[1]
const ability = id => key(id).toUpperCase()
const rows = lines => lines.join('\n')
const table = (header, body) => rows([header, header.map(() => '---'), ...body].map(line => {
  assert.equal(line.length, header.length)
  assert(!line.includes(undefined))
  return '| ' + line.join(' | ') + ' |'
}))
const multiclassExtras = {
  bard: ['one skill', 'one musical instrument'],
  ranger: ['one ranger skill'], rogue: ['one rogue skill']
}
const navigation = '[Characters](../README.md) · [Equipment](../../equipment/README.md) · [Sources](../../SOURCES.md)'

function castingTable(levels, pact) {
  const final = levels.at(-1).spellcasting
  const names = {cantripsKnown: 'Cantrips', spellsKnown: 'Spells known'}
  const known = Object.keys(names).filter(k => k in final)
  const slotLevels = [1,2,3,4,5,6,7,8,9].filter(n => final['spellSlotsLevel' + n] > 0)
  return table(['Level', ...known.map(k => names[k]), ...(pact ? ['Pact slots', 'Slot level'] : slotLevels.map(n => 'L' + n))],
    levels.map(({level, spellcasting: s}) => {
      const slots = slotLevels.map(n => s['spellSlotsLevel' + n] || '—')
      const pactLevel = pact && [1,2,3,4,5].find(n => s['spellSlotsLevel' + n])
      return [level, ...known.map(k => s[k] || '—'), ...(pact ? [s['spellSlotsLevel' + pactLevel], pactLevel] : slots)]
    }))
}

export function build({load, doc}) {
  const classes = load('characters/classes.json')
  const subclasses = load('characters/subclasses.json')
  const proficiency = new Map(load('characters/proficiencies.json').map(p => [p.id, p]))
  const gear = new Map(['armor','weapons','tools','ammunition','packs','supplies'].flatMap(group =>
    load('equipment/' + group + '.json').map(g => [g.id, g.name])))
  const index = []
  for (const c of classes) {
    const slug = key(c.id)
    const g = guides[slug]
    const sub = subclasses.find(s => s.class === c.id)
    const progression = load('characters/levels/' + slug + '.json')
    const base = progression.filter(r => !r.subclass)
    const path = progression.filter(r => r.subclass === sub.id)
    const features = new Map(load('characters/features/' + slug + '.json').map(f => [f.id, f.name]))
    const details = slug + '-features.md'
    const caster = c.spellcasting
    const casting = caster ? ability(caster.spellcastingAbility) : '—'
    const saves = c.savingThrows.map(ability).join(' / ')
    const multi = c.multiClassing
    const requirements = (multi.prerequisites ?? multi.prerequisiteOptions.from.options)
      .map(o => ability(o.abilityScore) + ' ' + o.minimumScore).join(multi.prerequisites ? ' and ' : ' or ')
    const gained = [...multi.proficiencies.map(p => proficiency.get(p).name.toLowerCase()), ...(multiclassExtras[slug] ?? [])]
    const trained = type => c.proficiencies.map(id => proficiency.get(id)).filter(p => p.type === type)
      .map(p => p.name === 'Crossbows, light' ? 'Light crossbows' : p.name).join(', ') || 'None'
    const fixed = c.startingEquipment.map(({equipment, quantity}) => {
      const name = gear.get(equipment)
      assert(name, equipment)
      return quantity === 1 ? name : name + ' × ' + quantity
    })
    const skills = c.proficiencyChoices[0].description.replace('Choose any three', 'Choose any three skills')
    const tools = c.proficiencyChoices[1]?.description ?? trained('Other')
    const links = ids => ids.filter(id => !features.get(id).endsWith(' feature')).map(id => {
      const label = features.get(id).replace(/^Spellcasting: .+$/, 'Spellcasting').replace(': ', ' — ')
      return '[' + label + '](' + details + '#feature-' + key(id) + ')'
    }).join(', ') || '—'
    assert.equal(base.length, 20)
    index.push(['[' + c.name + '](' + slug + '.md)', g.focus, 'd' + c.hitDie, saves, casting,
      g.path + ' (' + path[0].level + ')', requirements])
    const page = [
      '# ' + c.name,
      '[All classes](README.md) · [Feature reference](' + details + ') · ' + navigation,
      g.play,
      '**' + g.path + ' • Level ' + path[0].level + '.** ' + g.specialty,
      '## Starting character',
      table(['Base class', 'Statistics and proficiencies'], [
        ['Hit Dice', '1d' + c.hitDie + ' per ' + c.name.toLowerCase() + ' level'],
        ['Starting HP', c.hitDie + ' + CON modifier'],
        ['Later HP per level', '1d' + c.hitDie + ' or ' + (c.hitDie / 2 + 1) + ', plus CON modifier'],
        ['Saving throws', saves],
        ['Armor', trained('Armor') + (slug === 'druid' ? ' (no metal armor or shields)' : '')],
        ['Weapons', trained('Weapons')],
        ['Tools', tools],
        ['Skills', skills]
      ]),
      '### Starting equipment',
      'Add this equipment to your background gear. Pick one option on each numbered line.',
      ...(fixed.length ? ['**Included** · ' + fixed.join(', ')] : []),
      rows(c.startingEquipmentOptions.map((o,i) => (i + 1) + '. ' + o.description.replace(/^([a-z])/, a => a.toUpperCase()))),
      '## Progression',
      'PB is the proficiency bonus for a single-class character. Each feature links to its rules. Read the subclass column alongside the base class.',
      table(['Level', 'PB', 'Class features', g.path, ...g.columns], base.map(r => {
        const branch = path.find(p => p.level === r.level)
        const extra = slug === 'paladin' && r.level === 18 ? 'Aura of Devotion reaches 30 ft' : links(branch?.features ?? [])
        return [r.level, '+' + r.profBonus, links(r.features), extra, ...g.values(r.classSpecific, r.level).map(v => v === 0 ? '—' : v)]
      }))
    ]
    if (caster) {
      const pact = slug === 'warlock'
      page.push('## ' + (pact ? 'Pact Magic' : 'Spellcasting'),
        '[Class spell list](' + details + '#spell-list)' + (sub.spells?.length ? ' · [Subclass spells](' + details + '#subclass-spells)' : '') + ' · [Casting rules](../../rules/spellcasting.md)',
        'Casting starts at level ' + caster.level + '. Your spell attack bonus equals PB + ' + casting + ' modifier. Your spell save DC equals 8 + that bonus.',
        g.casting,
        ...(pact ? [] : ['L1 and higher columns give slot counts by spell level. Expended slots return on a long rest.']),
        castingTable(base, pact))
    }
    page.push('## Multiclassing',
      'The prerequisite for this class is **' + requirements + '**. Meet the prerequisites of both your current and new classes.',
      gained.length ? 'Adding this class later grants proficiency with ' + new Intl.ListFormat('en').format(gained) + '.' : 'Adding this class later grants no new starting proficiencies.',
      '[Advancement rules](../../rules/quick-reference.md#advance-a-character) · [Level data](../levels/' + slug + '.json) · [Feature data](../features/' + slug + '.json)')
    doc('characters/classes/' + slug + '.md', page.join('\n\n'))
  }
  doc('characters/classes/README.md', [
    '# Classes • 2014',
    navigation,
    'Choose a class for starting gear, proficiencies, resources, linked features and level 1–20 progression. Each guide includes the subclass from SRD 5.1. The number in parentheses is the class level at which you select it.',
    table(['Class', 'Focus', 'Hit Die', 'Saves', 'Casting ability', 'Subclass (level)', 'Multiclass requirement'], index),
    'The multiclass column applies only when using the optional multiclass rules. For a new single-class character, use the starting proficiencies on the class page.',
    '[Class data](../classes.json) · [Subclass data](../subclasses.json) · [Spellbook](../../spells/README.md)'
  ].join('\n\n'))
}
