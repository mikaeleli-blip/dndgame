using System.Linq;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class ClassSlide : SlideBase
    {
        public override string Title => "Class";
        public override string Intro => "Your class decides how you fight, what you are trained in and whether you cast spells.";

        protected override void Fill(VisualElement root)
        {
            var cards = SlideUi.Box(root, "slide-cards");
            foreach (var entry in Data.All<CharacterClass>())
            {
                string id = entry.Id;
                string die = "d" + entry.HitDie;
                string body = Rules.Summary(id) ?? "";
                if (body.IndexOf(die, System.StringComparison.OrdinalIgnoreCase) < 0)
                    body = "Hit die " + die + (body.Length > 0 ? " · " + body : "");
                var card = SlideUi.Card(cards, "s:class:" + id, entry.Name, body, Draft.ClassId == id, null, () =>
                {
                    Show(id);
                    if (Draft.ClassId == id) return;
                    Rules.SetClass(Draft, id);
                    Context.Changed();
                });
                SlideUi.Detail(card, id, Context);
            }
            if (!Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen))
            {
                SlideUi.Text(root, "Choose a class to see its features and choices.", "muted", "slide-hint");
                return;
            }

            var subclasses = Rules.SubclassesAtLevel1(chosen.Id);
            if (subclasses != null && subclasses.Count > 0)
            {
                string flavor = subclasses[0].SubclassFlavor;
                SlideUi.Heading(root, string.IsNullOrEmpty(flavor) ? "Subclass" : flavor,
                    Draft.SubclassId == null ? "Choose one" : null, "bad");
                var row = SlideUi.Box(root, "slide-cards");
                foreach (var subclass in subclasses)
                {
                    string id = subclass.Id;
                    var card = SlideUi.Card(row, "s:subclass:" + id, subclass.Name, Rules.Summary(id), Draft.SubclassId == id, null, () =>
                    {
                        Show(id);
                        if (Draft.SubclassId == id) return;
                        Rules.SetSubclass(Draft, id);
                        Context.Changed();
                    });
                    SlideUi.Detail(card, id, Context);
                }
            }

            SlideUi.Heading(root, "What you get");
            SlideUi.Fact(root, "Hit die", "d" + chosen.HitDie);
            SlideUi.Fact(root, "Saving throws", string.Join(", ", chosen.SavingThrows.Select(a => SlideUi.AbilityName(Data, a))));
            // Saving throws have a line of their own above.
            SlideUi.Fact(root, "Proficiencies", SlideUi.Names(Data, chosen.Proficiencies.Where(id =>
                !(Data.TryGet<Proficiency>(id, out var p) && Definition.KindOf(p.Reference) == "ability"))));
            var features = Data.Level(chosen.Id, 1)?.Features ?? Enumerable.Empty<string>();
            if (Draft.SubclassId != null)
                features = features.Concat(Data.Features
                    .Where(f => f.Subclass == Draft.SubclassId && f.Level == 1 && f.Parent == null).Select(f => f.Id));
            SlideUi.Links(root, "Features", features, Context);

            AddSlots(root, BuilderStep.Class);
        }
    }
}
