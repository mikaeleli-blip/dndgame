using UnityEngine;

namespace Adventure.CombatLab
{
    // Procedural alpha masks in board space. All timing and samples are independent of dice rolls.
    internal static partial class ArenaFx
    {
        static Texture2D glow, disc, flame, puff;
        static readonly Texture2D[] rings = new Texture2D[7];
        static readonly Color Frost = new Color(.78f,1,1), Violet = new Color(.61f,.35f,1);
        static readonly Color Mint = new Color(.21f,1,.67f), Lemon = new Color(1,1,.7f);

        static Texture2D Mask(string name, int n, System.Func<float,float,float> value)
        {
            var map = new Texture2D(n,n,TextureFormat.RGBA32,false) {
                name = "Combat " + name, hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[n*n];
            for(int y=0;y<n;y++)
                for(int x=0;x<n;x++)
                {
                    float a = value((2f*x+1)/n-1,(2f*y+1)/n-1);
                    if(x==0||x==n-1||y==0||y==n-1)a=0;
                    pixels[y*n+x] = new Color32(255,255,255,(byte)(255*Mathf.Clamp01(a)));
                }
            map.SetPixels32(pixels);map.Apply(false,true);
            return map;
        }

        internal static void Load()
        {
            if(glow!=null)return;
            glow=Mask("halo",96,(x,y)=>Mathf.Pow(Mathf.Max(0,1-Mathf.Sqrt(x*x+y*y)),2.3f));
            disc=Mask("disc",64,(x,y)=>(.95f-x*x-y*y)*15);
            puff=Mask("plume",128,(x,y)=>{
                float cloud=.65f*Mathf.PerlinNoise(3*x+5,3*y+2)+.35f*Mathf.PerlinNoise(8*x+8,8*y+12);
                return Mathf.Clamp01((.53f+.74f*cloud-x*x-y*y)*2.3f)*(.45f+.85f*cloud);
            });
            flame=Mask("tongue",128,(x,y)=>{
                float h=.5f*(y+1);
                float n=Mathf.PerlinNoise(3*x+3,2*y+4);
                float u=x+.17f*Mathf.Sin(7*h)*h+.18f*(n-.5f);
                float w=Mathf.Sqrt(Mathf.Max(0,1-y*y))*(1-h)*(.92f+.5f*n);
                return (w-Mathf.Abs(u))*10f;
            });
            for(int i=0;i<rings.Length;i++){
                float w=.009f*Mathf.Pow(1.8f,i);
                rings[i]=Mask("ripple "+i,256,(x,y)=>
                    (w*.5f-Mathf.Abs(Mathf.Sqrt(x*x+y*y)-(.985f-w*.5f)))*126+.45f);
            }
        }
        internal static void Release()
        {
            Object.Destroy(glow);Object.Destroy(disc);Object.Destroy(puff);Object.Destroy(flame);
            for(int i=0;i<rings.Length;i++)Object.Destroy(rings[i]);
            glow=null;
        }
        static Color Fade(Color c,float alpha){c.a*=Mathf.Clamp01(alpha);return c;}
        static Vector2 Dir(float radians)=>new Vector2(Mathf.Cos(radians),Mathf.Sin(radians));
        static float Seed(int index)
        {
            unchecked{
                uint h=(uint)(index+31)*0x9e3779b9u;
                h=(h^(h>>16))*0x85ebca6bu;
                return ((h^(h>>13))&65535)/65535f;
            }
        }
        static void Stamp(Texture2D image,Vector2 pt,Vector2 size,float angle,Color tint)
        {
            if(tint.a<=.002f || size.x<=0 || size.y<=0)return;
            Matrix4x4 m=GUI.matrix;
            if(angle!=0){
                // Rotate in board coordinates before applying the scaled Game view transform.
                GUI.matrix=Matrix4x4.identity;
                GUIUtility.RotateAroundPivot(angle,pt);
                GUI.matrix=m*GUI.matrix;
            }
            GUI.DrawTexture(new Rect(pt-size*.5f,size),image,ScaleMode.StretchToFill,true,0,tint,0,0);
            if(angle!=0)GUI.matrix=m;
        }
        static void Glow(Vector2 p,float r,Color c)=>Stamp(glow,p,Vector2.one*(2*r),0,c);
        static void Dot(Vector2 p,float r,Color c)=>Stamp(disc,p,Vector2.one*(2*r),0,c);
        static void Puff(Vector2 p,float r,Color c)=>Stamp(puff,p,Vector2.one*(2*r),0,c);
        static void Flame(Vector2 p,Vector2 size,float degrees,Color c)=>Stamp(flame,p,size,degrees,c);
        static void Ring(Vector2 p,float r,float width,Color c)
        {
            if(r<.4f || width<=0)return;
            int i=Mathf.Clamp(Mathf.RoundToInt(Mathf.Log(width/(.009f*r),1.8f)),0,rings.Length-1);
            Stamp(rings[i],p,Vector2.one*(2*r),0,c);
        }
        static void Line(Vector2 a,Vector2 b,float width,Color c)
        {
            var d=b-a;
            Stamp(Texture2D.whiteTexture,(a+b)*.5f,new Vector2(d.magnitude+.5f,width),Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,c);
        }
        static void Sparkle(Vector2 p,float r,Color c)
        {
            Glow(p,2.3f*r,c);
            Stamp(glow,p,new Vector2(4*r,r*.55f),0,c);
            Stamp(glow,p,new Vector2(r*.55f,5*r),0,c);
            Dot(p,r*.21f,Fade(Color.white,c.a));
        }

        internal static float Travel(string key,float distance)
        {
            switch(key){
                case "lightning":return .44f;
                case "hands":return .48f;
                case "thunder":return .42f;
                case "acid":return .64f;
                case "sacred":return .62f;
                case "frost":return .48f;
                case "missile":return .68f+.00065f*distance;
                case "fire":return .39f+.0008f*distance;
                case "bolt":return .24f+.00072f*distance;
                case "bow":return .29f+.00051f*distance;
                case "heal":return .48f;
                case "axe":return .4f;
                case "knife":return .28f;
                default:return .33f;
            }
        }

        internal static void Draw(string key,Vector2 from,Vector2 to,float t,float travel,bool miss,bool crit,bool saved=false)
        {
            if(miss){
                var side=Vector2.Perpendicular((to-from).normalized)*32;
                var alt=to+side;
                to=alt.x<8||alt.x>552||alt.y<8||alt.y>552?to-side:alt;
            }
            switch(key){
                case "hands":case "thunder":case "lightning":StormSpell(key,from,to,t,travel);break;
                case "acid":case "sacred":case "frost":RaySpell(key,from,to,t,travel,miss||saved);break;
                case "fire":case "bolt":Fire(from,to,t,travel,key=="fire",miss);break;
                case "missile":Wisps(from,to,t,travel);break;
                case "heal":Restore(from,to,t,travel);break;
                default: Weapon(key,from,to,t,travel,miss,crit);break;
            }
        }

        // Three offset launch times. Each stream sweeps its own arc, then they converge together.
        static Vector2 Path(Vector2 a,Vector2 b,int i,float f)
        {
            Vector2 d=b-a;
            Vector2 n=Vector2.Perpendicular(d.normalized);
            float wave=Mathf.Sin(Mathf.PI*f);
            float bend=wave*((i-1)*Mathf.Clamp(d.magnitude*.34f,38,98)+14*Mathf.Sin(8*f+i*2));
            Vector2 p=Vector2.Lerp(a,b,f*(.67f+.33f*f))+n*bend;
            p.x=Mathf.Clamp(p.x,7,553);p.y=Mathf.Clamp(p.y,7,553);
            return p;
        }
        static void Wisps(Vector2 a,Vector2 b,float t,float travel)
        {
            float after=t-travel;
            if(after<0){
                Glow(a,55,Violet);
                Ring(a,22+7*Mathf.Sin(15*t),1.3f,Fade(Frost,.68f));
            }
            for(int i=0;i<3;i++){
                float launch=.075f*i;
                float f=(t-launch)/(travel-launch);
                if(f<0||f>1.39f)continue;
                Color hue=i==1?new Color(.24f,.76f,1):i==2?new Color(.86f,.4f,1):Violet;
                for(int j=18;j>0;j--){
                    float k=f-j*.021f;
                    if(k<0 || k>=1)continue;
                    var p=Path(a,b,i,k);
                    var q=Path(a,b,i,Mathf.Min(k+.022f,1));
                    float s=1-j/19f;
                    Line(p,q,7*s,Fade(hue,s*.78f));
                    Line(p,q,2*s,Fade(Frost,s));
                    if(j%2==0)Glow(p,18*s,Fade(hue,s));
                    if(j%3==0)Dot(p+Dir(k*22+i*10)*8,1.4f,Fade(Frost,s));
                }
                if(f<1){
                    var head=Path(a,b,i,f);
                    Glow(head,39,hue);Glow(head,19,hue);
                    Dot(head,5,Frost);Sparkle(head,10,Color.white);
                }
            }
            if(after>=0 && after<.68f){
                float v=after/.68f;
                Glow(b,89,Fade(Violet,1-v));Sparkle(b,30*(1-v),Frost);
                Ring(b,10+43*Mathf.Sqrt(v),2,Fade(Frost,1-v));
                for(int i=0;i<19;i++){
                    var offset=Dir(i*2.4f)*Mathf.Sqrt(v)*(23+Seed(i)*39);
                    Line(b+offset*.83f,b+offset,2,Fade(i%2==0?Frost:Violet,1-v));
                }
            }
        }

        static void Restore(Vector2 a,Vector2 b,float t,float travel)
        {
            float f=Mathf.Clamp01(t/travel), v=Mathf.Clamp01((t-travel)/1.3f);
            if(v>=1)return;
            float opacity=Mathf.Min(f*3,(1-v)*1.6f);
            Glow(b,74,Fade(Mint,opacity));
            for(int i=0;i<3;i++){
                float theta=i*2.0944f+f*4.9f;
                var p=Vector2.Lerp(a,b,f)+Dir(theta)*Mathf.Lerp(26,7,f);
                if(f<1)Sparkle(p,8,Mint);
                Ring(b,(14+i*6)*f+v*21,1.5f,Fade(i==1?Lemon:Mint,opacity*(1-v)));
            }
            if(f<1)return;
            for(int i=0;i<22;i++){
                float u=(v-Seed(i)*.32f)*1.5f;
                if(u<=0||u>=1)continue;
                var p=b+new Vector2((Seed(i+80)-.5f)*68+6*Mathf.Sin(6*u+i),20-u*(42+44*Seed(i+120)));
                float h=Mathf.Sin(u*Mathf.PI);
                Sparkle(p,(3+Seed(i+100)*4)*h,i%3==0?Lemon:Mint);
            }
            var center=b+Vector2.up*(-v*22);
            float radius=13+4*Mathf.Sin(v*5);
            Glow(center,54,Fade(Mint,opacity));
            for(int i=0;i<2;i++){
                var axis=(i==0?Vector2.up:Vector2.right)*radius;
                Line(center-axis,center+axis,10,Fade(new Color(.08f,.56f,.34f),opacity));
            }
            for(int i=0;i<2;i++){
                var axis=(i==0?Vector2.up:Vector2.right)*(radius-1);
                Line(center-axis,center+axis,6,Fade(Lemon,opacity));
            }
        }
    }
}
