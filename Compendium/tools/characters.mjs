// Adapt the 2014 transcription to the SRD 5.1 character tables, pp. 3–59.
// Only the rules belong in these options. No campaign population or lore is implied.
export function refineCharacters(type, records) {
  const get = slug => records.find(r => r.id === type + '.' + slug)
  if (type === 'race') {
    for (const race of records) {
      delete race.alignment
      race.languageDesc = race.languageDesc.split('. ')[0].replace(/\.?$/, '.')
    }
    get('dwarf').heavyArmorSpeedPenalty = false
  }
  if (type === 'subrace') {
    for (const option of records) delete option.description
  }
  if (type === 'trait') {
    const fix = (slug, from, to) => {
      const lines = get(slug).description
      lines[0] = lines[0].replace(from, to)
    }
    fix('high-elf-cantrip', 'choice form', 'choice from')
    fix('brave', 'saving throw against', 'saving throws against')
    fix('relentless-endurance', 'instead. you', 'instead. You')
    get('high-elf-cantrip').traitSpecific.spellcastingAbility = 'ability.int'
    get('infernal-legacy').traitSpecific = {
      spellcastingAbility: 'ability.cha',
      spells: [
        { characterLevel: 1, spell: 'spell.thaumaturgy', castLevel: 0, usage: 'at will' },
        { characterLevel: 3, spell: 'spell.hellish-rebuke', castLevel: 2, usage: 'once per long rest' },
        { characterLevel: 5, spell: 'spell.darkness', castLevel: 2, usage: 'once per long rest' }
      ]
    }
    for (const t of records) {
      const breath = t.traitSpecific?.breathWeapon
      if (!breath) continue
      if (breath.areaOfEffect.type === 'line') breath.areaOfEffect.widthFt = 5
      breath.dc.sourceAbility = 'ability.con'
      breath.usage.recharge = ['short rest', 'long rest']
      // The ancestry's damage type is also the type of the Damage Resistance trait.
      t.damageResistances = [t.traitSpecific.damageType]
    }
  }
  if (type === 'class') {
    get('druid').armorRestriction = 'Druids will not wear metal armor or use metal shields.'
    get('druid').spellcasting.info.find(t => t.name === 'Spellcasting Focus').description =
      ['You can use a druidic focus for your druid spells.']
    get('ranger').startingEquipment.push({ equipment: 'gear.quiver', quantity: 1 })
    const bow = get('rogue').startingEquipmentOptions[1].from.options[0]
    bow.items.push({optionType: 'counted_reference', count: 1, of: 'gear.quiver'})
  }
  if (type === 'subclass') {
    // Keep the mechanical scope of each choice separate from its original flavor text.
    const summaries = {
      berserker: 'While raging, use Frenzy for bonus attacks at the cost of exhaustion.',
      lore: 'Gain skill proficiencies, Cutting Words and early access to spells from other classes.',
      life: 'Gain heavy armor proficiency and improve healing spells.',
      land: 'Gain an extra cantrip, recover spell slots and add terrain-specific circle spells.',
      champion: 'Expand your critical hit range and learn a second fighting style.',
      'open-hand': 'Add control effects to Flurry of Blows and gain self-healing.',
      devotion: 'Gain oath spells, Sacred Weapon and Turn the Unholy.',
      hunter: 'Select offensive and defensive techniques at four class levels.',
      thief: 'Use Fast Hands for additional bonus action options and gain climbing benefits.',
      draconic: 'Choose a dragon damage type and gain extra hit points and an unarmored AC formula.',
      fiend: 'Expand spell choices and gain temporary hit points when you reduce a hostile creature to 0 HP.',
      evocation: 'Reduce evocation transcription costs and shield chosen creatures from evocation spells.'
    }
    for (const [slug, summary] of Object.entries(summaries)) get(slug).description = [summary]
  }
  if (type === 'level') {
    Object.assign(get('barbarian-20').classSpecific, {rageCount: null, unlimitedRages: true})
    get('druid-7').classSpecific.wildShapeMaxCr = 0.5
    get('sorcerer-16').classSpecific.metamagicKnown = 3
    get('warlock-4').classSpecific.invocationsKnown = 2
    get('warlock-6').classSpecific.invocationsKnown = 3
    for (const r of records.filter(r => r.class === 'class.rogue' && !r.subclass)) {
      r.abilityScoreBonuses = [4, 8, 10, 12, 16, 19].filter(n => n <= r.level).length
    }
    get('land-2').features.unshift('feature.circle-of-the-land')
    for (const [i, level] of [3,5,7,9].entries()) {
      records.push({
        id: 'level.land-' + level, name: 'Land ' + level, level,
        features: ['feature.circle-spells-' + (i + 1)], class: 'class.druid', subclass: 'subclass.land'
      })
    }
  }
  if (type === 'feature') {
    for (const f of records.filter(r => r.id.startsWith('feature.divine-domain'))) {
      f.description[0] = 'Choose a Divine Domain at level 1. The Life Domain is the option included in SRD 5.1.'
    }
    get('frenzy').description[0] = get('frenzy').description[0].replace(' (as described in appendix A)', '')
    for (const f of records.filter(r => r.parent === 'feature.eldritch-invocations')) {
      // A boon cannot be selected until warlock level 3.
      if (f.prerequisites.some(p => p.feature?.startsWith('feature.pact-of-'))) f.level = Math.max(f.level, 3)
    }
    get('metamagic-twinned-spell').parent = 'feature.metamagic-1'
    get('circle-of-the-land').description = ['Gain a bonus cantrip and Natural Recovery at level 2. Your terrain determines your circle spells starting at level 3.']
    for (const f of records.filter(r => r.parent === 'feature.circle-of-the-land')) {
      f.description = ['Use the ' + f.name.split(': ')[1] + ' spell list for Circle Spells at levels 3, 5, 7 and 9.']
    }
  }
  if (type === 'feature' || type === 'trait') addUsage(records, type === 'feature' ? featureUsage : traitUsage)
}

// Structured activation, limited uses and pools, only where the SRD 5.1 text states them.
// The description stays the authority. Every entry is checked against its record's text below.
//   activation  TimeAmount: action, bonus-action or reaction the feature itself costs.
//   uses        { count } or { countFrom, multiplier?, plus?, minimum? } and recharge. countFrom is a classSpecific
//               column of the class level table, an ability modifier (ability.cha) or classLevel.
//               recharge: short-rest (a short or long rest restores all uses), long-rest, day (once per day).
//   resource    A spendable pool (ki, sorcery points, Lay on Hands): uses fields plus unit.
//   spends      { feature, amount? } the pool or uses another feature provides. No amount when it varies.
//   usesChange  { features, recharge?, unlimited? } this later feature changes the uses of those features.
// Repeated versions of a feature (bardic-inspiration-d6 … -d12) carry the same fields; spends and usesChange
// point at the first version or list all of them.
const action = {amount: 1, unit: 'action'}
const bonus = {amount: 1, unit: 'bonus-action'}
const reaction = {amount: 1, unit: 'reaction'}
const once = recharge => ({count: 1, recharge})
const bardic = ['d6', 'd8', 'd10', 'd12'].map(die => 'bardic-inspiration-' + die)
const wildShape = ['cr-1-4-or-below-no-flying-or-swim-speed', 'cr-1-2-or-below-no-flying-speed', 'cr-1-or-below']
  .map(tier => 'wild-shape-' + tier)
const spend = (pool, amount) => ({feature: 'feature.' + pool, ...(amount ? {amount} : {})})
const ki = amount => spend('ki', amount)
const sorcery = amount => spend('font-of-magic', amount)
const featureUsage = {
  // Barbarian
  rage: {activation: bonus, uses: {countFrom: 'rageCount', recharge: 'long-rest'}},
  'intimidating-presence': {activation: action},
  retaliation: {activation: reaction},
  // Bard
  ...Object.fromEntries(bardic.map(slug => [slug,
    {activation: bonus, uses: {countFrom: 'ability.cha', minimum: 1, recharge: 'long-rest'}}])),
  'cutting-words': {activation: reaction, spends: spend(bardic[0], 1)},
  'font-of-inspiration': {usesChange: {features: bardic.map(slug => 'feature.' + slug), recharge: 'short-rest'}},
  countercharm: {activation: action},
  'peerless-skill': {spends: spend(bardic[0], 1)},
  // Cleric
  ...Object.fromEntries(['1', '2', '3'].map(n => ['channel-divinity-' + n + '-rest',
    {uses: {countFrom: 'channelDivinityCharges', recharge: 'short-rest'}}])),
  'channel-divinity-turn-undead': {activation: action, spends: spend('channel-divinity-1-rest', 1)},
  'channel-divinity-preserve-life': {activation: action, spends: spend('channel-divinity-1-rest', 1)},
  'divine-intervention': {activation: action},
  // Druid
  ...Object.fromEntries(wildShape.map(slug => [slug, {activation: action, uses: {count: 2, recharge: 'short-rest'}}])),
  'natural-recovery': {uses: once('long-rest')},
  archdruid: {usesChange: {features: wildShape.map(slug => 'feature.' + slug), unlimited: true}},
  // Fighter
  'fighter-fighting-style-protection': {activation: reaction},
  'second-wind': {activation: bonus, uses: once('short-rest')},
  'action-surge-1-use': {uses: {countFrom: 'actionSurges', recharge: 'short-rest'}},
  'action-surge-2-uses': {uses: {countFrom: 'actionSurges', recharge: 'short-rest'}},
  ...Object.fromEntries(['1-use', '2-uses', '3-uses'].map(n => ['indomitable-' + n,
    {uses: {countFrom: 'indomitableUses', recharge: 'long-rest'}}])),
  // Monk
  ki: {resource: {unit: 'ki-point', countFrom: 'kiPoints', recharge: 'short-rest'}},
  'flurry-of-blows': {activation: bonus, spends: ki(1)},
  'patient-defense': {activation: bonus, spends: ki(1)},
  'step-of-the-wind': {activation: bonus, spends: ki(1)},
  'deflect-missiles': {activation: reaction},
  'slow-fall': {activation: reaction},
  'stunning-strike': {spends: ki(1)},
  'wholeness-of-body': {activation: action, uses: once('long-rest')},
  'stillness-of-mind': {activation: action},
  'diamond-soul': {spends: ki(1)},
  'quivering-palm': {spends: ki(3)},
  'empty-body': {activation: action, spends: ki()},
  // Paladin
  'divine-sense': {activation: action, uses: {countFrom: 'ability.cha', plus: 1, recharge: 'long-rest'}},
  'lay-on-hands': {activation: action,
    resource: {unit: 'hit-point', countFrom: 'classLevel', multiplier: 5, recharge: 'long-rest'}},
  'fighting-style-protection': {activation: reaction},
  'channel-divinity': {uses: once('short-rest')},
  'channel-divinity-sacred-weapon': {activation: action, spends: spend('channel-divinity', 1)},
  'channel-divinity-turn-the-unholy': {activation: action, spends: spend('channel-divinity', 1)},
  'cleansing-touch': {activation: action, uses: {countFrom: 'ability.cha', minimum: 1, recharge: 'long-rest'}},
  'holy-nimbus': {activation: action},
  // Ranger
  'hunters-prey-giant-killer': {activation: reaction},
  'primeval-awareness': {activation: action},
  'multiattack-volley': {activation: action},
  'multiattack-whirlwind-attack': {activation: action},
  vanish: {activation: bonus},
  'superior-hunters-defense-stand-against-the-tide': {activation: reaction},
  'superior-hunters-defense-uncanny-dodge': {activation: reaction},
  // Rogue
  'cunning-action': {activation: bonus},
  'fast-hands': {activation: bonus},
  'uncanny-dodge': {activation: reaction},
  'stroke-of-luck': {uses: once('short-rest')},
  // Sorcerer
  'font-of-magic': {resource: {unit: 'sorcery-point', countFrom: 'sorceryPoints', recharge: 'long-rest'}},
  'flexible-casting-creating-spell-slots': {activation: bonus, spends: sorcery()},
  'flexible-casting-converting-spell-slot': {activation: bonus},
  ...Object.fromEntries([['careful', 1], ['distant', 1], ['empowered', 1], ['extended', 1], ['heightened', 3],
    ['quickened', 2], ['subtle', 1], ['twinned']].map(([name, cost]) => ['metamagic-' + name + '-spell',
    {spends: sorcery(cost)}])),
  'dragon-wings': {activation: bonus},
  'draconic-presence': {activation: action, spends: sorcery(5)},
  // Warlock
  ...Object.fromEntries(['thief-of-five-fates', 'mire-the-mind', 'sign-of-ill-omen', 'bewitching-whispers',
    'dreadful-word', 'sculptor-of-flesh', 'minions-of-chaos'].map(name => ['eldritch-invocation-' + name,
    {uses: once('long-rest')}])),
  'eldritch-invocation-gaze-of-two-minds': {activation: action},
  'eldritch-invocation-one-with-shadows': {activation: action},
  'pact-of-the-blade': {activation: action},
  'dark-ones-own-luck': {uses: once('short-rest')},
  ...Object.fromEntries(['6th', '7th', '8th', '9th'].map(n => ['mystic-arcanum-' + n + '-level',
    {uses: once('long-rest')}])),
  'hurl-through-hell': {uses: once('long-rest')},
  'eldritch-master': {uses: once('long-rest')},
  // Wizard
  'arcane-recovery': {uses: once('day')}
}
const traitUsage = {
  darkvision: {darkvisionFt: 60},
  'dwarven-resilience': {damageResistances: ['damage.poison'], saveAdvantages: [{against: 'poison'}]},
  'fey-ancestry': {saveAdvantages: [{against: 'condition.charmed'}]},
  brave: {saveAdvantages: [{against: 'condition.frightened'}]},
  'gnome-cunning': {saveAdvantages: [{abilities: ['ability.int', 'ability.wis', 'ability.cha'], against: 'magic'}]},
  'breath-weapon': {activation: action},
  'relentless-endurance': {uses: once('long-rest')},
  'hellish-resistance': {damageResistances: ['damage.fire']}
}

// The words each structured value must match in the record's own text.
const evidence = {
  action: /(use your|as an|requires you to use your) action/i, 'bonus-action': /bonus action/i,
  reaction: /your reaction/i, 'short-rest': /short or long rest|short rest/i, 'long-rest': /long rest/i,
  day: /once per day/i, 'ability.cha': /charisma modifier/i, kiPoints: /ki points column/i,
  sorceryPoints: /sorcery points column/i, classLevel: /paladin level x 5/i
}
function addUsage(records, table) {
  const kind = records[0].id.split('.')[0]
  for (const [slug, fields] of Object.entries(table)) {
    const r = records.find(x => x.id === kind + '.' + slug)
    if (!r) throw Error('No ' + kind + '.' + slug)
    const text = r.name + '\n' + r.description.join('\n')
    const expect = (ok, what) => { if (!ok) throw Error(r.id + ': text does not support ' + what) }
    if (fields.activation) expect(evidence[fields.activation.unit].test(text), fields.activation.unit)
    for (const u of [fields.uses, fields.resource].filter(Boolean)) {
      expect(evidence[u.recharge].test(text), u.recharge)
      if (u.recharge === 'long-rest') expect(!/short or long rest/i.test(text), 'long-rest only')
      if (evidence[u.countFrom]) expect(evidence[u.countFrom].test(text), u.countFrom)
      if (u.count === 2) expect(/twice/.test(text), 'count 2')
      if (u.minimum === 1) expect(/minimum of once/.test(text), 'minimum')
      if (u.plus === 1) expect(/1 \+ your/.test(text), 'plus')
    }
    if (fields.spends) {
      const slug = fields.spends.feature.slice(8)
      const pool = records.find(x => x.id === fields.spends.feature)
      const word = {ki: 'ki point', 'font-of-magic': 'sorcery point'}[slug] ?? pool.name.split(' (')[0]
      expect(text.toLowerCase().includes(word.toLowerCase()), 'spending ' + pool.id)
      // One use of a uses-limited feature, or the stated number of points from a pool.
      if (table[slug].uses) expect(fields.spends.amount === 1, 'one use')
      else if (fields.spends.amount) expect(new RegExp(fields.spends.amount + ' ' + word, 'i').test(text), 'amount')
    }
    if (fields.usesChange) {
      const {recharge, unlimited} = fields.usesChange
      expect(recharge ? evidence[recharge].test(text) : unlimited && /unlimited number of times/.test(text), 'usesChange')
    }
    if (fields.darkvisionFt) expect(text.includes(fields.darkvisionFt + ' feet'), 'darkvisionFt')
    for (const id of fields.damageResistances ?? []) expect(text.includes('resistance') && text.includes(id.slice(7)), id)
    Object.assign(r, fields)
  }
}
