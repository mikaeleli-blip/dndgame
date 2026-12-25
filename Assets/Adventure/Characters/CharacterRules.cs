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
        /// <summary>
        /// The slides this draft needs, in order. Spells only for classes that cast at this level; Equipment not for a character
        /// that was finished before, unless a choice came open again.
        /// </summary>
        public IReadOnlyList<BuilderStep> Steps(CharacterDraft d)
        {
            var steps = new List<BuilderStep> { BuilderStep.Race, BuilderStep.Class, BuilderStep.Abilities, BuilderStep.Background };
            if (!d.Started || Slots(d, BuilderStep.Equipment).Any(s => s.Required && !s.Done)) steps.Add(BuilderStep.Equipment);
            if (LevelOf(d) > 1) steps.Add(BuilderStep.Levels);
            if (CastsAt(Data.Find(d.ClassId) as CharacterClass, LevelOf(d))) steps.Add(BuilderStep.Spells);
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
            if (d.ClassId != classId && !ClassFixed(d) && (classId == null || Data.Find(classId) is CharacterClass))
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

        /// <summary>Whether the class can no longer change (see CharacterDraft.Started). A class that is gone can be replaced.</summary>
        public bool ClassFixed(CharacterDraft d) => d.Started && Data.Find(d.ClassId) is CharacterClass;

        /// <summary>The same for the background: it gives gear and gold too.</summary>
        public bool BackgroundFixed(CharacterDraft d) => d.Started && Data.Find(d.BackgroundId) is Background;

        /// <summary>Starting gear that was chosen stays; only a choice that came open again can be made.</summary>
        static bool GearFixed(CharacterDraft d, Node n) => d.Started && n.Slot.Step == BuilderStep.Equipment && n.Valid.Count >= n.Slot.Choose;

        public void SetSubclass(CharacterDraft d, string subclassId)
        {
            if (subclassId == null || Subclasses(d.ClassId, LevelOf(d)).Any(s => s.Id == subclassId)) d.SubclassId = subclassId;
            Prune(d);
        }

        public void SetBackground(CharacterDraft d, string backgroundId)
        {
            if (!BackgroundFixed(d) && (backgroundId == null || Data.Find(backgroundId) is Background)) d.BackgroundId = backgroundId;
            Prune(d);
        }

        /// <summary>Subraces to choose from (empty = none). A subrace is required when there is one.</summary>
        public IReadOnlyList<Subrace> SubracesOf(string raceId) =>
            raceId == null ? (IReadOnlyList<Subrace>)Array.Empty<Subrace>() : Data.Subraces.Where(s => s.Race == raceId).ToList();

        /// <summary>Subclasses chosen at level 1 (cleric, sorcerer, warlock), otherwise empty.</summary>
        public IReadOnlyList<Subclass> SubclassesAtLevel1(string classId) => Subclasses(classId, 1);

        /// <summary>Subclasses to choose from at this level: empty before the level at which the class chooses.</summary>
        public IReadOnlyList<Subclass> Subclasses(string classId, int level) =>
            classId == null || level < SubclassLevel(classId) ? (IReadOnlyList<Subclass>)Array.Empty<Subclass>() : Data.Subclasses.Where(s => s.Class == classId).ToList();

        readonly Dictionary<string, int> subclassLevels = new Dictionary<string, int>();
        /// <summary>The level at which the class chooses its subclass: the first row of any of them. int.MaxValue without subclasses.</summary>
        public int SubclassLevel(string classId)
        {
            if (!subclassLevels.TryGetValue(classId, out int level))
                subclassLevels[classId] = level = Data.All<ClassLevel>().Where(l => l.Class == classId && l.Subclass != null).Select(l => l.Level).DefaultIfEmpty(int.MaxValue).Min();
            return level;
        }

        // ---------- Level ----------
        /// <summary>The numbers that grow at a level, in words: "Proficiency bonus +3", "Spell slots: 4 of level 1, 2 of level 2".</summary>
        public IReadOnlyList<string> NumbersAt(CharacterDraft d, int level)
        {
            var lines = new List<string>();
            ClassLevel row = LevelRow(d.ClassId, null, level), before = LevelRow(d.ClassId, null, level - 1);
            if (row == null) return lines;
            if (D20.ProficiencyBonus(level) > D20.ProficiencyBonus(level - 1)) lines.Add("Proficiency bonus +" + D20.ProficiencyBonus(level));
            if (row.Spellcasting is LevelSpellcasting now)
            {
                var old = before?.Spellcasting ?? new LevelSpellcasting();
                bool pact = d.ClassId == "class.warlock";
                if (Enumerable.Range(1, 9).Any(l => now.Slots(l) != old.Slots(l)))
                    lines.Add((pact ? "Pact slots: " : "Spell slots: ") + string.Join(", ", Enumerable.Range(1, 9).Where(l => now.Slots(l) > 0).Select(l => now.Slots(l) + " of level " + l)));
                if ((now.CantripsKnown ?? 0) > (old.CantripsKnown ?? 0)) lines.Add("Cantrips known: " + now.CantripsKnown);
                if ((now.SpellsKnown ?? 0) > (old.SpellsKnown ?? 0)) lines.Add("Spells known: " + now.SpellsKnown);
                if (Exceptions.SpellbookSpells.ContainsKey(d.ClassId)) lines.Add(Exceptions.SpellbookPerLevel + " more spells in the spellbook");
            }
            if (row.ClassSpecific is ClassSpecific c)
            {
                var o = before?.ClassSpecific ?? new ClassSpecific();
                void Grows(string name, int? value, int? earlier) { if ((value ?? 0) > (earlier ?? 0)) lines.Add(name + " " + value); }
                if (c.UnlimitedRages == true && o.UnlimitedRages != true) lines.Add("Rages: no limit");
                Grows("Rages per long rest:", c.RageCount, o.RageCount);
                Grows("Rage damage: +", c.RageDamageBonus, o.RageDamageBonus);
                Grows("Ki points:", c.KiPoints, o.KiPoints);
                Grows("Sorcery points:", c.SorceryPoints, o.SorceryPoints);
                Grows("Invocations known:", c.InvocationsKnown, o.InvocationsKnown);
                if (c.SneakAttack != null && c.SneakAttack.ToString() != o.SneakAttack?.ToString()) lines.Add("Sneak Attack: " + c.SneakAttack);
                if (c.MartialArts != null && c.MartialArts.ToString() != o.MartialArts?.ToString()) lines.Add("Martial Arts die: " + c.MartialArts);
                Grows("Unarmored speed: +", c.UnarmoredMovement, o.UnarmoredMovement);
            }
            return lines.Select(l => l.Replace("+ ", "+")).ToList();
        }

        /// <summary>The level inside 1 to 20, whatever the file says.</summary>
        public static int LevelOf(CharacterDraft d) => Math.Max(1, Math.Min(MaxLevel, d.Level));

        /// <summary>Go up or down. What the lost levels gave is removed.</summary>
        public void SetLevel(CharacterDraft d, int level)
        {
            d.Level = Math.Max(1, Math.Min(MaxLevel, level));
            Prune(d);
        }

        /// <summary>Hit points of a level after the first: what the die showed, or null for the fixed number.</summary>
        public void SetHitPointRoll(CharacterDraft d, int level, int? roll)
        {
            if (d.HitPointRolls == null) d.HitPointRolls = new Dictionary<int, int>();
            if (roll is int r) d.HitPointRolls[level] = r;
            else d.HitPointRolls.Remove(level);
            Prune(d);
        }

        /// <summary>Half the hit die, rounded up: 6 for a d10.</summary>
        public static int FixedHitPoints(int hitDie) => hitDie / 2 + 1;

        /// <summary>A level's features by name, as the level table gives them (for "what you get").</summary>
        public IReadOnlyList<ClassFeature> FeaturesAt(CharacterDraft d, int level)
        {
            var ids = Safe(LevelRow(d.ClassId, null, level)?.Features).ToList();
            if (d.SubclassId != null) ids.AddRange(Safe(LevelRow(d.ClassId, d.SubclassId, level)?.Features));
            return ids.Select(id => Data.Find(id) as ClassFeature).Where(f => f != null && !Exceptions.IsScoreIncrease(f.Id) && !Exceptions.IsPlaceholder(f.Id)).ToList();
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
            if (entry == null || GearFixed(d, node)) return changed;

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
            if (slotKey == null || !(FindNode(d, slotKey) is Node node) || GearFixed(d, node) || !d.Choices.TryGetValue(slotKey, out var picks)) return changed;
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
            if (d.HitPointRolls == null) d.HitPointRolls = new Dictionary<int, int>();
            if (d.Level != LevelOf(d)) { d.Level = LevelOf(d); changed = true; }

            if (d.RaceId != null && !(Data.Find(d.RaceId) is Race)) { d.RaceId = null; changed = true; }
            if (d.SubraceId != null && SubracesOf(d.RaceId).All(s => s.Id != d.SubraceId)) { d.SubraceId = null; changed = true; }
            if (d.ClassId != null && !(Data.Find(d.ClassId) is CharacterClass)) { d.ClassId = null; changed = true; }
            if (d.SubclassId != null && Subclasses(d.ClassId, LevelOf(d)).All(s => s.Id != d.SubclassId)) { d.SubclassId = null; changed = true; }
            if (d.BackgroundId != null && !(Data.Find(d.BackgroundId) is Background)) { d.BackgroundId = null; changed = true; }
            if (d.AlignmentId != null && !(Data.Find(d.AlignmentId) is Alignment)) { d.AlignmentId = null; changed = true; }
            foreach (var id in d.BaseScores.Keys.Where(k => !(Data.Find(k) is Ability)).ToList()) { d.BaseScores.Remove(id); changed = true; }
            foreach (var kv in d.Purchases.Where(p => p.Value <= 0 || !IsForSale(Data.Find(p.Key) as Gear)).ToList()) { d.Purchases.Remove(kv.Key); changed = true; }

            int die = (Data.Find(d.ClassId) as CharacterClass)?.HitDie ?? 0;
            foreach (int level in d.HitPointRolls.Where(r => r.Key < 2 || r.Key > d.Level || r.Value < 1 || r.Value > die).Select(r => r.Key).ToList()) { d.HitPointRolls.Remove(level); changed = true; }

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
