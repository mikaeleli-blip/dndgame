using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// A ring that fills clockwise, for hit points. Children are laid out inside it (put the number there). Colours and
    /// width come from the style sheet: --arc-color, --arc-track-color, --arc-width, --arc-tick-color.
    /// </summary>
    public sealed class RadialArc : VisualElement
    {
        static readonly CustomStyleProperty<Color> ColorProperty = new CustomStyleProperty<Color>("--arc-color");
        static readonly CustomStyleProperty<Color> TrackProperty = new CustomStyleProperty<Color>("--arc-track-color");
        static readonly CustomStyleProperty<Color> TickProperty = new CustomStyleProperty<Color>("--arc-tick-color");
        static readonly CustomStyleProperty<float> WidthProperty = new CustomStyleProperty<float>("--arc-width");

        readonly float start, sweep;
        Color color = new Color32(196, 62, 52, 255), track = new Color32(0, 0, 0, 90), tick = new Color32(0, 0, 0, 140);
        float width = 10, shown;
        int segments;
        Tween tween;

        /// <summary>Angles in degrees, clockwise, 0 is three o'clock. The default is a full ring from twelve o'clock.</summary>
        public RadialArc(float start = -90, float sweep = 360)
        {
            this.start = start;
            this.sweep = Mathf.Clamp(sweep, 1, 360);
            AddToClassList("arc");
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnStyle);
        }

        /// <summary>0 to 1, the value being moved to.</summary>
        public float Value { get; private set; }

        /// <summary>Marks that divide the ring in this many equal parts; under 2 for none.</summary>
        public int Segments
        {
            get => segments;
            set { segments = value; MarkDirtyRepaint(); }
        }

        public void SetValue(float value, bool animate = true, float delay = 0)
        {
            Value = Mathf.Clamp01(value);
            tween?.Stop();
            float from = shown, to = Value;
            tween = Tween.Run(this, animate ? 0.6f : 0, t =>
            {
                shown = Mathf.Lerp(from, to, t);
                MarkDirtyRepaint();
            }, null, Ease.OutCubic, delay);
        }

        void OnStyle(CustomStyleResolvedEvent e)
        {
            if (e.customStyle.TryGetValue(ColorProperty, out var c)) color = c;
            if (e.customStyle.TryGetValue(TrackProperty, out c)) track = c;
            if (e.customStyle.TryGetValue(TickProperty, out c)) tick = c;
            if (e.customStyle.TryGetValue(WidthProperty, out float w)) width = Mathf.Max(1, w);
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            var area = new Rect(0, 0, layout.width, layout.height);
            float radius = Mathf.Min(area.width, area.height) / 2 - width / 2;
            if (!(radius > 0)) return; // also false for NaN, before the first layout
            var painter = context.painter2D;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Butt;
            Arc(painter, area.center, radius, track, 1);
            if (shown > 0) Arc(painter, area.center, radius, color, shown);
            if (segments < 2) return;
            painter.lineWidth = 2;
            painter.strokeColor = tick;
            int marks = sweep >= 360 ? segments : segments + 1; // an open arc is marked at both ends
            painter.BeginPath();
            for (int i = 0; i < marks; i++)
            {
                float angle = (start + sweep * i / segments) * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                painter.MoveTo(area.center + direction * (radius - width / 2));
                painter.LineTo(area.center + direction * (radius + width / 2));
            }
            painter.Stroke();
        }

        void Arc(Painter2D painter, Vector2 center, float radius, Color stroke, float part)
        {
            painter.strokeColor = stroke;
            painter.BeginPath();
            painter.Arc(center, radius, start, start + sweep * part);
            if (sweep * part >= 360) painter.ClosePath();
            painter.Stroke();
        }
    }
}
