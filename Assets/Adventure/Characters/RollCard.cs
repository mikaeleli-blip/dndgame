using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Adventure.Characters
{
    /// <summary>What the sheet shows after a click: a roll, a cast spell, a rest... with what can be done next.</summary>
    public sealed class RollCard
    {
        public string Title, Subtitle;
        /// <summary>Null when no d20 was rolled.</summary>
        public D20Throw D20;
        public List<DiceThrow> Dice = new List<DiceThrow>();
        /// <summary>One strong line: "Critical hit", "Stable", "No spell slots left". May be null.</summary>
        public string Headline;
        public bool Bad;
        public List<string> Notes = new List<string>();
        public List<CardAction> Actions = new List<CardAction>();
        /// <summary>Not null: show a number field that starts with this; the actions get its value.</summary>
        public int? Amount;
        /// <summary>True when only details changed since the card before, so the dice need not tumble again.</summary>
        public bool Quiet;
    }

    public sealed class CardAction
    {
        public string Label;
        public bool Main;
        /// <summary>Still there after adding advantage or disadvantage.</summary>
        public bool Stays;
        /// <summary>Gets the card's amount; returns the next card, or null to close.</summary>
        public Func<int, RollCard> Run;
    }

    /// <summary>A d20 with its bonus. Advantage can still be added after the roll: then the second die is rolled.</summary>
    public sealed class D20Throw
    {
        /// <summary>"to hit", "check", "save".</summary>
        public string Name;
        public int First, Modifier;
        public int? Second;
        public bool Advantage, Disadvantage;
        /// <summary>Why: "Disadvantage: Chain mail", "Lucky: a 1 rolled again".</summary>
        public List<string> Reasons = new List<string>();
        internal bool LuckyUsed;

        public bool TwoDice => Advantage != Disadvantage && Second.HasValue;
        public int Kept => !TwoDice ? First : Advantage ? Math.Max(First, Second.Value) : Math.Min(First, Second.Value);
        /// <summary>The die counts as at least this (Reliable Talent). 0 = no such rule.</summary>
        public int Floor;
        public string FloorName = "Reliable Talent";
        public bool Raised => Kept < Floor;
        public int Total => Math.Max(Kept, Floor) + Modifier;
    }

    /// <summary>Damage or healing dice. On a critical hit the dice are doubled, not the bonus.</summary>
    public sealed class DiceThrow
    {
        /// <summary>"slashing damage", "hit points", "sneak attack".</summary>
        public string Name;
        public DiceText Text;
        public List<int> Faces = new List<int>(), CriticalFaces = new List<int>();
        public bool Critical;
        public int Total => Math.Max(0, Faces.Sum() + (Critical ? CriticalFaces.Sum() : 0) + Text.Flat);
        /// <summary>"1d8 + 3: 6 + 3", with the extra dice of a critical hit.</summary>
        public string Working
        {
            get
            {
                var parts = Faces.Concat(Critical ? CriticalFaces : new List<int>()).Select(f => f.ToString(CultureInfo.InvariantCulture)).ToList();
                if (parts.Count == 0) return "";
                string sum = string.Join(" + ", parts);
                return Text.Flat == 0 ? sum : sum + (Text.Flat < 0 ? " \u2212 " : " + ") + Math.Abs(Text.Flat);
            }
        }
    }

    /// <summary>"2d6 + 3", "1d8 + MOD", "20" taken apart.</summary>
    public struct DiceText
    {
        /// <summary>(count, sides)</summary>
        public List<(int count, int sides)> Dice;
        public int Flat;

        /// <summary>'mod' replaces MOD. Unreadable parts throw FormatException: the compendium check and the tests see to it that there are none.</summary>
        public static DiceText Parse(string text, int mod = 0)
        {
            var result = new DiceText { Dice = new List<(int, int)>() };
            string clean = (text ?? "").Replace(" ", "").Replace('\u2212', '-').Replace("-", "+-");
            foreach (var part in clean.Split(new[] { '+' }, StringSplitOptions.RemoveEmptyEntries))
            {
                bool minus = part[0] == '-';
                string body = minus ? part.Substring(1) : part;
                int sign = minus ? -1 : 1, d = body.IndexOf('d');
                if (body == "MOD") result.Flat += sign * mod;
                else if (d < 0) result.Flat += sign * int.Parse(body, NumberStyles.None, CultureInfo.InvariantCulture);
                else if (minus) throw new FormatException("Dice cannot be taken away: " + text);
                else result.Dice.Add((d == 0 ? 1 : int.Parse(body.Substring(0, d), NumberStyles.None, CultureInfo.InvariantCulture),
                    int.Parse(body.Substring(d + 1), NumberStyles.None, CultureInfo.InvariantCulture)));
            }
            return result;
        }
    }
}
