using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Adventure.Data;

namespace Adventure.Characters
{
    // Names, one-line summaries and full descriptions.
    public sealed partial class CharacterRules
    {
        readonly Dictionary<string, string> summaries = new Dictionary<string, string>();

        /// <summary>One line about any entry: gear stats, spell school/range, trait or feature opening. May be null.</summary>
        public string Summary(string id)
        {
            if (id == null) return null;
            if (!summaries.TryGetValue(id, out var text)) summaries[id] = text = Item(id)?.Magic != null ? MagicSummary(Item(id)) : MakeSummary(Data.Find(id));
            return text;
        }

        string MakeSummary(Definition def)
        {
            switch (def)
            {
                case Gear g: return GearSummary(g);
                case Spell s:
                    return Join(" · ", Data.Find(s.SchoolId)?.Name, s.CastingTime, s.Range, s.Concentration ? "concentration" : null, s.Ritual ? "ritual" : null);
                case RacialTrait t when t.TraitSpecific?.DamageType != null:
                    var breath = t.TraitSpecific.BreathWeapon;
                    return Join(" · ", NameOf(t.TraitSpecific.DamageType) + " resistance", breath == null ? null : "breath: " + Area(breath.AreaOfEffect));
                case RacialTrait t: return FirstSentence(t.Description);
                case ClassFeature f: return FirstSentence(f.Description);
                case Race r:
                    return Join(" · ", BonusText(r.AbilityBonuses, r.AbilityBonusOptions), "Speed " + r.Speed + " ft", r.Size);
                case Subrace s:
                    return Join(" · ", BonusText(s.AbilityBonuses, null), string.Join(", ", Safe(s.RacialTraits).Select(NameOf)));
                case CharacterClass c:
                    return Join(" · ", "d" + c.HitDie + " hit die", "Saves: " + string.Join(", ", Safe(c.SavingThrows).Select(FullAbilityName)),
                        CastsAt(c, CreationLevel) ? "Spells: " + FullAbilityName(c.Spellcasting.SpellcastingAbility) : null);
                case Subclass s: return FirstSentence(s.Description);
                case Background b:
                    return Join(" · ", string.Join(", ", Safe(b.StartingProficiencies).Select(p => DisplayName(Data.Find(p)))), b.Feature?.Name);
                case Language l:
                    return Join(" · ", l.Type, Safe(l.TypicalSpeakers).Count > 0 ? "spoken by " + string.Join(", ", l.TypicalSpeakers) : null);
                case Skill s: return FullAbilityName(s.AbilityScore);
                case Proficiency p: return Summary(p.Reference);
                case GearCategory c: return Safe(c.GearIds).Count + " items";
                case Alignment a: return FirstSentence(new List<string> { a.Description });
                case MagicItem m: return Join(" · ", m.Rarity, m.RequiresAttunement ? "requires attunement" : null);
                case null: return null;
                default: return FirstSentence(TextOf(def));
            }
        }

        string GearSummary(Gear g)
        {
            if (g.IsWeapon)
                return Join(", ", g.Damage == null ? null : g.Damage.Dice + " " + NameOf(g.Damage.TypeId)?.ToLowerInvariant(),
                    string.Join(", ", Safe(g.PropertyIds).Select(p => PropertyText(g, p)).Where(p => p != null)),
                    g.WeaponRange == "Ranged" && g.ThrownRangeFt == null && g.RangeFt != null ? "range " + Range(g.RangeFt) : null);
            if (IsShield(g)) return "AC +" + (g.ArmorClass?.Bonus ?? 0);
            if (g.IsArmor)
                return Join(", ", g.ArmorCategory + " armor", "AC " + g.ArmorClass?.Base + (g.ArmorClass?.AddDexterity != true ? ""
                        : " + Dex" + (g.ArmorClass.MaxDexterityBonus is int max ? " (max " + max + ")" : "")),
                    (g.StrengthMinimum ?? 0) > 0 ? "Strength " + g.StrengthMinimum : null, g.StealthDisadvantage == true ? "Stealth disadvantage" : null);
            if (Safe(g.Contents).Count > 0) return string.Join(", ", g.Contents.Select(ContentText));
            string kind = g.ToolCategory ?? (g.GearCategory == "Standard Gear" ? null : g.GearCategory) ?? g.VehicleCategory;
            return Join(", ", kind, g.BundleSize > 1 ? g.BundleSize + " pieces" : null) ?? FirstSentence(g.Description);
        }

        /// <summary>"light", "thrown (20/60 ft)", "versatile (1d10)"; null for the monk marker.</summary>
        string PropertyText(Gear g, string propertyId)
        {
            switch (propertyId)
            {
                case "property.monk": return null;
                case "property.thrown": return "thrown" + (g.ThrownRangeFt == null ? "" : " (" + Range(g.ThrownRangeFt) + ")");
                case "property.versatile": return "versatile" + (g.TwoHandedDamage == null ? "" : " (" + g.TwoHandedDamage.Dice + ")");
                default: return NameOf(propertyId)?.ToLowerInvariant();
            }
        }

        static string Range(DistanceRange r) => r.Normal + "/" + r.Long + " ft";
        string ContentText(PackItem i) => (NameOf(i.GearId) ?? i.GearId) + (i.Quantity > 1 ? " ×" + i.Quantity : "");
        static string Area(AreaOfEffect a) => a == null ? null : a.WidthFt is int w ? w + " by " + a.Size + " ft " + a.Type : a.Size + " ft " + a.Type;

        /// <summary>Full text paragraphs of any entry (plain text, markdown marks removed). Never null.</summary>
        public IReadOnlyList<string> Describe(string id)
        {
            if (Item(id)?.Magic != null) return Plain(DescribeItem(Item(id)));
            var def = Data.Find(id);
            var text = new List<string>();
            void Add(string s) { if (!string.IsNullOrWhiteSpace(s)) text.Add(s); }
            void AddAll(IEnumerable<string> list) { foreach (var s in list) Add(s); }
            switch (def)
            {
                case null: break;
                case Race r:
                    Add("Speed " + r.Speed + " ft. Size " + r.Size + ".");
                    Add("Ability scores: " + BonusText(r.AbilityBonuses, r.AbilityBonusOptions) + ".");
                    Add("Languages: " + (r.LanguageDesc ?? string.Join(", ", Safe(r.Languages).Select(NameOf)) + "."));
                    AddAll(Safe(r.Traits).SelectMany(NamedText));
                    var subraces = SubracesOf(r.Id);
                    if (subraces.Count > 0) Add("Subraces: " + string.Join(", ", subraces.Select(s => s.Name)) + ".");
                    Add(r.Age);
                    Add(r.SizeDescription);
                    break;
                case Subrace s:
                    Add("Ability scores: " + BonusText(s.AbilityBonuses, null) + ".");
                    AddAll(Safe(s.RacialTraits).SelectMany(NamedText));
                    break;
                case CharacterClass c:
                    Add("Hit die: d" + c.HitDie + ". Saving throws: " + string.Join(", ", Safe(c.SavingThrows).Select(FullAbilityName)) + ".");
                    var given = Safe(c.Proficiencies).Select(p => Data.Find(p) as Proficiency).Where(p => p != null && KindOf(p) != "save").ToList();
                    if (given.Count > 0) Add("Proficiencies: " + string.Join(", ", given.Select(DisplayName)) + ".");
                    foreach (var choice in Safe(c.ProficiencyChoices)) if (choice.Description != null) Add(Capital(choice.Description) + ".");
                    if (c.ArmorRestriction != null) Add(c.ArmorRestriction);
                    if (CastsAt(c, CreationLevel)) Add("Spellcasting ability: " + FullAbilityName(c.Spellcasting.SpellcastingAbility) + ".");
                    var subclasses = SubclassesAtLevel1(c.Id);
                    if (subclasses.Count > 0) Add("Chosen at level 1: " + subclasses[0].SubclassFlavor + " (" + string.Join(", ", subclasses.Select(s => s.Name)) + ").");
                    AddAll(Safe(LevelRow(c.Id, null, CreationLevel)?.Features).SelectMany(NamedText));
                    break;
                case Subclass s:
                    AddAll(Safe(s.Description));
                    var spells = Safe(s.Spells).Where(x => Safe(x.Prerequisites).All(p => Data.Find(p) is ClassLevel l && l.Level <= CreationLevel)).Select(x => NameOf(x.Spell)).ToList();
                    if (spells.Count > 0) Add("Spells at level 1: " + string.Join(", ", spells) + ".");
                    AddAll(Safe(LevelRow(s.Class, s.Id, CreationLevel)?.Features).SelectMany(NamedText));
                    break;
                case Background b:
                    if (Safe(b.StartingProficiencies).Count > 0) Add("Proficiencies: " + string.Join(", ", b.StartingProficiencies.Select(p => DisplayName(Data.Find(p)))) + ".");
                    var languages = Safe(b.Languages).Select(NameOf).ToList();
                    if (b.LanguageOptions != null) languages.Add(b.LanguageOptions.Choose + (languages.Count > 0 ? " more" : "") + " of your choice");
                    if (languages.Count > 0) Add("Languages: " + string.Join(", ", languages) + ".");
                    var gear = Safe(b.StartingEquipment).Select(i => NameOf(i.Equipment) + (i.Quantity > 1 ? " ×" + i.Quantity : ""))
                        .Concat(Safe(b.StartingEquipmentOptions).Select(o => o.Description ?? NameOf(o.From?.EquipmentCategory) + " (choose " + o.Choose + ")"));
                    if (b.StartingGold != null) gear = gear.Concat(new[] { b.StartingGold.ToString() });
                    if (gear.Any()) Add("Equipment: " + string.Join(", ", gear) + ".");
                    if (b.Feature != null) AddAll(Named(b.Feature.Name, Safe(b.Feature.Description)));
                    break;
                case RacialTrait t:
                    AddAll(TraitText(t));
                    break;
                case ClassFeature f: AddAll(Safe(f.Description)); break;
                case Spell s:
                    Add((s.Level == 0 ? NameOf(s.SchoolId) + " cantrip" : "Level " + s.Level + " " + NameOf(s.SchoolId)?.ToLowerInvariant()) + (s.Ritual ? " (ritual)" : ""));
                    Add("Casting time: " + s.CastingTime + (s.ReactionTrigger != null ? ", " + s.ReactionTrigger : ""));
                    Add("Range: " + s.Range);
                    Add("Components: " + string.Join(", ", Safe(s.Components)) + (s.Material != null ? " (" + s.Material.TrimEnd('.') + ")" : ""));
                    Add("Duration: " + (s.Concentration ? "Concentration, " + s.Duration?.ToLowerInvariant() : s.Duration));
                    AddAll(Safe(s.Description));
                    if (Safe(s.HigherLevels).Count > 0) AddAll(Named("At higher levels", s.HigherLevels));
                    break;
                case Gear g:
                    Add(GearSummary(g));
                    Add(Join(", ", g.Cost == null ? null : "Price " + g.Cost, g.WeightLb > 0 ? "weight " + Number(g.WeightLb.Value) + " lb" : null,
                        g.Capacity == null ? null : "holds " + g.Capacity, g.Uses == null ? null : g.Uses + " uses"));
                    if (g.IsArmor && g.DonTime != null) Add("Put on: " + g.DonTime + ". Take off: " + g.DoffTime + ".");
                    AddAll(Safe(g.Description));
                    AddAll(Safe(g.Special));
                    foreach (var p in Safe(g.PropertyIds)) if (p != "property.monk") AddAll(NamedText(p));
                    break;
                case Skill s:
                    Add(FullAbilityName(s.AbilityScore) + " skill.");
                    AddAll(Safe(s.Description));
                    break;
                case Language l:
                    Add(Summary(l.Id) + (l.Script != null ? " · " + l.Script + " script" : ""));
                    Add(l.Description);
                    break;
                case Proficiency p when Data.Find(p.Reference) != null: return Describe(p.Reference);
                case GearCategory c: Add(string.Join(", ", Safe(c.GearIds).Select(NameOf))); break;
                default: AddAll(TextOf(def)); break;
            }
            return Plain(text);
        }

        IEnumerable<string> TraitText(RacialTrait t)
        {
            foreach (var s in Safe(t.Description)) yield return s;
            var special = t.TraitSpecific;
            if (special?.DamageType != null) yield return "Damage type: " + NameOf(special.DamageType)?.ToLowerInvariant() + ".";
            if (special?.BreathWeapon != null) yield return "Breath weapon: " + Area(special.BreathWeapon.AreaOfEffect) + ", "
                + FullAbilityName(special.BreathWeapon.Dc?.DcType) + " save.";
        }

        static List<string> TextOf(Definition def)
        {
            switch (def)
            {
                case Ability x: return Safe(x.Description);
                case Condition x: return Safe(x.Description);
                case DamageType x: return Safe(x.Description);
                case WeaponProperty x: return Safe(x.Description);
                case Feat x: return Safe(x.Description);
                case MagicItem x: return Safe(x.Description);
                case MagicSchool x: return new List<string> { x.Description };
                case Alignment x: return new List<string> { x.Description };
                default: return new List<string>();
            }
        }

        /// <summary>"Darkvision. You have superior vision …" and the paragraphs after it.</summary>
        IEnumerable<string> NamedText(string id)
        {
            switch (Data.Find(id))
            {
                case RacialTrait t: return Named(t.Name, Safe(t.Description));
                case ClassFeature f: return Named(f.Name, Safe(f.Description));
                case WeaponProperty p: return Named(p.Name, Safe(p.Description));
                default: return Array.Empty<string>();
            }
        }

        static IEnumerable<string> Named(string name, List<string> text) => text.Count == 0 ? new[] { name + "." } : text.Select((s, i) => i == 0 ? name + ". " + s : s);

        // ---------- Markdown ----------
        static readonly Regex Link = new Regex(@"\[([^\]]+)\]\([^)]*\)", RegexOptions.Compiled),
            Emphasis = new Regex(@"(\*{1,3})(?=\S)(.+?)(?<=\S)\1", RegexOptions.Compiled),
            Heading = new Regex(@"^\s*#{1,6}\s+", RegexOptions.Compiled),
            TableRule = new Regex(@"^\s*\|?[\s:|-]*-{3,}[\s:|-]*$", RegexOptions.Compiled),
            Bullet = new Regex(@"^\s*[-*]\s+", RegexOptions.Compiled);

        static List<string> Plain(IEnumerable<string> paragraphs)
        {
            var result = new List<string>();
            foreach (var paragraph in paragraphs)
            {
                if (paragraph == null) continue;
                var lines = new List<string>();
                foreach (var raw in paragraph.Replace("\r", "").Split('\n'))
                {
                    if (TableRule.IsMatch(raw)) continue;
                    string line = Bullet.Replace(Heading.Replace(raw, ""), "• ");
                    line = Emphasis.Replace(Link.Replace(line, "$1"), "$2").Replace("--", "—");
                    string t = line.Trim();
                    if (t.StartsWith("|", StringComparison.Ordinal))
                        t = string.Join(" · ", t.Trim('|').Split('|').Select(c => c.Trim()));
                    if (t.Length > 0) lines.Add(t);
                }
                if (lines.Count > 0) result.Add(string.Join("\n", lines));
            }
            return result;
        }

        static string FirstSentence(List<string> text)
        {
            string s = Plain(Safe(text)).FirstOrDefault();
            if (s == null) return null;
            int end = s.IndexOf(". ", StringComparison.Ordinal);
            return end > 0 ? s.Substring(0, end + 1) : s;
        }

        // ---------- Small helpers ----------
        string NameOf(string id) => Data.Find(id)?.Name;
        string FullAbilityName(string id) => (Data.Find(id) as Ability)?.FullName;
        /// <summary>"Dex".</summary>
        string ShortAbilityName(string id)
        {
            string n = FullAbilityName(id) ?? "?";
            return n.Length > 3 ? n.Substring(0, 3) : n;
        }

        /// <summary>Name for lists: "Arcana" for the proficiency record "Skill: Arcana".</summary>
        string DisplayName(Definition def)
        {
            if (def is Proficiency p && KindOf(p) == "skill" && Data.Find(p.Reference) is Skill s) return s.Name;
            return def?.Name ?? "";
        }

        string BonusText(List<AbilityBonus> bonuses, Choice options)
        {
            var list = Safe(bonuses);
            string text = list.Count == Data.Abilities.Count && list.Select(b => b.Bonus).Distinct().Count() == 1
                ? "All " + Signed(list[0].Bonus)
                : string.Join(", ", list.Select(b => FullAbilityName(b.AbilityScore) + " " + Signed(b.Bonus)));
            if (options == null) return text.Length > 0 ? text : "none";
            int each = Safe(options.From?.Options).FirstOrDefault()?.Bonus ?? 1;
            return (text.Length > 0 ? text + ", " : "") + Signed(each) + " to " + NumberWord(options.Choose) + (list.Count > 0 ? " others" : "") + " of your choice";
        }

        static string Join(string separator, params string[] parts)
        {
            var used = parts.Where(p => !string.IsNullOrEmpty(p)).ToList();
            return used.Count == 0 ? null : string.Join(separator, used);
        }

        static string Number(double d) => d.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>"+2", "−1".</summary>
        static string Signed(int n) => n < 0 ? "−" + -n : "+" + n;
        static string NumberWord(int n) => n >= 0 && n < NumberWords.Length ? NumberWords[n] : n.ToString();
        static readonly string[] NumberWords = { "no", "one", "two", "three", "four", "five", "six" };
        static string Capital(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        static string Tail(string id) => id.Substring(id.IndexOf('.') + 1);

        static string WithoutParenthesis(string s)
        {
            int i = s.IndexOf(" (", StringComparison.Ordinal);
            return i > 0 ? s.Substring(0, i) : s;
        }

        /// <summary>"any martial melee weapon" → "any-martial-melee-weapon", at most 48 letters.</summary>
        static string Slug(string s)
        {
            var b = new StringBuilder();
            foreach (char c in s ?? "")
            {
                char l = char.ToLowerInvariant(c);
                if ((l >= 'a' && l <= 'z') || (l >= '0' && l <= '9')) b.Append(l);
                else if (c != '\'' && c != '’' && b.Length > 0 && b[b.Length - 1] != '-') b.Append('-');
                if (b.Length >= 48) break;
            }
            string slug = b.ToString().Trim('-');
            return slug.Length > 0 ? slug : "option";
        }

        /// <summary>A gear name inside a sentence: "Rope, hempen (50 feet)" is "a hempen rope (50 feet)", three "Pouch" are "3 pouches".</summary>
        public static string InWords(string name, int count)
        {
            name = name.ToLowerInvariant();
            int open = name.IndexOf(" (", StringComparison.Ordinal);
            string size = open < 0 ? "" : name.Substring(open);
            if (open >= 0) name = name.Substring(0, open);
            int comma = name.IndexOf(", ", StringComparison.Ordinal);
            if (comma >= 0) name = name.Substring(comma + 2) + " " + name.Substring(0, comma);
            if (count == 1) return (name.EndsWith("s", StringComparison.Ordinal) ? "" : "aeiou".IndexOf(name[0]) >= 0 ? "an " : "a ") + name + size;
            // "Rations (1 day)" and "Parchment (one sheet)": the size says what one is.
            if (name == "rations") return count + " days of rations";
            if (name == "parchment") return count + " sheets of parchment";
            int of = name.IndexOf(" of ", StringComparison.Ordinal);
            string noun = of < 0 ? name : name.Substring(0, of);
            if (!noun.EndsWith("s", StringComparison.Ordinal)) noun += noun.EndsWith("ch", StringComparison.Ordinal) ? "es" : "s";
            return count + " " + noun + (of < 0 ? "" : name.Substring(of));
        }
    }
}
