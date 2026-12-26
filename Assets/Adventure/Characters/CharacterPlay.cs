using System.Collections.Generic;

namespace Adventure.Characters
{
    /// <summary>
    /// What changes while playing: saved with the character, in CharacterDraft.Play. It holds what is spent or lost, never
    /// what is left, so a fresh character is empty and new maximums (after an edit) need no conversion.
    /// Change it through <see cref="CharacterSession"/>.
    /// </summary>
    public sealed class CharacterPlay
    {
        public int HitPointsLost, TemporaryHitPoints, HitDiceSpent;
        /// <summary>Spell level → slots used.</summary>
        public Dictionary<int, int> SlotsSpent = new Dictionary<int, int>();
        /// <summary>feature.* or trait.* id → uses or points used.</summary>
        public Dictionary<string, int> UsesSpent = new Dictionary<string, int>();
        public int DeathSuccesses, DeathFailures;
        public bool Stable, Dead, Raging;
        /// <summary>The spell.* id being concentrated on, or null.</summary>
        public string Concentration;
        /// <summary>What happened to the gear and money. Null = nothing yet. Never changed in place: a change makes a new one.</summary>
        public CharacterInventory Inventory;
        /// <summary>condition.* ids, without exhaustion. Unconscious at 0 hit points is not written down here.</summary>
        public List<string> Conditions = new List<string>();
        /// <summary>0 to 6; 6 is death.</summary>
        public int Exhaustion;
        /// <summary>The rage is a frenzy: a level of exhaustion when it ends.</summary>
        public bool Frenzied;
        /// <summary>item.* ids of potions that still work. Never changed in place, like Inventory.</summary>
        public List<string> Potions;
        /// <summary>After a long rest, until the prepared spells were chosen again.</summary>
        public bool MayPrepare;

        public CharacterPlay Copy()
        {
            var copy = (CharacterPlay)MemberwiseClone();
            copy.SlotsSpent = new Dictionary<int, int>(SlotsSpent);
            copy.UsesSpent = new Dictionary<string, int>(UsesSpent);
            copy.Conditions = new List<string>(Conditions ?? new List<string>());
            return copy;
        }
    }

    /// <summary>
    /// How gear and money differ from what the character starts with (the class, background or shop in the builder), so that
    /// an edit of the starting gear keeps everything found, bought and used since.
    /// </summary>
    public sealed class CharacterInventory
    {
        /// <summary>Item id (see CharacterRules.Item) → pieces more or fewer than at the start.</summary>
        public Dictionary<string, int> Changes = new Dictionary<string, int>();
        /// <summary>Copper pieces more or fewer than at the start.</summary>
        public long Copper;
        /// <summary>False: the best armor and shield are worn by themselves. True: ArmorId and ShieldId say what is worn (null = nothing).</summary>
        public bool Dressed;
        public string ArmorId, ShieldId;
        /// <summary>Weapons put away: no attacks with them on the sheet.</summary>
        public List<string> PutAway = new List<string>();
        /// <summary>Weapons in the hands, the main hand first. CharacterSheet.InHand has what is left of it now.</summary>
        public List<string> Held = new List<string>();
        /// <summary>Item id → uses or charges taken (healer's kit, wands).</summary>
        public Dictionary<string, int> Used = new Dictionary<string, int>();
        /// <summary>Item id → charges it was found with, for items where that is rolled.</summary>
        public Dictionary<string, int> Charges = new Dictionary<string, int>();
        /// <summary>Magic items attuned to (at most three), and those worn that need no attunement.</summary>
        public List<string> Attuned = new List<string>(), Wearing = new List<string>();
        /// <summary>Manuals and tomes that were read: their ability points stay.</summary>
        public List<string> Studied = new List<string>();
        /// <summary>"item|spell" cast today, for items that do it once a day.</summary>
        public Dictionary<string, int> Today = new Dictionary<string, int>();

        /// <summary>Item id → long rests until it can be used again (horns, figurines).</summary>
        public Dictionary<string, int> Resting = new Dictionary<string, int>();
        /// <summary>The weapon with oil of sharpness on it.</summary>
        public string Oiled;

        public CharacterInventory Copy()
        {
            var copy = (CharacterInventory)MemberwiseClone();
            copy.Changes = new Dictionary<string, int>(Changes ?? new Dictionary<string, int>());
            copy.PutAway = new List<string>(PutAway ?? new List<string>());
            copy.Resting = new Dictionary<string, int>(Resting ?? new Dictionary<string, int>());
            copy.Held = new List<string>(Held ?? new List<string>());
            copy.Used = new Dictionary<string, int>(Used ?? new Dictionary<string, int>());
            copy.Charges = new Dictionary<string, int>(Charges ?? new Dictionary<string, int>());
            copy.Attuned = new List<string>(Attuned ?? new List<string>());
            copy.Wearing = new List<string>(Wearing ?? new List<string>());
            copy.Studied = new List<string>(Studied ?? new List<string>());
            copy.Today = new Dictionary<string, int>(Today ?? new Dictionary<string, int>());
            return copy;
        }
    }
}
