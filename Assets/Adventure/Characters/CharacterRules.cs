using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>
    /// The builder's rules (D&amp;D 5e 2014, SRD 5.1) without any Unity code: which choices a draft has open, what each
    /// change does, what is missing, and the finished numbers.
    ///
    /// Reading (Steps, Slots, Validate, Compute) never throws and never changes the draft; choices that no longer apply
    /// are ignored there and removed by the next change. Rules the compendium has only as prose are in Exceptions.
    /// </summary>
    public sealed partial class CharacterRules
    {
        public Compendium Data { get; }
        public CharacterRules(Compendium data) { Data = data ?? throw new ArgumentNullException(nameof(data)); }

        // ---------- Slides ----------
        /// <summary>The slides this draft needs, in order. Spells only for classes that cast at level 1.</summary>
        public IReadOnlyList<BuilderStep> Steps(CharacterDraft d)
        {
            var steps = new List<BuilderStep> { BuilderStep.Race, BuilderStep.Class, BuilderStep.Abilities, BuilderStep.Background, BuilderStep.Equipment };
            if (CastsAt(Data.Find(d.ClassId) as CharacterClass, CreationLevel)) steps.Add(BuilderStep.Spells);
            steps.Add(BuilderStep.Bio);
            steps.Add(BuilderStep.Review);
            return steps;
        }

        /// <summary>The open choices of one slide, children right after their parent.</summary>
        public IReadOnlyList<ChoiceSlot> Slots(CharacterDraft d, BuilderStep step) =>
            Resolve(d).Nodes.Where(n => !n.Hidden && n.Slot.Choose > 0 && n.Slot.Step == step).Select(BuildSlot).ToList();

        // ---------- Changes (each removes choices that no longer apply) ----------
        /// <summary>Null clears it; an unknown id is ignored (this goes for all five setters).</summary>
        public void SetRace(CharacterDraft d, string raceId)
        {
            if (d.RaceId != raceId && (raceId == null || Data.Find(raceId) is Race))
            {
                d.RaceId = raceId;
                d.SubraceId = null;
            }
            Prune(d);
        }

        public void SetSubrace(CharacterDraft d, string subraceId)
        {
            if (subraceId == null || SubracesOf(d.RaceId).Any(s => s.Id == subraceId)) d.SubraceId = subraceId;
            Prune(d);
        }

        /// <summary>A new class starts over with its subclass, class choices, class gear, purchases and spells.</summary>
        public void SetClass(CharacterDraft d, string classId)
        {
            if (d.ClassId != classId && (classId == null || Data.Find(classId) is CharacterClass))
            {
                d.ClassId = classId;
                d.SubclassId = null;
                d.Purchases?.Clear();
                if (d.Choices != null)
                    foreach (var key in d.Choices.Keys.Where(k => k.StartsWith(ClassPrefix, StringComparison.Ordinal)
                        || k.StartsWith(ClassGearPrefix, StringComparison.Ordinal) || k.StartsWith(SpellsPrefix, StringComparison.Ordinal)).ToList())
                        d.Choices.Remove(key);
            }
            Prune(d);
        }

        public void SetSubclass(CharacterDraft d, string subclassId)
        {
            if (subclassId == null || SubclassesAtLevel1(d.ClassId).Any(s => s.Id == subclassId)) d.SubclassId = subclassId;
            Prune(d);
        }

        public void SetBackground(CharacterDraft d, string backgroundId)
        {
            if (backgroundId == null || Data.Find(backgroundId) is Background) d.BackgroundId = backgroundId;
            Prune(d);
        }

        /// <summary>Subraces to choose from (empty = none). A subrace is required when there is one.</summary>
        public IReadOnlyList<Subrace> SubracesOf(string raceId) =>
            raceId == null ? (IReadOnlyList<Subrace>)Array.Empty<Subrace>() : Data.Subraces.Where(s => s.Race == raceId).ToList();

        /// <summary>Subclasses chosen at level 1 (cleric, sorcerer, warlock), otherwise empty.</summary>
        public IReadOnlyList<Subclass> SubclassesAtLevel1(string classId)
        {
            if (classId == null) return Array.Empty<Subclass>();
            var all = Data.Subclasses.Where(s => s.Class == classId).ToList();
            // A subclass that already has a level 1 row means the class chooses at level 1.
            return all.Any(s => LevelRow(classId, s.Id, 1) != null) ? all : (IReadOnlyList<Subclass>)Array.Empty<Subclass>();
        }

        /// <summary>
        /// Click on an option: picks it, or unpicks it when it is picked (with AllowDuplicates it adds until full, and
        /// Remove takes one away). In a full choose-1 slot it replaces the pick; in another full slot it does nothing.
        /// Blocked options cannot be picked. Returns true when the draft changed.
        /// </summary>
        public bool Pick(CharacterDraft d, string slotKey, string optionKey)
        {
            bool changed = Prune(d);
            var node = FindNode(d, slotKey);
            var entry = node?.Entries.Find(e => e.Key == optionKey);
            if (entry == null) return changed;

            var picks = new List<string>(node.Valid);
            var slot = node.Slot;
            if (!slot.AllowDuplicates && picks.Contains(optionKey)) picks.Remove(optionKey);
            else
            {
                if (entry.Blocked != null) return changed;
                if (picks.Count >= slot.Choose)
                {
                    if (slot.Choose != 1) return changed;
                    picks.Clear();
                }
                picks.Add(optionKey);
            }
            d.Choices[slotKey] = picks;
            Prune(d);
            return true;
        }

        /// <summary>Take one pick of this option away.</summary>
        public bool Remove(CharacterDraft d, string slotKey, string optionKey)
        {
            bool changed = Prune(d);
            if (slotKey == null || FindNode(d, slotKey) == null || !d.Choices.TryGetValue(slotKey, out var picks)) return changed;
            int i = picks.LastIndexOf(optionKey);
            if (i < 0) return changed;
            picks.RemoveAt(i);
            Prune(d);
            return true;
        }

        Node FindNode(CharacterDraft d, string slotKey) => Resolve(d).Nodes.Find(n => !n.Hidden && n.Slot.Key == slotKey);

        /// <summary>
        /// Remove everything from the draft that no longer applies: unknown ids, choices whose slot is gone, options that
        /// are not available any more, picks over the limit. Every change does this; call it yourself after editing a
        /// draft by hand. Returns true when something was removed.
        /// </summary>
        public bool Prune(CharacterDraft d)
        {
            bool changed = false;
            if (d.BaseScores == null) d.BaseScores = new Dictionary<string, int>();
            if (d.Purchases == null) d.Purchases = new Dictionary<string, int>();
            if (d.Choices == null) d.Choices = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
            if (d.Rolls == null) d.Rolls = new List<int[]>();

            if (d.RaceId != null && !(Data.Find(d.RaceId) is Race)) { d.RaceId = null; changed = true; }
            if (d.SubraceId != null && SubracesOf(d.RaceId).All(s => s.Id != d.SubraceId)) { d.SubraceId = null; changed = true; }
            if (d.ClassId != null && !(Data.Find(d.ClassId) is CharacterClass)) { d.ClassId = null; changed = true; }
            if (d.SubclassId != null && SubclassesAtLevel1(d.ClassId).All(s => s.Id != d.SubclassId)) { d.SubclassId = null; changed = true; }
            if (d.BackgroundId != null && !(Data.Find(d.BackgroundId) is Background)) { d.BackgroundId = null; changed = true; }
            if (d.AlignmentId != null && !(Data.Find(d.AlignmentId) is Alignment)) { d.AlignmentId = null; changed = true; }
            foreach (var id in d.BaseScores.Keys.Where(k => !(Data.Find(k) is Ability)).ToList()) { d.BaseScores.Remove(id); changed = true; }
            foreach (var kv in d.Purchases.Where(p => p.Value <= 0 || !IsForSale(Data.Find(p.Key) as Gear)).ToList()) { d.Purchases.Remove(kv.Key); changed = true; }

            var valid = Resolve(d).Picks;
            foreach (var key in d.Choices.Keys.ToList())
            {
                if (!valid.TryGetValue(key, out var keep)) d.Choices.Remove(key);
                else if (d.Choices[key] == null || !keep.SequenceEqual(d.Choices[key])) d.Choices[key] = keep;
                else continue;
                changed = true;
            }
            return changed;
        }
    }
}
