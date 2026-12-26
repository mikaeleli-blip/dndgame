using UnityEngine;

namespace Adventure.CombatLab
{
    internal static partial class ArenaFx
    {
        static readonly Color ArcHue = new Color32(133, 83, 255, 255);
        static readonly Color ArcSilver = new Color32(220, 215, 255, 255);
        static readonly Color WaveLight = new Color32(178, 239, 255, 255);
        static readonly Color WaveBlue = new Color32(78, 172, 239, 255);
        static readonly Color WaveDust = new Color32(206, 178, 142, 255);

        static void StormSpell(string key, Vector2 a, Vector2 b, float time, float travel)
        {
            if (time < 0 || travel <= 0 || time >= travel + 1.65f || (b - a).sqrMagnitude < .01f) return;
            Vector2 axis = (b - a).normalized;
            Vector2 side = Vector2.Perpendicular(axis);
            float f = Mathf.Clamp01(time / travel), age = time - travel;
            switch (key)
            {
                case "lightning": StormArc(a, axis, side, time, f, age); break;
                case "hands": StormFan(a, axis, side, time, f, age); break;
                case "thunder": StormWave(a, axis, side, f, age); break;
            }
        }

        // Find the actual arena edge instead of ending the bolt on the aim square.
        static float StormBoundary(float pos, float v)
        {
            if (Mathf.Abs(v) < .0001f) return float.PositiveInfinity;
            return ((v > 0 ? 560f : 0f) - pos) / v;
        }

        static void StormArc(Vector2 a, Vector2 d, Vector2 n, float t, float f, float age)
        {
            if (age >= .94f) return;
            float length = Mathf.Min(StormBoundary(a.x, d.x), StormBoundary(a.y, d.y));
            float reach = length * Mathf.Clamp01((f - .45f) / .55f);
            float charge = Mathf.Clamp01(f * 2.25f) * Mathf.Clamp01(1 - age * 3);
            Vector2 source = a + d * 18;
            Glow(source, 52, Fade(ArcHue, charge));
            Sparkle(source, 13 * charge, Fade(ArcSilver, charge));
            if (f < .75f)
            {
                for (int i = 0; i < 6; i++)
                {
                    Vector2 v = Dir(i * 1.0472f + 4 * f);
                    Vector2 p = source + v * (36 - 38 * f);
                    Vector2 q = Vector2.Lerp(p, source, .57f) + Vector2.Perpendicular(v) * 5;
                    Line(p, q, 1.2f, Fade(ArcSilver, charge));
                    Line(q, source, 1.6f, Fade(ArcHue, charge));
                }
            }
            if (reach <= 0) return;
            float energy = Mathf.Clamp01(1.22f - age * 2.1f);
            int segments = Mathf.Clamp(Mathf.CeilToInt(length / 16), 4, 33);
            Vector2 p0 = a;
            if (energy > 0)
            {
                // Fixed-distance knots keep the channel stable as the head moves.
                // Morph their offsets between seeded shapes instead of flashing the whole beam.
                float pulse = t * 14;
                int sample = Mathf.FloorToInt(pulse);
                float s = Mathf.SmoothStep(0, 1, pulse - sample);
                for (int i = 1; i <= segments; i++)
                {
                    int k = i * 83 + sample;
                    float x = Mathf.Min(reach, length * i / segments);
                    float offset = (Mathf.Lerp(Seed(k), Seed(k + 1), s) - .5f) * 23
                                 + 4 * Mathf.Sin(i * 1.87f + 21 * t);
                    Vector2 p = a + d * x + n * (offset * Mathf.Clamp01((length - x) / 17));
                    Glow(p, 37, Fade(ArcHue, energy * .94f));
                    Line(p0, p, 13, Fade(ArcHue, .49f * energy));
                    Line(p0, p, 6, Fade(ArcSilver, .88f * energy));
                    Line(p0, p, 2.8f * energy, Fade(Color.white, energy));
                    if (i % 4 == 2)
                    {
                        Vector2 branch = p;
                        float sign = i % 8 == 2 ? 1 : -1;
                        for (int j = 0; j < 4; j++)
                        {
                            float bend = Mathf.Lerp(Seed(k + j * 7), Seed(k + j * 7 + 1), s);
                            Vector2 q = branch + d * (bend * 19 - 3) + n * (sign * (4 + 7 * Seed(i + j)));
                            Line(branch, q, 4 - j * .85f, Fade(ArcHue, energy));
                            Line(branch, q, 1.6f - j * .3f, Fade(ArcSilver, energy));
                            branch = q;
                        }
                    }
                    p0 = p;
                    if (x >= reach) break;
                }
                Sparkle(p0, 21 * energy, Fade(ArcSilver, energy));
            }
            if (age < 0) return;
            for (int i = 0; i < 19; i++)
            {
                float v = age / (.45f + Seed(i + 127) * .48f);
                if (v >= 1) continue;
                Vector2 p = a + d * length * Seed(i + 55);
                Vector2 q = p + n * ((i % 2 == 0 ? 1 : -1) * 38 * Mathf.Sqrt(v)) + d * 15 * v;
                Glow(q, 12, Fade(ArcHue, 1 - v));
                Dot(q, 2.3f * (1 - v), Fade(ArcSilver, 1 - v));
            }
        }

        static void StormFan(Vector2 a, Vector2 d, Vector2 n, float t, float f, float age)
        {
            if (age >= 1.26f) return;
            float front = Mathf.SmoothStep(0, 1, f);
            float heat = Mathf.Clamp01(4 * f) * (1 - Mathf.SmoothStep(0, 1, age / .66f));
            float smoke = Mathf.Clamp01((age + .13f) * 3) * Mathf.Clamp01(1.2f - age);
            Glow(a + d * 20, 52, Fade(FireGold, heat));
            // Draw the broad billowing front first. Narrower jets overlap towards the palms.
            for (int layer = 3; layer >= 1; layer--)
            {
                for (int i = -layer; i <= layer; i++)
                {
                    int k = 990 + layer * 31 + i;
                    float slope = .46f * i / layer;
                    float curl = Mathf.Sin(24 * t + k);
                    Vector2 ray = d + n * (slope + .04f * curl);
                    float reach = (layer * 51 + 7 * Seed(k)) * front;
                    float width = (15 + 8 * Seed(k + 8) + 3 * curl) * (.28f + .72f * front);
                    Vector2 p = a + ray * reach;
                    float angle = 90 + Mathf.Atan2(ray.y, ray.x) * Mathf.Rad2Deg + curl * 9;
                    if (smoke > 0)
                    {
                        Vector2 drift = Vector2.up * (age * (20 + 19 * Seed(k + 4)));
                        Puff(p + drift, width * (1.4f + age), Fade(FireAsh, .68f * smoke));
                    }
                    if (heat <= 0) continue;
                    Vector2 root = p - ray * (width * .74f);
                    Glow(root, width * 3.2f, Fade(FireRed, heat));
                    Puff(root, width * 1.55f, Fade(FireRed, heat));
                    Puff(root - ray * 5, width * 1.24f, Fade(FireOrange, heat));
                    Flame(p, new Vector2(1.35f, 3.6f) * width, angle, Fade(FireOrange, heat));
                    Flame(root, new Vector2(.93f, 3.1f) * width, angle + 8, Fade(FireGold, heat));
                    Flame(root - ray * 9, new Vector2(.48f, 1.85f) * width, angle, Fade(FireCore, heat));
                }
            }
            for (int i = 0; i < 31; i++)
            {
                float v = (t - Seed(i + 230) * .39f) / (.52f + .78f * Seed(i + 340));
                if (v <= 0 || v >= 1) continue;
                Vector2 ray = d + n * (Seed(440 + i) - .5f);
                Vector2 p = a + ray * (16 + (158 + 24 * Seed(i + 550)) * (1 - (1 - v) * (1 - v)))
                          + Vector2.down * (v * v * 35);
                Glow(p, 9, Fade(FireOrange, 1 - v));
                Line(p, p - ray * (10 - v * 9), 1.9f, Fade(FireGold, 1 - v));
            }
        }

        static void StormWave(Vector2 a, Vector2 d, Vector2 n, float f, float age)
        {
            if (age >= 1.14f) return;
            float front = 168 * f;
            float force = Mathf.Clamp01(f * 4) * Mathf.Clamp01(1 - age / .47f);
            float spread = Mathf.Lerp(22, 84, Mathf.Clamp01(f * 2.8f));
            if (force > 0)
            {
                Vector2 origin = a + 22 * d;
                Glow(origin, 56, Fade(WaveBlue, force));
                Ring(origin, 12 + f * 26, 3, Fade(WaveLight, force));
                // Three compression fronts, each curling back along both sides of the cube.
                for (int i = 0; i < 3; i++)
                {
                    float x = front - i * 42 + Mathf.Max(age, 0) * 93;
                    if (x <= 0) continue;
                    float amplitude = force * (1 - i * .18f);
                    Vector2 prev = Vector2.zero;
                    for (int j = -7; j <= 7; j++)
                    {
                        float u = j / 7f;
                        Vector2 q = a + d * (x + 17 - 30 * u * u) + n * u * spread;
                        if (j > -7)
                        {
                            Line(prev, q, 17, Fade(WaveBlue, .24f * amplitude));
                            Line(prev, q, 5, Fade(WaveLight, .73f * amplitude));
                            Line(prev, q, 1.75f, Fade(Color.white, amplitude));
                        }
                        if (j % 3 == 0) Glow(q, 25, Fade(WaveLight, .6f * amplitude));
                        prev = q;
                    }
                }
            }
            for (int i = 0; i < 26; i++)
            {
                float x = 41 + 116 * Seed(i + 731);
                float v = (age + (168 - x) / 400) / (.75f + .32f * Seed(112 + i));
                if (v <= 0 || v >= 1) continue;
                float y = (Seed(624 + i) - .5f) * 148;
                Vector2 p = a + d * x + n * y;
                float distance = 22 + 68 * Seed(890 + i);
                Vector2 q = p + d * (distance * v * (2 - v)) + n * y * v * .21f;
                float alpha = 1 - v;
                Puff(q, 10 + v * 23, Fade(WaveDust, .72f * alpha));
                q += Vector2.down * (Mathf.Sin(v * Mathf.PI) * 23);
                Vector2 shard = Dir(i + v * 7) * (2 + 4 * Seed(i + 21));
                Line(q - d * (19 * alpha), q, 1.2f, Fade(WaveLight, alpha));
                Line(q - shard, q + shard, 4, Fade(FireAsh, alpha));
                Line(q - shard, q, 2, Fade(WaveDust, alpha));
            }
        }
    }
}
