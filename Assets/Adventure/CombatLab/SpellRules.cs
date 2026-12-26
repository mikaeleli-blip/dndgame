using System;

namespace Adventure.CombatLab
{
    // SRD 5.1 test kit. Aim and resolution deliberately share this one cell-center mask.
    public sealed partial class Arena
    {
        public bool singleAcid;
        public readonly bool[] saved = new bool[4];
        public bool Directional => action=="thunder" || action=="hands" || action=="lightning";
        public bool Area => Directional || action=="fire";

        public int AcidSecond(int aim)
        {
            var first=At(aim);
            if(singleAcid || first==null || first.enemy==current.enemy || first.hp==0)return -1;
            foreach(var u in units)
                if(u.enemy!=current.enemy && u.hp>0 && Dist(u.pos,aim)==1)return u.pos;
            return -1;
        }

        // Thunderwave is a forward-facing 3x3 square, snapped to the dominant axis.
        public int ThunderStep(int aim)
        {
            int dx=aim%10-current.pos%10,dy=aim/10-current.pos/10;
            return Math.Abs(dx)>Math.Abs(dy)?Math.Sign(dx):10*Math.Sign(dy);
        }

        public bool Covers(int aim,int square)
        {
            if((uint)aim>=100 || (uint)square>=100)return false;
            if(action=="fire")return InBlast(aim,square);
            if(action=="acid")return aim==square || AcidSecond(aim)==square;
            if(!Directional)return aim==square;
            int o=current.pos;
            if(aim==o || square==o)return false;
            int dx=aim%10-o%10,dy=aim/10-o/10;
            int x=square%10-o%10,y=square/10-o/10;
            if(action=="thunder"){
                int step=ThunderStep(aim);
                dx=step%10;dy=step/10;
            }
            int forward=x*dx+y*dy,side=Math.Abs(x*dy-y*dx);
            if(forward<=0)return false;
            if(action=="thunder")return forward<=3 && side<=1;
            int length2=dx*dx+dy*dy;
            if(action=="hands")return forward*forward<=9*length2 && 2*side<=forward;
            // A 100-foot beam always reaches this 50-foot board's edge.
            return 4*side*side<=length2;
        }

        bool TryPush(Unit u)
        {
            int dx=u.pos%10-current.pos%10, dy=u.pos/10-current.pos/10;
            int x=u.pos%10,y=u.pos/10, distance=Math.Max(Math.Abs(dx),Math.Abs(dy));
            for(int step=1;step<=2;step++){
                int nx=x+(int)Math.Round((double)dx*step/distance,MidpointRounding.AwayFromZero);
                int ny=y+(int)Math.Round((double)dy*step/distance,MidpointRounding.AwayFromZero);
                if((uint)nx>=10 || (uint)ny>=10 || At(ny*10+nx)!=null)break;
                u.pos=ny*10+nx;
            }
            return u.pos!=y*10+x;
        }

        string SavingSpell(int aim)
        {
            bool push=action=="thunder", negate=action=="acid"||action=="sacred";
            int count=action=="lightning"?8:action=="hands"?3:push?2:1;
            int sides=push||action=="sacred"?8:6;
            int damage=0;
            for(int i=0;i<count;i++)damage+=D(sides);
            string result=$"{Label(aim)} · {count}d{sides} = {damage}";
            int hits=0, pushed=0;
            // Pick both Acid Splash targets before the first one can fall.
            int second=action=="acid"?AcidSecond(aim):-1;
            for(int i=0;i<units.Length;i++){
                var u=units[i];
                if(u.hp==0 || (negate ? u.pos!=aim && u.pos!=second : !Covers(aim,u.pos)))continue;
                hits++;
                var roll=Save(u,push?"con":"dex");
                int modifier=roll.Modifier;
                saved[i]=roll.Outcome==RollOutcome.Success;
                string hit=negate && saved[i]?u.name+" unharmed":Damage(u,saved[i]?damage/2:damage,
                    push?"thunder":action=="acid"?"acid":action=="sacred"?"radiant":action=="hands"?"fire":"lightning");
                result+="\n"+hit+" · "+(push?"CON ":"DEX ")+roll.First+" + "+modifier+" vs 13 "+(saved[i]?"saved":"failed");
                if(push && !saved[i])pushed|=1<<i;
            }
            // Apply outward movement from the farthest row first, never stacking tokens.
            if(push)for(int row=3;row>=1;row--)for(int i=0;i<units.Length;i++){
                var u=units[i];
                if((pushed&(1<<i))==0 || Dist(u.pos,current.pos)!=row)continue;
                result+="\n"+u.name+(TryPush(u)?" pushed to "+Label(u.pos):" blocked");
                pushed &= ~(1<<i);
            }
            return hits==0?result+" · No targets":result;
        }

        // Test modifiers for the four premade units, independent of the campaign.
        static int Constitution(string id)=>id=="orc"?3:id=="knight"?2:id=="mage"?1:0;
    }
}
