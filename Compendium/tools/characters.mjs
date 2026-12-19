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
}
