using UnityEngine;
using System.Collections.Generic;

namespace Adventure.CombatLab
{
    // Standalone scene. This board never touches world data or campaign characters.
    public sealed partial class CombatBoard : MonoBehaviour
    {
        static readonly Color gold = C(235,198,130), white = C(248,239,219), grey = C(185,197,209),
            bg = C(11,16,23), panel = C(25,32,42), edge = C(59,70,82),
            blue = C(96,208,255), red = C(255,124,93), green = C(134,229,168);
        static Color C(byte r, byte g, byte b, byte a=255) => new Color32(r,g,b,a);
        readonly Dictionary<string,Texture2D> art = new Dictionary<string,Texture2D>();
        Arena game, pending;
        GUIStyle text;
        Vector2 scroll;
        Texture2D floor;
        string message = "", effect = "";
        float since = -10, travel;
        bool miss, critical;
        readonly int[] locations = new int[4];
        readonly int[] landed = new int[4];
        readonly bool[] saved = new bool[4];
        bool moreSpells,primarySaved,secondarySaved;
        int aimCell,second;
        int origin, impact, cursor = 72;
        bool useKeys, shown;
        readonly int[] deltas = new int[4];
        const int Tile = 56, X = 36, Y = 86;
        static Rect Cell(int p) => new Rect(X+Tile*(p%10),Y+Tile*(p/10),Tile,Tile);
        static Color Team(Arena.Unit u) => u.enemy ? red : blue;

        void Awake()
        {
            ArenaFx.Load();
            game = new Arena();
            floor = Resources.Load<Texture2D>("CombatLab/floor");
            foreach (var u in game.units) art[u.id] = Resources.Load<Texture2D>("CombatLab/"+u.id);
            Debug.Log("[CombatLab] Play mode initialized. Floor " + floor.width + " px, portraits " + art.Count);
        }
        void OnDestroy() { ArenaFx.Release(); }
        void Update()
        {
            if(pending==null || Time.unscaledTime-since<travel)return;
            game=pending;
            pending=null;
            scroll=Vector2.zero;
        }
        static void Box(Rect r,Color c,float radius=0)
        {
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        }
        static Rect In(Rect r,float d) => new Rect(r.x+d,r.y+d,r.width-2*d,r.height-2*d);
        void Label(Rect r,string s,int size,Color c,bool bold=false, TextAnchor align=TextAnchor.MiddleLeft)
        {
            text.fontSize=size; text.normal.textColor=c;
            text.fontStyle=bold?FontStyle.Bold:FontStyle.Normal; text.alignment=align;
            GUI.Label(r,s,text);
        }
        void Center(Rect r,string s,int size,Color c,bool bold=false) => Label(r,s,size,c,bold,TextAnchor.MiddleCenter);
        bool Button(Rect r,string s,bool selected=false,bool primary=false,string sub="",bool enabled=true)
        {
            if(pending!=null && s!="Reset")enabled=false;
            bool over=enabled && r.Contains(Event.current.mousePosition);
            Box(r,selected||primary?gold:over?grey:edge,6);
            Box(In(r,1),primary?gold:selected?C(65,54,36):over?C(47,58,71):C(32,40,51),5);
            var ink=!enabled?C(117,124,133):primary?bg:selected?gold:white;
            if(sub=="") Center(r,s,15,ink,true);
            else {
                Label(new Rect(r.x+12,r.y+4,r.width-15,22),s,15,ink,true);
                Label(new Rect(r.x+12,r.y+25,r.width-15,19),sub,13,enabled?grey:ink);
            }
            return enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void Portrait(Arena.Unit u,Rect r,bool active)
        {
            if(active) Box(In(r,-4),gold,40);
            Box(In(r,-2),bg,40); Box(r,Team(u),40);
            GUI.DrawTexture(In(r,2),art[u.id]);
            if(u.hp<=0) {
                Box(r,C(0,0,0,172),40);
                Center(r,"X",22,white,true);
            }
        }
        void Act(int p)
        {
            if(pending!=null)return;
            string err=game.Issue(p);
            if(err!=""){message=err;return;}
            message="";
            if(game.action=="move"){
                game.Play(p);scroll=Vector2.zero;moreSpells=false;
                return;
            }
            origin=game.current.pos; impact=p; effect=game.action; since=Time.unscaledTime;
            aimCell=effect=="thunder"?origin+game.ThunderStep(p):p;
            second=effect=="acid"?game.AcidSecond(p):-1;
            primarySaved=secondarySaved=false;
            travel=ArenaFx.Travel(effect,Vector2.Distance(Cell(origin).center,Cell(p).center));
            if(game.Selected!=null)travel=game.Selected.kind=="teleport"?.68f:.5f;
            pending=game.ResolveAtImpact(p);
            miss=pending.Missed;critical=pending.Critical;
            for(int i=0;i<4;i++){
                locations[i]=game.units[i].pos;
                landed[i]=pending.units[i].pos;
                saved[i]=pending.saved[i];
                marked[i]=pending.affected[i];
                if(locations[i]==impact)primarySaved=saved[i];
                if(locations[i]==second)secondarySaved=saved[i];
                deltas[i]=pending.units[i].hp-game.units[i].hp;
            }
        }
        void Keys(Event e)
        {
            if(e.type==EventType.MouseMove || e.type==EventType.MouseDown) useKeys=false;
            if(e.type!=EventType.KeyDown || pending!=null)return;
            int q=cursor;
            switch(e.keyCode)
            {
                case KeyCode.Escape:game.action="move";message="";moreSpells=false;break;
                case KeyCode.B:if(pending==null){Filter();library=true;}e.Use();return;
                case KeyCode.LeftArrow:q--;break;
                case KeyCode.RightArrow:q++;break;
                case KeyCode.UpArrow:q-=10;break;
                case KeyCode.DownArrow:q+=10;break;
                case KeyCode.Return:case KeyCode.Space:Act(cursor);break;
                default:return;
            }
            if(q>=0 && q<100 && Arena.Dist(cursor,q)<=1)cursor=q;
            useKeys=true;e.Use();
        }
        int DrawGrid()
        {
            var area=new Rect(X,Y,560,560);
            Box(In(area,-23),C(148,123,83),6);
            Box(In(area,-22),C(27,30,34),5);
            GUI.DrawTexture(area,floor);
            FieldMarks();
            int hover=useKeys?cursor:-1;
            var e=Event.current;
            if(!useKeys && area.Contains(e.mousePosition))
                hover=(int)((e.mousePosition.x-X)/Tile)+10*(int)((e.mousePosition.y-Y)/Tile);
            if(pending!=null)hover=-1;
            for(int k=0;k<10;k++){
                Center(new Rect(X+Tile*k,Y-22,56,21),((char)('A'+k)).ToString(),13,gold);
                Center(new Rect(X-22,Y+Tile*k,22,56),(k+1).ToString(),13,gold);
            }
            for(int p=0;p<100;p++){
                Rect r=Cell(p);
                Box(r,C(213,230,240,26));
                Box(In(r,1),C(0,0,0,30));
                if(pending!=null || (effect==game.action && Time.unscaledTime-since<travel+.56f))continue;
                if(game.Selected!=null){
                    var s=game.Selected;
                    Color tint=Hue(s.kind);
                    if(s.Field || s.target=="allyburst"){
                        if(hover>=0 && game.Issue(hover)=="" && game.Template(s,hover,p)){
                            tint.a=.52f;Box(In(r,1),tint);
                        }
                    }else if(game.Issue(p)==""){
                        tint.a=(s.target=="summon"||s.target=="point")?.18f:.46f;
                        Box(In(r,1),tint);
                    }
                }else if(game.action=="move"){
                    if(game.CanMove(p))Box(In(r,1),C(63,165,231,50));
                }else if(game.Area){
                    if(game.Covers(hover,p))Box(In(r,1),TargetColor(game.action));
                }else if(game.At(p)!=null && game.Issue(p)==""){
                    Box(In(r,1),TargetColor(game.action));
                    if(game.action=="acid" && game.AcidSecond(hover)==p)Box(In(r,2),C(200,255,110,150));
                }
                if(hover==p){
                    Box(r,C(255,224,145,110));
                    Box(In(r,2),C(10,20,28,76));
                }
            }
            for(int i=0;i<game.units.Length;i++){
                var u=game.units[i];
                Rect r=Cell(u.pos);
                foreach(var status in game.effects)if(status.target==i){
                    Box(In(r,2),Hue(status.spell.kind),26);break;
                }
                float push=(Time.unscaledTime-since-travel)/.28f;
                if(effect=="thunder" && push>=0 && push<1 && landed[i]==u.pos && locations[i]!=u.pos)
                    r.center=Vector2.Lerp(Cell(locations[i]).center,r.center,1-(1-push)*(1-push));
                Portrait(u,new Rect(r.x+6,r.y+4,44,44),u==game.current);
                Box(new Rect(r.x+5,r.y+48,46,7),bg,3);
                if(u.hp>0)Box(new Rect(r.x+6,r.y+49,44f*u.hp/u.max,5),Team(u),3);
                if(u.hp>0 && u.slowed){
                    var tag=new Rect(r.x+18,r.y,38,15);
                    Box(tag,C(15,61,90),4);
                    Center(tag,"-10 ft",11,C(178,246,255),true);
                }
            }
            if(hover>=0 && e.type==EventType.MouseDown && e.button==0){
                cursor=hover;Act(hover);e.Use();
            }
            if(Event.current.type==EventType.Repaint)Effects(area);
            Box(new Rect(16,684,10,10),blue,5); Label(new Rect(34,676,90,25),"Party",14,grey);
            Box(new Rect(108,684,10,10),red,5); Label(new Rect(126,676,100,25),"Enemies",14,grey);
            Label(new Rect(381,676,237,25),"50 × 50 ft    /    5 ft per square",14,grey,false,TextAnchor.MiddleRight);
            return hover;
        }

        void Effects(Rect area)
        {
            float t=Time.unscaledTime-since;
            if(effect=="" || t>travel+1.65f)return;
            GUI.BeginGroup(area);
            var source=Cell(origin).center-area.position;
            var profile=SpellBook.Extra(effect);
            if(profile!=null)DrawProfile(profile,source,Cell(aimCell).center-area.position,t,area);
            else ArenaFx.Draw(effect,source,Cell(aimCell).center-area.position,t,travel,miss,critical,primarySaved);
            if(second>=0)ArenaFx.Draw(effect,source,Cell(second).center-area.position,t,travel,false,false,secondarySaved);
            GUI.EndGroup();
            #if UNITY_EDITOR
            if(sampling)painted++;
            #endif
            float after=t-travel;
            if(after<0)return;
            if(miss)Feedback(impact,"MISS",grey,after);
            for(int i=0;i<4;i++){
                if(saved[i] && deltas[i]==0)Feedback(locations[i],"SAVE",gold,after);
                if(deltas[i]==0)continue;
                float lag=effect=="fire"?Vector2.Distance(Cell(impact).center,Cell(locations[i]).center)*.0015f:0;
                if(effect=="thunder" && landed[i]!=locations[i])lag=.24f;
                Feedback(landed[i],(critical?"CRIT ":"")+deltas[i].ToString("+0;-0"),deltas[i]>0?green:critical?gold:red,after-lag);
            }
        }
        void Feedback(int p,string caption,Color color,float t)
        {
            if(t<0 || t>1.28f)return;
            float opacity=Mathf.Clamp01((1.28f-t)*3.2f);
            var pt=Cell(p).center;
            float w=critical?88:52;
            // Keep the swipe visible. On the top row float down into the board instead.
            float y=p<10 ? pt.y+29+20*t : Mathf.Max(Y,pt.y-55-25*t);
            Rect r=new Rect(Mathf.Clamp(pt.x-w/2,X,X+560-w),y,w,25);
            Box(r,new Color(bg.r,bg.g,bg.b,.92f*opacity),6);
            color.a=opacity;
            Center(r,caption,17,color,true);
        }
        static Color TargetColor(string a)
        {
            switch(a){
                case "frost":case "thunder":return C(92,214,255,135);
                case "lightning":return C(174,115,255,158);
                case "sacred":return C(255,218,89,150);
                case "acid":return C(167,234,48,120);
                case "heal":return C(78,210,120,118);
                default:return C(253,85,27,128);
            }
        }
        string Detail(string a)
        {
            switch(a){
                case "move":return game.steps*5+" ft";
                case "staff":return "1d6 + 1";
                case "blade":return "1d8 + 3";
                case "axe":return "1d12 + 3";
                case "fire":return "8d6 fire";
                case "missile":return "3 × (1d4 + 1)";
                case "heal":return "1d8 + 3";
                case "bolt":return "1d10 fire";
                case "lightning":return "8d6  ·  Line";
                case "hands":return "3d6  ·  Cone";
                case "thunder":return "2d8  ·  Push";
                case "frost":return "1d8  ·  Slow";
                case "acid":return "1d6  ·  Splash";
                case "sacred":return "1d8  ·  Radiant";
                default:return "1d6 + 2";
            }
        }
        string Hint(int p)
        {
            if(pending!=null)return Arena.Title(effect)+"   /   "+Arena.Label(origin)+"  →  "+Arena.Label(impact);
            if(message!="")return message;
            if(game.current.hp<=0)return "All units are down. Reset to try again.";
            if(game.Disabled(game.current))return "Unable to act. Advance to the next unit.";
            if(game.Selected!=null)return Aim(game.Selected);
            if(game.Directional && p==game.current.pos)return "Aim away from the caster.";
            switch(game.action){
                case "lightning":return "5 ft wide line to the edge. DEX 13 for half. Hits allies in its path.";
                case "hands":return "15 ft cone. DEX 13 for half. Allies in the cone also take damage.";
                case "thunder":return "15 ft cube. CON 13 for half. Failed saves push allies and enemies up to 10 ft.";
                case "frost":return "Ranged attack. On hit, speed drops by 10 ft until the Wizard’s next turn.";
                case "sacred":return "Choose an enemy. DEX 13 negates the radiant damage.";
                case "acid":return game.singleAcid?"One enemy. DEX 13 negates.":"Also hits an adjacent foe. DEX 13 negates.";
            }
            if(game.action=="fire")return "20 ft radius. DEX 13 for half damage. Allies in the area also take damage.";
            if(p>=0){
                var v=game.At(p);
                if(v!=null)return $"{Arena.Label(p)}   {v.name}   {v.hp}/{v.max} HP   AC {game.Armor(v)}  "+game.StatusText(v);
                if(game.action=="move" && game.CanMove(p))return $"Move to {Arena.Label(p)}   /   {game.MoveCost(p)*5} ft";
            }
            if(game.action=="move")return game.turns?"Move to a blue square or use End turn.":"Click a blue square to move. Select any living unit to control it.";
            if(game.action=="heal")return "Heal yourself or an adjacent ally.";
            return "Select a highlighted enemy. Press Esc to return to movement.";
        }
        void Panel(int hover)
        {
            Box(new Rect(640,63,354,436),panel,9);
            var u=game.current;
            Label(new Rect(659,76,140,24),"ACTIVE UNIT",13,gold,true);
            Label(new Rect(806,76,168,24),(game.turns?"Round "+game.round+"   /   ":"")+Arena.Label(u.pos),14,grey,false,TextAnchor.MiddleRight);
            Portrait(u,new Rect(660,110,58,58),false);
            Label(new Rect(733,103,155,36),u.name,24,white,true);
            Label(new Rect(912,108,74,28),"AC "+game.Armor(u),15,grey);
            Box(new Rect(733,142,240,6),bg,3);
            if(u.hp>0)Box(new Rect(733,142,240f*u.hp/u.max,6),Team(u),3);
            Label(new Rect(733,149,132,25),$"{u.hp} / {u.max} HP"+(u.temp>0?" +"+u.temp:""),14,green,true);
            Label(new Rect(853,149,120,25),game.steps*5+" ft "+(game.turns?"left":"speed"),14,grey,false,TextAnchor.MiddleRight);
            Box(new Rect(659,184,315,1),edge);
            var kit=game.Kit;
            if(kit.Length>6){
                if(Button(new Rect(659,188,92,28),"Actions",!moreSpells)){
                    moreSpells=false;game.action="move";message="";
                }
                if(Button(new Rect(756,188,125,28),"More spells",moreSpells)){
                    moreSpells=true;game.action="move";message="";
                }
            }else{
                moreSpells=false;
                Label(new Rect(659,189,128,28),"ACTIONS",13,gold,true);
            }
            Label(new Rect(883,189,91,28),!game.turns?"Unlimited":game.spent?"Used":"1 action",13,grey,false,TextAnchor.MiddleRight);
            var selected=SpellBook.Find(game.action);
            if(selected!=null && (game.Selected!=null||System.Array.IndexOf(kit,game.action)<0)){
                Box(new Rect(659,221,315,111),bg,5);
                Label(new Rect(672,225,290,43),selected.name,17,Hue(selected.kind),true);
                Label(new Rect(672,265,290,24),Rule(selected),14,white);
                Label(new Rect(672,289,290,38),Level(selected)+(selected.range>0?"    /    "+selected.range+" ft":"")+(selected.concentration?"    /    Concentration":""),13,grey);
                if(Button(new Rect(659,342,153,36),"Move")){game.action="move";message="";moreSpells=false;}
                if(Button(new Rect(821,342,153,36),"Change spell")){Filter();library=true;}
            }
            else for(int i=0;i<Mathf.Min(kit.Length,6);i++){
                string a=kit[i+(moreSpells?6:0)];
                if(Button(new Rect(659+i%2*162,221+i/2*56,153,49),Arena.Title(a),game.action==a,false,Detail(a),u.hp>0 && (a=="move"||!game.spent))){
                    game.action=a;message="";
                }
            }
            bool acid=game.action=="acid";
            if(acid && Button(new Rect(870,394,104,32),game.singleAcid?"One target":"Up to two",true))
                game.singleAcid=!game.singleAcid;
            Label(new Rect(660,383,acid?205:315,53),Hint(hover),14,grey);
            if(Button(new Rect(659,440,315,41),game.turns?"End turn":"Next unit",false,true)){
                game.Next();message="";cursor=game.current.pos;moreSpells=false;
            }
            Box(new Rect(640,511,354,184),panel,9);
            Label(new Rect(659,521,310,24),"COMBAT LOG",13,gold,true);
            if(game.history.Count==0){
                Label(new Rect(659,550,307,50),"Arena ready. Choose an action to begin.",15,grey);
                return;
            }
            text.fontSize=14; text.fontStyle=FontStyle.Normal;
            float height=0;
            foreach(string line in game.history)height+=text.CalcHeight(new GUIContent(line),287)+14;
            scroll=GUI.BeginScrollView(new Rect(659,550,319,134),scroll,new Rect(0,0,290,height));
            float y=0;
            foreach(string line in game.history){
                float h=text.CalcHeight(new GUIContent(line),287);
                if(y+h>=scroll.y && y<scroll.y+134)Label(new Rect(0,y,287,h+2),line,14,white);
                y+=h+14;
            }
            GUI.EndScrollView();
        }
        void OnGUI()
        {
            if(game==null || floor==null)return;
            if(text==null)text=new GUIStyle(GUI.skin.label){wordWrap=true,padding=new RectOffset()};
            Matrix4x4 old=GUI.matrix;
            float s=Mathf.Min(Screen.width/1010f,Screen.height/710f);
            Box(new Rect(0,0,Screen.width,Screen.height),bg);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1010*s)/2,(Screen.height-710*s)/2,0),Quaternion.identity,new Vector3(s,s,1));
            #if UNITY_EDITOR
            if(sampling){
                GUI.enabled=false;
                if(Event.current.isMouse||Event.current.isKey)Event.current.Use();
                Panel(DrawGrid());
                Label(new Rect(14,4,900,50),"Spellbook test   /   "+Arena.Title(game.action),24,gold,true);
                GUI.enabled=true;GUI.matrix=old;return;
            }
            #endif
            Label(new Rect(14,4,426,50),"Combat Sandbox",27,white,true);
            if(Button(new Rect(444,10,176,37),library?"Return to grid":"Spellbook   [B]",true)){
                if(library)CloseBook();else{Filter();library=true;}
            }
            if(library){Library();GUI.matrix=old;return;}
            Keys(Event.current);
            if(Button(new Rect(641,10,111,37),"Free play",!game.turns)){game.Mode(false);message="";}
            if(Button(new Rect(760,10,100,37),"Turns",game.turns)){game.Mode(true);message="";}
            if(Button(new Rect(877,10,117,37),"Reset")){
                bool mode=game.turns;game=new Arena();game.Mode(mode);cursor=72;
                message="";since=-10;scroll=Vector2.zero;pending=null;effect="";moreSpells=false;
            }
            Panel(DrawGrid());
            GUI.matrix=old;
            if(!shown && Event.current.type==EventType.Repaint){
                shown=true;
                Debug.Log($"[CombatLab] Rendered 100 squares and four units at {Screen.width}x{Screen.height}");
            }
        }
    }
}
