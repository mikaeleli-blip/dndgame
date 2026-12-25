using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Class and racial features with uses, and what using them does.
    public sealed partial class CharacterSession
    {
        /// <summary>Features the code knows by name; all others with uses are only counted.</summary>
        static class Ids
        {
            public const string Rage = "feature.rage", SecondWind = "feature.second-wind", LayOnHands = "feature.lay-on-hands",
                Inspiration = "feature.bardic-inspiration-d6", ArcaneRecovery = "feature.arcane-recovery", DarkBlessing = "feature.dark-ones-blessing",
                DiscipleOfLife = "feature.disciple-of-life", BreathWeapon = "trait.breath-weapon", RelentlessEndurance = "trait.relentless-endurance",
                Lucky = "trait.lucky", SavageAttacks = "trait.savage-attacks";
        }

        /// <summary>For the tests: these must exist.</summary>
        public static readonly string[] KnownFeatures =
        {
            Ids.Rage, Ids.SecondWind, Ids.LayOnHands, Ids.Inspiration, Ids.ArcaneRecovery, Ids.DarkBlessing, Ids.DiscipleOfLife,
            Ids.BreathWeapon, Ids.RelentlessEndurance, Ids.Lucky, Ids.SavageAttacks,
        };

        FeatureUses UsesOf(string id)
        {
            var def = data.Find(id);
            return def is ClassFeature f ? f.Resource ?? f.Uses : (def as RacialTrait)?.Uses;
        }

        /// <summary>How many uses or points it has in all; null when it is not limited.</summary>
        public int? Uses(string id)
        {
            if (id == null || !Sheet.FeatureIds.Contains(id)) return null;
            if (id == Ids.BreathWeapon) return Math.Max(1, Sheet.BreathWeapon?.Usage?.Times ?? 1);
            var uses = UsesOf(id);
            if (uses == null) return null;
            if ((uses.Count ?? From(uses.CountFrom)) is int n) return Math.Max(uses.Minimum ?? 0, n * (uses.Multiplier ?? 1) + (uses.Plus ?? 0));
            return null;
        }

        int? From(string source)
        {
            var t = Sheet.LevelTable;
            switch (source)
            {
                case null: return null;
                case "classLevel": return Sheet.Level;
                case "rageCount": return t?.RageCount;
                case "kiPoints": return t?.KiPoints;
                case "sorceryPoints": return t?.SorceryPoints;
                case "channelDivinityCharges": return t?.ChannelDivinityCharges;
                case "actionSurges": return t?.ActionSurges;
                case "indomitableUses": return t?.IndomitableUses;
                default: return source.StartsWith("ability.", StringComparison.Ordinal) ? Mod(source) : (int?)null;
            }
        }

        public int UsesLeft(string id) => Uses(id) is int max ? max - (Play.UsesSpent.TryGetValue(id, out int n) ? n : 0) : 0;

        string RechargeOf(string id) => id == Ids.BreathWeapon ? "short-rest" : UsesOf(id)?.Recharge;

        void Spend(string id, int count = 1) => Play.UsesSpent[id] = Math.Min(Uses(id) ?? 0, (Play.UsesSpent.TryGetValue(id, out int n) ? n : 0) + count);

        /// <summary>Whether a click does something; other features only have their text.</summary>
        public bool CanUse(string id) => Uses(id) != null || id == Ids.DarkBlessing && Sheet.FeatureIds.Contains(id);

        public RollCard Use(FeatureLine f)
        {
            string id = f.RefId;
            if (id == Ids.DarkBlessing)
            {
                var blessing = Temporary(Math.Max(1, Mod("ability.cha") + Sheet.Level));
                blessing.Title = f.Name;
                blessing.Notes.Insert(0, "For bringing an enemy to 0 hit points.");
                return blessing;
            }
            if (id == Ids.Rage && Play.Raging)
                return Do(() => { Play.Raging = false; return new RollCard { Title = f.Name, Headline = "The rage is over", Quiet = true }; });
            if (UsesLeft(id) <= 0) return Refuse(f.Name, "Nothing left", "Back after a " + (RechargeOf(id) == "short-rest" ? "short or long" : "long") + " rest.");
            switch (id)
            {
                case Ids.LayOnHands: return LayOnHands();
                case Ids.ArcaneRecovery: return ArcaneRecovery();
                case Ids.RelentlessEndurance: return Down && !Play.Dead ? RelentlessEndurance() : Refuse(f.Name, "Not needed now", "It is offered when damage takes you to 0 hit points.");
            }
            return Do(() =>
            {
                Spend(id);
                var card = new RollCard { Title = f.Name, Subtitle = UsesLeft(id) + " of " + Uses(id) + " left" };
                string time = Activation(id);
                if (time != null) card.Subtitle = time + ". " + card.Subtitle;
                switch (id)
                {
                    case Ids.Rage:
                        Play.Raging = true;
                        card.Headline = "Raging";
                        if (Play.Concentration != null) card.Notes.Add("Concentration on " + ConcentrationName + " ends.");
                        Play.Concentration = null;
                        card.Notes.Add("Advantage on Strength checks and saves, +" + (Sheet.LevelTable?.RageDamageBonus ?? 0) + " damage with Strength melee attacks: the sheet adds them.");
                        card.Notes.Add("Half damage from bludgeoning, piercing and slashing. Click Rage again when it ends.");
                        break;
                    case Ids.SecondWind:
                        var wind = Roll("1d10", Sheet.Level, "hit points");
                        card.Dice.Add(wind);
                        Regain(wind.Total);
                        card.Notes.Add(HitPointLine());
                        break;
                    case Ids.Inspiration:
                        string inspiration = "d" + (Sheet.LevelTable?.BardicInspirationDie ?? 6);
                        card.Headline = "Give a " + inspiration + " to a friend";
                        card.Notes.Add("Within 10 minutes they can add it to one check, attack or save.");
                        card.Actions.Add(new CardAction { Label = "Roll the " + inspiration, Main = true, Run = _ =>
                            new RollCard { Title = f.Name, Dice = { Roll(inspiration, 0, "to add") } } });
                        break;
                    case Ids.BreathWeapon:
                        var b = Sheet.BreathWeapon;
                        foreach (var d in b?.Damage ?? new List<LeveledDamage>()) card.Dice.Add(Roll(d.DiceAt(Sheet.Level), 0, Named(data.Find(d.DamageType)?.Name.ToLowerInvariant())));
                        if (b?.Dc != null)
                            card.Notes.Add((data.Find(b.Dc.DcType) as Ability)?.FullName + " save, DC " + (8 + Mod(b.Dc.SourceAbility) + Sheet.ProficiencyBonus) + (b.Dc.SuccessType == "half" ? ": half damage on a success" : ""));
                        break;
                }
                return card;
            });
        }

        string Activation(string id)
        {
            switch (((data.Find(id) as ClassFeature)?.Activation ?? (data.Find(id) as RacialTrait)?.Activation)?.Unit)
            {
                case "action": return "Action";
                case "bonus-action": return "Bonus action";
                case "reaction": return "Reaction";
                default: return null;
            }
        }

        RollCard LayOnHands(int amount = 1)
        {
            int left = UsesLeft(Ids.LayOnHands);
            var card = new RollCard { Title = "Lay on Hands", Subtitle = "Action. " + left + " of " + Uses(Ids.LayOnHands) + " points left", Quiet = true };
            if (left <= 0) return card;
            card.Amount = Math.Max(1, Math.Min(amount, left));
            RollCard Give(int points, Func<string> what) => Do(() =>
            {
                Spend(Ids.LayOnHands, points);
                string done = what();
                return new RollCard { Title = "Lay on Hands", Headline = done, Subtitle = UsesLeft(Ids.LayOnHands) + " of " + Uses(Ids.LayOnHands) + " points left" };
            });
            if (Play.HitPointsLost > 0 && !Play.Dead)
                card.Actions.Add(new CardAction { Label = "Heal yourself", Main = true, Run = n =>
                {
                    int points = Math.Min(Math.Min(n, left), Play.HitPointsLost);
                    return points <= 0 ? LayOnHands() : Give(points, () => Count(Regain(points), "hit point") + " regained");
                } });
            card.Actions.Add(new CardAction { Label = "Heal another", Main = Play.HitPointsLost == 0, Run = n => n <= 0 ? LayOnHands() : Give(Math.Min(n, left), () => "They regain " + Count(Math.Min(n, left), "hit point")) });
            if (left >= 5) card.Actions.Add(new CardAction { Label = "Cure, 5 points", Run = _ => Give(5, () => "One disease or poison cured") });
            return card;
        }

        RollCard RelentlessEndurance() => Do(() =>
        {
            Spend(Ids.RelentlessEndurance);
            Regain(1);
            return new RollCard { Title = "Relentless Endurance", Headline = "Still standing with 1 hit point" };
        });

        /// <summary>Highest slots first, together at most half the level (rounded up), none above level 5.</summary>
        List<int> RecoverableSlots()
        {
            var slots = new List<int>();
            int room = (Sheet.Level + 1) / 2;
            for (int level = 5; level >= 1; level--)
                for (int i = Slots(level) - SlotsLeft(level); i > 0 && level <= room; i--)
                {
                    slots.Add(level);
                    room -= level;
                }
            return slots;
        }

        RollCard ArcaneRecovery()
        {
            var slots = RecoverableSlots();
            if (UsesLeft(Ids.ArcaneRecovery) <= 0) return null;
            if (slots.Count == 0) return Refuse("Arcane Recovery", "No used slots to recover");
            return Do(() =>
            {
                Spend(Ids.ArcaneRecovery);
                foreach (int level in slots) Play.SlotsSpent[level]--;
                return new RollCard { Title = "Arcane Recovery", Subtitle = "Once a day, after a short rest", Headline = string.Join(", ", slots.GroupBy(l => l).Select(g => Count(g.Count(), "level " + g.Key + " slot"))) + " back" };
            });
        }
    }
}
