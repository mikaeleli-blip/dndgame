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

        public CharacterPlay Copy()
        {
            var copy = (CharacterPlay)MemberwiseClone();
            copy.SlotsSpent = new Dictionary<int, int>(SlotsSpent);
            copy.UsesSpent = new Dictionary<string, int>(UsesSpent);
            return copy;
        }
    }
}
