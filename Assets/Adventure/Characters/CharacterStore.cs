using System;
using System.Collections.Generic;

namespace Adventure.Characters
{
    /// <summary>Saved characters: one JSON file per character in a folder (id.json), finished or not.</summary>
    public sealed class CharacterStore
    {
        public string Folder { get; }
        public CharacterStore(string folder) { Folder = folder ?? throw new ArgumentNullException(nameof(folder)); }

        /// <summary>Files that could not be read at the last List(), as "file: reason". They are left alone.</summary>
        public IReadOnlyList<string> Problems => throw new NotImplementedException();
        /// <summary>All readable characters, last changed first.</summary>
        public IReadOnlyList<CharacterDraft> List() => throw new NotImplementedException();
        /// <summary>Stamp UpdatedUtc (and CreatedUtc once) and write safely: a temporary file first, then replace.</summary>
        public void Save(CharacterDraft d) => throw new NotImplementedException();
        public void Delete(string id) => throw new NotImplementedException();
        /// <summary>A deep copy with a new id and " (copy)" after the name.</summary>
        public CharacterDraft Duplicate(CharacterDraft d) => throw new NotImplementedException();
    }
}
