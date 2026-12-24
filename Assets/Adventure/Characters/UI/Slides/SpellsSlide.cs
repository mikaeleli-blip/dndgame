using System.Linq;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class SpellsSlide : SlideBase
    {
        public override string Title => "Spells";
        public override string Intro => "Choose your cantrips and level 1 spells.";

        protected override void Fill(VisualElement root)
        {
            if (Draft.ClassId == null)
            {
                SlideUi.Text(root, "Choose a class first.", "muted", "slide-hint");
                SlideUi.Button(root, "s:goto-class", "Go to class", () => Context.GoTo(BuilderStep.Class), "btn", "slide-start");
                return;
            }

            var casting = Rules.Compute(Draft)?.Spellcasting;
            if (casting != null)
            {
                SlideUi.Fact(root, "Spellcasting", casting.AbilityName + " · save DC " + casting.SaveDc + " · attack " + SlideUi.Signed(casting.AttackBonus));
                if (casting.Slots != null && casting.Slots.Length > 1 && casting.Slots[1] > 0)
                    SlideUi.Fact(root, casting.PactMagic ? "Pact Magic slots" : "Spell slots", casting.Slots[1] + " at level 1");
                var fixedSpells = casting.Spells.Where(s => !string.IsNullOrEmpty(s.Note)).ToList();
                foreach (string note in fixedSpells.Select(s => s.Note).Distinct())
                    SlideUi.Links(root, note, fixedSpells.Where(s => s.Note == note).Select(s => s.Id), Context);
            }

            var slots = Rules.Slots(Draft, BuilderStep.Spells);
            if (slots == null || slots.Count == 0)
                SlideUi.Text(root, "This class has no spells to choose at level 1.", "muted", "slide-hint");
            else AddSlots(root, BuilderStep.Spells);
        }
    }
}
