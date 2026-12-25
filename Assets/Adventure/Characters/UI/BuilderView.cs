using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The character builder in stained glass: the current slide on glass and parchment, the step gems, live numbers, Back
    /// and Next below. It also does all the saving. The picture around it is LegendFrame.
    /// </summary>
    public sealed class BuilderView : VisualElement
    {
        const long TypingPause = 400; // ms without typing before a text change is written
        const float FirstGem = 330, LastGem = 1500, NextRight = 1872;

        /// <summary>Back to the list (everything is saved, or the player chose to leave anyway).</summary>
        public Action Left;
        /// <summary>The character is complete and saved.</summary>
        public Action<CharacterDraft> Finished;
        public Action CloseScreen;

        readonly CharacterRules rules;
        readonly CharacterStore store;
        readonly CharacterDraft draft;
        readonly BuilderContext context;
        readonly Dictionary<BuilderStep, IBuilderSlide> slides = new Dictionary<BuilderStep, IBuilderSlide>();
        readonly HashSet<BuilderStep> visited = new HashSet<BuilderStep>();

        IReadOnlyList<BuilderStep> steps;
        IReadOnlyList<BuilderIssue> issues = Array.Empty<BuilderIssue>();
        BuilderStep current;
        LegendLook look;

        /// <summary>levelUp or prepare: a few pages only, on a copy that is written at the end.</summary>
        readonly bool levelUp, prepare, aside;
        bool onDisk, dirty, building, toTop;
        string saveError, rulesError;
        int typed;

        readonly LegendFrame frame;
        readonly LegendArt art;
        /// <summary>The slide's part on the glass, and the scrolling one on the parchment.</summary>
        readonly VisualElement glass = LegendStage.Layer(), content;
        readonly ScrollView page;
        readonly Label title, saved, missing;
        readonly Button back, next, finish, again;
        readonly VisualElement prompt, gemRow = LegendStage.Layer(), strip = Ui.Box("strip");
        readonly List<Label> numbers = new List<Label>();
        readonly List<Gem> gems = new List<Gem>();

        sealed class Gem
        {
            public BuilderStep Step;
            public Button Button;
            public VisualElement Done, Now, Todo;
            public Label Name, Count;
            public readonly TipText Tip = new TipText { Choice = true };
        }

        /// <param name="saved">False for a brand-new character: its file is written at the first change.</param>
        /// <param name="levelUp">The pages of a new level only, on a copy of the character: nothing is written before Finish.</param>
        /// <param name="prepare">The same after a long rest: only the prepared spells.</param>
        public BuilderView(CharacterRules rules, CharacterStore store, CharacterDraft draft, bool saved, bool levelUp = false, bool prepare = false)
        {
            this.levelUp = levelUp;
            this.prepare = prepare;
            aside = levelUp || prepare;
            this.rules = rules;
            this.store = store;
            this.draft = draft;
            onDisk = saved;
            context = new BuilderContext
            {
                Rules = rules, Draft = draft, Changed = OnChanged, SaveQuietly = OnTyped, GoTo = GoTo, Finish = Finish, LevelUp = levelUp, Prepare = prepare,
                Redraw = () => { if (!building) RefreshSlide(); }, ToTop = () => toTop = true,
            };

            this.StretchToParentSize();
            AddToClassList("legend");
            Motion.Track(this);
            KeyboardFocus.Track(this);
            art = new LegendArt(this);
            frame = new LegendFrame(art);
            Add(frame.Stage);
            var canvas = frame.Stage.Canvas;

            canvas.Add(glass);
            page = Ui.Scroll("wing-scroll", "page-scroll");
            page.style.position = Position.Absolute;
            content = new VisualElement();
            page.Add(content);
            canvas.Add(page);

            canvas.Add(LegendFrame.Place(LegendKit.Plaque(art, aside ? "\u2039 Cancel" : "\u2039 Characters", "plaque", Leave), 40, 22, 164, 42));
            canvas.Add(LegendFrame.Place(LegendKit.Plaque(art, "Close", "plaque", () => CloseScreen?.Invoke()), 1754, 22, 116, 42));
            title = LegendFrame.Text("", "frame-title", 220, 22, 420, 42);
            canvas.Add(title);
            this.saved = LegendFrame.Text("", "frame-saved", 1300, 22, 440, 42);
            canvas.Add(this.saved);
            again = LegendFrame.Place(LegendKit.Plaque(art, "Try again", "plaque", () => { Flush(); RefreshAround(); }), 1626, 22, 116, 42);
            canvas.Add(again);

            var bottom = frame.Stage.Bottom;
            strip.pickingMode = PickingMode.Ignore;
            LegendFrame.Place(strip, FirstGem, 955, LastGem - FirstGem, 34);
            bottom.Add(strip);
            bottom.Add(gemRow);
            back = LegendKit.Plaque(art, "", "plaque", () => Move(-1));
            next = LegendKit.Plaque(art, "", "plaque plaque--next", () => Move(1));
            bottom.Add(back);
            bottom.Add(next);
            finish = LegendFrame.Place(LegendKit.Plaque(art, prepare ? "Prepare these" : levelUp ? "Take level " + draft.Level : "Finish character", "plaque plaque--text plaque--finish", Finish), 1548, 978, 330, 84);
            art.Set(finish, "finish");
            bottom.Add(finish);
            missing = LegendFrame.Text("", "frame-missing", 1130, 1057, NextRight - 1130 - 4, 21);
            bottom.Add(missing);
            canvas.Add(bottom);

            prompt = LegendFrame.Place(Ui.Box("glass", "prompt-glass"), 610, 380, 700, 0);
            prompt.style.height = StyleKeyword.Null;
            prompt.style.display = DisplayStyle.None;
            canvas.Add(prompt);
            canvas.Add(frame.Tips);

            steps = StepsNow();
            if (steps.Count == 0) throw new InvalidOperationException("There are no slides for this character.");
            current = draft.Complete || !steps.Contains(draft.Step) ? steps[0] : draft.Step;
            foreach (var step in steps)
                if (draft.Complete || step <= current) visited.Add(step);
            BuildSlide();
            RefreshAround();
        }

        /// <summary>Esc: close a tip that was kept open. False when there was none.</summary>
        public bool CloseOverlay()
        {
            if (!frame.Tips.Pinned)
                return slides.TryGetValue(current, out var slide) && (slide is ILegendLayout layout ? layout.CloseOverlay() : slide is IStageSlide stage && stage.CloseOverlay());
            frame.Tips.Hide();
            return true;
        }

        // ---------- What the slides call ----------
        void OnChanged()
        {
            dirty = true;
            Write();
            if (building)
            {
                // A slide that corrects the draft while it builds: no second build inside the first.
                schedule.Execute(RefreshAround);
                return;
            }
            RefreshSteps();
            if (!steps.Contains(current))
            {
                GoTo(steps.Last(s => s < current || s == steps[0]));
                return;
            }
            RefreshSlide();
            RefreshAround();
        }

        void OnTyped()
        {
            dirty = true;
            RefreshHeader();
            int now = ++typed;
            schedule.Execute(() =>
            {
                if (now != typed || !dirty) return;
                Write();
                RefreshAround();
            }).StartingIn(TypingPause);
        }

        void GoTo(BuilderStep step)
        {
            if (building)
            {
                schedule.Execute(() => GoTo(step));
                return;
            }
            RefreshSteps();
            if (!steps.Contains(step)) return;
            current = step;
            visited.Add(step);
            draft.Step = step;
            // Remember the slide of a draft; looking through a finished character is not a change.
            if (onDisk && !draft.Complete) dirty = true;
            Flush();
            page.scrollOffset = Vector2.zero;
            BuildSlide();
            KeepScroll(Vector2.zero);
            RefreshAround();
            Motion.Enter(glass, 0.3f, 0, 0);
            Motion.Enter(content, 0.3f, 0, 10);
        }

        void Move(int by)
        {
            int index = IndexOf(current) + by;
            if (index < 0) return;
            if (index >= steps.Count) Finish();
            else GoTo(steps[index]);
        }

        void Finish()
        {
            if (building) return;
            RefreshIssues();
            if (issues.Count > 0 || rulesError != null)
            {
                RefreshAround();
                return;
            }
            bool wasComplete = draft.Complete, wasStarted = draft.Started;
            draft.Complete = draft.Started = true;
            bool mayPrepare = draft.Play?.MayPrepare == true;
            if (prepare) draft.Play.MayPrepare = false;
            dirty = true;
            finishing = true;
            bool written = Write();
            finishing = false;
            if (written) Finished?.Invoke(draft);
            else
            {
                draft.Complete = wasComplete;
                draft.Started = wasStarted;
                if (prepare) draft.Play.MayPrepare = mayPrepare;
                RefreshAround();
            }
        }

        IReadOnlyList<BuilderStep> StepsNow() => prepare ? new[] { BuilderStep.Spells } : levelUp ? rules.Steps(draft).Where(s => s == BuilderStep.Levels || s == BuilderStep.Spells).ToList() : rules.Steps(draft);
        bool finishing;

        // ---------- Saving ----------
        /// <summary>Write what has not been written yet. False when that failed (the header says why).</summary>
        public bool Flush() => aside || !dirty || Write();

        bool Write()
        {
            RefreshIssues();
            if (aside && !finishing)
            {
                dirty = false;
                return true;
            }
            if (draft.Complete && rulesError == null && issues.Count > 0) draft.Complete = false;
            if (Ui.Try(() => store.Save(draft), out saveError))
            {
                dirty = false;
                onDisk = true;
                prompt.style.display = DisplayStyle.None;
            }
            RefreshHeader();
            return saveError == null;
        }

        /// <summary>Back to the list. When saving fails the player decides.</summary>
        public void Leave()
        {
            if (Flush())
            {
                Left?.Invoke();
                return;
            }
            prompt.Clear();
            prompt.Add(Ui.Text("Your latest changes are not saved", "glass__title"));
            prompt.Add(Ui.Text(saveError, "glass__text"));
            var buttons = Ui.Box("prompt-glass__buttons");
            void Choice(string text, string classes, Action click)
            {
                var b = LegendKit.Plaque(art, text, classes, click);
                b.style.width = LegendKit.PlaqueWidth(text);
                b.style.height = 42;
                b.AddToClassList("kit-tab");
                buttons.Add(b);
            }
            Choice("Try again", "plaque plaque--gold", Leave);
            Choice("Leave without saving", "plaque", () => Left?.Invoke());
            Choice("Stay here", "plaque", () => prompt.style.display = DisplayStyle.None);
            prompt.Add(buttons);
            prompt.style.display = DisplayStyle.Flex;
        }

        // ---------- Current slide ----------
        void RefreshSlide()
        {
            var offset = toTop ? Vector2.zero : page.scrollOffset;
            toTop = false;
            Ui.Rebuild(content, BuildSlide);
            KeepScroll(offset);
        }

        void BuildSlide()
        {
            toTop = false;
            frame.Tips.Hide(); // its element is about to go
            SetLook();
            building = true;
            if (!slides.TryGetValue(current, out var slide)) slides[current] = slide = SlideFactory.Create(current);
            var legend = slide as ILegendSlide;
            // Slides that are not made for this frame yet get the wide parchment and readable colours (.old-slide).
            bool wide = legend == null || legend.Wide;
            var onStage = slide as IStageSlide;
            var paper = onStage?.Paper(context) ?? (wide ? LegendPaper.Wide : LegendPaper.Narrow);
            frame.SetParchment(paper == LegendPaper.Wide, paper != LegendPaper.None);
            if (onStage != null) (frame.Tips.WingLeft, frame.Tips.WingRight) = onStage.TipSides(context);
            float left = wide ? 672 : 1462, width = wide ? 1200 : 414;
            LegendFrame.Place(page, left, 78, width + 28, 814);
            var layout = slide as ILegendLayout;
            if (layout != null)
            {
                frame.SetParchment(layout.Parchment);
                var at = layout.Page;
                width = Mathf.Max(0, at.width - 34);
                LegendFrame.Place(page, at.x, at.y, at.width, at.height);
            }
            Show(page, onStage == null && width > 0);
            saved.EnableInClassList("frame-saved--glass", paper == LegendPaper.None || layout?.Parchment == LegendParchment.Low); // no paper behind it
            Show(title, layout == null); // its glass reaches up there

            if (!Ui.Try(() => FillSlide(slide, legend, width), out var error))
            {
                if (width <= 0 || onStage != null)
                {
                    // It had no page of its own to say so on.
                    width = 1200;
                    frame.SetParchment(true);
                    LegendFrame.Place(page, 672, 78, width + 28, 814);
                    Show(page, true);
                }
                var box = Start(legend, width);
                context.Kit.Heading(box, "This page could not be shown");
                context.Kit.Text(box, error, "error");
                context.Kit.Note(box, "The full error is in the console.");
            }
            building = false;
        }

        void FillSlide(IBuilderSlide slide, ILegendSlide legend, float width)
        {
            var box = Start(legend, width);
            if (legend != null) legend.BuildStage(context.Stage, context);
            else LegendSlide.TitleOnGlass(context, slide.Title, slide.Intro);
            slide.Build(box, context);
        }

        /// <summary>
        /// Empty the slide and give it a new kit. The pictures belong to the box on the parchment, those on the glass too:
        /// both parts come and go together.
        /// </summary>
        VisualElement Start(ILegendSlide legend, float width)
        {
            content.Clear();
            glass.Clear();
            var box = Ui.Box("page-content");
            if (legend == null) box.AddToClassList("old-slide");
            box.style.width = width;
            context.Stage = LegendStage.Layer();
            context.Kit = new LegendKit(rules, new LegendArt(box), frame.Tips, look, width);
            content.Add(box);
            glass.Add(context.Stage);
            return box;
        }

        void SetLook()
        {
            var now = LegendLook.Building(draft);
            if (look != null && look.UssClass != now.UssClass) RemoveFromClassList(look.UssClass);
            look = now;
            AddToClassList(look.UssClass);
        }

        /// <summary>The scroll range is only known after the new layout, so set the position once more next frame.</summary>
        void KeepScroll(Vector2 offset)
        {
            var step = current;
            page.schedule.Execute(() =>
            {
                if (current == step) page.scrollOffset = offset;
            });
        }

        // ---------- Around the slide ----------
        void RefreshSteps()
        {
            if (Ui.Try(() =>
                {
                    var now = StepsNow();
                    if (now.Count > 0) steps = now;
                }, out var error)) return;
            rulesError = error;
        }

        void RefreshIssues()
        {
            Ui.Try(() => issues = rules.Validate(draft), out rulesError);
        }

        void RefreshAround()
        {
            RefreshSteps();
            RefreshIssues();
            RefreshHeader();
            RefreshGems();
            RefreshStrip();
            RefreshFooter();
        }

        void RefreshHeader()
        {
            title.text = (string.IsNullOrWhiteSpace(draft.Name) ? "New character" : draft.Name) + (prepare ? "  \u00b7  spells for the day" : levelUp ? "  \u00b7  to level " + draft.Level : draft.Complete ? "" : "  \u00b7  draft");
            bool failed = saveError != null;
            saved.text = aside && !failed ? prepare ? "Nothing changes until you prepare them" : "Nothing changes until you take the level" : failed ? "Not saved: " + saveError : dirty ? "Saving" : onDisk ? "Saved" : "Nothing to save yet";
            saved.style.width = failed ? 314 : 440;
            saved.EnableInClassList("frame-saved--bad", failed);
            again.style.display = failed ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void RefreshGems()
        {
            if (!gems.Select(g => g.Step).SequenceEqual(steps)) MakeGems();
            foreach (var gem in gems)
            {
                bool last = gem.Step == BuilderStep.Review, here = gem.Step == current, seen = visited.Contains(gem.Step);
                var open = last ? issues : issues.Where(i => i.Step == gem.Step).ToList();
                // What is missing counts once the slide was seen; before that the gem is just dark.
                bool count = open.Count > 0 && (seen || here) && !last, done = open.Count == 0 && (seen || last) && rulesError == null;
                Show(gem.Now, here);
                Show(gem.Done, !here && done);
                Show(gem.Todo, !here && !done);
                gem.Count.text = open.Count.ToString();
                Show(gem.Count, count);
                gem.Button.EnableInClassList("step-gem--now", here);
                float room = (LastGem - FirstGem) / steps.Count - 48;
                gem.Name.style.fontSize = here ? LegendText.Fit(LegendText.Heading, gem.Name.text, room, 25, 18) : LegendText.Fit(LegendText.Line, gem.Name.text, room, 20, 16);
                gem.Button.EnableInClassList("step-gem--done", !here && done);
                gem.Tip.Title = NameOf(gem.Step);
                gem.Tip.Summary = open.Count > 0 ? open.Count + (last ? " still to do before you can finish" : " still to choose") : last ? "Ready to finish" : seen ? "Done" : "Nothing required here";
                gem.Tip.Text = () => open.Select(i => i.Message);
            }
        }

        static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        void MakeGems()
        {
            gems.Clear();
            Ui.Rebuild(gemRow, () =>
            {
                float pitch = (LastGem - FirstGem) / steps.Count, x = FirstGem;
                foreach (var step in steps)
                {
                    var gem = new Gem { Step = step };
                    gem.Button = LegendFrame.Place(new Button(() => GoTo(gem.Step)), x, 1000, pitch - 4, 52);
                    gem.Button.RemoveFromClassList(Button.ussClassName);
                    gem.Button.AddToClassList("kit-press");
                    gem.Button.AddToClassList("step-gem");
                    gem.Button.Add(gem.Todo = art.Picture(2, 10, 30, 38, "step_todo"));
                    gem.Button.Add(gem.Done = art.Picture(2, 10, 30, 38, "step_done"));
                    gem.Button.Add(gem.Now = art.Picture(0, 4, 36, 46, "step_now"));
                    gem.Button.Add(gem.Name = LegendFrame.Text(NameOf(step), "step-gem__name", 40, 10, pitch - 46, 34));
                    gem.Button.Add(gem.Count = LegendFrame.Text("", "step-gem__count", 20, 2, 22, 22));
                    gem.Button.AddManipulator(new LegendTip(frame.Tips, gem.Tip));
                    gemRow.Add(gem.Button);
                    gems.Add(gem);
                    x += pitch;
                }
            });
        }

        static readonly string[] StripNames = { "HP", "AC", "Speed" };

        void RefreshStrip()
        {
            Show(strip, current != BuilderStep.Review); // the ring there shows the same numbers, and the name
            Show(title, current != BuilderStep.Review && !(slides.TryGetValue(current, out var shown) && shown is ILegendLayout));
            CharacterSheet sheet = null;
            if (!Ui.Try(() => sheet = rules.Compute(draft, true), out var error))
            {
                strip.Clear();
                numbers.Clear();
                strip.Add(Ui.Text(error, "strip__name"));
                return;
            }
            const string none = "\u2014";
            var values = new List<(string name, string value)>
            {
                (StripNames[0], string.IsNullOrEmpty(draft.ClassId) ? none : sheet.HitPoints.ToString()),
                (StripNames[1], sheet.ArmorClass.ToString()),
                (StripNames[2], string.IsNullOrEmpty(draft.RaceId) ? none : sheet.Speed + " ft"),
            };
            foreach (var a in sheet.Abilities) values.Add((a.Name, a.Score.HasValue ? Ui.Signed(a.Modifier) : none));
            if (numbers.Count != values.Count)
            {
                strip.Clear();
                numbers.Clear();
                foreach (var (name, _) in values)
                {
                    strip.Add(Ui.Text(name, "strip__name"));
                    var number = Ui.Text("", "strip__value");
                    strip.Add(number);
                    numbers.Add(number);
                }
                foreach (var e in strip.Children()) e.pickingMode = PickingMode.Ignore;
                numbers[2].AddToClassList("strip__value--end");
            }
            for (int i = 0; i < values.Count; i++) numbers[i].text = values[i].value;
        }

        void RefreshFooter()
        {
            int index = IndexOf(current);
            bool last = index == steps.Count - 1;
            Show(back, index > 0);
            if (index > 0) back.text = "\u2039 " + NameOf(steps[index - 1]);
            LegendFrame.Place(back, 40, 1008, LegendKit.PlaqueWidth(back.text), 42);
            Show(next, !last);
            Show(finish, last);
            finish.SetEnabled(issues.Count == 0 && rulesError == null);
            if (!last) next.text = "Next: " + NameOf(steps[index + 1]) + " \u203a";
            float width = LegendKit.PlaqueWidth(next.text, true);
            LegendFrame.Place(next, NextRight - width, 999, width, 56);

            var here = last ? issues : issues.Where(i => i.Step == current).ToList();
            missing.EnableInClassList("frame-missing--open", rulesError != null || here.Count > 0);
            missing.text = rulesError != null ? "The rules could not be checked: " + rulesError
                : here.Count == 0 ? (last ? "Everything is chosen" : "Nothing missing here")
                : last && current == BuilderStep.Review ? (here.Count == 1 ? "One thing is missing. See the list above." : here.Count + " things are missing. See the list above.")
                : "Missing: " + Trim(here[0].Message) + (here.Count > 1 ? " and " + (here.Count - 1) + " more" : "");
        }

        static string Trim(string message) => (message ?? "").TrimEnd('.', ' ');

        int IndexOf(BuilderStep step)
        {
            for (int i = 0; i < steps.Count; i++)
                if (steps[i] == step) return i;
            return 0;
        }

        static string NameOf(BuilderStep step) => step.ToString();
    }
}
