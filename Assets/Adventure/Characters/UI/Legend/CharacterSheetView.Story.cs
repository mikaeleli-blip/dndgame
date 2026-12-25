using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // The other side of the page: who the character is, in the player's own words.
    public sealed partial class CharacterSheetView
    {
        List<(string title, string text)> StoryParts()
        {
            var facts = new[] { ("Deity", draft.Deity), ("Age", draft.Age), ("Height", draft.Height), ("Weight", draft.Weight), ("Eyes", draft.Eyes), ("Skin", draft.Skin), ("Hair", draft.Hair) }
                .Where(f => !string.IsNullOrWhiteSpace(f.Item2)).Select(f => f.Item1 + ": " + f.Item2.Trim());
            string looks = Join("\n", draft.Appearance?.Trim(), string.Join("\n", facts));
            return new[] { ("Personality", sheet.Personality), ("Ideals", sheet.Ideals), ("Bonds", sheet.Bonds), ("Flaws", sheet.Flaws), ("Appearance", looks), ("Backstory", draft.Backstory) }
                .Where(p => !string.IsNullOrWhiteSpace(p.Item2)).Select(p => (p.Item1, p.Item2.Trim())).ToList();
        }

        void Story(VisualElement root)
        {
            const float Width = 412, Size = 19;
            var parts = StoryParts();
            float High((string title, string text) p) => 66 + LegendText.Lines(LegendText.Body, p.text, Width, Size) * Size * 1.2f;
            // In reading order; the page turns where the two sides are most alike in length.
            float all = parts.Sum(High), left = 0, best = float.MaxValue;
            int split = 0;
            for (int i = 0; i < parts.Count; i++)
            {
                left += High(parts[i]);
                if (Mathf.Max(left, all - left) >= best) continue;
                best = Mathf.Max(left, all - left);
                split = i + 1;
            }
            Page(root, parts.Take(split), LeftX);
            Page(root, parts.Skip(split), RightX);
        }

        static void Page(VisualElement root, IEnumerable<(string title, string text)> parts, float x)
        {
            var area = Ui.Scroll("wing-scroll");
            Place(area, x - 10, 78, 444, 710);
            foreach (var (title, text) in parts)
            {
                var heading = Heading(title, 0, 0, 412);
                heading.style.position = Position.Relative;
                heading.style.marginLeft = 10;
                area.Add(heading);
                area.Add(Ignored(Ui.Text(text, "story__text")));
            }
            root.Add(area);
        }
    }
}
