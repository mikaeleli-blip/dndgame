using UnityEngine;

namespace Adventure.CombatLab
{
    internal static partial class ArenaFx
    {
        // All paths are evaluated from elapsed time. No transform changes or frame-based emission.
        static void Weapon(string key, Vector2 a, Vector2 b, float time, float travel, bool miss, bool critical)
        {
            if (time < 0f || travel <= 0f) return;
            float t = time - travel;
            Vector2 dir = (b - a).normalized;
            if (dir.sqrMagnitude < .5f) dir = Vector2.right;
            Vector2 side = new Vector2(-dir.y, dir.x);
            Color tint;
            switch (key)
            {
                case "bow":
                    tint = new Color(1f, .8f, .48f);
                    SteelArrow(a, b, dir, side, t, travel, miss, tint);
                    break;
                case "staff":
                    tint = new Color(1f, .77f, .45f);
                    SteelThrust(a, b, dir, side, t, travel, tint);
                    break;
                case "blade":
                case "knife":
                case "axe":
                    bool axe = key == "axe", knife = key == "knife";
                    tint = axe ? new Color(1f, .50f, .20f)
                        : knife ? new Color(.36f, 1f, .82f) : new Color(.46f, .81f, 1f);
                    if (knife || (axe && side.y < 0f)) side = -side;
                    SteelCut(b, dir, side, t, travel, axe, knife, tint);
                    break;
                default: return;
            }
            if (!miss && t >= 0f && t < .75f)
                SteelImpact(b, dir, side, t, tint, key == "staff", key == "axe", critical);
        }

        static void SteelArrow(Vector2 a, Vector2 b, Vector2 dir, Vector2 side, float t, float travel, bool miss, Color tint)
        {
            if (t >= .24f) return;
            float u = Mathf.Clamp01(1f + t / travel);
            Vector2 delta = b - a;
            float height = Mathf.Clamp(delta.magnitude * .07f, 4f, 25f);
            Vector2 tip = a + delta * u + Vector2.down * (4f * height * u * (1f - u));
            // The arrow stays tangent to its flight path, then either lodges or sails past.
            Vector2 tangent = delta + Vector2.down * (4f * height * (1f - 2f * u));
            if (tangent.sqrMagnitude > .1f) dir = tangent.normalized;
            side = new Vector2(-dir.y, dir.x);
            if (miss && t > 0f) tip += dir * (t * 260f);
            float alpha = Mathf.Clamp01(u * 6f) * Mathf.Clamp01((.24f - t) / .16f);
            Vector2 tail = tip - dir * 32f;
            Line(tail - dir * 17f, tail, 2f, Fade(tint, alpha * .38f));
            Line(tail, tip, 4.5f, Fade(new Color(.13f, .08f, .04f), alpha));
            Line(tail, tip, 2f, Fade(tint, alpha));
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector2 fin = side * (sign * 4f);
                Line(tail + fin, tail + dir * 8f, 3f, Fade(Color.white, alpha));
                Line(tip - dir * 9f + fin, tip, 2.5f, Fade(Color.white, alpha));
            }
            Glow(tip, 10f, Fade(tint, alpha * .75f));
        }

        static void SteelThrust(Vector2 a, Vector2 b, Vector2 d, Vector2 n, float t, float travel, Color tint)
        {
            if (t >= .15f) return;
            float u = Mathf.Clamp01(1f + t / travel);
            float recoil = Mathf.Max(0f, t / .15f);
            Vector2 head = Vector2.Lerp(a, b, u * u) - d * (recoil * 20f);
            float alpha = u * (1f - recoil);
            Vector2 rear = head - d * 33f;
            for (int sign = -1; sign <= 1; sign += 2)
                Line(rear + n * (sign * 8f), head + n * (sign * 6f), 2f, Fade(tint, alpha * .65f));
            Line(rear, head, 8f, Fade(new Color(.46f, .24f, .09f), alpha));
            Line(rear - n * 2f, head - n * 2f, 2f, Fade(tint, alpha));
            Line(head - d * 5f, head - d, 9f, Fade(new Color(.93f, .9f, .8f), alpha));
        }

        // Local u = 0 is contact. The axe plunges through the target while lighter blades hook back.
        static Vector2 SteelPath(Vector2 b, Vector2 d, Vector2 n, float u, bool axe, bool knife)
        {
            if (axe) return b + d * (38f * u - 14f * u * u) + n * (39f * u);
            return b + d * (9f * u - 43f * u * u) + n * (u * (knife ? 30f : 42f));
        }

        static void SteelCut(Vector2 b, Vector2 d, Vector2 n, float t, float travel, bool axe, bool knife, Color tint)
        {
            float finish = knife ? .13f : .20f;
            float duration = knife ? .17f : axe ? .29f : .24f;
            if (t >= finish + duration) return;
            float u = Mathf.Clamp01(1f + t / travel);
            float head = t < 0f ? u * u - 1f : Mathf.Min(1f, t / finish);
            float tail = Mathf.Max(-1f, head - 1.45f * Mathf.Clamp01((duration + finish - t) / duration));
            if (head - tail < .001f) return;
            float alpha = Mathf.Clamp01(u * 3f) * Mathf.Clamp01((finish + duration - t) / duration);
            float width = axe ? 12f : knife ? 5f : 8f;
            Vector2 p = SteelPath(b, d, n, tail, axe, knife);
            // Tapered ribbon with an inner echo, colored penumbra and white cutting edge.
            const int steps = 18;
            for (int i = 1; i <= steps; i++)
            {
                float f = i / (float)steps;
                Vector2 q = SteelPath(b, d, n, Mathf.Lerp(tail, head, f), axe, knife);
                float w = width * Mathf.Sin(f * 2.92f);
                Color band = Fade(tint, alpha * f);
                Vector2 step = q - p;
                Vector2 inward = new Vector2(-step.y, step.x).normalized;
                if (Vector2.Dot(inward, d) > 0f) inward = -inward;
                Line(p, q, w * 2.2f, Fade(band, .25f));
                Line(p, q, w, band);
                Line(p, q, w * .42f, Fade(Color.white, alpha * Mathf.Sqrt(f)));
                Vector2 offset = inward * (knife ? 7f : 11f);
                Line(p + offset, q + offset, w * .2f, Fade(band, .78f));
                p = q;
            }
            Glow(p, 16f, Fade(tint, alpha));
            Dot(p, 2.5f, Fade(Color.white, alpha));
        }

        static void SteelImpact(Vector2 b, Vector2 d, Vector2 n, float t, Color tint, bool staff, bool axe, bool critical)
        {
            float scale = (axe ? 1.24f : 1f) * (critical ? 1.24f : 1f);
            float flash = Mathf.Clamp01(1f - t / .21f);
            float u = Mathf.Clamp01(t / .36f);
            float ease = u * (2f - u);
            if (staff || axe)
            {
                for (int i = 0; i < 10; i++)
                {
                    Vector2 ray = Dir(i * .62832f + Seed(31 + i) * .28f);
                    Vector2 pos = b + ray * ((16f + 16f * Seed(73 + i)) * scale * ease)
                        + Vector2.down * (t * 18f);
                    Puff(pos, 5f + 13f * ease, Fade(new Color(.89f,.76f,.57f), .85f * (1f - t / .75f)));
                }
                if (u < 1f) Ring(b, 4f + ease * 34f * scale, 4f - u * 3f, Fade(tint, 1f - u));
                if (staff && t > .09f && u < 1f)
                    Ring(b, 4f + (u - .25f) * 33f, 2f, Fade(Color.white, 1f - u));
            }
            if (critical && u < 1f)
            {
                Ring(b, 5f + 47f * ease, 2f, Fade(Color.yellow, 1f - u));
                for (int i = 0; i < 4; i++)
                {
                    Vector2 ray = Dir(.7854f + i * Mathf.PI * .5f);
                    Line(b, b + ray * (23f + 30f * ease), 5f - 4f * u, Fade(Color.white, 1f - u));
                }
            }
            if (!staff || critical)
            {
                int count = critical ? 16 : axe ? 12 : 8;
                for (int i = 0; i < count; i++)
                {
                    float life = t / (.23f + .30f * Seed(17 + i));
                    if (life >= 1f) continue;
                    Vector2 ray = (Dir((i + Seed(76 + i)) * (6.2832f / count)) + d * .38f).normalized;
                    Vector2 pos = b + ray * (life * (2f - life) * (24f + 26f * Seed(9 + i)) * scale)
                        + Vector2.up * (life * life * 13f);
                    Line(pos - ray * (13f * (1f - life)), pos, 2f, Fade(tint, 1f - life));
                    Dot(pos, 1.5f, Fade(Color.white, 1f - life));
                }
            }
            if (flash > 0f)
            {
                Glow(b, 37f * scale, Fade(tint, flash));
                Line(b - n * (19f * scale), b + n * (19f * scale), 4f * flash, Fade(Color.white, flash));
                Dot(b, 8f * scale * flash, Fade(Color.white, flash));
            }
        }
    }
}
