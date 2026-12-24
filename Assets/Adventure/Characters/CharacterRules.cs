using System;
using System.Collections.Generic;
using Adventure.Data;

namespace Adventure.Characters
{
    /// <summary>
    /// The builder's rules (D&amp;D 5e 2014, SRD 5.1) without any Unity code: which choices a draft has open, what each
    /// change does, what is missing, and the finished numbers.
    /// </summary>
    public sealed partial class CharacterRules
    {
        public Compendium Data { get; }
        public CharacterRules(Compendium data) { Data = data ?? throw new ArgumentNullException(nameof(data)); }

        // ---------- Slides ----------
        /// <summary>The slides this draft needs, in order. Spells only for classes that cast at level 1.</summary>
        public IReadOnlyList<BuilderStep> Steps(CharacterDraft d) => throw new NotImplementedException();
        /// <summary>The open choices of one slide, children right after their parent.</summary>
        public IReadOnlyList<ChoiceSlot> Slots(CharacterDraft d, BuilderStep step) => throw new NotImplementedException();
        /// <summary>Everything still missing or invalid, in slide order. Empty = can be finished.</summary>
        public IReadOnlyList<BuilderIssue> Validate(CharacterDraft d) => throw new NotImplementedException();
        public CharacterSheet Compute(CharacterDraft d) => throw new NotImplementedException();

        // ---------- Changes (each removes choices that no longer apply) ----------
        public void SetRace(CharacterDraft d, string raceId) => throw new NotImplementedException();
        public void SetSubrace(CharacterDraft d, string subraceId) => throw new NotImplementedException();
        public void SetClass(CharacterDraft d, string classId) => throw new NotImplementedException();
        public void SetSubclass(CharacterDraft d, string subclassId) => throw new NotImplementedException();
        public void SetBackground(CharacterDraft d, string backgroundId) => throw new NotImplementedException();
        /// <summary>Subraces to choose from (empty = none). A subrace is required when there is one.</summary>
        public IReadOnlyList<Subrace> SubracesOf(string raceId) => throw new NotImplementedException();
        /// <summary>Subclasses chosen at level 1 (cleric, sorcerer, warlock), otherwise empty.</summary>
        public IReadOnlyList<Subclass> SubclassesAtLevel1(string classId) => throw new NotImplementedException();
        /// <summary>
        /// Click on an option: picks it, or unpicks it when it is picked (with AllowDuplicates it adds until full, and
        /// Remove takes one away). In a full choose-1 slot it replaces the pick; in another full slot it does nothing.
        /// Blocked options cannot be picked. Returns true when the draft changed.
        /// </summary>
        public bool Pick(CharacterDraft d, string slotKey, string optionKey) => throw new NotImplementedException();
        /// <summary>Take one pick of this option away.</summary>
        public bool Remove(CharacterDraft d, string slotKey, string optionKey) => throw new NotImplementedException();

        // ---------- Ability scores ----------
        /// <summary>Switch method. Clears the scores (PointBuy starts at 8s, Custom at 10s); keeps earlier dice rolls.</summary>
        public void SetAbilityMethod(CharacterDraft d, AbilityMethod method) => throw new NotImplementedException();
        /// <summary>Roll 4d6 six times (die returns 1–6) and clear the assigned scores.</summary>
        public void RollAbilities(CharacterDraft d, Func<int> die) => throw new NotImplementedException();
        /// <summary>The six values to hand out (StandardArray, or Rolls with the lowest die dropped), highest first; empty for the other methods.</summary>
        public IReadOnlyList<int> ScorePool(CharacterDraft d) => throw new NotImplementedException();
        /// <summary>
        /// Set a base score; null clears it. From a pool: when the value's copies are all used, it swaps with the ability
        /// that has it. PointBuy/Custom: refuses values out of range or over budget. Returns true when the draft changed.
        /// </summary>
        public bool SetScore(CharacterDraft d, string abilityId, int? value) => throw new NotImplementedException();
        public int PointsLeft(CharacterDraft d) => throw new NotImplementedException();

        // ---------- Buying gear ----------
        public void SetEquipmentMode(CharacterDraft d, EquipmentMode mode) => throw new NotImplementedException();
        public int StartingGold(CharacterDraft d) => throw new NotImplementedException();
        /// <summary>Copper left to spend (Gold mode).</summary>
        public long CopperLeft(CharacterDraft d) => throw new NotImplementedException();
        /// <summary>Gear that can be bought: has a price; no ships, sorted by category then name.</summary>
        public IReadOnlyList<Gear> Shop() => throw new NotImplementedException();
        /// <summary>Buy (+1) or return (−1). False when it costs too much or there is none to return.</summary>
        public bool Buy(CharacterDraft d, string gearId, int change) => throw new NotImplementedException();

        // ---------- Text ----------
        /// <summary>One line about any entry: gear stats, spell school/range, trait or feature opening. May be null.</summary>
        public string Summary(string id) => throw new NotImplementedException();
        /// <summary>Full text paragraphs of any entry (plain text, markdown marks removed). Never null.</summary>
        public IReadOnlyList<string> Describe(string id) => throw new NotImplementedException();
    }
}
