using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // Left parchment: skills above; features, languages and proficiencies below.
    public sealed partial class CharacterSheetView
    {
        const float LeftX = 58;
        float leftScroll;

        void LeftWing(VisualElement root)
        {
            root.Add(Heading("Skills", LeftX, 78, 422));
            string main = sheet.Abilities.Find(a => a.Id == look.MainAbility(sheet))?.FullName;
            var trained = sheet.Skills.Where(s => s.Proficient || s.Expertise).OrderByDescending(s => s.Modifier)
                .ThenBy(s => s.AbilityName == main ? 0 : 1).ThenBy(s => s.Name, System.StringComparer.Ordinal).ToList();
            var others = sheet.Skills.Where(s => !trained.Contains(s)).ToList();
            if (trained.Count > 0) root.Add(Text("Proficient", "cap", LeftX, 130, 200, 20));
            root.Add(Text(trained.Count > 0 ? "Not proficient" : "No proficiencies yet", "cap", 318, 130, 180, 20));

            // The rows share the height of the column: 71 units for five as in the design, tighter for a rogue's eight.
            float row = Mathf.Clamp(355f / Mathf.Max(1, trained.Count), 36, 80);
            for (int i = 0; i < trained.Count; i++) root.Add(TrainedSkill(trained[i], 150 + i * row, row));
            float line = Mathf.Min(27, 364f / Mathf.Max(1, others.Count)), size = Mathf.Min(18.5f, line * 0.75f);
            for (int i = 0; i < others.Count; i++)
            {
                var s = others[i];
                var box = Box("skill", 314, 152 + i * line, 172, line);
                foreach (var (text, name) in new[] { (Ui.Signed(s.Modifier), "skill__value"), (s.Name, "skill__name") })
                {
                    var label = Ignored(Ui.Text(text, name));
                    label.style.fontSize = size;
                    box.Add(label);
                }
                root.Add(SkillTip(box, s));
            }
            LowerLeft(root);
        }

        VisualElement TrainedSkill(SkillLine s, float y, float row)
        {
            float number = Mathf.Min(sheet.Skills.Any(x => x.Modifier > 9) ? 48 : 62, row * 0.87f), name = Mathf.Min(28, row * 0.55f);
            var box = Box("skill", LeftX - 4, y, 254, row);
            box.Add(Fitted(Ui.Signed(s.Modifier), "red", LegendText.Black, number, 24, 4, 0, 84, row));
            float down = row > 40 ? 2 : 1;
            box.Add(Fitted(s.Name, "ink", LegendText.Heading, name, 17, 90, s.Expertise ? down - 8 : down, 164, row));
            if (s.Expertise)
            {
                // Under the name, with the class's gem: twice the proficiency bonus.
                float below = row / 2 + name * 0.5f - 8;
                box.Add(Place(Gem("gem-small"), 90, below + 2, 13, 16));
                box.Add(Text("Expertise", "cap", 107, below, 120, 20));
            }
            return SkillTip(box, s);
        }

        VisualElement Gem(string ussClass)
        {
            var gem = Ignored(Ui.Box(ussClass));
            var (name, fallback) = look.ClassArt("pip");
            art.Set(gem, name, fallback);
            return gem;
        }

        VisualElement SkillTip(VisualElement box, SkillLine s)
        {
            int ability = sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Modifier ?? 0;
            string bonus = s.Expertise ? ", expertise " + Ui.Signed(2 * sheet.ProficiencyBonus)
                : s.Proficient ? ", proficient " + Ui.Signed(sheet.ProficiencyBonus) : ", not proficient";
            return Act(box, s.Name + " " + Ui.Signed(s.Modifier), s.AbilityName + " " + Ui.Signed(ability) + bonus
                + (s.Disadvantage == null ? "" : ", disadvantage from " + s.Disadvantage), () => rules.Describe(s.Id), RollHint, adv => session.Skill(s, adv), s.Id);
        }

        // ---------- Features and proficiencies ----------
        void LowerLeft(VisualElement root)
        {
            const float Top = 582, Room = 218, Width = 518;
            root.Add(Heading("Features", LeftX, 526, 420));
            var lists = new List<List<(string text, bool bold)>>();
            foreach (var (name, words) in new[] { ("Languages", sheet.Languages), ("Armor", sheet.ArmorProficiencies),
                ("Weapons", sheet.WeaponProficiencies), ("Tools", sheet.ToolProficiencies) })
                if (words.Count > 0) lists.Add(Words(words.Select(w => name == "Weapons" || name == "Armor" ? Natural(w).ToLowerInvariant() : Natural(w)), name));

            // From the design's sizes to the tightest, then all lists in one paragraph; what is still too long scrolls.
            int rows = (sheet.Features.Count + 1) / 2;
            float row = 0, line = 0, size = 0, height = 0;
            foreach (var (r, l, s, together) in new[] { (29f, 23f, 17.5f, false), (27f, 21f, 16.5f, false), (25f, 20f, 16f, false), (24f, 19f, 15f, false), (24f, 19f, 15f, true) })
            {
                (row, line, size) = (r, l, s);
                if (together) lists = new List<List<(string, bool)>> { lists.SelectMany(x => x).ToList() };
                height = rows * r + 16 + lists.Sum(x => WordLines(x, Width, s)) * l;
                if (height <= Room) break;
            }
            bool scrolls = height > Room;
            var area = Ui.Scroll("wing-scroll");
            // When it scrolls, the bar must stay clear of the Constitution medallion.
            float width = scrolls ? 444 : Width + 14;
            Place(area, LeftX - 10, Top, width, Room);
            SlideUi.KeepScroll(area, leftScroll, v => leftScroll = v);
            root.Add(area);

            var grid = Ignored(Ui.Box("wing-content"));
            grid.style.height = rows * row + 16;
            for (int i = 0; i < sheet.Features.Count; i++)
            {
                var f = sheet.Features[i];
                var box = Box("small", 6 + i / rows * 212, i % rows * row, 210, row);
                box.Add(art.Icon(LegendArt.Has("Icons/" + f.RefId) ? f.RefId : rules.FirstVersion(f.RefId), Kind(f.RefId, "feature"), "small__icon", true));
                var label = Ignored(Ui.Text(ShortName(f.Name), "small__name"));
                bool limited = session.UsesText(f.RefId) != null;
                Fit(label, LegendText.Body, limited ? 134 : 176, Mathf.Min(18.5f, size + 1), 15);
                box.Add(label);
                if (limited)
                {
                    var left = Ignored(Ui.Text("", "small__uses"));
                    box.Add(left);
                    void Update()
                    {
                        left.text = session.UsesText(f.RefId);
                        left.EnableInClassList("small__uses--none", session.UsesLeft(f.RefId) == 0);
                    }
                    refresh.Add(Update);
                    Update();
                }
                grid.Add(session.CanUse(f.RefId) ? Act(box, f.Name, f.Source, () => f.Description, "Click to use", _ => session.Use(f), f.RefId) : Tip(box, f.Name, f.Source, () => f.Description, f.RefId));
            }
            if (sheet.Features.Count == 0) root.Add(Text("None yet", "small__name", LeftX, 574, 200, 24));
            area.Add(grid);
            foreach (var words in lists) area.Add(Paragraph(words, scrolls ? 420 : Width, size, line));
        }

        /// <summary>"Dragon Ancestor: Blue - Lightning Damage" and "Favored Enemy (1 type)" without their tails; the tip has all.</summary>
        static string ShortName(string name)
        {
            foreach (var head in new[] { "Eldritch Invocation: ", "Channel Divinity: ", "Metamagic: " })
                if (name.StartsWith(head, System.StringComparison.Ordinal)) name = name.Substring(head.Length);
            foreach (var tail in new[] { " - ", " (1 " })
            {
                int at = name.IndexOf(tail, System.StringComparison.Ordinal);
                if (at > 0) name = name.Substring(0, at);
            }
            return name;
        }

        static string Kind(string id, string otherwise)
        {
            int dot = id?.IndexOf('.') ?? -1;
            return dot > 0 ? id.Substring(0, dot) : otherwise;
        }

        /// <summary>"Languages", "Common,", "Elvish": pieces that wrap like a sentence but stay whole; the name is bold.</summary>
        static List<(string text, bool bold)> Words(IEnumerable<string> words, string name = null)
        {
            var list = words.Select(w => (w + ",", false)).ToList();
            if (list.Count > 0) list[list.Count - 1] = (list[list.Count - 1].Item1.TrimEnd(','), false);
            if (name != null) list.Insert(0, (name, true));
            return list;
        }

        static VisualElement Paragraph(List<(string text, bool bold)> words, float width, float size, float line)
        {
            var row = Ignored(Ui.Box("words"));
            row.style.width = width + 4;
            row.style.marginLeft = 10;
            foreach (var (text, bold) in words) row.Add(Word(text, bold ? "words__name" : "words__word", size, line));
            return row;
        }

        static Label Word(string text, string ussClass, float size, float line)
        {
            var label = Ignored(Ui.Text(text, ussClass));
            label.style.fontSize = size;
            label.style.height = line;
            return label;
        }

        /// <summary>Lines that the pieces take. A little wide, so that Unity never needs one more.</summary>
        static int WordLines(List<(string text, bool bold)> words, float width, float size)
        {
            int lines = 1;
            float x = 0;
            foreach (var (text, bold) in words)
            {
                float w = LegendText.Width(bold ? LegendText.Bold : LegendText.Body, text, size) + 5;
                if (x > 0 && x + w > width) { lines++; x = 0; }
                x += w;
            }
            return lines;
        }
    }
}
