using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Conditions and exhaustion: the game puts them on and takes them off; every roll here takes them into account.
    public sealed partial class CharacterSession
    {
        const string Prone = "condition.prone", Charmed = "condition.charmed", Frightened = "condition.frightened", Poisoned = "condition.poisoned",
            Unconscious = "condition.unconscious", Exhausted = "condition.exhaustion";

        enum Rolls { Attack, Check, Save }

        /// <summary>'name' without "condition.". At 0 hit points a character is unconscious without it being written down.</summary>
        public bool Suffers(string name) => Play.Conditions.Contains("condition." + name) || name == "unconscious" && Down;

        string FirstOf(params string[] names) => names.FirstOrDefault(Suffers);

        /// <summary>Why no action is possible, or null.</summary>
        string Helpless => Play.Dead ? "You are dead." : FirstOf("unconscious", "paralyzed", "petrified", "stunned", "incapacitated") is string n ? "You are " + n + "." : null;
        /// <summary>Why Strength and Dexterity saves fail, or null.</summary>
        string Limp => FirstOf("unconscious", "paralyzed", "petrified", "stunned") is string n ? "You are " + n + "." : null;

        /// <summary>Advantage and disadvantage from conditions. What depends on the enemy (who sees whom) is up to the game.</summary>
        void Hinder(D20Throw roll, Rolls kind, string abilityId)
        {
            void If(string name, bool advantage = false) { if (Suffers(name)) Bend(roll, advantage, name); }
            if (kind == Rolls.Attack)
            {
                If("invisible", true);
                If("blinded");
                If("prone");
                If("restrained");
            }
            if (kind != Rolls.Save)
            {
                If("frightened");
                If("poisoned");
            }
            if (kind == Rolls.Save && abilityId == "ability.dex") If("restrained");
            if (Play.Exhaustion >= (kind == Rolls.Check ? 1 : 3)) Bend(roll, false, "exhaustion");
        }

        /// <summary>In feet, with what slows or stops the character now.</summary>
        public int Speed => Play.Dead || Play.Exhaustion >= 5 || FirstOf("grappled", "restrained", "paralyzed", "petrified", "stunned", "unconscious") != null ? 0
            : Play.Exhaustion >= 2 ? Sheet.Speed / 2 : Sheet.Speed;

        /// <summary>Why the condition does nothing to this character, or null.</summary>
        string ImmuneTo(string id)
        {
            if (Sheet.ConditionImmunities.Contains(id)) return "A magic item keeps it away.";
            if (id == Frightened && Sheet.FeatureIds.Contains(Ids.AuraOfCourage)) return "Aura of Courage";
            if (id == Poisoned && Sheet.FeatureIds.Contains(Ids.PurityOfBody)) return "Purity of Body";
            if (id == Poisoned && Suffers("petrified")) return "Petrified";
            if ((id == Charmed || id == Frightened) && Play.Raging && Sheet.FeatureIds.Contains(Ids.MindlessRage)) return "Mindless Rage";
            return null;
        }

        // ---------- For the game ----------
        /// <summary>From a spell, a monster, a trap. "condition.exhaustion" adds one level.</summary>
        public RollCard AddCondition(string id)
        {
            if (!(data.Find(id) is Condition condition)) return null;
            if (id == Exhausted) return Exhaust(1);
            if (ImmuneTo(id) is string why) return new RollCard { Title = condition.Name, Headline = "Immune", Notes = { why } };
            if (Play.Conditions.Contains(id)) return ConditionCard(id);
            return Do(() =>
            {
                Play.Conditions.Add(id);
                if (id == Unconscious && !Play.Conditions.Contains(Prone)) Play.Conditions.Add(Prone);
                var card = ConditionCard(id);
                card.Actions.Clear();
                card.Bad = id != "condition.invisible";
                if (Helpless != null && Play.Concentration != null)
                {
                    card.Notes.Add("Concentration on " + ConcentrationName + " ends.");
                    Play.Concentration = null;
                }
                if (id == Unconscious && Play.Raging) card.Notes.Add("The rage ends." + EndRage());
                return card;
            });
        }

        public RollCard RemoveCondition(string id)
        {
            if (id == Exhausted) return Exhaust(-1);
            if (!Play.Conditions.Contains(id)) return null;
            return Do(() =>
            {
                Play.Conditions.RemoveAll(c => c == id);
                return new RollCard { Title = data.Find(id)?.Name, Headline = id == Prone ? "Back on your feet" : "Over" };
            });
        }

        /// <summary>Levels of exhaustion more (+) or fewer (−).</summary>
        public RollCard Exhaust(int levels)
        {
            if (levels == 0 || Play.Dead || Play.Exhaustion + levels < 0) return ConditionCard(Exhausted);
            return Do(() =>
            {
                Tire(levels);
                var card = ConditionCard(Exhausted);
                card.Actions.Clear();
                card.Bad = levels > 0;
                return card;
            });
        }

        void Tire(int levels)
        {
            int now = HitPoints;
            Play.Exhaustion = Math.Max(0, Math.Min(6, Play.Exhaustion + levels));
            // The maximum may be halved, or whole again: what is left stays, up to the new maximum.
            Play.HitPointsLost = Math.Max(0, MaxHitPoints - now);
            if (Play.Exhaustion < 6) return;
            Play.HitPointsLost = MaxHitPoints;
            Play.Dead = true;
            Play.Stable = Play.Raging = Play.Frenzied = false;
            Play.Concentration = null;
        }

        /// <summary>Returns what to say about it: "" or " The frenzy leaves…".</summary>
        string EndRage()
        {
            bool tired = Play.Raging && Play.Frenzied;
            Play.Raging = Play.Frenzied = false;
            if (!tired) return "";
            Tire(1);
            return " The frenzy leaves one level of exhaustion.";
        }

        // ---------- On the sheet ----------
        static readonly string[] ExhaustionLevels =
            { "Disadvantage on ability checks.", "Speed halved.", "Disadvantage on attacks and saves.", "Hit point maximum halved.", "Speed 0.", "Death." };

        /// <summary>What it does, and what the player can do about it.</summary>
        public RollCard ConditionCard(string id)
        {
            var card = new RollCard { Title = data.Find(id)?.Name, Quiet = true };
            if (id == Exhausted)
            {
                card.Subtitle = Play.Exhaustion == 0 ? "Not exhausted" : "Level " + Play.Exhaustion + " of 6. A long rest takes one level away.";
                card.Notes.AddRange(ExhaustionLevels.Take(Play.Exhaustion == 6 ? 6 : Play.Exhaustion));
                return card;
            }
            card.Notes.AddRange(rules.Describe(id).SelectMany(t => t.Split('\n')).Select(t => t.TrimStart('\u2022', ' ')));
            if (id == Prone && Play.Conditions.Contains(Prone) && Helpless == null)
                card.Actions.Add(new CardAction { Label = "Stand up", Main = true, Run = _ =>
                {
                    if (Speed == 0) return Refuse("Prone", "You cannot stand up", "Your speed is 0.");
                    var up = RemoveCondition(Prone);
                    up.Notes.Add("It takes half of your movement: " + Speed / 2 + " ft.");
                    return up;
                } });
            if (id == Prone && Play.Conditions.Contains(Prone) && Helpless == null) StandPerk(card);
            return card;
        }
    }
}
