using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The frame around the slides: header, slide list on the left, the current slide, live numbers and rules text on
    /// the right, Back and Next below. It also does all the saving.
    /// </summary>
    public sealed class BuilderView : VisualElement
    {
        const long TypingPause = 400; // ms without typing before a text change is written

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
        string detailId;

        bool onDisk, dirty, building;
        string saveError, rulesError;
        int typed;

        readonly Label title, status, saved, slideTitle, slideIntro, footerNote;
        readonly VisualElement prompt, stepList, content, summary;
        readonly ScrollView slideScroll, detailScroll;
        readonly Button back, next;
        readonly List<(BuilderStep step, Button button, Label name, Label mark)> stepButtons =
            new List<(BuilderStep, Button, Label, Label)>();

        /// <param name="saved">False for a brand-new character: its file is written at the first change.</param>
        public BuilderView(CharacterRules rules, CharacterStore store, CharacterDraft draft, bool saved)
        {
            this.rules = rules;
            this.store = store;
            this.draft = draft;
            onDisk = saved;
            context = new BuilderContext
            {
                Rules = rules, Draft = draft, Changed = OnChanged, SaveQuietly = OnTyped,
                ShowDetail = ShowDetail, GoTo = GoTo, Finish = Finish,
            };

            AddToClassList("page");

            var header = Ui.Box("header");
            header.Add(Ui.Button("Characters", Leave, "btn--quiet"));
            title = Ui.Text("", "h1", "header__title");
            status = Ui.Tag("");
            this.saved = Ui.Text("", "muted", "header__saved");
            header.Add(title);
            header.Add(status);
            header.Add(Ui.Box("spacer"));
            header.Add(this.saved);
            header.Add(Ui.Button("Close    F7", () => CloseScreen?.Invoke(), "btn--quiet"));
            Add(header);

            prompt = Ui.Box("prompt");
            prompt.style.display = DisplayStyle.None;
            Add(prompt);

            var body = Ui.Box("builder");
            Add(body);
            var stepScroll = Ui.Scroll("builder__steps");
            stepList = stepScroll.contentContainer;
            body.Add(stepScroll);

            var centre = Ui.Box("builder__centre");
            slideTitle = Ui.H1("");
            slideIntro = Ui.Text("", "body", "builder__intro");
            slideScroll = Ui.Scroll("builder__slide");
            content = Ui.Box("builder__content");
            slideScroll.Add(content);
            centre.Add(slideTitle);
            centre.Add(slideIntro);
            centre.Add(slideScroll);
            body.Add(centre);

            var side = Ui.Box("builder__side");
            summary = Ui.Box("summary");
            detailScroll = Ui.Scroll("detail");
            side.Add(summary);
            side.Add(detailScroll);
            body.Add(side);

            var footer = Ui.Box("footer");
            back = Ui.Button("Back", () => Move(-1), "footer__button");
            footerNote = Ui.Text("", "body", "footer__note");
            next = Ui.Button("Next", () => Move(1), "btn--primary", "footer__button");
            footer.Add(back);
            footer.Add(footerNote);
            footer.Add(next);
            Add(footer);

            steps = rules.Steps(draft);
            if (steps.Count == 0) throw new InvalidOperationException("There are no slides for this character.");
            current = draft.Complete || !steps.Contains(draft.Step) ? steps[0] : draft.Step;
            foreach (var step in steps)
                if (draft.Complete || step <= current) visited.Add(step);
            ShowDetail(null);
            BuildSlide();
            RefreshAround();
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
            ShowDetail(null);
            slideScroll.scrollOffset = Vector2.zero;
            BuildSlide();
            KeepScroll(Vector2.zero);
            RefreshAround();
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
            bool wasComplete = draft.Complete;
            draft.Complete = true;
            dirty = true;
            if (Write()) Finished?.Invoke(draft);
            else
            {
                draft.Complete = wasComplete;
                RefreshAround();
            }
        }

        void ShowDetail(string id)
        {
            if (id == detailId && detailScroll.childCount > 0) return;
            detailId = id;
            detailScroll.Clear();
            detailScroll.scrollOffset = Vector2.zero;
            if (string.IsNullOrEmpty(id))
            {
                detailScroll.Add(Ui.Muted("Choose something to read its rules here."));
                return;
            }
            if (!Ui.Try(() =>
                {
                    detailScroll.Add(Ui.H2(rules.Data.Find(id)?.Name ?? id));
                    var text = rules.Describe(id);
                    Ui.Paragraphs(detailScroll, text);
                    if (text.Count == 0) detailScroll.Add(Ui.Muted("No description."));
                }, out var error))
                detailScroll.Add(Ui.Text(error, "body", "bad"));
        }

        // ---------- Saving ----------
        /// <summary>Write what has not been written yet. False when that failed (the header says why).</summary>
        public bool Flush() => !dirty || Write();

        bool Write()
        {
            RefreshIssues();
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
            prompt.Add(Ui.Text("Your latest changes are not saved: " + saveError, "body", "bad", "prompt__text"));
            prompt.Add(Ui.Button("Try again", Leave, "btn--primary"));
            prompt.Add(Ui.Button("Leave without saving", () => Left?.Invoke()));
            prompt.style.display = DisplayStyle.Flex;
        }

        // ---------- Current slide ----------
        void RefreshSlide()
        {
            var offset = slideScroll.scrollOffset;
            Ui.Rebuild(content, BuildSlide);
            KeepScroll(offset);
        }

        void BuildSlide()
        {
            content.Clear();
            building = true;
            if (!Ui.Try(() =>
                {
                    if (!slides.TryGetValue(current, out var slide)) slides[current] = slide = SlideFactory.Create(current);
                    slideTitle.text = slide.Title;
                    slideIntro.text = slide.Intro ?? "";
                    slideIntro.style.display = string.IsNullOrEmpty(slide.Intro) ? DisplayStyle.None : DisplayStyle.Flex;
                    slide.Build(content, context);
                }, out var error))
            {
                content.Clear();
                slideTitle.text = NameOf(current);
                slideIntro.style.display = DisplayStyle.None;
                content.Add(Ui.ErrorCard("This page could not be shown", error));
            }
            building = false;
        }

        /// <summary>The scroll range is only known after the new layout, so set the position once more next frame.</summary>
        void KeepScroll(Vector2 offset)
        {
            var step = current;
            slideScroll.schedule.Execute(() =>
            {
                if (current == step) slideScroll.scrollOffset = offset;
            });
        }

        // ---------- Around the slide ----------
        void RefreshSteps()
        {
            if (Ui.Try(() =>
                {
                    var now = rules.Steps(draft);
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
            RefreshStepList();
            RefreshSummary();
            RefreshFooter();
        }

        void RefreshHeader()
        {
            title.text = string.IsNullOrWhiteSpace(draft.Name) ? "New character" : draft.Name;
            status.text = draft.Complete ? "Complete" : "Draft";
            saved.text = saveError != null ? "Not saved: " + saveError
                : dirty ? "Saving"
                : onDisk ? "Saved" : "Nothing to save yet";
            saved.EnableInClassList("bad", saveError != null);
        }

        void RefreshStepList()
        {
            if (!stepButtons.Select(b => b.step).SequenceEqual(steps))
            {
                stepButtons.Clear();
                Ui.Rebuild(stepList, () =>
                {
                    foreach (var step in steps)
                    {
                        var target = step;
                        var button = Ui.Press(() => GoTo(target), "step");
                        var name = Ui.Text((stepButtons.Count + 1) + "   " + NameOf(step), "step__name");
                        var mark = Ui.Text("", "step__mark");
                        button.Add(name);
                        button.Add(mark);
                        stepList.Add(button);
                        stepButtons.Add((step, button, name, mark));
                    }
                });
            }
            foreach (var (step, button, _, mark) in stepButtons)
            {
                bool last = step == BuilderStep.Review;
                int missing = last ? issues.Count : issues.Count(i => i.Step == step);
                bool seen = visited.Contains(step);
                button.EnableInClassList("step--current", step == current);
                mark.text = missing > 0 ? missing + (last ? " to do" : " missing") : last ? "Ready" : seen ? "Done" : "";
                mark.EnableInClassList("good", missing == 0);
                mark.EnableInClassList("bad", missing > 0 && seen && !last);
            }
        }

        void RefreshSummary()
        {
            summary.Clear();
            CharacterSheet sheet = null;
            if (!Ui.Try(() => sheet = rules.Compute(draft), out var error))
            {
                summary.Add(Ui.Text(error, "body", "bad"));
                return;
            }
            var numbers = Ui.Box("summary__line");
            bool hasClass = !string.IsNullOrEmpty(draft.ClassId), hasRace = !string.IsNullOrEmpty(draft.RaceId);
            numbers.Add(Number("Hit points", hasClass ? sheet.HitPoints.ToString() : "\u2014"));
            numbers.Add(Number("Armor Class", sheet.ArmorClass.ToString()));
            numbers.Add(Number("Speed", hasRace ? sheet.Speed + " ft" : "\u2014"));
            summary.Add(numbers);
            var abilities = Ui.Box("summary__line");
            foreach (var a in sheet.Abilities)
            {
                var box = Number(a.Name, a.Score?.ToString() ?? "\u2014");
                box.Add(Ui.Text(a.Score.HasValue ? Ui.Signed(a.Modifier) : "", "muted", "summary__modifier"));
                abilities.Add(box);
            }
            summary.Add(abilities);
        }

        static VisualElement Number(string name, string value)
        {
            var box = Ui.Box("summary__box");
            box.Add(Ui.Text(name, "summary__name"));
            box.Add(Ui.Text(value, "summary__value"));
            return box;
        }

        void RefreshFooter()
        {
            int index = IndexOf(current);
            bool last = index == steps.Count - 1;
            back.SetEnabled(index > 0);
            next.text = last ? "Finish" : "Next: " + NameOf(steps[index + 1]);
            next.SetEnabled(!last || (issues.Count == 0 && rulesError == null));

            var here = last ? issues : issues.Where(i => i.Step == current).ToList();
            footerNote.EnableInClassList("bad", rulesError != null);
            footerNote.text = rulesError != null ? "The rules could not be checked: " + rulesError
                : here.Count == 0 ? (last ? "Everything is chosen." : "")
                : (last ? "Before you can finish: " : "Still to do here: ") + string.Join("; ", here.Take(2).Select(i => Trim(i.Message))) +
                  (here.Count > 2 ? "; and " + (here.Count - 2) + " more" : "");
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
