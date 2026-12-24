using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>Small helpers for building UI Toolkit elements from code. The classes are in Builder.uss.</summary>
    public static class Ui
    {
        /// <summary>Pixels per wheel step (UI Toolkit's own runtime default is very slow).</summary>
        public const float WheelStep = 40;

        // ---------- Text ----------
        /// <summary>A label that shows the text as it is (no rich text tags: names and notes are the player's own words).</summary>
        public static Label Text(string text, params string[] classes) =>
            With(new Label(text ?? "") { enableRichText = false }, classes);
        public static Label H1(string text) => Text(text, "h1");
        public static Label H2(string text) => Text(text, "h2");
        public static Label Body(string text) => Text(text, "body");
        public static Label Muted(string text) => Text(text, "muted");
        public static Label Tag(string text, params string[] classes) => With(Text(text, "tag"), classes);

        public static void Paragraphs(VisualElement parent, IEnumerable<string> paragraphs)
        {
            if (paragraphs == null) return;
            foreach (var p in paragraphs)
                if (!string.IsNullOrWhiteSpace(p)) parent.Add(With(Body(p), "paragraph"));
        }

        // ---------- Boxes ----------
        public static VisualElement Box(params string[] classes) => With(new VisualElement(), classes);
        public static VisualElement Row(params VisualElement[] children) => Fill(Box("row"), children);
        public static VisualElement Col(params VisualElement[] children) => Fill(Box("col"), children);

        public static ScrollView Scroll(params string[] classes) => With(new ScrollView(ScrollViewMode.Vertical)
        {
            horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            mouseWheelScrollSize = WheelStep,
        }, With("scroll", classes));

        // ---------- Buttons ----------
        /// <summary>A .btn; add "btn--primary", "btn--quiet" or "btn--small".</summary>
        public static Button Button(string text, Action clicked, params string[] classes) =>
            With(new Button(clicked) { text = text, enableRichText = false }, With("btn", classes));

        /// <summary>A button without text of its own, to hold other elements (rows, cards). Works with the keyboard.</summary>
        public static Button Press(Action clicked, params string[] classes) => With(new Button(clicked), With("press", classes));

        /// <summary>A line that opens to show paragraphs; the text is only fetched when it is first opened.</summary>
        public static VisualElement Expander(string title, string note, Func<IEnumerable<string>> paragraphs)
        {
            var box = Box("expander");
            var mark = Text("+", "expander__mark");
            VisualElement content = null;
            var head = Press(() =>
            {
                if (content == null)
                {
                    content = Box("expander__content");
                    if (!Try(() => Paragraphs(content, paragraphs()), out var error)) content.Add(Text(error, "body", "bad"));
                    if (content.childCount == 0) content.Add(Muted("No description."));
                    box.Add(content);
                    mark.text = "\u2212";
                    return;
                }
                bool show = content.style.display == DisplayStyle.None;
                content.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                mark.text = show ? "\u2212" : "+";
            }, "expander__head");
            head.Add(Text(title, "expander__title"));
            if (!string.IsNullOrEmpty(note)) head.Add(Text(note, "muted", "expander__note"));
            head.Add(mark);
            box.Add(head);
            return box;
        }

        public static VisualElement ErrorCard(string title, string message)
        {
            var card = Box("card", "card--error");
            card.Add(Text(title, "h2", "bad"));
            card.Add(Body(message));
            card.Add(Muted("The full error is in the console."));
            return card;
        }

        // ---------- Classes ----------
        public static T With<T>(T element, params string[] classes) where T : VisualElement
        {
            foreach (var c in classes) element.AddToClassList(c);
            return element;
        }

        static string[] With(string first, string[] rest)
        {
            var all = new string[rest.Length + 1];
            all[0] = first;
            rest.CopyTo(all, 1);
            return all;
        }

        static VisualElement Fill(VisualElement parent, VisualElement[] children)
        {
            foreach (var child in children)
                if (child != null) parent.Add(child);
            return parent;
        }

        // ---------- Numbers ----------
        public static string Signed(int number) => number.ToString("+0;\u22120;+0");

        /// <summary>1234 copper → "12 gp, 3 sp, 4 cp".</summary>
        public static string Coins(long copper)
        {
            if (copper < 0) return "\u2212" + Coins(-copper);
            var parts = new List<string>();
            if (copper >= 100) parts.Add(copper / 100 + " gp");
            if (copper / 10 % 10 > 0) parts.Add(copper / 10 % 10 + " sp");
            if (copper % 10 > 0) parts.Add(copper % 10 + " cp");
            return parts.Count == 0 ? "0 gp" : string.Join(", ", parts);
        }

        // ---------- Errors ----------
        /// <summary>Run it; an exception is logged and returned as a message instead of thrown.</summary>
        public static bool Try(Action action, out string error)
        {
            try
            {
                action();
                error = null;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                error = e.Message;
                return false;
            }
        }

        // ---------- Focus ----------
        /// <summary>The element with keyboard focus, or null.</summary>
        public static VisualElement Focused(VisualElement anyInPanel) =>
            anyInPanel?.panel?.focusController?.focusedElement as VisualElement;

        public static bool IsInTextField(VisualElement element)
        {
            for (; element != null; element = element.hierarchy.parent)
                if (element.ClassListContains("unity-base-text-field")) return true;
            return false;
        }

        /// <summary>
        /// Empty the container and build it again; keyboard focus returns to the element in the same place, so stepping
        /// through options with Tab and Enter does not start from the top after every pick.
        /// </summary>
        public static void Rebuild(VisualElement container, Action build)
        {
            var focused = Focused(container);
            List<int> path = null;
            int cursor = 0;
            if (focused != null && focused != container && container.Contains(focused))
            {
                path = new List<int>();
                for (var e = focused; e != container; e = e.hierarchy.parent) path.Insert(0, e.hierarchy.parent.hierarchy.IndexOf(e));
                if (focused is TextField field) cursor = field.cursorIndex;
            }
            container.Clear();
            build();
            if (path == null) return;
            var type = focused.GetType();
            // Next frame: the old element's blur has gone through by then.
            container.schedule.Execute(() =>
            {
                if (Focused(container) != null) return;
                var e = container;
                foreach (int i in path)
                {
                    if (i >= e.hierarchy.childCount) return;
                    e = e.hierarchy[i];
                }
                if (e.GetType() != type) return;
                if (e is TextField field)
                {
                    field.selectAllOnFocus = false;
                    field.Focus();
                    field.SelectRange(cursor, cursor);
                }
                else e.Focus();
            });
        }
    }
}
