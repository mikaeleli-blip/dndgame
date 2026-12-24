using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>The saved characters, last changed first.</summary>
    public sealed class CharacterListView : VisualElement
    {
        public Action<CharacterDraft> OpenSheet, Edit;
        public Action New, Close;

        readonly CharacterRules rules;
        readonly CharacterStore store;
        readonly VisualElement list;
        /// <summary>The character whose Delete was pressed and waits for a yes.</summary>
        string deleting;
        string problem;

        public CharacterListView(CharacterRules rules, CharacterStore store)
        {
            this.rules = rules;
            this.store = store;
            AddToClassList("page");

            var header = Ui.Box("header");
            header.Add(Ui.Text("Characters", "h1", "header__title"));
            header.Add(Ui.Box("spacer"));
            header.Add(Ui.Button("New character", () => New?.Invoke(), "btn--primary"));
            header.Add(Ui.Button("Close    F7", () => Close?.Invoke(), "btn--quiet"));
            Add(header);

            var scroll = Ui.Scroll("list");
            list = Ui.Box("list__content");
            scroll.Add(list);
            Add(scroll);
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
            if (problem != null) list.Add(Ui.Text(problem, "body", "bad", "list__note"));
            IReadOnlyList<CharacterDraft> characters = null;
            if (!Ui.Try(() => characters = store.List(), out var error))
            {
                list.Add(Ui.ErrorCard("The saved characters could not be read", error));
                return;
            }
            if (characters.Count == 0)
            {
                var empty = Ui.Box("card", "list__empty");
                empty.Add(Ui.H2("No characters yet"));
                empty.Add(Ui.Body("Make a level 1 character: choose a race, class, abilities, background and gear, one page at a time."));
                empty.Add(Ui.Row(Ui.Button("New character", () => New?.Invoke(), "btn--primary")));
                list.Add(empty);
            }
            foreach (var d in characters) list.Add(RowOf(d));

            var problems = store.Problems;
            if (problems.Count == 0) return;
            var note = Ui.Box("list__note");
            note.Add(Ui.Muted(problems.Count == 1 ? "One file could not be read and was left alone:" : problems.Count + " files could not be read and were left alone:"));
            foreach (var p in problems) note.Add(Ui.Muted(p));
            list.Add(note);
        }

        VisualElement RowOf(CharacterDraft d)
        {
            var row = Ui.Box("card", "character");
            var text = Ui.Box("character__text");
            var name = Ui.Box("character__name");
            name.Add(Ui.H2(NameOf(d)));
            if (!d.Complete) name.Add(Ui.Tag("Draft"));
            text.Add(name);
            text.Add(Ui.Body(Line(d)));
            text.Add(Ui.Muted("Changed " + When(d.UpdatedUtc)));
            row.Add(text);

            var actions = Ui.Box("character__actions");
            if (deleting == d.Id)
            {
                actions.Add(Ui.Text("Delete " + NameOf(d) + " for good?", "body", "character__question"));
                actions.Add(Ui.Button("Delete", () => Delete(d), "btn--danger"));
                actions.Add(Ui.Button("Keep", () => Ask(null)));
            }
            else
            {
                if (d.Complete)
                {
                    actions.Add(Ui.Button("Open", () => OpenSheet?.Invoke(d), "btn--primary"));
                    actions.Add(Ui.Button("Edit", () => Edit?.Invoke(d)));
                }
                else actions.Add(Ui.Button("Continue", () => Edit?.Invoke(d), "btn--primary"));
                actions.Add(Ui.Button("Duplicate", () => Duplicate(d)));
                actions.Add(Ui.Button("Delete", () => Ask(d.Id), "btn--quiet"));
            }
            row.Add(actions);
            return row;
        }

        void Ask(string id)
        {
            deleting = id;
            problem = null;
            Refresh();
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
