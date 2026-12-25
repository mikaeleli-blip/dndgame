using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>A d20 seen from above, drawn in brass and glass, with its number.</summary>
    public sealed class DieFace : VisualElement
    {
        readonly Label number;
        readonly float size;
        Color glass = new Color32(24, 74, 104, 255), side = new Color32(14, 46, 70, 255), brass = new Color32(214, 154, 60, 255);

        public DieFace(float size)
        {
            this.size = size;
            pickingMode = PickingMode.Ignore;
            AddToClassList("die20");
            style.width = size;
            style.height = size;
            number = Ui.Text("", "die20__number");
            number.pickingMode = PickingMode.Ignore;
            number.style.fontSize = size * 0.36f;
            number.style.width = size;
            number.style.height = size;
            Add(number);
            generateVisualContent += Draw;
        }

        public void Show(int face, bool best = false, bool worst = false)
        {
            number.text = face.ToString();
            glass = best ? new Color32(46, 112, 60, 255) : worst ? new Color32(140, 36, 40, 255) : new Color32(24, 74, 104, 255);
            side = best ? new Color32(26, 74, 42, 255) : worst ? new Color32(92, 22, 30, 255) : new Color32(14, 46, 70, 255);
            MarkDirtyRepaint();
        }

        // The outline is a hexagon; the face in front a triangle, joined to its corners.
        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float half = size / 2, radius = size * 0.48f, inner = size * 0.33f;
            var centre = new Vector2(half, half);
            Vector2 At(float degrees, float r) => centre + new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad)) * r;
            p.strokeColor = brass;
            p.fillColor = side;
            p.lineWidth = Mathf.Max(1.5f, size * 0.025f);
            p.BeginPath();
            for (int i = 0; i < 6; i++) if (i == 0) p.MoveTo(At(-90, radius)); else p.LineTo(At(-90 + i * 60, radius));
            p.ClosePath();
            p.Fill();
            p.Stroke();
            p.fillColor = glass;
            p.BeginPath();
            p.MoveTo(At(-90, inner)); p.LineTo(At(30, inner)); p.LineTo(At(150, inner));
            p.ClosePath();
            p.Fill();
            p.Stroke();
            p.lineWidth = Mathf.Max(1, size * 0.016f);
            foreach (var (corner, points) in new[] { (-90f, new[] { -90f, -30f, -150f }), (30f, new[] { 30f, -30f, 90f }), (150f, new[] { 150f, 90f, -150f }) })
                foreach (float point in points)
                {
                    p.BeginPath();
                    p.MoveTo(At(corner, inner));
                    p.LineTo(At(point, radius));
                    p.Stroke();
                }
        }
    }
}
