using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class RaceSlide : SlideBase
    {
        public override string Title => "Race";
        public override string Intro => "Your race sets your size and speed, and gives you traits, languages and ability bonuses.";

        protected override void Fill(VisualElement root)
        {
            var cards = SlideUi.Box(root, "slide-cards");
            foreach (var race in Data.All<Race>())
            {
                string id = race.Id;
                var card = SlideUi.Card(cards, "s:race:" + id, race.Name, Summary(race), Draft.RaceId == id, null, () =>
                {
                    Show(id);
                    if (Draft.RaceId == id) return;
                    Rules.SetRace(Draft, id);
                    Context.Changed();
                });
                SlideUi.Detail(card, id, Context);
            }
            if (!Data.TryGet<Race>(Draft.RaceId, out var chosen))
            {
                SlideUi.Text(root, "Choose a race to see its traits and choices.", "muted", "slide-hint");
                return;
            }

            var subraces = Rules.SubracesOf(chosen.Id);
            if (subraces != null && subraces.Count > 0)
            {
                bool missing = Draft.SubraceId == null;
                SlideUi.Heading(root, "Subrace", missing ? "Choose one" : null, "bad");
                var row = SlideUi.Box(root, "slide-cards");
                foreach (var subrace in subraces)
                {
                    string id = subrace.Id;
                    string body = Rules.Summary(id);
                    if (string.IsNullOrEmpty(body)) body = Bonuses(subrace.AbilityBonuses);
                    var card = SlideUi.Card(row, "s:subrace:" + id, subrace.Name, body, Draft.SubraceId == id, null, () =>
                    {
                        Show(id);
                        if (Draft.SubraceId == id) return;
                        Rules.SetSubrace(Draft, id);
                        Context.Changed();
                    });
                    SlideUi.Detail(card, id, Context);
                }
            }

            SlideUi.Heading(root, "What you get");
            var bonuses = new List<AbilityBonus>(chosen.AbilityBonuses);
            IEnumerable<string> traits = chosen.Traits;
            if (Data.TryGet<Subrace>(Draft.SubraceId, out var sub))
            {
                bonuses.AddRange(sub.AbilityBonuses);
                traits = traits.Concat(sub.RacialTraits);
            }
            SlideUi.Fact(root, "Ability bonuses", Bonuses(bonuses));
            SlideUi.Fact(root, "Size and speed", chosen.Size + ", " + chosen.Speed + " feet");
            SlideUi.Fact(root, "Languages", SlideUi.Names(Data, chosen.Languages));
            SlideUi.Links(root, "Traits", traits, Context);

            AddSlots(root, BuilderStep.Race);
        }

        string Summary(Race race)
        {
            string text = Rules.Summary(race.Id);
            return !string.IsNullOrEmpty(text) ? text : Bonuses(race.AbilityBonuses) + " · " + race.Size + " · " + race.Speed + " feet";
        }

        string Bonuses(IEnumerable<AbilityBonus> bonuses) =>
            string.Join(", ", bonuses.Select(b => SlideUi.AbilityName(Data, b.AbilityScore) + " " + SlideUi.Signed(b.Bonus)));
    }
}
