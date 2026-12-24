using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>Small building blocks shared by the slides. Buttons get a stable name so focus can return after a rebuild.</summary>
    internal static class SlideUi
    {
        static StyleSheet styles;
        /// <summary>Slides.uss, or null when it is missing.</summary>
        public static StyleSheet Styles =>
            styles != null ? styles : styles = Resources.Load<StyleSheet>("CharacterBuilder/Slides");

        // ---------- Text ----------
        public static string Signed(int n) => n < 0 ? "−" + -n : "+" + n;

        /// <summary>"12 gp 5 sp".</summary>
        public static string Coins(long copper)
        {
            if (copper < 0) return "−" + Coins(-copper);
            var parts = new List<string>();
            if (copper >= 100) parts.Add(copper / 100 + " gp");
            if (copper / 10 % 10 > 0) parts.Add(copper / 10 % 10 + " sp");
            if (copper % 10 > 0) parts.Add(copper % 10 + " cp");
            return parts.Count == 0 ? "0 gp" : string.Join(" ", parts);
        }

        public static string Name(Compendium data, string id) => data.Find(id)?.Name ?? id ?? "";

        public static string AbilityName(Compendium data, string id) =>
            data.TryGet<Ability>(id, out var a) ? a.FullName ?? a.Name : id ?? "";

        public static string Names(Compendium data, IEnumerable<string> ids) =>
            ids == null ? "" : string.Join(", ", ids.Select(id => Name(data, id)));

        public static string StepName(BuilderStep step)
        {
            switch (step)
            {
                case BuilderStep.Class: return "Class";
                case BuilderStep.Abilities: return "Abilities";
                case BuilderStep.Background: return "Background";
                case BuilderStep.Equipment: return "Equipment";
                case BuilderStep.Spells: return "Spells";
                case BuilderStep.Bio: return "Bio";
                case BuilderStep.Review: return "Review";
                default: return "Race";
            }
        }

        // ---------- Elements ----------
        public static VisualElement Box(VisualElement parent, params string[] classes)
        {
            var e = new VisualElement();
            foreach (string c in classes) e.AddToClassList(c);
            parent.Add(e);
            return e;
        }

        /// <summary>A wrapping label that shows its text literally and lets the pointer through.</summary>
        public static Label Text(VisualElement parent, string text, params string[] classes)
        {
            var label = new Label { enableRichText = false, pickingMode = PickingMode.Ignore };
            label.text = text ?? "";
            label.AddToClassList("slide-text");
            foreach (string c in classes) label.AddToClassList(c);
            parent.Add(label);
            return label;
        }

        public static Button Button(VisualElement parent, string name, string text, Action click, params string[] classes)
        {
            var button = new Button { name = name, enableRichText = false };
            button.text = text ?? "";
            if (click != null) button.clicked += click;
            foreach (string c in classes) button.AddToClassList(c);
            parent.Add(button);
            return button;
        }

        /// <summary>A tab or short option: a chip with the selected mark.</summary>
        public static Button Chip(VisualElement parent, string name, string text, bool selected, Action click)
        {
            var chip = Button(parent, name, "", click, "chip", "slide-chip");
            Mark(chip, selected);
            Text(chip, text, "slide-chip-label");
            SetSelected(chip, selected);
            return chip;
        }

        /// <summary>Change a chip's state without rebuilding it.</summary>
        public static void SetSelected(Button chip, bool selected)
        {
            chip.EnableInClassList("chip--selected", selected);
            chip.Q(className: "slide-mark")?.EnableInClassList("slide-mark--on", selected);
        }

        /// <summary>A card: mark, title, lines of text, and why it is blocked.</summary>
        public static Button Card(VisualElement parent, string name, string title, string body, bool selected, string blocked, Action click)
        {
            var card = Button(parent, name, "", click, "card", "slide-card");
            card.EnableInClassList("card--selected", selected);
            card.EnableInClassList("card--blocked", blocked != null);
            var head = Box(card, "slide-card-head");
            head.pickingMode = PickingMode.Ignore;
            Mark(head, selected);
            Text(head, title, "slide-card-title");
            if (!string.IsNullOrEmpty(body)) Text(card, body, "muted", "slide-small");
            if (blocked != null) Text(card, blocked, "bad", "slide-small");
            return card;
        }

        /// <summary>An outlined box; with a tick drawn from two borders when on.</summary>
        public static void Mark(VisualElement parent, bool on)
        {
            var mark = Box(parent, "slide-mark");
            mark.pickingMode = PickingMode.Ignore;
            mark.EnableInClassList("slide-mark--on", on);
            Box(mark, "slide-tick").pickingMode = PickingMode.Ignore;
        }

        public static VisualElement Heading(VisualElement parent, string title, string tag = null, string tagClass = null)
        {
            var row = Box(parent, "slide-heading");
            Text(row, title, "h2");
            if (tag != null)
            {
                var label = Text(row, tag, "tag");
                if (tagClass != null) label.AddToClassList(tagClass);
            }
            return row;
        }

        /// <summary>Hovering or focusing shows the entry in the detail panel.</summary>
        public static void Detail(VisualElement element, string refId, BuilderContext context)
        {
            if (string.IsNullOrEmpty(refId)) return;
            element.RegisterCallback<PointerEnterEvent>(_ => context.ShowDetail?.Invoke(refId));
            element.RegisterCallback<FocusInEvent>(_ => context.ShowDetail?.Invoke(refId));
        }

        /// <summary>A labelled row of small buttons that open entries in the detail panel. Nothing when the list is empty.</summary>
        public static void Links(VisualElement parent, string title, IEnumerable<string> ids, BuilderContext context)
        {
            var list = ids?.Where(id => id != null).Distinct().ToList();
            if (list == null || list.Count == 0) return;
            var row = Box(parent, "slide-links");
            Text(row, title, "muted", "slide-links-title");
            foreach (string id in list)
            {
                var link = Button(row, "s:link:" + title + ":" + id, Name(context.Rules.Data, id),
                    () => context.ShowDetail?.Invoke(id), "btn", "btn--quiet", "btn--small", "slide-link");
                Detail(link, id, context);
            }
        }

        /// <summary>"Speed   30 feet" on one line.</summary>
        public static void Fact(VisualElement parent, string label, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var row = Box(parent, "slide-fact");
            Text(row, label, "muted", "slide-fact-label");
            Text(row, value, "body", "slide-fact-value");
        }

        public static void Confirm(VisualElement parent, string message, string yes, Action onYes, string no, Action onNo)
        {
            var box = Box(parent, "slide-confirm");
            Text(box, message, "body", "slide-grow");
            Button(box, "s:confirm-no", no, onNo, "btn", "btn--quiet", "btn--small");
            Button(box, "s:confirm-yes", yes, onYes, "btn", "btn--primary", "btn--small");
        }

        public static TextField Search(string placeholder, string value, Action<string> changed)
        {
            var field = new TextField { name = "s:search" };
            field.AddToClassList("field");
            field.AddToClassList("slide-input");
            field.AddToClassList("slide-search");
            field.textEdition.placeholder = placeholder;
            field.SetValueWithoutNotify(value ?? "");
            field.RegisterValueChangedCallback(e => changed(e.newValue ?? ""));
            return field;
        }

        public static bool Matches(string search, params string[] texts)
        {
            search = search?.Trim();
            return string.IsNullOrEmpty(search) ||
                texts.Any(t => t != null && t.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        // ---------- Scrolling ----------
        /// <summary>
        /// Remember a list's scroll position across rebuilds. A new ScrollView has no size yet, so the old position is
        /// put back after its first layout, and nothing is stored before that.
        /// </summary>
        public static void KeepScroll(ScrollView view, float start, Action<float> store)
        {
            bool restored = start <= 0;
            bool waiting = false;
            view.verticalScroller.valueChanged += v => { if (restored) store(v); };
            if (restored) return;
            view.contentContainer.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (restored || waiting || !HasSize(view.contentContainer) || !HasSize(view.contentViewport)) return;
                waiting = true;
                view.scrollOffset = new Vector2(0, start);
                // The scroller's own range is updated by the same event, maybe after this callback: set it once more.
                view.schedule.Execute(() => { view.scrollOffset = new Vector2(0, start); restored = true; });
            });
        }

        /// <summary>Tabbing to a row outside the view scrolls to it; a click never moves the list under the pointer.</summary>
        public static void ScrollToFocus(ScrollView view)
        {
            bool pointer = false;
            view.RegisterCallback<PointerDownEvent>(_ =>
            {
                pointer = true;
                view.schedule.Execute(() => pointer = false);
            }, TrickleDown.TrickleDown);
            view.contentContainer.RegisterCallback<FocusInEvent>(e =>
            {
                if (!pointer && e.target is VisualElement target && HasSize(target) && HasSize(view.contentViewport)
                    && view.contentContainer.Contains(target)) view.ScrollTo(target);
            });
        }

        /// <summary>False before the first layout too (sizes are NaN then).</summary>
        static bool HasSize(VisualElement e) => e.layout.height > 0;
    }
}
