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
            if (roll.Raised) card.Notes.Add("Reliable Talent: " + roll.Kept + " counts as " + roll.Floor);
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
            var luck = roll.Name == "death save" ? null : Luck(roll, () => D20Card(title, subtitle, roll, finish, true));
            if (luck != null) card.Actions.Add(luck);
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

        void ArmorHinders(D20Throw roll, string abilityId)
        {
            if (Sheet.Untrained != null && (abilityId == "ability.str" || abilityId == "ability.dex")) Bend(roll, false, "not proficient with " + Sheet.Untrained);
        }

        public RollCard Check(AbilityLine a, bool? advantage = null)
        {
            var roll = Throw("check", a.Modifier + a.CheckBonus);
            RageHelps(roll, a.Id);
            ArmorHinders(roll, a.Id);
            Hinder(roll, Rolls.Check, a.Id);
            MagicHelps(roll, Rolls.Check, a.Id);
            Bend(roll, advantage);
            return D20Card(a.FullName + " check", null, roll, Might(a.Id));
        }

        public RollCard Skill(SkillLine s, bool? advantage = null)
        {
            var roll = Throw("check", s.Modifier);
            RageHelps(roll, Sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Id);
            ArmorHinders(roll, Sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Id);
            Hinder(roll, Rolls.Check, null);
            MagicHelps(roll, Rolls.Check, Sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Id, s.Id);
            if (s.Disadvantage != null) Bend(roll, false, s.Disadvantage);
            Bend(roll, advantage);
            if (s.Proficient && Sheet.FeatureIds.Contains(Ids.ReliableTalent)) roll.Floor = 10;
            var might = Might(Sheet.Abilities.Find(a => a.FullName == s.AbilityName)?.Id);
            return D20Card(s.Name, s.AbilityName + " check", roll, card =>
            {
                might?.Invoke(card);
                card.Notes.AddRange(MagicCheckNotes(s.Id));
            });
        }

        /// <summary>Indomitable Might: a Strength check is at least the score.</summary>
        Action<RollCard> Might(string abilityId) => abilityId != "ability.str" || !Sheet.FeatureIds.Contains(Ids.IndomitableMight) ? (Action<RollCard>)null : card =>
        {
            int score = Sheet.Abilities.Find(a => a.Id == abilityId).Score ?? 0;
            if (card.D20.Total < score) card.Headline = "Indomitable Might makes it " + score;
        };

        public RollCard Initiative(bool? advantage = null)
        {
            var roll = Throw("initiative", Sheet.Initiative);
            ArmorHinders(roll, "ability.dex");
            Hinder(roll, Rolls.Check, "ability.dex");
            MagicHelps(roll, Rolls.Check, "ability.dex", null, true);
            if (Sheet.FeatureIds.Contains(Ids.FeralInstinct)) Bend(roll, true, "Feral Instinct");
            Bend(roll, advantage);
            return D20Card("Initiative", null, roll);
        }

        public RollCard Save(AbilityLine a, bool? advantage = null)
        {
            if ((a.Id == "ability.str" || a.Id == "ability.dex") && Limp is string limp)
                return new RollCard { Title = a.FullName + " save", Headline = "Fails by itself", Bad = true, Notes = { limp } };
            var roll = Throw("save", a.Save);
            RageHelps(roll, a.Id);
            ArmorHinders(roll, a.Id);
            Hinder(roll, Rolls.Save, a.Id);
            MagicHelps(roll, Rolls.Save, a.Id);
            Bend(roll, advantage);
            return D20Card(a.FullName + " save", a.SaveProficient ? "Proficient" : null, roll, card => card.Notes.AddRange(SaveNotes(a.Id)));
        }

        /// <summary>"Dwarven Resilience: advantage against poison". It depends on the danger, so the player decides.</summary>
        IEnumerable<string> SaveNotes(string abilityId)
        {
            foreach (var note in MagicSaveNotes()) yield return note;
            if (abilityId == "ability.dex" && Sheet.FeatureIds.Contains(Ids.DangerSense)) yield return "Danger Sense: advantage against what you can see, such as traps and spells";
            foreach (var trait in Sheet.FeatureIds.OrderBy(x => x, StringComparer.Ordinal).Select(data.Find).OfType<RacialTrait>())
                foreach (var s in trait.SaveAdvantages ?? new List<SaveAdvantage>())
                    if (s.Abilities == null || s.Abilities.Count == 0 || s.Abilities.Contains(abilityId))
                        yield return trait.Name + ": advantage" + (s.Against == null ? "" : " against " + (data.Find(s.Against)?.Name.ToLowerInvariant() ?? s.Against));
        }

        RollCard ConcentrationSave(int dc)
        {
            var con = Sheet.Abilities.Find(a => a.Id == "ability.con");
            if (Play.Concentration == null || con == null) return null;
            var roll = Throw("save", con.Save);
            Hinder(roll, Rolls.Save, con.Id);
            MagicHelps(roll, Rolls.Save, con.Id);
            // Losing the spell is a click, because advantage may still be added.
            return D20Card("Concentration", "Constitution save, DC " + dc, roll, card =>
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
            if (Helpless is string helpless) return Refuse(a.Name, "You cannot act", helpless);
            if (a.Blocked != null) return ShieldInTheWay(a.Name, a.Blocked);
            bool draws = a.GearId != null && !InHand(a.GearId);
            if (a.AmmunitionId == null && !draws && !Hidden) return Strike(a, advantage);
            if (a.AmmunitionId != null && Has(a.AmmunitionId) == 0) return Refuse(a.Name, "Out of ammunition", "It needs " + Many(a.AmmunitionId) + ".");
            return Do(() =>
            {
                string drawn = draws ? Draw(a.GearId) : null;
                if (a.AmmunitionId != null) Change(i => Add(i, a.AmmunitionId, -1));
                var card = Strike(a, advantage, drawn);
                if (Appear() is string seen) card.Notes.Add(seen);
                return card;
            });
        }

        RollCard Strike(AttackLine a, bool? advantage, string drawn = null)
        {
            var roll = Throw("to hit", a.AttackBonus);
            if (a.Disadvantage != null) Bend(roll, false, a.Disadvantage);
            ArmorHinders(roll, a.AbilityId);
            Hinder(roll, Rolls.Attack, a.AbilityId);
            MagicHelps(roll, Rolls.Attack, a.AbilityId);
            Bend(roll, advantage);
            int left = a.AmmunitionId == null ? 0 : Has(a.AmmunitionId);
            var damage = new List<DiceThrow>();
            bool twoHands = a.TwoHanded;
            if (a.Dice != null) damage.Add(Roll(a.Dice, a.DamageModifier, Named(a.DamageType)));
            if (a.Weapon && a.Melee && Sheet.FeatureIds.Contains(Ids.ImprovedSmite)) damage.Add(Roll("1d8", 0, "radiant damage, Improved Divine Smite"));
            if (a.Extra != null && a.Extra.When == null && !a.Extra.OnTwenty) damage.Add(Roll(a.Extra.Dice, 0, Named(a.Extra.Type)));
            DiceThrow onTwenty = null;
            bool rage = Play.Raging && a.Melee && a.AbilityId == "ability.str";
            if (rage && Sheet.LevelTable?.RageDamageBonus is int bonus && damage.Count > 0) damage[0].Text.Flat += bonus;
            bool greatWeapon = HasStyle("great-weapon-fighting");
            // One melee weapon in one hand and no other weapon; a shield is fine.
            int dueling = a.Weapon && a.Melee && !twoHands && !a.OtherHand && damage.Count > 0 && Sheet.InHand.Count < 2 && HasStyle("dueling") ? 2 : 0;
            if (dueling > 0) damage[0].Text.Flat += dueling;
            var resized = new List<string>();
            if (a.Weapon) Resize(damage, resized);
            var rerolled = new HashSet<DiceThrow>();
            var used = new HashSet<string>();

            void Finish(RollCard card)
            {
                int more = !a.Melee || !a.Weapon ? 0 : (Sheet.FeatureIds.Contains(Ids.SavageAttacks) ? 1 : 0) + (Sheet.LevelTable?.BrutalCriticalDice ?? 0);
                bool critical = Critical(card, damage, more, Sheet.CriticalFrom);
                if (a.Extra?.OnTwenty == true && card.D20.Kept == 20)
                {
                    onTwenty = onTwenty ?? Roll(a.Extra.Dice, 0, "extra " + Named(a.Extra.Type));
                    card.Dice.Add(onTwenty); // not doubled: it is there because of the 20
                    if (rules.Item(a.GearId)?.Is("item.sword-of-life-stealing") == true) card.Actions.Add(new CardAction { Label = "Take " + onTwenty.Total + " temporary hit points", Main = true, Run = _ => Temporary(onTwenty.Total) });
                }
                if (a.AmmunitionId != null) card.Notes.Add(left == 0 ? "That was the last of your " + Many(a.AmmunitionId) + "." : left + " " + (left == 1 ? One(a.AmmunitionId) : Many(a.AmmunitionId)) + " left.");
                if (drawn != null) card.Notes.Add(drawn);
                if (dueling > 0) card.Notes.Add("Dueling: +2 damage");
                card.Notes.AddRange(resized);
                if (rage) card.Notes.Add("Rage: +" + (Sheet.LevelTable?.RageDamageBonus ?? 0) + " damage");
                if (twoHands && a.Melee && greatWeapon && damage.Count > 0)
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
                    return D20Card(a.Name, a.OtherHand ? "Other hand, as a bonus action" : null, roll, Finish, true);
                } });
                if (!twoHands && a.TwoHandedDice != null && Sheet.InHand.Count < 2)
                    Extra("In two hands", () =>
                    {
                        twoHands = true;
                        int flat = damage[0].Text.Flat - dueling;
                        dueling = 0;
                        damage[0] = Roll(a.TwoHandedDice, flat, damage[0].Name);
                    });
                if (a.Extra?.When is string when && !used.Contains(when)) Extra(when, () => damage.Add(Roll(a.Extra.Dice, 0, Named(a.Extra.Type) + ", " + when.ToLowerInvariant())));
                if (a.Weapon && Sheet.LevelTable?.SneakAttack is DiceSpec sneak && (a.Finesse || !a.Melee) && !used.Contains("Sneak Attack"))
                    Extra("Sneak Attack", () => damage.Add(Roll(sneak.ToString(), 0, "sneak attack damage")));
                if (a.Weapon && Sheet.FeatureIds.Contains(Ids.DivineStrike) && !used.Contains("Divine Strike"))
                    Extra("Divine Strike", () => damage.Add(Roll((Sheet.Level >= 14 ? 2 : 1) + "d8", 0, "radiant damage, Divine Strike")));
                if (a.Weapon && Sheet.FeatureIds.Contains(Ids.ColossusSlayer) && !used.Contains("Colossus Slayer"))
                    Extra("Colossus Slayer", () => damage.Add(Roll("1d8", 0, a.DamageType + " damage, Colossus Slayer")));
                if (a.Weapon && a.Melee && Sheet.FeatureIds.Contains(Ids.DivineSmite) && !used.Contains("smite"))
                    for (int level = 1; level <= 9; level++)
                    {
                        int slot = level;
                        if (SlotsLeft(slot) <= 0) continue;
                        card.Actions.Add(new CardAction { Label = "Smite, level " + slot, Run = _ => Do(() =>
                        {
                            used.Add("smite");
                            Play.SlotsSpent[slot] = Slots(slot) - SlotsLeft(slot) + 1;
                            damage.Add(Roll(Math.Min(5, 1 + slot) + "d8", 0, "radiant damage, Divine Smite"));
                            return D20Card(a.Name, "Level " + slot + " slot used, " + SlotsLeft(slot) + " left", roll, Finish, true);
                        }) });
                    }
                MagicHits(card, a, damage, used, left2 => D20Card(a.Name, left2?.TrimEnd('.'), roll, Finish, true));
                if (!twoHands) OtherHand(card, a);
            }
            return D20Card(a.Name, a.OtherHand ? "Other hand, as a bonus action" : a.Proficient ? null : "Not proficient", roll, Finish);
        }

        static string Named(string type) => type == null ? "damage" : type + " damage";

        /// <summary>Headline and dice for the natural roll. Returns whether it is a critical hit.</summary>
        bool Critical(RollCard card, List<DiceThrow> damage, int extraDice = 0, int from = 20)
        {
            bool critical = card.D20.Kept >= from;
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

        /// <param name="atLevel">The slot to use. Null: the lowest that works, or a question when a higher one would do more.</param>
        public RollCard Cast(SpellLine line, bool ritual = false, bool? advantage = null, int? atLevel = null)
        {
            if (!(data.Find(line.Id) is Spell spell)) return null;
            if (Play.Raging) return Refuse(spell.Name, "No spells while raging");
            if (Sheet.Untrained != null) return Refuse(spell.Name, "No spells in this armor", "You are not proficient with " + Sheet.Untrained + ". Take it off to cast.");
            if (Helpless is string helpless) return Refuse(spell.Name, "You cannot act", helpless);
            ritual |= line.RitualOnly;
            bool canRitual = spell.Ritual && RitualCasters.Contains(draft.ClassId);
            int slot = 0, level = spell.Level;
            string how = ritual ? "Ritual: 10 minutes longer, no slot" : spell.Level == 0 ? "Cantrip" : line.AtWill ? "At will, no slot" : null, once = null;
            if (how == null && line.OncePer != null)
            {
                if (UsesLeft(OnceKey(line)) > 0)
                {
                    once = OnceKey(line);
                    level = Math.Max(level, line.CastLevel);
                    how = "At level " + level + ", no slot. Back after a " + (line.OncePer == "short-rest" ? "short or long" : "long") + " rest";
                }
                // A signature spell is prepared as well, so it can still use slots.
                else if (line.OncePer != "short-rest") return Refuse(spell.Name, "Already cast", "Back after a long rest.");
            }
            if (how == null)
            {
                var open = Enumerable.Range(spell.Level, 10 - spell.Level).Where(l => SlotsLeft(l) > 0).ToList();
                if (open.Count == 0)
                {
                    var none = Refuse(spell.Name, "No spell slot left", Sheet.Spellcasting?.PactMagic == true ? "Pact slots come back after a short or long rest." : "Slots come back after a long rest.");
                    if (canRitual) none.Actions.Add(new CardAction { Label = "Cast as a ritual", Main = true, Run = _ => Cast(line, true) });
                    return none;
                }
                if (atLevel == null && open.Count > 1 && spell.HigherLevels.Count > 0)
                {
                    var ask = new RollCard { Title = spell.Name, Subtitle = "Which slot?", Quiet = true };
                    ask.Notes.AddRange(spell.HigherLevels);
                    foreach (int l in open)
                        ask.Actions.Add(new CardAction { Label = "Level " + l + " (" + SlotsLeft(l) + ")", Main = l == open[0], Run = _ => Cast(line, false, advantage, l) });
                    return ask;
                }
                slot = level = atLevel is int wanted && open.Contains(wanted) ? wanted : open[0];
            }
            RollCard Build()
            {
                string ended = null;
                if (once != null) Spend(once);
                if (slot > 0)
                {
                    Play.SlotsSpent[slot] = Slots(slot) - SlotsLeft(slot) + 1;
                    how = "Level " + slot + (Sheet.Spellcasting.PactMagic ? " pact slot used, " : " slot used, ") + SlotsLeft(slot) + " left";
                }
                if (spell.Concentration) ended = Concentrate(spell);
                var cast = SpellCard(line, spell, level, how, advantage, ended, 1);
                if (Appear() is string seen) cast.Notes.Add(seen);
                return cast;
            }
            var before = Play.Copy();
            var card = slot > 0 || once != null || spell.Concentration || Hidden ? Do(Build) : Build();
            if (slot > 0 && canRitual)
                card.Actions.Insert(0, new CardAction { Label = "As a ritual instead", Stays = true, Run = _ =>
                {
                    draft.Play = before;
                    Changed?.Invoke();
                    return Cast(line, true);
                } });
            return card;
        }

        /// <summary>Returns the name of the spell that ends by it, or null.</summary>
        string Concentrate(Spell spell)
        {
            string ended = Play.Concentration != null && Play.Concentration != spell.Id ? ConcentrationName : null;
            Play.Concentration = spell.Id;
            return ended;
        }

        /// <param name="beam">Which of several attacks (Eldritch Blast, Scorching Ray): each has a card of its own.</param>
        RollCard SpellCard(SpellLine line, Spell spell, int level, string how, bool? advantage, string ended, int beam)
        {
            int mod = Mod(line.AbilityId), attack = line.AttackBonus ?? Sheet.ProficiencyBonus + mod + Sheet.SpellAttackBonus, dc = line.SaveDc ?? 8 + Sheet.ProficiencyBonus + mod + Sheet.SpellDcBonus, power = spell.IsCantrip ? Sheet.Level : level, beams = 1;
            var roll = spell.AttackTypes.Count > 0 ? Throw("to hit", attack) : null;
            var dice = new List<DiceThrow>();
            foreach (var d in spell.Damage)
            {
                string text = At(spell.IsCantrip ? d.AtCharacterLevel : d.AtSlotLevel, power);
                if (text == null) continue;
                int times = d.Instances == null ? 1 : Math.Max(1, At(d.Instances, power));
                if (roll != null) { beams = Math.Max(beams, times); times = 1; }
                for (int i = 0; i < times; i++) dice.Add(Roll(text, 0, Named(data.Find(d.TypeId)?.Name.ToLowerInvariant()) + (times > 1 ? ", " + (i + 1) + " of " + times : ""), mod));
            }
            var gains = SpellGains(spell, mod);
            if (dice.Count > 0) dice[0].Text.Flat += gains.Sum(g => g.bonus);
            DiceThrow healing = null, temporary = null;
            if (At(spell.Healing?.AtSlotLevel, level) is string heal)
            {
                bool life = level > 0 && Sheet.FeatureIds.Contains(Ids.DiscipleOfLife);
                dice.Add(healing = Roll(heal, life ? 2 + level : 0, "hit points" + (life ? ", Disciple of Life included" : ""), mod));
                if (Sheet.FeatureIds.Contains(Ids.SupremeHealing))
                {
                    healing.Faces = healing.Text.Dice.SelectMany(x => Enumerable.Repeat(x.sides, x.count)).ToList();
                    gains.Add(("Supreme Healing: every die is at its highest", 0));
                }
            }
            if (At(spell.TemporaryHitPoints?.AtSlotLevel, level) is string temp)
                dice.Add(temporary = Roll(temp, 0, "temporary hit points", mod));
            if (SpellDice.TryGetValue(spell.Id, out var own)) dice.Add(Roll(OwnDice(spell.Id, own.dice, level), 0, own.name));

            void Finish(RollCard card)
            {
                if (card.D20 != null) Critical(card, dice);
                else card.Dice.AddRange(dice);
                if (spell.SaveAbilityIds.Count > 0)
                {
                    bool half = spell.SaveSuccess == "half" || spell.IsCantrip && dice.Count > 0 && Sheet.FeatureIds.Contains(Ids.PotentCantrip);
                    card.Notes.Insert(0, string.Join(" or ", spell.SaveAbilityIds.Select(id => (data.Find(id) as Ability)?.FullName)) + " save, DC " + dc
                        + (half ? ": half damage on a success" : spell.SaveSuccess == "none" ? ": no effect on a success" : ""));
                }
                card.Notes.AddRange(gains.Select(g => g.note));
                card.Notes.Add(string.Join(", ", new[] { spell.CastingTime, spell.Range, spell.Duration }.Where(x => !string.IsNullOrEmpty(x))));
                if (spell.MaterialCost != null) card.Notes.Add("Needs: " + spell.Material);
                if (spell.Concentration) card.Notes.Add("You concentrate on it" + (ended == null ? "." : "; " + ended + " ends."));
                if (HandsFull && !line.FromItem && spell.HasComponent("S")) card.Notes.Add("Your hands are full: it needs a free hand, or a focus that you hold.");
                if (beam < beams)
                    card.Actions.Add(new CardAction { Label = "Attack " + (beam + 1) + " of " + beams, Main = true, Run = _ => SpellCard(line, spell, level, how, null, null, beam + 1) });
                if (healing != null && Play.HitPointsLost > 0 && !Play.Dead) card.Actions.Add(new CardAction { Label = "Heal yourself", Main = true, Run = _ => Heal(healing.Total) });
                if (temporary != null) card.Actions.Add(new CardAction { Label = "Take them", Main = true, Run = _ => Temporary(temporary.Total) });
            }
            string subtitle = beams > 1 ? "Attack " + beam + " of " + beams + ". " + how : how;
            if (roll != null)
            {
                Hinder(roll, Rolls.Attack, line.AbilityId);
                MagicHelps(roll, Rolls.Attack, line.AbilityId);
                Bend(roll, advantage);
                return D20Card(spell.Name, subtitle, roll, Finish);
            }
            var plain = new RollCard { Title = spell.Name, Subtitle = subtitle };
            Finish(plain);
            return plain;
        }

        /// <summary>Sleep and Color Spray grow by two dice per slot level.</summary>
        static string OwnDice(string spellId, string dice, int level)
        {
            int d = dice.IndexOf('d'), count = int.Parse(dice.Substring(0, d));
            return (spellId == "spell.sleep" || spellId == "spell.color-spray" ? count + 2 * (level - 1) : count) + dice.Substring(d);
        }

        /// <summary>Class features that add to a spell's damage, each to one roll.</summary>
        List<(string note, int bonus)> SpellGains(Spell spell, int mod)
        {
            var list = new List<(string, int)>();
            if (spell.Damage.Count == 0) return list;
            if (spell.Id == "spell.eldritch-blast" && Sheet.FeatureIds.Contains(Ids.AgonizingBlast)) list.Add(("Agonizing Blast: +" + Math.Max(0, Mod("ability.cha")), Math.Max(0, Mod("ability.cha"))));
            if (spell.SchoolId == "school.evocation" && spell.ClassIds.Contains("class.wizard") && Sheet.FeatureIds.Contains(Ids.EmpoweredEvocation)) list.Add(("Empowered Evocation: +" + Math.Max(0, mod), Math.Max(0, mod)));
            // "feature.dragon-ancestor-red---fire-damage"
            if (Sheet.FeatureIds.Contains(Ids.ElementalAffinity)
                && Sheet.FeatureIds.Any(f => spell.Damage.Any(d => d.TypeId != null && f.EndsWith("---" + d.TypeId.Substring(d.TypeId.IndexOf('.') + 1) + "-damage", StringComparison.Ordinal))))
                list.Add(("Elemental Affinity: +" + Math.Max(0, Mod("ability.cha")), Math.Max(0, Mod("ability.cha"))));
            return list;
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
