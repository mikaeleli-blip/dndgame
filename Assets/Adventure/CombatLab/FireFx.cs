using UnityEngine;

namespace Adventure.CombatLab
{
    internal static partial class ArenaFx
    {
        static readonly Color FireAsh = new Color32(46, 27, 31, 255);
        static readonly Color FireRed = new Color32(226, 43, 9, 255);
        static readonly Color FireOrange = new Color32(255, 113, 12, 255);
        static readonly Color FireGold = new Color32(255, 206, 53, 255);
        static readonly Color FireCore = new Color32(255, 250, 199, 255);

        // Emitters are sampled by elapsed time. Frame rate and gameplay dice never
        // affect the shape of a blast or the paths of individual sparks.
        static void Fire(Vector2 a, Vector2 b, float time, float travel, bool big, bool miss)
        {
            if (time < 0f) return;
            float t = time - travel;
            if (t < 0f)
            {
                FireLaunch(a, b, time / travel, big);
                return;
            }
            if (miss)
            {
                if (t < .45f)
                {
                    float f = t / .45f;
                    Vector2 p = b + (b - a).normalized * (29f * f);
                    Puff(p + Vector2.up * (15f * f), 11f + 14f * f, Fade(FireAsh, .56f * (1f - f)));
                    Glow(p, 23f, Fade(FireOrange, 1f - f));
                    FireCinders(p, f, 21f, 6);
                }
                return;
            }
            float life = t / (big ? 1.6f : .84f);
            if (life >= 1f) return;
            float radius = big ? 224f : 39f;
            float front = 1f - Mathf.Pow(1f - Mathf.Clamp01(life / .29f), 2.5f);
            float heat = 1f - Mathf.SmoothStep(0f, 1f, life * 1.48f);
            Vector2 center = b + Vector2.up * (life * radius * .13f);
            Glow(center, radius * (.25f + front), Fade(FireRed, .91f * heat));
            if (life < .39f)
            {
                float rim = radius * (.08f + .92f * front);
                float fade = 1f - life / .39f;
                Ring(b, rim, big ? 9f : 4f, Fade(FireOrange, .58f * fade));
                Ring(b, rim, big ? 2.4f : 1.5f, Fade(FireCore, .94f * fade));
            }

            FirePlumes(b, radius, life, big ? 22 : 8, true);
            if (big) FirePlumes(b, radius, life, 14, false);
            if (life < .42f)
            {
                float flash = Mathf.Pow(1f - life / .42f, 2f);
                Glow(center, radius * (.35f + .45f * front), Fade(FireGold, 1.3f * flash));
                Puff(center, radius * (.17f + .25f * front), Fade(FireGold, flash));
                Glow(center, radius * .46f, Fade(FireCore, 1.5f * flash));
            }
            FireCinders(b, life, radius, big ? 33 : 12);
        }

        static void FireLaunch(Vector2 a, Vector2 b, float f, bool big)
        {
            float size = big ? 12f : 7f;
            Vector2 path = b - a;
            Vector2 aim = path.sqrMagnitude > .01f ? path.normalized : Vector2.up;
            Vector2 side = Vector2.Perpendicular(aim);
            Vector2 p = a + path * f;
            float trail = Mathf.Min(size * 9f, path.magnitude * f);
            float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f;
            Glow(a, size * 4f, Fade(FireGold, 1f - f * 4f));
            for (int i = 13; i > 0; --i)
            {
                float s = i / 14f;
                float wave = Mathf.Sin(10f * s - 19f * f);
                Vector2 q = p - aim * (s * trail) + side * (size * s * wave * .65f);
                Glow(q, size * (2.4f - s), Fade(FireRed, 1f - s));
                Flame(q, new Vector2(2f, 4.1f) * (size * (1f - s)),
                    angle + 17f * wave, Color.Lerp(FireGold, FireRed, s));
                float sideSign = (i & 1) == 0 ? 1f : -1f;
                q += side * (sideSign * size * (.7f + s) * (.8f + Seed(i)));
                Line(q, q - aim * (2f + 8f * Seed(i + 45)), 1.4f, Fade(FireGold, 1f - s));
            }
            Glow(p, size * 4.7f, FireOrange);
            Dot(p, size, FireGold);
            Flame(p - aim * size, new Vector2(size * 1.6f, size * 4.1f), angle, FireCore);
            Dot(p, size * .70f, FireCore);
        }

        static void FirePlumes(Vector2 b, float radius, float life, int count, bool outer)
        {
            // Outer lobes outrun the slower central boil. Buoyancy and curling
            // motion take over as the outward impulse decays.
            for (int i = 0; i < count; ++i)
            {
                int k = 120 + (outer ? 0 : 200) + i * 7;
                float spread = Seed(k);
                float start = (outer ? .02f : .08f) * Seed(k + 1);
                float age = (life - start) / (.71f + .19f * spread);
                if (age <= 0f || age >= 1f) continue;
                float growth = 1f - Mathf.Pow(1f - Mathf.Clamp01(age * 2.6f), 3f);
                float theta = 6.2831853f * (i + .5f * Seed(k + 2)) / count;
                float curl = Mathf.Sin(age * 9f + theta * 3f) * .12f;
                float reach = outer ? .68f + .17f * spread : .12f + .42f * spread;
                float r = radius * (.095f + .085f * Seed(k + 3)) * (.42f + .58f * growth);
                if (!outer) r *= 1.45f;
                Vector2 p = b + Dir(theta + curl) * (radius * reach * growth);
                p.y -= radius * (.06f + .17f * Seed(k + 4)) * age * age;
                float rise = Mathf.Clamp01(age * 21f);
                float smoke = Mathf.Sin(age * Mathf.PI);
                Puff(p + Vector2.up * (r * age), r * (1.25f + age), Fade(FireAsh, .64f * smoke));
                float hot = rise * (1f - Mathf.SmoothStep(0f, 1f, age * 1.5f));
                if (hot < .01f) continue;
                Vector2 direction = Dir(theta + 3f * curl) * (1f - age) + Vector2.up * (1.5f * age);
                float angle = 90f + Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Puff(p, r * 1.36f, Fade(FireRed, hot));
                Puff(p - direction * (.24f * r), r, Fade(FireOrange, hot));
                Flame(p + direction * (.52f * r), new Vector2(1.6f, 3.1f + Seed(k + 5)) * r,
                    angle, Fade(FireOrange, hot));
                Flame(p, new Vector2(.88f, 2.35f) * r, angle + 8f, Fade(FireGold, hot));
                Glow(p - direction * (.41f * r), r * .86f, Fade(FireCore, hot * hot));
            }
        }

        static void FireCinders(Vector2 center, float f, float radius, int count)
        {
            for (int i = 0; i < count; ++i)
            {
                int k = 540 + 4 * i;
                float age = f / (.48f + Seed(k) * .52f);
                if (age >= 1f) continue;
                Vector2 d = Dir(2.4f * i + Seed(k + 1));
                float reach = .42f + Seed(k + 2) * .65f;
                Vector2 p = center + d * (reach * radius * (1f - Mathf.Pow(1f - age, 4f)));
                p.y -= radius * age * (.52f - .45f * age);
                float size = .8f + 1.2f * Seed(k + 3);
                float light = 1f - age;
                Glow(p, size * 4f, Fade(FireOrange, light));
                Line(p, p - d * (1f + Mathf.Min(radius * .18f, 18f) * light * light),
                    size, Fade(Color.Lerp(FireCore, FireOrange, age), light));
            }
        }
    }
}
