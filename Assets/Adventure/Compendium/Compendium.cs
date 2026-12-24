using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Adventure.Data
{
    /// <summary>
    /// The 5e compendium (repo folder Compendium/) loaded into typed definitions, with checks:
    /// every file is a non-empty array of entries, ids are "kind.name" and unique, every kind has a C# type, every key
    /// maps to a C# field (unknown keys are warnings: the C# is behind the data), values have the right types, and
    /// every id-shaped string resolves to an entry (same rule as Compendium/tools/check.mjs).
    ///
    /// In Unity it loads before the first scene (CompendiumBootstrap) into <see cref="Current"/> and logs the result.
    /// Outside Unity: <c>Compendium.Load(path)</c> (see Tools/CompendiumCheck).
    /// </summary>
    public sealed class Compendium
    {
        /// <summary>The compendium loaded at startup (null before that, or outside Unity until you set it).</summary>
        public static Compendium Current { get; set; }

        static readonly Regex IdPattern = new Regex(@"^[a-z-]+\.[a-z0-9-]+$", RegexOptions.Compiled);

        /// <summary>Id prefix → C# type. A new kind in the data needs a class and a line here.</summary>
        public static readonly IReadOnlyDictionary<string, Type> Kinds = new Dictionary<string, Type>
        {
            ["ability"] = typeof(Ability),
            ["alignment"] = typeof(Alignment),
            ["background"] = typeof(Background),
            ["category"] = typeof(GearCategory),
            ["class"] = typeof(CharacterClass),
            ["condition"] = typeof(Condition),
            ["damage"] = typeof(DamageType),
            ["feat"] = typeof(Feat),
            ["feature"] = typeof(ClassFeature),
            ["gear"] = typeof(Gear),
            ["item"] = typeof(MagicItem),
            ["language"] = typeof(Language),
            ["level"] = typeof(ClassLevel),
            ["monster"] = typeof(Monster),
            ["proficiency"] = typeof(Proficiency),
            ["property"] = typeof(WeaponProperty),
            ["race"] = typeof(Race),
            ["school"] = typeof(MagicSchool),
            ["skill"] = typeof(Skill),
            ["spell"] = typeof(Spell),
            ["subclass"] = typeof(Subclass),
            ["subrace"] = typeof(Subrace),
            ["trait"] = typeof(RacialTrait),
        };

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
            MissingMemberHandling = MissingMemberHandling.Ignore, // unknown keys are found and reported separately
            DateParseHandling = DateParseHandling.None,
        };
        static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

        readonly Dictionary<string, Definition> byId = new Dictionary<string, Definition>(StringComparer.Ordinal);
        readonly Dictionary<Type, IList> byType = new Dictionary<Type, IList>();
        readonly HashSet<string> allIds = new HashSet<string>(StringComparer.Ordinal);
        readonly List<string> errors = new List<string>();
        readonly List<string> warnings = new List<string>();

        /// <summary>The folder it was loaded from.</summary>
        public string Root { get; private set; }
        public long LoadMilliseconds { get; private set; }
        public int ReferenceCount { get; private set; }
        public IReadOnlyList<string> Errors => errors;
        public IReadOnlyList<string> Warnings => warnings;
        public bool Ok => errors.Count == 0;
        public int Count => byId.Count;

        Compendium() { }

        // ---------- Lookups ----------

        /// <summary>Any entry by id, or null.</summary>
        public Definition Find(string id) => id != null && byId.TryGetValue(id, out var d) ? d : null;

        public bool TryGet<T>(string id, out T definition) where T : Definition
        {
            definition = Find(id) as T;
            return definition != null;
        }

        /// <summary>An entry of a known type; throws if it is missing or of another kind.</summary>
        public T Get<T>(string id) where T : Definition
        {
            var d = Find(id) ?? throw new KeyNotFoundException("Compendium has no '" + id + "'");
            return d as T ?? throw new InvalidCastException("'" + id + "' is a " + d.GetType().Name + ", not a " + typeof(T).Name);
        }

        /// <summary>All entries of one type, in file order.</summary>
        public IReadOnlyList<T> All<T>() where T : Definition =>
            byType.TryGetValue(typeof(T), out var list) ? (IReadOnlyList<T>)list : Array.Empty<T>();

        public IReadOnlyList<Spell> Spells => All<Spell>();
        public IReadOnlyList<Gear> Gear => All<Gear>();
        public IReadOnlyList<MagicItem> MagicItems => All<MagicItem>();
        public IReadOnlyList<CharacterClass> Classes => All<CharacterClass>();
        public IReadOnlyList<Subclass> Subclasses => All<Subclass>();
        public IReadOnlyList<ClassFeature> Features => All<ClassFeature>();
        public IReadOnlyList<Race> Races => All<Race>();
        public IReadOnlyList<Subrace> Subraces => All<Subrace>();
        public IReadOnlyList<RacialTrait> Traits => All<RacialTrait>();
        public IReadOnlyList<Background> Backgrounds => All<Background>();
        public IReadOnlyList<Feat> Feats => All<Feat>();
        public IReadOnlyList<Proficiency> Proficiencies => All<Proficiency>();
        public IReadOnlyList<Condition> Conditions => All<Condition>();
        public IReadOnlyList<Skill> Skills => All<Skill>();
        public IReadOnlyList<Ability> Abilities => All<Ability>();
        public IReadOnlyList<Language> Languages => All<Language>();
        public IReadOnlyList<Monster> Monsters => All<Monster>();

        /// <summary>Monsters of one challenge rating (0.25 for CR 1/4).</summary>
        public IEnumerable<Monster> MonstersOfCr(double cr) => Monsters.Where(m => m.ChallengeRating == cr);

        /// <summary>A class's level table row: Level("class.wizard", 5) → level.wizard-5.</summary>
        public ClassLevel Level(string classId, int level) =>
            Find("level." + classId.Substring(classId.IndexOf('.') + 1) + "-" + level) as ClassLevel;

        /// <summary>Spells on a class's list (class.wizard), by level then name.</summary>
        public IEnumerable<Spell> SpellsFor(string classId) =>
            Spells.Where(s => s.ClassIds.Contains(classId)).OrderBy(s => s.Level).ThenBy(s => s.Name, StringComparer.Ordinal);

        /// <summary>"319 spell, 237 gear, ..." sorted by kind.</summary>
        public string Summary() =>
            byId.Count + " entries (" + string.Join(", ", byId.Values.GroupBy(d => d.Kind).OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => g.Count() + " " + g.Key)) + "), " + ReferenceCount + " references, " + LoadMilliseconds + " ms";

        // ---------- Loading ----------

        /// <summary>Load every *.json under <paramref name="root"/> (the Compendium folder).</summary>
        public static Compendium Load(string root)
        {
            var sw = Stopwatch.StartNew();
            var c = new Compendium { Root = root };
            if (!Directory.Exists(root))
            {
                c.errors.Add("Compendium folder not found: " + root);
                return c;
            }

            var raw = new List<(JObject json, string file)>();
            foreach (var path in Directory.GetFiles(root, "*.json", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.Ordinal))
            {
                string file = Relative(root, path);
                JToken token;
                try
                {
                    using (var reader = new JsonTextReader(new StreamReader(path)) { DateParseHandling = DateParseHandling.None })
                        token = JToken.ReadFrom(reader);
                }
                catch (Exception e)
                {
                    c.errors.Add(file + ": not valid JSON: " + e.Message);
                    continue;
                }
                if (!(token is JArray array) || array.Count == 0)
                {
                    c.errors.Add(file + ": must be a non-empty array of entries");
                    continue;
                }
                for (int i = 0; i < array.Count; i++)
                {
                    if (!(array[i] is JObject obj))
                    {
                        c.errors.Add(file + "[" + i + "]: not an object");
                        continue;
                    }
                    string id = (string)obj["id"];
                    if (id == null || !IdPattern.IsMatch(id))
                    {
                        c.errors.Add(file + "[" + i + "]: id '" + id + "' is not 'kind.name'");
                        continue;
                    }
                    if (!c.allIds.Add(id))
                    {
                        c.errors.Add(file + ": duplicate id '" + id + "'");
                        continue;
                    }
                    raw.Add((obj, file));
                }
            }

            foreach (var (obj, file) in raw) c.Read(obj, file);
            foreach (var (obj, file) in raw) c.CheckReferences(obj, (string)obj["id"], file);

            sw.Stop();
            c.LoadMilliseconds = sw.ElapsedMilliseconds;
            return c;
        }

        void Read(JObject obj, string file)
        {
            string id = (string)obj["id"];
            string kind = Definition.KindOf(id);
            if (!Kinds.TryGetValue(kind, out var type))
            {
                warnings.Add(file + ": '" + id + "' has kind '" + kind + "' with no C# type (add one to Compendium.Kinds)");
                return;
            }

            var unknown = new List<string>();
            FindUnknownKeys(obj, type, "", unknown);
            foreach (var key in unknown)
                warnings.Add(file + ": " + id + "." + key + " has no C# field in " + type.Name);

            Definition d;
            try
            {
                d = (Definition)obj.ToObject(type, Serializer);
            }
            catch (Exception e)
            {
                errors.Add(file + ": " + id + ": " + e.Message);
                return;
            }
            if (string.IsNullOrWhiteSpace(d.Name)) errors.Add(file + ": " + id + " has no name");
            d.File = file;
            byId.Add(id, d);
            if (!byType.TryGetValue(type, out var list))
            {
                list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
                byType.Add(type, list);
            }
            list.Add(d);
        }

        /// <summary>Keys in the JSON that no C# field reads, as paths ("featureSpecific.newThing").</summary>
        static void FindUnknownKeys(JToken token, Type type, string path, List<string> unknown)
        {
            var contract = Settings.ContractResolver.ResolveContract(type);
            switch (token)
            {
                case JObject obj when contract is JsonObjectContract oc:
                    foreach (var p in obj.Properties())
                    {
                        var prop = oc.Properties.GetClosestMatchProperty(p.Name);
                        string sub = path.Length == 0 ? p.Name : path + "." + p.Name;
                        if (prop == null || prop.Ignored) unknown.Add(sub);
                        else FindUnknownKeys(p.Value, prop.PropertyType, sub, unknown);
                    }
                    break;
                case JObject obj when contract is JsonDictionaryContract dc:
                    foreach (var p in obj.Properties())
                        FindUnknownKeys(p.Value, dc.DictionaryValueType, path + "." + p.Name, unknown);
                    break;
                case JArray arr when contract is JsonArrayContract ac && ac.CollectionItemType != null:
                    for (int i = 0; i < arr.Count; i++)
                        FindUnknownKeys(arr[i], ac.CollectionItemType, path + "[" + i + "]", unknown);
                    break;
            }
        }

        /// <summary>Every id-shaped string (other than the entry's own id) must name an existing entry.</summary>
        void CheckReferences(JObject entry, string id, string file)
        {
            foreach (var p in entry.Properties())
                if (p.Name != "id") CheckValue(p.Value, id, file);
        }

        void CheckValue(JToken value, string owner, string file)
        {
            switch (value.Type)
            {
                case JTokenType.String:
                    string s = (string)value;
                    if (IdPattern.IsMatch(s))
                    {
                        ReferenceCount++;
                        if (!allIds.Contains(s)) errors.Add(file + ": " + owner + " refers to missing '" + s + "' (at " + value.Path + ")");
                    }
                    break;
                case JTokenType.Object:
                    foreach (var p in ((JObject)value).Properties()) CheckValue(p.Value, owner, file);
                    break;
                case JTokenType.Array:
                    foreach (var v in (JArray)value) CheckValue(v, owner, file);
                    break;
            }
        }

        static string Relative(string root, string path)
        {
            var r = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var p = Path.GetFullPath(path);
            return (p.StartsWith(r, StringComparison.Ordinal) ? p.Substring(r.Length + 1) : p).Replace('\\', '/');
        }

#if UNITY_5_3_OR_NEWER
        /// <summary>
        /// Where the compendium is: the repo's Compendium folder in the editor, StreamingAssets/Compendium in a build
        /// (the build step copies the JSON there).
        /// </summary>
        public static string DefaultRoot =>
#if UNITY_EDITOR
            Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "Compendium"));
#else
            Path.Combine(UnityEngine.Application.streamingAssetsPath, "Compendium");
#endif

        /// <summary>Load from <see cref="DefaultRoot"/> into <see cref="Current"/> and log problems to the console.</summary>
        public static Compendium LoadDefault()
        {
            var c = Load(DefaultRoot);
            Current = c;
            c.Log();
            return c;
        }

        /// <summary>Write the summary, warnings and errors to the Unity console (long lists are cut).</summary>
        public void Log()
        {
            const int MaxLines = 25;
            for (int i = 0; i < errors.Count && i < MaxLines; i++) UnityEngine.Debug.LogError("[Compendium] " + errors[i]);
            if (errors.Count > MaxLines) UnityEngine.Debug.LogError("[Compendium] ... " + (errors.Count - MaxLines) + " more errors");
            for (int i = 0; i < warnings.Count && i < MaxLines; i++) UnityEngine.Debug.LogWarning("[Compendium] " + warnings[i]);
            if (warnings.Count > MaxLines) UnityEngine.Debug.LogWarning("[Compendium] ... " + (warnings.Count - MaxLines) + " more warnings");
            string status = errors.Count == 0 && warnings.Count == 0 ? "OK" : errors.Count + " errors, " + warnings.Count + " warnings";
            UnityEngine.Debug.Log("[Compendium] " + status + ": " + Summary() + " from " + Root);
        }
#endif
    }

#if UNITY_5_3_OR_NEWER
    static class CompendiumBootstrap
    {
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void LoadAtStartup() => Compendium.LoadDefault();
    }
#endif
}
