const fs=require('node:fs'),path=require('node:path')
const root=path.resolve(__dirname,'../..'),lab=path.join(root,'Assets/Adventure/CombatLab')
const read=f=>fs.readFileSync(path.join(lab,f),'utf8')
const data=Array.from({length:10},(_,i)=>require('../../Compendium/spells/level-'+i+'.json')).flat()
const initial='fireball fire-bolt cure-wounds magic-missile'.split(' ')
const extra='acid-splash ray-of-frost sacred-flame burning-hands thunderwave lightning-bolt'.split(' ')
const utility=new Set(`dancing-lights druidcraft guidance light mage-hand mending message prestidigitation thaumaturgy alarm comprehend-languages create-or-destroy-water detect-evil-and-good detect-magic detect-poison-and-disease disguise-self floating-disk identify illusory-script purify-food-and-drink speak-with-animals unseen-servant animal-messenger arcane-lock arcanists-magic-aura augury continual-flame detect-thoughts find-traps gentle-repose knock locate-animals-or-plants locate-object magic-mouth pass-without-trace rope-trick zone-of-truth clairvoyance create-food-and-water meld-into-stone nondetection sending speak-with-dead speak-with-plants tongues water-breathing water-walk arcane-eye divination fabricate locate-creature private-sanctum secret-chest awaken commune commune-with-nature contact-other-plane creation dream hallow legend-lore passwall raise-dead reincarnate scrying seeming telepathic-bond teleportation-circle tree-stride find-the-path forbiddance guards-and-wards heroes-feast instant-summons move-earth transport-via-plants wind-walk magnificent-mansion resurrection sequester teleport clone control-weather demiplane glibness astral-projection true-resurrection`.split(' '))
const defs=new Map()
for(const file of ['DamageBook.cs','ControlBook.cs','SupportBook.cs']){
 if(!fs.existsSync(path.join(lab,file)))continue
 for(const m of read(file).matchAll(/Add\(("[^\n]+?)\);/g)){
  let a=JSON.parse('['+m[1]+']')
  if(!data.some(x=>x.id==='spell.'+a[0]&&x.level===a[1])||defs.has(a[0]))throw Error('Invalid or duplicate '+a[0])
  defs.set(a[0],a)
 }
}
const report=process.argv[2]?fs.readFileSync(process.argv[2],'utf8'):''
const tested=new Set(Array.from(report.matchAll(/\[SpellCheck\] PASS ([a-z-]+)/g),m=>m[1]))
const rows=[],off=[],pending=[],partial=[]
for(const s of data){
 let id=s.id.slice(6),a=defs.get(id)
 if(!a&&utility.has(id)){off.push(s.name); continue}
 const ok=tested.has(id),old=initial.includes(id),assigned=!!a||extra.includes(id)||old
 let stage=ok?'Play tested':assigned?'Verify':'Open'
 if(!ok)pending.push(id)
 if(a?.[11])partial.push(id)
 rows.push([s.level,'['+s.name+'](level-'+s.level+'.md#'+id+')',old?'Existing':'New',stage,a?.[11]||(!assigned?'Implement targeting, resolution and animation.':'')])
}
let body='# Combat spell checklist\n\nThe [2014 SRD 5.1 catalog](README.md) has '+data.length+' records. This audit includes '+rows.length+' combat and combat-preparation spells. '+off.length+' travel, exploration, downtime and other situational spells are listed separately. Sources and attribution are in [SOURCES.md](../SOURCES.md).\n\n'
body+='At intake, four spells had been play tested and '+(rows.length-4)+' still needed implementation or verification. '+(rows.length-pending.length)+' now have recorded Unity checks. '+pending.length+' still need checks.\n\n'
body+='A Play tested row means the sandbox accepted a target, ran the effect and applied its outcome in Play mode. The last column records remaining differences from the tabletop rules. Base casts use the four test creatures, DC 13 and +5 spell attacks. The arena does not enforce character class, spell slots, material costs or higher-level casting.\n\n'
for(let i=0;i<10;i++)body+='## '+(i?'Level '+i:'Cantrips')+'\n\nSpell | At intake | Sandbox | Limitations or work remaining\n---|---|---|---\n'+rows.filter(r=>r[0]===i).map(r=>r.slice(1).join(' | ').trimEnd()).join('\n')+'\n\n'
body+='## Other uses\n\nThese can have situational combat applications, particularly during preparation. They are outside the direct combat checklist.\n\n'+off.join(', ')+'.\n'
fs.writeFileSync(path.join(root,'Compendium/spells/combat-checklist.md'),body)
console.log({combat:rows.length,other:off.length,defined:defs.size,testsPending:pending.length,limits:partial.length})
console.log('Missing definitions:',pending.filter(id=>!defs.has(id)&&!extra.includes(id)&&!initial.includes(id)).join(' '))
