using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>
    /// Playing a character from its sheet (D&amp;D 5e 2014), without any Unity code: every method rolls or changes something
    /// and returns the card to show. What changes is in CharacterDraft.Play; Changed says when to save and redraw.
    /// The parts: this file has the state, hit points and rests; .Rolls checks, attacks and spells; .Features the class
    /// and racial features.
    /// </summary>
    public sealed partial class CharacterSession
    {
        readonly CharacterDraft draft;
        readonly CharacterRules rules;
        readonly Compendium data;
        readonly Func<int, int> die;

        /// <summary>A new one whenever gear or money changes.</summary>
        public CharacterSheet Sheet { get; private set; }
        public CharacterPlay Play => draft.Play;
        /// <summary>After every change of Play.</summary>
        public Action Changed;

        /// <summary>'die' rolls one die: sides → 1 to sides.</summary>
        public CharacterSession(CharacterRules rules, CharacterDraft draft, Func<int, int> die)
        {
            this.rules = rules;
            this.draft = draft;
            this.die = die;
            data = rules.Data;
            Sheet = rules.Compute(draft);
            Clean();
        }

        // ---------- State ----------
        public int MaxHitPoints => Play.Exhaustion >= 4 && Sheet.HitPoints > 0 ? Math.Max(1, Sheet.HitPoints / 2) : Sheet.HitPoints;
        public int HitPoints => MaxHitPoints - Play.HitPointsLost;
        public int HitDiceLeft => Sheet.Level - Play.HitDiceSpent;
        public bool Down => MaxHitPoints > 0 && HitPoints == 0;
        public string ConcentrationName => data.Find(Play.Concentration)?.Name;

        public int Slots(int level) => Sheet.Spellcasting != null && level > 0 && level < Sheet.Spellcasting.Slots.Length ? Sheet.Spellcasting.Slots[level] : 0;
        public int SlotsLeft(int level) => Slots(level) - (Play.SlotsSpent.TryGetValue(level, out int n) ? n : 0);

        /// <summary>Bring a saved or hand-edited state inside what the character has now (after an edit in the builder).</summary>
        void Clean()
        {
            int Clamp(int value, int max) => Math.Max(0, Math.Min(value, Math.Max(0, max)));
            if (draft.Play == null) draft.Play = new CharacterPlay();
            var p = Play;
            if (p.SlotsSpent == null) p.SlotsSpent = new Dictionary<int, int>();
            if (p.UsesSpent == null) p.UsesSpent = new Dictionary<string, int>();
            if (p.Conditions == null) p.Conditions = new List<string>();
            p.Conditions = p.Conditions.Where(c => c != Exhausted && data.Find(c) is Condition).Distinct().ToList();
            p.Exhaustion = Clamp(p.Exhaustion, 6);
            p.HitPointsLost = Clamp(p.HitPointsLost, MaxHitPoints);
            p.TemporaryHitPoints = Math.Max(0, p.TemporaryHitPoints);
            p.HitDiceSpent = Clamp(p.HitDiceSpent, Sheet.Level);
            foreach (int level in p.SlotsSpent.Keys.ToList()) p.SlotsSpent[level] = Clamp(p.SlotsSpent[level], Slots(level));
            foreach (var id in p.UsesSpent.Keys.ToList())
                if (Unlimited(id)) p.UsesSpent.Remove(id);
                else if (Uses(id) is int max) p.UsesSpent[id] = Clamp(p.UsesSpent[id], max);
                else p.UsesSpent.Remove(id);
            if (!Down) Revive();
            p.DeathSuccesses = Clamp(p.DeathSuccesses, 3);
            p.DeathFailures = Clamp(p.DeathFailures, 3);
            if (!Sheet.FeatureIds.Contains(Ids.Rage)) p.Raging = false;
            if (!p.Raging) p.Frenzied = false;
            if (!CanPrepare) p.MayPrepare = false;
            if (!(data.Find(p.Concentration) is Spell)) p.Concentration = null;
        }

        void Revive()
        {
            Play.DeathSuccesses = Play.DeathFailures = 0;
            Play.Stable = Play.Dead = false;
        }

        /// <summary>Make a change, save it, and put "Undo" on the card.</summary>
        RollCard Do(Func<RollCard> change)
        {
            var before = Play.Copy();
            var card = change();
            Changed?.Invoke();
            card.Actions.Add(new CardAction
            {
                Label = "Undo",
                Stays = true,
                Run = _ =>
                {
                    bool gear = before.Inventory != Play.Inventory || before.Potions != Play.Potions;
                    draft.Play = before;
                    if (gear) Sheet = rules.Compute(draft);
                    Changed?.Invoke();
                    return null;
                },
            });
            return card;
        }

        static RollCard Refuse(string title, string why, string note = null)
        {
            var card = new RollCard { Title = title, Headline = why, Bad = true };
            if (note != null) card.Notes.Add(note);
            return card;
        }

        static string Count(int n, string one, string many = null) => n + " " + (n == 1 ? one : many ?? one + "s");

        // ---------- Hit points ----------
        public RollCard HitPointCard(int amount = 1)
        {
            var card = new RollCard { Title = "Hit points", Subtitle = HitPointLine(), Quiet = true };
            if (Play.Dead)
            {
                card.Headline = "Dead";
                card.Bad = true;
                card.Notes.Add("Only magic such as Revivify brings the character back.");
                card.Actions.Add(new CardAction { Label = "Bring back with 1 hit point", Run = _ => Do(() =>
                {
                    Revive();
                    Play.HitPointsLost = MaxHitPoints - 1;
                    return new RollCard { Title = "Back to life", Headline = HitPointLine() };
                }) });
                return card;
            }
            if (Down)
            {
                card.Headline = Play.Stable ? "Unconscious, but stable" : "Dying";
                card.Bad = !Play.Stable;
                if (!Play.Stable)
                {
                    card.Notes.Add(DeathLine());
                    card.Actions.Add(new CardAction { Label = "Roll death save", Main = true, Run = _ => DeathSave() });
                    card.Actions.Add(new CardAction { Label = "Stabilized", Run = _ => Do(() => { Stabilize(); return HitPointCard(); }) });
                }
            }
            if (Sheet.Resistances.Count > 0) card.Notes.Add("Resistant, half damage: " + string.Join(", ", Sheet.Resistances) + ".");
            if (Sheet.Immunities.Count > 0) card.Notes.Add("Immune, no damage: " + string.Join(", ", Sheet.Immunities) + ".");
            foreach (var x in Sheet.Defenses) card.Notes.Add(x + ".");
            if (Suffers("petrified")) card.Notes.Add("Petrified: half damage of every kind.");
            if (Play.Raging) card.Notes.Add("Raging: use Half damage for bludgeoning, piercing and slashing.");
            card.Amount = Math.Max(1, amount);
            card.Actions.Add(new CardAction { Label = "Damage", Main = !Down, Run = n => Damage(n) });
            card.Actions.Add(new CardAction { Label = "Half damage", Run = n => Damage(n / 2) });
            card.Actions.Add(new CardAction { Label = "Heal", Run = n => Heal(n) });
            card.Actions.Add(new CardAction { Label = "Temporary", Run = n => Temporary(n) });
            return card;
        }

        string HitPointLine() => HitPoints + " of " + MaxHitPoints + " left" + (Play.TemporaryHitPoints > 0 ? ", and " + Play.TemporaryHitPoints + " temporary" : "");
        string DeathLine() => "Death saves: " + Count(Play.DeathSuccesses, "success", "successes") + ", " + Count(Play.DeathFailures, "failure") + ". Three of either decide.";

        void Stabilize()
        {
            Play.Stable = true;
            Play.DeathSuccesses = Play.DeathFailures = 0;
        }

        public RollCard Damage(int amount)
        {
            if (amount <= 0) return new RollCard { Title = "No damage", Subtitle = HitPointLine(), Quiet = true };
            if (Play.Dead) return HitPointCard();
            if (Down) return Do(() => HitWhileDown(amount));
            return Do(() =>
            {
                var card = new RollCard { Title = Count(amount, "point") + " of damage" };
                int absorbed = Math.Min(amount, Play.TemporaryHitPoints), rest = amount - absorbed, before = HitPoints;
                Play.TemporaryHitPoints -= absorbed;
                if (absorbed > 0) card.Notes.Add("Temporary hit points took " + absorbed + ".");
                Play.HitPointsLost += Math.Min(rest, before);
                card.Subtitle = HitPointLine();
                if (!Down)
                {
                    if (Play.Concentration != null)
                    {
                        int dc = Math.Max(10, amount / 2);
                        card.Notes.Add("To keep concentrating on " + ConcentrationName + ": Constitution save, DC " + dc + ".");
                        card.Actions.Add(new CardAction { Label = "Roll concentration", Main = true, Run = _ => ConcentrationSave(dc) });
                    }
                    return card;
                }
                card.Bad = true;
                if (Play.Concentration != null) card.Notes.Add("Concentration on " + ConcentrationName + " ends.");
                if (Play.Raging) card.Notes.Add("The rage ends." + EndRage());
                Play.Concentration = null;
                if (!Play.Conditions.Contains(Prone)) Play.Conditions.Add(Prone);
                if (rest - before >= MaxHitPoints)
                {
                    Play.Dead = true;
                    card.Headline = "Killed outright";
                    card.Notes.Add("The damage left over is at least the hit point maximum.");
                    return card;
                }
                card.Headline = "Down: unconscious and dying";
                if (UsesLeft(Ids.RelentlessEndurance) > 0)
                    card.Actions.Add(new CardAction { Label = "Relentless Endurance", Main = true, Run = _ => RelentlessEndurance() });
                card.Actions.Add(new CardAction { Label = "Roll death save", Run = _ => DeathSave() });
                return card;
            });
        }

        RollCard HitWhileDown(int amount)
        {
            var card = new RollCard { Title = Count(amount, "point") + " of damage", Bad = true };
            Play.Stable = false;
            if (amount >= MaxHitPoints) Play.Dead = true;
            else Fail(1);
            card.Headline = Play.Dead ? "Dead" : "A failed death save";
            if (Play.Dead) return card;
            card.Notes.Add(DeathLine());
            card.Actions.Add(new CardAction { Label = "It was a critical hit", Run = _ => Do(() =>
            {
                Fail(1);
                return new RollCard { Title = "Critical hit while down", Headline = Play.Dead ? "Dead" : "Two failed death saves", Bad = true, Notes = { DeathLine() } };
            }) });
            return card;
        }

        void Fail(int count)
        {
            Play.DeathFailures = Math.Min(3, Play.DeathFailures + count);
            if (Play.DeathFailures == 3) Play.Dead = true;
        }

        public RollCard Heal(int amount)
        {
            if (Play.Dead || amount <= 0) return HitPointCard();
            return Do(() =>
            {
                bool wasDown = Down;
                int healed = Regain(amount);
                var card = new RollCard { Title = healed == 0 ? "Already at full hit points" : Count(healed, "hit point") + " regained", Subtitle = HitPointLine() };
                if (wasDown && healed > 0) card.Headline = "Conscious again";
                return card;
            });
        }

        int Regain(int amount)
        {
            if (Play.Dead) return 0;
            int healed = Math.Max(0, Math.Min(amount, Play.HitPointsLost));
            Play.HitPointsLost -= healed;
            if (healed > 0) Revive();
            return healed;
        }

        public RollCard Temporary(int amount) => Do(() =>
        {
            var card = new RollCard { Title = "Temporary hit points" };
            if (Play.TemporaryHitPoints > 0) card.Notes.Add("They do not add up: the higher number stays (" + Play.TemporaryHitPoints + " or " + amount + ").");
            Play.TemporaryHitPoints = Math.Max(Play.TemporaryHitPoints, amount);
            card.Subtitle = HitPointLine();
            return card;
        });

        public RollCard DeathSave()
        {
            if (!Down || Play.Dead || Play.Stable) return HitPointCard();
            if (Effects.Any(x => x.ItemId == Periapt))
                return Do(() => { Stabilize(); return new RollCard { Title = "Periapt of Wound Closure", Headline = "Stable", Notes = { "It closes your wounds: no death saves." } }; });
            return Do(() =>
            {
                var roll = Throw("death save", 0);
                Hinder(roll, Rolls.Save, null);
                MagicHelps(roll, Rolls.Save, null);
                var card = new RollCard { Title = "Death save", D20 = roll };
                switch (D20.Resolve(RollKind.DeathSave, roll.Modifier, 10, false, false, roll.Kept).Outcome)
                {
                    case RollOutcome.RegainHitPoint:
                        Regain(1);
                        card.Headline = "Back on your feet with 1 hit point";
                        return card;
                    case RollOutcome.DeathSuccess:
                        if (++Play.DeathSuccesses >= 3) { Stabilize(); card.Headline = "Stable"; return card; }
                        card.Headline = "Success";
                        break;
                    case RollOutcome.DoubleFailure:
                        Fail(2);
                        card.Headline = "A 1: two failures";
                        card.Bad = true;
                        break;
                    default:
                        Fail(1);
                        card.Headline = "Failure";
                        card.Bad = true;
                        break;
                }
                if (Play.Dead) card.Headline = "Dead";
                else
                {
                    card.Notes.Add(DeathLine());
                    card.Actions.Add(new CardAction { Label = "Next death save", Main = true, Run = _ => DeathSave() });
                }
                return card;
            });
        }

        const string Periapt = "item.periapt-of-wound-closure";

        // ---------- Rests ----------
        public RollCard RestCard()
        {
            var card = new RollCard { Title = "Rest", Subtitle = HitPointLine() + ". Hit dice: " + HitDiceLeft + " of " + Sheet.Level, Quiet = true };
            if (Down || Play.Dead)
            {
                card.Headline = "Needs healing before a rest";
                card.Bad = true;
                return card;
            }
            card.Notes.Add("Short rest, at least 1 hour: spend hit dice to heal" + ShortRestReturns() + ".");
            card.Notes.Add("Long rest, at least 8 hours: all hit points" + (Sheet.Spellcasting != null ? ", spell slots" : "") + " and features back, and half of the hit dice.");
            card.Actions.Add(new CardAction { Label = "Short rest", Main = true, Run = _ => ShortRest() });
            card.Actions.Add(new CardAction { Label = "Long rest", Main = true, Run = _ => LongRest() });
            return card;
        }

        string ShortRestReturns()
        {
            var back = Sheet.Features.Where(f => Uses(f.RefId) != null && !Unlimited(f.RefId) && RechargeOf(f.RefId) == "short-rest").Select(f => f.Name).ToList();
            if (Sheet.Spellcasting?.PactMagic == true) back.Add("pact slots");
            return back.Count == 0 ? "" : ", and get back " + string.Join(", ", back);
        }

        public RollCard ShortRest()
        {
            if (Down || Play.Dead) return RestCard();
            return Do(() =>
            {
                foreach (var id in Play.UsesSpent.Keys.Where(id => RechargeOf(id) == "short-rest").ToList()) Play.UsesSpent.Remove(id);
                if (Sheet.Spellcasting?.PactMagic == true) Play.SlotsSpent.Clear();
                if (Sheet.FeatureIds.Contains(Ids.SorcerousRestoration) && Play.UsesSpent.TryGetValue(Ids.FontOfMagic, out int points)) Play.UsesSpent[Ids.FontOfMagic] = Math.Max(0, points - 4);
                string tired = EndRage();
                EndConcentration(1);
                EndPotions(1);
                var card = RestedCard("Short rest");
                if (tired.Length > 0) card.Notes.Add(tired.Trim());
                return card;
            });
        }

        RollCard RestedCard(string title)
        {
            var card = new RollCard { Title = title, Subtitle = HitPointLine() + ". Hit dice: " + HitDiceLeft + " of " + Sheet.Level };
            if (HitDiceLeft > 0 && Play.HitPointsLost > 0 && Sheet.HitDie > 0)
                card.Actions.Add(new CardAction { Label = "Spend a hit die", Main = true, Run = _ => SpendHitDie() });
            foreach (var id in new[] { Ids.ArcaneRecovery, Ids.NaturalRecovery })
                if (UsesLeft(id) > 0 && RecoverableSlots().Count > 0)
                    card.Actions.Add(new CardAction { Label = data.Find(id).Name, Run = _ => RecoverSlots(id) });
            return card;
        }

        /// <summary>At the end of a short rest: hit die + Constitution modifier.</summary>
        public RollCard SpendHitDie()
        {
            if (HitDiceLeft <= 0 || Down || Play.Dead) return RestCard();
            return Do(() =>
            {
                Play.HitDiceSpent++;
                var roll = Roll("d" + Sheet.HitDie, Mod("ability.con"), "hit points");
                int times = Effects.Any(x => x.ItemId == Periapt) ? 2 : 1, healed = Regain(roll.Total * times);
                var card = RestedCard("Hit die");
                if (times == 2) card.Notes.Add("Periapt of Wound Closure: doubled to " + roll.Total * 2 + ".");
                card.Dice.Add(roll);
                if (healed < roll.Total * times) card.Notes.Add("Now at full hit points.");
                return card;
            });
        }

        public RollCard LongRest()
        {
            if (Down || Play.Dead) return RestCard();
            return Do(() =>
            {
                int dice = Math.Max(0, Play.HitDiceSpent - Math.Max(1, Sheet.Level / 2));
                EndRage();
                EndPotions(8);
                var old = Play;
                draft.Play = new CharacterPlay
                {
                    HitDiceSpent = dice, Concentration = old.Concentration, Inventory = old.Inventory, Potions = old.Potions, MayPrepare = CanPrepare,
                    Conditions = old.Conditions.Where(c => c != Prone).ToList(), Exhaustion = Math.Max(0, old.Exhaustion - 1),
                };
                EndConcentration(8);
                var card = new RollCard { Title = "Long rest", Headline = "Rested", Subtitle = HitPointLine() + ". Hit dice: " + HitDiceLeft + " of " + Sheet.Level };
                if (old.Exhaustion > 0) card.Notes.Add(Play.Exhaustion == 0 ? "No longer exhausted." : "Exhaustion is down to level " + Play.Exhaustion + ".");
                card.Notes.AddRange(Recharge());
                if (Play.MayPrepare) card.Notes.Add("You can choose other prepared spells now.");
                if (Play.MayPrepare && PrepareSpells != null) card.Actions.Add(new CardAction { Label = "Prepare spells", Main = true, Run = _ => { PrepareSpells(); return null; } });
                return card;
            });
        }

        /// <summary>Spells that last no longer than this many hours are over.</summary>
        void EndConcentration(int hours)
        {
            var time = (data.Find(Play.Concentration) as Spell)?.DurationTime;
            if (time == null || time.Unit == "round" || time.Unit == "minute" && time.Amount <= hours * 60 || time.Unit == "hour" && time.Amount <= hours) Play.Concentration = null;
        }

        // ---------- Prepared spells ----------
        /// <summary>Opens the page for it; set by the sheet.</summary>
        public Action PrepareSpells;
        /// <summary>Clerics, druids, paladins and wizards choose their spells again after a long rest.</summary>
        public bool CanPrepare => rules.Slots(draft, BuilderStep.Spells).Any(s => s.Key == "spells/prepared");

        // ---------- Slots by hand ----------
        /// <summary>For a click on a slot: used ones come back, others are spent.</summary>
        public void ToggleSlot(int level, bool spend)
        {
            int left = SlotsLeft(level);
            if (spend ? left <= 0 : left >= Slots(level)) return;
            Play.SlotsSpent[level] = Slots(level) - left + (spend ? 1 : -1);
            Changed?.Invoke();
        }
    }
}
