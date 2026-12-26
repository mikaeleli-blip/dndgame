using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The races as small windows on the sill, the chosen one large in the brass ring; what it gives and its choices on the
    /// parchment. Long lists of options open in the picker.
    /// </summary>
    internal sealed class RaceSlide : LegendSlide, ILegendLayout
    {
        const float TextX = 1462, TextWidth = 410, Pitch = 122, FirstX = 24, Room = 1130;

        public override string Title => "Race";
        public override string Intro => "";
        public override bool Wide => false;
        public LegendParchment Parchment => LegendParchment.Side;
        public Rect Page => RaceParts.Page(TextX, TextWidth);
        public bool CloseOverlay() => picker != null && picker.Close();

        RacePicker picker;
        string shown;
        float windowScroll;

        // ---------- Glass ----------
        protected override void FillGlass(VisualElement glass)
        {
            var art = Kit.Art;
            bool chosen = Data.TryGet<Race>(Draft.RaceId, out var race);
            RaceParts.Title(glass, "Choose your race", chosen ? race.Name : "Race", 112, 220);
            string words = chosen ? RaceWords.Of(race.Id) : "Your race sets your size and speed, and gives you traits, languages and better abilities.";
            if (Draft.SubraceId != null) words += " " + RaceWords.Of(Draft.SubraceId);
            // Homebrew: nothing here; what it gives stands on the parchment.
            if (!string.IsNullOrWhiteSpace(words)) RaceParts.Words(glass, words, 52, 352, 440, 200);

            Windows(glass, chosen);

            var large = LegendStage.Layer();
            if (chosen)
            {
                string name = RaceParts.ArtName(race.Id);
                var scene = RaceParts.Round(art, 1000, 361, 623, "race_scene_" + name, "race_scene_human");
                large.Add(scene);
                if (shown != null && shown != race.Id) Motion.Enter(scene, 0.35f, 0, 0);
            }
            shown = Draft.RaceId ?? "";
            RaceParts.Ring(large, art, 1000, 361, 0.82f, chosen ? race.Id : null);
            glass.Add(large);
        }

        void Windows(VisualElement glass, bool anyChosen)
        {
            var races = Data.All<Race>().ToList();
            var row = glass;
            float x = FirstX, down = 0, content = 2 * FirstX + races.Count * Pitch;
            if (content > Room + 24)
            {
                const float Top = 652;
                windowScroll = Mathf.Min(content - Room, RaceParts.InSight(windowScroll, Room, races.FindIndex(r => r.Id == Draft.RaceId), FirstX, Pitch));
                row = RaceParts.Sideways(glass, 0, Top, Room, 300, content, windowScroll, v => windowScroll = v)[0];
                down = -Top;
            }
            foreach (var race in races)
            {
                row.Add(Window(race, x, down, anyChosen));
                x += Pitch;
            }
        }

        VisualElement Window(Race race, float x, float down, bool anyChosen)
        {
            string id = race.Id;
            bool on = Draft.RaceId == id;
            var button = Kit.Press(null, "s:race:" + id, () =>
            {
                if (Draft.RaceId == id) return;
                Rules.SetRace(Draft, id);
                Context.ToTop();
                Context.Changed();
            }, "race-window");
            LegendFrame.Place(button, x - 4, 664 + down, 132, 278);
            button.EnableInClassList("race-window--on", on);
            button.EnableInClassList("race-window--rest", anyChosen && !on);
            var picture = Kit.Art.Picture(on ? -2 : 4, on ? 6 : 28, on ? 136 : 124, on ? 241 : 220, "racewin_" + RaceParts.ArtName(id), "racewin_human");
            picture.AddToClassList("race-window__picture");
            button.Add(picture);
            RaceParts.Line(button, race.Name, "race-window__name", 0, 248, 132, 26, LegendText.Fit(on ? LegendText.Heading : LegendText.Line, race.Name, 126, on ? 20 : 18, 15)).AddToClassList("cut");
            return Kit.Tip(button, race.Name, Rules.Summary(id), () => new[] { RaceWords.Of(id) }, true, id);
        }

        // ---------- Parchment ----------
        protected override void Fill(VisualElement root)
        {
            root.AddToClassList("side-page");
            root.style.width = TextWidth;
            picker = null;
            if (!Data.TryGet<Race>(Draft.RaceId, out var race))
            {
                Kit.Heading(root, "What a race gives you");
                Kit.Text(root, "Choose a race to see its traits and choices.");
                Kit.Text(root, "Point at a window to see its numbers. You can change your mind at any time.", "kit-text--gap");
                return;
            }
            Data.TryGet<Subrace>(Draft.SubraceId, out var subrace);
            var slots = Rules.Slots(Draft, BuilderStep.Race);

            RaceParts.Bonuses(Kit, root, Data, race, subrace, false);
            var facts = Kit.Box(root, "race-facts");
            Kit.Text(facts, "Speed", "kit-info__label");
            Kit.Text(facts, race.Speed + " feet", "race-facts__value");
            Kit.Text(facts, "Size", "kit-info__label");
            Kit.Text(facts, race.Size, "race-facts__value");
            int free = slots.Where(s => s.Kind == "language").Sum(s => s.Choose);
            Kit.Info(root, "Languages", race.Languages.Select(l => SlideUi.Name(Data, l))
                .Concat(new[] { free == 0 ? null : free == 1 ? "one of your choice" : free + " of your choice" }));

            Subraces(root, race);
            Traits(root, race, subrace, slots);
            Choices(root, race, slots);
        }

        void Subraces(VisualElement root, Race race)
        {
            var subraces = Rules.SubracesOf(race.Id);
            if (subraces.Count == 0) return;
            bool done = Draft.SubraceId != null;
            Kit.Heading(root, "Subrace", (done ? 1 : 0) + " of 1 chosen", done);
            var row = Kit.Box(root, "picks");
            string Note(Subrace s) => string.Join(" ", s.AbilityBonuses.Select(b => RaceParts.Short(Data, b.AbilityScore) + " " + Ui.Signed(b.Bonus)));
            bool narrow = subraces.All(s => LegendText.Width(LegendText.Heading, s.Name, 17) <= 126);
            foreach (var subrace in subraces)
            {
                string id = subrace.Id;
                var plate = RaceParts.Plate(Kit, row, "s:subrace:" + id, subrace.Name, Note(subrace), narrow ? 206 : 300, Draft.SubraceId == id, () =>
                {
                    if (Draft.SubraceId == id) return;
                    Rules.SetSubrace(Draft, id);
                    Context.Changed();
                });
                Kit.Tip(plate, id, true);
            }
        }

        void Traits(VisualElement root, Race race, Subrace subrace, IReadOnlyList<ChoiceSlot> slots)
        {
            // A trait that is only a choice stands under "Your choices".
            bool IsChoice(string id) => slots.Any(s => (s.Key + "/").StartsWith("race/" + id.Substring(id.IndexOf('.') + 1) + "/", System.StringComparison.Ordinal));
            var traits = race.Traits.Concat(subrace?.RacialTraits ?? Enumerable.Empty<string>()).Where(t => !IsChoice(t)).Distinct().ToList();
            if (traits.Count == 0) return;
            Kit.Heading(root, "Traits");
            foreach (string id in traits)
            {
                var row = Kit.Box(root, "trait");
                Kit.Chip(row, id, "trait", 42);
                var words = Kit.Box(row, "trait__words");
                Kit.Text(words, SlideUi.Name(Data, id), "trait__name");
                Kit.Text(words, RaceWords.Of(id) ?? Rules.Summary(id), "trait__text");
                Kit.Tip(row, id);
            }
        }

        void Choices(VisualElement root, Race race, IReadOnlyList<ChoiceSlot> slots)
        {
            if (slots.Count == 0) return;
            Kit.Box(root, "side-page__space"); // the choices stand at the foot of the page when there is room
            int picked = slots.Sum(s => s.Selected.Count), all = slots.Sum(s => s.Choose);
            Kit.Heading(root, all == 1 ? "Your choice" : "Your choices", picked + " of " + all + " chosen", slots.All(s => s.Done || !s.Required));
            picker = new RacePicker(Context, 988, false, Help, FocusNext);
            var row = Kit.Box(root, "picks");
            foreach (var slot in slots) RaceParts.Picks(Kit, row, slot, 206, RacePicker.Caption(slot, Data), picker, Context);
        }

        /// <summary>"race/high-elf-cantrip/spells" belongs to trait.high-elf-cantrip.</summary>
        static string Help(ChoiceSlot slot)
        {
            var parts = slot.Key.Split('/');
            string words = parts.Length > 1 ? RaceWords.Of("trait." + parts[1]) : null;
            if (words != null) return words;
            return slot.Kind == "ability" ? "Each of them goes up by one." : slot.Kind == "language" ? "You can speak, read and write it." : slot.Help;
        }
    }
}
