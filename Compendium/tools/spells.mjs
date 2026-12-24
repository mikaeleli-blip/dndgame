// Differences from the pinned database checked against SRD 5.1, pp. 105–193. See ../SOURCES.md.
const corrections = {
  "animal-friendship": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 2nd level or higher, you can affect one additional beast for each slot level above 1st."
    ]
  },
  "animal-messenger": {
    "higherLevels": [
      "If you cast this spell using a spell slot of 3rd level or higher, the duration of the spell increases by 48 hours for each slot level above 2nd."
    ]
  },
  "antilife-shell": {
    "range": "Self (10-foot radius)"
  },
  "antimagic-field": {
    "range": "Self (10-foot-radius sphere)"
  },
  "arcane-eye": {
    "classes": [
      "wizard"
    ]
  },
  "blight": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 5th level or higher, the damage increases by 1d8 for each slot level above 4th."
    ]
  },
  "burning-hands": {
    "range": "Self (15-foot cone)"
  },
  "color-spray": {
    "range": "Self (15-foot cone)"
  },
  "cone-of-cold": {
    "range": "Self (60-foot cone)"
  },
  "confusion": {
    "material": "Three nut shells."
  },
  "conjure-animals": {
    "higherLevels": [
      "When you cast this spell using certain higher-level spell slots, you choose one of the summoning options above, and more creatures appear: twice as many with a 5th-level slot, three times as many with a 7th-level slot, and four times as many with a 9th-level slot."
    ]
  },
  "control-weather": {
    "range": "Self (5-mile radius)"
  },
  "counterspell": {
    "reactionTrigger": "when you see a creature within 60 feet of you casting a spell"
  },
  "create-food-and-water": {
    "classes": [
      "cleric",
      "paladin"
    ]
  },
  "detect-thoughts": {
    "material": "A copper piece."
  },
  "divination": {
    "classes": [
      "cleric"
    ]
  },
  "dominate-beast": {
    "higherLevels": [
      "When you cast this spell with a 5th-level spell slot, the duration is concentration, up to 10 minutes. When you use a 6th-level spell slot, the duration is concentration, up to 1 hour. When you use a spell slot of 7th level or higher, the duration is concentration, up to 8 hours."
    ],
    "description": [
      "You attempt to beguile a beast that you can see within range. It must succeed on a Wisdom saving throw or be charmed by you for the duration. If you or creatures that are friendly to you are fighting it, it has advantage on the saving throw.",
      "While the beast is charmed, you have a telepathic link with it as long as the two of you are on the same plane of existence. You can use this telepathic link to issue commands to the creature while you are conscious (no action required), which it does its best to obey. You can specify a simple and general course of action, such as “Attack that creature,” “Run over there,” or “Fetch that object.” If the creature completes the order and doesn't receive further direction from you, it defends and preserves itself to the best of its ability.",
      "You can use your action to take total and precise control of the target. Until the end of your next turn, the creature takes only the actions you choose, and doesn't do anything that you don't allow it to do. During this time, you can also cause the creature to use a reaction, but this requires you to use your own reaction as well.",
      "Each time the target takes damage, it makes a new Wisdom saving throw against the spell. If the saving throw succeeds, the spell ends."
    ]
  },
  "enlarge-reduce": {
    "material": "A pinch of powdered iron."
  },
  "etherealness": {
    "duration": "Up to 8 hours"
  },
  "faerie-fire": {
    "classes": [
      "bard",
      "druid"
    ]
  },
  "fear": {
    "range": "Self (30-foot cone)"
  },
  "feather-fall": {
    "reactionTrigger": "when you or a creature within 60 feet of you falls",
    "material": "A small feather or piece of down."
  },
  "fire-shield": {
    "material": "A bit of phosphorus or a firefly.",
    "description": [
      "Thin and wispy flames wreathe your body for the duration, shedding bright light in a 10-foot radius and dim light for an additional 10 feet. You can end the spell early by using an action to dismiss it.",
      "The flames provide you with a warm shield or a chill shield, as you choose. The warm shield grants you resistance to cold damage, and the chill shield grants you resistance to fire damage.",
      "In addition, whenever a creature within 5 feet of you hits you with a melee attack, the shield erupts with flame. The attacker takes 2d8 fire damage from a warm shield, or 2d8 cold damage from a cold shield."
    ]
  },
  "floating-disk": {
    "description": [
      "This spell creates a circular, horizontal plane of force, 3 feet in diameter and 1 inch thick, that floats 3 feet above the ground in an unoccupied space of your choice that you can see within range. The disk remains for the duration, and can hold up to 500 pounds. If more weight is placed on it, the spell ends, and everything on the disk falls to the ground.",
      "The disk is immobile while you are within 20 feet of it.",
      "If you move more than 20 feet away from it, the disk follows you so that it remains within 20 feet of you. It can move across uneven terrain, up or down stairs, slopes and the like, but it can't cross an elevation change of 10 feet or more. For example, the disk can't move across a 10-foot-deep pit, nor could it leave such a pit if it was created at the bottom.",
      "If you move more than 100 feet from the disk (typically because it can't move around an obstacle to follow you), the spell ends."
    ]
  },
  "globe-of-invulnerability": {
    "range": "Self (10-foot radius)"
  },
  "gust-of-wind": {
    "range": "Self (60-foot line)"
  },
  "hellish-rebuke": {
    "reactionTrigger": "in response to being damaged by a creature within 60 feet of you that you can see"
  },
  "heroism": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 2nd level or higher, you can target one additional creature for each slot level above 1st."
    ]
  },
  "hold-monster": {
    "material": "A small, straight piece of iron.",
    "higherLevels": [
      "When you cast this spell using a spell slot of 6th level or higher, you can target one additional creature for each slot level above 5th. The creatures must be within 30 feet of each other when you target them."
    ],
    "description": [
      "Choose a creature that you can see within range. The target must succeed on a Wisdom saving throw or be paralyzed for the duration. This spell has no effect on undead. At the end of each of its turns, the target can make another Wisdom saving throw. On a success, the spell ends on the target."
    ]
  },
  "illusory-script": {
    "material": "A lead-based ink worth at least 10 gp, which the spell consumes."
  },
  "lightning-bolt": {
    "range": "Self (100-foot line)"
  },
  "longstrider": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 2nd level or higher, you can target one additional creature for each slot level above 1st."
    ]
  },
  "magic-mouth": {
    "material": "A small bit of honeycomb and jade dust worth at least 10 gp, which the spell consumes.",
    "description": [
      "You implant a message within an object in range, a message that is uttered when a trigger condition is met. Choose an object that you can see and that isn't being worn or carried by another creature. Then speak the message, which must be 25 words or less, though it can be delivered over as long as 10 minutes. Finally, determine the circumstance that will trigger the spell to deliver your message. When that circumstance occurs, a magical mouth appears on the object and recites the message in your voice and at the same volume you spoke. If the object you chose has a mouth or something that looks like a mouth (for example, the mouth of a statue), the magical mouth appears there so that the words appear to come from the object's mouth. When you cast this spell, you can have the spell end after it delivers its message, or it can remain and repeat its message whenever the trigger occurs.",
      "The triggering circumstance can be as general or as detailed as you like, though it must be based on visual or audible conditions that occur within 30 feet of the object. For example, you could instruct the mouth to speak when any creature moves within 30 feet of the object or when a silver bell rings within 30 feet of it."
    ]
  },
  "mass-cure-wounds": {
    "school": "evocation"
  },
  "mass-heal": {
    "school": "evocation"
  },
  "meld-into-stone": {
    "classes": [
      "cleric",
      "druid"
    ]
  },
  "mending": {
    "description": [
      "This spell repairs a single break or tear in an object you touch, such as a broken chain link, two halves of a broken key, a torn cloak, or a leaking wineskin. As long as the break or tear is no larger than 1 foot in any dimension, you mend it, leaving no trace of the former damage. This spell can physically repair a magic item or construct, but the spell can't restore magic to such an object."
    ]
  },
  "moonbeam": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 3rd level or higher, the damage increases by 1d10 for each slot level above 2nd."
    ]
  },
  "plant-growth": {
    "castingTime": "1 action or 8 hours"
  },
  "prestidigitation": {
    "duration": "Up to 1 hour"
  },
  "prismatic-spray": {
    "range": "Self (60-foot cone)"
  },
  "revivify": {
    "school": "necromancy"
  },
  "see-invisibility": {
    "material": "A pinch of talc and a small sprinkling of powdered silver.",
    "description": [
      "For the duration, you see invisible creatures and objects as if they were visible, and you can see into the Ethereal Plane. Ethereal creatures and objects appear ghostly and translucent."
    ]
  },
  "shatter": {
    "material": "A chip of mica.",
    "higherLevels": [
      "When you cast this spell using a spell slot of 3rd level or higher, the damage increases by 1d8 for each slot level above 2nd."
    ],
    "description": [
      "A sudden loud ringing noise, painfully intense, erupts from a point of your choice within range. Each creature in a 10-foot-radius sphere centered on that point must make a Constitution saving throw. A creature takes 3d8 thunder damage on a failed save, or half as much damage on a successful one. A creature made of inorganic material such as stone, crystal, or metal has disadvantage on this saving throw.",
      "A nonmagical object that isn't being worn or carried also takes the damage if it's in the spell's area."
    ]
  },
  "shield": {
    "reactionTrigger": "when you are hit by an attack or targeted by the magic missile spell"
  },
  "speak-with-plants": {
    "range": "Self (30-foot radius)"
  },
  "spirit-guardians": {
    "range": "Self (15-foot radius)"
  },
  "spiritual-weapon": {
    "higherLevels": [
      "When you cast this spell using a spell slot of 3rd level or higher, the damage increases by 1d8 for every two slot levels above 2nd."
    ]
  },
  "stone-shape": {
    "material": "Soft clay, which must be worked into roughly the desired shape of the stone object."
  },
  "sunbeam": {
    "range": "Self (60-foot line)"
  },
  "thaumaturgy": {
    "duration": "Up to 1 minute"
  },
  "thunderwave": {
    "range": "Self (15-foot cube)"
  },
  "tiny-hut": {
    "range": "Self (10-foot-radius hemisphere)"
  },
  "water-breathing": {
    "material": "A short reed or piece of straw.",
    "description": [
      "This spell grants up to ten willing creatures you can see within range the ability to breathe underwater until the spell ends. Affected creatures also retain their normal mode of respiration."
    ]
  }
};

const edits = {
  'animal-friendship': [['the spells ends', 'the spell ends']],
  'conjure-animals': [['- Each beast', 'Each beast']],
  'create-or-destroy-water': [['rain in a 30-foot cube within range.', 'rain in a 30-foot cube within range, extinguishing exposed flames in the area.']],
  entangle: [['starting form', 'starting from']],
  'find-familiar': [['your action modifier', 'your attack modifier']],
  hallow: [['ores or trolls', 'orcs or trolls']],
  'hideous-laughter': [['target had advantage', 'target has advantage']],
  'magic-circle': [['whenever the cylinder', 'wherever the cylinder']],
  'phantasmal-killer': [['At the start of each', 'At the end of each']],
  polymorph: [['A shapechanger automatically succeeds on this saving throw.', 'The spell has no effect on a shapechanger or a creature with 0 hit points.']],
  'spike-growth': [['can make a Wisdom', 'must make a Wisdom']],
  'true-polymorph': [
    ['the transformation becomes permanent', 'the transformation lasts until it is dispelled'],
    ["Shapechangers aren't affected by this spell.", 'This spell has no effect on a shapechanger or a creature with 0 hit points.']
  ],
  weird: [['At the start of each', 'At the end of each']]
};

// Structured fields for game code, next to the text they come from. The 5e-bits structured data (area_of_effect,
// dc.dc_success, damage, heal_at_slot_level) is used where it matches the spell text; the tables below replace it
// where it doesn't. When a value would be a guess the field is left out and the text stays the only source.
const slotLevels = (from, value) => Object.fromEntries(
  Array.from({length: 10 - from}, (_, i) => [from + i, value(from + i)]));

// area_of_effect replacements checked against the text. null = no single area: walls with more than one shape,
// object size limits, areas in square feet, distances that only trigger an effect, a hemisphere.
const areaFixes = {
  'arcane-eye': null, 'blade-barrier': null, 'conjure-elemental': null, creation: null, disintegrate: null,
  'fire-shield': null, forbiddance: null, forcecage: null, 'guardian-of-faith': null, 'guards-and-wards': null,
  'magnificent-mansion': null, 'prismatic-wall': null, symbol: null, telekinesis: null, teleport: null,
  'teleportation-circle': null, 'tiny-hut': null, 'wall-of-fire': null, 'wall-of-ice': null, 'wall-of-thorns': null,
  'wind-wall': null, 'word-of-recall': null,
  'fire-storm': { type: 'cube', size: 10 },
  'flame-strike': { type: 'cylinder', size: 10, heightFt: 40 },
  'gust-of-wind': { type: 'line', size: 60, widthFt: 10 },
  'ice-storm': { type: 'cylinder', size: 20, heightFt: 40 },
  'lightning-bolt': { type: 'line', size: 100, widthFt: 5 },
  'magic-circle': { type: 'cylinder', size: 10, heightFt: 20 },
  moonbeam: { type: 'cylinder', size: 5, heightFt: 40 },
  'move-earth': { type: 'cube', size: 40 },
  'reverse-gravity': { type: 'cylinder', size: 50, heightFt: 100 },
  'sleet-storm': { type: 'cylinder', size: 40, heightFt: 20 },
  'storm-of-vengeance': { type: 'cylinder', size: 360, heightFt: 5000 },
  sunbeam: { type: 'line', size: 60, widthFt: 5 },
  // Not in 5e-bits.
  'hypnotic-pattern': { type: 'cube', size: 30 },
  'major-image': { type: 'cube', size: 20 },
  'purify-food-and-drink': { type: 'sphere', size: 5 }
};
const areaCounts = { 'fire-storm': 10, 'meteor-swarm': 4 };

// SRD 5.1 gives "Until dispelled or triggered"; the transcript shortens both to "Until dispelled".
const triggered = ['glyph-of-warding', 'symbol'];

// dc.dc_success replacements, and saves the transcript has no dc for where the text is clear.
const saveFixes = {
  'dominate-person': 'none',
  'call-lightning': 'half', 'flaming-sphere': 'half', 'spirit-guardians': 'half',
  'holy-aura': 'none', levitate: 'none', sanctuary: 'none', seeming: 'none', 'true-polymorph': 'none', web: 'none',
  'zone-of-truth': 'none'
};

// Damage replacing the transcript's. null = text only: a choice of damage types, or no damage.
const damageFixes = {
  'fire-shield': null, 'flame-strike': null, 'prismatic-spray': null, sleep: null,
  'magic-missile': [{ typeId: 'damage.force', atSlotLevel: slotLevels(1, () => '1d4 + 1'), instances: slotLevels(1, n => n + 2) }],
  'scorching-ray': [{ typeId: 'damage.fire', atSlotLevel: slotLevels(2, () => '2d6'), instances: slotLevels(2, n => n + 1) }],
  // Not in 5e-bits: one damage type and fixed dice in the text.
  'contact-other-plane': [{ typeId: 'damage.psychic', atSlotLevel: { 5: '6d6' } }],
  geas: [{ typeId: 'damage.psychic', atSlotLevel: { 5: '5d10' } }],
  'spike-growth': [{ typeId: 'damage.piercing', atSlotLevel: { 2: '2d4' } }],
  teleport: [{ typeId: 'damage.force', atSlotLevel: { 7: '3d10' } }],
  web: [{ typeId: 'damage.fire', atSlotLevel: { 2: '2d4' } }],
  weird: [{ typeId: 'damage.psychic', atSlotLevel: { 9: '4d10' } }]
};
const beams = { 'eldritch-blast': { 1: 1, 5: 2, 11: 3, 17: 4 } };

// heal_at_slot_level is hit points regained except for these two.
const hitPointFields = { aid: 'hitPointMaximumIncrease', 'false-life': 'temporaryHitPoints' };

const timeUnits = { action: 'action', 'bonus action': 'bonus-action', reaction: 'reaction', round: 'round',
  minute: 'minute', hour: 'hour', day: 'day' };

function time(text) {
  const m = text.match(/^(?:Up to )?(\d+) (action|bonus action|reaction|round|minute|hour|day)s?$/);
  if (!m) throw Error('Unknown time ' + text);
  return { amount: Number(m[1]), unit: timeUnits[m[2]] };
}

function areaText(text) {
  const m = text.match(/^(\d+)-(foot|mile)(?:-radius)? (cone|cube|line|radius|sphere|hemisphere)$/);
  if (!m) throw Error('Unknown area ' + text);
  if (m[3] === 'hemisphere') return null;
  return { type: m[3] === 'radius' ? 'sphere' : m[3], size: Number(m[1]) * (m[2] === 'mile' ? 5280 : 1) };
}

function range(text) {
  const kinds = { Touch: 'touch', Sight: 'sight', Unlimited: 'unlimited', Special: 'special' };
  if (kinds[text]) return { rangeKind: kinds[text] };
  const self = text.match(/^Self(?: \((.+)\))?$/);
  if (self) return { rangeKind: 'self', area: self[1] ? areaText(self[1]) : undefined };
  const m = text.match(/^(\d+) (feet|miles?)$/);
  if (!m) throw Error('Unknown range ' + text);
  return { rangeKind: 'ranged', rangeFt: Number(m[1]) * (m[2] === 'feet' ? 1 : 5280) };
}

function area(key, source, fromRange) {
  const found = key in areaFixes ? areaFixes[key]
    : source.area_of_effect ? { type: source.area_of_effect.type, size: source.area_of_effect.size } : fromRange;
  if (fromRange !== undefined && (found?.type !== fromRange?.type || found?.size !== fromRange?.size))
    throw Error('Area of ' + key + ' differs from its range');
  return found ?? undefined;
}

function duration(key, text) {
  if (text === 'Instantaneous') return { durationKind: 'instantaneous' };
  if (text === 'Special') return { durationKind: 'special' };
  if (text === 'Until dispelled')
    return { durationKind: triggered.includes(key) ? 'until-dispelled-or-triggered' : 'until-dispelled' };
  return { durationKind: 'timed', durationTime: time(text) };
}

// "8d6" + 1d6 for each slot level above the spell's: fill the table up to 9th level, checking the transcript's rows.
function scaled(key, table, die, every) {
  const levels = Object.keys(table).map(Number);
  const base = Math.min(...levels);
  const [, count, size, rest] = table[base].match(/^(\d+)d(\d+)(.*)$/);
  const [, step, stepSize] = die;
  if (size !== stepSize) throw Error('Scaling die of ' + key);
  const full = slotLevels(base, level =>
    (Number(count) + Number(step) * Math.floor((level - base) / every)) + 'd' + size + rest);
  for (const level of levels) if (full[level] !== table[level]) throw Error('Damage of ' + key + ' at ' + level);
  return full;
}

function damage(key, source, higherLevels) {
  if (key in damageFixes) return damageFixes[key] ?? undefined;
  if (!source.damage) return undefined;
  const rows = source.damage.map(d => ({
    typeId: 'damage.' + d.damage_type.index,
    atSlotLevel: d.damage_at_slot_level && { ...d.damage_at_slot_level },
    atCharacterLevel: d.damage_at_character_level && { ...d.damage_at_character_level },
    instances: beams[key]
  }));
  const scaling = higherLevels.join(' ').match(
    /\bthe (?:([a-z]+) )?damage increases by (\d+)d(\d+) for (each|every two) slot levels? above (\d)/);
  if (scaling) {
    const named = rows.filter(r => r.typeId === 'damage.' + scaling[1]);
    const target = named.length ? named : rows;
    if (target.length !== 1 || !target[0].atSlotLevel) throw Error('Unclear damage scaling of ' + key);
    if (Math.min(...Object.keys(target[0].atSlotLevel).map(Number)) !== Number(scaling[5]))
      throw Error('Scaling base level of ' + key);
    target[0].atSlotLevel = scaled(key, target[0].atSlotLevel, scaling.slice(1, 4), scaling[4] === 'each' ? 1 : 2);
  }
  return rows;
}

function hitPoints(key, source) {
  const fields = {};
  if (source.heal_at_slot_level) {
    fields[hitPointFields[key] ?? 'healing'] = { atSlotLevel: { ...source.heal_at_slot_level } };
  }
  if (key === 'mass-heal') fields.healing.pool = true; // 700 hit points divided among the targets
  if (key === 'heroes-feast') fields.hitPointMaximumIncrease = { atSlotLevel: { 6: '2d10' } };
  return fields;
}

function materialCost(material) {
  if (!material || /\b(each|per)\b/i.test(material)) return undefined;
  const prices = [...material.matchAll(/(\d[\d,]*) ?(cp|sp|ep|gp|pp)\b/g)];
  if (prices.length !== 1) return undefined;
  return { quantity: Number(prices[0][1].replaceAll(',', '')), unit: prices[0][2] };
}

function structured(key, source, s) {
  const reach = range(s.range);
  return {
    casting: time(s.castingTime.split(' or ')[0]),
    rangeKind: reach.rangeKind, rangeFt: reach.rangeFt,
    areaOfEffect: area(key, source, reach.area), areaCount: areaCounts[key],
    materialCost: materialCost(s.material), materialConsumed: /consume/i.test(s.material ?? '') || undefined,
    ...duration(key, s.duration),
    saveSuccess: saveFixes[key] ?? source.dc?.dc_success,
    damage: damage(key, source, s.higherLevels),
    ...hitPoints(key, source)
  };
}

const title = id => id.split('.')[1].replace(/^./, c => c.toUpperCase());
const tagNames = ids => ids.map(title).join(', ');
const levelName = level => level ? 'Level ' + level : 'Cantrips';
const anchor = name => name.toLowerCase().replaceAll(' ', '-').replace(/['/]/g, '');
const distinct = items => [...new Set(items)].sort();

function spell(source, subclasses) {
  const key = source.index;
  const patch = corrections[key] ?? {};
  let description = patch.description ?? source.desc;
  for (const [before, after] of edits[key] ?? []) {
    if (!description.some(line => line.includes(before))) throw Error('Stale spell correction for ' + key);
    description = description.map(line => line.replace(before, after));
  }
  const text = description.join(' ').toLowerCase();
  const matches = pattern => [...text.matchAll(pattern)].map(match => match[1]);
  const classNames = patch.classes ?? source.classes.map(c => c.index);
  const lists = subclasses.filter(sub => sub.spells?.some(row => row.spell.index === key));
  const castingTime = patch.castingTime ?? source.casting_time;
  const range = patch.range ?? source.range;
  const material = patch.material ?? source.material ?? null;
  const duration = patch.duration ?? source.duration;
  const higherLevels = patch.higherLevels ?? source.higher_level ?? [];
  const x = structured(key, source, { castingTime, range, material, duration, higherLevels });
  return {
    id: 'spell.' + key, name: source.name, level: source.level,
    schoolId: 'school.' + (patch.school ?? source.school.index),
    classIds: distinct(classNames.map(name => 'class.' + name)),
    subclassIds: distinct(lists.map(sub => 'subclass.' + sub.index)),
    castingTime, casting: x.casting,
    reactionTrigger: patch.reactionTrigger ?? null,
    range, rangeKind: x.rangeKind, rangeFt: x.rangeFt, areaOfEffect: x.areaOfEffect, areaCount: x.areaCount,
    components: source.components, material, materialCost: x.materialCost, materialConsumed: x.materialConsumed,
    ritual: source.ritual, concentration: source.concentration,
    duration, durationKind: x.durationKind, durationTime: x.durationTime,
    attackTypes: distinct(matches(/\b(melee|ranged) spell attack/g)),
    saveAbilityIds: distinct(matches(/\b(strength|dexterity|constitution|intelligence|wisdom|charisma) saving throw/g)
      .map(name => 'ability.' + name.slice(0, 3))),
    saveSuccess: x.saveSuccess,
    damageTypeIds: distinct(matches(/\b(acid|bludgeoning|cold|fire|force|lightning|necrotic|piercing|poison|psychic|radiant|slashing|thunder) damage/g)
      .map(name => 'damage.' + name)),
    damage: x.damage, healing: x.healing, temporaryHitPoints: x.temporaryHitPoints,
    hitPointMaximumIncrease: x.hitPointMaximumIncrease,
    description, higherLevels
  };
}

// Keep adjacent table rows and bullet points together in GitHub Markdown.
function paragraphs(lines) {
  return lines.map((line, i) => {
    const marker = line.match(/^(\||- )/)?.[0];
    return (i && !(marker && lines[i - 1].startsWith(marker)) ? '\n' : '') + line;
  }).join('\n');
}

function card(s) {
  const heading = [title(s.schoolId), tagNames(s.classIds), '`' + s.id + '`'].join(' · ');
  const details = [
    '**Cast** ' + s.castingTime + (s.ritual ? ' (ritual)' : '') + (s.reactionTrigger ? ' ' + s.reactionTrigger : ''),
    '**Range** ' + s.range, '**Duration** ' + (s.concentration ? 'Concentration, ' : '') + s.duration,
    '**Components** ' + s.components.join(', ') + (s.material ? ' — ' + s.material : '')
  ];
  const parts = ['## ' + s.name, heading, details.map(line => '- ' + line).join('\n'), paragraphs(s.description)];
  if (s.higherLevels.length) parts.push('**At higher levels** ' + paragraphs(s.higherLevels));
  return parts.join('\n\n');
}

export function build({ read, write, doc }) {
  const schools = read('Magic-Schools').map(s => ({ id: 'school.' + s.index, name: s.name, description: s.desc }));
  const subclasses = read('Subclasses');
  const spells = read('Spells').map(s => spell(s, subclasses));
  write('spells/schools.json', schools);
  const index = [
    '# Spellbook', '',
    spells.length + ' spells from the 2014 rules. Choose a level to read the spell cards or open its JSON for game data. [Sources and credits](../SOURCES.md)', '',
    'Spell level | Spells | Rituals | Concentration | Data', '---|---:|---:|---:|---'
  ];
  for (let level = 0; level <= 9; level++) {
    const rows = spells.filter(s => s.level === level);
    const file = 'level-' + level;
    const name = levelName(level);
    const rituals = rows.filter(s => s.ritual).length;
    const concentration = rows.filter(s => s.concentration).length;
    index.push(`[${name}](${file}.md) | ${rows.length} | ${rituals} | ${concentration} | [JSON](${file}.json)`);
    write('spells/' + file + '.json', rows);
    doc('spells/' + file + '.md', [
      '# ' + name, '', '[Spellbook](README.md) · [Data](' + file + '.json) · [Credits](../SOURCES.md)', '',
      'Spell | School | Cast | Range | Classes', '---|---|---|---|---',
      ...rows.map(s => [
        `[${s.name}](#${anchor(s.name)})`, title(s.schoolId), s.castingTime, s.range, tagNames(s.classIds)
      ].join(' | ')),
      '', rows.map(card).join('\n\n'), ''
    ].join('\n'));
  }
  index.push('', '## Schools', '', '[School data](schools.json)', '',
    ...schools.map(s => '**' + s.name + '** — ' + s.description + '\n'),
    '## Reading a spell record', '',
    '- Use the stable `id` for references. A cantrip has level 0. The two flags `ritual` and `concentration` are independent.',
    '- `classIds` lists base spell lists. `subclassIds` links named subclass spell tables. Availability may depend on level, terrain or other choices. General features such as Magical Secrets are separate.',
    '- Components use V for verbal, S for somatic and M for material. Keep the material text with the components to preserve costs and consumption. Reaction spells include their trigger.',
    '- `description` and `higherLevels` preserve rules, choices, dice and tables as ordered Markdown lines. Cantrip scaling can appear in the description.',
    '- `attackTypes`, `saveAbilityIds` and `damageTypeIds` are search tags for terms mentioned in the text. A resistance may also mention damage. Empty lists do not rule out indirect effects.',
    '- Keep targeting, saving throws and damage resolution outside the catalog. For example, Eldritch Blast gains beams and Fire Bolt gains damage dice. Their scaling requires different handling.',
    '- Structured fields repeat the text as data: `casting`, `rangeKind` and `rangeFt`, `areaOfEffect` (feet), `durationKind` and `durationTime`, `saveSuccess`, `materialCost` and `materialConsumed`. `damage` lists dice by slot level or by character level, with `instances` for darts, rays and beams. `healing`, `temporaryHitPoints` and `hitPointMaximumIncrease` use the same tables. `MOD` means the spellcasting ability modifier. A missing field means the text is the only source.', '');
  doc('spells/README.md', index.join('\n'));
}
