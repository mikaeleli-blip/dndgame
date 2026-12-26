using System.Collections.Generic;
namespace Adventure.CombatLab
{
    public sealed class SpellDef
    {
        public string id, key, name, kind, target, roll, dice, tag, note;
        public int level, range, radius, rounds;
        public bool legacy, concentration;
        public bool Field => target=="burst"||target=="zone"||target=="cone"||target=="line"||target=="aura"||target=="wall";
    }
    public static partial class SpellBook
    {
        public static readonly List<SpellDef> All=new List<SpellDef>();
        static readonly Dictionary<string,SpellDef> index=new Dictionary<string,SpellDef>();
        static SpellBook()
        {
            AddDamage();AddControl();AddSupport();
            Classic("acid-splash","acid","Acid Splash",0,"acid");
            Classic("ray-of-frost","frost","Ray of Frost",0,"cold");
            Classic("sacred-flame","sacred","Sacred Flame",0,"radiant");
            Classic("fire-bolt","bolt","Fire Bolt",0,"fire");
            Classic("magic-missile","missile","Magic Missile",1,"force");
            Classic("cure-wounds","heal","Cure Wounds",1,"heal");
            Classic("burning-hands","hands","Burning Hands",1,"fire");
            Classic("thunderwave","thunder","Thunderwave",1,"thunder");
            Classic("lightning-bolt","lightning","Lightning Bolt",3,"lightning");
            Classic("fireball","fire","Fireball",3,"fire");
            All.Sort((a,b)=>a.level!=b.level?a.level.CompareTo(b.level):string.CompareOrdinal(a.name,b.name));
            foreach(var s in All)s.concentration=Concentration.Contains(s.id);
        }
        static void Classic(string id,string key,string name,int level,string kind)
        {
            var s=new SpellDef{id=id,key=key,name=name,level=level,kind=kind,legacy=true,target="classic",note=""};
            All.Add(s);index.Add(key,s);
        }
        static void Add(string id,int level,string name,string kind,string target,int range,int radius,string roll,string dice,string tag,int rounds,string note)
        {
            var s=new SpellDef{id=id,key=id,name=name,level=level,kind=kind,target=target,range=range,radius=radius,
                roll=roll,dice=dice,tag=tag,rounds=rounds,note=note};
            if(id=="heal")s.key="spell.heal";
            All.Add(s);index.Add(s.key,s);
        }
        public static SpellDef Find(string key)=>index.TryGetValue(key,out var s)?s:null;
        public static SpellDef Extra(string key){var d=Find(key);return d!=null&&!d.legacy?d:null;}
    }
}
