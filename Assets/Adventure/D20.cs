using System;

namespace Adventure
{
    public enum RollKind { Check, Attack, Save, Initiative, DeathSave }

    public enum RollOutcome
    {
        Success, Failure, Hit, Miss, CriticalHit, Initiative,
        DeathSuccess, DeathFailure, DoubleFailure, RegainHitPoint
    }

    /// <summary>A single roll with the unmodified dice preserved for display and replay.</summary>
    public readonly struct D20Result
    {
        public RollKind Kind { get; }
        public int First { get; }
        public int? Second { get; }
        public int Kept { get; }
        public int Modifier { get; }
        public int Total { get; }
        /// <summary>DC or Armor Class. Death saves use 10, initiative has no target and stores 0.</summary>
        public int Target { get; }
        public RollOutcome Outcome { get; }

        internal D20Result(RollKind kind, int first, int? second, int kept,
            int modifier, int total, int target, RollOutcome outcome)
        {
            Kind = kind;
            First = first;
            Second = second;
            Kept = kept;
            Modifier = modifier;
            Total = total;
            Target = target;
            Outcome = outcome;
        }
    }

    /// <summary>2014 fifth-edition rolls. See Compendium/SOURCES.md for SRD 5.1 attribution.</summary>
    public static class D20
    {
        /// <summary>Ability scores 1–30. Divide before subtracting to round odd scores down.</summary>
        public static int AbilityModifier(int score)
        {
            if (score < 1 || score > 30) throw new ArgumentOutOfRangeException(nameof(score));
            return score / 2 - 5;
        }

        /// <summary>Use total character level, including all classes.</summary>
        public static int ProficiencyBonus(int level)
        {
            if (level < 1 || level > 20) throw new ArgumentOutOfRangeException(nameof(level));
            return 2 + (level - 1) / 4;
        }

        /// <summary>Passive check score using the combined check modifier and any net advantage.</summary>
        public static int Passive(int modifier, bool advantage = false, bool disadvantage = false)
        {
            int adjustment = advantage == disadvantage ? 0 : advantage ? 5 : -5;
            return checked(modifier + (10 + adjustment));
        }

        /// <summary>Draw one face from 1–20, or two for uncancelled advantage or disadvantage.</summary>
        public static D20Result Roll(RollKind kind, int modifier, int target, bool advantage,
            bool disadvantage, Func<int> die)
        {
            if (die == null) throw new ArgumentNullException(nameof(die));
            ValidateKind(kind);
            int first = die();
            ValidateFace(first, nameof(die));
            int? second = advantage != disadvantage ? die() : (int?)null;
            return Resolve(kind, modifier, target, advantage, disadvantage, first, second);
        }

        /// <summary>
        /// Resolve supplied dice. Supply the second face only when exactly one flag is true.
        /// The modifier is the final bonus or penalty. The caller tracks HP and death save counts.
        /// </summary>
        public static D20Result Resolve(RollKind kind, int modifier, int target, bool advantage,
            bool disadvantage, int first, int? second = null)
        {
            ValidateKind(kind);
            ValidateFace(first, nameof(first));
            if (second.HasValue != (advantage != disadvantage))
                throw new ArgumentException("Supply two dice only for uncancelled advantage or disadvantage.", nameof(second));

            int kept = first;
            if (second.HasValue)
            {
                ValidateFace(second.Value, nameof(second));
                kept = advantage ? Math.Max(first, second.Value) : Math.Min(first, second.Value);
            }
            int total = checked(kept + modifier);
            RollOutcome outcome;
            switch (kind)
            {
                case RollKind.Attack:
                    if (kept == 20) outcome = RollOutcome.CriticalHit;
                    else if (kept == 1) outcome = RollOutcome.Miss;
                    else outcome = total >= target ? RollOutcome.Hit : RollOutcome.Miss;
                    break;
                case RollKind.DeathSave:
                    target = 10;
                    if (kept == 20) outcome = RollOutcome.RegainHitPoint;
                    else if (kept == 1) outcome = RollOutcome.DoubleFailure;
                    else outcome = total >= target ? RollOutcome.DeathSuccess : RollOutcome.DeathFailure;
                    break;
                case RollKind.Initiative:
                    target = 0;
                    outcome = RollOutcome.Initiative;
                    break;
                default: // Ordinary checks and saves have no special natural 1 or 20.
                    outcome = total >= target ? RollOutcome.Success : RollOutcome.Failure;
                    break;
            }
            return new D20Result(kind, first, second, kept, modifier, total, target, outcome);
        }

        static void ValidateFace(int face, string parameter)
        {
            if (face < 1 || face > 20)
                throw new ArgumentOutOfRangeException(parameter, face, "A d20 face must be between 1 and 20.");
        }

        static void ValidateKind(RollKind kind)
        {
            if ((uint)kind > (uint)RollKind.DeathSave) throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }
}
