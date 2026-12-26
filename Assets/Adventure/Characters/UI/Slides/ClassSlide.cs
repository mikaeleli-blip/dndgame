using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The classes as a row of lancet windows, rising to the large window of the chosen one; what the class gives at level 1
    /// and its choices on the parchment.
    /// </summary>
    internal sealed class ClassSlide : LegendSlide
    {
        const float Pitch = 80, FirstX = 24, Foot = 898, RowWidth = 960;

        public override string Title => "Class";
        public override string Intro => "";
        public override bool Wide => false;

        /// <summary>The lancet under the pointer, so that it stays up when the slide is built again under it.</summary>
        string lifted;
        bool clicked;
        string shownWindow;

        // ---------- Glass ----------
        protected override void FillGlass(VisualElement glass)
        {
            var art = Kit.Art;
            bool chosen = Data.TryGet<CharacterClass>(Draft.ClassId, out var current);
            if (!clicked) lifted = null; // the slide was left in between
            clicked = false;

            glass.Add(art.Picture(0, 0, LegendStage.Width, LegendStage.Height, "lancet_light"));
            glass.Add(art.Picture(860, 0, 680, LegendStage.Height, Kit.Look.ClassArt("window_light")));
            var classes = Data.All<CharacterClass>().ToList();
            for (int i = 0; i < classes.Count; i++) glass.Add(Lancet(classes[i], i, classes.Count, chosen));

            var window = art.Picture(969, 0, 462, 922, Kit.Look.ClassArt("window"));
            glass.Add(window);
            if (shownWindow != null && shownWindow != (Draft.ClassId ?? "")) Motion.Enter(window, 0.35f, 0, 0);
            shownWindow = Draft.ClassId ?? "";

            if (chosen) glass.Add(LegendFrame.Text(Rules.ClassFixed(Draft) ? "Your class" : "Choose your class", "kicker", 48, 82, 640, 50));
            string name = chosen ? current.Name : "Choose your class";
            // The windows leave less room the further right a name reaches.
            float size = LegendText.Fit(LegendText.Black, name, 672, chosen ? 220 : 84, 60);
            var title = LegendFrame.Text(name, "big-title", 42, chosen ? 118 : 70, 700, 220);
            title.style.fontSize = size;
            glass.Add(title);
            string words = chosen ? ClassWords.Of(current.Id) ?? Rules.Summary(current.Id)
                : "Your class decides how you fight, what you are trained in and whether you cast spells.";
            var line = LegendFrame.Place(Ui.Text(words, "glass-text"), 52, chosen ? 346 : 246, 420, 110);
            line.pickingMode = PickingMode.Ignore;
            glass.Add(line);
        }

        /// <summary>The curve of the twelve windows: slow at first, then steep. The pictures are made for these heights.</summary>
        static float LancetHeight(int index, int count)
        {
            float t = count > 1 ? index / (count - 1f) : 1;
            return (int)(322 + 510 * Mathf.Pow(t, 2.1f)) / 2 * 2;
        }

        VisualElement Lancet(CharacterClass entry, int index, int count, bool anyChosen)
        {
            string id = entry.Id;
            bool on = Draft.ClassId == id;
            float pitch = count > 12 ? RowWidth / count : Pitch, height = LancetHeight(index, count), top = Foot - height;
            var button = Kit.Press(null, "s:class:" + id, () =>
            {
                if (Draft.ClassId == id || Rules.ClassFixed(Draft)) return;
                Rules.SetClass(Draft, id);
                Context.ToTop();
                clicked = true;
                Context.Changed();
            }, "lancet");
            LegendFrame.Place(button, FirstX - 1 + index * pitch, top, pitch, 944 - top);
            button.EnableInClassList("lancet--on", on);

            // The pictures have a margin of 8 for the light along their edge.
            var picture = Kit.Art.Picture(-7 * pitch / Pitch, -8, 94 * pitch / Pitch, height + 16, new LegendLook(id, null).ClassArt("lancet"));
            Motion.Hint(picture, UsageHints.DynamicTransform);
            picture.style.transformOrigin = new TransformOrigin(47 * pitch / Pitch, height + 8); // it grows from the sill
            button.Add(picture);
            button.Add(LegendFrame.Text(entry.Name, "lancet__name", -6, height + 10, pitch + 12, 34));

            bool shut = !on && Rules.ClassFixed(Draft);
            float rest = shut ? 0.35f : anyChosen && !on ? 0.86f : 1, up = lifted == id ? 1 : 0;
            Tween moving = null;
            void Show(float t)
            {
                up = t;
                picture.style.scale = new Scale(new Vector2(1 + 0.035f * t, 1 + 0.035f * t));
                picture.style.opacity = rest + (1 - rest) * t;
            }
            void Lift(bool raise)
            {
                if (shut || button.panel == null) return; // the old one of a slide that was just built again
                if (raise) lifted = id;
                else if (lifted == id) lifted = null;
                float from = up, to = raise ? 1 : 0;
                moving?.Stop();
                moving = Tween.Run(button, 0.16f, t => Show(from + (to - from) * t));
            }
            Show(up);
            button.RegisterCallback<PointerEnterEvent>(_ => Lift(true));
            button.RegisterCallback<PointerLeaveEvent>(_ => Lift(false));
            button.RegisterCallback<FocusInEvent>(_ => { if (KeyboardFocus.Active) Lift(true); });
            button.RegisterCallback<FocusOutEvent>(_ => Lift(false));
            return Kit.Tip(button, entry.Name, shut ? "The class of a finished character stays" : Rules.Summary(id), () => new[] { ClassWords.Of(id) }, true, id);
        }

        // ---------- Parchment ----------
        protected override void Fill(VisualElement root)
        {
            if (!Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen))
            {
                Kit.Heading(root, "What a class gives you");
                Kit.Text(root, "Hit points, the armor and weapons you are trained with, two good saving throws, skills, and features of its own.");
                Kit.Text(root, "Point at a window to see its numbers. Click it to choose. You can change your mind at any time.", "kit-text--gap");
                Kit.Heading(root, "Which one?");
                Kit.Info(root, "Up close", Names("barbarian", "fighter", "monk", "paladin"));
                Kit.Info(root, "Spells from level 1", Names("bard", "cleric", "druid", "sorcerer", "warlock", "wizard"));
                Kit.Info(root, "Skills and cunning", Names("bard", "ranger", "rogue"));
                Kit.Info(root, "Healing", Names("bard", "cleric", "druid", "paladin"));
                return;
            }

            if (Rules.ClassFixed(Draft)) Kit.Note(root, "Class and starting gear are fixed once a character is finished.");
            Numbers(root, chosen);
            Training(root, chosen);
            Subclasses(root, chosen);
            Features(root, chosen);
            AddSlots(root, BuilderStep.Class);
        }

        IEnumerable<string> Names(params string[] classes) => classes.Select(c => Data.Find("class." + c)?.Name);

        void Numbers(VisualElement root, CharacterClass chosen)
        {
            var row = Kit.Box(root, "hit-die");
            Kit.Text(row, "d" + chosen.HitDie, "hit-die__number");
            Kit.Text(row, "hit die", "hit-die__text");
            Kit.Text(row, chosen.HitDie.ToString(), "hit-die__number", "hit-die__number--second");
            Kit.Text(row, "+ Con modifier\nhit points at level 1", "hit-die__text");
            if (chosen.HitDie < 10) return;
            foreach (var number in row.Query<Label>(className: "hit-die__number").ToList()) number.style.fontSize = 72; // two digits
        }

        void Training(VisualElement root, CharacterClass chosen)
        {
            var casting = chosen.Spellcasting;
            if (casting != null)
                Kit.Info(root, "Casts with", new[] { SlideUi.AbilityName(Data, casting.SpellcastingAbility) + (casting.Level > 1 ? " from level " + casting.Level : "") });
            Kit.Info(root, "Saves", chosen.SavingThrows.Select(a => SlideUi.AbilityName(Data, a)));
            var trained = chosen.Proficiencies.Select(id => Data.TryGet<Proficiency>(id, out var p) ? p : null).Where(p => p != null).ToList();
            List<string> Of(Func<string, bool> type) => trained.Where(p => type(p.Type)).Select(p => Plain(p.Name)).ToList();
            var armor = Of(t => t == "Armor");
            Kit.Info(root, "Weapons", Of(t => t == "Weapons").DefaultIfEmpty("none"));
            Kit.Info(root, "Armor", armor.DefaultIfEmpty("none"));
            Kit.Info(root, "Tools", Of(t => t != "Armor" && t != "Weapons" && t != "Saving Throws" && t != "Skills"));
        }

        /// <summary>"Crossbows, light" → "light crossbows".</summary>
        static string Plain(string name)
        {
            int comma = name.IndexOf(", ", StringComparison.Ordinal);
            return (comma < 0 ? name : name.Substring(comma + 2) + " " + name.Substring(0, comma)).ToLowerInvariant();
        }

        void Subclasses(VisualElement root, CharacterClass chosen)
        {
            var subclasses = Rules.SubclassesAtLevel1(chosen.Id);
            if (subclasses.Count == 0) return;
            string flavor = subclasses[0].SubclassFlavor;
            bool done = Draft.SubclassId != null;
            Kit.Heading(root, string.IsNullOrEmpty(flavor) ? "Subclass" : flavor, (done ? 1 : 0) + " of 1 chosen", done);
            var rows = Kit.Columns(root, Kit.Width, 380, 2, out float each);
            foreach (var subclass in subclasses)
            {
                string id = subclass.Id;
                Kit.Row(rows, "s:subclass:" + id, SubclassIcon(id), subclass.Name, Rules.Summary(id), each, Draft.SubclassId == id, () =>
                {
                    if (Draft.SubclassId == id) return;
                    Rules.SetSubclass(Draft, id);
                    Context.Changed();
                }, null, id);
            }
        }

        /// <summary>A subclass has no picture of its own: take the one of its last level 1 feature.</summary>
        string SubclassIcon(string id) => FeaturesOf(id).LastOrDefault() ?? id;

        IEnumerable<string> FeaturesOf(string subclassId) =>
            Data.Features.Where(f => f.Subclass == subclassId && f.Level == 1 && f.Parent == null).Select(f => f.Id);

        void Features(VisualElement root, CharacterClass chosen)
        {
            var features = (Data.Level(chosen.Id, 1)?.Features ?? Enumerable.Empty<string>()).ToList();
            if (Draft.SubclassId != null) features.AddRange(FeaturesOf(Draft.SubclassId));
            if (features.Count == 0) return;
            Kit.Heading(root, "At level 1");
            foreach (string id in features)
            {
                string name = SlideUi.Name(Data, id);
                int end = name.IndexOfAny(new[] { ':', '(' }); // "Spellcasting: Wizard", "Favored Enemy (1 type)"
                Kit.Row(root, null, id, end > 0 ? name.Substring(0, end).Trim() : name, ClassWords.Of(id) ?? Rules.Summary(id), Kit.Width, false, null, null, id)
                    .AddToClassList("kit-row--plain");
            }
        }
    }
}
