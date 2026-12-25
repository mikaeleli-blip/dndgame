using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// A canvas of exactly 1920x1080 units, scaled as a whole to fit the view. What does not fit that shape is background:
    /// room at both sides in a wider window, room below in a taller one, where the Bottom layer moves down into it. The
    /// sheet fills it with mirrored glass and parchment and a deeper sea; other screens draw their own (see LegendFrame).
    /// </summary>
    public sealed class LegendStage : VisualElement
    {
        public const float Width = 1920, Height = 1080;
        const float WingWidth = 780, WingHeight = 900;

        /// <summary>Everything is placed in here, in sheet units from the top left.</summary>
        public readonly VisualElement Canvas = Layer();
        /// <summary>For what belongs to the lower edge: name, hit points, Armor Class.</summary>
        public readonly VisualElement Bottom = Layer();

        /// <summary>Called with the room at each side and below, in sheet units, whenever the window changes.</summary>
        readonly Action<float, float> fitted;

        /// <summary>The visible part of the canvas, in sheet units.</summary>
        public Rect Visible { get; private set; } = new Rect(0, 0, Width, Height);

        public LegendStage(Action<float, float> fitted)
        {
            this.fitted = fitted;
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            style.overflow = Overflow.Hidden;
            Canvas.style.transformOrigin = new TransformOrigin(0, 0);
            Add(Canvas);
            RegisterCallback<GeometryChangedEvent>(e => { if (e.target == this) Fit(layout.width, layout.height); });
        }

        /// <summary>The stage of the character sheet.</summary>
        public static LegendStage Sheet(LegendArt art, VisualElement scene)
        {
            // One unit of overlap hides the seams.
            var backLeft = Mirror(art.Picture(1 - Width, 0, Width, Height, "sheet_bg"), true);
            var backRight = Mirror(art.Picture(Width - 1, 0, Width, Height, "sheet_bg"), true);
            var backBelow = Mirror(art.Picture(0, Height - 1, Width, Height, "sheet_bg"), false);
            var wingLeft = Mirror(art.Picture(1 - WingWidth, 0, WingWidth, WingHeight, "wing_l"), true);
            var wingRight = Mirror(art.Picture(Width - 1, 0, WingWidth, WingHeight, "wing_r"), true);
            var stage = new LegendStage((side, below) =>
            {
                Show(backLeft, side); Show(backRight, side); Show(wingLeft, side); Show(wingRight, side); Show(backBelow, below);
            });
            foreach (var e in new[] { backLeft, backRight, backBelow, art.Picture(0, 0, Width, Height, "sheet_bg"), scene, wingLeft, wingRight,
                art.Picture(0, 0, WingWidth, WingHeight, "wing_l"), art.Picture(Width - WingWidth, 0, WingWidth, WingHeight, "wing_r") })
                stage.Canvas.Add(e);
            return stage;
        }

        /// <summary>A transparent layer over the whole canvas.</summary>
        public static VisualElement Layer()
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute;
            e.style.left = 0;
            e.style.top = 0;
            e.style.width = Width;
            e.style.height = Height;
            return e;
        }

        /// <summary>Turned over, and hidden until Show finds that there is room for it.</summary>
        public static VisualElement Mirror(VisualElement e, bool sideways)
        {
            e.style.scale = new Scale(sideways ? new Vector2(-1, 1) : new Vector2(1, -1));
            e.style.display = DisplayStyle.None;
            return e;
        }

        public void Fit(float width, float height)
        {
            if (!(width > 0) || !(height > 0)) return; // NaN before the first layout
            float scale = Mathf.Min(width / Width, height / Height), side = (width / scale - Width) / 2, below = height / scale - Height;
            Visible = new Rect(-side, 0, width / scale, height / scale);
            Canvas.style.translate = new Translate(side * scale, 0);
            Canvas.style.scale = new Scale(new Vector2(scale, scale));
            fitted?.Invoke(side, below);
            Bottom.style.translate = new Translate(0, Mathf.Min(below * 0.45f, 160));
        }

        public static void Show(VisualElement e, float room) => e.style.display = room > 0.5f ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
