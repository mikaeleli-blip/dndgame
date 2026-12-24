using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    internal sealed class AbilitiesSlide : SlideBase
    {
        static readonly Random Dice = new Random();
        bool confirmRoll;

        public override string Title => "Abilities";
        public override string Intro => "Six scores describe what your character is good at. Put the high ones where your class needs them.";

        protected override void Fill(VisualElement root)
        {
            var tabs = SlideUi.Box(root, "slide-chips");
            Tab(tabs, AbilityMethod.StandardArray, "Standard array");
            Tab(tabs, AbilityMethod.PointBuy, "Point buy");
            Tab(tabs, AbilityMethod.Roll, "Roll");
            Tab(tabs, AbilityMethod.Custom, "Custom");

            var sheet = Rules.Compute(Draft);
            var lines = sheet?.Abilities ?? new List<AbilityLine>();
            bool pool = Draft.AbilityMethod == AbilityMethod.StandardArray || Draft.AbilityMethod == AbilityMethod.Roll;
            IReadOnlyList<int> values = pool ? Rules.ScorePool(Draft) : null;
            if (values == null) values = Array.Empty<int>();

            switch (Draft.AbilityMethod)
            {
                case AbilityMethod.StandardArray:
                    SlideUi.Text(root, "Give each value to one ability. A value that is taken swaps places.", "muted", "slide-hint");
                    break;
                case AbilityMethod.PointBuy:
                    var points = SlideUi.Box(root, "slide-heading");
                    SlideUi.Text(points, Rules.PointsLeft(Draft) + " of " + BuilderNumbers.PointBuyBudget + " points left", "h2");
                    SlideUi.Text(points, "Scores go from " + BuilderNumbers.PointBuyMin + " to " + BuilderNumbers.PointBuyMax +
                        " before racial bonuses. High scores cost more.", "muted", "slide-shrink");
                    break;
                case AbilityMethod.Roll:
                    AddRolls(root);
                    break;
                case AbilityMethod.Custom:
                    SlideUi.Text(root, "Set each score yourself, from " + BuilderNumbers.CustomMin + " to " + BuilderNumbers.CustomMax +
                        " before racial bonuses.", "muted", "slide-hint");
                    break;
            }
            if (values.Count > 0) AddPool(root, values, lines);

            Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen);
            var cards = SlideUi.Box(root, "slide-abilities");
            foreach (var line in lines) AddAbility(cards, line, values, chosen);

            if (chosen != null)
            {
                string hint = chosen.Name + " saving throws: " +
                    string.Join(" and ", chosen.SavingThrows.Select(a => SlideUi.AbilityName(Data, a))) + ".";
                if (chosen.Spellcasting != null)
                    hint += " Spells use " + SlideUi.AbilityName(Data, chosen.Spellcasting.SpellcastingAbility) +
                        (chosen.Spellcasting.Level > 1 ? " from level " + chosen.Spellcasting.Level : "") + ".";
                SlideUi.Text(root, hint, "body", "slide-hint");
            }
            else SlideUi.Text(root, "Choose a class to see which abilities it uses.", "muted", "slide-hint");

            if (Draft.RaceId != null)
            {
                string bonuses = string.Join(", ", lines.Where(l => l.RacialBonus != 0).Select(l => l.FullName + " " + SlideUi.Signed(l.RacialBonus)));
                if (bonuses.Length > 0) SlideUi.Text(root, "Racial bonuses are already added: " + bonuses + ".", "body");
            }
            else SlideUi.Text(root, "Racial bonuses are added when you have chosen a race.", "muted");

            AddSlots(root, BuilderStep.Abilities);
        }

        void Tab(VisualElement parent, AbilityMethod method, string label) =>
            SlideUi.Chip(parent, "s:method:" + method, label, Draft.AbilityMethod == method, () =>
            {
                if (Draft.AbilityMethod == method) return;
                confirmRoll = false;
                Rules.SetAbilityMethod(Draft, method);
                Context.Changed();
            });

        // ---------- Rolling ----------
        void AddRolls(VisualElement root)
        {
            bool rolled = Draft.Rolls != null && Draft.Rolls.Count > 0;
            if (!rolled)
            {
                SlideUi.Text(root, "Each score is the best three of four six-sided dice.", "muted", "slide-hint");
                SlideUi.Button(root, "s:roll", "Roll 4d6 × 6", Roll, "btn", "btn--primary", "slide-start");
                return;
            }

            var row = SlideUi.Box(root, "slide-rolls");
            foreach (var dice in Draft.Rolls)
            {
                if (dice == null || dice.Length == 0) continue;
                var box = SlideUi.Box(row, "slide-roll");
                int dropped = Array.IndexOf(dice, dice.Min());
                SlideUi.Text(box, (dice.Sum() - dice[dropped]).ToString(), "h2");
                var line = SlideUi.Box(box, "slide-dice");
                for (int i = 0; i < dice.Length; i++)
                {
                    var die = SlideUi.Box(line, "slide-die");
                    SlideUi.Text(die, dice[i].ToString(), "slide-die-number");
                    if (i != dropped) continue;
                    die.AddToClassList("slide-die--dropped");
                    SlideUi.Box(die, "slide-die-strike");
                }
            }
            SlideUi.Text(root, "The crossed-out die is dropped. Give each result to one ability; one that is taken swaps places.", "muted");
            if (confirmRoll)
                SlideUi.Confirm(root, "Rolling again discards these results.", "Roll again", Roll,
                    "Keep them", () => { confirmRoll = false; Refresh(); });
            else
                SlideUi.Button(root, "s:roll", "Roll again", () => { confirmRoll = true; Refresh(); }, "btn", "slide-start");
        }

        void Roll()
        {
            confirmRoll = false;
            Rules.RollAbilities(Draft, () => Dice.Next(1, 7));
            Context.Changed();
        }

        // ---------- Handing out values ----------
        /// <summary>Every value of the pool with the ability that has it.</summary>
        static void AddPool(VisualElement root, IReadOnlyList<int> values, List<AbilityLine> lines)
        {
            var owners = lines.Where(l => l.Base.HasValue).ToList();
            var row = SlideUi.Box(root, "slide-pool");
            foreach (int value in values)
            {
                var owner = owners.Find(l => l.Base == value);
                if (owner != null) owners.Remove(owner);
                var box = SlideUi.Box(row, "slide-pool-value");
                box.EnableInClassList("slide-pool-value--used", owner != null);
                SlideUi.Text(box, value.ToString(), "h2");
                SlideUi.Text(box, owner != null ? owner.FullName : "free", owner != null ? "muted" : "good", "slide-small");
            }
        }

        void AddAbility(VisualElement parent, AbilityLine line, IReadOnlyList<int> values, CharacterClass chosen)
        {
            string id = line.Id;
            var card = SlideUi.Box(parent, "card", "slide-ability");
            SlideUi.Text(card, line.FullName ?? line.Name, "slide-card-title");
            var tags = SlideUi.Box(card, "slide-tags");
            if (chosen != null && chosen.SavingThrows.Contains(id)) SlideUi.Text(tags, "Save", "tag");
            if (chosen?.Spellcasting != null && chosen.Spellcasting.SpellcastingAbility == id) SlideUi.Text(tags, "Spells", "tag");

            SlideUi.Text(card, line.Score.HasValue ? SlideUi.Signed(line.Modifier) : "–", "h1", "slide-modifier");
            SlideUi.Text(card, line.Score.HasValue ? "Total " + line.Score.Value : "Not set", "body", "slide-center");
            SlideUi.Text(card, "Base " + (line.Base.HasValue ? line.Base.Value.ToString() : "–") +
                (line.RacialBonus != 0 ? " · race " + SlideUi.Signed(line.RacialBonus) : ""), "muted", "slide-small", "slide-center");

            if (Draft.AbilityMethod == AbilityMethod.PointBuy || Draft.AbilityMethod == AbilityMethod.Custom) AddStepper(card, line);
            else if (values.Count > 0)
            {
                var grid = SlideUi.Box(card, "slide-scores");
                foreach (int value in values.Distinct())
                {
                    bool mine = line.Base == value;
                    // Clicking the ability's own value takes it back.
                    var button = SlideUi.Button(grid, "s:score:" + id + ":" + value, value.ToString(),
                        () => Set(id, mine ? (int?)null : value), "chip", "slide-score");
                    button.EnableInClassList("chip--selected", mine);
                    button.EnableInClassList("slide-score--mine", mine);
                    bool free = values.Count(v => v == value) > Used(value);
                    button.EnableInClassList("slide-full", !mine && !free);
                }
            }
            SlideUi.Detail(card, id, Context);

            int Used(int value) => Draft.BaseScores.Values.Count(v => v == value);
        }

        void AddStepper(VisualElement card, AbilityLine line)
        {
            string id = line.Id;
            bool buy = Draft.AbilityMethod == AbilityMethod.PointBuy;
            int min = buy ? BuilderNumbers.PointBuyMin : BuilderNumbers.CustomMin;
            int max = buy ? BuilderNumbers.PointBuyMax : BuilderNumbers.CustomMax;
            int score = line.Base ?? min;
            var row = SlideUi.Box(card, "slide-stepper");
            var less = SlideUi.Button(row, "s:less:" + id, "−", () => Set(id, score - 1), "btn", "btn--small", "slide-step");
            SlideUi.Text(row, line.Base.HasValue ? score.ToString() : "–", "slide-count");
            // An unset score starts at the lowest value.
            int next = line.Base.HasValue ? score + 1 : min;
            var more = SlideUi.Button(row, "s:more:" + id, "+", () => Set(id, next), "btn", "btn--small", "slide-step");
            less.SetEnabled(line.Base.HasValue && score > min);
            more.SetEnabled(next <= max);
            if (!buy) return;

            if (score >= max || score < min)
            {
                SlideUi.Text(card, score >= max ? "Highest" : "", "muted", "slide-small", "slide-center");
                return;
            }
            int cost = BuilderNumbers.PointCost(score + 1) - BuilderNumbers.PointCost(score);
            bool afford = cost <= Rules.PointsLeft(Draft);
            if (line.Base.HasValue) more.SetEnabled(afford);
            SlideUi.Text(card, "Next costs " + cost, afford ? "muted" : "bad", "slide-small", "slide-center");
        }

        void Set(string abilityId, int? value)
        {
            if (Rules.SetScore(Draft, abilityId, value)) Context.Changed();
        }
    }
}
