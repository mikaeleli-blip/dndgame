using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>The saved characters as parchment cards on the glass wall, last changed first.</summary>
    public sealed class CharacterListView : VisualElement
    {
        const float CardWidth = 436, PictureHeight = 176, ContentWidth = 1832;

        public Action<CharacterDraft> OpenSheet, Edit;
        public Action New, Close;

        readonly CharacterRules rules;
        readonly CharacterStore store;
        readonly LegendFrame frame;
        readonly VisualElement list = new VisualElement();
        readonly Label count;
        LegendArt pictures;
        /// <summary>The character whose Delete was pressed and waits for a yes.</summary>
        string deleting;
        string problem;

        public CharacterListView(CharacterRules rules, CharacterStore store)
        {
            this.rules = rules;
            this.store = store;
            this.StretchToParentSize();
            AddToClassList("legend");
            AddToClassList("legend--none");
            Motion.Track(this);
            KeyboardFocus.Track(this);
            var art = new LegendArt(this);
            frame = new LegendFrame(art, false);
            Add(frame.Stage);
            var canvas = frame.Stage.Canvas;

            var title = LegendFrame.Text("Characters", "big-title", 46, 14, 620, 120);
            title.style.fontSize = 92;
            canvas.Add(title);
            count = LegendFrame.Text("", "kicker", 478, 56, 500, 50);
            canvas.Add(count);
            float width = LegendKit.PlaqueWidth("New character", true);
            canvas.Add(LegendFrame.Place(LegendKit.Plaque(art, "New character", "plaque plaque--next", () => New?.Invoke()), 1730 - width, 48, width, 56));
            canvas.Add(LegendFrame.Place(LegendKit.Plaque(art, "Close", "plaque", () => Close?.Invoke()), 1754, 55, 116, 42));

            var scroll = Ui.Scroll("wing-scroll", "list-scroll");
            LegendFrame.Place(scroll, 44, 146, ContentWidth + 28, 748);
            list.style.width = ContentWidth;
            scroll.Add(list);
            canvas.Add(scroll);
            canvas.Add(frame.Tips);
            Refresh();
        }

        /// <summary>Esc while a delete waits for its answer: keep the character. False when there was none.</summary>
        public bool CancelDelete()
        {
            if (deleting == null) return false;
            Ask(null);
            return true;
        }

        void Refresh() => Ui.Rebuild(list, Build);

        void Build()
        {
            // The pictures belong to this build of the list, so those of deleted characters are let go.
            var box = Ui.Box("cards");
            pictures = new LegendArt(box);
            list.Add(box);
            count.text = "";
            if (problem != null) list.Insert(0, Ui.Text(problem, "list-problem"));

            IReadOnlyList<CharacterDraft> characters = null;
            if (!Ui.Try(() => characters = store.List(), out var error))
            {
                var card = Panel(box, "The saved characters could not be read");
                card.Add(Ui.Text(error, "kit-text", "error"));
                return;
            }
            count.text = characters.Count == 0 ? "" : characters.Count == 1 ? "1 saved" : characters.Count + " saved";
            if (characters.Count == 0) Empty(box);
            foreach (var d in characters) box.Add(CardOf(d));

            var problems = store.Problems;
            if (problems.Count == 0) return;
            var note = Ui.Box("list-note");
            note.Add(Ui.Text(problems.Count == 1 ? "One file could not be read and was left alone:" : problems.Count + " files could not be read and were left alone:", "list-note__title"));
            foreach (var p in problems) note.Add(Ui.Text(p, "list-note__line"));
            list.Add(note);
        }

        static VisualElement Panel(VisualElement parent, string title)
        {
            var panel = Ui.Box("list-panel");
            panel.Add(Ui.Text(title, "list-panel__title"));
            parent.Add(panel);
            return panel;
        }

        void Empty(VisualElement box)
        {
            box.AddToClassList("cards--empty");
            var panel = Panel(box, "No characters yet");
            panel.Add(Ui.Text("Make a level 1 character: choose a race, class, abilities, background and gear, one window at a time.", "kit-text"));
            var button = LegendKit.Plaque(pictures, "New character", "plaque plaque--next", () => New?.Invoke());
            button.style.width = LegendKit.PlaqueWidth("New character", true);
            button.style.height = 56;
            button.AddToClassList("list-panel__button");
            panel.Add(button);
        }

        VisualElement CardOf(CharacterDraft d)
        {
            var look = LegendLook.Building(d);
            var card = Ui.Box("character-card", look.UssClass);
            card.style.width = CardWidth;
            Action open = d.Complete ? (Action)(() => OpenSheet?.Invoke(d)) : () => Edit?.Invoke(d);

            // The picture opens it too, for the mouse; the keyboard has the button below.
            var picture = pictures.Picture(0, 0, CardWidth - 6, PictureHeight, look.ClassArt("card"));
            picture.style.position = Position.Relative;
            picture.AddToClassList("character-card__picture");
            picture.pickingMode = PickingMode.Position;
            picture.RegisterCallback<ClickEvent>(_ => open());
            if (!d.Complete) picture.Add(Ui.Text("Draft", "character-card__draft"));
            card.Add(picture);

            var name = Ui.Text(NameOf(d), "character-card__name");
            name.style.fontSize = LegendText.Fit(LegendText.Heading, NameOf(d), CardWidth - 50, 34, 20);
            card.Add(name);
            card.Add(Ui.Text(Line(d), "character-card__line"));

            var actions = Ui.Box("character-card__actions");
            if (deleting == d.Id)
            {
                card.Add(Ui.Text("Delete this character for good?", "character-card__question"));
                Action(actions, d, "Delete", "plaque plaque--danger", () => Delete(d));
                Action(actions, d, "Keep", "plaque", () => Ask(null));
            }
            else
            {
                card.Add(Ui.Text("Changed " + When(d.UpdatedUtc), "character-card__date"));
                Action(actions, d, d.Complete ? "Open" : "Continue", "plaque plaque--gold", open);
                if (d.Complete) Action(actions, d, "Edit", "plaque", () => Edit?.Invoke(d));
                Action(actions, d, "Duplicate", "plaque plaque--text", () => Duplicate(d));
                Action(actions, d, "Delete", "plaque plaque--text", () => Ask(d.Id));
            }
            card.Add(actions);
            return card;
        }

        void Action(VisualElement parent, CharacterDraft d, string text, string classes, Action click)
        {
            var b = LegendKit.Plaque(pictures, text, classes, click);
            b.name = text + ":" + d.Id;
            b.style.width = LegendKit.PlaqueWidth(text) - (classes.Contains("--text") ? 24 : 0);
            b.style.height = 42;
            b.AddToClassList("character-card__button");
            parent.Add(b);
        }

        void Ask(string id)
        {
            string asked = id ?? deleting;
            deleting = id;
            problem = null;
            Refresh();
            // The safe answer gets the focus; afterwards it goes back to where the question came from.
            list.schedule.Execute(() => list.Q((id != null ? "Keep:" : "Delete:") + asked)?.Focus());
        }

        void Delete(CharacterDraft d)
        {
            deleting = null;
            problem = Ui.Try(() => store.Delete(d.Id), out var error) ? null : "Not deleted: " + error;
            Refresh();
        }

        void Duplicate(CharacterDraft d)
        {
            deleting = null;
            problem = Ui.Try(() => store.Save(store.Duplicate(d)), out var error) ? null : "Not duplicated: " + error;
            Refresh();
        }

        static string NameOf(CharacterDraft d) => string.IsNullOrWhiteSpace(d.Name) ? "Unnamed" : d.Name;

        string Line(CharacterDraft d)
        {
            var parts = new[] { d.SubraceId ?? d.RaceId, d.ClassId }.Select(id => rules.Data.Find(id)?.Name).Where(n => n != null).ToList();
            return parts.Count == 0 ? "Nothing chosen yet" : string.Join(" ", parts) + ", level " + d.Level;
        }

        static string When(string utc) =>
            DateTime.TryParse(utc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var time)
                ? time.ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture) : "at an unknown time";
    }
}
