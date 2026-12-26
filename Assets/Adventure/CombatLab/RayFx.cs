using UnityEngine;

namespace Adventure.CombatLab
{
    internal static partial class ArenaFx
    {
        static readonly Color Glacier = new Color32(51, 213, 255, 255);
        static readonly Color IceBlue = new Color32(39, 118, 255, 255);
        static readonly Color Sun = new Color32(255, 185, 41, 255);
        static readonly Color SolarCore = new Color32(255, 253, 199, 255);
        static readonly Color Acid = new Color32(177, 255, 19, 255);
        static readonly Color Venom = new Color32(40, 164, 29, 255);
        static readonly Color Citron = new Color32(250, 255, 148, 255);

        static void RaySpell(string key, Vector2 a, Vector2 b, float time, float travel, bool miss)
        {
            if (time < 0f || travel <= 0f) return;
            float f = Mathf.Clamp01(time / travel), t = time - travel;
            if (key == "frost") FrostRay(a, b, f, t, miss);
            else if (key == "sacred") SacredFlame(b, f, t, miss);
            else if (key == "acid") AcidSplash(a, b, f, t, miss);
        }

        // A pointed prism with a cool shadow face and a bright beveled edge.
        static void IceShard(Vector2 root, Vector2 axis, float length, float alpha)
        {
            Vector2 tip = root + axis * length;
            Vector2 mid = root + axis * (.31f * length);
            Vector2 facet = Vector2.Perpendicular(axis) * (.16f * length);
            Line(root, mid, .29f * length, Fade(IceBlue, alpha));
            Line(mid, tip, .105f * length, Fade(Glacier, alpha));
            Line(mid - facet, tip, 1.45f, Fade(Glacier, alpha));
            Line(root, mid + facet, 1.8f, Fade(Frost, alpha));
            Line(mid + facet, tip, 1.65f, Fade(Frost, alpha));
            Line(root, tip, 1f, Fade(Color.white, alpha));
        }

        static void FrostRay(Vector2 a, Vector2 b, float f, float t, bool miss)
        {
            if (t >= 1.24f) return;
            float beam = Mathf.Clamp01(f * 6f) * Mathf.Clamp01(1f - t * 4.5f);
            if (beam > 0f)
            {
                Vector2 d = (b - a).normalized, side = Vector2.Perpendicular(d);
                Vector2 head = Vector2.Lerp(a, b, f * f);
                Vector2 start = Vector2.Lerp(a, b, Mathf.Clamp01(t * 5f));
                Glow(start, 45f, Fade(IceBlue, beam));
                Line(start, head, 16f, Fade(IceBlue, beam * .32f));
                Line(start, head, 7f, Fade(Glacier, beam * .8f));
                Line(start, head, 2.4f, Fade(Frost, beam));
                for (int i = 0; i < 14; i++)
                {
                    float u = Mathf.Repeat(i / 14f + f * .66f, 1f);
                    float offset = Mathf.Sin(13f * u - f * 9f) * 9f;
                    Vector2 p = Vector2.Lerp(start, head, u) + side * ((i & 1) == 0 ? offset : -offset);
                    float size = (.45f + Seed(i + 400)) * Mathf.Sin(u * Mathf.PI);
                    Glow(p, 16f * size, Fade(Glacier, beam));
                    Line(p, p - d * (11f * size), 1.8f, Fade(Frost, beam * size));
                }
                Glow(head, 36f, Fade(Glacier, beam));
                Sparkle(head, 11f, Fade(Color.white, beam));
            }
            if (t < 0f) return;
            if (miss)
            {
                Glow(b + (b - a).normalized * (60f * t), 18f, Fade(Glacier, 1f - 3f * t));
                return;
            }

            float growth = 1f - Mathf.Pow(1f - Mathf.Clamp01(t * 4f), 3f);
            float fade = Mathf.Clamp01((1.24f - t) * 1.6f);
            Glow(b, 69f, Fade(Glacier, fade));
            Ring(b, 8f + growth * 20f, 2f, Fade(Frost, fade));
            Sparkle(b, 24f, Fade(Frost, 1f - 3f * t));
            for (int i = 0; i < 12; i++)
            {
                Vector2 axis = Dir(i * Mathf.PI / 6f);
                float size = ((i & 1) == 0 ? 26f : 13f) * growth;
                if (size > .5f)
                    IceShard(b + axis * (growth * 16f), axis, size, fade);
                float u = Mathf.Clamp01(t / (.5f + Seed(i + 220) * .65f));
                Vector2 chip = b + axis * (24f + 35f * u) + Vector2.up * (33f * u * u);
                Line(chip, chip + Dir(i + u * 8f) * 5f, 2.5f, Fade(Frost, 1f - u));
            }
        }

        static void SacredFlame(Vector2 b, float f, float t, bool saved)
        {
            if (t >= 1.24f) return;
            float power = Mathf.Clamp01(f * 4f) * Mathf.Clamp01(1f - t / (saved ? .24f : .65f));
            float height = Mathf.Min(204f, b.y - 4f);
            Vector2 sky = b - Vector2.up * height;
            Vector2 head = Vector2.Lerp(sky, b, f * f * f);
            float halo = 35f - 12f * f + Mathf.Max(0, t) * (saved ? 165f : 27f);
            Ring(b, halo, 1.8f, Fade(Sun, power));
            Ring(b, halo - 4f, 1f, Fade(SolarCore, power));
            for (int i = 0; i < 12; i++)
            {
                Vector2 d = Dir(i * Mathf.PI / 6f + f * .52f);
                Line(b + d * (halo + 2f), b + d * (halo + ((i % 3 == 0) ? 13f : 5f)),
                     1.8f, Fade(SolarCore, power));
            }
            if (power > 0f)
            {
                float column = power * Mathf.Clamp01(f * 2f);
                Line(sky, head, 38f, Fade(Sun, .15f * column));
                Line(sky, head, 17f, Fade(Sun, .56f * column));
                Line(sky, head, 5f, Fade(SolarCore, column));
                for (int i = 0; i < 8; i++)
                {
                    Vector2 shift = Vector2.right * ((i & 1) == 0 ? -1f : 1f) * (9f + 13f * Seed(i + 120));
                    Vector2 p = Vector2.Lerp(sky, head, Mathf.Repeat(f * 1.5f + i / 8f, 1f));
                    Line(p + shift, p + shift - Vector2.up * 21f, 1.4f, Fade(SolarCore, column));
                }
                Glow(head, 58f, Fade(Sun, power));
                Sparkle(head, 23f, Fade(SolarCore, power));
            }
            if (t < 0f) return;
            if (saved)
            {
                for (int i = 0; i < 9; i++)
                    Sparkle(b + Dir(2.4f * i) * (20f + t * 56f), 4f, Fade(SolarCore, 1f - 2.4f * t));
                return;
            }
            float hot = Mathf.Clamp01(1f - t / .92f);
            Glow(b, 90f, Fade(Sun, hot));
            for (int i = 0; i < 7; i++)
            {
                float x = (i - 3f) * 7f;
                float h = (70f - Mathf.Abs(x) * 1.6f + 9f * Mathf.Sin(18f * t + i * 4f)) * hot;
                Vector2 p = b + new Vector2(x, 13f - h * .5f - 20f * t);
                Flame(p, new Vector2(26f, h), x, Fade(Sun, hot));
                Flame(p + Vector2.up * 4f, new Vector2(14f, h * .75f), x, Fade(SolarCore, hot));
            }
            for (int i = 0; i < 15; i++)
            {
                float u = t / (.66f + .57f * Seed(24 + i));
                if (u >= 1f) continue;
                Vector2 p = b + Dir(i * 2.4f) * (11f + 26f * Mathf.Sqrt(u)) - Vector2.up * (56f * u);
                Sparkle(p, 3f + 3f * Seed(i), Fade(SolarCore, 1f - u));
            }
        }

        static Vector2 AcidArc(Vector2 a, Vector2 b, float f)
        {
            // Limit the arc on the top row so the bubble stays inside the board.
            float h = Mathf.Min(83f, (.5f * (a.y + b.y) - 15f) * .8f);
            Vector2 p = Vector2.Lerp(a, b, f);
            p.y = Mathf.Max(14f, p.y - 4f * h * f * (1f - f));
            return p;
        }

        static void AcidSplash(Vector2 a, Vector2 b, float f, float t, bool saved)
        {
            if (t < 0f)
            {
                for (int i = 1; i <= 11; i++)
                {
                    float u = f - i * .022f;
                    if (u <= 0f) break;
                    Vector2 q = AcidArc(a, b, u) + Dir(i * 1.9f) * (2f + i * .52f);
                    Dot(q, 5f - i * .37f, Fade(Acid, 1f - i * .074f));
                }
                Vector2 p = AcidArc(a, b, f);
                Glow(p, 39f, Acid);
                Dot(p, 13f, Venom);
                Ring(p, 13f, 2.5f, Acid);
                Dot(p + new Vector2(-3, -4), 6f, Acid);
                Dot(p + new Vector2(-5, -6), 2.5f, Color.white);
                Dot(p + new Vector2(4, 5), 2.7f, Citron);
                return;
            }
            if (t >= (saved ? .56f : 1.48f)) return;
            if (!saved)
            {
                float strength = Mathf.Clamp01((1.46f - t) * 1.48f);
                float r = Mathf.Min(1f, .34f + 3.5f * t) * strength;
                Glow(b, 58f, Fade(Acid, strength));
                for (int i = 0; i < 9; i++)
                {
                    Vector2 pool = b + Dir(i * 2.4f) * (16f * r);
                    float size = r * (9f + 8f * Seed(i + 18));
                    Dot(pool, size, Fade(Venom, strength * .76f));
                    Dot(pool, size * .77f, Fade(Acid, .49f * strength));
                }
                for (int i = 0; i < 11; i++)
                {
                    float u = Mathf.Repeat(t * 1.64f + Seed(i), 1f);
                    Vector2 p = b + Dir(i * 2.4f) * (22f * r) - Vector2.up * (39f * u * u);
                    float intensity = Mathf.Sin(u * Mathf.PI) * strength;
                    Ring(p, 2f + 3f * u, 1.3f, Fade(Citron, intensity));
                    Puff(p - Vector2.up * 7f, 10f * u, Fade(Acid, intensity * .4f));
                }
            }
            for (int i = 0; i < 14; i++)
            {
                float u = t / (.34f + .21f * Seed(i + 78));
                if (u >= 1f) continue;
                Vector2 ray = Dir(2.4f * i);
                Vector2 drop = b + ray * ((saved ? 19f : 6f) + (21f + 25f * Seed(i + 5)) * u);
                drop.y -= 75f * u * (1f - u);
                float size = (2f + 3f * Seed(i + 8)) * (1f - u * u);
                Dot(drop, size, saved ? Venom : Acid);
                Dot(drop - Vector2.one * (size * .26f), size * .39f, Citron);
            }
        }
    }
}
