using System;
using System.Collections.Generic;

namespace Adventure.CombatLab
{
    public sealed partial class Arena
    {
        public bool Template(SpellDef s,int p,int square)
        {
            if(p<0 || square<0 || p>=100 || square>=100)return false;
            int o=current.pos;
            int x=square%10-p%10,y=square/10-p/10;
            int dx=p%10-o%10,dy=p/10-o/10;
            int r=s.radius;
            var t=At(square);
            switch(s.target){
                case "allyburst":return t!=null && t.enemy==current.enemy && 25*(x*x+y*y)<=r*r;
                case "zone":case "burst":return 25*(x*x+y*y)<=r*r;
                case "aura":return 25*((x+dx)*(x+dx)+(y+dy)*(y+dy))<=r*r;
                case "chain":return t!=null && t.enemy!=current.enemy && Dist(p,square)*5<=r;
                case "enemies":case "allies":return t!=null && (t.enemy==current.enemy)==(s.target=="allies") && Dist(o,square)*5<=s.range;
                case "wall":return (Math.Abs(dx)>Math.Abs(dy)?x==0:y==0)&&Dist(p,square)*5<=r;
                case "cone":case "line":
                    int a=x+dx,b=y+dy,dot=a*dx+b*dy,side=Math.Abs(a*dy-b*dx),len=dx*dx+dy*dy;
                    if(dot<=0 || 25*dot*dot>len*s.range*s.range)return false;
                    return s.target=="cone"?2*side<=dot:4*side*side<=len;
                default:return square==p;
            }
        }
        string ValidSpell(SpellDef s,int p)
        {
            var u=At(p);
            if((s.target=="line"||s.target=="cone")&&p==current.pos)return "Aim away from the caster.";
            if(s.target!="line"&&s.target!="cone"&&Dist(current.pos,p)*5>s.range&&s.target!="aura")
                return "Outside the "+s.range+" ft range.";
            switch(s.target){
                case "self":case "aura":if(u!=current)return "Select the caster.";break;
                case "point":case "summon":if(u!=null||Obstacle(current,p)||InZone(p,"summon"))return "Select an empty square.";break;
                case "ally":case "allies":case "fallen":
                    if(u==null||u.enemy!=current.enemy)return "Choose an ally.";
                    if(s.target=="fallen" && u.hp!=0)return "Choose a fallen ally.";
                    if((s.tag=="heal"||s.tag=="regen"||s.tag=="revive")&&Has(u,"no-heal"))return "Chill Touch prevents healing.";
                    if(s.id=="warding-bond"&&u==current)return "Select another ally.";
                    break;
                case "any":if(u==null)return "Choose a unit.";break;
                case "enemy":case "enemies":case "multi":case "chain":
                    if(u==null||u.enemy==current.enemy||u.hp==0||Has(u,"banished"))return "Choose a living enemy.";break;
            }
            return "";
        }
        string Benefit(SpellDef s,Unit u,int i)
        {
            string tag=s.tag;
            switch(tag){
                case "heal":case "regen":case "revive":
                    int hp=RollDice(s.dice);
                    if(Has(u,"hope")&&s.dice.Contains("d")){
                        var f=s.dice.Split('d','+');hp=int.Parse(f[0])*int.Parse(f[1])+(f.Length>2?int.Parse(f[2]):0);
                    }
                    int actual=Mend(u,hp);
                    if(tag=="regen")AddEffect(s,i,tag);
                    if(s.id=="heal"||s.id=="mass-heal"||s.id=="wish")effects.RemoveAll(e=>e.target==i&&(e.tag=="blinded"||e.tag=="feeble"));
                    return u.name+" +"+actual+" HP";
                case "temporary":case "endurance":case "beast":
                    u.temp=Math.Max(u.temp,tag=="beast"?20:tag=="endurance"?RollDice("2d6"):RollDice(s.dice));
                    AddEffect(s,i,tag);
                    return u.name+" · "+u.temp+" temporary HP";
                case "restore":case "cleanse":case "uncurse":case "dispel":
                    if(tag=="dispel"&&Has(u,"aid"))RemoveAid(u);
                    int n=effects.RemoveAll(e=>e.target==i && (tag=="dispel"||tag=="uncurse"&&e.tag=="cursed"||
                        tag=="cleanse"&&units[e.owner].enemy!=u.enemy||tag=="restore"&&(e.tag=="paralyzed"||e.tag=="blinded"||e.tag=="weak")));
                    if(tag=="dispel"||tag=="cleanse")u.slowed=false;
                    return u.name+" · "+n+" removed";
                case "aid":
                    if(!Has(u,"aid")){u.max+=5;u.hp+=5;}
                    break;
                case "hero":u.temp=Math.Max(u.temp,3);effects.Remove(Status(u,"frightened"));break;
                case "freedom":effects.Remove(Status(u,"restrained"));break;
                case "stop":bonusActions+=D(4)+1;return bonusActions+" extra actions";
                case "haste":if(current==u)bonusActions++;break;
                case "poison-ward":effects.Remove(Status(u,"weak"));break;
            }
            AddEffect(s,i,tag,0,tag=="mirror"?3:0);
            if(current==u)steps=Math.Max(0,Speed(u)-(6-Math.Min(6,steps)));
            return u.name+" · "+s.name;
        }
        string Cast(SpellDef s,int p)
        {
            if(s.concentration)effects.RemoveAll(e=>e.owner==active && e.spell.concentration);
            if(s.target=="point"){
                current.pos=p;affected[active]=true;return current.name+" to "+Label(p);
            }
            if(s.tag=="daylight"){
                int n=effects.RemoveAll(e=>e.tag=="obscured"&&Template(s,p,e.center));
                return Label(p)+" · "+n+" darkness zones cleared";
            }
            bool zone=s.target=="zone"||s.target=="summon"||s.target=="wall"||s.tag=="zone"||s.tag=="ice"||
                s.tag=="spikes"||s.tag=="wall"||s.tag=="antimagic"||s.tag=="restrain"||s.tag=="guardians"||s.id=="web"||s.id=="entangle";
            if(zone){
                var cells=new bool[100];
                for(int q=0;q<100;q++)cells[q]=Template(s,p,q);
                AddEffect(s,-1,s.tag,0,0,cells,p);
                if(s.tag=="guardians")return "Spirit Guardians · Aura active";
                if(s.target=="zone"||s.target=="summon"||s.tag=="spikes"||s.tag=="antimagic"||s.tag=="wall"&&s.dice=="0")
                    return Label(p)+" · "+s.name+" placed";
            }
            int damage=s.dice=="0"||s.kind=="heal"||s.tag=="temporary"?0:RollDice(s.dice);
            int budget=s.id=="sleep"?RollDice("5d8"):s.id=="color-spray"?RollDice("6d10"):-1;
            var targets=new List<int>();
            for(int i=0;i<units.Length;i++){
                Unit t=units[i];
                if(!Template(s,p,t.pos))continue;
                if(t.hp==0&&s.target!="fallen"&&s.kind!="heal"&&s.tag!="aid")continue;
                if(s.tag=="guardians"&&t.enemy==current.enemy || s.id=="slow"&&t.enemy==current.enemy)continue;
                if(s.target=="aura" && s.kind=="ward" && t.enemy!=current.enemy)continue;
                targets.Add(i);
            }
            if(budget>=0)targets.Sort((a,b)=>units[a].hp.CompareTo(units[b].hp));
            string detail="";
            int count=0,misses=0;
            foreach(int i in targets){
                Unit t=units[i];
                if(budget>=0){ if(budget<t.hp)break;budget-=t.hp; }
                affected[i]=true;count++;
                if(s.target=="ally"||s.target=="allies"||s.target=="self"||s.target=="fallen"||s.target=="any"||s.target=="allyburst"||s.kind=="ward"||s.tag=="aim"||s.tag=="mark"||s.tag=="counter"){
                    detail+="\n"+Benefit(s,t,i);continue;
                }
                int amount=s.tag=="fear"?0:damage;
                string check="";
                bool attack=s.roll=="attack"||s.roll=="melee";
                if(attack){
                    bool near=s.roll=="attack"&&Array.Exists(units,x=>x.enemy!=current.enemy&&x.hp>0&&Dist(x.pos,current.pos)<=1);
                    int hits=0; amount=0;
                    for(int r=0;r<(s.tag=="rays3"?3:1);r++){
                        var roll=Strike(t,5,near);
                        bool crit=roll.Outcome==RollOutcome.CriticalHit;
                        check+=" d20 "+roll.Kept+(crit?" crit":"");
                        if(roll.Outcome==RollOutcome.Miss)continue;
                        hits++;Critical|=crit;amount+=RollDice(s.dice,crit);
                    }
                    if(hits==0){
                        misses++;
                        detail+="\nMiss ·"+check;
                        if(s.tag=="acid-arrow")detail+=" · "+Damage(t,damage/2,s.kind);
                        continue;
                    }
                }else if(s.roll!="auto"){
                    var roll=Save(t,s.roll);
                    saved[i]=roll.Outcome==RollOutcome.Success;
                    check=" "+s.roll.ToUpperInvariant()+" "+roll.Total+" vs 13"+(saved[i]?" saved":" failed");
                    if(saved[i] && s.tag!="feeble"){
                        switch(s.tag){
                            case "negate":case "mock":case "restrain":case "fear":case "disintegrate":case "word":case "storm":
                                amount=0;break;
                            default:amount/=2;break;
                        }
                    }
                }
                string tag=s.tag;
                if(tag=="kill"&&t.hp<=100)amount=t.hp+t.temp;
                if(tag=="word"&&!saved[i]){
                    if(t.hp<=20)amount=t.hp+t.temp;
                    else tag=t.hp<=30?"stunned":t.hp<=40?"blinded":t.hp<=50?"deaf":"";
                }
                if(tag=="harm")amount=Math.Min(amount,Math.Max(0,t.hp-1));
                if(tag=="prism"){
                    int color=D(8);check+=" ray "+color;
                    if(color==6||color==7){amount=0;tag=color==6?"restrained":"blinded";}
                    if(color==8)amount*=2;
                }
                int hp=t.hp;
                detail+="\n"+(amount>0?Damage(t,amount,s.kind):t.name)+check;
                if(tag=="drain")detail+=" · Drained "+Mend(current,(hp-t.hp)/2);
                if(saved[i]||t.hp==0)continue;
                if(tag=="push"){if(!Has(t,"feather"))TryPush(t);continue;}
                if(tag=="blind")tag="blinded";
                if(tag=="fear")tag="frightened";
                if(tag=="restrain")tag="restrained";
                if(tag=="storm")tag="deaf";
                if(tag=="frightened"&&Has(t,"hero") || tag=="restrained"&&Has(t,"freedom") ||
                    (tag=="charmed"||tag=="dominate")&&Has(t,"mind"))continue;
                switch(tag){
                    case "":case "rays3":case "wall":case "ice":case "zone":case "guardians":case "meteor":
                    case "rebuke":case "negate":case "disintegrate":case "kill":case "harm":case "word":case "prism":
                    case "drain":case "fire-shield":break;
                    default:AddEffect(s,i,tag);detail+=" · "+tag;break;
                }
            }
            Missed=count>0 && misses==count;
            return detail==""?Label(p)+" · No targets":detail.TrimStart();
        }
    }
}
