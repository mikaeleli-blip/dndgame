using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Which choices are open. Analyze walks the race, class, background and spell lists once and turns every "choose N"
    // into a Node; Resolve repeats that until no picked option is invalid any more. Everything else (slots, validation,
    // the sheet) reads the resulting Analysis.
    public sealed partial class CharacterRules
    {
        /// <summary>What the descriptions of classes and subclasses in the builder show.</summary>
        const int CreationLevel = 1;
        public const int MaxLevel = 20;

        // Slot keys: "race/ability", "class/skills", "class/rogue-expertise-1/choice-1/0", "equipment/class-2", "spells/known".
        // A child's key is parent key + "/" + picked option key + "/" + index inside that option.
        const string RacePrefix = "race/", ClassPrefix = "class/", BackgroundPrefix = "background/",
            ClassGearPrefix = "equipment/class-", BackgroundGearPrefix = "equipment/background-", SpellsPrefix = "spells/";

        enum Role
        {
            /// <summary>The picked thing is gained; nothing may be gained twice.</summary>
            Grant,
            /// <summary>Doubles the bonus of something the character is already proficient in.</summary>
            Expertise,
            /// <summary>Spells prepared today, from what is known.</summary>
            Prepared,
        }

        /// <summary>A slot while it is worked out.</summary>
        sealed class Node
        {
            public ChoiceSlot Slot;
            public Role Role;
            /// <summary>Race, class or background name for "Already known from …".</summary>
            public string GrantSource;
            /// <summary>The trait or feature it belongs to, or null.</summary>
            public string Owner;
            /// <summary>"skill", "cantrip": for messages; null = use the title.</summary>
            public string Noun;
            /// <summary>Other mode's equipment: kept but not shown and not counted.</summary>
            public bool Hidden;
            /// <summary>Two points to raise ability scores with, from an Ability Score Improvement.</summary>
            public bool Increase;
            /// <summary>Text choices of the same family (Favored Enemy at levels 1, 6 and 14) must differ. Null for others.</summary>
            public string Family;
            public List<Entry> Entries = new List<Entry>();
            /// <summary>Picked option keys that hold; filled by Check.</summary>
            public List<string> Valid = new List<string>();
            public IEnumerable<Entry> Picked => Valid.Select(k => Entries.Find(e => e.Key == k));
        }

        sealed class Entry
        {
            public string Key, Label, Summary, RefId, Group, Blocked;
            /// <summary>What it gives directly: proficiency, language, spell, gear, trait, feature, skill ids.</summary>
            public List<Leaf> Leaves = new List<Leaf>();
            /// <summary>Choices inside this option, one child slot each.</summary>
            public List<Choice> Nested = new List<Choice>();
            public List<OptionPrerequisite> Prerequisites = new List<OptionPrerequisite>();
            public AbilityBonus Bonus;
            /// <summary>What an Eldritch Invocation needs: a level, a spell, a feature.</summary>
            public List<FeaturePrerequisite> Needs;
            /// <summary>What a feat needs.</summary>
            public List<ScorePrerequisite> NeedsScores;
            /// <summary>Not on the slot's own list: offered because too much of that list is already known.</summary>
            public bool Extra;
        }

        readonly struct Leaf
        {
            public readonly string Id;
            public readonly int Count;
            public Leaf(string id, int count) { Id = id; Count = count; }
        }

        sealed class Analysis
        {
            /// <summary>Character level, 1 to 20.</summary>
            public int Level;
            /// <summary>Ability id → score with the picks as they are now; null = not set.</summary>
            public Func<string, int?> ScoreOf;
            public Race Race;
            public Subrace Subrace;
            public CharacterClass Class;
            public Subclass Subclass;
            public Background Background;
            public Dictionary<string, List<string>> Picks;
            public readonly List<Node> Nodes = new List<Node>();
            /// <summary>Fixed grants and, once Check has run, valid picks: id → where from. Proficiencies, languages (id or plain name), spells.</summary>
            public readonly Dictionary<string, string> Fixed = new Dictionary<string, string>(StringComparer.Ordinal);
            public readonly Dictionary<string, Node> Held = new Dictionary<string, Node>(StringComparer.Ordinal);
            /// <summary>Everything gained, in order of appearance (fixed first).</summary>
            public readonly List<string> Gained = new List<string>();
            public readonly HashSet<string> Expertise = new HashSet<string>(StringComparer.Ordinal);
            /// <summary>Gear ids the character is proficient with.</summary>
            public readonly HashSet<string> GearProficiency = new HashSet<string>(StringComparer.Ordinal);
            public readonly List<KeyValuePair<Definition, string>> Features = new List<KeyValuePair<Definition, string>>();
            public readonly HashSet<string> FeatureIds = new HashSet<string>(StringComparer.Ordinal);
            /// <summary>Racial spells known without a choice: spell id, trait.</summary>
            public readonly List<KeyValuePair<string, RacialTrait>> RacialSpells = new List<KeyValuePair<string, RacialTrait>>();
            /// <summary>Subclass spells always prepared.</summary>
            public readonly List<string> AlwaysPrepared = new List<string>();
            /// <summary>Fixed ability bonuses; the picked ones are read from the nodes (RacialBonus).</summary>
            public readonly List<AbilityBonus> Bonuses = new List<AbilityBonus>();

            /// <summary>Ability id → base score and racial bonus, before any improvement.</summary>
            public Func<string, int?> StartScore;

            public bool Has(string id) => Fixed.ContainsKey(id) || Held.ContainsKey(id);
        }

        /// <summary>Where the choices being added come from.</summary>
        struct Origin
        {
            public BuilderStep Step;
            public string Source, GrantSource, Owner;
            public bool Hidden;
            /// <summary>Character level that gives it.</summary>
            public int Level;
        }

        // ---------- Resolve ----------
        Analysis Resolve(CharacterDraft d)
        {
            var picks = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            if (d.Choices != null)
                foreach (var kv in d.Choices)
                {
                    var chosen = kv.Value?.Where(k => k != null).ToList(); // a damaged file can hold nulls
                    if (chosen?.Count > 0) picks[kv.Key] = chosen;
                }
            while (true)
            {
                var a = Analyze(d, picks);
                Check(a);
                // Each round only takes picks away, so this ends.
                var next = new Dictionary<string, List<string>>(StringComparer.Ordinal);
                bool same = true;
                foreach (var n in a.Nodes)
                {
                    int before = picks.TryGetValue(n.Slot.Key, out var p) ? p.Count : 0;
                    if (n.Valid.Count > 0) next[n.Slot.Key] = n.Valid;
                    if (n.Valid.Count != before) same = false;
                }
                if (next.Count != picks.Count) same = false;
                a.Picks = picks = next;
                if (same) { Block(a); return a; }
            }
        }

        Analysis Analyze(CharacterDraft d, Dictionary<string, List<string>> picks)
        {
            var a = new Analysis { Picks = picks, Level = LevelOf(d) };
            a.ScoreOf = id => TotalScore(d, a, id);
            a.StartScore = id => StartScore(d, a, id);
            a.Race = Data.Find(d.RaceId) as Race;
            if (a.Race != null && Data.Find(d.SubraceId) is Subrace sub && sub.Race == a.Race.Id) a.Subrace = sub;
            a.Class = Data.Find(d.ClassId) as CharacterClass;
            if (a.Class != null && Data.Find(d.SubclassId) is Subclass sc && Subclasses(a.Class.Id, a.Level).Contains(sc)) a.Subclass = sc;
            a.Background = Data.Find(d.BackgroundId) as Background;

            if (a.Race != null) AddRace(a);
            if (a.Class != null) AddClass(a);
            if (a.Background != null) AddBackground(a);
            AddEquipment(a, d.EquipmentMode != EquipmentMode.Package);
            AddSpells(a, d);
            return a;
        }

        // ---------- Race ----------
        void AddRace(Analysis a)
        {
            var from = new Origin { Step = BuilderStep.Race, Source = a.Race.Name, GrantSource = a.Race.Name };
            a.Bonuses.AddRange(Safe(a.Race.AbilityBonuses));
            AddChoice(a, a.Race.AbilityBonusOptions, from, RacePrefix + "ability");
            foreach (var id in Safe(a.Race.Languages)) Gain(a, id, a.Race.Name);
            AddChoice(a, a.Race.LanguageOptions, from, RacePrefix + "languages");
            foreach (var id in Safe(a.Race.Traits)) AddTrait(a, id, a.Race.Name, 0);
            if (a.Subrace == null) return;
            a.Bonuses.AddRange(Safe(a.Subrace.AbilityBonuses));
            foreach (var id in Safe(a.Subrace.RacialTraits)) AddTrait(a, id, a.Subrace.Name, 0);
        }

        void AddTrait(Analysis a, string traitId, string race, int depth)
        {
            if (!(Data.Find(traitId) is RacialTrait t) || !a.FeatureIds.Add(t.Id)) return;
            a.Features.Add(new KeyValuePair<Definition, string>(t, race));
            var from = new Origin { Step = BuilderStep.Race, Source = t.Name, GrantSource = race, Owner = t.Id };
            string key = RacePrefix + Tail(t.Id);

            AddExceptions(a, t.Id, from, key);
            foreach (var p in Safe(t.Proficiencies)) GainProficiency(a, p, from, key);
            AddChoice(a, t.ProficiencyChoices, from, key + "/proficiencies", depth);
            AddChoice(a, t.LanguageOptions, from, key + "/languages", depth);
            var s = t.TraitSpecific;
            if (s == null) return;
            foreach (var spell in Safe(s.Spells))
                if (spell.CharacterLevel <= a.Level && Data.Find(spell.Spell) is Spell known)
                {
                    a.RacialSpells.Add(new KeyValuePair<string, RacialTrait>(spell.Spell, t));
                    // One that can be cast once a day does not keep the class from learning it as well.
                    if (known.IsCantrip) Gain(a, spell.Spell, race);
                }
            AddChoice(a, s.SpellOptions, from, key + "/spells", depth);
            AddChoice(a, s.SubtraitOptions, from, key, depth, title: t.Name);
        }

        // ---------- Class ----------
        void AddClass(Analysis a)
        {
            var c = a.Class;
            var from = new Origin { Step = BuilderStep.Class, Source = c.Name, GrantSource = c.Name };
            foreach (var p in Safe(c.Proficiencies)) GainProficiency(a, p, from, ClassPrefix.TrimEnd('/'));
            foreach (var choice in Safe(c.ProficiencyChoices))
                AddChoice(a, choice, from, UniqueKey(a, ClassPrefix + (KindOf(choice) == "skill" ? "skills" : "tools")));
            for (int level = 1; level <= a.Level; level++)
            {
                foreach (var id in Safe(LevelRow(c.Id, null, level)?.Features)) AddFeature(a, id, c.Name, 0, level);
                if (a.Subclass != null)
                    foreach (var id in Safe(LevelRow(c.Id, a.Subclass.Id, level)?.Features)) AddFeature(a, id, SubclassLabel(a.Subclass), 0, level);
            }
        }

        void AddFeature(Analysis a, string featureId, string source, int depth, int level)
        {
            if (!(Data.Find(featureId) is ClassFeature f) || !a.FeatureIds.Add(f.Id)) return;
            a.Features.Add(new KeyValuePair<Definition, string>(f, source));
            var from = new Origin { Step = level > 1 ? BuilderStep.Levels : BuilderStep.Class, Source = a.Class.Name, GrantSource = source, Owner = f.Id, Level = level };
            string key = ClassPrefix + Tail(f.Id), title = WithoutParenthesis(f.Name);

            AddExceptions(a, f.Id, from, key);
            if (Exceptions.IsScoreIncrease(f.Id)) AddIncrease(a, from, key);
            if (Exceptions.SkillChoices.TryGetValue(f.Id, out int skills))
            {
                var any = AddNode(a, from, key + "/skills", title, skills, depth, ProficienciesOf("skill").Select(p => EntryOf(p.Id)).ToList());
                if (any != null) any.Noun = "skill";
            }
            var s = f.FeatureSpecific;
            if (s == null) return;
            if (Safe(s.Invocations).Count > 0) AddInvocations(a, s.Invocations, from, key, title);
            AddChoice(a, s.SubfeatureOptions, from, key, depth, title: title);
            AddChoice(a, s.ExpertiseOptions, from, UniqueKey(a, key), depth, Role.Expertise, title);
            string family = FamilyOf(f);
            var terrain = AddTextChoice(a, s.TerrainTypeOptions, from, key + "/terrain", depth, title);
            if (terrain != null) terrain.Family = family;
            var enemy = AddTextChoice(a, s.EnemyTypeOptions, from, key + "/enemy", depth, title);
            if (enemy == null) return;
            enemy.Family = family;
            AddFavoredEnemyDetails(a, enemy, from);
        }

        /// <summary>Ability Score Improvement: two points, or a feat instead.</summary>
        void AddIncrease(Analysis a, Origin from, string key)
        {
            var feats = Data.All<Feat>().Select(f =>
            {
                var e = EntryOf(f.Id);
                e.NeedsScores = Safe(f.Prerequisites);
                return e;
            }).ToList();
            var feat = AddNode(a, from, key + "/feat", "A feat instead", 1, 0, feats);
            bool taken = false;
            if (feat != null)
            {
                feat.Slot.Required = false;
                feat.Slot.Kind = "feat";
                feat.Noun = "feat";
                if (a.Picks.TryGetValue(feat.Slot.Key, out var picks))
                    foreach (var pick in picks.Where(p => Data.Find(p) is Feat && a.FeatureIds.Add(p)))
                    {
                        a.Features.Add(new KeyValuePair<Definition, string>(Data.Find(pick), "Feat, level " + from.Level));
                        taken = true;
                    }
            }
            if (taken) return;
            var node = AddNode(a, from, key, "Raise your abilities", 2, 0, Data.Abilities.Select(x => new Entry
            {
                Key = x.Id, RefId = x.Id, Label = x.FullName, Bonus = new AbilityBonus { AbilityScore = x.Id, Bonus = 1 },
            }).ToList());
            if (node == null) return;
            node.Increase = true;
            node.Noun = "ability point";
            node.Slot.AllowDuplicates = true;
            node.Slot.Help = "Two points: +2 to one ability, or +1 to two. No higher than " + BuilderNumbers.ScoreCap + ".";
        }

        /// <summary>One slot for all invocations known at this level, so that they can be swapped.</summary>
        void AddInvocations(Analysis a, List<string> all, Origin from, string key, string title)
        {
            int count = 0;
            for (int level = from.Level; level <= a.Level; level++)
            {
                int known = LevelRow(a.Class.Id, null, level)?.ClassSpecific?.InvocationsKnown ?? 0;
                if (known > count) from.Level = level;
                count = known;
            }
            var node = AddNode(a, from, key, title, count, 0, all.Select(id => Data.Find(id) as ClassFeature).Where(f => f != null).Select(f =>
            {
                var e = EntryOf(f.Id);
                e.Label = WithoutPrefix(e.Label, "Eldritch Invocation: ");
                e.Needs = Safe(f.Prerequisites);
                return e;
            }).OrderBy(e => e.Label, StringComparer.Ordinal).ToList());
            if (node == null) return;
            node.Noun = "invocation";
            node.Slot.Help = "At each new level you may also swap one you know for another.";
            if (a.Picks.TryGetValue(key, out var picks))
                foreach (var pick in picks) if (node.Entries.Any(e => e.Key == pick)) AddFeature(a, pick, from.GrantSource, 1, from.Level);
        }

        static string WithoutPrefix(string text, string prefix) => text != null && text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? text.Substring(prefix.Length) : text;

        /// <summary>"Alternatively two races of humanoid", and "one language spoken by your favored enemies, if they speak one at all".</summary>
        void AddFavoredEnemyDetails(Analysis a, Node enemy, Origin from)
        {
            if (!a.Picks.TryGetValue(enemy.Slot.Key, out var picked) || picked.Count == 0) return;
            var enemies = new List<string>(picked);
            if (enemies.Remove(Exceptions.HumanoidEnemies))
            {
                var races = AddTexts(a, from, enemy.Slot.Key + "/races", "Favored humanoids", 2, enemy.Slot.Depth + 1,
                    Data.Races.Select(r => r.Name).Concat(Exceptions.HumanoidRaces.Select(Capital)).OrderBy(n => n, StringComparer.Ordinal));
                foreach (var e in races.Entries)
                    if (Data.Races.FirstOrDefault(r => r.Name == e.Label) is Race r) e.RefId = r.Id;
                races.Noun = "favored humanoid race";
                if (a.Picks.TryGetValue(races.Slot.Key, out var chosen)) enemies.AddRange(chosen);
            }

            var spoken = new HashSet<string>();
            foreach (var enemyName in enemies)
            {
                var speakers = Exceptions.EnemySpeakers.TryGetValue(enemyName, out var names) ? names : new[] { enemyName };
                foreach (var l in Data.Languages)
                    if (Safe(l.TypicalSpeakers).Any(s => speakers.Contains(s, StringComparer.OrdinalIgnoreCase))) spoken.Add(l.Id);
                foreach (var r in Data.Races.Where(r => Slug(r.Name) == enemyName)) spoken.UnionWith(Safe(r.Languages));
            }
            var entries = Data.Languages.Select(l => EntryOf(l.Id)).ToList();
            foreach (var e in entries)
                if (spoken.Contains(e.RefId)) e.Group = "Spoken by your favored enemy";
            var node = AddNode(a, from, enemy.Slot.Key + "/language", "Favored enemy's language", 1, enemy.Slot.Depth + 1,
                entries.OrderBy(e => spoken.Contains(e.RefId) ? 0 : 1).ToList());
            if (node == null) return;
            node.Slot.Required = false;
            node.Slot.Help = "One language your favored enemies speak, if they speak one at all.";
        }

        // ---------- Background ----------
        void AddBackground(Analysis a)
        {
            var b = a.Background;
            var from = new Origin { Step = BuilderStep.Background, Source = b.Name, GrantSource = b.Name };
            foreach (var p in Safe(b.StartingProficiencies)) GainProficiency(a, p, from, BackgroundPrefix.TrimEnd('/'));
            int known = 0;
            foreach (var l in Safe(b.Languages))
                if (a.Has(l)) known++;
                else Gain(a, l, b.Name);
            // A language the character has already is replaced by one more to choose.
            var languages = b.LanguageOptions;
            if (known > 0) languages = new Choice { Choose = (languages?.Choose ?? 0) + known, Type = "languages", From = new OptionSet { OptionSetType = "resource_list", Collection = "languages" } };
            AddChoice(a, languages, from, BackgroundPrefix + "languages");
            void Suggestion(Choice c, string key, string title)
            {
                var n = AddChoice(a, c, from, BackgroundPrefix + key, title: title);
                if (n != null) n.Slot.Required = false;
            }
            Suggestion(b.PersonalityTraits, "personality", "Personality traits");
            Suggestion(b.Ideals, "ideal", "Ideal");
            Suggestion(b.Bonds, "bond", "Bond");
            Suggestion(b.Flaws, "flaw", "Flaw");
        }

        // ---------- Equipment ----------
        void AddEquipment(Analysis a, bool hidden)
        {
            void Add(List<Choice> choices, string source, string prefix)
            {
                var from = new Origin { Step = BuilderStep.Equipment, Source = source, GrantSource = source, Hidden = hidden };
                int i = 0;
                foreach (var c in Safe(choices)) AddChoice(a, c, from, prefix + ++i);
            }
            if (a.Class != null) Add(a.Class.StartingEquipmentOptions, a.Class.Name, ClassGearPrefix);
            if (a.Background != null) Add(a.Background.StartingEquipmentOptions, a.Background.Name, BackgroundGearPrefix);
        }

        // ---------- Spells ----------
        bool CastsAt(CharacterClass c, int level)
        {
            if (c?.Spellcasting == null || c.Spellcasting.Level > level) return false;
            var row = LevelRow(c.Id, null, level)?.Spellcasting;
            return row != null && ((row.CantripsKnown ?? 0) > 0 || MaxSpellLevel(row) > 0);
        }

        static int MaxSpellLevel(LevelSpellcasting row)
        {
            for (int l = 9; l > 0; l--) if (row.Slots(l) > 0) return l;
            return 0;
        }

        void AddSpells(Analysis a, CharacterDraft d)
        {
            var c = a.Class;
            if (!CastsAt(c, a.Level)) return;
            var row = LevelRow(c.Id, null, a.Level).Spellcasting;
            int maxLevel = MaxSpellLevel(row);
            var from = new Origin { Step = BuilderStep.Spells, Source = c.Name, GrantSource = c.Name };
            var list = SpellList(c.Id).ToList();

            // Classes with "spells known" get subclass spells as extra options (the Fiend); classes that prepare have them always prepared (Life).
            bool known = row.SpellsKnown != null;
            foreach (var s in Safe(a.Subclass?.Spells))
            {
                if (!(Data.Find(s.Spell) is Spell spell) || !Safe(s.Prerequisites).All(p => IsReached(a, p))) continue;
                if (!known) { if (!a.AlwaysPrepared.Contains(spell.Id)) a.AlwaysPrepared.Add(spell.Id); }
                else if (!list.Contains(spell)) list.Add(spell);
            }

            Node Add(string key, string title, string noun, int choose, IEnumerable<Spell> spells, Role role = Role.Grant)
            {
                var n = AddNode(a, from, SpellsPrefix + key, title, choose, 0, spells.OrderBy(s => s.Level)
                    .ThenBy(s => s.Name, StringComparer.Ordinal).Select(s => EntryOf(s.Id)).ToList(), role, keepEmpty: role == Role.Prepared);
                if (n != null) n.Noun = noun;
                return n;
            }

            Add("cantrips", "Cantrips", "cantrip", (row.CantripsKnown ?? 0) + a.FeatureIds.Count(f => f == Exceptions.BonusCantrip), list.Where(s => s.Level == 0));
            var leveled = list.Where(s => s.Level > 0 && s.Level <= maxLevel).ToList();
            var special = LevelRow(c.Id, null, a.Level).ClassSpecific;
            if (known)
            {
                // Magical Secrets are part of the number in the table, the Lore bard's extra ones are not.
                int secrets = a.FeatureIds.Count(f => f.StartsWith(Exceptions.MagicalSecrets, StringComparison.Ordinal)) * 2;
                Add("known", "Spells known", "spell", row.SpellsKnown.Value - secrets, leveled);
                var any = Data.Spells.Where(s => s.Level <= maxLevel).ToList();
                Add("secrets", "Magical Secrets", "spell from any class", secrets, any);
                if (a.FeatureIds.Contains(Exceptions.MoreSecrets)) Add("lore-secrets", "Additional Magical Secrets", "spell from any class", 2, any);
                if (a.FeatureIds.Contains(Exceptions.PactOfTheTome)) Add("tome", "Book of Shadows", "cantrip from any class", 3, Data.Spells.Where(s => s.Level == 0));
                if (a.FeatureIds.Contains(Exceptions.AncientSecrets)) Add("ancient-secrets", "Ancient Secrets", "ritual", 2, Data.Spells.Where(s => s.Level == 1 && s.Ritual));
                foreach (var (level, arcana) in Arcana(special)) Add("arcanum-" + level, "Mystic Arcanum, level " + level, "level " + level + " spell", arcana, SpellList(c.Id).Where(s => s.Level == level));
                return;
            }

            bool book = Exceptions.SpellbookSpells.TryGetValue(c.Id, out int inBook);
            inBook += Exceptions.SpellbookPerLevel * (a.Level - 1);
            int levelPart = c.Spellcasting.Level > 1 ? a.Level / 2 : a.Level; // the paladin counts half
            if (book)
            {
                Add("book", "Spellbook", "spell for the spellbook", inBook, leveled);
                var chosen = a.Picks.TryGetValue(SpellsPrefix + "book", out var p) ? p : new List<string>();
                leveled = leveled.Where(s => chosen.Contains(s.Id)).ToList();
            }
            var ability = Data.Find(c.Spellcasting.SpellcastingAbility) as Ability;
            int? score = ability == null ? null : TotalScore(d, a, ability.Id);
            int count = Math.Max(1, Modifier(score) + levelPart);
            // Clearing or re-rolling the score must not throw away what was prepared: keep it until there is a score again.
            if (score == null && d.Choices != null && d.Choices.TryGetValue(SpellsPrefix + "prepared", out var earlier) && earlier != null)
                count = Math.Max(count, Math.Min(earlier.Count, Modifier(BuilderNumbers.ScoreCap) + levelPart));
            var prepared = Add("prepared", "Prepared spells", "prepared spell", count, leveled, Role.Prepared);
            if (a.FeatureIds.Contains(Exceptions.SpellMastery))
                foreach (int level in new[] { 1, 2 }) Add("mastery-" + level, "Spell Mastery, level " + level, "level " + level + " spell to master", 1, leveled.Where(s => s.Level == level), Role.Prepared);
            if (a.FeatureIds.Contains(Exceptions.SignatureSpell)) Add("signature", "Signature Spells", "signature spell", 2, leveled.Where(s => s.Level == 3), Role.Prepared);
            if (prepared == null) return;
            prepared.Slot.Help = (score == null && ability != null
                    ? "Set " + ability.FullName + " first: you prepare " + ability.FullName + " modifier + " + (c.Spellcasting.Level > 1 ? "half your " : "") + "level spells, at least one."
                    : "Your " + (ability?.FullName ?? "ability") + " modifier + " + (c.Spellcasting.Level > 1 ? "half your " : "") + "level, at least one. You can prepare others after a long rest.")
                + (book && leveled.Count == 0 ? " Fill the spellbook first." : "");
        }

        static IEnumerable<(int level, int count)> Arcana(ClassSpecific s)
        {
            if (s == null) yield break;
            yield return (6, s.MysticArcanumLevel6 ?? 0);
            yield return (7, s.MysticArcanumLevel7 ?? 0);
            yield return (8, s.MysticArcanumLevel8 ?? 0);
            yield return (9, s.MysticArcanumLevel9 ?? 0);
        }

        /// <summary>A subclass spell's prerequisite: a class level (level.cleric-1) or a feature the character has.</summary>
        bool IsReached(Analysis a, string id) => Data.Find(id) is ClassLevel l
            ? l.Class == a.Class.Id && l.Level <= a.Level : a.FeatureIds.Contains(id);

        // ---------- Grants ----------
        static void Gain(Analysis a, string id, string source)
        {
            if (id == null || a.Fixed.ContainsKey(id)) return;
            a.Fixed.Add(id, source);
            a.Gained.Add(id);
        }

        /// <summary>
        /// A fixed proficiency. If an earlier source already gave the same skill or tool, the player chooses another of the
        /// same kind (2014 rule; the compendium's text does not include it).
        /// </summary>
        void GainProficiency(Analysis a, string id, Origin from, string keyPrefix)
        {
            if (!(Data.Find(id) is Proficiency p)) return;
            string kind = KindOf(p);
            if (!a.Fixed.TryGetValue(id, out var earlier) || (kind != "skill" && kind != "tool"))
            {
                Gain(a, id, from.GrantSource);
                return;
            }
            var node = AddNode(a, from, UniqueKey(a, keyPrefix + "/replace-" + Tail(id)), kind == "skill" ? "Another skill" : "Another tool", 1, 0,
                ProficienciesOf(kind).Select(x => EntryOf(x.Id)).ToList());
            if (node != null) node.Slot.Help = "You already have " + DisplayName(p) + " from " + earlier + ", so choose another " + kind + ".";
        }

        void AddExceptions(Analysis a, string id, Origin from, string key)
        {
            if (Exceptions.Languages.TryGetValue(id, out var languages))
                foreach (var l in languages) Gain(a, l, from.GrantSource);
            if (Exceptions.Proficiencies.TryGetValue(id, out var proficiencies))
                foreach (var p in proficiencies) GainProficiency(a, p, from, key);
        }

        // ---------- Building nodes ----------
        Node AddChoice(Analysis a, Choice c, Origin from, string key, int depth = 0, Role role = Role.Grant, string title = null)
        {
            if (c?.From == null || c.Choose <= 0) return null;
            var entries = Entries(c);
            if (a.Class != null && Exceptions.MeleeOnly.Contains(a.Class.Id + " " + key)) entries.RemoveAll(e => (Data.Find(e.RefId) as Gear)?.WeaponRange != "Melee");
            var node = AddNode(a, from, key, title ?? TitleOf(c, entries), c.Choose, depth, entries, role);
            if (node == null) return null;
            node.Noun = node.Entries.Any(e => e.Nested.Count > 0) ? null : NounOf(c);
            if (role == Role.Expertise && node.Noun != null)
            {
                node.Noun += " for " + (Data.Find(from.Owner)?.Name ?? "expertise");
                if (depth > 0) node.Slot.Title = Capital(Plural(node.Noun, 2));
            }
            if (node.Slot.Kind == "equipment") node.Slot.AllowDuplicates = c.Choose > 1;

            // What the picked options bring along: nested choices, then traits and features with their own.
            if (!a.Picks.TryGetValue(key, out var picks)) return node;
            var seen = new Dictionary<string, int>();
            foreach (var pick in picks)
            {
                var e = node.Entries.Find(x => x.Key == pick);
                if (e == null) continue;
                seen.TryGetValue(pick, out int n);
                seen[pick] = n + 1;
                for (int i = 0; i < e.Nested.Count; i++)
                    AddChoice(a, e.Nested[i], from, key + "/" + e.Key + (n > 0 ? "#" + (n + 1) : "") + "/" + i, depth + 1, role);
                if (role != Role.Grant) continue;
                foreach (var leaf in e.Leaves)
                    if (Data.Find(leaf.Id) is RacialTrait) AddTrait(a, leaf.Id, from.GrantSource, depth + 1);
                    else if (Data.Find(leaf.Id) is ClassFeature) AddFeature(a, leaf.Id, from.GrantSource, depth + 1, Math.Max(1, from.Level));
            }
            return node;
        }

        Node AddTextChoice(Analysis a, TextChoice c, Origin from, string key, int depth, string title) =>
            c?.From?.Options == null ? null : AddTexts(a, from, key, title, c.Choose, depth, c.From.Options);

        Node AddTexts(Analysis a, Origin from, string key, string title, int choose, int depth, IEnumerable<string> texts) =>
            AddNode(a, from, key, title, choose, depth, texts.Select(t => new Entry { Key = Slug(t), Label = Capital(t) }).ToList());

        /// <summary>Null (and nothing added) when there is nothing to choose.</summary>
        Node AddNode(Analysis a, Origin from, string key, string title, int choose, int depth, List<Entry> entries, Role role = Role.Grant, bool keepEmpty = false)
        {
            if (choose <= 0 || (entries.Count == 0 && !keepEmpty)) return null;
            var used = new HashSet<string>();
            foreach (var e in entries)
            {
                string k = e.Key;
                for (int i = 2; !used.Add(e.Key); i++) e.Key = k + "-" + i;
            }
            var node = new Node
            {
                Role = role, GrantSource = from.GrantSource, Owner = from.Owner, Hidden = from.Hidden, Entries = entries,
                Slot = new ChoiceSlot { Key = key, Step = from.Step, Source = from.Source, Title = title, Choose = choose, Depth = depth, Kind = KindOf(entries), Level = Math.Max(1, from.Level) },
            };
            // A picked proficiency that is not on the list may be one of the extra ones (see Check).
            if (role == Role.Grant && CanExtend(node) && a.Picks.TryGetValue(key, out var picks))
                foreach (var p in picks)
                    if (!used.Contains(p) && Data.Find(p) is Proficiency extra && KindOf(extra) == node.Slot.Kind)
                    {
                        used.Add(p);
                        entries.Add(ExtraEntry(p));
                    }
            a.Nodes.Add(node);
            return node;
        }

        static bool CanExtend(Node n) => (n.Slot.Kind == "skill" || n.Slot.Kind == "tool") && n.Entries.All(e => e.Nested.Count == 0);

        Entry ExtraEntry(string proficiencyId)
        {
            var e = EntryOf(proficiencyId);
            e.Extra = true;
            e.Group = "Others";
            return e;
        }

        static string UniqueKey(Analysis a, string key)
        {
            string k = key;
            for (int i = 2; a.Nodes.Any(n => n.Slot.Key == k); i++) k = key + "-" + i;
            return k;
        }

        List<Entry> Entries(Choice c)
        {
            var set = c.From;
            switch (set.OptionSetType)
            {
                case "options_array":
                    return Safe(set.Options).Select((o, i) => EntryOf(o, i)).Where(e => e != null && !Exceptions.IsExcluded(c, e.Key)).ToList();
                case "equipment_category":
                    var gear = Safe((Data.Find(set.EquipmentCategory) as GearCategory)?.GearIds).Select(id => Data.Find(id) as Gear).Where(g => g != null).ToList();
                    bool ranges = gear.Select(g => g.WeaponRange).Distinct().Count() > 1;
                    return gear.Select(g =>
                    {
                        var e = EntryOf(g.Id);
                        if (ranges) e.Group = g.WeaponRange;
                        return e;
                    }).ToList();
                case "resource_list":
                    return Collection(set.Collection).Select(EntryOf).ToList();
                default: return new List<Entry>();
            }
        }

        IEnumerable<string> Collection(string name)
        {
            switch (name)
            {
                case "languages": return Data.Languages.Select(l => l.Id);
                case "skills": return ProficienciesOf("skill").Select(p => p.Id);
                case "tools": return ProficienciesOf("tool").Select(p => p.Id);
                case "proficiencies": return Data.Proficiencies.Select(p => p.Id);
                case "spells": return Data.Spells.Select(s => s.Id);
                case "equipment": return Data.Gear.Select(g => g.Id);
                default: return Enumerable.Empty<string>();
            }
        }

        /// <summary>An option as an entry, or null when it makes no sense here (missing id, unknown type).</summary>
        Entry EntryOf(Option o, int index)
        {
            switch (o?.OptionType)
            {
                case "reference":
                    return Data.Find(o.Item) == null ? null : EntryOf(o.Item);
                case "counted_reference":
                    if (Data.Find(o.Of) == null) return null;
                    var counted = EntryOf(o.Of);
                    int count = Math.Max(1, o.Count ?? 1);
                    counted.Leaves[0] = new Leaf(o.Of, count);
                    if (count > 1) counted.Label += " ×" + count;
                    counted.Prerequisites.AddRange(Safe(o.Prerequisites));
                    return counted;
                case "choice":
                    if (o.Choice?.From == null) return null;
                    return new Entry
                    {
                        Key = o.Choice.Description != null ? Slug(o.Choice.Description) : "choice-" + (index + 1),
                        Label = Capital(o.Choice.Description ?? NumberWord(o.Choice.Choose) + " " + Plural(NounOf(o.Choice), o.Choice.Choose)),
                        Nested = { o.Choice },
                    };
                case "multiple":
                    var parts = Safe(o.Items).Select((x, i) => EntryOf(x, i)).Where(e => e != null).ToList();
                    if (parts.Count == 0) return null;
                    var all = new Entry { Key = "bundle-" + (index + 1), Label = string.Join(" + ", parts.Select(p => p.Label)) };
                    foreach (var p in parts)
                    {
                        all.Leaves.AddRange(p.Leaves);
                        all.Nested.AddRange(p.Nested);
                        all.Prerequisites.AddRange(p.Prerequisites);
                    }
                    all.Summary = string.Join("; ", parts.Where(p => p.Summary != null).Select(p => p.Label + ": " + p.Summary));
                    if (all.Summary.Length == 0) all.Summary = null;
                    return all;
                case "string":
                    return o.Text == null ? null : new Entry { Key = Slug(o.Text), Label = o.Text };
                case "ideal":
                    if (o.Description == null) return null;
                    int dot = o.Description.IndexOf('.');
                    return new Entry
                    {
                        Key = Slug(dot > 0 ? o.Description.Substring(0, dot) : o.Description), Label = o.Description,
                        Summary = Safe(o.Alignments).Count == Data.All<Alignment>().Count ? "Any alignment"
                            : string.Join(", ", Safe(o.Alignments).Select(x => Data.Find(x)?.Name).Where(n => n != null)),
                    };
                case "ability_bonus":
                    if (!(Data.Find(o.AbilityScore) is Ability ability)) return null;
                    int bonus = o.Bonus ?? 1;
                    return new Entry
                    {
                        Key = ability.Id, RefId = ability.Id, Label = ability.FullName + " " + Signed(bonus),
                        Bonus = new AbilityBonus { AbilityScore = ability.Id, Bonus = bonus },
                    };
                default: return null;
            }
        }

        /// <summary>A plain "this entry" option. The id must exist.</summary>
        Entry EntryOf(string id)
        {
            var def = Data.Find(id);
            // Skills and tools show what they are, not the proficiency record around it.
            string shown = def is Proficiency p && Data.Find(p.Reference) != null ? p.Reference : id;
            return new Entry
            {
                Key = id, RefId = shown, Label = DisplayName(def), Summary = Summary(shown), Leaves = { new Leaf(id, 1) },
                Group = def is Language l ? l.Type : def is Spell s ? Data.Find(s.SchoolId)?.Name : null,
            };
        }

        // ---------- Checking picks ----------
        /// <summary>Fill Valid of every node, then what the character has (Held, Expertise, GearProficiency).</summary>
        void Check(Analysis a)
        {
            foreach (var n in a.Nodes)
                if (n.Role == Role.Grant && n.Slot.Kind != "equipment") CheckGrant(a, n);
            foreach (var id in a.Gained)
                if (Data.Find(id) is Proficiency p) a.GearProficiency.UnionWith(GearOf(p));
            foreach (var n in a.Nodes)
                if (n.Role != Role.Grant || n.Slot.Kind == "equipment")
                {
                    foreach (var e in n.Entries) e.Blocked = WhyBlocked(a, n, e);
                    TakeValid(a, n);
                    if (n.Role == Role.Expertise)
                        foreach (var leaf in n.Picked.SelectMany(e => e.Leaves)) a.Expertise.Add(leaf.Id);
                }
        }

        void CheckGrant(Analysis a, Node n)
        {
            if (n.Increase)
            {
                TakeIncreases(a, n);
                return;
            }
            int free = 0;
            foreach (var e in n.Entries)
            {
                e.Blocked = WhyBlocked(a, n, e);
                if (!e.Extra && !e.Leaves.Any(l => a.Fixed.ContainsKey(l.Id) || PickedElsewhere(a, n, l.Id))) free++;
            }
            if (free < n.Slot.Choose && CanExtend(n))
            {
                // Too much of the list is already known: the missing ones may come from all others of that kind.
                foreach (var p in ProficienciesOf(n.Slot.Kind))
                    if (n.Entries.All(e => e.Key != p.Id))
                    {
                        var extra = ExtraEntry(p.Id);
                        extra.Blocked = WhyBlocked(a, n, extra);
                        n.Entries.Add(extra);
                    }
                n.Slot.Choose = Math.Min(n.Slot.Choose, n.Entries.Count(e => e.Blocked == null));
                TakeValid(a, n, Math.Max(0, n.Slot.Choose - free));
            }
            else
            {
                n.Entries.RemoveAll(e => e.Extra);
                n.Slot.Choose = Math.Min(n.Slot.Choose, free);
                TakeValid(a, n);
            }
            foreach (var e in n.Picked)
                foreach (var leaf in e.Leaves)
                    if (!a.Has(leaf.Id))
                    {
                        a.Held.Add(leaf.Id, n);
                        a.Gained.Add(leaf.Id);
                    }
        }

        /// <summary>Points into scores that are below the cap; the earlier improvements come first.</summary>
        static void TakeIncreases(Analysis a, Node n)
        {
            n.Valid = new List<string>();
            var before = a.Nodes.Where(o => o.Increase).TakeWhile(o => o != n).ToList();
            int Room(string id)
            {
                // ScoreOf counts all picks, also those that do not hold: go back to the score without any improvement.
                if (!(a.StartScore(id) is int start)) return n.Slot.Choose;
                return BuilderNumbers.ScoreCap - start - before.Sum(o => o.Valid.Count(k => k == id));
            }
            var room = n.Entries.ToDictionary(e => e.Key, e => Room(e.Key));
            n.Slot.Choose = Math.Min(n.Slot.Choose, room.Values.Sum(r => Math.Max(0, r)));
            if (a.Picks.TryGetValue(n.Slot.Key, out var picks))
                foreach (var key in picks)
                    if (n.Valid.Count < n.Slot.Choose && room.TryGetValue(key, out int left) && left > 0)
                    {
                        n.Valid.Add(key);
                        room[key]--;
                    }
        }

        /// <summary>The picks of a node that hold: on the list, not blocked, not double, within the limit (trimmed from the end).</summary>
        static void TakeValid(Analysis a, Node n, int extras = 0)
        {
            n.Valid = new List<string>();
            if (!a.Picks.TryGetValue(n.Slot.Key, out var picks)) return;
            foreach (var key in picks)
            {
                var e = n.Entries.Find(x => x.Key == key);
                if (e == null || e.Blocked != null || n.Valid.Count >= n.Slot.Choose) continue;
                if (!n.Slot.AllowDuplicates && n.Valid.Contains(key)) continue;
                if (e.Extra && extras-- <= 0) continue;
                n.Valid.Add(key);
            }
        }

        static bool PickedElsewhere(Analysis a, Node n, string id) => a.Nodes.Any(o => o != n && !o.Hidden && o.Role == Role.Grant
            && o.Slot.Kind == n.Slot.Kind && o.Slot.Kind != "equipment" && a.Picks.TryGetValue(o.Slot.Key, out var picks)
            && picks.Any(k => k == id || o.Entries.Any(e => e.Key == k && e.Leaves.Any(l => l.Id == id))));

        /// <summary>Once the picks are settled: what the player may click now (own picks count for the other slots only).</summary>
        void Block(Analysis a)
        {
            foreach (var n in a.Nodes)
            {
                if (n.Increase)
                {
                    foreach (var e in n.Entries)
                    {
                        int? score = a.ScoreOf(e.Key);
                        e.Blocked = score >= BuilderNumbers.ScoreCap ? "Already " + BuilderNumbers.ScoreCap : null;
                        e.Summary = score == null ? "No score yet" : "Now " + score + ", modifier " + Signed(Modifier(score));
                    }
                    continue;
                }
                int extras = 0;
                if (n.Role == Role.Grant && n.Entries.Any(e => e.Extra))
                    extras = n.Slot.Choose - n.Entries.Count(e => !e.Extra && WhyBlocked(a, n, e) == null) - n.Picked.Count(e => e.Extra);
                foreach (var e in n.Entries)
                {
                    e.Blocked = n.Valid.Contains(e.Key) ? null : WhyBlocked(a, n, e);
                    if (e.Extra && e.Blocked == null && !n.Valid.Contains(e.Key) && extras <= 0) e.Blocked = "Choose from the slot's own list first";
                }
            }
        }

        string WhyBlocked(Analysis a, Node n, Entry e)
        {
            if (n.Slot.Kind == "equipment")
            {
                foreach (var need in e.Prerequisites)
                    if (need?.Type == "proficiency" && Data.Find(need.Proficiency) is Proficiency p && !IsProficient(a, p))
                        return "Needs proficiency with " + DisplayName(p).ToLowerInvariant();
                return null;
            }
            foreach (var need in Safe(e.Needs))
            {
                if (need.Level is int level && a.Level < level) return "Needs level " + level;
                // The spells are checked after the class features, so look at their picks too.
                if (need.Spell != null && !a.Has(need.Spell) && !a.Nodes.Any(o => o.Slot.Kind == "spell" && a.Picks.TryGetValue(o.Slot.Key, out var spells) && spells.Contains(need.Spell))) return "Needs " + NameOf(need.Spell);
                if (need.Feature != null && !a.FeatureIds.Contains(need.Feature)) return "Needs " + NameOf(need.Feature);
            }
            foreach (var need in Safe(e.NeedsScores))
                if (!(a.ScoreOf(need.AbilityScore) >= need.MinimumScore)) return "Needs " + FullAbilityName(need.AbilityScore) + " " + need.MinimumScore;
            if (n.Family != null && a.Nodes.Any(o => o != n && o.Family == n.Family && o.Valid.Contains(e.Key))) return "Already chosen";
            foreach (var leaf in e.Leaves)
            {
                if (n.Role == Role.Prepared)
                {
                    if (a.AlwaysPrepared.Contains(leaf.Id)) return "Always prepared (" + SubclassLabel(a.Subclass) + ")";
                    continue;
                }
                if (n.Role == Role.Expertise)
                {
                    if (!a.Has(leaf.Id)) return "Not proficient";
                    if (a.Nodes.Any(o => o != n && o.Role == Role.Expertise && o.Picked.Any(x => x.Leaves.Any(l => l.Id == leaf.Id)))) return "Already chosen for expertise";
                    continue;
                }
                string source = a.Fixed.TryGetValue(leaf.Id, out var s) ? s
                    : a.Held.TryGetValue(leaf.Id, out var holder) && holder != n ? holder.GrantSource : null;
                if (source == null) continue;
                switch (Definition.KindOf(leaf.Id))
                {
                    case "proficiency": return "Already proficient from " + source;
                    case "language": case "spell": return "Already known from " + source;
                    default: return "Already chosen (" + source + ")";
                }
            }
            return null;
        }

        /// <summary>The proficiency itself, or one that covers all its gear (martial weapons for warhammers).</summary>
        bool IsProficient(Analysis a, Proficiency p)
        {
            if (a.Has(p.Id)) return true;
            var gear = GearOf(p);
            return gear.Count > 0 && gear.IsSubsetOf(a.GearProficiency);
        }

        static ChoiceSlot BuildSlot(Node n)
        {
            var s = n.Slot;
            s.Selected = new List<string>(n.Valid);
            s.Options = n.Entries.Select(e => new ChoiceOption
            {
                Key = e.Key, Label = e.Label, Summary = e.Summary, RefId = e.RefId, Group = e.Group, Blocked = e.Blocked,
            }).ToList();
            return s;
        }

        // ---------- Lookups ----------
        static readonly HashSet<string> NoGear = new HashSet<string>();
        readonly Dictionary<string, HashSet<string>> gearByProficiency = new Dictionary<string, HashSet<string>>();
        /// <summary>Gear a proficiency covers. Shields are always their own proficiency, also for "all armor".</summary>
        HashSet<string> GearOf(Proficiency p)
        {
            if (gearByProficiency.TryGetValue(p.Id, out var set)) return set;
            switch (Data.Find(p.Reference))
            {
                case Gear g: set = new HashSet<string> { g.Id }; break;
                case GearCategory c:
                    set = new HashSet<string>(Safe(c.GearIds));
                    if (set.Any(id => !IsShield(Data.Find(id) as Gear))) set.RemoveWhere(id => IsShield(Data.Find(id) as Gear));
                    break;
                default: set = NoGear; break;
            }
            return gearByProficiency[p.Id] = set;
        }

        static bool IsShield(Gear g) => g?.ArmorCategory == "Shield";

        readonly Dictionary<string, ClassLevel> levelRows = new Dictionary<string, ClassLevel>();
        /// <summary>A class's level row, or its subclass's (null = the class itself).</summary>
        ClassLevel LevelRow(string classId, string subclassId, int level)
        {
            if (levelRows.Count == 0)
                foreach (var l in Data.All<ClassLevel>()) levelRows[l.Class + "|" + l.Subclass + "|" + l.Level] = l;
            return levelRows.TryGetValue(classId + "|" + subclassId + "|" + level, out var row) ? row : null;
        }

        /// <summary>
        /// Features that come again in a better version share a family: Bardic Inspiration (d6) … (d12), Action Surge (1 use)
        /// and (2 uses), Wild Shape (CR 1/4 …).
        /// </summary>
        static string FamilyOf(Definition def)
        {
            if (!(def is ClassFeature f)) return def?.Id;
            return f.Class + " " + VersionTail.Replace(f.Id, "");
        }
        static readonly System.Text.RegularExpressions.Regex VersionTail = new System.Text.RegularExpressions.Regex(
            @"-(d\d+|\d+(-(use|uses|rest|die|dice|type|types|terrain-type|terrain-types|enemies))?|cr-.*)$", System.Text.RegularExpressions.RegexOptions.Compiled);

        Dictionary<string, string> firstVersions;
        /// <summary>The first version of a feature: uses are counted under its id, whatever the version is now.</summary>
        public string FirstVersion(string featureId)
        {
            if (firstVersions == null)
            {
                firstVersions = new Dictionary<string, string>();
                foreach (var family in Data.All<ClassFeature>().GroupBy(FamilyOf))
                {
                    string first = family.OrderBy(f => f.Level).First().Id;
                    foreach (var f in family) firstVersions[f.Id] = first;
                }
            }
            return featureId != null && firstVersions.TryGetValue(featureId, out var id) ? id : featureId;
        }

        readonly Dictionary<string, List<Proficiency>> proficienciesByKind = new Dictionary<string, List<Proficiency>>();
        List<Proficiency> ProficienciesOf(string kind)
        {
            if (!proficienciesByKind.TryGetValue(kind, out var list))
                proficienciesByKind[kind] = list = Data.Proficiencies.Where(p => KindOf(p) == kind).OrderBy(DisplayName, StringComparer.Ordinal).ToList();
            return list;
        }

        readonly Dictionary<string, List<Spell>> spellLists = new Dictionary<string, List<Spell>>();
        List<Spell> SpellList(string classId)
        {
            if (!spellLists.TryGetValue(classId, out var list)) spellLists[classId] = list = Data.SpellsFor(classId).ToList();
            return list;
        }

        // ---------- Kinds and names ----------
        /// <summary>skill, tool, armor, weapon or save.</summary>
        static string KindOf(Proficiency p)
        {
            switch (p.Type)
            {
                case "Skills": return "skill";
                case "Saving Throws": return "save";
                case "Armor": return "armor";
                case "Weapons": return "weapon";
                default: return "tool";
            }
        }

        /// <summary>ChoiceSlot.Kind from the first thing that can be gained.</summary>
        string KindOf(List<Entry> entries)
        {
            foreach (var e in entries)
            {
                if (e.Bonus != null) return "ability";
                if (e.Leaves.Count > 0) return KindOf(e.Leaves[0].Id);
                foreach (var c in e.Nested) return KindOf(c);
            }
            return entries.Count == 0 ? "spell" : "text";
        }

        string KindOf(Choice c) => c?.From == null ? "text" : c.From.OptionSetType == "equipment_category" ? "equipment" : KindOf(Entries(c));

        string KindOf(string id)
        {
            switch (Data.Find(id))
            {
                case Proficiency p: return KindOf(p) == "skill" ? "skill" : "tool";
                case Gear _: return "equipment";
                case Language _: return "language";
                case Spell _: return "spell";
                case RacialTrait _: return "trait";
                case ClassFeature _: return "feature";
                case Ability _: return "ability";
                default: return "text";
            }
        }

        string TitleOf(Choice c, List<Entry> entries)
        {
            string kind = KindOf(entries);
            if (kind == "equipment")
            {
                string group = Data.Find(c.From.EquipmentCategory)?.Name.ToLowerInvariant() ?? "equipment";
                if (c.Choose == 1 && group.EndsWith("s", StringComparison.Ordinal)) group = group.Substring(0, group.Length - 1);
                return Capital(c.Description ?? group);
            }
            if (kind == "ability") return c.Choose > 1 ? "Ability score increases" : "Ability score increase";
            if (kind == "tool" && entries.Any(e => e.Nested.Count > 0) && c.Description != null)
                return Capital(c.Description.StartsWith("Choose ", StringComparison.Ordinal) ? c.Description.Substring(7) : c.Description);
            return Capital(Plural(NounOf(c) ?? "option", c.Choose));
        }

        /// <summary>"skill", "musical instrument", "cantrip" … or null when only the title says it well.</summary>
        string NounOf(Choice c)
        {
            var entries = Entries(c);
            string kind = KindOf(entries);
            switch (kind)
            {
                case "skill": case "language": return kind;
                case "ability": return "ability score increase";
                case "spell": return entries.All(e => (Data.Find(e.RefId) as Spell)?.Level == 0) ? "cantrip" : "spell";
                case "tool":
                    var types = entries.SelectMany(e => e.Leaves).Select(l => (Data.Find(l.Id) as Proficiency)?.Type).Distinct().ToList();
                    if (types.Count == 1)
                        switch (types[0])
                        {
                            case "Musical Instruments": return "musical instrument";
                            case "Artisan's Tools": return "type of artisan's tools";
                            case "Gaming Sets": return "gaming set";
                            case "Weapons": return "weapon proficiency";
                            case "Armor": return "armor proficiency";
                        }
                    return "tool";
                default: return null;
            }
        }

        static string Plural(string noun, int count)
        {
            if (noun == null) return "options";
            if (count == 1) return noun;
            if (noun.StartsWith("type of ", StringComparison.Ordinal)) return "types of " + noun.Substring(8);
            int more = noun.IndexOf(" for ", StringComparison.Ordinal);
            if (more > 0) return Plural(noun.Substring(0, more), count) + noun.Substring(more);
            return noun.EndsWith("y", StringComparison.Ordinal) ? noun.Substring(0, noun.Length - 1) + "ies" : noun + "s";
        }

        static string SubclassLabel(Subclass s)
        {
            if (s == null) return "subclass";
            string flavor = s.SubclassFlavor ?? "";
            return (s.Name + " " + flavor.Substring(flavor.LastIndexOf(' ') + 1).ToLowerInvariant()).Trim(); // "Life domain"
        }

        static List<T> Safe<T>(List<T> list) => list ?? Empty<T>.List;
        static class Empty<T> { public static readonly List<T> List = new List<T>(); }
    }
}
