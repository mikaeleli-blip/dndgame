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
                Lucky = "trait.lucky", SavageAttacks = "trait.savage-attacks", NaturalRecovery = "feature.natural-recovery",
                FontOfMagic = "feature.font-of-magic", SorcerousRestoration = "feature.sorcerous-restoration", EldritchMaster = "feature.eldritch-master",
                ReliableTalent = "feature.reliable-talent", FeralInstinct = "feature.feral-instinct", DangerSense = "feature.danger-sense",
                DivineSmite = "feature.divine-smite", ImprovedSmite = "feature.improved-divine-smite", DivineStrike = "feature.divine-strike",
                ColossusSlayer = "feature.hunters-prey-colossus-slayer", AgonizingBlast = "feature.eldritch-invocation-agonizing-blast",
                EmpoweredEvocation = "feature.empowered-evocation", ElementalAffinity = "feature.elemental-affinity", PotentCantrip = "feature.potent-cantrip",
                SupremeHealing = "feature.supreme-healing", IndomitableMight = "feature.indomitable-might", Frenzy = "feature.frenzy", MindlessRage = "feature.mindless-rage",
                AuraOfCourage = "feature.aura-of-courage", PurityOfBody = "feature.purity-of-body", UseMagicDevice = "feature.use-magic-device";
        }

        /// <summary>For the tests: these must exist.</summary>
        public static readonly string[] KnownFeatures =
        {
            Ids.Rage, Ids.SecondWind, Ids.LayOnHands, Ids.Inspiration, Ids.ArcaneRecovery, Ids.DarkBlessing, Ids.DiscipleOfLife,
            Ids.BreathWeapon, Ids.RelentlessEndurance, Ids.Lucky, Ids.SavageAttacks, Ids.NaturalRecovery, Ids.FontOfMagic,
            Ids.SorcerousRestoration, Ids.EldritchMaster, Ids.ReliableTalent, Ids.FeralInstinct, Ids.DangerSense, Ids.DivineSmite, Ids.ImprovedSmite,
            Ids.DivineStrike, Ids.ColossusSlayer, Ids.AgonizingBlast, Ids.EmpoweredEvocation, Ids.ElementalAffinity, Ids.PotentCantrip,
            Ids.SupremeHealing, Ids.IndomitableMight, Ids.Frenzy, Ids.MindlessRage, Ids.AuraOfCourage, Ids.PurityOfBody, Ids.UseMagicDevice,
        };

        FeatureUses UsesOf(string id)
        {
            var def = data.Find(id);
            return def is ClassFeature f ? f.Resource ?? f.Uses : def is Background b ? b.Feature?.Uses : (def as RacialTrait)?.Uses;
        }

        const string Once = "once:";
        /// <summary>The key in UsesSpent of a spell that is cast without a slot once per rest.</summary>
        static string OnceKey(SpellLine s) => Once + s.OncePer + ":" + s.Id;
        IEnumerable<SpellLine> OnceSpells => Sheet.RacialSpells.Concat(Sheet.Spellcasting?.Special ?? Enumerable.Empty<SpellLine>()).Where(s => s?.OncePer != null);

        /// <summary>How many uses or points it has in all; null when it is not limited.</summary>
        public int? Uses(string id)
        {
            if (id == null) return null;
            if (id.StartsWith(Once, StringComparison.Ordinal)) return OnceSpells.Any(s => OnceKey(s) == id) ? 1 : (int?)null;
            if (!Sheet.FeatureIds.Contains(id) || Unlimited(id)) return null;
            if (id == Ids.BreathWeapon) return Math.Max(1, Sheet.BreathWeapon?.Usage?.Times ?? 1);
            var uses = UsesOf(id);
            if (uses == null) return null;
            if ((uses.Count ?? From(uses.CountFrom)) is int n) return Math.Max(uses.Minimum ?? 0, n * (uses.Multiplier ?? 1) + (uses.Plus ?? 0));
            return null;
        }

        IEnumerable<UsesChange> ChangesOf(string id) => Sheet.FeatureIds.Select(f => (data.Find(f) as ClassFeature)?.UsesChange).Where(c => c?.Features?.Contains(id) == true);

        /// <summary>Limited before, without limit now: rage at level 20, the archdruid's Wild Shape.</summary>
        public bool Unlimited(string id) => id != null && Sheet.FeatureIds.Contains(id)
            && (UsesOf(id)?.CountFrom == "rageCount" && Sheet.LevelTable?.UnlimitedRages == true || ChangesOf(id).Any(c => c.Unlimited == true));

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

        /// <summary>Uses are counted under the first version of a feature, so a better one at a new level keeps the count.</summary>
        int Spent(string id) => Play.UsesSpent.TryGetValue(rules.FirstVersion(id), out int n) ? n : 0;

        public int UsesLeft(string id) => Unlimited(id) ? int.MaxValue : Uses(id) is int max ? Math.Max(0, max - Spent(id)) : 0;

        string RechargeOf(string id)
        {
            if (id.StartsWith(Once, StringComparison.Ordinal)) return id.Split(':')[1];
            return id == Ids.BreathWeapon ? "short-rest" : ChangesOf(id).Select(c => c.Recharge).FirstOrDefault(r => r != null) ?? UsesOf(id)?.Recharge;
        }

        void Spend(string id, int count = 1)
        {
            if (!Unlimited(id)) Play.UsesSpent[rules.FirstVersion(id)] = Math.Min(Uses(id) ?? 0, Spent(id) + count);
        }

        /// <summary>What it costs from another feature's pool (Flurry of Blows: 1 ki); null when nothing, or when the amount varies.</summary>
        (string pool, int amount)? CostOf(string id)
        {
            var spends = (data.Find(id) as ClassFeature)?.Spends;
            if (spends?.Amount == null || !Sheet.FeatureIds.Contains(spends.Feature)) return null;
            // The version the character has now knows how many there are.
            string now = Sheet.Features.Select(f => f.RefId).FirstOrDefault(f => rules.FirstVersion(f) == rules.FirstVersion(spends.Feature)) ?? spends.Feature;
            return (now, spends.Amount.Value);
        }

        /// <summary>"3/5" for the sheet, "any" without limit, null when there is nothing to count.</summary>
        public string UsesText(string id) => Unlimited(id) ? "any" : Uses(id) is int max ? UsesLeft(id) + "/" + max : null;

        /// <summary>Whether a click does something; other features only have their text.</summary>
        public bool CanUse(string id) => Uses(id) != null || Unlimited(id) || id != null && Sheet.FeatureIds.Contains(id) && (id == Ids.DarkBlessing || CostOf(id) != null);

        static string PoolName(string unit, int n) => unit == null ? n == 1 ? "use" : "uses" : unit == "hit-point" ? n == 1 ? "point" : "points" : unit.Replace('-', ' ') + (n == 1 ? "" : "s");

        RollCard UseFromPool(FeatureLine f, string pool, int amount)
        {
            string name = data.Find(pool)?.Name, unit = UsesOf(pool)?.Unit;
            if (UsesLeft(pool) < amount) return Refuse(f.Name, "Not enough left", "It takes " + amount + " " + PoolName(unit, amount) + " of " + name + ". Back after a " + (RechargeOf(pool) == "short-rest" ? "short or long" : "long") + " rest.");
            return Do(() =>
            {
                Spend(pool, amount);
                string time = Activation(f.RefId);
                var card = new RollCard { Title = f.Name, Subtitle = (time == null ? "" : time + ". ") + amount + " " + PoolName(unit, amount) + " used, " + (Unlimited(pool) ? "no limit" : UsesLeft(pool) + " left") };
                card.Notes.AddRange(f.Description.Take(2).Select(Shortened));
                return card;
            });
        }

        /// <summary>The first sentences of a rule, for a card. The hover text has all of it.</summary>
        static string Shortened(string text)
        {
            if (text.Length <= 260) return text;
            int end = text.LastIndexOf(". ", 260, StringComparison.Ordinal);
            return end > 60 ? text.Substring(0, end + 1) : text.Substring(0, 257).TrimEnd() + "\u2026";
        }

        public RollCard Use(FeatureLine f)
        {
            string id = f.RefId, first = rules.FirstVersion(id);
            if (Helpless is string still && Activation(id) != null && !(id == Ids.Rage && Play.Raging) && id != Ids.RelentlessEndurance) return Refuse(f.Name, "You cannot act", still);
            if (Uses(id) == null && !Unlimited(id) && CostOf(id) is (string pool, int amount)) return UseFromPool(f, pool, amount);
            if (id == Ids.DarkBlessing)
            {
                var blessing = Temporary(Math.Max(1, Mod("ability.cha") + Sheet.Level));
                blessing.Title = f.Name;
                blessing.Notes.Insert(0, "For bringing an enemy to 0 hit points.");
                return blessing;
            }
            if (id == Ids.Rage && Play.Raging)
                return Do(() =>
                {
                    string tired = EndRage();
                    var over = new RollCard { Title = f.Name, Headline = "The rage is over", Quiet = true };
                    if (tired.Length > 0) over.Notes.Add(tired.Trim());
                    return over;
                });
            if (UsesLeft(id) <= 0) return Refuse(f.Name, "Nothing left", "Back after a " + (RechargeOf(id) == "short-rest" ? "short or long" : "long") + " rest.");
            if (UsePerk(f) is RollCard perk) return perk;
            switch (id)
            {
                case Ids.LayOnHands: return LayOnHands();
                case Ids.FontOfMagic: return FontOfMagic();
                case Ids.ArcaneRecovery: case Ids.NaturalRecovery: return RecoverSlots(id);
                case Ids.RelentlessEndurance: return Down && !Play.Dead ? RelentlessEndurance() : Refuse(f.Name, "Not needed now", "It is offered when damage takes you to 0 hit points.");
            }
            return Do(() =>
            {
                Spend(id);
                var card = new RollCard { Title = f.Name, Subtitle = Unlimited(id) ? "No limit" : UsesLeft(id) + " of " + Uses(id) + " left" };
                string time = Activation(id);
                if (time != null) card.Subtitle = time + ". " + card.Subtitle;
                switch (first)
                {
                    case Ids.EldritchMaster:
                        Play.SlotsSpent.Clear();
                        card.Headline = "All pact slots are back";
                        break;
                    case Ids.Rage:
                        Play.Raging = true;
                        card.Headline = "Raging";
                        if (Play.Concentration != null) card.Notes.Add("Concentration on " + ConcentrationName + " ends.");
                        Play.Concentration = null;
                        card.Notes.Add("Advantage on Strength checks and saves, +" + (Sheet.LevelTable?.RageDamageBonus ?? 0) + " damage with Strength melee attacks: the sheet adds them.");
                        card.Notes.Add("Half damage from bludgeoning, piercing and slashing. Click Rage again when it ends.");
                        if (Sheet.FeatureIds.Contains(Ids.Frenzy))
                            card.Actions.Add(new CardAction { Label = "Frenzy", Run = _ => Do(() =>
                            {
                                Play.Frenzied = true;
                                return new RollCard { Title = "Frenzy", Headline = "Raging in a frenzy", Notes = { "One melee weapon attack as a bonus action on each of your turns after this one.", "One level of exhaustion when the rage ends." } };
                            }) });
                        if (Sheet.FeatureIds.Contains(Ids.MindlessRage) && Play.Conditions.RemoveAll(c => c == Charmed || c == Frightened) > 0) card.Notes.Add("Mindless Rage: no longer charmed or frightened.");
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
                    default:
                        card.Notes.AddRange(f.Description.Take(2).Select(Shortened));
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

        RollCard RecoverSlots(string id)
        {
            string name = data.Find(id)?.Name;
            var slots = RecoverableSlots();
            if (UsesLeft(id) <= 0) return null;
            if (slots.Count == 0) return Refuse(name, "No used slots to recover");
            return Do(() =>
            {
                Spend(id);
                foreach (int level in slots) Play.SlotsSpent[level]--;
                return new RollCard { Title = name, Subtitle = "Once a day, after a short rest", Headline = string.Join(", ", slots.GroupBy(l => l).Select(g => Count(g.Count(), "level " + g.Key + " slot"))) + " back" };
            });
        }

        /// <summary>Sorcery points into used slots, and slots into points.</summary>
        RollCard FontOfMagic()
        {
            int points = UsesLeft(Ids.FontOfMagic), max = Uses(Ids.FontOfMagic) ?? 0;
            var card = new RollCard { Title = data.Find(Ids.FontOfMagic)?.Name, Subtitle = "Bonus action. " + points + " of " + Count(max, "sorcery point") + " left", Quiet = true };
            void Offer(string label, int spend, int level, int slot, string done) => card.Actions.Add(new CardAction { Label = label, Run = _ => Do(() =>
            {
                Play.UsesSpent[Ids.FontOfMagic] = Math.Max(0, Math.Min(max, Spent(Ids.FontOfMagic) + spend));
                Play.SlotsSpent[level] = Slots(level) - SlotsLeft(level) + slot;
                return new RollCard { Title = card.Title, Headline = done, Subtitle = UsesLeft(Ids.FontOfMagic) + " of " + Count(max, "sorcery point") + " left" };
            }) });
            foreach (var c in Sheet.LevelTable?.CreatingSpellSlots ?? new List<SpellSlotCost>())
                if (c.SorceryPointCost <= points && SlotsLeft(c.SpellSlotLevel) < Slots(c.SpellSlotLevel))
                    Offer("Level " + c.SpellSlotLevel + " slot for " + c.SorceryPointCost, c.SorceryPointCost, c.SpellSlotLevel, -1, "A level " + c.SpellSlotLevel + " slot is back");
            for (int level = 1; level <= 9; level++)
                if (SlotsLeft(level) > 0 && points < max) Offer(Count(level, "point") + " for a level " + level + " slot", -level, level, 1, "Up to " + Count(level, "sorcery point") + " back");
            card.Notes.Add(card.Actions.Count == 0 ? "Nothing to change now: all slots and points are there." : "Turn points into a slot you have used, or a slot into points.");
            return card;
        }
    }
}
