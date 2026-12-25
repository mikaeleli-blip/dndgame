using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace Adventure.Characters
{
    /// <summary>Saved characters: one JSON file per character in a folder (id.json), finished or not.</summary>
    public sealed class CharacterStore
    {
        /// <summary>Newest CharacterDraft.FormatVersion this code can read.</summary>
        const int FormatVersion = 1;

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            DateParseHandling = DateParseHandling.None, // the stamps are strings
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore, // a null list or text keeps its empty default
            Converters = { new StringEnumConverter() },
        };

        readonly List<string> problems = new List<string>();

        public string Folder { get; }
        public CharacterStore(string folder) { Folder = folder ?? throw new ArgumentNullException(nameof(folder)); }

        /// <summary>Files that could not be read at the last List(), as "file: reason". They are left alone.</summary>
        public IReadOnlyList<string> Problems => problems;

        /// <summary>All readable characters, last changed first.</summary>
        public IReadOnlyList<CharacterDraft> List()
        {
            problems.Clear();
            var all = new List<CharacterDraft>();
            if (!Directory.Exists(Folder)) return all;
            string[] files;
            try
            {
                RestoreBackups();
                files = Directory.GetFiles(Folder).Where(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f, StringComparer.Ordinal).ToArray();
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                problems.Add(Folder + ": " + e.Message);
                return all;
            }
            foreach (var path in files)
            {
                var d = Read(path, out string problem);
                if (d != null) all.Add(d);
                else problems.Add(Path.GetFileName(path) + ": " + problem);
            }
            return all.OrderByDescending(d => d.UpdatedUtc ?? "", StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// Stamp UpdatedUtc (and CreatedUtc once) and write safely: a temporary file first, then replace. Throws (and
        /// leaves the old file as it was) when writing fails, or when the file there is unreadable or from a newer version.
        /// </summary>
        public void Save(CharacterDraft d)
        {
            if (d == null) throw new ArgumentNullException(nameof(d));
            string path = PathOf(d.Id);
            if (d.FormatVersion != FormatVersion) throw new InvalidOperationException("This character has format " + d.FormatVersion + ", not " + FormatVersion + ".");
            Directory.CreateDirectory(Folder);
            RefuseForeign(path);

            string created = d.CreatedUtc, updated = d.UpdatedUtc, temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                d.UpdatedUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(d.CreatedUtc)) d.CreatedUtc = d.UpdatedUtc;
                var bytes = new UTF8Encoding(false).GetBytes(JsonConvert.SerializeObject(d, Settings));
                using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                {
                    file.Write(bytes, 0, bytes.Length);
                    file.Flush(true);
                }
                Replace(temporary, path);
            }
            catch
            {
                d.CreatedUtc = created;
                d.UpdatedUtc = updated;
                try { File.Delete(temporary); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { }
                throw;
            }
        }

        /// <summary>Delete one character. Nothing happens when there is none; unreadable and newer files are refused.</summary>
        public void Delete(string id)
        {
            string path = PathOf(id);
            if (!File.Exists(path)) return;
            RefuseForeign(path);
            File.Delete(path);
        }

        /// <summary>A deep copy of the same character, to try changes on. Not written to disk.</summary>
        public CharacterDraft Copy(CharacterDraft d) => JsonConvert.DeserializeObject<CharacterDraft>(JsonConvert.SerializeObject(d, Settings), Settings);

        /// <summary>A deep copy with a new id and " (copy)" after the name. Not written to disk: call Save for that.</summary>
        public CharacterDraft Duplicate(CharacterDraft d)
        {
            if (d == null) throw new ArgumentNullException(nameof(d));
            var copy = Copy(d);
            copy.Id = Guid.NewGuid().ToString("N");
            copy.Name = (d.Name ?? "") + " (copy)";
            copy.CreatedUtc = copy.UpdatedUtc = null;
            copy.Play = new CharacterPlay { Inventory = copy.Play?.Inventory }; // a copy starts rested, with the same gear
            return copy;
        }

        // ---------- Files ----------
        /// <summary>Ids are GUIDs without dashes; anything else (an edited file, "../x") must not become a path.</summary>
        static bool IsSafeId(string id) => id != null && id.Length == 32 && id.All(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'));

        string PathOf(string id) => IsSafeId(id) ? Path.Combine(Folder, id + ".json") : throw new ArgumentException("Not a character id: \"" + id + "\"", nameof(id));

        static void RefuseForeign(string path)
        {
            if (File.Exists(path) && Read(path, out string problem) == null)
                throw new InvalidOperationException(Path.GetFileName(path) + " is left alone: " + problem);
        }

        static CharacterDraft Read(string path, out string problem)
        {
            problem = null;
            try
            {
                JObject json;
                using (var reader = new JsonTextReader(new StreamReader(path)) { DateParseHandling = DateParseHandling.None })
                {
                    json = JToken.ReadFrom(reader) as JObject;
                    if (json != null && reader.Read() && reader.TokenType != JsonToken.Comment) { problem = "text after the end of the character"; return null; }
                }
                if (json == null) { problem = "not a character"; return null; }
                var version = json.GetValue(nameof(CharacterDraft.FormatVersion), StringComparison.OrdinalIgnoreCase);
                if (version == null || version.Type != JTokenType.Integer) { problem = "not a character (no format version)"; return null; }
                if ((long)version > FormatVersion) { problem = "made by a newer version of the game (format " + version + ")"; return null; }
                if ((long)version < 1) { problem = "unknown format " + version; return null; }
                var d = json.ToObject<CharacterDraft>(JsonSerializer.Create(Settings));
                string name = Path.GetFileNameWithoutExtension(path);
                if (!IsSafeId(d.Id) || !string.Equals(d.Id, name, StringComparison.OrdinalIgnoreCase)) { problem = "the id inside does not match the file name"; return null; }
                d.Started |= d.Complete; // files from before there was Started
                if (!Enum.IsDefined(typeof(BuilderStep), d.Step)) d.Step = BuilderStep.Race;
                if (!Enum.IsDefined(typeof(AbilityMethod), d.AbilityMethod) || !Enum.IsDefined(typeof(EquipmentMode), d.EquipmentMode)) { problem = "unknown ability method or equipment mode"; return null; }
                return d;
            }
            catch (Exception e) when (e is JsonException || e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is FormatException || e is OverflowException || e is InvalidCastException)
            {
                problem = e.Message;
                return null;
            }
        }

        /// <summary>Put the new file in place. The old one stays whole until the new one is there.</summary>
        static void Replace(string temporary, string path)
        {
            if (!File.Exists(path)) { File.Move(temporary, path); return; }
            try
            {
                File.Replace(temporary, path, null);
                return;
            }
            catch (Exception e) when (File.Exists(temporary) && File.Exists(path)
                && (e is IOException || e is PlatformNotSupportedException || e is UnauthorizedAccessException)) { }
            // Some drives and platforms cannot replace in one step: move the old one aside, and back if that fails.
            string backup = path + ".bak";
            if (File.Exists(backup)) File.Delete(backup);
            File.Move(path, backup);
            try { File.Move(temporary, path); }
            catch
            {
                File.Move(backup, path);
                throw;
            }
            try { File.Delete(backup); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { }
        }

        /// <summary>If the game stopped halfway through the two-step replace, the old file is still there as .bak.</summary>
        void RestoreBackups()
        {
            foreach (var backup in Directory.GetFiles(Folder).Where(f => f.EndsWith(".json.bak", StringComparison.OrdinalIgnoreCase)))
            {
                string path = backup.Substring(0, backup.Length - ".bak".Length);
                if (!File.Exists(path)) File.Move(backup, path);
            }
        }
    }
}
