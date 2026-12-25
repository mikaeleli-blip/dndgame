using System;
using System.Collections.Generic;

namespace Adventure.Characters
{
    /// <summary>The builder's slides, in order.</summary>
    public enum BuilderStep { Race, Class, Abilities, Background, Equipment, Levels, Spells, Bio, Review }

    public enum AbilityMethod { StandardArray, PointBuy, Roll, Custom }

    /// <summary>Package = the class and background gear choices. Gold = starting gold spent on gear instead of both.</summary>
    public enum EquipmentMode { Package, Gold }

    /// <summary>
    /// Everything the player chose (and what was spent while playing), and nothing derived: this is what is saved (one JSON file per character).
    /// The numbers on the sheet always come from <see cref="CharacterRules.Compute"/>. Change it through
    /// <see cref="CharacterRules"/> so dependent choices are cleaned up. Ids are compendium ids.
    /// </summary>
    public sealed class CharacterDraft
    {
        public int FormatVersion = 1;
        public string Id = Guid.NewGuid().ToString("N");
        public string CreatedUtc;
        public string UpdatedUtc;
        /// <summary>False while the builder is unfinished; set by Finish on the review slide.</summary>
        public bool Complete;
        /// <summary>
        /// Finished once, and never false again: the class, background and starting gear can no longer be changed, because
        /// from then on items and money come from the game only.
        /// </summary>
        public bool Started;
        /// <summary>The slide to reopen an unfinished character on.</summary>
        public BuilderStep Step = BuilderStep.Race;

        public int Level = 1;
        /// <summary>Level → what the hit die showed, for levels where the player rolled. The others take the fixed number.</summary>
        public Dictionary<int, int> HitPointRolls = new Dictionary<int, int>();
        public string Name = "";
        public string RaceId, SubraceId, ClassId, SubclassId, BackgroundId;

        public AbilityMethod AbilityMethod = AbilityMethod.StandardArray;
        /// <summary>ability.* id → score before racial bonuses. Missing = not assigned yet.</summary>
        public Dictionary<string, int> BaseScores = new Dictionary<string, int>();
        /// <summary>The six 4d6 rolls (four dice each), for AbilityMethod.Roll. Empty until rolled.</summary>
        public List<int[]> Rolls = new List<int[]>();

        public EquipmentMode EquipmentMode = EquipmentMode.Package;
        /// <summary>gear.* id → how many times bought (Gold mode). One purchase of a bundle gives BundleSize pieces.</summary>
        public Dictionary<string, int> Purchases = new Dictionary<string, int>();

        /// <summary>ChoiceSlot.Key → chosen ChoiceOption.Key values.</summary>
        public SortedDictionary<string, List<string>> Choices = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);

        /// <summary>alignment.* id, optional.</summary>
        public string AlignmentId;
        /// <summary>Optional free text.</summary>
        public string Deity = "", Age = "", Height = "", Weight = "", Eyes = "", Skin = "", Hair = "", Appearance = "", Backstory = "";
        /// <summary>Optional free text that replaces the background's suggestions when not empty.</summary>
        public string Personality = "", Ideals = "", Bonds = "", Flaws = "";

        /// <summary>The one part that is not a choice: hit points lost, slots used... since the last rest.</summary>
        public CharacterPlay Play = new CharacterPlay();
    }

    /// <summary>
    /// One "choose N" the player has to answer right now. Slots are computed from the draft: picking an option that
    /// contains another choice ("any martial weapon") makes a child slot appear after its parent.
    /// </summary>
    public sealed class ChoiceSlot
    {
        /// <summary>Stable key into CharacterDraft.Choices.</summary>
        public string Key;
        public BuilderStep Step;
        /// <summary>Where it comes from, for display: "Fighter", "High Elf Cantrip", "Acolyte".</summary>
        public string Source;
        /// <summary>"Skills", "Fighting style", "Cantrips", "(a) a greataxe or (b) any martial melee weapon".</summary>
        public string Title;
        /// <summary>Optional rules text or hint.</summary>
        public string Help;
        /// <summary>skill, tool, language, ability, equipment, feature, trait, spell, text.</summary>
        public string Kind;
        public int Choose;
        public bool Required = true;
        /// <summary>0 for top level, 1+ for children of a chosen option.</summary>
        public int Depth;
        /// <summary>Character level that gives this choice (1 for race, background...).</summary>
        public int Level = 1;
        /// <summary>True when the same option may be taken more than once (two martial weapons).</summary>
        public bool AllowDuplicates;
        public List<ChoiceOption> Options = new List<ChoiceOption>();
        /// <summary>Chosen option keys, in order (duplicates possible).</summary>
        public List<string> Selected = new List<string>();
        public bool Done => Selected.Count == Choose;
    }

    public sealed class ChoiceOption
    {
        public string Key;
        public string Label;
        /// <summary>One line: "1d12 slashing, heavy, two-handed", "Evocation, 150 feet". May be null.</summary>
        public string Summary;
        /// <summary>The compendium entry behind it, or null (for the detail text).</summary>
        public string RefId;
        /// <summary>Grouping for long lists ("Level 1", "Exotic"), or null.</summary>
        public string Group;
        /// <summary>Null when it can be picked; otherwise why not ("Already known from Elf", "Needs proficiency with warhammers").</summary>
        public string Blocked;
    }

    /// <summary>Something that stops the character from being finished.</summary>
    public sealed class BuilderIssue
    {
        public BuilderStep Step;
        public string Message;
        /// <summary>The ChoiceSlot it is about, or null.</summary>
        public string SlotKey;
    }
}
