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
        public static Label H2(string text) => Text(text, "h2");
        public static Label Body(string text) => Text(text, "body");
        public static Label Muted(string text) => Text(text, "muted");

        // ---------- Boxes ----------
        public static VisualElement Box(params string[] classes) => With(new VisualElement(), classes);
        public static VisualElement Row(params VisualElement[] children) => Fill(Box("row"), children);

        public static ScrollView Scroll(params string[] classes)
        {
            var scroll = With(new ScrollView(ScrollViewMode.Vertical)
            {
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
                mouseWheelScrollSize = WheelStep,
            }, With("scroll", classes));
            // Seen in Unity 6000.6: after a rebuild the bar can stay although everything fits.
            scroll.schedule.Execute(() =>
            {
                float content = scroll.contentContainer.layout.height, room = scroll.contentViewport.layout.height;
                if (!(content > 0) || !(room > 0)) return;
                var wanted = content > room + 1 ? ScrollerVisibility.Auto : ScrollerVisibility.Hidden;
                if (scroll.verticalScrollerVisibility != wanted) scroll.verticalScrollerVisibility = wanted;
            }).Every(100);
            return scroll;
        }

        // ---------- Buttons ----------
        /// <summary>A .btn; add "btn--primary", "btn--quiet" or "btn--small".</summary>
        public static Button Button(string text, Action clicked, params string[] classes) =>
            With(new Button(clicked) { text = text, enableRichText = false }, With("btn", classes));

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
