using System;
using Adventure;
using static Adventure.RollKind;
using static Adventure.RollOutcome;

static class Program
{
    static int assertions;

    static void Expect(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
        assertions++;
    }

    static void Reject<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { assertions++; return; }
        throw new Exception("Expected " + typeof(T).Name);
    }

    static void Main()
    {
        for (int score = 1; score <= 30; score++)
            Expect(D20.AbilityModifier(score) == (int)Math.Floor(score / 2.0) - 5, "Ability modifier");
        for (int level = 1; level <= 20; level++)
            Expect(D20.ProficiencyBonus(level) == 2 + (level - 1) / 4, "Proficiency bonus");

        foreach (var advantage in new[] { false, true })
        foreach (var disadvantage in new[] { false, true })
        {
            bool pair = advantage != disadvantage;
            Expect(D20.Passive(3, advantage, disadvantage) ==
                13 + (advantage ? 5 : 0) - (disadvantage ? 5 : 0), "Passive check");
            int successes = 0;
            for (int a = 1; a <= 20; a++)
            for (int b = 1; b <= 20; b++)
            {
                int calls = 0;
                var roll = D20.Roll(Check, 4, 15, advantage, disadvantage, () => ++calls == 1 ? a : b);
                int expected = !pair ? a : advantage ? Math.Max(a,b) : Math.Min(a,b);
                Expect(calls == (pair ? 2 : 1), "Die count");
                Expect(roll.First == a && roll.Second == (pair ? b : (int?)null), "Raw dice");
                Expect(roll.Kept == expected && roll.Total == expected + 4, "Selected die");
                Expect(roll.Kind == Check && roll.Modifier == 4 && roll.Target == 15, "Request details");
                Expect(roll.Outcome == (expected >= 11 ? Success : Failure), "Check result");
                if (roll.Outcome == Success) successes++;
            }
            Expect(successes == (!pair ? 200 : advantage ? 300 : 100), "Distribution at 50% base odds");
        }

        D20Result Single(RollKind kind, int face, int mod, int target = 15) =>
            D20.Resolve(kind, mod, target, false, false, face);
        foreach (var kind in new[] { Check, Save })
        {
            Expect(Single(kind, 1, 14).Outcome == Success, "Ordinary natural 1 can succeed");
            Expect(Single(kind, 20, -6).Outcome == Failure, "Ordinary natural 20 can fail");
            Expect(Single(kind, 12, 3).Outcome == Success, "Meet DC");
        }
        Expect(Single(Attack, 1, 30).Outcome == Miss, "Natural one misses");
        Expect(Single(Attack, 20, -10).Outcome == CriticalHit, "Natural twenty crits");
        Expect(Single(Attack, 19, 1).Outcome == Hit, "Modified twenty is ordinary");
        Expect(Single(Attack, 10, 5).Outcome == Hit, "Meet AC");
        Expect(D20.Resolve(Attack, 0, 15, false, true, 20, 13).Outcome == Miss, "Discarded crit");
        Expect(D20.Resolve(Attack, 0, 15, true, false, 1, 20).Outcome == CriticalHit, "Kept crit");
        var order = Single(RollKind.Initiative, 1, -3);
        Expect(order.Outcome == RollOutcome.Initiative && order.Total == -2, "Initiative has no pass/fail");
        Expect(Single(DeathSave, 1, 15).Outcome == DoubleFailure, "Death save natural one");
        Expect(Single(DeathSave, 20, -15).Outcome == RegainHitPoint, "Death save natural twenty");
        Expect(Single(DeathSave, 9, 1).Outcome == DeathSuccess, "Death saving throw bonus");
        Expect(Single(DeathSave, 9, 0, 1).Outcome == DeathFailure, "Death saving throw DC");
        Expect(Single(DeathSave, 10, 0, 30).Target == 10, "Fixed DC 10");

        Reject<ArgumentException>(() => D20.Resolve(Check, 0, 10, true, false, 5));
        Reject<ArgumentException>(() => D20.Resolve(Check, 0, 10, true, true, 5, 7));
        Reject<ArgumentOutOfRangeException>(() => Single(Check, 0, 0));
        Reject<ArgumentOutOfRangeException>(() => D20.Resolve(Save, 0, 10, true, false, 4, 21));
        Reject<ArgumentOutOfRangeException>(() => Single((RollKind)99, 1, 0));
        Reject<ArgumentNullException>(() => D20.Roll(Check, 0, 10, false, false, null));
        Reject<ArgumentOutOfRangeException>(() => D20.AbilityModifier(0));
        Reject<ArgumentOutOfRangeException>(() => D20.ProficiencyBonus(21));
        Console.WriteLine($"D20 passed {assertions} assertions.");
    }
}
