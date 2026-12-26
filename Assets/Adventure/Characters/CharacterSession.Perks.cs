using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // The perks of the backgrounds. Each background has one, counted under the background's id. All but the grave keeper's
    // work once per long rest (backgrounds.json has that); what they do is here.
    public sealed partial class CharacterSession
    {
        static class Perks
        {
            public const string AnsweredPrayer = "background.acolyte", SecondShadow = "background.criminal", ReadItSomewhere = "background.sage",
                HoldTheLine = "background.soldier", HardToKill = "background.survivor", UsedToTheDead = "background.grave-keeper",
                CourtManners = "background.runaway-noble", SteadyHands = "background.bonesetter", HalfLearnedSpell = "background.failed-apprentice",
                RoadInstinct = "background.caravan-guard", BurnedBefore = "background.dragons-captive", MothersCurse = "background.witchs-child",
                GraveLuck = "background.tomb-robber", UpAgain = "background.pit-fighter", NotThisTime = "background.disgraced-squire";
        }

        /// <summary>For perks that are not started from the sheet: where the player finds them.</summary>
        static readonly Dictionary<string, string> WhenOffered = new Dictionary<string, string>
        {
            [Perks.AnsweredPrayer] = "It is offered when you roll a saving throw.",
            [Perks.SecondShadow] = "It is offered when you roll Stealth.",
            [Perks.ReadItSomewhere] = "It is offered when Arcana or History shows 9 or lower.",
            [Perks.HoldTheLine] = "It is offered when you roll a Wisdom save.",
            [Perks.HardToKill] = "It is offered when you roll a death save.",
            [Perks.CourtManners] = "It is offered when you roll Persuasion.",
            [Perks.RoadInstinct] = "It is offered when you roll initiative.",
            [Perks.BurnedBefore] = "It is offered when you roll a Dexterity or Constitution save.",
            [Perks.GraveLuck] = "It is offered when you open a chest.",
            [Perks.UpAgain] = "It is offered when you are prone.",
            [Perks.NotThisTime] = "It works by itself when damage takes you below half of your hit points.",
        };

        /// <summary>For the tests: these must exist.</summary>
        public static readonly string[] KnownPerks = WhenOffered.Keys.Concat(new[] { Perks.UsedToTheDead, Perks.SteadyHands, Perks.HalfLearnedSpell, Perks.MothersCurse }).ToArray();

        bool Ready(string perk) => UsesLeft(perk) > 0;
        string PerkName(string perk) => (data.Find(perk) as Background)?.Feature?.Name;

        /// <summary>A button on the card that spends the perk and shows what comes of it.</summary>
        void Offer(RollCard card, string perk, Func<RollCard> use, string more = null)
        {
            if (!Ready(perk)) return;
            card.Actions.Add(new CardAction
            {
                Label = PerkName(perk) + more,
                Run = _ => !Ready(perk) ? null : Do(() =>
                {
                    Spend(perk);
                    return use();
                }),
            });
        }

        /// <summary>The same roll with a new die, in the same circumstances.</summary>
        D20Throw Again(D20Throw old, string why)
        {
            var roll = Throw(old.Name, old.Modifier);
            roll.Floor = old.Floor;
            roll.FloorName = old.FloorName;
            if (old.Advantage) Bend(roll, true);
            if (old.Disadvantage) Bend(roll, false);
            roll.Reasons.AddRange(old.Reasons.Where(r => r.StartsWith("Advantage", StringComparison.Ordinal) || r.StartsWith("Disadvantage", StringComparison.Ordinal)));
            roll.Reasons.Add(why + ": this roll counts, not the " + old.Total);
            return roll;
        }

        // ---------- Offered on a roll ----------
        void SkillPerks(RollCard card, string skillId, Func<D20Throw, bool, RollCard> show)
        {
            var roll = card.D20;
            string reroll = skillId == "skill.stealth" ? Perks.SecondShadow : skillId == "skill.persuasion" ? Perks.CourtManners : null;
            if (reroll != null) Offer(card, reroll, () => show(Again(roll, PerkName(reroll)), false), ": roll again");
            if ((skillId == "skill.arcana" || skillId == "skill.history") && Math.Max(roll.Kept, roll.Floor) < 10)
                Offer(card, Perks.ReadItSomewhere, () =>
                {
                    roll.Floor = 10;
                    roll.FloorName = PerkName(Perks.ReadItSomewhere);
                    return show(roll, true);
                });
        }

        /// <summary>'show' makes the card again after the roll has changed.</summary>
        void SavePerks(RollCard card, string abilityId, Func<RollCard> show)
        {
            var roll = card.D20;
            Offer(card, Perks.AnsweredPrayer, () => Prayed(roll, show), ": +1d4");
            if (abilityId == "ability.wis") Steady(card, Perks.HoldTheLine, show, ", against fear");
            if (abilityId == "ability.dex" || abilityId == "ability.con") Steady(card, Perks.BurnedBefore, show, ", against breath");
        }

        RollCard Prayed(D20Throw roll, Func<RollCard> show)
        {
            int more = Face(4);
            roll.Modifier += more;
            roll.Reasons.Add(PerkName(Perks.AnsweredPrayer) + ": +" + more);
            return show();
        }

        /// <summary>Advantage from a perk, also after the roll.</summary>
        void Steady(RollCard card, string perk, Func<RollCard> show, string more = null)
        {
            var roll = card.D20;
            if (roll.Advantage) return;
            Offer(card, perk, () =>
            {
                Bend(roll, true, PerkName(perk));
                return show();
            }, more);
        }

        // ---------- Offered at 0 hit points, on damage and when prone ----------
        void DeathPerk(RollCard card)
        {
            if (Ready(Perks.HardToKill)) card.Actions.Add(new CardAction { Label = PerkName(Perks.HardToKill) + ": with advantage", Run = _ => DeathSave(true) });
        }

        void DamagePerks(RollCard card, int before)
        {
            if (Ready(Perks.NotThisTime) && before * 2 >= MaxHitPoints && HitPoints * 2 < MaxHitPoints)
            {
                Spend(Perks.NotThisTime);
                Play.TemporaryHitPoints = Math.Max(Play.TemporaryHitPoints, Sheet.ProficiencyBonus);
                card.Subtitle = HitPointLine();
                card.Notes.Add(PerkName(Perks.NotThisTime) + ": " + Count(Sheet.ProficiencyBonus, "temporary hit point") + ".");
            }
            Offer(card, Perks.MothersCurse, CurseCard);
        }

        RollCard CurseCard() => new RollCard { Title = PerkName(Perks.MothersCurse), Headline = "Your attacker is cursed", Notes = { "Its next attack has disadvantage." } };

        void StandPerk(RollCard card)
        {
            if (Speed > 0) Offer(card, Perks.UpAgain, () =>
            {
                Play.Conditions.RemoveAll(c => c == Prone);
                return new RollCard { Title = PerkName(Perks.UpAgain), Headline = "Back on your feet", Notes = { "It takes only 5 ft of your movement." } };
            }, ": 5 ft");
        }

        // ---------- For the game ----------
        /// <summary>
        /// For chests: ask the player first when CanLootTwice. This spends the perk; then roll the treasure twice and let the
        /// player keep one.
        /// </summary>
        public bool LootTwice()
        {
            if (!CanLootTwice) return false;
            Spend(Perks.GraveLuck);
            Changed?.Invoke();
            return true;
        }

        public bool CanLootTwice => Ready(Perks.GraveLuck);

        // ---------- Clicked on the sheet ----------
        /// <summary>Null when it is no perk.</summary>
        RollCard UsePerk(FeatureLine f)
        {
            if (WhenOffered.TryGetValue(f.RefId, out string when)) return Refuse(f.Name, "Not needed now", when);
            switch (f.RefId)
            {
                case Perks.SteadyHands: return SteadyHands(f);
                case Perks.HalfLearnedSpell: return HalfLearnedSpell(f);
                case Perks.MothersCurse: return Do(() => { Spend(Perks.MothersCurse); return CurseCard(); });
                default: return null;
            }
        }

        RollCard SteadyHands(FeatureLine f)
        {
            const string Kit = "gear.healers-kit";
            if (Helpless is string helpless) return Refuse(f.Name, "You cannot act", helpless);
            if (Has(Kit) == 0) return Refuse(f.Name, "No healer\u2019s kit", "It takes one use of a healer\u2019s kit.");
            return Do(() =>
            {
                Spend(Perks.SteadyHands);
                string left = UseOf(Kit);
                var healing = Roll("1d6", Sheet.ProficiencyBonus, "hit points");
                var card = new RollCard { Title = f.Name, Subtitle = "Action", Dice = { healing }, Notes = { "For you or a creature next to you.", left } };
                if (Play.HitPointsLost > 0) card.Actions.Add(new CardAction { Label = "Heal yourself", Main = true, Run = _ => Heal(healing.Total) });
                return card;
            });
        }

        RollCard HalfLearnedSpell(FeatureLine f)
        {
            if (Helpless is string helpless) return Refuse(f.Name, "You cannot act", helpless);
            if (Play.Raging) return Refuse(f.Name, "No spells while raging");
            if (Sheet.Untrained != null) return Refuse(f.Name, "No spells in this armor", "You are not proficient with " + Sheet.Untrained + ". Take it off to cast.");
            if (!(data.Find("spell.magic-missile") is Spell spell)) return null;
            return Do(() =>
            {
                Spend(Perks.HalfLearnedSpell);
                int face = Face(6);
                if (face == 1) return new RollCard { Title = spell.Name, Subtitle = f.Name, Headline = "It fizzles", Bad = true, Notes = { "The d6 shows a 1: nothing happens." } };
                var card = SpellCard(new SpellLine { Id = spell.Id, Name = spell.Name, Level = 1, AbilityId = "ability.int" }, spell, 1, f.Name + ", no slot", null, null, 1);
                card.Notes.Insert(0, "The d6 shows a " + face + ": the spell works.");
                return card;
            });
        }
    }
}
