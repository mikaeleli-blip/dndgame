// SRD 5.1 monsters as stat block data next to their text. See ../SOURCES.md.
import assert from 'node:assert/strict'

// Challenge ratings up to this one are built: 30 is the whole SRD bestiary.
const MAX_CR = 30

const fractions = { 0.125: '1/8', 0.25: '1/4', 0.5: '1/2' }
const crText = cr => fractions[cr] ?? String(cr)
const crFile = cr => 'cr-' + crText(cr).replace('/', '-')
const xpByCr = {
  0.125: 25, 0.25: 50, 0.5: 100, 1: 200, 2: 450, 3: 700, 4: 1100, 5: 1800, 6: 2300, 7: 2900, 8: 3900, 9: 5000,
  10: 5900, 11: 7200, 12: 8400, 13: 10000, 14: 11500, 15: 13000, 16: 15000, 17: 18000, 18: 20000, 19: 22000,
  20: 25000, 21: 33000, 22: 41000, 23: 50000, 24: 62000, 25: 75000, 26: 90000, 27: 105000, 28: 120000, 29: 135000,
  30: 155000
}

// Differences from the pinned transcription, checked against SRD 5.1.
const corrections = {
  // Condition immunities: the transcript repeats "blinded" where the SRD has "deafened".
  shrieker: { conditionImmunities: ['blinded', 'deafened', 'frightened'] },
  'violet-fungus': { conditionImmunities: ['blinded', 'deafened', 'frightened'] },
  'flying-sword': {
    conditionImmunities: ['blinded', 'charmed', 'deafened', 'frightened', 'paralyzed', 'petrified', 'poisoned']
  },
  'ochre-jelly': { conditionImmunities: ['blinded', 'charmed', 'deafened', 'exhaustion', 'frightened', 'prone'] },
  'rug-of-smothering': {
    conditionImmunities: ['blinded', 'charmed', 'deafened', 'frightened', 'paralyzed', 'petrified', 'poisoned']
  },
  // (conditionalParts: see the multiattack corrections below)
  'shambling-mound': { conditionImmunities: ['blinded', 'deafened', 'exhaustion'], conditionalParts: ['Engulf'] },
  // "One with its bite and two with its claws": the action is Claw; the transcript's multiattack says Claws.
  'dragon-turtle': { multiattackNames: { Claws: 'Claw' } },
  // "If it has a shortsword drawn, it can also make a shortsword attack": one, where the transcript has two.
  veteran: {
    multiattack: { attacks: [{ action: 'Longsword', count: 2 }, { action: 'Shortsword', count: 1 }] },
    conditionalParts: ['Shortsword']
  },
  // A part that depends on something ("if it has a shortsword drawn", "if that attack hits", "if both attacks hit"):
  // the multiattack offers the sets with and without it.
  'half-red-dragon-veteran': { conditionalParts: ['Shortsword'] },
  grick: { conditionalParts: ['Beak'] },
  // "In hybrid form, it can attack like a bear or a humanoid": two claws or two greataxes. The transcript adds a mix.
  'werebear-hybrid': { multiattack: { options: [[{ action: 'Claw', count: 2 }], [{ action: 'Greataxe', count: 2 }]] } },
  // "Two attacks, either with its claws or its glaive": two of one kind. The transcript adds a mix.
  oni: { multiattack: { options: [[{ action: 'Glaive', count: 2 }], [{ action: 'Claw', count: 2 }]] } },
  // "It can use Hurl Flame in place of any melee attack": one or several is not clear, so the text decides.
  'horned-devil': { multiattack: 'text' },
  // SRD 5.1 names it "Multiattack (Vampire Form Only)"; the transcript drops the form.
  'vampire-vampire': { forms: { Multiattack: ['vampire'] } },
  // Dancing Lights is a cantrip. The transcript lists it at level 1; spell levels come from the compendium's spells.
  drider: { spellLevels: { 'dancing-lights': 0 } },
  // Armor Class 15 (natural armor, shield). The transcript splits it into 13 natural and 15 with a shield.
  lizardfolk: { armorClass: [{ value: 15, type: 'natural', armorIds: ['gear.shield'] }] },
  // Armor Class 17 (natural armor, shield). The transcript splits it into 15 natural and 17 with a shield.
  azer: { armorClass: [{ value: 17, type: 'natural', armorIds: ['gear.shield'] }] },
  // Swarm of Insects: the variants share its condition immunities, grappled among them.
  'swarm-of-spiders': {
    conditionImmunities: ['charmed', 'frightened', 'grappled', 'paralyzed', 'petrified', 'prone', 'restrained', 'stunned']
  },
  // Skills the transcript leaves out. Passive Perception 13 and 15 include them.
  'black-bear': { skills: [{ skillId: 'skill.perception', bonus: 3 }] },
  'swarm-of-ravens': { skills: [{ skillId: 'skill.perception', bonus: 5 }] },
  // Passive Perception is 10 + Perception: 13 with Perception +3, 10 for the spider (no Perception, Wisdom 10).
  'blink-dog': { passivePerception: 13 },
  spider: { passivePerception: 10 },
  // Spelling as in SRD 5.1.
  lemure: { languages: "understands Infernal but can't speak" },
  quasit: { rename: { 'Claw (Bite in Beast Form)': 'Claws (Bite in Beast Form)' } },
  // XP follows the challenge rating (Challenge 1/4 is 50 XP, 1/2 is 100 XP, 1 is 200 XP).
  'brass-dragon-wyrmling': { xp: 200 },
  'deep-gnome-svirfneblin': { xp: 100 },
  dretch: { xp: 50 },
  'riding-horse': { xp: 50 }
}

// Text fixes: [before, after] in a trait or action, typos of the SRD or the transcript.
const vampireText = [['in sun light or', 'in sunlight or'], ["the vampire's bit attack", "the vampire's bite attack"]]
const edits = {
  acolyte: [['has following cleric spells', 'has the following cleric spells']],
  // SRD 5.1 prints "13 (4d6)"; the average of 4d6 is 14, as for the other 4d6 rolls.
  assassin: [['an extra 13 (4d6) damage', 'an extra 14 (4d6) damage']],
  'brass-dragon-wyrmling': [['in an 20-foot line', 'in a 20-foot line']],
  'copper-dragon-wyrmling': [['in an 20-foot line', 'in a 20-foot line']],
  'young-copper-dragon': [['in an 40-foot line', 'in a 40-foot line']],
  'adult-brass-dragon': [['in an 60-foot line', 'in a 60-foot line']],
  'adult-copper-dragon': [['in an 60-foot line', 'in a 60-foot line']],
  'ancient-brass-dragon': [['in an 90-foot line', 'in a 90-foot line']],
  'ancient-copper-dragon': [['in an 90-foot line', 'in a 90-foot line']],
  dryad: [['must be large or bigger', 'must be Large or bigger']],
  'giant-rat-diseased': [['Hit: 3 (1d4 + 2)', 'Hit: 4 (1d4 + 2)']], // the average of 1d4 + 2, as for the Giant Rat
  harpy: [['the harpy, the must move', 'the harpy, it must move']],
  imp: [['must make on a DC 11', 'must make a DC 11']],
  // The transcript runs the lamia's spell list into one line.
  lamia: [['requiring no material components. At will: disguise self (any humanoid form), major image 3/day each: charm ' +
    'person, mirror image, scrying, suggestion 1/day: geas', 'requiring no material components:\nAt will: disguise self ' +
    '(any humanoid form), major image\n3/day each: charm person, mirror image, scrying, suggestion\n1/day: geas']],
  // SRD 5.1: +17 to hit (Strength +10, proficiency +7), as the damage bonus shows. The transcript has +7.
  kraken: [['Melee Weapon Attack: +7 to hit, reach 5 ft.', 'Melee Weapon Attack: +17 to hit, reach 5 ft.'],
    ['Melee Weapon Attack: +7 to hit, reach 30 ft.', 'Melee Weapon Attack: +17 to hit, reach 30 ft.']],
  'rust-monster': [['its takes a permanent', 'it takes a permanent']],
  'vampire-vampire': vampireText,
  'vampire-bat': vampireText,
  'vampire-mist': vampireText.slice(0, 1)
}

// The transcript writes "nonmagical weapons"; SRD 5.1 has "nonmagical attacks".
const modifierText = text => text.replace('from nonmagical weapons', 'from nonmagical attacks')

// Punctuation the transcript drops or doubles: "10 ft..", "true form .", a missing final period.
function punctuate(text, list) {
  const fixed = text.replaceAll('ft..', 'ft.').replaceAll(' .', '.')
  return list || /[.:)]$/.test(fixed) ? fixed : fixed + '.'
}

const abilityIds = { strength: 'str', dexterity: 'dex', constitution: 'con', intelligence: 'int', wisdom: 'wis', charisma: 'cha' }
const abilityNames = Object.fromEntries(Object.entries(abilityIds).map(([name, id]) => [id, name]))
const capital = s => s.replace(/^./, c => c.toUpperCase())
const nonEmpty = list => list?.length ? list : undefined
const feet = text => {
  const m = text.match(/^(\d+) ft\./)
  if (!m) throw Error('Unknown distance ' + text)
  return Number(m[1])
}

// ---------- Damage, saves and areas from the text ----------

const DICE = String.raw`\d+d\d+(?: [+-] \d+)?`
const DAMAGE = new RegExp(String.raw`^(\d+)(?: \((${DICE})\))? ([a-z]+) damage`)
const ATTACK = new RegExp(String.raw`^(Melee or Ranged|Melee|Ranged) (Weapon|Spell) Attack: ([+-]\d+) to hit(?: \([^)]*\))?, ` +
  String.raw`(?:reach (\d+) ft\.)?(?: or )?(?:range (\d+)(?:/(\d+))? ft\.)?, ([^.]+)\. Hit: `)
const SAVE = /DC (\d+) (Strength|Dexterity|Constitution|Intelligence|Wisdom|Charisma) saving throw/g
const EXTRA = new RegExp(String.raw`\bextra (\d+) \((${DICE})\)(?: ([a-z]+))? damage`)

function average(dice) {
  const m = dice.match(/^(?:(\d+)d(\d+))?([+-]?\d+)?$/)
  return Math.floor((m[1] ? m[1] * (Number(m[2]) + 1) / 2 : 0) + Number(m[3] ?? 0))
}

function damageRow(avg, dice, type, ctx) {
  const row = { dice: dice ? dice.replaceAll(' ', '') : avg, average: Number(avg) }
  assert.equal(row.average, average(row.dice), ctx + ': average of ' + row.dice)
  if (type) {
    assert(ctx.refs.has('damage.' + type), ctx + ': damage type ' + type)
    row.typeId = 'damage.' + type
  }
  return row
}

// "5 (1d6 + 2) piercing damage plus 7 (2d6) poison damage" at the start of the text.
function damageList(text, ctx) {
  const list = []
  let rest = text
  for (;;) {
    const m = rest.match(DAMAGE)
    if (!m || !ctx.refs.has('damage.' + m[3])) break
    list.push(damageRow(m[1], m[2], m[3], ctx))
    rest = rest.slice(m[0].length)
    const plus = rest.match(/^,? plus /)
    if (!plus || !DAMAGE.test(rest.slice(plus[0].length))) break
    rest = rest.slice(plus[0].length)
  }
  return { list, rest }
}

// The text after "Hit: ": damage, then "or ..." for the second roll (two hands, at range, enlarged, a weakened swarm).
function hit(text, ctx) {
  const { list, rest } = damageList(text, ctx)
  if (!list.length) return { rest: text }
  const or = rest.match(/^(?: in melee)?,? or /)
  if (or) {
    const second = damageList(rest.slice(or[0].length), ctx)
    if (second.list.length) {
      // "..., or 13 (2d8 + 4) piercing damage if used with two hands to make a melee attack, plus 3 (1d6) fire damage":
      // the added damage goes with either roll.
      const plus = second.rest.match(/^ if used with two hands(?: to make a melee attack)?, plus /)
      const added = plus && damageList(second.rest.slice(plus[0].length), ctx)
      if (added?.list.length) {
        return { damage: [...list, ...added.list], alternativeDamage: [...second.list, ...added.list], rest: added.rest }
      }
      return { damage: list, alternativeDamage: second.list, rest: second.rest }
    }
  }
  return { damage: list, rest }
}

// The creature's own saving throw ("the worm must succeed on a DC 21 Constitution saving throw ... or regurgitate",
// "the giant can, with a successful DC 10 Dexterity saving throw, catch the missile") is not one its targets make.
const sentenceAt = (text, index) => text.slice(text.lastIndexOf('. ', index) + 1, (text.indexOf('. ', index) + 1 || text.length + 1) - 1)
const ownSave = sentence => /\bregurgitate\b|\bcan, with a successful DC\b/.test(sentence)

function save(text, ctx) {
  const found = [...text.matchAll(SAVE)].filter(m => !ownSave(sentenceAt(text, m.index)))
  if (new Set(found.map(m => m[1] + m[2])).size !== 1) {
    if (found.length) ctx.textOnly.push(ctx + ': more than one save')
    return undefined
  }
  const [m] = found
  const row = { abilityId: 'ability.' + abilityIds[m[2].toLowerCase()], dc: Number(m[1]), onSuccess: 'none' }
  const after = text.slice(m.index + m[0].length)
  const failed = after.match(/^(?: against [^,.]+)?, taking /)
  const or = after.match(/^ or take /)
  // "... saving throw. On a failure, a target takes 13 (2d8 + 4) bludgeoning damage."
  const onFailure = after.match(/^\. On a fail(?:ure|ed save), (?:a|the) (?:creature|target) takes /)
  if (failed) {
    const { list, rest } = damageList(after.slice(failed[0].length), ctx)
    assert(list.length && rest.startsWith(' on a failed save'), ctx + ': save damage')
    row.damage = list
    if (rest.startsWith(' on a failed save, or half as much damage on a successful one')) row.onSuccess = 'half'
    else {
      row.onSuccess = 'other'
      ctx.textOnly.push(ctx + ': save success described in the text')
    }
  } else if (or || onFailure) {
    const { list } = damageList(after.slice((or ?? onFailure)[0].length), ctx)
    if (list.length) row.damage = list
    // "On a successful save, the target takes half the bludgeoning damage and isn't stunned."
    if (list.length && /\bOn a successful save, the (?:creature|target) takes (?:only )?half the (?:[a-z]+ )?damage\b/.test(after)) {
      row.onSuccess = 'half'
    }
  }
  return row
}

function area(text) {
  const t = text.replace(/(?:bright|dim) light in an? \d+-foot radius/g, '')
  const found = [
    ...[...t.matchAll(/(\d+)-foot line that is (\d+) (?:feet|ft\.) wide/g)].map(m => ({ type: 'line', size: +m[1], widthFt: +m[2] })),
    // "a line of lightning that is 20 ft. long and 5 ft. wide"
    ...[...t.matchAll(/\ba line of [a-z]+ that is (\d+) (?:feet|ft\.) long and (\d+) (?:feet|ft\.) wide/g)]
      .map(m => ({ type: 'line', size: +m[1], widthFt: +m[2] })),
    ...[...t.matchAll(/(\d+)-foot cone/g)].map(m => ({ type: 'cone', size: +m[1] })),
    ...[...t.matchAll(/(\d+)-foot[- ]radius/g)].map(m => ({ type: 'sphere', size: +m[1] })),
    // "Each creature within 10 ft. of the dragon", "... it explodes, and each creature within 30 feet of it"
    ...[...t.matchAll(/\b(?:Each|Every|and each) [^.]*?\bwithin (\d+) (?:ft\.|feet) of (?:it|the [a-z]+)\b/g)]
      .map(m => ({ type: 'sphere', size: +m[1] }))
  ]
  return new Set(found.map(a => JSON.stringify(a))).size === 1 ? found[0] : undefined
}

function usage(u, ctx) {
  if (!u) return undefined
  if (u.type === 'recharge on roll') {
    assert.equal(u.dice, '1d6', String(ctx))
    return { type: 'recharge', rechargeOn: u.min_value }
  }
  if (u.type === 'per day') return { type: 'per-day', times: u.times }
  if (u.type === 'recharge after rest') return { type: 'per-rest', rest: u.rest_types.map(r => r + ' rest') }
  throw Error(ctx + ': usage ' + u.type)
}

// "Claw (Oni Form Only)", "Bite (Bat or Vampire Form Only)": the plain name and the forms, lower case, as written.
const FORM_ONLY = /^(.+) \(((?:\w+ or )*\w+) Form Only\)$/
function formOnly(name) {
  const m = name.match(FORM_ONLY)
  return m ? { name: m[1], forms: m[2].toLowerCase().split(' or ') } : { name }
}

function multiattack(a, ctx) {
  const part = p => {
    const count = Number(p.count)
    const name = ctx.multiattackNames?.[p.action_name] ?? formOnly(p.action_name).name
    let row
    if (ctx.actionNames.includes(name)) row = { action: ctx.rename?.[name] ?? name, count }
    else {
      // "Two attacks with its pincers and casts one spell": the part names the spellcasting trait.
      assert(ctx.castingNames.includes(name) && /\bcasts? (?:one|a) spell\b/.test(a.desc), ctx + ': multiattack names ' + name)
      row = { action: name, count, castSpell: true }
    }
    return Number.isInteger(count) ? row : undefined
  }
  if (a.multiattack_type === 'actions') {
    const attacks = a.actions.map(part)
    if (attacks.every(Boolean)) return { attacks }
  } else if (a.multiattack_type === 'action_options') {
    const options = a.action_options.from.options.map(o => o.option_type === 'multiple' ? o.items.map(part) : [part(o)])
    if (options.flat().every(Boolean)) return { options }
  } else return undefined
  ctx.textOnly.push(ctx + ': multiattack with a rolled number of attacks')
  return undefined
}

// Each set once (the transcript repeats the merrow's harpoon as a melee and a ranged option), and for each optional part
// the set without it too.
function optionalParts(ma, names, ctx) {
  const sets = ma.options ?? [ma.attacks]
  for (const name of names) assert(sets.flat().some(p => p.action === name), ctx + ': optional multiattack part ' + name)
  const out = []
  for (const set of sets) {
    out.push(set)
    const without = set.filter(p => !names.includes(p.action))
    if (names.length && without.length < set.length) out.push(without)
  }
  const unique = out.filter((set, i) => out.findIndex(s => JSON.stringify(s) === JSON.stringify(set)) === i)
  return unique.length === 1 ? { attacks: unique[0] } : { options: unique }
}

// Compare a structured field with what the transcript recorded. Damage the text gives as ongoing or conditional
// stays text only and is listed in the build output.
function sameDamage(source, mine, ctx) {
  const rows = source.flatMap(d => d.from ? d.from.options : [d])
  const have = mine.filter(Boolean).flat().map(d => d.dice + ' ' + d.typeId)
  for (const d of rows) {
    if (!have.includes(d.damage_dice.replaceAll(' ', '') + ' damage.' + d.damage_type.index))
      ctx.textOnly.push(ctx + ': transcript damage ' + d.damage_dice + ' ' + d.damage_type.index)
  }
}

function sameSave(dc, row, ctx) {
  if (!dc) return
  if (!row) return ctx.textOnly.push(ctx + ': transcript save DC ' + dc.dc_value)
  const theirs = ['ability.' + dc.dc_type.index, dc.dc_value, dc.success_type === 'half' ? 'half' : 'none']
  if (theirs.join() !== [row.abilityId, row.dc, row.onSuccess].join())
    ctx.differs.push(ctx + ': the text gives ' + [row.abilityId, row.dc, row.onSuccess] + ', the transcript ' + theirs)
}

// One trait, action, reaction or option. Structured fields only where the text is unambiguous.
function ability(a, ctx) {
  const cost = a.name.match(/ \(Costs (\d+) Actions\)$/)
  const row = { name: cost ? a.name.slice(0, cost.index) : a.name, forms: a.forms, description: a.desc }
  if (a.spellcasting) return row
  const text = a.desc
  const attack = text.match(ATTACK)
  let rest = text
  if (attack) {
    const [whole, reach, weapon, bonus, reachFt, normal, long, targets] = attack
    row.attack = {
      kind: reach.toLowerCase().replaceAll(' ', '-') + '-' + weapon.toLowerCase(),
      bonus: Number(bonus),
      reachFt: reachFt ? Number(reachFt) : undefined,
      // A single range (spell attacks) has no long range: both are that distance.
      rangeFt: normal ? { normal: Number(normal), long: Number(long ?? normal) } : undefined,
      targets
    }
    if (a.attack_bonus !== undefined && a.attack_bonus !== row.attack.bonus)
      ctx.differs.push(ctx + ': the text gives +' + row.attack.bonus + ', the transcript +' + a.attack_bonus)
    const h = hit(text.slice(whole.length), ctx)
    row.damage = h.damage
    row.alternativeDamage = h.alternativeDamage
    rest = h.rest
  } else if (/Attack: /.test(text)) {
    ctx.textOnly.push(ctx + ': unparsed attack')
  }
  if (a.options) {
    assert.equal(a.options.choose, 1, String(ctx))
    row.options = a.options.from.options.map(o => {
      const line = text.split('\n').find(l => l.startsWith(o.name + '. '))
      assert(line, ctx + ': option ' + o.name)
      const sub = { name: o.name, description: line.slice(o.name.length + 2) }
      const octx = Object.assign(Object.create(ctx), { toString: () => ctx + ' / ' + o.name })
      sub.save = save(sub.description, octx)
      sub.areaOfEffect = area(sub.description)
      sameSave(o.dc, sub.save, octx)
      sameDamage(o.damage ?? [], [sub.save?.damage], octx)
      return sub
    })
  } else {
    row.save = save(rest, ctx)
    if (!attack) {
      row.areaOfEffect = area(text)
      const extra = text.match(EXTRA)
      // "An extra 13 (3d8) poison damage on a hit (included in the attacks)": the attacks already carry it.
      if (extra && /\(included in the attacks?\)/.test(text)) ctx.textOnly.push(ctx + ': extra damage included in the attacks')
      else if (extra && (!extra[3] || ctx.refs.has('damage.' + extra[3]))) row.damage = [damageRow(extra[1], extra[2], extra[3], ctx)]
    }
    sameSave(a.dc, row.save, ctx)
  }
  row.usage = usage(a.usage, ctx)
  row.multiattack = multiattack(a, ctx)
  if (cost) row.cost = Number(cost[1])
  sameDamage(a.damage ?? [], [row.damage, row.alternativeDamage, row.save?.damage], ctx)
  return row
}

// The Spellcasting / Innate Spellcasting trait as data. Numbers come from the text; the transcript is checked.
function spellcasting(a, ctx) {
  const s = a.spellcasting
  const text = a.desc
  const number = pattern => text.match(pattern)?.[1]
  const abilityId = 'ability.' + s.ability.index
  assert(text.includes(capital(abilityNames[s.ability.index])), ctx + ': spellcasting ability')
  const saveDc = number(/spell save DC (\d+)/)
  const attackBonus = number(/([+-]\d+) to hit with spell attacks/)
  if (saveDc) assert.equal(Number(saveDc), s.dc, ctx + ': spell save DC')
  if (attackBonus) assert.equal(Number(attackBonus), s.modifier, ctx + ': spell attack bonus')
  const casterLevel = number(/(\d+)(?:st|nd|rd|th)-level spellcaster/)
  if (casterLevel) assert.equal(Number(casterLevel), s.level, ctx + ': caster level')
  const slots = s.slots && Object.fromEntries(Object.entries(s.slots).map(([level, n]) => [level, n]))
  for (const [level, n] of Object.entries(slots ?? {})) {
    assert(new RegExp(String.raw`\b${level}(?:st|nd|rd|th) level \(${n} slots?\)`).test(text), ctx + ': slots ' + level)
  }
  const innate = /^Innate Spellcasting/.test(a.name)
  const spells = s.spells.map(sp => {
    const index = sp.url.split('/').pop()
    const spell = ctx.spells.get('spell.' + index)
    assert(spell, ctx + ': no spell ' + index)
    assert.equal(spell.level, ctx.spellLevels?.[index] ?? sp.level, ctx + ': level of ' + index)
    assert(text.toLowerCase().includes(spell.name.toLowerCase()), ctx + ': text names ' + spell.name)
    const row = { spellId: spell.id, level: spell.level }
    if (sp.usage?.type === 'at will') row.atWill = true
    else if (sp.usage) row.usage = usage(sp.usage, ctx)
    else if (sp.level === 0 && /Cantrips \(at will\)/.test(text)) row.atWill = true
    return row
  })
  return {
    name: a.name, innate, abilityId,
    saveDc: saveDc && Number(saveDc), attackBonus: attackBonus && Number(attackBonus),
    casterLevel: casterLevel && Number(casterLevel),
    spellcastingClass: number(/following (\w+) spells/),
    slots, spells
  }
}

function armorClass(list, ctx) {
  return list.map(a => {
    const row = { value: a.value, type: a.type }
    if (a.armor) {
      // Armor before shield, as the stat block lists it.
      row.armorIds = a.armor.map(g => 'gear.' + g.index).sort((x, y) => (x === 'gear.shield') - (y === 'gear.shield'))
      for (const id of row.armorIds) assert(ctx.refs.has(id), ctx + ': no gear ' + id)
    }
    // "11 while prone" (the ankheg)
    const note = a.desc ?? (a.spell && 'with ' + a.spell.name.toLowerCase()) ?? (a.condition && 'while ' + a.condition.name.toLowerCase())
    if (note) row.note = note
    return row
  })
}

function damageModifiers(list, ctx) {
  const plain = []
  const rows = []
  for (const raw of list) {
    const text = modifierText(raw)
    if (ctx.refs.has('damage.' + text)) {
      plain.push('damage.' + text)
      continue
    }
    // The archmage's "damage from spells": any type, when a spell deals it.
    if (text === 'damage from spells') {
      rows.push({ typeIds: [], fromSpells: true })
      continue
    }
    const m = text.match(/^([a-z, ]+?) (from .+)$/)
    assert(m, ctx + ': damage modifier ' + text)
    const typeIds = m[1].split(/,? and |, /).map(t => 'damage.' + t)
    for (const id of typeIds) assert(ctx.refs.has(id), ctx + ': ' + id)
    rows.push({ typeIds, note: m[2] })
  }
  return nonEmpty([...(plain.length ? [{ typeIds: plain }] : []), ...rows])
}

function senses(source) {
  const row = {}
  for (const [key, value] of Object.entries(source)) {
    if (key === 'passive_perception') continue
    row[key + 'Ft'] = feet(value)
    if (/blind beyond this radius/.test(value)) row.blindBeyond = true
  }
  row.passivePerception = source.passive_perception
  return row
}

function monster(m, refs) {
  const key = m.index
  const fix = corrections[key] ?? {}
  const textOnly = refs.textOnly
  const ctx0 = {
    refs, spells: refs.spells, textOnly, differs: refs.differs, rename: fix.rename,
    multiattackNames: fix.multiattackNames, spellLevels: fix.spellLevels,
    actionNames: (m.actions ?? []).map(a => formOnly(a.name).name),
    castingNames: (m.special_abilities ?? []).filter(a => a.spellcasting).map(a => a.name)
  }
  // Forms an ability is limited to, from its name or from the multiattack that names it ("Unarmed Strike
  // (Vampire Form Only)"). The ability keeps the plain name; multiattacks refer to it by that name.
  const lists = { trait: m.special_abilities, action: m.actions, reaction: m.reactions, 'legendary action': m.legendary_actions }
  const forms = Object.fromEntries(Object.keys(lists).map(label => [label, new Map()]))
  const addForms = (label, name) => {
    const f = formOnly(name)
    if (!f.forms) return
    const known = forms[label].get(f.name)
    assert(!known || known.join() === f.forms.join(), key + ': forms of ' + f.name)
    forms[label].set(f.name, f.forms)
  }
  for (const [label, list] of Object.entries(lists)) for (const a of list ?? []) addForms(label, a.name)
  for (const [name, list] of Object.entries(fix.forms ?? {})) forms.action.set(name, list)
  for (const a of m.actions ?? []) {
    for (const p of [...a.actions ?? [], ...(a.action_options?.from.options ?? []).flatMap(o => o.items ?? [o])]) {
      addForms('action', p.action_name)
    }
  }
  const pending = [...(edits[key] ?? [])]
  const fixText = (a, label) => {
    let desc = a.desc
    for (const edit of edits[key] ?? []) {
      if (desc.includes(edit[0])) {
        desc = desc.replace(edit[0], edit[1])
        if (pending.includes(edit)) pending.splice(pending.indexOf(edit), 1)
      }
    }
    const name = formOnly(fix.rename?.[a.name] ?? a.name).name
    // The transcript starts a few texts with a space (the druid's Quarterstaff).
    return { ...a, name, forms: label && forms[label].get(name), desc: punctuate(desc.trimStart(), Boolean(a.spellcasting)) }
  }
  const abilities = (list, label) => nonEmpty((list ?? []).map(a => ability(fixText(a, label),
    Object.assign(Object.create(ctx0), { toString: () => key + ' ' + label + ' ' + a.name }))))
  const traits = abilities(m.special_abilities, 'trait')
  const actions = abilities(m.actions, 'action')
  const reactions = abilities(m.reactions, 'reaction')
  const legendaryActions = abilities(m.legendary_actions, 'legendary action')
  assert.equal(pending.length, 0, 'Stale text fix for ' + key)
  const multi = actions?.find(a => a.multiattack)
  if (fix.multiattack === 'text') {
    multi.multiattack = undefined
    textOnly.push(key + ' action Multiattack: unclear which attacks it replaces')
  } else if (fix.multiattack) {
    assert.notDeepEqual(multi.multiattack, fix.multiattack, 'Stale multiattack fix for ' + key)
    multi.multiattack = fix.multiattack
  }
  if (multi?.multiattack) {
    // A part the creature may skip ("can use its Frightful Presence", "uses Horror Nimbus if it can") or that depends on
    // something (fix.conditionalParts): the options are the sets with and without it.
    const optional = [...multi.description.matchAll(
      /\bcan use its ([A-Z][a-z]+(?: [A-Z][a-z]+)*)(?:\.| and )|\buses ([A-Z][a-z]+(?: [A-Z][a-z]+)*) if it can\b|\bif it can, uses its ([A-Z][a-z]+(?: [A-Z][a-z]+)*)\./g)]
      .map(m => m[1] ?? m[2] ?? m[3])
    multi.multiattack = optionalParts(multi.multiattack, [...optional, ...fix.conditionalParts ?? []], key)
  }
  for (const [label, map] of Object.entries(forms)) {
    const named = new Set((label === 'trait' ? traits : label === 'action' ? actions : label === 'reaction' ? reactions : legendaryActions)
      ?.map(a => a.name))
    for (const name of map.keys()) assert(named.has(name), key + ': forms for a missing ' + label + ' ' + name)
  }

  const casting = (m.special_abilities ?? []).filter(a => a.spellcasting).map(a =>
    spellcasting(fixText(a), Object.assign(Object.create(ctx0), { toString: () => key + ' ' + a.name })))
  for (const c of casting) {
    // "Innate Spellcasting (1/Day)": a single spell with no list of uses in the text.
    const trait = traits.find(t => t.name === c.name)
    if (c.innate && c.spells.length === 1 && c.spells[0].usage && !/at will|\/day/i.test(trait.description)) {
      trait.usage = c.spells[0].usage
    }
  }

  const swarm = m.type.match(/^swarm of (\w+) (\w+)s$/)
  const proficiencies = kind => nonEmpty(m.proficiencies
    .filter(p => p.proficiency.index.startsWith(kind))
    .map(p => ({ index: p.proficiency.index.slice(kind.length), bonus: p.value })))
  const skills = fix.skills ?? proficiencies('skill-')?.map(p => ({ skillId: 'skill.' + p.index, bonus: p.bonus }))
  for (const s of skills ?? []) assert(refs.has(s.skillId), key + ' ' + s.skillId)
  const conditions = (fix.conditionImmunities ?? m.condition_immunities.map(c => c.index))
  assert.equal(new Set(conditions).size, conditions.length, 'Repeated condition immunity in ' + key)
  const conditionIds = conditions.map(c => 'condition.' + c).sort()
  for (const id of conditionIds) assert(refs.has(id), key + ' ' + id)
  const ctx = Object.assign(Object.create(ctx0), { toString: () => key })
  const languages = fix.languages ?? (m.languages || '—')
  const xp = fix.xp ?? m.xp
  if (m.challenge_rating === 0) assert([0, 10].includes(xp), key + ' XP')
  else assert.equal(xp, xpByCr[m.challenge_rating], key + ' XP')
  assert.equal(m.proficiency_bonus, Math.max(2, 2 + Math.floor((Math.ceil(m.challenge_rating) - 1) / 4)), key)
  return {
    id: 'monster.' + key, name: m.name,
    size: m.size, type: swarm ? swarm[2] : m.type, subtype: m.subtype || undefined, swarmOf: swarm?.[1],
    alignment: m.alignment,
    armorClass: fix.armorClass ?? armorClass(m.armor_class, ctx),
    hitPoints: m.hit_points, hitDice: m.hit_dice, hitPointsRoll: m.hit_points_roll,
    speed: {
      walkFt: m.speed.walk ? feet(m.speed.walk) : 0,
      flyFt: m.speed.fly && feet(m.speed.fly), swimFt: m.speed.swim && feet(m.speed.swim),
      climbFt: m.speed.climb && feet(m.speed.climb), burrowFt: m.speed.burrow && feet(m.speed.burrow),
      hover: m.speed.hover || undefined
    },
    abilityScores: {
      str: m.strength, dex: m.dexterity, con: m.constitution, int: m.intelligence, wis: m.wisdom, cha: m.charisma
    },
    savingThrows: proficiencies('saving-throw-')?.map(p => ({ abilityId: 'ability.' + p.index, bonus: p.bonus })),
    skills,
    damageVulnerabilities: damageModifiers(m.damage_vulnerabilities, ctx),
    damageResistances: damageModifiers(m.damage_resistances, ctx),
    damageImmunities: damageModifiers(m.damage_immunities, ctx),
    conditionImmunities: nonEmpty(conditionIds),
    senses: { ...senses(m.senses), ...(fix.passivePerception && { passivePerception: fix.passivePerception }) },
    languages,
    telepathyFt: Number(languages.match(/telepathy (\d+) ft\./)?.[1]) || undefined,
    challengeRating: m.challenge_rating, proficiencyBonus: m.proficiency_bonus, xp,
    description: m.desc ? m.desc.split(/\n\n+/) : undefined,
    traits, actions, reactions,
    // Every SRD 5.1 legendary creature can take 3 legendary actions.
    legendaryActions, legendaryActionsPerRound: legendaryActions ? 3 : undefined,
    spellcasting: nonEmpty(casting)
  }
}

// ---------- Markdown ----------

const anchor = name => name.toLowerCase().replace(/[^a-z0-9 -]/g, '').replaceAll(' ', '-')
const signed = n => (n < 0 ? '−' : '+') + Math.abs(n)
const modifier = score => Math.floor((score - 10) / 2)
const roll = text => text.replace(/([+-])/, ' $1 ')
const typeLine = m => m.size + ' ' + (m.swarmOf ? 'swarm of ' + m.swarmOf + ' ' + m.type + 's' : m.type) +
  (m.subtype ? ' (' + m.subtype + ')' : '') + ', ' + m.alignment

function usageText(u) {
  if (!u) return ''
  if (u.type === 'recharge') return ' (Recharge ' + (u.rechargeOn === 6 ? '6' : u.rechargeOn + '–6') + ')'
  if (u.type === 'per-day') return ' (' + u.times + '/Day)'
  return ' (Recharges after a ' + u.rest.map(r => capital(r.replace(' rest', ''))).join(' or ') + ' Rest)'
}

function armorText(m, names) {
  const [first, ...more] = m.armorClass.map(a => {
    const worn = [a.type === 'natural' ? 'natural armor' : null, ...(a.armorIds ?? []).map(id => names.get(id).toLowerCase())]
      .filter(Boolean)
    const detail = [...worn, a.note].filter(Boolean).join(', ')
    return { value: a.value, detail }
  })
  const extra = more.map(a => a.value + (a.detail ? ' ' + a.detail : ''))
  const inside = [first.detail, ...extra].filter(Boolean).join('; ')
  return first.value + (inside ? ' (' + inside + ')' : '')
}

function speedText(s) {
  const parts = [s.walkFt + ' ft.']
  for (const key of ['burrow', 'climb', 'fly', 'swim']) {
    if (s[key + 'Ft'] !== undefined) parts.push(key + ' ' + s[key + 'Ft'] + ' ft.' + (key === 'fly' && s.hover ? ' (hover)' : ''))
  }
  return parts.join(', ')
}

function modifiersText(list, names) {
  return list.map(d => {
    if (d.fromSpells) return 'damage from spells' + (d.note ? ' ' + d.note : '')
    const types = d.typeIds.map(id => names.get(id).toLowerCase())
    if (!d.note) return types.join(', ')
    return (types.length > 2 ? types.slice(0, -1).join(', ') + ', and ' + types.at(-1) : types.join(' and ')) + ' ' + d.note
  }).join('; ')
}

// Bold the name, italicize "Melee Weapon Attack:" and "Hit:" as a printed stat block does, link spells.
function abilityText(a, m, refs) {
  const lines = a.description.split('\n').filter(line => line.trim())
  const casting = m.spellcasting?.find(c => c.name === a.name)
  const options = new Set((a.options ?? []).map(o => o.name))
  const out = lines.map((line, i) => {
    if (i === 0) {
      line = line.replace(/^((?:Melee or Ranged|Melee|Ranged) (?:Weapon|Spell) Attack:)(.*?) Hit:/, '*$1*$2 *Hit:*')
      const forms = a.forms ? ' (' + a.forms.map(capital).join(' or ') + ' Form Only)' : ''
      return '***' + a.name + forms + usageText(a.usage) + (a.cost ? ' (Costs ' + a.cost + ' Actions)' : '') + '.*** ' + line
    }
    const option = line.match(/^([^.]+)\. /)
    if (option && options.has(option[1])) return '*' + option[1] + '.* ' + line.slice(option[0].length)
    if (casting) return '- ' + line.replace(/^- /, '')
    return line
  }).map(line => casting ? linkSpells(line, casting, refs) : line)
  return out.map((line, i) => (i && !(line.startsWith('- ') && out[i - 1].startsWith('- ')) ? '\n' : '') + line).join('\n')
}

function linkSpells(line, casting, refs) {
  const spells = casting.spells.map(s => refs.spells.get(s.spellId))
  const names = spells.map(s => s.name.toLowerCase()).sort((a, b) => b.length - a.length)
  const pattern = new RegExp('\\b(' + names.map(n => n.replace(/[.*+?^${}()|[\]\\/]/g, '\\$&')).join('|') + ')\\b', 'gi')
  return line.replace(pattern, text => {
    const spell = spells.find(s => s.name.toLowerCase() === text.toLowerCase())
    return '[' + text + '](../spells/level-' + spell.level + '.md#' + anchor(spell.name) + ')'
  })
}

function card(m, source, refs) {
  const names = refs.names
  const scores = ['str', 'dex', 'con', 'int', 'wis', 'cha'].map(k => m.abilityScores[k] + ' (' + signed(modifier(m.abilityScores[k])) + ')')
  const sensesText = [
    ...Object.entries(source.senses).filter(([k]) => k !== 'passive_perception').map(([k, v]) => k + ' ' + v),
    'passive Perception ' + m.senses.passivePerception
  ].join(', ')
  const details = [
    m.savingThrows && '**Saving Throws** ' + m.savingThrows.map(s => capital(s.abilityId.slice(8)) + ' ' + signed(s.bonus)).join(', '),
    m.skills && '**Skills** ' + m.skills.map(s => names.get(s.skillId) + ' ' + signed(s.bonus)).join(', '),
    m.damageVulnerabilities && '**Damage Vulnerabilities** ' + modifiersText(m.damageVulnerabilities, names),
    m.damageResistances && '**Damage Resistances** ' + modifiersText(m.damageResistances, names),
    m.damageImmunities && '**Damage Immunities** ' + modifiersText(m.damageImmunities, names),
    m.conditionImmunities && '**Condition Immunities** ' + m.conditionImmunities.map(id => names.get(id).toLowerCase()).join(', '),
    '**Senses** ' + sensesText,
    '**Languages** ' + m.languages,
    '**Challenge** ' + crText(m.challengeRating) + ' (' + m.xp.toLocaleString('en-US') + ' XP) · **Proficiency Bonus** ' + signed(m.proficiencyBonus)
  ].filter(Boolean)
  const parts = [
    '## ' + m.name,
    typeLine(m) + ' · `' + m.id + '`',
    ...(m.description ?? []),
    ['**Armor Class** ' + armorText(m, names), '**Hit Points** ' + m.hitPoints + ' (' + roll(m.hitPointsRoll) + ')',
      '**Speed** ' + speedText(m.speed)].map(line => '- ' + line).join('\n'),
    ['STR | DEX | CON | INT | WIS | CHA', ':-:|:-:|:-:|:-:|:-:|:-:', scores.join(' | ')].join('\n'),
    details.map(line => '- ' + line).join('\n')
  ]
  for (const [label, list] of [[null, m.traits], ['Actions', m.actions], ['Reactions', m.reactions],
    ['Legendary Actions', m.legendaryActions]]) {
    if (!list) continue
    if (label) parts.push('**' + label + '**')
    // The SRD's standard legendary actions rule, shortened (the transcript leaves it out).
    if (list === m.legendaryActions) parts.push('*' + m.legendaryActionsPerRound + ' legendary actions per round, one at a time at ' +
      "the end of another creature's turn. Spent legendary actions return at the start of its turn.*")
    parts.push(...list.map(a => abilityText(a, m, refs)))
  }
  return parts.join('\n\n')
}

const typeOrder = ['aberration', 'beast', 'celestial', 'construct', 'dragon', 'elemental', 'fey', 'fiend', 'giant',
  'humanoid', 'monstrosity', 'ooze', 'plant', 'undead']

export function build({ read, write, doc, load }) {
  const refs = new Set()
  const names = new Map()
  const spells = new Map()
  for (const file of ['rules/abilities.json', 'rules/skills.json', 'rules/conditions.json', 'rules/damage-types.json',
    'equipment/armor.json', ...Array.from({ length: 10 }, (_, n) => 'spells/level-' + n + '.json')]) {
    for (const row of load(file)) {
      refs.add(row.id)
      names.set(row.id, row.name)
      if (row.id.startsWith('spell.')) spells.set(row.id, row)
    }
  }
  const context = Object.assign(refs, { spells, names, textOnly: [], differs: [] })
  const sources = read('Monsters').filter(m => m.challenge_rating <= MAX_CR)
  const monsters = sources.map(m => monster(m, context)).sort((a, b) => a.name.localeCompare(b.name))
  const byId = new Map(sources.map(m => [m.index, m]))
  for (const line of context.textOnly) console.log('  text only:', line)
  for (const line of context.differs) console.log('  transcript differs (the text is used):', line)

  const ratings = [...new Set(monsters.map(m => m.challengeRating))].sort((a, b) => a - b)
  const index = [
    '# Monsters', '',
    monsters.length + ' SRD monsters and NPCs, challenge rating ' + crText(ratings[0]) + ' to ' + crText(ratings.at(-1)) +
      '. Choose a challenge rating to read the stat blocks or open its JSON for game data. [Sources and credits](../SOURCES.md)', '',
    'Challenge | XP | Monsters | Data', '---|---:|---:|---'
  ]
  for (const cr of ratings) {
    const rows = monsters.filter(m => m.challengeRating === cr)
    const file = crFile(cr)
    const xp = [...new Set(rows.map(m => m.xp))].sort((a, b) => a - b).map(n => n.toLocaleString('en-US')).join('–')
    index.push(`[Challenge ${crText(cr)}](${file}.md) | ${xp} | ${rows.length} | [JSON](${file}.json)`)
    write('monsters/' + file + '.json', rows)
    doc('monsters/' + file + '.md', [
      '# Challenge ' + crText(cr), '', '[Monsters](README.md) · [Data](' + file + '.json) · [Credits](../SOURCES.md)', '',
      'Monster | Type | AC | HP | Speed', '---|---|---:|---:|---',
      ...rows.map(m => [`[${m.name}](#${anchor(m.name)})`, typeLine(m).split(', ')[0], m.armorClass[0].value, m.hitPoints,
        speedText(m.speed)].join(' | ')),
      '', rows.map(m => card(m, byId.get(m.id.slice(8)), context)).join('\n\n'), ''
    ].join('\n'))
  }
  index.push('', '## By type', '')
  for (const type of typeOrder) {
    const rows = monsters.filter(m => m.type === type)
    if (!rows.length) continue
    index.push('**' + capital(type) + '** (' + rows.length + ') — ' + rows.map(m =>
      `[${m.name}](${crFile(m.challengeRating)}.md#${anchor(m.name)}) ${crText(m.challengeRating)}`).join(' · '), '')
  }
  index.push('## Using the data', '',
    '- Each file is an array of `monster.*` definitions for one challenge rating. `challengeRating` is a number: 0.25 for 1/4. Gear, spell, damage type, condition, skill and ability ids resolve across the compendium.',
    '- `armorClass` keeps the stat block\'s values in order. The first is the usual AC. `armorIds` names the gear worn. `note` holds other text, such as "with barkskin". `speed`, `senses`, reach and range are in feet. A creature that cannot walk has `walkFt` 0.',
    '- An attack has `kind`, `bonus`, `reachFt` or `rangeFt`, `targets` as written and `damage` on a hit. `alternativeDamage` is the other roll the text offers: two hands, melee instead of range, an enlarged duergar, a swarm at half its hit points.',
    '- `save` gives the ability, the DC and what a success does. Its `damage` depends on the save: the poison of a sting after the hit, a breath weapon, a death burst. Damage outside `save` happens without one. Extra damage with no `typeId` takes the type of the attack it adds to.',
    '- `usage` covers recharge (`rechargeOn` 5 means Recharge 5–6), uses per day and uses per rest. `multiattack` names the actions it makes, or alternative sets in `options`. A part the creature may skip or that depends on something (Frightful Presence, "if that attack hits") is in one set and left out of another. A part with `castSpell` casts a spell from the spellcasting trait it names. A breath weapon choice lists each breath in `options` and shares the recharge.',
    '- `forms` limits an ability to some of a shapechanger\'s forms: `["bat", "vampire"]` for "Bite (Bat or Vampire Form Only)". The name stays plain. Lycanthropes and the vampire also have one entry per form.',
    '- `legendaryActions` come with `legendaryActionsPerRound` (3). `cost` is how many of them an option uses. A damage modifier with `fromSpells` covers damage from spells of any type (the archmage).',
    '- `spellcasting` repeats the Spellcasting and Innate Spellcasting traits with spell ids, slots, at-will spells and uses per day.',
    '- A field is present only where the text is unambiguous. Ongoing damage, hit point loss, ability drain, grapples, escape DCs and conditions stay in the text. The `description` of each trait and action remains the authority.',
    '- The build covers every SRD 5.1 monster (`MAX_CR` 30 in [the monster tool](../tools/monsters.mjs)), which also lists the corrections to the transcription.', '')
  doc('monsters/README.md', index.join('\n'))
}
