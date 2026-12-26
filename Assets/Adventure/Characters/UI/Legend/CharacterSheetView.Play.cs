using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    // Playing from the sheet: a click rolls, casts or uses, and the card over the scene shows what came of it.
    public sealed partial class CharacterSheetView
    {
        static readonly System.Random Dice = new System.Random();
        const string RollHint = "Click to roll. Shift: advantage. Ctrl: disadvantage.";
        const float CardWidth = 500;

        /// <summary>Called after every change while playing: write the character to disk.</summary>
        public Action Save;

        readonly CharacterSession session;
        /// <summary>Each brings one part of the sheet up to date.</summary>
        readonly List<Action> refresh = new List<Action>();
        VisualElement cardLayer, card, status;
        VisualElement cardFrom;
        TextField amount;
        RollCard shown;
        Tween tumble;

        // ---------- Clicks ----------
        /// <summary>A tip on hover, and a click (or Enter) that shows a card. 'act' gets advantage (Shift), disadvantage (Ctrl) or null.</summary>
        T Act<T>(T e, string title, string summary, Func<IEnumerable<string>> text, string hint, Func<bool?, RollCard> act, string icon = null) where T : VisualElement
        {
            if (string.IsNullOrEmpty(e.name)) e.name = title; // finds the element again after Rebuild
            return Act(e, new TipText { Title = title, Summary = summary, Text = text, Choice = true, Hint = hint, Icon = icon }, act);
        }

        T Act<T>(T e, TipText tip, Func<bool?, RollCard> act) where T : VisualElement
        {
            e.pickingMode = PickingMode.Position;
            e.focusable = true;
            e.AddToClassList("hot");
            e.AddManipulator(new LegendTip(tips, tip));
            // At the press or at the release: a quick tap of the key counts too.
            bool shift = false, control = false;
            e.RegisterCallback<PointerDownEvent>(p =>
            {
                shift = p.shiftKey || Held(KeyCode.LeftShift, KeyCode.RightShift);
                control = p.ctrlKey || p.commandKey || Held(KeyCode.LeftControl, KeyCode.RightControl);
            });
            e.RegisterCallback<ClickEvent>(c =>
            {
                c.StopPropagation(); // the save stands on the ability
                shift |= c.shiftKey || Held(KeyCode.LeftShift, KeyCode.RightShift);
                control |= c.ctrlKey || c.commandKey || Held(KeyCode.LeftControl, KeyCode.RightControl);
                Do(e, act, shift == control ? (bool?)null : shift);
                shift = control = false;
            });
            e.RegisterCallback<NavigationSubmitEvent>(n =>
            {
                n.StopPropagation();
                Do(e, act, null);
            });
            return e;
        }

        /// <summary>Down now, or let go in this frame.</summary>
        static bool Held(KeyCode left, KeyCode right) =>
            Input.GetKey(left) || Input.GetKey(right) || Input.GetKeyDown(left) || Input.GetKeyDown(right) || Input.GetKeyUp(left) || Input.GetKeyUp(right);

        void Do(VisualElement from, Func<bool?, RollCard> act, bool? advantage)
        {
            tips.Hide();
            cardFrom = from;
            Run(() => act(advantage));
        }

        void Run(Func<RollCard> act)
        {
            RollCard next = null;
            if (!Ui.Try(() => next = act(), out var error)) next = new RollCard { Title = "This did not work", Headline = error, Bad = true };
            Show(next);
        }

        /// <summary>After a change of the state.</summary>
        void OnPlayed()
        {
            if (sheet != session.Sheet) Rebuild();
            else foreach (var part in refresh) part();
            RefreshTestPage();
            if (Ui.Try(() => Save?.Invoke(), out var error)) return;
            var note = Text("Not saved: " + error, "error", 700, 780, 520, 40);
            note.AddToClassList("play-error");
            stage.Canvas.Add(note);
            note.schedule.Execute(note.RemoveFromHierarchy).StartingIn(8000);
        }

        // ---------- The card ----------
        void BuildCardLayer()
        {
            cardLayer = Box("card-layer", RingX - CardWidth / 2, 84, CardWidth, 640);
            stage.Canvas.Add(cardLayer);
            VisualElement watched = null;
            RegisterCallback<AttachToPanelEvent>(e => { if (e.target == this) (watched = this).RegisterCallback<PointerDownEvent>(OutsideCard, TrickleDown.TrickleDown); });
            RegisterCallback<DetachFromPanelEvent>(e => { if (e.target == this) watched?.UnregisterCallback<PointerDownEvent>(OutsideCard, TrickleDown.TrickleDown); });
        }

        void OutsideCard(PointerDownEvent e)
        {
            // The right button only opens a tip; that must not take the roll away.
            if (card != null && e.button == 0 && !(e.target is VisualElement v && (v == card || card.Contains(v)))) CloseCard();
        }

        void CloseCard()
        {
            tumble?.Stop();
            if (card == null) return;
            card.RemoveFromHierarchy();
            card = null;
            amount = null;
            shown = null;
            if (KeyboardFocus.Active) cardFrom?.Focus();
        }

        void Show(RollCard next)
        {
            bool open = card != null;
            tumble?.Stop();
            card?.RemoveFromHierarchy();
            card = null;
            amount = null;
            shown = next;
            if (next == null) { if (KeyboardFocus.Active) cardFrom?.Focus(); return; }

            card = Ui.Box("roll-card");
            card.style.width = CardWidth;
            var cardArt = new LegendArt(card); // goes with the card
            var top = Ui.Box("roll-card__top");
            top.Add(Ignored(Ui.Text(next.Title, "roll-card__title")));
            var close = new Button(CloseCard) { text = "\u00d7", enableRichText = false };
            close.RemoveFromClassList(Button.ussClassName);
            close.AddToClassList("roll-card__close");
            top.Add(close);
            card.Add(top);
            if (!string.IsNullOrEmpty(next.Subtitle)) card.Add(Ignored(Ui.Text(next.Subtitle, "roll-card__subtitle")));

            var settled = new List<VisualElement>(); // appears when the dice lie still
            DieFace first = null, second = null;
            if (next.D20 != null) card.Add(D20Row(next, settled, out first, out second));
            if (!string.IsNullOrEmpty(next.Headline))
            {
                var line = Ignored(Ui.Text(next.Headline, "roll-card__headline"));
                line.EnableInClassList("roll-card__headline--bad", next.Bad);
                card.Add(line);
                settled.Add(line);
            }
            if (next.Dice.Count > 0)
            {
                var box = Ignored(Ui.Box("roll-card__dice"));
                foreach (var d in next.Dice) box.Add(DiceRow(d));
                card.Add(box);
                settled.Add(box);
            }
            if (next.Notes.Count > 0)
            {
                var notes = Ignored(Ui.Box("roll-card__notes"));
                foreach (var n in next.Notes) notes.Add(Ignored(Ui.Text(n, "roll-card__note")));
                card.Add(notes);
                settled.Add(notes);
            }
            if (next.Amount is int start) card.Add(AmountRow(start));
            Button main = null;
            if (next.Actions.Count > 0)
            {
                var row = Ui.Box("roll-card__actions");
                foreach (var a in next.Actions)
                {
                    var b = LegendKit.Plaque(cardArt, a.Label, a.Main ? "plaque plaque--gold" : "plaque", () => Press(a));
                    b.style.width = LegendKit.PlaqueWidth(a.Label);
                    b.style.height = 42;
                    b.AddToClassList("roll-card__action");
                    row.Add(b);
                    if (main == null || a.Main && !main.ClassListContains("plaque--gold")) main = b;
                }
                card.Add(row);
                settled.Add(row);
            }
            cardLayer.Add(card);
            if (KeyboardFocus.Active) (main ?? close).Focus();
            if (!open) Motion.Enter(card, 0.18f, 0, 10);
            if (!next.Quiet && first != null) Tumble(next.D20, first, second, settled);
        }

        void Press(CardAction action)
        {
            int n = Amount();
            Run(() => action.Run(n));
        }

        VisualElement D20Row(RollCard c, List<VisualElement> settled, out DieFace first, out DieFace second)
        {
            var roll = c.D20;
            var row = Ignored(Ui.Box("roll-card__d20"));
            first = Die(roll.First, roll.TwoDice && roll.Kept != roll.First);
            // Two equal dice: the first counts.
            second = roll.TwoDice ? Die(roll.Second.Value, roll.Kept == roll.First) : null;
            row.Add(first);
            if (second != null) row.Add(second);
            var sum = Ignored(Ui.Box("roll-card__sum"));
            if (roll.Modifier != 0) sum.Add(Ignored(Ui.Text(Ui.Signed(roll.Modifier), "roll-card__modifier")));
            sum.Add(Ignored(Ui.Text("=", "roll-card__equals")));
            sum.Add(Ignored(Ui.Text(Whole(roll.Total), "roll-card__total")));
            if (!string.Equals(roll.Name, c.Title, StringComparison.OrdinalIgnoreCase)) sum.Add(Ignored(Ui.Text(roll.Name, "roll-card__name")));
            row.Add(sum);
            settled.Add(sum);
            return row;
        }

        static string Whole(int n) => n < 0 ? "\u2212" + -n : n.ToString();

        static DieFace Die(int face, bool dropped)
        {
            var die = new DieFace(dropped ? 76 : 116);
            die.Show(face, face == 20 && !dropped, face == 1 && !dropped);
            if (dropped) die.AddToClassList("die20--dropped");
            return die;
        }

        static VisualElement DiceRow(DiceThrow d)
        {
            var row = Ignored(Ui.Box("roll-card__damage"));
            row.Add(Ignored(Ui.Text(d.Total.ToString(), "roll-card__damage-total")));
            var words = Ignored(Ui.Box("roll-card__damage-words"));
            words.Add(Ignored(Ui.Text(d.Name, "roll-card__damage-name")));
            string dice = string.Join(" + ", d.Text.Dice.Select(x => (d.Critical ? 2 : 1) * x.count + "d" + x.sides));
            if (dice.Length > 0) words.Add(Ignored(Ui.Text(dice + ":  " + d.Working, "roll-card__damage-dice")));
            row.Add(words);
            return row;
        }

        /// <summary>The numbers run for a moment before the roll is shown.</summary>
        void Tumble(D20Throw roll, DieFace first, DieFace second, List<VisualElement> settled)
        {
            if (Motion.Reduced) return;
            foreach (var e in settled) e.style.opacity = 0;
            float next = 0;
            tumble = Tween.Run(card, 0.55f, t =>
            {
                float turn = (1 - t) * 300;
                first.style.rotate = new Rotate(turn);
                if (second != null) second.style.rotate = new Rotate(-turn);
                if (t < next) return;
                next = t + 0.07f;
                first.Show(Dice.Next(1, 21));
                second?.Show(Dice.Next(1, 21));
            }, () =>
            {
                bool other = second != null && roll.Kept != roll.First;
                first.style.rotate = new Rotate(0);
                first.Show(roll.First, roll.First == 20 && !other, roll.First == 1 && !other);
                if (second != null)
                {
                    second.style.rotate = new Rotate(0);
                    second.Show(roll.Second.Value, roll.Second == 20 && other, roll.Second == 1 && other);
                }
                foreach (var e in settled) Motion.Enter(e, 0.16f, 0, 0);
            }, Ease.OutCubic);
        }

        // ---------- The number field ----------
        VisualElement AmountRow(int start)
        {
            var row = Ui.Box("roll-card__amount");
            row.Add(Step("\u22125", -5));
            row.Add(Step("\u22121", -1));
            amount = new TextField { maxLength = 3, name = "amount" };
            amount.AddToClassList("kit-field");
            amount.AddToClassList("roll-card__field");
            amount.selectAllOnFocus = true;
            amount.SetValueWithoutNotify(start.ToString());
            row.Add(amount);
            row.Add(Step("+1", 1));
            row.Add(Step("+5", 5));
            return row;
        }

        Button Step(string text, int by)
        {
            var b = new Button(() => amount.SetValueWithoutNotify(Mathf.Max(0, Mathf.Min(999, Amount() + by)).ToString())) { text = text, enableRichText = false };
            b.RemoveFromClassList(Button.ussClassName);
            b.AddToClassList("kit-step");
            b.AddToClassList("roll-card__step");
            return b;
        }

        /// <summary>What is in the field; anything that is not a number is 0.</summary>
        int Amount() => amount != null && int.TryParse(amount.value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int n) ? n : 0;

        // ---------- Rage and concentration ----------
        void BuildStatus(VisualElement root)
        {
            status = Box("status", RingX - 300, 74, 600, 42);
            root.Add(status);
            refresh.Add(ShowStatus);
            ShowStatus();
        }

        void ShowStatus()
        {
            status.Clear();
            void Chip(string text, string tip, Func<RollCard> click, string hint = "Click to end it", string icon = null)
            {
                var chip = Ui.Box("plaque", "plaque--gold", "status__chip");
                chip.style.width = LegendKit.PlaqueWidth(text) + (icon == null ? 0 : 24);
                chip.style.height = 42;
                var chipArt = new LegendArt(chip); // of its own, so that it goes with the chip
                chipArt.Set(chip, "plaque_on");
                if (icon != null) chip.Add(chipArt.Icon(icon, "feature", "status__icon", true));
                chip.Add(Ignored(Ui.Text(text, "plaque__text")));
                status.Add(Act(chip, text, tip, null, hint, _ => click(), icon));
            }
            if (session.Play.Raging)
            {
                var rage = sheet.Features.Find(f => f.RefId == "feature.rage");
                if (rage != null) Chip("Raging", "Advantage on Strength checks and saves, more damage, half damage from weapons", () => session.Use(rage), icon: "feature.rage");
            }
            if (session.Play.Concentration != null)
                Chip("Concentrating: " + session.ConcentrationName, "Damage calls for a Constitution save", session.StopConcentrating, icon: session.Play.Concentration);
            if (session.Play.MayPrepare && session.CanPrepare) Chip("Prepare spells", "After a long rest you can choose other prepared spells", () => { PrepareSpells?.Invoke(); return null; }, "Click to choose them");
            foreach (var id in session.Play.Conditions)
                Chip(rules.Data.Find(id)?.Name ?? id, "Changes your rolls by itself", () => session.ConditionCard(id), "Click to see what it does", id);
            if (session.Down && !session.Play.Conditions.Contains("condition.unconscious")) Chip("Unconscious", "At 0 hit points", () => session.ConditionCard("condition.unconscious"), "Click to see what it does", "condition.unconscious");
            if (session.Play.Exhaustion > 0) Chip("Exhaustion " + session.Play.Exhaustion, "A long rest takes one level away", () => session.ConditionCard("condition.exhaustion"), "Click to see what it does", "condition.exhaustion");
            foreach (var id in session.Play.Potions ?? new List<string>())
                Chip(rules.Item(id)?.Name ?? id, "Still working", () => session.PotionCard(id), "Click to see what it does", rules.IconOf(id));
        }
    }
}
