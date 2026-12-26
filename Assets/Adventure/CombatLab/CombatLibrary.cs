using UnityEngine;
using System;
using System.Collections.Generic;

namespace Adventure.CombatLab
{
    public sealed partial class CombatBoard
    {
        bool library;
        string query="";
        int levelFilter=-1;
        Vector2 bookScroll;
        SpellDef inspected;
        readonly List<SpellDef> matches=new List<SpellDef>();
        readonly bool[] marked=new bool[4];

        static string Level(SpellDef s)=>s.level==0?"Cantrip":"Level "+s.level;
        static string Rule(SpellDef s)
        {
            if(s.legacy)return "Quick action";
            string attack=s.roll=="auto"?"":s.roll=="attack"||s.roll=="melee"?"  ·  +5 to hit":"  ·  "+s.roll.ToUpperInvariant()+" 13";
            return (s.dice=="0"?"":s.dice+"  ·  ")+s.kind+attack;
        }
        static string Aim(SpellDef s)
        {
            if(s.legacy)return "Use the highlighted tiles and the action hint to aim.";
            switch(s.target){
                case "point":return "Choose an empty destination.";
                case "wall":return "Aim to place a wall across the highlighted line.";
                case "summon":return "Choose an empty tile. Advance turns for the summon to act.";
                case "self":return "Select your own token.";
                case "aura":return "Select the caster to center the aura.";
                case "ally":return "Choose a party member in range.";
                case "any":return "Select any occupied square.";
                case "allies":return "Select an ally to affect allies in range.";
                case "fallen":return "Select a downed ally.";
                case "enemies":return "Select a foe to affect enemies in range.";
                case "chain":return "Choose a foe. Lightning arcs to nearby enemies.";
                case "line":case "cone":return "Aim away from the caster. Allies can be hit.";
                case "burst":case "zone":case "allyburst":return "Choose the center of the highlighted area.";
                default:return "Choose an enemy in range.";
            }
        }
        static Color Hue(string kind)
        {
            switch(kind){
                case "acid":case "poison":return C(183,226,76);
                case "heal":case "nature":case "buff":return green;
                case "radiant":case "summon":return gold;
                case "fire":case "physical":return red;
                case "necrotic":case "psychic":case "illusion":case "debuff":return C(227,135,220);
                case "lightning":case "teleport":case "force":case "control":return C(176,151,255);
                default:return blue;
            }
        }
        void Filter()
        {
            matches.Clear();bookScroll=Vector2.zero;
            foreach(var s in SpellBook.All)
                if((levelFilter<0||s.level==levelFilter) && (s.name+" "+s.kind+" "+s.target).IndexOf(query.Trim(),StringComparison.OrdinalIgnoreCase)>=0)
                    matches.Add(s);
            inspected=matches.Count>0?matches[0]:null;
        }
        void CloseBook(){
            library=false;message="";
        }
        void ChooseSpell(SpellDef s)
        {
            CloseBook();game.equipped=s.key;game.action=s.key;
            moreSpells=Array.IndexOf(game.Kit,s.key)>=6;
            cursor=game.current.pos;useKeys=false;
        }
        void Library()
        {
            if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape){
                CloseBook();Event.current.Use();return;
            }
            Box(new Rect(14,63,980,633),panel,8);
            Label(new Rect(37,73,450,38),"Combat spellbook",24,white,true);
            Label(new Rect(38,110,490,21),"Select a spell to inspect it. Cast with the active unit.",14,grey);
            GUI.SetNextControlName("FilterSpells");
            var r=new Rect(551,84,415,35);
            var input=new GUIStyle(GUI.skin.textField){fontSize=17,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(10,6,2,2)};
            string next=GUI.TextField(r,query,42,input);
            if(next!=query){query=next;Filter();}
            if(query=="" && GUI.GetNameOfFocusedControl()!="FilterSpells")Label(new Rect(563,85,376,33),"Search name, type or target",15,grey);
            for(int i=-1;i<=9;i++){
                float x=i<0?37:135+i*83.8f;
                if(Button(new Rect(x,146,i<0?92:78,34),i<0?"All":i==0?"Cantrip":"Lv "+i,levelFilter==i)){
                    levelFilter=i;Filter();
                }
            }
            Label(new Rect(38,188,430,25),matches.Count+" spells    /    "+game.current.name,14,gold,true);
            bookScroll=GUI.BeginScrollView(new Rect(36,220,502,454),bookScroll,new Rect(0,0,475,Mathf.Max(450,matches.Count*42)));
            int first=Mathf.Max(0,(int)(bookScroll.y/42));
            for(int i=first;i<Mathf.Min(first+13,matches.Count);i++){
                var spell=matches[i];float y=i*42;
                var row=new Rect(0,y,473,39);
                bool highlighted=spell==inspected;
                Box(row,highlighted?C(69,58,41):row.Contains(Event.current.mousePosition)?edge:C(33,42,54),4);
                Box(new Rect(2,y+5,3,29),Hue(spell.kind));
                Label(new Rect(14,y,66,39),Level(spell),13,grey);
                Label(new Rect(86,y,268,39),spell.name,15,highlighted?gold:white,true);
                Label(new Rect(357,y,104,39),spell.kind,13,Hue(spell.kind),false,TextAnchor.MiddleRight);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))inspected=spell;
            }
            GUI.EndScrollView();
            Box(new Rect(555,220,412,450),bg,8);
            if(inspected==null){Label(new Rect(580,240,350,50),"No spells found. Try another level or search.",16,grey);return;}
            var d=inspected;
            Label(new Rect(577,236,370,23),Level(d)+(d.concentration?"    /    Concentration":""),15,Hue(d.kind),true);
            Label(new Rect(577,262,369,67),d.name,24,white,true);
            Label(new Rect(577,332,367,30),Rule(d),16,gold,true);
            if(!d.legacy)Label(new Rect(577,364,375,32),(d.range==0?"Self":d.range+" ft")+
                (d.radius>0?"    /    "+d.radius+" ft area":"")+(d.rounds>0?"    /    "+d.rounds+" rounds":""),14,grey);
            Label(new Rect(577,400,362,63),Aim(d),16,white);
            Label(new Rect(577,468,361,111),d.note.Length>0?d.note:"Base spell in the four-unit test arena. No slots or material costs.",14,grey);
            if(Button(new Rect(577,598,365,47),"Select "+d.name,false,true))ChooseSpell(d);
        }
        void FieldMarks()
        {
            foreach(var e in game.effects){
                if(e.cells==null)continue;
                var c=Hue(e.spell.kind);
                for(int i=0;i<100;i++)if(e.cells[i]){
                    var r=Cell(i);
                    c.a=e.tag=="wall"?.5f:.18f;Box(In(r,2),c);
                    if(e.tag=="wall"){c.a=.95f;Box(new Rect(r.x+4,r.y+24,48,7),c,2);}
                    if(e.tag=="summon"){
                        c.a=1;Box(In(r,7),c,20);Box(In(r,9),bg,20);Center(r,e.spell.name.Substring(0,1),22,c,true);
                    }
                }
            }
        }
        void DrawProfile(SpellDef s,Vector2 a,Vector2 b,float t,Rect area)
        {
            bool multiple=s.target=="chain"||s.target=="enemies"||s.target=="allies"||s.target=="allyburst";
            if(!multiple)ArenaFx.Catalog(s.id,s.kind,a,b,t,travel,miss||primarySaved&&System.Array.TrueForAll(deltas,x=>x==0));
            for(int i=0;i<marked.Length;i++)if(marked[i]){
                var pos=Cell(locations[i]).center-area.position;
                if(multiple)ArenaFx.Catalog(s.id,s.kind,s.target=="chain"&&locations[i]!=impact?b:a,pos,t,travel,saved[i]&&deltas[i]==0);
            }
        }
    }
}
