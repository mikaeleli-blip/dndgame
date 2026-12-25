using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// Base of the slides made for the stained-glass frame. Implement Title, Intro and Fill (the parchment, Kit.Width wide);
    /// override Wide and FillGlass when the glass shows more than the title. AddSlots draws every choice of a step.
    /// </summary>
    internal abstract class LegendSlide : SlideBase, ILegendSlide
    {
        public virtual bool Wide => true;

        public void BuildStage(VisualElement stage, BuilderContext context)
        {
            Use(context);
            FillGlass(context.Stage);
        }

        /// <summary>The part on the glass, placed in sheet units (LegendFrame.Place, Kit.Art.Picture).</summary>
        protected virtual void FillGlass(VisualElement glass) => TitleOnGlass(Context, Title, Intro);

        /// <summary>Title and intro at the top left, over the class's window: for slides with the wide parchment.</summary>
        public static void TitleOnGlass(BuilderContext context, string title, string intro)
        {
            var kit = context.Kit;
            var glass = context.Stage;
            glass.Add(kit.Art.Picture(150, 246, 330, 658, kit.Look.ClassArt("window")));
            var name = LegendFrame.Text(title, "big-title", 46, 70, 530, 120);
            name.style.fontSize = LegendText.Fit(LegendText.Black, title, 510, 96, 40);
            glass.Add(name);
            var line = LegendFrame.Place(Ui.Text(intro, "glass-text"), 50, 184, 500, 60);
            line.pickingMode = PickingMode.Ignore;
            glass.Add(line);
        }
    }
}
