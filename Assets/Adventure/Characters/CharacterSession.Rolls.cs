using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Checks, saves, attacks and spells.
    public sealed partial class CharacterSession
    {
        /// <summary>Spells whose dice the compendium has only in its text.</summary>
        static readonly Dictionary<string, (string dice, string name)> SpellDice = new Dictionary<string, (string, string)>
        {
            ["spell.sleep"] = ("5d8", "hit points of creatures fall asleep"),
            ["spell.color-spray"] = ("6d10", "hit points of creatures are blinded"),
            ["spell.bless"] = ("1d4", "to add to an attack or save"),
            ["spell.bane"] = ("1d4", "to take from an attack or save"),
            ["spell.guidance"] = ("1d4", "to add to one ability check"),
            ["spell.resistance"] = ("1d4", "to add to one saving throw"),
            ["spell.hunters-mark"] = ("1d6", "extra damage"),
        };

        public static IEnumerable<string> SpellsWithOwnDice => SpellDice.Keys;

        int Mod(string abilityId) => Sheet.Abilities.Find(a => a.Id == abilityId)?.Modifier ?? 0;

        // ---------- Dice ----------
        int Face(int sides)
        {
            int face = die(sides);
            if (face < 1 || face > sides) throw new InvalidOperationException("A d" + sides + " rolled " + face);
            return face;
        }

        D20Throw Throw(string name, int modifier)
        {
            var roll = new D20Throw { Name = name, Modifier = modifier };
            roll.First = D20Face(roll);
            return roll;
        }

        /// <summary>Halflings roll a 1 again, once.</summary>
        int D20Face(D20Throw roll)
        {
            int face = Face(20);
            if (face != 1 || roll.LuckyUsed || !Sheet.FeatureIds.Contains(Ids.Lucky)) return face;
            roll.LuckyUsed = true;
            roll.Reasons.Add("Lucky: a 1 rolled again");
            return Face(20);
        }

        void Bend(D20Throw roll, bool advantage, string reason = null)
        {
            if (advantage) roll.Advantage = true;
            else roll.Disadvantage = true;
            if (reason != null) roll.Reasons.Add((advantage ? "Advantage: " : "Disadvantage: ") + reason);
            if (roll.Advantage != roll.Disadvantage && roll.Second == null) roll.Second = D20Face(roll);
        }

        DiceThrow Roll(string text, int flat, string name, int mod = 0)
        {
            var dice = DiceText.Parse(text, mod);
            dice.Flat += flat;
            var roll = new DiceThrow { Name = name, Text = dice };
            foreach (var (count, sides) in dice.Dice)
                for (int i = 0; i < count; i++) roll.Faces.Add(Face(sides));
            return roll;
        }

        /// <summary>The extra dice are rolled the first time they are needed.</summary>
        void SetCritical(DiceThrow roll, bool critical, int extraOfFirst = 0)
        {
            roll.Critical = critical;
            if (!critical || roll.CriticalFaces.Count > 0) return;
            foreach (var (count, sides) in roll.Text.Dice)
                for (int i = 0; i < count; i++) roll.CriticalFaces.Add(Face(sides));
            for (int i = 0; i < extraOfFirst && roll.Text.Dice.Count > 0; i++) roll.CriticalFaces.Add(Face(roll.Text.Dice[0].sides));
        }

        /// <summary>
        /// A card with a d20 on it. 'finish' fills in what depends on the roll, and is asked again when advantage or
        /// disadvantage is added afterwards.
        /// </summary>
        RollCard D20Card(string title, string subtitle, D20Throw roll, Action<RollCard> finish = null, bool again = false)
        {
            var card = new RollCard { Title = title, Subtitle = subtitle, D20 = roll, Quiet = again };
            card.Notes.AddRange(roll.Reasons);
            if (roll.Advantage && roll.Disadvantage) card.Notes.Add("Advantage and disadvantage cancel out.");
            finish?.Invoke(card);
            void Offer(bool advantage) => card.Actions.Add(new CardAction
            {
                Label = advantage ? "Advantage" : "Disadvantage",
                Run = _ =>
                {
                    Bend(roll, advantage);
                    var next = D20Card(title, subtitle, roll, finish, true);
                    next.Actions.AddRange(card.Actions.Where(a => a.Stays));
                    return next;
                },
            });
            if (!roll.Advantage) Offer(true);
            if (!roll.Disadvantage) Offer(false);
            return card;
        }

        /// <summary>From Shift and Ctrl on the click.</summary>
        void Bend(D20Throw roll, bool? advantage)
        {
            if (advantage is bool a) Bend(roll, a);
        }

        // ---------- Checks and saves ----------
        void RageHelps(D20Throw roll, string abilityId)
        {
            if (Play.Raging && abilityId == "ability.str") Bend(roll, true, "raging");
        }

        public RollCard Check(AbilityLine a, bool? advantage = null)
        {
            var roll = Throw("check", a.Modifier);
            RageHelps(roll, a.Id);
            Bend(roll, advantage);
            return D20Card(a.FullName + " check", null, roll);
        }

        public RollCard Skill(SkillLine s, bool? advantage = null)
        {
            var roll = Throw("check", s.Modifier);
            RageHelps(roll, Sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Id);
            if (s.Disadvantage != null) Bend(roll, false, s.Disadvantage);
            Bend(roll, advantage);
            return D20Card(s.Name, s.AbilityName + " check", roll);
        }

        public RollCard Initiative(bool? advantage = null)
        {
            var roll = Throw("initiative", Sheet.Initiative);
            Bend(roll, advantage);
            return D20Card("Initiative", null, roll);
        }

        public RollCard Save(AbilityLine a, bool? advantage = null)
        {
            var roll = Throw("save", a.Save);
            RageHelps(roll, a.Id);
            Bend(roll, advantage);
            return D20Card(a.FullName + " save", a.SaveProficient ? "Proficient" : null, roll, card => card.Notes.AddRange(SaveNotes(a.Id)));
        }

        /// <summary>"Dwarven Resilience: advantage against poison". It depends on the danger, so the player decides.</summary>
        IEnumerable<string> SaveNotes(string abilityId)
        {
            foreach (var trait in Sheet.FeatureIds.OrderBy(x => x, StringComparer.Ordinal).Select(data.Find).OfType<RacialTrait>())
                foreach (var s in trait.SaveAdvantages ?? new List<SaveAdvantage>())
                    if (s.Abilities == null || s.Abilities.Count == 0 || s.Abilities.Contains(abilityId))
                        yield return trait.Name + ": advantage" + (s.Against == null ? "" : " against " + (data.Find(s.Against)?.Name.ToLowerInvariant() ?? s.Against));
        }

        RollCard ConcentrationSave(int dc)
        {
            var con = Sheet.Abilities.Find(a => a.Id == "ability.con");
            if (Play.Concentration == null || con == null) return null;
            // Losing the spell is a click, because advantage may still be added.
            return D20Card("Concentration", "Constitution save, DC " + dc, Throw("save", con.Save), card =>
            {
                bool kept = card.D20.Total >= dc;
                card.Headline = kept ? "You keep " + ConcentrationName : "You lose " + ConcentrationName;
                card.Bad = !kept;
                if (!kept) card.Actions.Add(new CardAction { Label = "End the spell", Main = true, Run = _ => StopConcentrating() });
            });
        }

        public RollCard StopConcentrating()
        {
            if (Play.Concentration == null) return null;
            string name = ConcentrationName;
            return Do(() =>
            {
                Play.Concentration = null;
                return new RollCard { Title = name, Headline = "No longer concentrating", Quiet = true };
            });
        }

        // ---------- Attacks ----------
        public RollCard Attack(AttackLine a, bool? advantage = null)
        {
            var roll = Throw("to hit", a.AttackBonus);
            if (a.Disadvantage != null) Bend(roll, false, a.Disadvantage);
            Bend(roll, advantage);
            var damage = new List<DiceThrow>();
            bool twoHands = a.TwoHanded;
            if (a.Dice != null) damage.Add(Roll(a.Dice, a.DamageModifier, Named(a.DamageType)));
            bool rage = Play.Raging && a.Melee && a.AbilityId == "ability.str";
            if (rage && Sheet.LevelTable?.RageDamageBonus is int bonus && damage.Count > 0) damage[0].Text.Flat += bonus;
            string style = Sheet.FeatureIds.FirstOrDefault(f => f.EndsWith("fighting-style-great-weapon-fighting", StringComparison.Ordinal));
            var rerolled = new HashSet<DiceThrow>();
            var used = new HashSet<string>();

            void Finish(RollCard card)
            {
                bool critical = Critical(card, damage, a.Melee && a.Weapon && Sheet.FeatureIds.Contains(Ids.SavageAttacks) ? 1 : 0);
                if (rage) card.Notes.Add("Rage: +" + (Sheet.LevelTable?.RageDamageBonus ?? 0) + " damage");
                if (twoHands && a.Melee && style != null && damage.Count > 0)
                {
                    int before = damage[0].Total;
                    RerollLow(damage[0].Faces, damage[0], rerolled);
                    if (critical) RerollLow(damage[0].CriticalFaces, damage[0], null);
                    if (damage[0].Total != before) card.Notes.Add("Great Weapon Fighting: 1s and 2s rolled again");
                }
                void Extra(string label, Action add) => card.Actions.Add(new CardAction { Label = label, Run = _ =>
                {
                    used.Add(label);
                    add();
                    return D20Card(a.Name, null, roll, Finish, true);
                } });
                if (!twoHands && a.TwoHandedDice != null)
                    Extra("In two hands", () =>
                    {
                        twoHands = true;
                        int flat = damage[0].Text.Flat - (used.Contains("Dueling +2") ? 2 : 0);
                        damage[0] = Roll(a.TwoHandedDice, flat, damage[0].Name);
                    });
                if (a.Weapon && Sheet.LevelTable?.SneakAttack is DiceSpec sneak && (a.Finesse || !a.Melee) && !used.Contains("Sneak Attack"))
                    Extra("Sneak Attack", () => damage.Add(Roll(sneak.ToString(), 0, "sneak attack damage")));
                if (a.Weapon && a.Melee && !twoHands && damage.Count > 0 && !used.Contains("Dueling +2")
                    && Sheet.FeatureIds.Any(f => f.EndsWith("fighting-style-dueling", StringComparison.Ordinal)))
                    Extra("Dueling +2", () => damage[0].Text.Flat += 2);
            }
            return D20Card(a.Name, a.Proficient ? null : "Not proficient", roll, Finish);
        }

        static string Named(string type) => type == null ? "damage" : type + " damage";

        /// <summary>Headline and dice for the natural roll. Returns whether it is a critical hit.</summary>
        bool Critical(RollCard card, List<DiceThrow> damage, int extraDice = 0)
        {
            bool critical = card.D20.Kept == 20;
            for (int i = 0; i < damage.Count; i++) SetCritical(damage[i], critical, i == 0 ? extraDice : 0);
            card.Dice.AddRange(damage);
            if (critical) card.Headline = "Critical hit";
            else if (card.D20.Kept == 1) { card.Headline = "A 1 always misses"; card.Bad = true; }
            return critical;
        }

        void RerollLow(List<int> faces, DiceThrow roll, HashSet<DiceThrow> done)
        {
            // The dice of an attack are rerolled once; the extra dice of a critical hit when they appear.
            if (done != null ? !done.Add(roll) : !greatCriticals.Add(faces)) return;
            int at = 0;
            foreach (var (count, sides) in roll.Text.Dice)
                for (int i = 0; i < count && at < faces.Count; i++, at++)
                    if (faces[at] <= 2) faces[at] = Face(sides);
        }
        readonly HashSet<List<int>> greatCriticals = new HashSet<List<int>>();

        // ---------- Spells ----------
        /// <summary>Unprepared spells in the spellbook can only be cast as rituals.</summary>
        public bool CanCast(SpellLine s, bool onlyRitual = false) => data.Find(s?.Id) is Spell spell && (!onlyRitual || spell.Ritual);

        static readonly HashSet<string> RitualCasters = new HashSet<string> { "class.bard", "class.cleric", "class.druid", "class.wizard" };

        public RollCard Cast(SpellLine line, bool ritual = false, bool? advantage = null)
        {
            if (!(data.Find(line.Id) is Spell spell)) return null;
            if (Play.Raging) return Refuse(spell.Name, "No spells while raging");
            int slot = 0;
            if (spell.Level > 0 && !ritual)
            {
                for (int level = spell.Level; level <= 9 && slot == 0; level++) if (SlotsLeft(level) > 0) slot = level;
                if (slot == 0)
                {
                    var none = Refuse(spell.Name, "No spell slot left", Sheet.Spellcasting?.PactMagic == true ? "Pact slots come back after a short or long rest." : "Slots come back after a long rest.");
                    if (spell.Ritual && RitualCasters.Contains(draft.ClassId)) none.Actions.Add(new CardAction { Label = "Cast as a ritual", Main = true, Run = _ => Cast(line, true) });
                    return none;
                }
            }
            bool changes = slot > 0 || spell.Concentration;
            RollCard Build()
            {
                string ended = null;
                if (slot > 0) Play.SlotsSpent[slot] = Slots(slot) - SlotsLeft(slot) + 1;
                if (spell.Concentration)
                {
                    if (Play.Concentration != null && Play.Concentration != spell.Id) ended = ConcentrationName;
                    Play.Concentration = spell.Id;
                }
                return SpellCard(line, spell, Math.Max(slot, spell.Level), slot, ritual, advantage, ended);
            }
            var before = Play.Copy();
            var card = changes ? Do(Build) : Build();
            if (slot > 0 && spell.Ritual && RitualCasters.Contains(draft.ClassId))
                card.Actions.Insert(0, new CardAction { Label = "As a ritual instead", Stays = true, Run = _ =>
                {
                    draft.Play = before;
                    Changed?.Invoke();
                    return Cast(line, true);
                } });
            return card;
        }

        RollCard SpellCard(SpellLine line, Spell spell, int level, int slot, bool ritual, bool? advantage, string ended)
        {
            int mod = Mod(line.AbilityId), attack = Sheet.ProficiencyBonus + mod;
            string subtitle = ritual ? "Ritual: 10 minutes longer, no slot"
                : slot == 0 ? "Cantrip" : "Level " + slot + (Sheet.Spellcasting.PactMagic ? " pact slot used, " : " slot used, ") + SlotsLeft(slot) + " left";
            var roll = spell.AttackTypes.Count > 0 ? Throw("to hit", attack) : null;
            var dice = new List<DiceThrow>();
            foreach (var d in spell.Damage)
            {
                var table = spell.IsCantrip ? d.AtCharacterLevel : d.AtSlotLevel;
                string text = At(table, spell.IsCantrip ? Sheet.Level : level);
                if (text == null) continue;
                int times = d.Instances == null ? 1 : Math.Max(1, At(d.Instances, spell.IsCantrip ? Sheet.Level : level));
                for (int i = 0; i < times; i++) dice.Add(Roll(text, 0, Named(data.Find(d.TypeId)?.Name.ToLowerInvariant()) + (times > 1 ? ", " + (i + 1) + " of " + times : ""), mod));
            }
            DiceThrow healing = null, temporary = null;
            if (At(spell.Healing?.AtSlotLevel, level) is string heal)
            {
                bool life = level > 0 && Sheet.FeatureIds.Contains(Ids.DiscipleOfLife);
                dice.Add(healing = Roll(heal, life ? 2 + level : 0, "hit points" + (life ? ", Disciple of Life included" : ""), mod));
            }
            if (At(spell.TemporaryHitPoints?.AtSlotLevel, level) is string temp)
                dice.Add(temporary = Roll(temp, 0, "temporary hit points", mod));
            if (SpellDice.TryGetValue(spell.Id, out var own)) dice.Add(Roll(own.dice, 0, own.name));

            void Finish(RollCard card)
            {
                if (card.D20 != null) Critical(card, dice);
                else card.Dice.AddRange(dice);
                if (spell.SaveAbilityIds.Count > 0)
                    card.Notes.Insert(0, string.Join(" or ", spell.SaveAbilityIds.Select(id => (data.Find(id) as Ability)?.FullName)) + " save, DC " + (8 + attack)
                        + (spell.SaveSuccess == "half" ? ": half damage on a success" : spell.SaveSuccess == "none" ? ": no effect on a success" : ""));
                card.Notes.Add(string.Join(", ", new[] { spell.CastingTime, spell.Range, spell.Duration }.Where(x => !string.IsNullOrEmpty(x))));
                if (spell.MaterialCost != null) card.Notes.Add("Needs: " + spell.Material);
                if (spell.Concentration) card.Notes.Add("You concentrate on it" + (ended == null ? "." : "; " + ended + " ends."));
                if (healing != null && Play.HitPointsLost > 0 && !Play.Dead) card.Actions.Add(new CardAction { Label = "Heal yourself", Main = true, Run = _ => Heal(healing.Total) });
                if (temporary != null) card.Actions.Add(new CardAction { Label = "Take them", Main = true, Run = _ => Temporary(temporary.Total) });
            }
            if (roll != null)
            {
                Bend(roll, advantage);
                return D20Card(spell.Name, subtitle, roll, Finish);
            }
            var plain = new RollCard { Title = spell.Name, Subtitle = subtitle };
            Finish(plain);
            return plain;
        }

        /// <summary>The entry for this level or the nearest lower one.</summary>
        static T At<T>(Dictionary<int, T> table, int level)
        {
            if (table == null) return default;
            int best = table.Keys.Where(k => k <= level).DefaultIfEmpty(-1).Max();
            return best < 0 ? default : table[best];
        }
    }
}
