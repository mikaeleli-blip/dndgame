using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The character as it will be: the ring of the character sheet, a little smaller, and on the parchment everything that
    /// was chosen with a way back to it. What is missing stands on top as buttons. Finish is the frame's own large button.
    /// </summary>
    internal sealed class ReviewSlide : StageSlide
    {
        const float RingX = 610, RingY = 352, Scale = 0.8f, X = 1262, Width = 608;
        const int FewIssues = 4;
        const string None = "\u2013";

        public override string Title => "Review";
        public override (float left, float right) TipSides(BuilderContext context) => (-10000, 1220);

        readonly StageUi.KeptScroll page = new StageUi.KeptScroll("st-scroll");
        bool allIssues;
        CharacterSheet sheet;

        protected override void FillGlass(VisualElement glass)
        {
            sheet = Rules.Compute(Draft, true) ?? new CharacterSheet();
            var issues = Rules.Validate(Draft) ?? Array.Empty<BuilderIssue>();
            Ring(glass);
            Lower(glass);
            StageUi.Text(glass, issues.Count == 0 ? "Ready to play" : "Almost there", "st-title", X, 64, 470, 88);
            var area = page.Fill(glass, X - 6, 144, Width + 28, 750);
            var box = Kit.Box(area, "st-grow");
            box.style.width = Width + 12;
            Missing(box, issues);
            Chosen(box, issues);
        }

        // ---------- The ring ----------
        void Ring(VisualElement glass)
        {
            var art = Kit.Art;
            VisualElement At(float x, float y, float width, float height, (string name, string fallback) picture) =>
                art.Picture(RingX + x * Scale, RingY + y * Scale, width * Scale, height * Scale, picture);
            // Before there is a class or race the ring stands empty rather than with the wizard's scene.
            if (Draft.ClassId != null)
            {
                var scene = At(-380, -380, 760, 760, Kit.Look.ClassArt("scene"));
                scene.AddToClassList("scene");
                glass.Add(scene);
            }
            else glass.Add(At(-380, -380, 760, 760, ("ring_dim", null)));
            if (Draft.RaceId != null) glass.Add(At(-550, -440, 1100, 960, Kit.Look.RaceArt("wreath")));
            glass.Add(At(-550, -440, 1100, 960, ("ring", null)));
            if (Draft.ClassId != null) glass.Add(At(-300, 256, 600, 200, Kit.Look.ClassArt("object")));

            // As on the sheet: the main ability is larger, and the one beside it moves a little.
            float[] angles = { 214, 180, 146, -34, 0, 34 };
            string main = Kit.Look.MainAbility(sheet);
            int mainAt = Draft.ClassId == null ? -1 : sheet.Abilities.FindIndex(a => a.Id == main);
            for (int i = 0; i < sheet.Abilities.Count && i < angles.Length; i++)
            {
                bool big = i == mainAt;
                float angle = angles[i], radius = 392 * Scale;
                if (mainAt >= 0 && mainAt % 3 == 0 && i == mainAt) angle += i < 3 ? -1 : 1;
                if (mainAt >= 0 && mainAt % 3 == 0 && i == mainAt + 1) angle += i < 3 ? -2 : 2;
                if (big && i % 3 == 1) radius = 374 * Scale;
                glass.Add(Medal(sheet.Abilities[i], big, Mathf.Round(RingX + radius * Mathf.Cos(angle * Mathf.Deg2Rad)), Mathf.Round(RingY + radius * Mathf.Sin(angle * Mathf.Deg2Rad))));
            }
        }

        VisualElement Medal(AbilityLine a, bool big, float x, float y)
        {
            float size = Mathf.Round((big ? 256 : 184) * 0.88f), c = size / 2;
            var medal = LegendFrame.Place(Ui.Box("medal"), x - c, y - c, size, size);
            medal.EnableInClassList("medal--main", big);
            var glow = Kit.Art.Picture(-size * 0.1f, -size * 0.1f, size * 1.2f, size * 1.2f, "glow");
            glow.AddToClassList("medal__glow");
            medal.Add(glow);
            medal.Add(Kit.Art.Picture(0, 0, size, size, Kit.Look.ClassArt(big ? "prime" : "round")));
            string name = a.FullName ?? a.Name;
            StageUi.Text(medal, name, "st-medal__name", c - 80, c - (big ? 63 : 48), 160, 28, big ? 20 : 17.5f);
            StageUi.Text(medal, a.Score.HasValue ? SlideUi.Signed(a.Modifier) : None, "medal__modifier", c - 80, c - (big ? 54 : 39), 160, big ? 104 : 80, big ? 68 : 52);
            StageUi.Text(medal, a.Score?.ToString() ?? "not set", "medal__score", c - 60, c + (big ? 24 : 18), 120, 24, big ? 18 : 16);
            string score = !a.Score.HasValue ? "No score yet"
                : "Score " + a.Score + (a.RacialBonus != 0 ? " (" + a.Base + " and " + SlideUi.Signed(a.RacialBonus) + " from race)" : "") + ", modifier " + SlideUi.Signed(a.Modifier);
            return Kit.Tip(medal, name, score + "\nSaving throw " + SlideUi.Signed(a.Save) + (a.SaveProficient ? ", proficient" : ""), () => Rules.Describe(a.Id));
        }

        void Lower(VisualElement glass)
        {
            // Hit points: the sheet's rose, made smaller as a whole.
            int hp = sheet.HitPoints;
            var gem = LegendFrame.Place(Ui.Box("gem"), 40, 598, 252, 252);
            gem.style.transformOrigin = new TransformOrigin(0, 0);
            gem.style.scale = new Scale(new Vector2(236 / 252f, 236 / 252f));
            if (hp == 7) gem.Add(Kit.Art.Picture(0, 0, 252, 252, "rose"));
            else
            {
                gem.Add(Kit.Art.Picture(0, 0, 252, 252, "rose_ring"));
                var arc = LegendFrame.Place(new RadialArc { pickingMode = PickingMode.Ignore }, 30, 30, 192, 192);
                arc.AddToClassList("hp-arc");
                arc.SetValue(hp > 0 ? 1 : 0);
                gem.Add(arc);
                gem.Add(Kit.Art.Picture(0, 0, 252, 252, "rose_ring_glass"));
            }
            StageUi.Fitted(gem, hp > 0 ? hp.ToString() : None, "gem__number", LegendText.Black, 72, 38, 108, 176, 112, 60);
            glass.Add(Kit.Tip(gem, "Hit points", hp > 0 ? hp + " at level " + sheet.Level + ", hit die d" + sheet.HitDie : "Choose a class first"));
            StageUi.Text(glass, "Hit points", "st-under", 58, 822, 200, 38);

            var shield = LegendFrame.Place(Ui.Box("gem"), 966, 604, 212, 227);
            shield.Add(Kit.Art.Picture(0, 0, 212, 227, "shield"));
            StageUi.Fitted(shield, sheet.ArmorClass > 0 ? sheet.ArmorClass.ToString() : None, "gem__number", LegendText.Black, 42, 20, 128, 156, 104, 60);
            glass.Add(Kit.Tip(shield, "Armor Class " + sheet.ArmorClass, sheet.ArmorClassNote, () => sheet.Warnings));
            StageUi.Text(glass, "Armor Class", "st-under", 972, 822, 200, 38);

            bool named = !string.IsNullOrWhiteSpace(Draft.Name);
            StageUi.Fitted(glass, named ? Draft.Name.Trim() : "No name yet", named ? "name" : "name st-name--none", LegendText.Black, 282, 676, 676, 178, 118, 36);
            Lineage(glass);

            var row = StageUi.Box(glass, "st-sill", 60, 908, 1100, 32);
            void Fact(string value, string name)
            {
                Kit.Text(row, value, "st-sill__value");
                Kit.Text(row, name, "st-sill__name");
            }
            Fact(SlideUi.Signed(sheet.Initiative), "Initiative");
            Fact(sheet.Speed > 0 ? sheet.Speed + " ft" : None, "Speed");
            Fact(SlideUi.Signed(sheet.ProficiencyBonus), "Proficiency");
            Fact(sheet.PassivePerception > 0 ? sheet.PassivePerception.ToString() : None, "Passive Perception");
            if (sheet.Spellcasting == null) return;
            Fact(sheet.Spellcasting.SaveDc.ToString(), "Spell save DC");
            Fact(SlideUi.Signed(sheet.Spellcasting.AttackBonus), "Spell attack");
        }

        void Lineage(VisualElement glass)
        {
            string type = string.IsNullOrEmpty(sheet.Subclass) ? sheet.Class : sheet.Class + " (" + sheet.Subclass + ")";
            string who = StageUi.Join(" ", new[] { sheet.Race, type });
            var parts = new[] { who.Length == 0 ? null : who + ", level " + sheet.Level, sheet.Background, sheet.Alignment }.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            if (parts.Count == 0) return;
            float size = LegendText.Fit(LegendText.Line, string.Concat(parts), 690 - 41 * (parts.Count - 1), 24, 15);
            var row = StageUi.Box(glass, "lineage", 262, 822, 716, 38);
            for (int i = 0; i < parts.Count; i++)
            {
                if (i > 0) Kit.Box(row, "lineage__gem").AddToClassList("st-lineage-gem");
                Kit.Text(row, parts[i], "lineage__text", "st-line-text").style.fontSize = size;
            }
        }

        // ---------- What is missing ----------
        void Missing(VisualElement box, IReadOnlyList<BuilderIssue> issues)
        {
            if (issues.Count == 0)
            {
                var row = Kit.Box(box, "st-ready-line");
                var tick = Kit.Box(row, "st-ready-line__tick");
                Kit.Art.Set(tick, "tick");
                Kit.Text(row, "Everything is chosen. You can still edit it later from your characters.", "st-ink");
            }
            int shown = allIssues || issues.Count <= FewIssues ? issues.Count : FewIssues;
            for (int i = 0; i < shown; i++)
            {
                var issue = issues[i];
                string step = SlideUi.StepName(issue.Step);
                var b = Kit.Press(box, "s:issue:" + i, () => GoTo(issue.Step), "st-issue");
                Kit.Art.Set(b, "plaque_warn");
                float room = LegendText.Width(LegendText.Bold, step, 16) + 22;
                StageUi.Fitted(b, issue.Message, "st-issue__text", LegendText.Bold, 26, 0, Width + 8 - 62 - room, 41, 18, 15);
                StageUi.Text(b, step + " \u203a", "st-issue__step", Width + 8 - 26 - room, 0, room, 41);
                Kit.Tip(b, issue.Message, "Click to go to " + step, null, true);
            }
            if (issues.Count > FewIssues)
            {
                var more = LegendKit.Plaque(Kit.Art, allIssues ? "Show fewer" : issues.Count - FewIssues + " more", "plaque", () => { allIssues = !allIssues; Refresh(); });
                more.name = "s:more";
                more.AddToClassList("st-more");
                more.style.width = LegendKit.PlaqueWidth(more.text);
                more.style.height = 42;
                box.Add(more);
            }
            foreach (string warning in sheet.Warnings)
            {
                var row = Kit.Box(box, "st-ready-line");
                var mark = Kit.Box(row, "st-ready-line__tick", "st-ready-line__icon");
                Kit.Art.Set(mark, "notice");
                Kit.Text(row, warning, "st-warn");
            }
        }

        // ---------- What was chosen ----------
        /// <summary>A line of text from pieces: plain, picked (bold) or missing (red). It wraps between the words.</summary>
        sealed class Line
        {
            readonly LegendKit kit;
            readonly VisualElement row;
            public Line(LegendKit kit, VisualElement parent) { this.kit = kit; row = kit.Box(parent, "st-words"); }

            public Line Add(string text, string ussClass = null)
            {
                if (string.IsNullOrWhiteSpace(text)) return this;
                foreach (var word in text.Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var label = kit.Text(row, word, "st-word");
                    if (ussClass != null) label.AddToClassList(ussClass);
                }
                return this;
            }
            public Line Pick(string text) => Add(text, "st-word--pick");
            public Line Open(string text) => Add(text, "st-word--open");
        }

        void Chosen(VisualElement box, IReadOnlyList<BuilderIssue> issues)
        {
            bool first = true;
            foreach (var step in Rules.Steps(Draft))
            {
                if (step == BuilderStep.Review) continue;
                var target = step;
                var group = Kit.Box(box, "st-group");
                group.EnableInClassList("st-group--first", first);
                first = false;
                bool open = issues.Any(i => i.Step == step);
                var gem = Kit.Box(group, "st-group__gem");
                Kit.Art.Set(gem, open ? "step_now" : "step_done");
                var body = Kit.Box(group, "st-group__body");
                var head = Kit.Box(body, "st-group__head");
                Kit.Text(head, SlideUi.StepName(step), "st-group__name");
                var edit = LegendKit.Plaque(Kit.Art, "Edit", "plaque plaque--text st-edit", () => GoTo(target));
                edit.name = "s:edit:" + step;
                Kit.Box(edit, "st-edit__line");
                head.Add(edit);
                Words(body, step);
            }
        }

        void Words(VisualElement body, BuilderStep step)
        {
            var d = Draft;
            var line = new Line(Kit, body);
            switch (step)
            {
                case BuilderStep.Race:
                    if (d.RaceId != null && !string.IsNullOrEmpty(sheet.Race)) line.Add(sheet.Race + ".");
                    else Entry(line, d.RaceId, "No race yet");
                    if (d.RaceId != null && d.SubraceId == null && Rules.SubracesOf(d.RaceId).Count > 0) line.Open("No subrace yet.");
                    break;
                case BuilderStep.Class:
                    Entry(line, d.ClassId, "No class yet");
                    if (d.SubclassId == null && d.ClassId != null && Rules.SubclassesAtLevel1(d.ClassId).Count > 0) line.Open("No subclass yet.");
                    if (d.SubclassId != null) line.Add("Subclass").Pick(SlideUi.Name(Data, d.SubclassId) + ".");
                    break;
                case BuilderStep.Background: Entry(line, d.BackgroundId, "No background yet"); break;
                case BuilderStep.Abilities:
                    line.Add(MethodName(d.AbilityMethod) + ".");
                    var set = sheet.Abilities.Where(a => a.Base.HasValue).Select(a => (a.FullName ?? a.Name).Substring(0, 3) + " " + a.Base.Value).ToList();
                    if (set.Count > 0) line.Add(string.Join(", ", set));
                    if (set.Count < sheet.Abilities.Count) line.Open(set.Count == 0 ? "No scores yet" : sheet.Abilities.Count - set.Count + " still to set");
                    break;
                case BuilderStep.Equipment:
                    Equipment(line);
                    return;
                case BuilderStep.Levels:
                    line.Add("Level " + sheet.Level + ".");
                    if (d.SubclassId != null && Rules.SubclassLevel(d.ClassId) > 1) line.Add("Subclass").Pick(SlideUi.Name(Data, d.SubclassId) + ".");
                    int undone = Rules.Slots(d, BuilderStep.Levels).Count(s => s.Required && !s.Done) + (d.SubclassId == null && d.ClassId != null && Rules.SubclassLevel(d.ClassId) <= sheet.Level && Rules.SubclassLevel(d.ClassId) > 1 ? 1 : 0);
                    if (undone > 0) line.Open(undone + " still to choose.");
                    break;
                case BuilderStep.Spells:
                    Spells(body, line);
                    return;
                case BuilderStep.Bio:
                    Bio(line);
                    return;
            }
            var slots = Rules.Slots(d, step) ?? Array.Empty<ChoiceSlot>();
            foreach (var slot in slots.Where(s => s.Kind != "text" || s.Required)) Slot(line, slot, slot.Title);
            var written = slots.Where(s => s.Kind == "text" && !s.Required && s.Selected.Count > 0).Select(s => s.Title.ToLowerInvariant()).ToList();
            if (written.Count > 0) line.Add("With " + And(written) + ".");
        }

        void Entry(Line line, string id, string none)
        {
            if (id != null) line.Add(SlideUi.Name(Data, id) + ".");
            else line.Open(none);
        }

        void Slot(Line line, ChoiceSlot slot, string title)
        {
            if (slot.Selected.Count == 0 && !slot.Required) return;
            int open = slot.Required ? slot.Choose - slot.Selected.Count : 0;
            line.Add(title).Pick(Picked(slot) + (slot.Selected.Count == 0 ? "" : open > 0 ? "," : "."));
            if (open > 0) line.Open(open + (slot.Selected.Count > 0 ? " more" : "") + " to choose.");
        }

        void Equipment(Line line)
        {
            var d = Draft;
            var things = sheet.Items.Select(i => StageUi.Natural(i.Name) + (i.Quantity > 1 ? " \u00d7 " + i.Quantity : "") + (i.Worn ? " (worn)" : "")).ToList();
            if (sheet.Copper > 0) things.Add(SlideUi.Coins(sheet.Copper));
            bool gold = d.EquipmentMode == EquipmentMode.Gold;
            if (gold) line.Add("Bought with starting gold:");
            line.Add(things.Count == 0 ? gold ? "nothing yet" : "Nothing yet" : string.Join(", ", things));
            int open = Rules.Slots(d, BuilderStep.Equipment).Count(s => s.Required && !s.Done);
            if (open > 0) line.Open("and " + open + (open == 1 ? " choice" : " choices") + " to make");
        }

        void Spells(VisualElement body, Line line)
        {
            var slots = Rules.Slots(Draft, BuilderStep.Spells);
            var prepared = slots.FirstOrDefault(s => s.Key == "spells/prepared");
            bool first = true;
            Line Next()
            {
                var next = first ? line : new Line(Kit, body);
                first = false;
                return next;
            }
            foreach (var slot in slots.Where(s => s.Key != "spells/book")) Slot(Next(), slot, slot == prepared ? "Prepared" : slot.Title);
            var always = sheet.Spellcasting?.Spells.Where(s => !string.IsNullOrEmpty(s.Note)).ToList();
            if (always != null && always.Count > 0) Next().Add("Always prepared").Pick(string.Join(", ", always.Select(s => s.Name)) + ".");
            var book = slots.FirstOrDefault(s => s.Key == "spells/book");
            if (book == null) return;
            var rest = book.Selected.Where(k => prepared == null || !prepared.Selected.Contains(k)).Select(k => SlideUi.Name(Data, k)).ToList();
            var words = Next().Add(rest.Count == 0 ? "" : rest.Count == book.Selected.Count ? "In the book" : "Also in the book").Pick(rest.Count == 0 ? "" : string.Join(", ", rest) + ".");
            if (!book.Done) words.Open(book.Choose - book.Selected.Count + " more for the book.");
        }

        void Bio(Line line)
        {
            var d = Draft;
            var facts = new List<string>();
            if (d.AlignmentId != null) facts.Add(SlideUi.Name(Data, d.AlignmentId));
            if (!string.IsNullOrWhiteSpace(d.Deity)) facts.Add("follows " + d.Deity.Trim());
            if (!string.IsNullOrWhiteSpace(d.Age)) facts.Add(int.TryParse(d.Age.Trim(), out _) ? d.Age.Trim() + " years old" : "age " + d.Age.Trim());
            if (facts.Count > 0) line.Add(string.Join(", ", facts) + ".");
            bool Any(params string[] texts) => texts.Any(t => !string.IsNullOrWhiteSpace(t));
            var written = new List<string>();
            if (Any(d.Personality, d.Ideals, d.Bonds, d.Flaws)) written.Add("personality");
            if (Any(d.Height, d.Weight, d.Eyes, d.Skin, d.Hair, d.Appearance)) written.Add("looks");
            if (Any(d.Backstory)) written.Add("backstory");
            if (written.Count > 0)
            {
                string all = And(written);
                line.Add(char.ToUpperInvariant(all[0]) + all.Substring(1) + " written.");
            }
            if (string.IsNullOrWhiteSpace(d.Name)) line.Open("No name yet");
            else if (facts.Count + written.Count == 0) line.Add("Only the name so far. The rest can wait.");
        }

        static string And(List<string> words) => words.Count < 2 ? string.Concat(words) : string.Join(", ", words.Take(words.Count - 1)) + " and " + words[words.Count - 1];

        string Picked(ChoiceSlot slot) => string.Join(", ", slot.Selected.GroupBy(k => k).Select(g =>
            (slot.Options.FirstOrDefault(o => o.Key == g.Key)?.Label ?? SlideUi.Name(Data, g.Key)) + (g.Count() > 1 ? " \u00d7 " + g.Count() : "")));

        static string MethodName(AbilityMethod method)
        {
            switch (method)
            {
                case AbilityMethod.PointBuy: return "Point buy";
                case AbilityMethod.Roll: return "Rolled";
                case AbilityMethod.Custom: return "Custom scores";
                default: return "Standard array";
            }
        }
    }
}
