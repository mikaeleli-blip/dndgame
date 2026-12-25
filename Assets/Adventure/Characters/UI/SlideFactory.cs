using System;

namespace Adventure.Characters.UI
{
    /// <summary>Makes the slide object for a step. Keep the object while its slide is open: it holds the view state.</summary>
    public static class SlideFactory
    {
        public static IBuilderSlide Create(BuilderStep step)
        {
            switch (step)
            {
                case BuilderStep.Race: return new RaceSlide();
                case BuilderStep.Class: return new ClassSlide();
                case BuilderStep.Abilities: return new AbilitiesSlide();
                case BuilderStep.Background: return new BackgroundSlide();
                case BuilderStep.Equipment: return new EquipmentSlide();
                case BuilderStep.Levels: return new LevelsSlide();
                case BuilderStep.Spells: return new SpellsSlide();
                case BuilderStep.Bio: return new BioSlide();
                case BuilderStep.Review: return new ReviewSlide();
                default: throw new ArgumentOutOfRangeException(nameof(step), step, null);
            }
        }
    }
}
