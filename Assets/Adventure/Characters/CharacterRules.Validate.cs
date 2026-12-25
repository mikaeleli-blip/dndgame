using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    public sealed partial class CharacterRules
    {
        /// <summary>Everything still missing or invalid, in slide order. Empty = can be finished.</summary>
        public IReadOnlyList<BuilderIssue> Validate(CharacterDraft d)
        {
            var issues = new List<BuilderIssue>();
            void Add(BuilderStep step, string message, string slot = null) =>
                issues.Add(new BuilderIssue { Step = step, Message = message, SlotKey = slot });
            var a = Resolve(d);
            void Open(BuilderStep step)
            {
                foreach (var n in a.Nodes)
                    if (n.Slot.Step == step && !n.Hidden && n.Slot.Required && n.Valid.Count < n.Slot.Choose)
                        Add(step, MissingText(n), n.Slot.Key);
            }
            void Unknown(BuilderStep step, string what, string id) => Add(step, "The " + what + " \"" + id + "\" does not exist: choose another");

            // Race
            if (a.Race == null)
            {
                if (d.RaceId == null) Add(BuilderStep.Race, "Choose a race");
                else Unknown(BuilderStep.Race, "race", d.RaceId);
            }
            else if (a.Subrace == null)
            {
                if (d.SubraceId != null) Unknown(BuilderStep.Race, "subrace", d.SubraceId);
                else if (SubracesOf(a.Race.Id).Count > 0) Add(BuilderStep.Race, "Choose a subrace (" + a.Race.Name + ")");
            }
            Open(BuilderStep.Race);

            // Class
            if (d.Level != LevelOf(d)) Add(BuilderStep.Class, "Level " + d.Level + " does not exist: it must be from 1 to " + MaxLevel);
            if (a.Class == null)
            {
                if (d.ClassId == null) Add(BuilderStep.Class, "Choose a class");
                else Unknown(BuilderStep.Class, "class", d.ClassId);
            }
            else if (a.Subclass == null)
            {
                var options = Subclasses(a.Class.Id, a.Level);
                var step = SubclassLevel(a.Class.Id) > 1 ? BuilderStep.Levels : BuilderStep.Class;
                if (d.SubclassId != null) Unknown(step, "subclass", d.SubclassId);
                else if (options.Count > 0)
                {
                    string flavor = string.IsNullOrEmpty(options[0].SubclassFlavor) ? "subclass" : options[0].SubclassFlavor.ToLowerInvariant();
                    Add(step, "Choose " + ("aeiou".IndexOf(flavor[0]) >= 0 ? "an " : "a ") + flavor + " (" + a.Class.Name + ")");
                }
            }
            Open(BuilderStep.Class);

            foreach (var message in ScoreProblems(d)) Add(BuilderStep.Abilities, message);
            Open(BuilderStep.Abilities);

            if (a.Background == null)
            {
                if (d.BackgroundId == null) Add(BuilderStep.Background, "Choose a background");
                else Unknown(BuilderStep.Background, "background", d.BackgroundId);
            }
            Open(BuilderStep.Background);

            Open(BuilderStep.Equipment);
            if (d.EquipmentMode != EquipmentMode.Package)
            {
                foreach (var p in d.Purchases ?? new Dictionary<string, int>())
                    if (!IsForSale(Data.Find(p.Key) as Gear)) Add(BuilderStep.Equipment, "\"" + p.Key + "\" is not for sale: buy or return any item to remove it");
                long left = CopperLeft(d);
                if (left < 0 && a.Class != null) Add(BuilderStep.Equipment, "Return some gear: it costs " + Money(-left) + " too much");
            }

            Open(BuilderStep.Levels);
            Open(BuilderStep.Spells);

            if (string.IsNullOrWhiteSpace(d.Name)) Add(BuilderStep.Bio, "Enter a name");
            if (d.AlignmentId != null && !(Data.Find(d.AlignmentId) is Alignment)) Unknown(BuilderStep.Bio, "alignment", d.AlignmentId);
            return issues;
        }

        /// <summary>"Choose 1 more skill (Fighter)", "Choose (a) a mace or (b) a warhammer (Cleric)".</summary>
        static string MissingText(Node n)
        {
            int missing = n.Slot.Choose - n.Valid.Count;
            string from = " (" + (n.Slot.Source == n.Slot.Title ? n.GrantSource : n.Slot.Source) + ")";
            if (n.Noun != null) return "Choose " + missing + (n.Valid.Count > 0 ? " more " : " ") + Plural(n.Noun, missing) + from;
            string title = n.Slot.Title;
            if (n.Slot.Kind == "equipment" || n.Slot.Kind == "tool") title = char.ToLowerInvariant(title[0]) + title.Substring(1);
            if (n.Slot.Kind == "equipment" && n.Valid.Count == 0 && title[0] != '(' && !Counted.Any(w => title.StartsWith(w, StringComparison.Ordinal)))
                title = ("aeiou".IndexOf(title[0]) >= 0 ? "an " : "a ") + title;
            return "Choose " + (n.Valid.Count > 0 ? missing + " more: " : "") + title + from;
        }

        /// <summary>Titles that need no "a" in front.</summary>
        static readonly string[] Counted = { "a ", "an ", "any ", "one ", "two ", "three " };

        IEnumerable<string> ScoreProblems(CharacterDraft d)
        {
            var scores = d.BaseScores ?? new Dictionary<string, int>();
            if (d.AbilityMethod == AbilityMethod.Roll && !RollsOk(d))
            {
                yield return "Roll the ability scores";
                yield break;
            }
            var missing = Data.Abilities.Where(x => !scores.ContainsKey(x.Id)).Select(x => x.FullName).ToList();
            if (missing.Count == Data.Abilities.Count) yield return "Set the ability scores";
            else if (missing.Count > 0) yield return "Set " + string.Join(", ", missing);

            var set = Data.Abilities.Where(x => scores.ContainsKey(x.Id)).ToList();
            if (UsesPool(d))
            {
                var pool = ScorePool(d).ToList();
                var wrong = set.Where(x => !pool.Remove(scores[x.Id])).ToList();
                if (wrong.Count > 0) yield return "Set " + string.Join(", ", wrong.Select(x => x.FullName)) + " again: the score is not one of the available ones";
                yield break;
            }
            bool points = d.AbilityMethod == AbilityMethod.PointBuy;
            int min = points ? BuilderNumbers.PointBuyMin : BuilderNumbers.CustomMin, max = points ? BuilderNumbers.PointBuyMax : BuilderNumbers.CustomMax;
            foreach (var x in set)
                if (scores[x.Id] < min || scores[x.Id] > max) yield return x.FullName + " must be from " + min + " to " + max;
            if (points && PointsLeft(d) < 0) yield return "Lower the ability scores: " + -PointsLeft(d) + " points too many";
        }

        /// <summary>"12 gp 5 sp".</summary>
        static string Money(long copper) => Join(" ", copper >= 100 ? copper / 100 + " gp" : null,
            copper / 10 % 10 > 0 ? copper / 10 % 10 + " sp" : null, copper % 10 > 0 ? copper % 10 + " cp" : null) ?? "0 gp";
    }
}
