using Adventure.Data;
using UnityEngine.UIElements;
using Background = Adventure.Data.Background;

namespace Adventure.Characters.UI
{
    internal sealed class BackgroundSlide : SlideBase
    {
        public override string Title => "Background";
        public override string Intro => "What you did before adventuring: extra proficiencies, some gear and a feature.";

        protected override void Fill(VisualElement root)
        {
            var cards = SlideUi.Box(root, "slide-cards");
            foreach (var background in Data.All<Background>())
            {
                string id = background.Id;
                string body = Rules.Summary(id);
                if (string.IsNullOrEmpty(body)) body = SlideUi.Names(Data, background.StartingProficiencies);
                var card = SlideUi.Card(cards, "s:background:" + id, background.Name, body, Draft.BackgroundId == id, null, () =>
                {
                    Show(id);
                    if (Draft.BackgroundId == id) return;
                    Rules.SetBackground(Draft, id);
                    Context.Changed();
                });
                SlideUi.Detail(card, id, Context);
            }
            if (!Data.TryGet<Background>(Draft.BackgroundId, out var chosen))
            {
                SlideUi.Text(root, "Choose a background to see its feature and choices.", "muted", "slide-hint");
                return;
            }

            SlideUi.Heading(root, "What you get");
            SlideUi.Fact(root, "Proficiencies", SlideUi.Names(Data, chosen.StartingProficiencies));
            if (chosen.Feature != null)
            {
                SlideUi.Heading(root, chosen.Feature.Name ?? "Feature", "Feature");
                foreach (string paragraph in chosen.Feature.Description) SlideUi.Text(root, paragraph, "body", "slide-paragraph");
            }

            AddSlots(root, BuilderStep.Background);
            SlideUi.Text(root, "You can write your own personality, ideals, bonds and flaws on the Bio slide.", "muted", "slide-hint");
        }
    }
}
