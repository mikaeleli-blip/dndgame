using System;
using System.Collections.Generic;

namespace Adventure.CombatLab
{
    public sealed partial class Arena
    {
        public sealed class Effect
        {
            public SpellDef spell;
            public int owner, target, rounds, charges, center;
            public string tag;
            public bool[] cells;
            public Effect Copy() => (Effect)MemberwiseClone(); // cell masks are immutable
        }
        public readonly List<Effect> effects=new List<Effect>();
        public readonly bool[] affected=new bool[4];
        public int bonusActions;
        public SpellDef Selected=>SpellBook.Extra(action);
        public Effect Status(Unit u,string tag){
            foreach(var e in effects) if(e.target>=0 && units[e.target]==u && e.tag==tag)return e;
            return null;
        }
        public bool Has(Unit u,string tag)=>Status(u,tag)!=null;
        public bool InZone(int pos,string tag){
            foreach(var e in effects)if(e.cells!=null&&e.tag==tag&&e.cells[pos])return true;
            return false;
        }
        public string StatusText(Unit u){
            var s=u.slowed?"Frost -10 ft":"";
            foreach(var e in effects) if(e.target>=0?units[e.target]==u:e.cells[u.pos])
                s+=(s.Length>0?", ":"")+e.spell.name+" ("+e.rounds+")";
            return s;
        }
        public int Armor(Unit u){
            int ac=u.ac;
            if(Has(u,"armor"))ac=Math.Max(ac,13+u.dex);
            if(Has(u,"bark"))ac=Math.Max(ac,16);
            return ac+(Has(u,"shield")?5:0)+(Has(u,"faith")?2:0)+(Has(u,"haste")?2:0)+(Has(u,"bond")?1:0)-
                (Has(u,"slowed")?2:0)+(Has(u,"shelter")?2:0);
        }
        public int Speed(Unit u){
            if(Disabled(u)||Has(u,"restrained")&&!Has(u,"freedom"))return 0;
            int n=Has(u,"flight")?12:Has(u,"gas")?2:6;
            n+=Has(u,"speed")?2:0;
            if(u.slowed)n-=2;
            if(Has(u,"slowed")||Has(u,"prone"))n/=2;
            if(Has(u,"haste"))n*=2;
            if(Has(u,"dash"))n*=2;
            return Math.Max(0,n);
        }
        public bool Disabled(Unit u)=>Has(u,"stunned")||Has(u,"paralyzed")||Has(u,"incapacitated")||Has(u,"banished")||Has(u,"sleep");
        bool Obstacle(Unit u,int p)=>InZone(p,"wall")&&!Has(u,"phase")&&!Has(u,"climb");
        int Terrain(Unit u,int p){
            if(Has(u,"freedom")||Has(u,"flight")||Has(u,"jump")||Has(u,"climb"))return 1;
            return InZone(p,"terrain")||InZone(p,"ice")||InZone(p,"spikes")||
                InZone(p,"restrain")||InZone(p,"restrained")?2:1;
        }
        int RollDice(string formula,bool critical=false)
        {
            int total=0;
            foreach(var piece in formula.Split('+')){
                int sep=piece.IndexOf('d');
                if(sep<0){total+=int.Parse(piece);continue;}
                int count=int.Parse(piece.Substring(0,sep))*(critical?2:1),sides=int.Parse(piece.Substring(sep+1));
                for(int n=0;n<count;n++)total+=D(sides);
            }
            return total;
        }
        int SaveBonus(Unit u,string ability){
            int value=ability=="dex"?u.dex:ability=="con"?Constitution(u.id):ability=="str"?(u.id=="orc"||u.id=="knight"?3:0):
                ability=="int"?(u.id=="mage"?3:0):1;
            if(Has(u,"bless"))value+=D(4);
            if(Has(u,"bane"))value-=D(4);
            if(Has(u,"bond"))value++;
            if(Has(u,"slowed")&&ability=="dex")value-=2;
            if(Has(u,"save-d4")){value+=D(4);effects.Remove(Status(u,"save-d4"));}
            return value;
        }
        D20Result Save(Unit u,string ability,int dc=13){
            bool adv=Has(u,"holy")||Has(u,"foresight")||(Has(u,"hope")&&ability=="wis")||(Has(u,"haste")&&ability=="dex");
            bool dis=Has(u,"cursed")||(Has(u,"restrained")&&ability=="dex");
            return D20.Roll(RollKind.Save,SaveBonus(u,ability),dc,adv,dis,D20Face);
        }
        D20Result Strike(Unit u,int bonus,bool near){
            bool sight=Has(current,"sight");
            var help=Status(u,"familiar-help");
            bool assisted=help!=null && units[help.owner].enemy==current.enemy;
            var aim=Status(u,"aim");
            bool aimed=aim!=null && aim.owner==active && aim.rounds==1;
            bool adv=Has(current,"foresight")||Has(current,"invisible")||Has(current,"greater-invisible")||
                assisted||Has(u,"outlined")||Has(u,"guide")||aimed||Disabled(u)||Has(u,"restrained")||Has(u,"blinded");
            bool dis=near||Has(current,"mock")||Has(current,"blinded")||Has(current,"frightened")||Has(current,"restrained")||
                Has(current,"confused")||Has(u,"foresight")||Has(u,"protection")||Has(u,"holy")||Has(u,"phase")||Has(u,"sanctuary")||
                (!sight&&(Has(u,"blur")||Has(u,"invisible")||Has(u,"greater-invisible")||Has(current,"illusion")||
                   InZone(u.pos,"obscured")||InZone(current.pos,"obscured")||InZone(current.pos,"illusion")));
            if(assisted)effects.Remove(help);
            if(aimed)effects.Remove(aim);
            effects.Remove(Status(current,"mock"));effects.Remove(Status(current,"invisible"));effects.Remove(Status(u,"guide"));
            if(Has(current,"bless"))bonus+=D(4);
            if(Has(current,"bane"))bonus-=D(4);
            if(Has(current,"weapon"))bonus++;
            var mirror=Status(u,"mirror");
            int ac=Armor(u);
            if(mirror!=null && D(20)>=(mirror.charges==3?6:mirror.charges==2?8:11)){
                if(--mirror.charges<=0)effects.Remove(mirror);
                ac=99;
            }
            return D20.Roll(RollKind.Attack,bonus,ac,adv,dis,D20Face);
        }
        int Mend(Unit u,int n){
            if(Has(u,"no-heal"))return 0;
            int amount=Math.Min(u.max-u.hp,Math.Max(0,n));
            u.hp+=amount;return amount;
        }
        string Damage(Unit u,int n,string kind="physical"){
            if(Has(u,"banished")||Has(u,"globe")&&(SpellBook.Find(action)?.level??10)<6)return u.name+" protected";
            if(Has(u,"mind")&&kind=="psychic")n=0;
            if((kind=="physical"&&(Has(u,"stone")||Has(u,"gas")))||(kind=="poison"&&Has(u,"poison-ward"))||
                (kind=="fire"&&Has(u,"energy"))||Has(u,"bond"))n/=2;
            var bond=Status(u,"bond");
            int absorbed=Math.Min(n,u.temp);n-=absorbed;u.temp-=absorbed;
            // Transfer the resisted amount only once, even if two units bonded each other.
            if(bond!=null && units[bond.owner]!=u)ApplyLoss(units[bond.owner],n+absorbed);
            ApplyLoss(u,n);
            return u.name+" -"+n+" HP"+(absorbed>0?" ("+absorbed+" absorbed)":"")+(u.hp==0?" (down)":"");
        }
        void ApplyLoss(Unit u,int n){
            if(n<=0)return;
            int at=Array.IndexOf(units,u);
            u.hp=Math.Max(0,u.hp-n);
            if(u.hp==0&&Has(u,"death")){u.hp=1;effects.Remove(Status(u,"death"));}
            effects.RemoveAll(e=>e.target==at&&(e.tag=="sleep"||e.spell.id=="hypnotic-pattern"||
                e.spell.id=="modify-memory"||e.spell.id=="calm-emotions"));
            if(u.hp==0 || (effects.Exists(e=>e.owner==at&&e.spell.concentration)&&
                Save(u,"con",Math.Max(10,n/2)).Outcome!=RollOutcome.Success))
                effects.RemoveAll(e=>e.owner==at&&(e.spell.concentration||u.hp==0&&e.tag=="bond"));
            lastLayout=-1;
        }
        void AddEffect(SpellDef s,int target,string tag,int rounds=0,int charges=0,bool[] cells=null,int center=0){
            if(s.concentration&&(current.hp==0||Disabled(current)))return;
            // Duration decrements as the owner starts a turn. True Strike is usable on that next turn.
            if(tag=="aim")rounds=2;
            effects.RemoveAll(e=>e.target==target&&e.tag==tag&&(target>=0||e.owner==active));
            effects.Add(new Effect{spell=s,target=target,owner=active,tag=tag,rounds=Math.Max(1,rounds>0?rounds:s.rounds),charges=charges,cells=cells,center=center});
            if(target>=0&&Disabled(units[target]))effects.RemoveAll(e=>e.owner==target&&e.spell.concentration);
            lastLayout=-1;
        }
        static void RemoveAid(Unit u){
            u.max=Math.Max(1,u.max-5);
            u.hp=Math.Min(u.hp,u.max);
        }
        void NoteTick(string entry){
            history.Insert(0,entry);
            if(history.Count>100)history.RemoveRange(100,history.Count-100);
        }
        // Called before the turn rotates, including when the current unit cannot act.
        void EndTurn(){
            if(current.hp<=0)return;
            foreach(var e in effects.ToArray()){
                if(e.target!=active || !effects.Contains(e))continue;
                string ability;
                switch(e.spell.id){
                    case "hold-person":case "hold-monster":case "slow":case "confusion":
                    case "hideous-laughter":case "compulsion":case "weird":case "phantasmal-killer":
                        ability="wis";break;
                    case "blindness-deafness":case "power-word-stun":case "ray-of-enfeeblement":case "sunburst":
                        ability="con";break;
                    default:continue;
                }
                var save=Save(current,ability);
                bool success=save.Outcome==RollOutcome.Success;
                if(success)effects.Remove(e);
                else if(e.spell.tag=="fear")
                    NoteTick(e.spell.name+" · "+Damage(current,RollDice(e.spell.dice),"psychic"));
                NoteTick(current.name+" · "+e.spell.name+" · "+ability.ToUpperInvariant()+" "+save.Total+
                    (success?" saved, effect ended":" failed"));
            }
        }
        // A skipped dead caster still has a duration slot for non-concentration effects.
        bool DurationTick(int owner){
            for(int i=0;i<units.Length;i++){
                int next=(owner+i)%units.Length;
                if(units[next].hp>0)return next==active;
            }
            return false;
        }
        void Tick()
        {
            lastLayout=-1;
            effects.RemoveAll(e=>units[e.owner].hp==0&&(e.spell.concentration||e.tag=="bond"));
            foreach(var e in effects.ToArray()){
                if(!effects.Contains(e))continue;
                var u=current;
                if(e.tag=="guardians" && e.cells!=null && u.enemy!=units[e.owner].enemy && e.cells[u.pos]){
                    int n=RollDice(e.spell.dice);
                    if(Save(u,"wis").Outcome==RollOutcome.Success)n/=2;
                    NoteTick(e.spell.name+" · "+Damage(u,n,"radiant"));
                }
                if(e.cells!=null && e.cells[u.pos] && e.tag=="zone" && u.hp>0){
                    int damage=RollDice(e.spell.dice);
                    if(Save(u,e.spell.roll).Outcome==RollOutcome.Success)damage/=2;
                    NoteTick(e.spell.name+" · "+Damage(u,damage,e.spell.kind));
                }
                if(e.target==active && u.hp>0){
                    if(e.tag=="regen")Mend(u,1);
                    if(e.tag=="hero")u.temp=Math.Max(u.temp,3);
                    if(e.tag=="acid-arrow"){NoteTick("Acid · "+Damage(u,RollDice("2d4"),"acid"));effects.Remove(e);}
                }
                if(!effects.Contains(e)||!DurationTick(e.owner))continue;
                if(e.tag=="summon"&&e.owner==active&&u.hp>0){
                    Unit closest=null;int dist=99;
                    foreach(var foe in units)if(foe.enemy!=u.enemy&&foe.hp>0&&!Has(foe,"banished")&&Dist(foe.pos,e.center)<dist){closest=foe;dist=Dist(foe.pos,e.center);}
                    if(closest!=null){
                        bool guard=e.spell.id=="guardian-of-faith",hound=e.spell.id=="faithful-hound";
                        if(dist>(guard?2:1)&&!guard&&!hound){
                            int best=e.center;
                            for(int p=0;p<100;p++)if(At(p)==null&&!Obstacle(u,p)&&Dist(p,e.center)<=6&&Dist(p,closest.pos)<Dist(best,closest.pos))best=p;
                            e.center=best; e.cells=new bool[100];e.cells[best]=true;dist=Dist(best,closest.pos);
                        }
                        if(dist<=1 && e.spell.id=="find-familiar"){
                            AddEffect(e.spell,Array.IndexOf(units,closest),"familiar-help",1);
                            NoteTick(e.spell.name+" · Help against "+closest.name+" on the next attack");
                        }else if(dist<=(guard?2:1)){
                            int n=guard?(Save(closest,"dex").Outcome==RollOutcome.Success?10:20):hound?RollDice("4d8"):RollDice("1d6")+Math.Max(1,e.spell.level);
                            NoteTick(e.spell.name+" · "+Damage(closest,n,guard?"radiant":"physical"));
                            if(guard&&(e.charges+=n)>=60)effects.Remove(e);
                        }
                    }
                }
                if(--e.rounds<=0 && effects.Remove(e) && e.tag=="aid")RemoveAid(units[e.target]);
            }
            bonusActions=Has(current,"haste")?1:0;
        }
    }
}
