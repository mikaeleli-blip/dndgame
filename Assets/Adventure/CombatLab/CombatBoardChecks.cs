#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.IO;

namespace Adventure.CombatLab
{
    public sealed partial class CombatBoard
    {
        // Optional visual regression run. No game data or screenshots are saved in normal use.
        IEnumerator Start()
        {
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-combatBookCheck")>=0){
                if(!UnityEditor.SessionState.GetBool("CombatLab.LibraryChecked",false))
                    yield return CheckLibrary();
                yield break;
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-combatFxCheck")<0 ||
                UnityEditor.SessionState.GetBool("CombatLab.EffectsChecked",false)) yield break;
            yield return new WaitForSecondsRealtime(.8f);
            Directory.CreateDirectory("Temp/CombatFx");
            foreach(var key in new[]{"fire","missile","heal","bolt","blade","staff","axe","knife","bow"}){
                game=new Arena(new System.Random(2));
                int target=25;
                switch(key){
                    case "heal": game.current.hp=10;target=72;break;
                    case "fire":target=45;break;
                    case "staff":case "blade":
                        game.active=key=="staff"?0:1;
                        game.units[2].pos=target=game.current.pos+1;break;
                    case "axe":case "knife":
                        game.active=key=="axe"?3:2;
                        game.current.pos=55; target=54;break;
                    case "bow":game.active=1;break;
                }
                game.action=key;
                Act(target);
                if(pending==null)throw new System.InvalidOperationException("Failed to cast "+key);
                var resolved=pending;
                float[] times = {travel*.64f,travel+.04f,travel+.14f,travel+.30f};
                foreach(var timing in times){
                    while(Time.unscaledTime-since<timing)yield return null;
                    yield return new WaitForEndOfFrame();
                    float s=Mathf.Min(Screen.width/1010f,Screen.height/710f);
                    int w=(int)(s*560);
                    var img=new Texture2D(w,w,TextureFormat.RGB24,false);
                    img.ReadPixels(new Rect((int)((Screen.width-1010*s)/2+X*s),(int)((Screen.height-710*s)/2+(710-Y-560)*s),w,w),0,0);
                    img.Apply();
                    File.WriteAllBytes("Temp/CombatFx/"+key+"-"+Mathf.RoundToInt(timing*100)+".jpg",img.EncodeToJPG(92));
                    Destroy(img);
                }
                if(pending!=null || game!=resolved)throw new System.InvalidOperationException("Impact was not committed");
                Debug.Log("[CombatLab] Verified "+key+" impact in Play mode.");
            }
            game=new Arena(); effect="";since=-10;message="";cursor=72;scroll=Vector2.zero;
            UnityEditor.SessionState.SetBool("CombatLab.EffectsChecked",true);
            Debug.Log("[CombatLab] Effect checks complete. Restored starting grid.");
        }
        bool sampling;
        int painted;
        IEnumerator CheckLibrary()
        {
            sampling=true;
            yield return new WaitForSecondsRealtime(.6f);
            Directory.CreateDirectory("Temp/SpellChecks");
            int count=0;
            var end=new WaitForEndOfFrame();
            try{
                foreach(var spell in SpellBook.All){
                    game=new Arena(new System.Random(2));
                    game.units[0].pos=44;game.units[0].hp=16;
                    game.units[1].pos=54;game.units[1].hp=spell.target=="fallen"?0:15;
                    game.units[2].pos=45;game.units[3].pos=46;
                    ChooseSpell(spell);
                    int p=45;
                    switch(spell.target){
                        case "self":case "aura":p=44;break;
                        case "point":case "summon":p=35;break;
                        case "ally":case "allies":case "allyburst":case "fallen":p=54;break;
                    }
                    if(spell.key=="heal")p=54;
                    if(spell.key=="lightning"||spell.key=="hands"||spell.key=="thunder")p=49;
                    if(spell.key=="missile"||spell.key=="frost"||spell.key=="bolt"||spell.id=="eldritch-blast"){
                        game.current.pos=72;game.units[2].pos=p=26;
                    }
                    if(game.Issue(p)!="")throw new System.Exception(spell.id+" · "+game.Issue(p));
                    int before=painted;
                    var old=game;
                    Act(p);
                    var result=pending;
                    if(result==null||game!=old)throw new System.Exception("Missing staged cast "+spell.id);
                    since=Time.unscaledTime-travel*.6f;
                    yield return end;
                    if(painted<=before)throw new System.Exception("Cast not drawn "+spell.id);
                    before=painted;
                    since=Time.unscaledTime-travel-.11f;
                    yield return null;
                    yield return end;
                    if(game!=result||pending!=null||painted<=before||game.history.Count==0)
                        throw new System.Exception("Impact not applied and drawn "+spell.id);
                    if(count%20==0||spell.legacy||spell.id=="shatter"||spell.id=="misty-step"){
                        float scale=Mathf.Min(Screen.width/1010f,Screen.height/710f);
                        int w=(int)(scale*560);
                        var img=new Texture2D(w,w,TextureFormat.RGB24,false);
                        img.ReadPixels(new Rect((int)((Screen.width-1010*scale)/2+X*scale),(int)((Screen.height-710*scale)/2+(710-Y-560)*scale),w,w),0,0);
                        img.Apply();
                        File.WriteAllBytes("Temp/SpellChecks/"+spell.id+".jpg",img.EncodeToJPG(92));
                        Destroy(img);
                    }
                    Debug.Log("[SpellCheck] PASS "+spell.id);
                    count++;yield return null;
                }
                UnityEditor.SessionState.SetBool("CombatLab.LibraryChecked",true);
                Debug.Log("[SpellCheck] Finished "+count);
            }finally{
                game=new Arena();pending=null;effect="";since=-10;message="";cursor=72;scroll=Vector2.zero;
                sampling=false;moreSpells=false;useKeys=false;
            }
        }
    }
}
#endif
