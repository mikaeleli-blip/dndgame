using UnityEngine;

namespace Adventure.CombatLab
{
    internal static partial class ArenaFx
    {
        const float Turn = 2f * Mathf.PI;
        static readonly Color Spirit = new Color32(165, 96, 255, 255);
        static readonly Color Miasma = new Color32(144, 220, 64, 255);
        static readonly Color Rot = new Color32(48, 16, 75, 255);
        static readonly Color Rose = new Color32(255, 89, 175, 255);
        static readonly Color Sea = new Color32(39, 213, 203, 255);
        static readonly Color Sand = new Color32(239, 183, 126, 255);

        // Slugs control spell-specific motion, while the kind supplies the cast's visual language.
        // No gameplay RNG or wall-clock animation state. The same samples also work while paused.
        internal static void Catalog(string id, string kind, Vector2 a, Vector2 b, float t, float travel, bool resisted)
        {
            if (t < 0 || travel <= 0 || t >= travel + 1.55f) return;
            float f = Mathf.Clamp01(t / travel);
            float age = t - travel;
            Color hue = SpellTint(id, kind);
            if (age < 0)
            {
                CastMotion(id, kind, a, b, f, hue);
                return;
            }
            if (resisted)
            {
                // Show the point of interception without a full hit or lingering condition.
                float k = Mathf.Clamp01(age / .42f);
                if (k >= 1) return;
                Ring(b, 22 + 9 * k, 2.6f, Fade(Frost, 1 - k));
                Vector2 normal = (a - b).normalized;
                if (normal.sqrMagnitude < .1f) normal = Vector2.down;
                for (int i = -4; i <= 4; i++)
                {
                    Vector2 d = normal + i * .32f * Vector2.Perpendicular(normal);
                    Vector2 p = b + d.normalized * (21 + 31 * k);
                    Line(p, p + d * (9 * (1 - k)), 2, Fade(hue, 1 - k));
                }
                return;
            }

            float u = Mathf.Clamp01(age / 1.15f);
            float alpha = Mathf.Clamp01((1 - u) * 1.65f);
            if (alpha <= 0) return;
            float burst = 1 - Mathf.Pow(1 - u, 4);
            Glow(b, 55 + 33 * burst, Fade(hue, .88f * alpha));
            switch (id)
            {
                case "time-stop": case "haste": case "slow":
                    Clockwork(id, b, u, hue); return;
                case "sleep": case "hypnotic-pattern":
                    Trance(id, "illusion", b, u, hue); return;
                case "black-tentacles": case "entangle": case "web":
                    Binding(id, "control", b, u, hue); return;
                case "fire-shield": case "flaming-sphere":
                    Ring(b, 30, 2.7f, Fade(FireGold, alpha));
                    for (int i=0; i<10; i++)
                    {
                        Vector2 p=b+Dir(i*Turn/10+u*3)*27;
                        Flame(p,new Vector2(14,26),0,Fade(FireOrange,alpha));
                        Glow(p,13,Fade(FireGold,alpha));
                    }
                    return;
                case "insect-plague":
                    for (int i=0;i<25;i++)
                    {
                        Vector2 p = b + Dir(i*2.4f + u*(5+8*Seed(i))) * (12 + 34*Seed(i+97));
                        Vector2 w = Dir(i + 19*u) * (3 + Mathf.Sin(i + 57*u));
                        Line(p-w,p+w,2,Fade(Lemon,alpha));
                        Dot(p,2.5f,Fade(Rot,alpha));
                    }
                    return;
                case "hunters-mark": case "true-strike":
                    Ring(b,28,2,Fade(hue,alpha));
                    for (int i=0;i<4;i++)
                    {
                        Vector2 axis=Dir(i*Turn/4);
                        Line(b+axis*14,b+axis*(43-12*burst),2,Fade(Lemon,alpha));
                    }
                    Dot(b,3,Fade(hue,alpha));
                    return;
                case "flame-blade": case "spiritual-weapon": case "arcane-sword":
                    SteelCut(b,Vector2.right,Vector2.up,age,travel,false,false,hue);
                    SteelImpact(b,Vector2.right,Vector2.up,age,hue,false,false,false);
                    return;
                case "mirror-image": case "blur": case "invisibility": case "greater-invisibility": case "mislead":
                    for (int i=0; i<3; i++)
                    {
                        Vector2 p=b+Dir(i*Turn/3+u*3)*(42*burst);
                        Puff(p,21,Fade(hue,.35f*alpha));
                        Ring(p,18,1.5f,Fade(Frost,alpha));
                        Dot(p+Vector2.down*6,5,Fade(Frost,.88f*alpha));
                        Line(p+new Vector2(-9,6),p+new Vector2(9,6),7,Fade(Frost,.88f*alpha));
                    }
                    return;
            }
            switch (kind)
            {
                case "heal":
                    Benediction(b, u, hue, true); break;
                case "buff":
                    Benediction(b, u, hue, false); break;
                case "ward":
                    Aegis(b, u, hue); break;
                case "teleport":
                    Portal(b, u, hue, false);
                    if (a != b) Portal(a, u, Spirit, true);
                    break;
                case "summon":
                    Seal(b, 23 + 12 * burst, 5, u * 1.12f, Fade(hue, alpha));
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 p = b + Dir(i * Turn / 8 + 2 * u) * (26 - 8 * u);
                        Flame(p + Vector2.down * (15 * u), new Vector2(13, 21 + u * 37), 0, Fade(hue, .8f * alpha));
                        Dot(p, 2.5f, Fade(Lemon, alpha));
                    }
                    break;
                case "debuff": case "control": case "nature":
                    Binding(id, kind, b, u, hue); break;
                case "illusion": case "psychic":
                    Trance(id, kind, b, u, hue); break;
                case "dispel":
                    Seal(b, 30 + 20 * u, 6, -u * 2, Fade(hue, 1 - 3 * u));
                    for (int i = 0; i < 16; i++)
                    {
                        Vector2 d = Dir(i * Turn / 16 + .35f * u);
                        Vector2 p = b + d * (22 + burst * (14 + 30 * Seed(i)));
                        Vector2 facet = Dir(i + 6 * u) * (4 - 3 * u);
                        Line(p - facet, p + facet, 2, Fade(i % 2 == 0 ? Frost : hue, alpha));
                        Line(p + facet, p + d * 5, 1, Fade(Frost, alpha));
                    }
                    break;
                case "wall":
                    Rampart(id, b, u, hue); break;
                case "wind": case "thunder":
                    Pressure(id, kind, b, u, hue); break;
                case "necrotic":
                    Wither(id, a, b, u, hue); break;
                case "acid": case "poison":
                    Corrode(kind, b, u, hue); break;
                case "fire":
                    FireBloom(id, b, u); break;
                case "cold":
                    Freeze(b, u); break;
                case "radiant":
                    Halo(id, b, u, hue); break;
                case "lightning":
                    for (int i = 0; i < 6; ++i)
                    {
                        Vector2 d = Dir(i * Turn / 6);
                        Fork(b + d * (13 + 24 * burst), b + Dir(i * Turn / 6 + .7f) * (29 + 17 * burst),
                            age + i, Fade(hue, 1 - u * 1.6f), 4);
                    }
                    Sparkle(b, 22 * (1 - u), Fade(Frost, alpha));
                    break;
                case "physical":
                    SteelImpact(b, (b-a).normalized, Vector2.Perpendicular((b-a).normalized), age,
                        Sand, false, id == "earthquake" || id == "catapult", false);
                    break;
                default:
                    ForceStrike(id, b, u, hue); break;
            }
        }

        static Color SpellTint(string id, string kind)
        {
            switch (id)
            {
                case "eldritch-blast": case "disintegrate": return Mint;
                case "bless": case "holy-aura": case "divine-favor": case "shield-of-faith": return Sun;
                case "darkness": case "blindness-deafness": case "black-tentacles": return Rot;
                case "mirror-image": case "misty-step": case "moonbeam": case "web": return Frost;
                case "wall-of-fire": case "fire-shield": return FireOrange;
                case "wall-of-stone": case "stoneskin": case "barkskin": return Sand;
                case "wall-of-ice": return Glacier;
                case "wall-of-thorns": return Miasma;
                case "vampiric-touch": case "harm": return Rose;
            }
            switch (kind)
            {
                case "lightning": return ArcSilver;
                case "cold": case "ward": return Glacier;
                case "thunder": return WaveBlue;
                case "poison": case "nature": return Miasma;
                case "acid": return Acid;
                case "buff": case "wind": return Sea;
                case "psychic": case "debuff": return Rose;
                case "radiant": return Sun;
                case "heal": return Mint;
                case "dispel": return Frost;
                case "physical": return Sand;
                case "fire": return FireOrange;
                case "necrotic": return new Color32(190, 112, 243, 255);
                default: return Spirit;
            }
        }

        static void CastMotion(string id, string kind, Vector2 a, Vector2 b, float f, Color hue)
        {
            float intensity = Mathf.Clamp01(f * 6);
            Color light = Fade(hue, intensity);
            if (kind == "teleport")
            {
                Portal(a, f * .68f, Spirit, false);
                Seal(b, 9 + 21 * f, 6, f * 1.5f, light);
                return;
            }
            if (kind == "summon" || kind == "wall" || kind == "ward" || kind == "control" ||
                kind == "buff" || kind == "debuff" || kind == "heal" || kind == "illusion" || kind == "dispel")
            {
                bool binding = kind == "control" || kind == "debuff" || kind == "dispel";
                float r = binding ? 53 - 28 * f : 12 + 16 * f;
                Seal(b, r, kind == "summon" ? 5 : 6, f * (binding ? -1 : 1), light);
                Glow(b, 52, Fade(hue, f));
                if (a != b) Comet(a, b, f, 0, light, 3);
                return;
            }
            if (id == "meteor-swarm" || id == "ice-storm" || id == "storm-of-vengeance" || id == "fire-storm")
            {
                Ring(b, 24 + 20 * f, 1.3f, light);
                for (int i = 0; i < 6; i++)
                {
                    float g = Mathf.Clamp01((f - i * .044f) / (1 - i * .044f));
                    Vector2 target = b + Dir(i * 2.4f) * (i * 10);
                    Vector2 head = target + new Vector2(-72, -170) * (1 - g * g);
                    Glow(head, 36, light);
                    Line(head, head + new Vector2(-18, -44), 9, Fade(hue, .55f * intensity));
                    Dot(head, 8, light);
                    Dot(head, 4, Fade(Lemon, intensity));
                }
                return;
            }
            if (kind == "lightning" || id == "disintegrate")
            {
                if (id == "call-lightning") a = b + Vector2.down * 240;
                Vector2 end = Vector2.Lerp(a,b,Mathf.Clamp01((f - .3f) / .7f));
                if (f > .3f) Fork(a,end,f,light,Mathf.Clamp((int)((end-a).magnitude/14),5,24));
                Sparkle(end, 12 * intensity, light);
                return;
            }
            if (id == "flame-strike" || id == "moonbeam" || id == "sunburst")
            {
                Vector2 top = b + Vector2.down * 170;
                Vector2 tip = Vector2.Lerp(top,b,f);
                Line(top, tip, 37, Fade(hue,.25f));
                Line(top, tip, 9, light);
                Sparkle(tip, 19, SolarCore);
                Ring(b, 44 - 21 * f, 2, light);
                return;
            }
            if (id == "flame-blade" || id == "spiritual-weapon" || id == "arcane-sword")
            {
                SteelCut(b,Vector2.right,Vector2.up,(f-1)*.35f,.35f,false,false,hue);
                return;
            }
            if (id == "scorching-ray" || id == "prismatic-spray")
            {
                for (int i = -1; i <= 1; i++)
                    Comet(a, b, f, i * 31, id == "prismatic-spray" ? Color.HSVToRGB((i+1)*.35f,.8f,1) : light, 3);
                return;
            }
            if (kind == "poison" || kind == "wind" || kind == "nature")
            {
                Vector2 n = Vector2.Perpendicular((b-a).normalized);
                for (int i = 0; i < 17; i++)
                {
                    float u = Mathf.Max(0, f - .036f * i);
                    Vector2 p = Vector2.Lerp(a,b,u) + n * (Mathf.Sin(i * 2.3f + f * 6) * u * 18);
                    Puff(p, (9 + 14 * u), Fade(hue,.48f * intensity));
                    Dot(p, 2, Fade(Lemon, intensity));
                }
                return;
            }
            if (kind == "psychic" || id == "shatter")
            {
                for (int i = 0; i < 4; i++)
                {
                    float u = f - .12f * i;
                    if (u > 0) Ring(Vector2.Lerp(a, b, u), 8 + 13 * u, 2, light);
                }
                return;
            }
            if (id == "eldritch-blast" || id == "sunbeam" || id == "ray-of-enfeeblement")
            {
                Vector2 head = Vector2.Lerp(a,b,f);
                Vector2 n = Vector2.Perpendicular((b-a).normalized);
                Line(a,head,13,Fade(hue, .27f));
                Line(a,head,5,light);
                Line(a,head,2,Color.white);
                Vector2 p = a;
                for (int i = 1; i <= 24; i++)
                {
                    float u = i / 24f;
                    Vector2 q = Vector2.Lerp(a,head,u) + n * (Mathf.Sin(27*u - 12*f) * 9 * Mathf.Sin(Mathf.PI*u));
                    Line(p,q,2,light);
                    p = q;
                }
                Sparkle(head, 16, light);
                return;
            }
            Comet(a,b,f,kind == "acid" ? 28 : 0,light,kind == "force" ? 7 : 5);
        }

        static void Comet(Vector2 a, Vector2 b, float f, float bend, Color hue, float width)
        {
            Vector2 n = Vector2.Perpendicular((b-a).normalized);
            Vector2 p = Vector2.Lerp(a,b,f) + n * (bend * Mathf.Sin(f * Mathf.PI));
            Glow(p, width * 6, hue);
            Dot(p, width * 1.3f, hue);
            Dot(p, width * .68f, Color.white);
            for (int i = 1; i <= 14; i++)
            {
                float u = f - i * .025f;
                if (u < 0) break;
                float k = 1 - i/15f;
                Vector2 q = Vector2.Lerp(a,b,u) + n * (bend * Mathf.Sin(u * Mathf.PI));
                Line(p,q,1.4f * width * k, Fade(hue,k));
                Line(p,q,.49f * width * k, Fade(Color.white,k));
                Glow(q,width * k * 4,Fade(hue,k));
                p = q;
            }
        }

        static void Fork(Vector2 start, Vector2 end, float t, Color hue, int count)
        {
            if (hue.a <= 0) return;
            Vector2 p = start, n = Vector2.Perpendicular((end-start).normalized);
            for (int i = 1; i <= count; i++)
            {
                float f = (float)i / count;
                float displacement = Mathf.Sin(19 * t + i * 2.7f) * (6 + 9 * Seed(i)) * Mathf.Sin(f * Mathf.PI);
                Vector2 q = Vector2.Lerp(start,end,f) + n * displacement;
                Line(p,q,8,Fade(hue,.38f));
                Line(p,q,3.1f,hue);
                Line(p,q,1.25f,Fade(Color.white,hue.a));
                p = q;
            }
        }

        static void Seal(Vector2 b, float r, int count, float angle, Color hue)
        {
            if (hue.a <= 0) return;
            Ring(b,r+4,1.5f,hue);
            Ring(b,r*.68f,1,hue);
            for (int i=0;i<count;i++)
            {
                Vector2 p = b + Dir(angle+i*Turn/count)*r;
                Vector2 q = b + Dir(angle+(i+2)*Turn/count)*r;
                Line(p,q,1.1f,hue);
                Dot(p,2.4f,Fade(Color.white,hue.a));
            }
        }

        static void Clockwork(string id, Vector2 b, float u, Color hue)
        {
            float alpha=1-u*u;
            float angle=(id=="time-stop"?Mathf.Min(1,5*u):id=="haste"?u*3:u*.25f)*Turn;
            Ring(b,31,2.4f,Fade(hue,alpha));
            for(int i=0;i<12;i++)
            {
                Vector2 axis=Dir(i*Turn/12);
                Line(b+axis*(i%3==0?21:25),b+axis*29,2,Fade(Lemon,alpha));
            }
            Line(b,b+Dir(angle)*23,2.5f,Fade(Lemon,alpha));
            Line(b,b+Dir(angle/12-1.57f)*15,3,Fade(hue,alpha));
            Dot(b,4,Fade(Color.white,alpha));
        }

        static void Aegis(Vector2 b, float u, Color hue)
        {
            float alpha = 1 - u*u;
            float r = 25 + 8 * Mathf.Sin(Mathf.PI * u);
            Ring(b,r,3,Fade(hue,alpha));
            for (int i=0;i<6;i++)
            {
                Vector2 p = b + Dir(i * Turn/6 + u)*r;
                Vector2 q = b + Dir((i+1) * Turn/6 + u)*r;
                Line(p,q,4,Fade(hue,alpha));
                Line(p,q,1.5f,Fade(Frost,alpha));
                Dot(p,3,Fade(Color.white,alpha));
            }
            // Small pointed shield, with a high-contrast spine and central boss.
            Vector2 top = b + Vector2.down*15, low = b + Vector2.up*18;
            for (int i=-1;i<=1;i+=2)
            {
                Vector2 p = b + new Vector2(13*i,-10), q = b + new Vector2(10*i,7);
                Line(top,p,3,Fade(Lemon,alpha));Line(p,q,3,Fade(Lemon,alpha));Line(q,low,3,Fade(Lemon,alpha));
            }
            Line(top,low,2,Fade(hue,alpha));
            Sparkle(b,7,Fade(Color.white,alpha));
        }

        static void Benediction(Vector2 b, float u, Color hue, bool health)
        {
            float alpha = 1-u*u;
            Ring(b,23+u*23,2,Fade(hue,alpha));
            for (int i=0;i<12;i++)
            {
                float v = u*1.65f - Seed(40+i)*.65f;
                if (v<0 || v>1) continue;
                Vector2 p = b + new Vector2(50*Seed(i)-25+5*Mathf.Sin(i+5*v),25-76*v);
                Sparkle(p,6,Fade(i%2==0?hue:Lemon,Mathf.Sin(v*Mathf.PI)));
            }
            if (health)
            {
                Vector2 p = b + Vector2.down*(14*u);
                Line(p-Vector2.right*12,p+Vector2.right*12,7,Fade(Lemon,alpha));
                Line(p-Vector2.up*12,p+Vector2.up*12,7,Fade(Lemon,alpha));
            }
            else
            {
                for (int i=0;i<3;i++)
                {
                    Vector2 p=b+Vector2.down*(34*u-17+i*10);
                    Line(p,p+new Vector2(-10,7),3,Fade(Lemon,alpha));
                    Line(p,p+new Vector2(10,7),3,Fade(Lemon,alpha));
                }
            }
        }

        static void Portal(Vector2 b, float u, Color hue, bool collapsing)
        {
            float alpha = 1-u*u;
            float r = collapsing ? 32*(1-u) : 7+33*Mathf.Sin(u*2.3f);
            Dot(b,r,Fade(Rot,.76f*alpha));
            for (int i=0;i<4;i++)
            {
                Vector2 p=b;
                for (int j=1;j<=10;j++)
                {
                    float f=j*.1f;
                    Vector2 q=b+Dir(i*1.57f+f*3.8f-6*u)*r*f;
                    Line(p,q,3,Fade(hue,alpha*f));
                    p=q;
                }
            }
            Ring(b,r,2,Fade(Frost,alpha));
        }

        static void Binding(string id, string kind, Vector2 b, float u, Color hue)
        {
            Color light = Fade(hue,1-u*u);
            bool vine=kind=="nature" || id=="entangle" || id=="grasping-vine" || id=="black-tentacles";
            if (vine || id=="web")
            {
                for (int i=0;i<7;i++)
                {
                    Vector2 axis=Dir(i*Turn/7), n=Vector2.Perpendicular(axis);
                    Vector2 p=b+axis*40;
                    for (int j=1;j<=7;j++)
                    {
                        Vector2 q=b+axis*(40-j*4)+n*(vine?Mathf.Sin(i+j*1.3f+u*5)*5:0);
                        Line(p,q,vine?5-j*.45f:1.5f,light);
                        if (!vine && j%2==0) Line(q,b+Dir((i+1)*Turn/7)*(40-j*4),1,light);
                        if (vine && j%3==0) Line(q,q+n*7,2,Fade(Lemon,light.a));
                        p=q;
                    }
                }
                return;
            }
            if (kind=="debuff")
            {
                for(int i=0;i<3;i++)
                {
                    Vector2 p=b+Vector2.up*(32*u-12-i*10);
                    Line(p,p+new Vector2(11,-7),3,light);Line(p,p+new Vector2(-11,-7),3,light);
                }
                Ring(b,32-u*15,2,light);
                return;
            }
            // Luminous shackles, two crossed chains moving in from the corners.
            for(int i=-1;i<=1;i+=2)
                for(int j=-4;j<=4;j++)
                {
                    Vector2 p=b+new Vector2(i,1)*j*5;
                    Ring(p,5.5f,2,light);Dot(p,1.5f,Fade(Frost,light.a));
                }
        }

        static void Trance(string id, string kind, Vector2 b, float u, Color hue)
        {
            float alpha=1-u*u;
            if(id=="sleep")
            {
                for(int i=0;i<3;i++)
                {
                    Vector2 p=b+new Vector2(6+11*i,-18-10*i-u*20);
                    Vector2 right=Vector2.right*(7+i*2),down=Vector2.up*(8+i*2);
                    Line(p,p+right,2,Fade(Frost,alpha));
                    Line(p+right,p+down,2,Fade(Frost,alpha));
                    Line(p+down,p+right+down,2,Fade(Frost,alpha));
                }
                return;
            }
            for(int i=0;i<3;i++)
            {
                Color c=kind=="psychic" ? hue : Color.HSVToRGB(i/3f+u*.14f,.66f,1);
                Vector2 p=b;
                for(int j=1;j<=18;j++)
                {
                    float v=j/18f;
                    Vector2 q=b+Dir(i*Turn/3+6*v-6*u)*(v*37);
                    q.y+=Mathf.Sin(j*2+9*u)*(kind=="psychic"?5:1);
                    Line(p,q,2.5f,Fade(c,alpha*v));p=q;
                }
                Sparkle(p,7,Fade(c,alpha));
            }
        }

        static void Rampart(string id, Vector2 b, float u, Color hue)
        {
            for(int i=-2;i<=2;i++)
            {
                float amount=Mathf.Clamp01(8*u-.4f*Mathf.Abs(i));
                Vector2 p=b+new Vector2(i*21,15);
                Vector2 q=p+Vector2.down*(amount*(28+13*Seed(i)));
                if(id=="wall-of-fire")Flame(q,new Vector2(30,50),6*i,Fade(FireGold,1-u));
                Line(p,q,20,Fade(hue,.74f*(1-u*u)));
                Line(q-Vector2.right*9,q+Vector2.right*9,2,Fade(Frost,1-u*u));
            }
        }

        static void Pressure(string id, string kind, Vector2 b, float u, Color hue)
        {
            float alpha=1-u;
            for(int i=0;i<3;i++)
            {
                float v=Mathf.Clamp01((u-.1f*i)*1.5f);
                if(v<=0 || v>=1)continue;
                if(kind=="wind")
                {
                    Vector2 p=b+Dir(i*Turn/3+8*u)*13;
                    for(int j=1;j<=12;j++)
                    {
                        Vector2 q=b+Dir(i*Turn/3+8*u-j*.2f)*(13+j*4);
                        Line(p,q,4-j*.22f,Fade(Frost,alpha));p=q;
                    }
                }
                else Ring(b,7+104*v*(2-v),4*(1-v),Fade(Frost,1-v));
            }
            if(id=="shatter")
                for(int i=0;i<12;i++)
                    IceShard(b + Dir(i*2.4f)*(18+u*69),Dir(i*2.4f+5*u),12*alpha,alpha);
        }

        static void Wither(string id, Vector2 a, Vector2 b, float u, Color hue)
        {
            float alpha=1-u*u;
            for(int i=0;i<7;i++)
            {
                Vector2 p=b+Dir(i*Turn/7-2*u)*(18+u*10);
                Puff(p,19,Fade(Rot,alpha*.86f));
                Flame(p,new Vector2(14,27),0,Fade(hue,alpha*.67f));
                Dot(p,1.6f,Fade(Color.white,alpha));
            }
            if(id=="vampiric-touch" || id=="life-transference") Comet(b,a,u,19,Fade(Rose,alpha),5);
            else if(id=="chill-touch" || id=="inflict-wounds")
            {
                Vector2 palm=b+Vector2.up*(13-11*u);
                Dot(palm,8,Fade(Frost,alpha));
                for(int i=-2;i<=2;i++)
                {
                    Vector2 joint=palm+new Vector2(i*6,-14+Mathf.Abs(i)*2);
                    Line(palm+Vector2.right*(i*3),joint,3,Fade(Frost,alpha));
                    Line(joint,joint+new Vector2(-i,-6+8*u),2,Fade(Frost,alpha));
                }
            }
        }

        static void Corrode(string kind, Vector2 b, float u, Color hue)
        {
            float alpha=1-u*u;
            for(int i=0;i<14;i++)
            {
                Vector2 p=b+Dir(i*2.4f)*(9+32*u)*Seed(i+3);
                p.y-=24*u*Seed(i);
                if(kind=="poison") Puff(p,13+13*u,Fade(hue,.58f*alpha));
                else Dot(p+Vector2.up*15,10*alpha,Fade(hue,.5f*alpha));
                Ring(p,2+5*Seed(i),1.3f,Fade(Citron,alpha));
                Dot(p-Vector2.one*2,1.4f,Fade(Frost,alpha));
            }
        }

        static void FireBloom(string id, Vector2 b, float u)
        {
            float size=id=="meteor-swarm" || id=="fire-storm" ? 91 : id=="flame-strike" ? 60 : 36;
            float r=size*(1-Mathf.Pow(1-u,6)), alpha=1-u;
            for(int i=0;i<13;i++)
            {
                Vector2 p=b+Dir(i*2.4f)*r*(.3f+Seed(i)*.7f);
                Puff(p,r*.42f,Fade(FireRed,alpha));
                Flame(p+Vector2.down*(.31f*r),new Vector2(.5f*r,1.3f*r),19*Mathf.Sin(3*i+u*10),Fade(FireOrange,alpha));
                Glow(p,r*.65f,Fade(FireCore,alpha));
            }
            FireCinders(b,u,size,9);
        }

        static void Freeze(Vector2 b, float u)
        {
            float r=35*(1-Mathf.Pow(1-u,8));
            for(int i=0;i<6;i++)
            {
                Vector2 axis=Dir(i*Turn/6);
                IceShard(b,axis,r,1-u*u);
                for(int j=-1;j<=1;j+=2)
                {
                    Vector2 p=b+axis*r*.55f;
                    Line(p,p+Dir(i*Turn/6+j*.9f)*r*.42f,2,Fade(Frost,1-u));
                }
            }
        }

        static void Halo(string id, Vector2 b, float u, Color hue)
        {
            float alpha=1-u*u;
            Ring(b,25+9*u,2,Fade(hue,alpha));
            for(int i=0;i<12;i++)
            {
                Vector2 axis=Dir(i*Turn/12+u*.55f);
                float r=40+(i%2)*12;
                Line(b+axis*23,b+axis*r,3,Fade(hue,alpha));
                Sparkle(b+axis*r,4,Fade(SolarCore,alpha));
            }
            if (id=="guiding-bolt") Seal(b,19,5,-u,Fade(SolarCore,alpha));
            else Sparkle(b,21,Fade(SolarCore,alpha));
        }

        static void ForceStrike(string id, Vector2 b, float u, Color hue)
        {
            float alpha=1-u;
            for(int i=0;i<10;i++)
            {
                Vector2 d=Dir(i*2.4f);
                Vector2 p=b+d*(7+44*u*(2-u));
                Line(p,p-d*15*alpha,3*alpha,Fade(hue,alpha));
                Dot(p,1.8f,Fade(Frost,alpha));
            }
            if(id=="disintegrate")
            {
                for(int i=0;i<23;i++)
                {
                    Vector2 p=b+Dir(i*2.4f)*Seed(i)*27;
                    p.y-=u*Seed(i+99)*56;
                    Line(p,p+Vector2.up*3,3,Fade(Mint,alpha));
                }
            }
            Ring(b,20+28*u,2,Fade(hue,alpha));
            Sparkle(b,19*alpha,Fade(Color.white,alpha));
        }
    }
}
