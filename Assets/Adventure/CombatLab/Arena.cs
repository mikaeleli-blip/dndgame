using System;
using System.Collections.Generic;

namespace Adventure.CombatLab
{
    /// <summary>50 ft test arena. Each square is 5 ft. SRD 5.1 attribution in Compendium/SOURCES.md.</summary>
    public sealed partial class Arena
    {
        public sealed class Unit
        {
            public readonly string id, name;
            public readonly int ac, dex;
            public int max, temp;
            public readonly bool enemy;
            public int pos, hp;
            public bool slowed;
            internal readonly string[] kit;

            internal Unit(string id, string name, int pos, int hp, int ac, int dex, bool enemy, params string[] kit)
            {
                this.id = id;
                this.name = name;
                this.pos = pos;
                this.hp = max = hp;
                this.ac = ac;
                this.dex = dex;
                this.enemy = enemy;
                this.kit = kit;
            }
        }

        public readonly Unit[] units = {
            new Unit("mage", "Wizard", 72, 28, 12, 2, false, "move", "staff", "bolt", "missile", "fire", "heal",
                "lightning", "frost", "hands", "thunder", "acid", "sacred"),
            new Unit("knight", "Knight", 54, 42, 17, 1, false, "move", "blade", "bow", "heal"),
            new Unit("goblin", "Goblin", 25, 24, 14, 2, true, "move", "knife", "bow"),
            new Unit("orc", "Orc", 47, 48, 13, 1, true, "move", "axe", "bow")
        };
        public Unit current => units[active];
        public string[] Kit => current.kit;
        public readonly List<string> history = new List<string>();
        public int active, round = 1, steps = 6;
        public bool spent, turns;
        public bool Missed { get; private set; }
        public bool Critical { get; private set; }
        public string action = "move";
        public string equipped="";
        public int frostCaster=0;

        readonly Random rng;
        public Arena() : this(new Random()) {}
        public Arena(Random rng) { this.rng = rng ?? throw new ArgumentNullException(nameof(rng)); }

        // Roll once against an isolated copy. Only the animation's impact commits the new state.
        public Arena ResolveAtImpact(int p)
        {
            var next = new Arena(rng) {
                active=active, round=round, steps=steps, spent=spent, turns=turns, action=action, singleAcid=singleAcid
            };
            next.history.AddRange(history);
            next.equipped=equipped; next.frostCaster=frostCaster;
            next.bonusActions=bonusActions;
            foreach(var e in effects)next.effects.Add(e.Copy());
            for(int i=0;i<units.Length;i++){
                next.units[i].max=units[i].max;
                next.units[i].temp=units[i].temp;
                next.units[i].pos=units[i].pos;
                next.units[i].hp=units[i].hp;
                next.units[i].slowed=units[i].slowed;
            }
            next.Play(p);
            return next;
        }
        int D(int sides) => rng.Next(1, sides + 1);
        int D20Face() => D(20);

        public static string Title(string key)
        {
            switch (key)
            {
                case "move": return "Move";
                case "staff": return "Quarterstaff";
                case "blade": return "Longsword";
                case "knife": return "Scimitar";
                case "axe": return "Greataxe";
                case "bow": return "Shortbow";
                case "bolt": return "Fire Bolt";
                case "missile": return "Magic Missile";
                case "fire": return "Fireball";
                case "heal": return "Cure Wounds";
                case "lightning": return "Lightning Bolt";
                case "frost": return "Ray of Frost";
                case "thunder": return "Thunderwave";
                case "hands": return "Burning Hands";
                case "sacred": return "Sacred Flame";
                case "acid": return "Acid Splash";
                default: return SpellBook.Find(key)?.name??key;
            }
        }

        public static string Label(int p) => $"{(char)('A' + p % 10)}{p / 10 + 1}";
        public static int Dist(int a, int b) => Math.Max(Math.Abs(a % 10 - b % 10), Math.Abs(a / 10 - b / 10));
        public static bool InBlast(int a, int b)
        {
            int dx = a % 10 - b % 10, dy = a / 10 - b / 10;
            return dx * dx + dy * dy <= 16;
        }

        public Unit At(int p)
        {
            foreach (var u in units) if (u.pos == p) return u;
            return null;
        }

        // Flood once per distinct board configuration, even when the UI queries all cells each frame.
        static readonly int[] Directions = { -10, 1, 10, -1, -11, -9, 9, 11 };
        readonly int[] cost = new int[100], prev = new int[100];
        long lastLayout = -1;
        public int MoveCost(int p)
        {
            if ((uint)p >= 100 || current.hp <= 0) return -1;
            long layout = active;
            foreach (var u in units)
                layout = layout * 200 + u.pos + (u.hp > 0 ? 100 : 0);
            if (layout != lastLayout)
            {
                lastLayout = layout;
                for (int i = 0; i < 100; i++) cost[i] = -1;
                var done=new bool[100];
                cost[current.pos] = 0;
                for (int head = 0; head < 100; head++)
                {
                    int from=-1;
                    for(int q=0;q<100;q++)if(!done[q]&&cost[q]>=0&&(from<0||cost[q]<cost[from]))from=q;
                    if(from<0)break;
                    done[from]=true;
                    foreach (int offset in Directions)
                    {
                        int next = from + offset;
                        if ((uint)next >= 100 || done[next] || Dist(from, next) > 1 || Obstacle(current,next)) continue;
                        var other = At(next);
                        if (other != null && other.hp > 0 && other.enemy != current.enemy) continue;
                        int candidate=cost[from]+Terrain(current,next);
                        if(cost[next]<0||cost[next]>candidate){cost[next]=candidate;prev[next]=from;}
                    }
                }
            }
            return cost[p] > steps ? -1 : cost[p];
        }
        public bool CanMove(int p) => At(p) == null && MoveCost(p) > 0;

        void Refresh()
        {
            steps = Speed(current);
            spent = false;
            action = "move";
        }

        public void Mode(bool turns)
        {
            if (this.turns == turns) return;
            this.turns = turns;
            bonusActions=Has(current,"haste")?1:0;
            round = 1;
            Refresh();
        }

        public void Next()
        {
            EndTurn();
            int previous=active;
            for (int i = 1; i <= units.Length; i++)
            {
                int next = (previous + i) % units.Length;
                if(next==frostCaster)foreach(var u in units)u.slowed=false;
                if (units[next].hp <= 0) continue;
                if (next <= active) round++;
                active = next;
                equipped="";
                Tick();
                if(current.hp<=0)continue;
                Refresh();
                return;
            }
        }

        public string Issue(int p)
        {
            if ((uint)p >= 100) return "Choose a square on the grid.";
            Unit target = At(p);
            if (action == "move" && !turns && target != null && target.hp > 0) return "";
            if (current.hp <= 0) return "Unit down. Reset to try again.";
            if(Disabled(current))return "Unable to act. Advance to the next unit.";
            if (action == "move")
            {
                if (target != null) return turns ? "Occupied. Use End turn to switch units." : "Unit down. Use Cure Wounds.";
                return CanMove(p) ? "" : "Out of movement range.";
            }
            if (spent) return "Action used. Move or end your turn.";
            if(SpellBook.Find(action)!=null){
                if(InZone(current.pos,"antimagic") || InZone(current.pos,"silence") || Has(current,"feeble"))return "Spellcasting suppressed.";
                if(InZone(p,"antimagic"))return "Target is in antimagic.";
            }
            if((Has(current,"charmed")||Has(current,"dominate")) && target!=null&&target.enemy!=current.enemy)
                return "This unit cannot attack its charmer.";
            if(Selected!=null)return ValidSpell(Selected,p);
            if (Array.IndexOf(Kit, action) < 0 && (equipped!=action||SpellBook.Find(action)==null)) return "Choose an available action.";
            if (action == "fire") return "";
            if (Directional) return p==current.pos ? "Aim away from the caster." : "";
            if (target == null) return "Choose a unit.";
            if (action == "heal")
            {
                if (target.enemy != current.enemy) return "Choose yourself or an ally.";
                if(Has(target,"no-heal"))return "Chill Touch blocks healing.";
                if (target.hp >= target.max) return "Already at full health.";
            }
            else if (target.enemy == current.enemy || target.hp <= 0) return "Choose a living enemy.";
            if (action=="frost" || action=="sacred" || action=="acid")return "";
            if (action != "bow" && action != "bolt" && action != "missile" && Dist(current.pos, p) > 1)
                return "Out of reach. Move within 5 ft.";
            return "";
        }

        string Attack(Unit target)
        {
            int sides = 6, mod = 2;
            switch (action)
            {
                case "staff": mod = 1; break;
                case "blade": sides = 8; mod = 3; break;
                case "axe": sides = 12; mod = 3; break;
                case "bolt": sides = 10; mod = 0; break;
                case "frost": sides = 8; mod = 0; break;
            }
            bool near = false;
            if (action == "bow" || action == "bolt" || action == "frost")
                foreach (var t in units)
                    if (t.hp > 0 && t.enemy != current.enemy && Dist(t.pos, current.pos) <= 1) near = true;
            int bonus = action == "bolt" || action=="frost" ? 5 : mod + 2;
            if(action=="staff"&&Has(current,"club")){sides=8;mod=3;bonus=5;}
            var roll = Strike(target,bonus,near);
            string dice = roll.Second.HasValue ? $"({roll.First}, {roll.Second}) keep {roll.Kept}" : roll.First.ToString();
            string check = $"d20 {dice} + {roll.Modifier} vs AC {roll.Target}";
            Missed = roll.Outcome == RollOutcome.Miss;
            if (Missed) return "Miss · " + check;
            bool crit = Critical = roll.Outcome == RollOutcome.CriticalHit;
            int n=D(sides)+(crit?D(sides):0)+mod;
            if(action!="frost"&&action!="bolt"){
                if(Has(current,"weapon"))n++;
                if(Has(current,"divine"))n+=D(4);
                if(Has(current,"enlarge"))n+=D(4);
                if(Has(current,"claws")||Has(current,"beast"))n+=D(6);
                if(Has(target,"mark"))n+=D(6);
                if(Has(current,"smite")){n+=RollDice("2d6");effects.Remove(Status(current,"smite"));}
                if(Has(current,"weak"))n/=2;
            }
            return Damage(target,n,action=="frost"?"cold":action=="bolt"?"fire":"physical")+(crit?" · Critical! ":" · ")+check;
        }

        string Fireball(int p)
        {
            int amount = 0;
            for (int i = 0; i < 8; i++) amount += D(6);
            string hits = "";
            foreach (var t in units)
            {
                if (t.hp <= 0 || !InBlast(t.pos, p)) continue;
                var save = Save(t,"dex");
                bool passed = save.Outcome == RollOutcome.Success;
                hits += "\n" + Damage(t, passed ? amount / 2 : amount,"fire")
                    + $" · DEX {save.First} + {t.dex} vs 13 " + (passed ? "saved" : "failed");
            }
            return $"{Label(p)} · 8d6 = {amount}" + (hits.Length == 0 ? " · No targets" : hits);
        }

        public string Play(int p)
        {
            string error = Issue(p);
            if (error.Length != 0) return error;
            Missed = Critical = false;
            Array.Clear(saved,0,saved.Length);
            Array.Clear(affected,0,affected.Length);
            Unit actor = current, target = At(p);
            string title = actor.name + " · " + Title(action), result;
            if(SpellBook.Find(action)!=null && Has(actor,"counter") && !Has(units[Status(actor,"counter").owner],"no-reaction")){
                effects.Remove(Status(actor,"counter"));result="Counterspell · Cast interrupted";
                Missed=true;
            }
            else if(Selected!=null)result=Cast(Selected,p);
            else switch (action)
            {
                case "move":
                    if (target != null)
                    {
                        active = Array.IndexOf(units, target);
                        equipped="";
                        if(!turns)steps = Speed(current);
                        return target.name + " selected.";
                    }
                    int costHere = MoveCost(p);
                    if (turns) steps -= costHere;
                    result = $"{Label(actor.pos)} to {Label(p)} · {costHere * 5} ft";
                    if(!Has(actor,"flight"))for(int q=p;q!=actor.pos;q=prev[q])
                        if(InZone(q,"spikes"))result+=" · "+Damage(actor,RollDice("2d4"));
                    actor.pos = p;
                    foreach(var e in effects)if(e.tag=="guardians" && e.owner==active){
                        e.cells=new bool[100];e.center=p;
                        for(int q=0;q<100;q++)e.cells[q]=Template(e.spell,p,q);
                    }
                    break;
                case "fire":
                    result = Fireball(p);
                    break;
                case "thunder": case "hands": case "lightning": case "acid": case "sacred":
                    result = SavingSpell(p);
                    break;
                case "frost":
                    result=Attack(target);
                    if(!Missed){
                        frostCaster=active;
                        target.slowed=true;
                        result+=" · Cold, speed -10 ft";
                    }
                    break;
                case "heal":
                    int heal = Mend(target,Has(target,"hope")?11:D(8)+3);
                    result = $"{target.name} +{heal} HP";
                    break;
                case "missile":
                    int dart = D(4) + 1;
                    result = Has(target,"shield")?"Shield blocked all darts":Damage(target, 3 * dart,"force") + $" · 3 x {dart} force";
                    break;
                default:
                    result = Attack(target);
                    break;
            }
            if (turns && action != "move") { spent = bonusActions<=0; if(!spent)bonusActions--; action = "move"; }
            if(!turns)steps=Speed(current);
            history.Insert(0, title + "\n" + result);
            if (history.Count > 100) history.RemoveAt(100);
            if (actor.hp <= 0) Next();
            return result.Split('\n')[0];
        }
    }
}
