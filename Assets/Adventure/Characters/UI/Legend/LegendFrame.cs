using System;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The room the builder and the character list stand in: a wall of teal glass, the sill, a dark floor, and a parchment at
    /// the right for the builder. The view adds its own layers to Stage.Canvas, Tips last. Pictures: art_src/builder.py.
    /// </summary>
    public sealed class LegendFrame
    {
        const float ParchmentHeight = 928, LowHeight = 960, NarrowX = 1136, WideX = 560, SillY = 902, SillHeight = 44;

        public readonly LegendStage Stage;
        public readonly LegendTips Tips;

        readonly VisualElement narrow, wide, low, narrowSide, wideSide, lowSide;
        readonly Action sides;
        LegendParchment shown;

        public LegendFrame(LegendArt art, bool parchment = true)
        {
            var left = LegendStage.Mirror(art.Picture(1 - LegendStage.Width, 0, LegendStage.Width, LegendStage.Height, "builder_bg"), true);
            var right = LegendStage.Mirror(art.Picture(LegendStage.Width - 1, 0, LegendStage.Width, LegendStage.Height, "builder_bg"), true);
            var floor = Place(Ui.Box("frame-floor"), 0, LegendStage.Height - 1, LegendStage.Width, 10);
            floor.pickingMode = PickingMode.Ignore;
            var sill = art.Picture(0, SillY, LegendStage.Width, SillHeight, "sill");
            float room = 0;
            void Sides()
            {
                LegendStage.Show(narrowSide, shown == LegendParchment.Side ? room : 0);
                LegendStage.Show(wideSide, shown == LegendParchment.Wide ? room : 0);
                LegendStage.Show(lowSide, shown == LegendParchment.Low ? room : 0);
            }
            if (parchment)
            {
                narrow = art.Picture(NarrowX, 0, LegendStage.Width - NarrowX, ParchmentHeight, "parchment");
                wide = art.Picture(WideX, 0, LegendStage.Width - WideX, ParchmentHeight, "parchment_wide");
                narrowSide = LegendStage.Mirror(art.Picture(LegendStage.Width - 1, 0, LegendStage.Width - NarrowX, ParchmentHeight, "parchment"), true);
                wideSide = LegendStage.Mirror(art.Picture(LegendStage.Width - 1, 0, LegendStage.Width - WideX, ParchmentHeight, "parchment_wide"), true);
                low = art.Picture(WideX, 0, LegendStage.Width - WideX, LowHeight, "parchment_low"); // begins at y 336
                lowSide = LegendStage.Mirror(art.Picture(LegendStage.Width - 1, 0, LegendStage.Width - WideX, LowHeight, "parchment_low"), true);
            }
            Stage = new LegendStage((side, below) =>
            {
                LegendStage.Show(left, side);
                LegendStage.Show(right, side);
                LegendStage.Show(floor, below);
                floor.style.left = -side;
                floor.style.width = LegendStage.Width + 2 * side;
                floor.style.height = below + 2;
                sill.style.left = -side; // the same all along, so it can be stretched
                sill.style.width = LegendStage.Width + 2 * side;
                room = side;
                if (parchment) Sides();
            });
            Tips = new LegendTips(Stage) { WingLeft = -10000 };
            foreach (var e in new[] { left, right, floor, art.Picture(0, 0, LegendStage.Width, LegendStage.Height, "builder_bg"), narrowSide, wideSide, lowSide, narrow, wide, low, sill })
                if (e != null) Stage.Canvas.Add(e);
            if (parchment)
            {
                sides = Sides;
                SetParchment(false);
            }
        }

        /// <summary>shown: false for a slide that brings its own.</summary>
        public void SetParchment(bool toWide, bool shown = true) => SetParchment(!shown ? LegendParchment.None : toWide ? LegendParchment.Wide : LegendParchment.Side);

        public void SetParchment(LegendParchment to)
        {
            shown = to;
            LegendStage.Show(narrow, to == LegendParchment.Side ? 1 : 0);
            LegendStage.Show(wide, to == LegendParchment.Wide ? 1 : 0);
            LegendStage.Show(low, to == LegendParchment.Low ? 1 : 0);
            // Tips of what is on the parchment open on the glass, so that they do not cover the choices.
            Tips.WingRight = to != LegendParchment.Side ? 640 : 1440;
            Tips.WingLeft = -10000;
            Tips.WingBottom = 800;
            sides?.Invoke();
        }

        // ---------- Placing ----------
        public static T Place<T>(T e, float x, float y, float width, float height) where T : VisualElement
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = width;
            e.style.height = height;
            return e;
        }

        /// <summary>A line of text at a fixed place that lets the pointer through; cut with an ellipsis when it is too long.</summary>
        public static Label Text(string text, string ussClass, float x, float y, float width, float height)
        {
            var label = Place(Ui.Text(text, ussClass), x, y, width, height);
            label.pickingMode = PickingMode.Ignore;
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            return label;
        }
    }
}
