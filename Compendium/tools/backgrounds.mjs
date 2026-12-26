// The game's backgrounds. SRD 5.1 has only Acolyte. Criminal, Sage and Soldier take their names, skills, tools and gear from
// SRD 5.2.1. Everything else here, all perks included, is original to this game. See ../SOURCES.md.
// Every perk must be something the game can do by itself; what they do is in CharacterSession.Perks.cs.

const alignments = ['lawful-good', 'neutral-good', 'chaotic-good', 'lawful-neutral', 'neutral', 'chaotic-neutral', 'lawful-evil', 'neutral-evil', 'chaotic-evil']
const leaning = {
  any: alignments,
  good: alignments.filter(a => a.endsWith('good')),
  evil: alignments.filter(a => a.endsWith('evil')),
  lawful: alignments.filter(a => a.startsWith('lawful')),
  chaotic: alignments.filter(a => a.startsWith('chaotic')),
  neutral: alignments.filter(a => a.includes('neutral'))
}

const once = { count: 1, recharge: 'long-rest' }
const rest = ' You can do this once per long rest.'

/** Replaces the 2014 feature, which needs a game master to rule on it. */
const acolyte = {
  perk: ['Answered Prayer', 'Add 1d4 to one saving throw, after you see the roll.' + rest],
  moreGear: { 'gear.book': 1, 'gear.vestments': 1, 'gear.block-of-incense': 5 }
}

const rows = [
  {
    id: 'criminal', name: 'Criminal', skills: ['sleight-of-hand', 'stealth'], tools: ['thieves-tools'], choose: 1,
    gear: { dagger: 2, 'thieves-tools': 1, crowbar: 1, pouch: 2, 'clothes-travelers': 1 }, gold: 16,
    perk: ['Second Shadow', 'Roll a Stealth check again. You must keep the second roll.' + rest],
    traits: ['I look for the way out before I sit down.', 'I never give my real name on the first day.', 'I steal small things without thinking, and sometimes put them back.',
      'The calmer the room, the more nervous I get.', 'I would rather talk about your past than mine.'],
    ideals: [['Loyalty. I never sell out the people I work with.', 'lawful'], ['Freedom. Locks and chains are made to be opened.', 'chaotic'],
      ['Mercy. I take only from those who will not go hungry for it.', 'good'], ['Greed. If it shines and nobody is looking, it is mine.', 'evil']],
    bonds: ['My old partner took the blame for me, and I mean to get them out.', 'I owe a debt to someone who does not forgive debts.', 'I stole something I should not have, and its owner is still looking.'],
    flaws: ['When I see a locked chest, I can think of nothing else.', 'I run first and feel ashamed later.', 'I believe everyone is lying, even when they are not.']
  },
  {
    id: 'sage', name: 'Sage', skills: ['arcana', 'history'], tools: ['calligraphers-supplies'], choose: 1,
    gear: { quarterstaff: 1, 'calligraphers-supplies': 1, book: 1, 'parchment-one-sheet': 8, robes: 1 }, gold: 8,
    perk: ['Read It Somewhere', 'When you roll 9 or lower on the d20 for an Arcana or History check, count it as a 10.' + rest],
    traits: ['I correct people before I have decided whether I should.', 'I write everything down, even in the middle of trouble.', 'I speak to old books as if they were friends.',
      'I will walk for days to read a single page.', 'I forget to eat when a question has hold of me.'],
    ideals: [['Truth. A hard answer is better than a kind lie.', 'neutral'], ['Sharing. Knowledge kept under lock is knowledge lost.', 'good'],
      ['Order. The world has rules, and I will find them.', 'lawful'], ['Power. Whoever knows the most rules the rest.', 'evil']],
    bonds: ['The library that raised me burned, and I am gathering what was lost.', 'I am looking for the last pages of a book that ends too early.', 'My teacher vanished while working on a question I have now taken up.'],
    flaws: ['I open things that should stay shut, because I must know.', 'I think a clever plan is the same as a safe one.', 'I look down on those who never learned to read.']
  },
  {
    id: 'soldier', name: 'Soldier', skills: ['athletics', 'intimidation'], tools: ['dice-set'], choose: 1,
    gear: { spear: 1, shortbow: 1, arrow: 20, quiver: 1, 'healers-kit': 1, 'dice-set': 1, 'clothes-travelers': 1 }, gold: 14,
    perk: ['Hold the Line', 'Take advantage on one saving throw against fear, before or after you roll.' + rest],
    traits: ['I wake before dawn, whether I want to or not.', 'I measure every room by how I would defend it.', 'I make bad jokes when things are at their worst.',
      'I share my last bread without a word.', 'I cannot stand a dull blade, mine or yours.'],
    ideals: [['Duty. Someone has to stand at the gate.', 'lawful'], ['Protection. The strong are there for those who are not.', 'good'],
      ['Survival. Honor does not bury the dead, people do.', 'neutral'], ['Might. Whoever holds the field makes the law.', 'evil']],
    bonds: ['I carry the badge of a friend who did not come home.', 'I will find out who gave the order that killed my company.', 'I fight so that my village never has to.'],
    flaws: ['I follow a firm voice before I ask where it leads.', 'I hear the battle again on quiet nights, and I drink to stop it.', 'I never forgive a coward, and I call people cowards too quickly.']
  },
  {
    id: 'survivor', name: 'Survivor', skills: ['athletics', 'survival'], tools: ['leatherworkers-tools'], choose: 1,
    gear: { 'leatherworkers-tools': 1, 'hunting-trap': 1, dagger: 1, 'rope-hempen-50-feet': 1, bedroll: 1, waterskin: 1, 'rations-1-day': 5, tinderbox: 1, 'clothes-travelers': 1 }, gold: 31,
    perk: ['Hard to Kill', 'Roll one death save with advantage.' + rest],
    traits: ['I keep a piece of bread in my pocket, always.', 'I sleep with my boots on.', 'I count the people around me, again and again.',
      'I laugh at things that frighten others.', 'I do not speak of that winter.'],
    ideals: [['Life. Every day after that one is a gift, and I will use it.', 'good'], ['Memory. As long as I live, they are not forgotten.', 'any'],
      ['Self-reliance. In the end, nobody comes for you.', 'chaotic'], ['Hunger. I will never be the one who goes without again.', 'evil']],
    bonds: ['I carry a list of the names of everyone who died, and I read it every night.', 'Someone left us there to die, and I want to know why.', 'I promised a dying friend that I would find their child.'],
    flaws: ['I hoard food and lie about it.', 'I am sure I lived because someone better did not.', 'I turn back when others would press on.']
  },
  {
    id: 'grave-keeper', name: 'Grave Keeper', skills: ['medicine', 'religion'], tools: ['carpenters-tools'], choose: 1,
    gear: { shovel: 1, 'lantern-hooded': 1, candle: 10, 'carpenters-tools': 1, 'block-of-incense': 1, 'clothes-common': 1 }, gold: 34,
    perk: ['Used to the Dead', 'You always have advantage on saving throws against fear caused by the undead.'], always: true,
    traits: ['I speak softly, so as not to wake anyone.', 'I remember names better than faces.', 'I find graveyards restful.',
      'I leave a small stone wherever something died.', 'I am never in a hurry.'],
    ideals: [['Rest. The dead have earned their peace, and I will see that they get it.', 'good'], ['Tradition. The old rites are there for a reason.', 'lawful'],
      ['Equality. King or beggar, the hole is the same size.', 'neutral'], ['Secrets. The dead know a great deal, and I have learned to listen.', 'evil']],
    bonds: ['One grave in my yard was empty in the morning, and I am going to find who was in it.', 'I tend the grave of someone nobody else remembers.', 'The keeper before me left a key and no explanation.'],
    flaws: ['I get along with the dead better than the living.', 'I say what others are too polite to say about death.', 'I cannot leave a body unburied, whatever is chasing us.']
  },
  {
    id: 'runaway-noble', name: 'Runaway Noble', skills: ['history', 'persuasion'], tools: ['playing-card-set'], choose: 1,
    gear: { 'clothes-fine': 1, 'signet-ring': 1, 'clothes-travelers': 1, 'playing-card-set': 1 }, gold: 27,
    perk: ['Court Manners', 'Roll a Persuasion check again. You must keep the second roll.' + rest],
    traits: ['I give orders by accident.', 'I have never cooked a meal, and I am proud of the one I tried.', 'I turn my ring inward when strangers are near.',
      'I bow to innkeepers and argue with dukes.', 'I am delighted by things everyone else finds ordinary.'],
    ideals: [['Freedom. A golden cage is still a cage.', 'chaotic'], ['Responsibility. I was born with much, so I owe much.', 'good'],
      ['Honor. A name is only worth what you do with it.', 'lawful'], ['Pride. I left the castle, not the blood.', 'evil']],
    bonds: ['I left a brother or sister behind, and I will go back for them.', 'My family has sent someone to bring me home.', 'I was promised in marriage to seal a peace, and my leaving may have broken it.'],
    flaws: ['I expect someone else to pay.', 'I cannot let an insult pass.', 'I lie about where I come from, badly.']
  },
  {
    id: 'bonesetter', name: 'Bonesetter', skills: ['insight', 'medicine'], tools: ['herbalism-kit'], choose: 1,
    gear: { 'healers-kit': 1, 'herbalism-kit': 1, dagger: 1, bedroll: 1, 'clothes-common': 1 }, gold: 36,
    perk: ['Steady Hands', 'As an action, spend one use of a healer\u2019s kit to heal yourself or a creature next to you for 1d6 + your proficiency bonus.' + rest],
    traits: ['I look at how people walk before I listen to what they say.', 'I hum while I work, and the worse the wound, the louder I hum.', 'I wash my hands more than anyone finds normal.',
      'I tell patients the truth, unless it would kill them.', 'I have seen worse, and I will tell you about it.'],
    ideals: [['Care. A wound has no banner.', 'good'], ['Craft. Good work is its own reward.', 'any'],
      ['Balance. Some should be saved, and some should be let go.', 'neutral'], ['Price. Pain opens purses.', 'evil']],
    bonds: ['I lost one patient I should have saved, and I keep their belt.', 'An old healer taught me everything, and I send half my coin home to them.', 'I once healed a stranger who turned out to be a monster, and I must put it right.'],
    flaws: ['I will stop in the middle of a fight to help the wrong side.', 'I am so used to pain that I forget others are not.', 'I test my own mixtures on myself.']
  },
  {
    id: 'failed-apprentice', name: 'Failed Apprentice', skills: ['arcana', 'investigation'], tools: ['calligraphers-supplies'], choose: 1,
    gear: { 'component-pouch': 1, 'calligraphers-supplies': 1, 'ink-pen': 1, robes: 1 }, gold: 14,
    perk: ['Half-Learned Spell', 'Cast Magic Missile at level 1 without a spell slot. Roll a d6 first: on a 1 the spell fizzles and nothing happens.' + rest],
    traits: ['I explain magic with great confidence and some mistakes.', 'My sleeves are singed, and I say it is the fashion.', 'I flinch when someone says "simple spell".',
      'I collect the notes that real wizards throw away.', 'I practice the hand signs when I think nobody sees.'],
    ideals: [['Proof. I will show them all what I can do.', 'any'], ['Wonder. Magic belongs to everyone who loves it.', 'good'],
      ['Discipline. This time I will read the whole page.', 'lawful'], ['Shortcuts. There is always a faster way, and I will take it.', 'chaotic']],
    bonds: ['I still have a book I was never allowed to take.', 'My mistake turned my master into something, and I am looking for the cure.', 'The apprentice who took my place was my best friend.'],
    flaws: ['I never admit that I do not know how it works.', 'I touch things with glowing runes on them.', 'Praise makes me forget every warning I was given.']
  },
  {
    id: 'caravan-guard', name: 'Caravan Guard', skills: ['perception', 'survival'], tools: ['land-vehicles'], choose: 1,
    gear: { spear: 1, shield: 1, bedroll: 1, 'signal-whistle': 1, 'rations-1-day': 5, 'clothes-travelers': 1 }, gold: 33,
    perk: ['Road Instinct', 'Take advantage on one initiative roll, before or after you roll.' + rest],
    traits: ['I sit where I can see the road.', 'I know a song for every stretch between two inns.', 'I trust a mule before I trust a merchant.',
      'I can sleep anywhere, for exactly as long as I choose.', 'I judge a town by its well.'],
    ideals: [['Reliability. If I take your coin, you arrive.', 'lawful'], ['Fellowship. On the road, everyone at the fire is family.', 'good'],
      ['Wandering. The next hill is always the better one.', 'chaotic'], ['Pay. Swords are cheap, mine is not.', 'neutral']],
    bonds: ['One caravan I guarded never arrived, and I was the only one who had left it.', 'A merchant once shared his water with me, and I will not forget it.', 'I am looking for the bandit with the painted horse.'],
    flaws: ['Walls and roofs make me restless.', 'I pick the fight before it picks me.', 'I gamble away my pay the night I get it.']
  },
  {
    id: 'dragons-captive', name: 'Dragon\u2019s Captive', skills: ['perception', 'persuasion'], tools: [], languages: ['draconic'], choose: 1,
    gear: { manacles: 1, dagger: 1, blanket: 1, 'clothes-common': 1 }, gold: 45,
    perk: ['Burned Before', 'Take advantage on one saving throw against a breath weapon, before or after you roll.' + rest],
    traits: ['I flatter anything bigger than me, out of habit.', 'I wake at the sound of large wings.', 'I know the worth of a gem at a glance.',
      'I keep still when I am afraid. Very still.', 'Sunlight still surprises me.'],
    ideals: [['Freedom. Nobody should be kept, by a dragon or a king.', 'good'], ['Patience. I outwaited something that lives a thousand years.', 'neutral'],
      ['Revenge. It has a name, and I know where it sleeps.', 'chaotic'], ['Hoarding. I learned from the best.', 'evil']],
    bonds: ['Others are still in that cave.', 'The dragon let me go, and I do not know why.', 'I took one coin when I fled, and it feels warm when it should not.'],
    flaws: ['I cannot bear closed doors.', 'I bargain when I should run.', 'I miss the talks we had, and I hate that I do.']
  },
  {
    id: 'witchs-child', name: 'Witch\u2019s Child', skills: ['deception', 'nature'], tools: ['herbalism-kit'], languages: ['sylvan'], choose: 0,
    gear: { 'herbalism-kit': 1, sickle: 1, 'pot-iron': 1, pouch: 1, candle: 5, 'clothes-common': 1 }, gold: 41,
    perk: ['Mother\u2019s Curse', 'When an enemy hits you, curse it: its next attack has disadvantage.' + rest],
    traits: ['I greet crows by name.', 'I taste a stew before I trust the cook.', 'I tie knots in things when I am thinking.',
      'People tell me I stare.', 'I say thank you to trees, and only sometimes to people.'],
    ideals: [['Kindness. My mother healed those who spat at her, and so will I.', 'good'], ['The Wild. The forest was here first.', 'neutral'],
      ['Bargains. Everything has a price, and a promise is a promise.', 'lawful'], ['Spite. They wanted a witch, so they shall have one.', 'evil']],
    bonds: ['The village took my mother away one night, and I will learn where.', 'Something in the deep woods watched over me, and it will ask for its due.', 'I carry a doll that I must never lose.'],
    flaws: ['I expect to be hated, so I start first.', 'I cannot resist a deal with something strange.', 'I curse people under my breath, a little too loudly.']
  },
  {
    id: 'tomb-robber', name: 'Tomb Robber', skills: ['investigation', 'sleight-of-hand'], tools: ['thieves-tools'], choose: 1,
    gear: { 'thieves-tools': 1, shovel: 1, crowbar: 1, 'lantern-hooded': 1, sack: 2, 'clothes-travelers': 1 }, gold: 14,
    perk: ['Grave Luck', 'When you open a chest, find its treasure twice and keep the one you want.' + rest],
    traits: ['I knock on walls and listen.', 'I apologize to the dead, and then I take the ring.', 'I never step on the middle of a floor.',
      'I tell a different story about each of my scars.', 'I smell of dust, whatever I do.'],
    ideals: [['Discovery. What lies buried helps nobody.', 'any'], ['Respect. Take the gold, leave the bones in peace.', 'good'],
      ['Thrill. The best room is always behind the last trap.', 'chaotic'], ['Profit. The dead do not spend.', 'evil']],
    bonds: ['I opened a grave that should have stayed shut, and something followed me out.', 'I sold a crown, and I must get it back before anyone wears it.', 'My digging partner is still down there.'],
    flaws: ['One more room, and then we leave. I always say it.', 'I steal from the graves of friends of friends.', 'I hear whispers from things I have taken, and I answer.']
  },
  {
    id: 'pit-fighter', name: 'Pit Fighter', skills: ['acrobatics', 'intimidation'], tools: ['dice-set'], choose: 1,
    gear: { trident: 1, net: 1, shield: 1, 'dice-set': 1, 'clothes-common': 1 }, gold: 33,
    perk: ['Up Again', 'Stand up from prone for only 5 feet of movement.' + rest],
    traits: ['I raise my arms when I win, even when nobody is watching.', 'I size people up by their feet.', 'I never hit a man who is down, unless the crowd asks.',
      'I tell every fight a little bigger than it was.', 'Silence after a fight makes me uneasy.'],
    ideals: [['Freedom. I bought mine with blood, and I will help others get theirs.', 'good'], ['Glory. They will sing my name again.', 'chaotic'],
      ['Fairness. One against one, and no knives in the boot.', 'lawful'], ['Cruelty. The crowd was right to cheer.', 'evil']],
    bonds: ['The one who owned me still runs the pit.', 'I spared someone in the sand, and we swore to meet again as free people.', 'I wear the wooden token that proves I am free.'],
    flaws: ['I cannot walk away from a challenge.', 'I play to the crowd when I should finish the fight.', 'I solve most things the one way I know.']
  },
  {
    id: 'disgraced-squire', name: 'Disgraced Squire', skills: ['animal-handling', 'athletics'], tools: ['smiths-tools', 'land-vehicles'], choose: 0,
    gear: { 'smiths-tools': 1, shield: 1, spear: 1, whetstone: 1, 'clothes-travelers': 1 }, gold: 17,
    perk: ['Not This Time', 'When damage takes you below half of your hit points and you are still standing, you gain temporary hit points equal to your proficiency bonus.' + rest],
    traits: ['I polish armor that is not mine.', 'I stand up when a knight enters, and hate myself for it.', 'I know every horse by its temper.',
      'I say "I am sorry" before I know what for.', 'I practice the same three strokes every morning.'],
    ideals: [['Atonement. I will become the knight my knight believed in.', 'good'], ['Oaths. I still keep the ones I never got to swear.', 'lawful'],
      ['Truth. It was not my fault, and I will prove it.', 'neutral'], ['Bitterness. They took my name, so I will take theirs.', 'evil']],
    bonds: ['I carry my knight\u2019s broken sword, and nobody else may touch it.', 'I know who really caused it, and nobody believed me.', 'My knight left a child who thinks I am a murderer.'],
    flaws: ['I throw myself in front of blows that were not meant for me.', 'I freeze when someone calls me by my old title.', 'I hide who I am until it is too late to explain.']
  }
]

const strings = list => list.map(string => ({ optionType: 'string', string }))
const choice = (choose, type, options) => ({ choose, type, from: { optionSetType: 'options_array', options } })
const gearList = gear => Object.entries(gear).map(([id, quantity]) => ({ equipment: id.startsWith('gear.') ? id : 'gear.' + id, quantity }))

/** Completes the Acolyte of the SRD and adds the others after it. */
export function addBackgrounds(records) {
  const base = records.find(r => r.id === 'background.acolyte')
  base.startingEquipment.push(...gearList(acolyte.moreGear))
  base.feature = { name: acolyte.perk[0], description: [acolyte.perk[1]], uses: once }
  for (const b of rows) {
    records.push({
      id: 'background.' + b.id, name: b.name,
      startingProficiencies: [...b.skills.map(s => 'proficiency.skill-' + s), ...b.tools.map(t => 'proficiency.' + t)],
      ...(b.languages ? { languages: b.languages.map(l => 'language.' + l) } : {}),
      ...(b.choose ? { languageOptions: { choose: b.choose, type: 'languages', from: { optionSetType: 'resource_list', collection: 'languages' } } } : {}),
      startingEquipment: gearList(b.gear),
      startingGold: { quantity: b.gold, unit: 'gp' },
      startingEquipmentOptions: [],
      feature: { name: b.perk[0], description: [b.perk[1]], ...(b.always ? {} : { uses: once }) },
      personalityTraits: choice(2, 'personality_traits', strings(b.traits)),
      ideals: choice(1, 'ideals', b.ideals.map(([description, side]) => ({ optionType: 'ideal', description, alignments: leaning[side].map(a => 'alignment.' + a) }))),
      bonds: choice(1, 'bonds', strings(b.bonds)),
      flaws: choice(1, 'flaws', strings(b.flaws))
    })
  }
}
