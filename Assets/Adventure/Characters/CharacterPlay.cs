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

        public CharacterPlay Copy()
        {
            var copy = (CharacterPlay)MemberwiseClone();
            copy.SlotsSpent = new Dictionary<int, int>(SlotsSpent);
            copy.UsesSpent = new Dictionary<string, int>(UsesSpent);
            return copy;
        }
    }

    /// <summary>
    /// How gear and money differ from what the character starts with (the class, background or shop in the builder), so that
    /// an edit of the starting gear keeps everything found, bought and used since.
    /// </summary>
    public sealed class CharacterInventory
    {
        /// <summary>gear.* or item.* id → pieces more or fewer than at the start.</summary>
        public Dictionary<string, int> Changes = new Dictionary<string, int>();
        /// <summary>Copper pieces more or fewer than at the start.</summary>
        public long Copper;
        /// <summary>False: the best armor and shield are worn by themselves. True: ArmorId and ShieldId say what is worn (null = nothing).</summary>
        public bool Dressed;
        public string ArmorId, ShieldId;
        /// <summary>Weapons put away: no attacks with them on the sheet.</summary>
        public List<string> PutAway = new List<string>();
        /// <summary>gear.* id → uses taken from the open one (healer's kit).</summary>
        public Dictionary<string, int> Used = new Dictionary<string, int>();

        public CharacterInventory Copy()
        {
            var copy = (CharacterInventory)MemberwiseClone();
            copy.Changes = new Dictionary<string, int>(Changes ?? new Dictionary<string, int>());
            copy.PutAway = new List<string>(PutAway ?? new List<string>());
            copy.Used = new Dictionary<string, int>(Used ?? new Dictionary<string, int>());
            return copy;
        }
    }
}
