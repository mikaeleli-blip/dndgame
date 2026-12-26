using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>What a tip says. The text is only asked for when the tip is shown.</summary>
    public sealed class TipText
    {
        public string Title, Summary;
        /// <summary>The compendium id whose picture is shown large. Without a picture the tip has words only.</summary>
        public string Icon;
        public Func<IEnumerable<string>> Text;
        /// <summary>On something to choose the left click chooses, so there the right button keeps the tip open.</summary>
        public bool Choice;
        /// <summary>What the left click does ("Click to roll"), always shown. May be null.</summary>
        public string Hint;
    }

    /// <summary>
    /// Shows a dark glass panel beside an element while the pointer or the keyboard is on it. A click or Enter pins it: then
    /// it stays, and long text can be scrolled. A click elsewhere, or Esc, closes it.
    /// </summary>
    public sealed class LegendTip : Manipulator
    {
        readonly LegendTips tips;
        readonly TipText text;

        public LegendTip(LegendTips tips, TipText text) { this.tips = tips; this.text = text; }

        protected override void RegisterCallbacksOnTarget()
        {
            target.focusable |= !text.Choice;
            if (!text.Choice) target.AddToClassList("hot");
            target.RegisterCallback<PointerDownEvent>(OnDown);
            target.RegisterCallback<PointerEnterEvent>(OnEnter);
            target.RegisterCallback<PointerLeaveEvent>(OnLeave);
            target.RegisterCallback<FocusInEvent>(OnFocusIn);
            target.RegisterCallback<FocusOutEvent>(OnFocusOut);
            target.RegisterCallback<ClickEvent>(OnClick);
            target.RegisterCallback<NavigationSubmitEvent>(OnSubmit);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnDown);
            target.UnregisterCallback<PointerEnterEvent>(OnEnter);
            target.UnregisterCallback<PointerLeaveEvent>(OnLeave);
            target.UnregisterCallback<FocusInEvent>(OnFocusIn);
            target.UnregisterCallback<FocusOutEvent>(OnFocusOut);
            target.UnregisterCallback<ClickEvent>(OnClick);
            target.UnregisterCallback<NavigationSubmitEvent>(OnSubmit);
        }

        void OnEnter(PointerEnterEvent e) { if (!tips.Still) tips.Request(target, text); }
        void OnLeave(PointerLeaveEvent e) => tips.Release(target);
        void OnFocusIn(FocusInEvent e) { if (KeyboardFocus.Active) tips.Request(target, text); }
        void OnFocusOut(FocusOutEvent e) => tips.Release(target);
        void OnDown(PointerDownEvent e) { if (text.Choice && e.button == 1) { tips.Pin(target, text); e.StopPropagation(); } }
        void OnClick(ClickEvent e) { if (!text.Choice) tips.Pin(target, text); }
        void OnSubmit(NavigationSubmitEvent e)
        {
            if (text.Choice) return;
            tips.Pin(target, text);
            e.StopPropagation();
        }
    }

    /// <summary>The layer the tips are drawn in: the last child of the canvas, so they scale with the sheet.</summary>
    public sealed class LegendTips : VisualElement
    {
        const float Gap = 10, Margin = 14, LongestText = 430;
        const long Delay = 300, NextDelay = 40;

        readonly LegendStage stage;
        readonly VisualElement bubble = Ui.Box("glass"), body = new VisualElement();
        readonly Label title = Ui.Text("", "glass__title"), summary = Ui.Text("", "glass__summary"), hint = Ui.Text("", "glass__hint");
        readonly VisualElement head = Ui.Box("glass__head"), words = Ui.Box("glass__words"), icon = Ui.Box("glass__icon");
        readonly ScrollView scroll;
        readonly IVisualElementScheduledItem opening, fitting;
        int fits;
        VisualElement anchor, wantedAnchor, watched;
        TipText wanted;
        Tween fade;
        string longHint;

        static string Join(string first, string second) => first == null ? second : first + "\n" + second;

        public bool Pinned { get; private set; }

        /// <summary>
        /// Elements that are built again under a resting pointer say that it has entered them, which must not open a tip over
        /// the card of the click. Call WaitForMove after building; true until the pointer has moved.
        /// </summary>
        public bool Still => still && Input.mousePosition == resting;
        bool still;
        Vector3 resting;
        public void WaitForMove() { still = true; resting = Input.mousePosition; }

        public LegendTips(LegendStage stage)
        {
            this.stage = stage;
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            scroll = Ui.Scroll("glass__scroll");
            // As high as the text, up to a limit; a scroll view does not take the height of its content by itself.
            body.style.flexShrink = 0;
            body.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            fitting = schedule.Execute(() =>
            {
                Fit();
                Place(); // right after a page was built its elements may not have their places yet
                if (++fits < 4) fitting.ExecuteLater(60);
            });
            fitting.Pause();
            scroll.Add(body);
            words.Add(title);
            words.Add(summary);
            head.Add(icon);
            head.Add(words);
            bubble.Add(head);
            bubble.Add(scroll);
            bubble.Add(hint);
            bubble.style.display = DisplayStyle.None;
            bubble.pickingMode = PickingMode.Ignore;
            bubble.RegisterCallback<GeometryChangedEvent>(e => { if (e.target == bubble) Place(); });
            Add(bubble);
            opening = schedule.Execute(Open);
            opening.Pause();
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                watched = stage.hierarchy.parent;
                watched?.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
                watched?.RegisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                watched?.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
                watched?.UnregisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
                watched = null;
                Hide();
            });
        }

        bool Inside(EventBase e) => e.target is VisualElement v && (v == bubble || bubble.Contains(v));
        void OnPointerDown(PointerDownEvent e)
        {
            // On the anchor itself the click that follows pins or closes it.
            if (!Inside(e) && !(anchor != null && e.target is VisualElement v && (v == anchor || anchor.Contains(v)))) Hide();
        }
        void OnWheel(WheelEvent e) { if (!Inside(e)) Hide(); }

        public void Request(VisualElement at, TipText text)
        {
            if (Pinned || at == anchor) return;
            bool warm = anchor != null;
            wantedAnchor = at;
            wanted = text;
            opening.ExecuteLater(warm ? NextDelay : Delay);
        }

        public void Release(VisualElement at)
        {
            if (!Pinned && (at == anchor || at == wantedAnchor)) Hide();
        }

        public void Pin(VisualElement at, TipText text)
        {
            if (Pinned && at == anchor) { Hide(); return; }
            opening.Pause();
            wantedAnchor = at;
            wanted = text;
            Pinned = true;
            Open();
        }

        public void Hide()
        {
            opening.Pause();
            fitting.Pause();
            fade?.Stop();
            Pinned = false;
            anchor = wantedAnchor = null;
            wanted = null;
            bubble.style.display = DisplayStyle.None;
            body.Clear();
        }

        /// <summary>The height left from hiding is 0, and equal texts send no event: so it is also asked for after each opening.</summary>
        void Fit()
        {
            float h = body.layout.height;
            if (anchor != null && h > 0) scroll.style.height = Mathf.Min(h, LongestText);
        }

        void Open()
        {
            opening.Pause();
            if (wantedAnchor?.panel == null || wanted == null) { Hide(); return; }
            bool same = anchor == wantedAnchor;
            anchor = wantedAnchor;
            longHint = Join(wanted.Hint, wanted.Choice ? "Right-click to keep open and scroll" : "Click to keep open and scroll");
            hint.text = wanted.Hint ?? longHint;
            title.text = wanted.Title ?? "";
            var picture = wanted.Icon == null ? null : LegendArt.Find("Icons/" + wanted.Icon);
            icon.style.display = picture == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (picture != null) icon.style.backgroundImage = new StyleBackground(picture);
            body.Clear();
            var text = wanted.Text;
            string line = wanted.Summary;
            var lines = new List<string>();
            if (text != null && !Ui.Try(() => { foreach (var p in text()) if (!string.IsNullOrWhiteSpace(p)) lines.Add(p); }, out var error)) lines.Add(error);
            if (!string.IsNullOrEmpty(line))
            {
                // Some summaries are the beginning of the text: say it once.
                lines.RemoveAll(p => p == line);
                string start = line.TrimEnd('\u2026', '.', ' ');
                if (start.Length > 0 && lines.Exists(p => p.StartsWith(start, StringComparison.Ordinal))) line = null;
            }
            foreach (var p in lines) body.Add(Ui.Text(p, "glass__text"));
            summary.text = line ?? "";
            summary.style.display = string.IsNullOrEmpty(line) ? DisplayStyle.None : DisplayStyle.Flex;
            scroll.style.display = body.childCount == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            scroll.style.height = StyleKeyword.Null;
            scroll.scrollOffset = Vector2.zero;
            fits = 0;
            fitting.ExecuteLater(20);
            bubble.EnableInClassList("glass--pinned", Pinned);
            SetPicking(bubble, Pinned ? PickingMode.Position : PickingMode.Ignore);
            hint.style.display = wanted.Hint == null ? DisplayStyle.None : DisplayStyle.Flex;
            bubble.style.display = DisplayStyle.Flex;
            Place();
            fade?.Stop();
            if (same) bubble.style.opacity = 1;
            else fade = Tween.Run(bubble, 0.14f, t => bubble.style.opacity = t, null, Ease.Linear);
        }

        // An open tip must not take the pointer from the element that shows it.
        static void SetPicking(VisualElement e, PickingMode mode)
        {
            e.pickingMode = mode;
            foreach (var child in e.hierarchy.Children()) SetPicking(child, mode);
        }

        void Place()
        {
            if (anchor == null) return;
            if (anchor.panel == null) { Hide(); return; }
            float w = bubble.layout.width, h = bubble.layout.height;
            if (!(w > 0) || !(h > 0)) return;
            bool cut = !Pinned && body.layout.height > LongestText + 1;
            string wantedHint = cut ? longHint : wanted.Hint ?? "";
            if (hint.text != wantedHint || (wantedHint.Length > 0) == (hint.style.display == DisplayStyle.None))
            {
                hint.text = wantedHint;
                hint.style.display = wantedHint.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                return; // comes back with the new size
            }
            var at = Beside(this.WorldToLocal(anchor.worldBound), new Vector2(w, h), stage.Visible);
            bubble.style.left = at.x;
            bubble.style.top = at.y;
        }

        /// <summary>Anchors left of WingLeft and right of WingRight get their tip on the other side of that line, over the picture.</summary>
        public float WingLeft = 500, WingRight = 1436, WingBottom = 800;

        /// <summary>Over the scene for the wings; elsewhere above the anchor, else below, else beside it; always inside the bounds as far as it fits.</summary>
        Vector2 Beside(Rect anchor, Vector2 size, Rect bounds)
        {
            float left = bounds.xMin + Margin, top = bounds.yMin + Margin;
            float right = bounds.xMax - Margin - size.x, bottom = bounds.yMax - Margin - size.y;
            float x = anchor.center.x - size.x / 2, y = anchor.yMin - Gap - size.y;
            // Over the scene for the two wings, so that it does not cover the list the pointer is going through.
            bool leftWing = anchor.center.x < WingLeft, rightWing = anchor.center.x > WingRight;
            if (anchor.yMax < WingBottom && anchor.yMin > 70 && (leftWing || rightWing))
            {
                x = leftWing ? WingLeft : WingRight - size.x;
                y = anchor.yMin - 20;
            }
            else
            {
                if (y < top) y = anchor.yMax + Gap;
                if (y > bottom)
                {
                    x = anchor.xMax + Gap;
                    if (x > right) x = anchor.xMin - Gap - size.x;
                    y = anchor.center.y - size.y / 2;
                }
            }
            return new Vector2(Mathf.Max(left, Mathf.Min(x, right)), Mathf.Max(top, Mathf.Min(y, bottom)));
        }
    }
}
