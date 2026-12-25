using System;
using System.Collections.Generic;
using System.Linq;

namespace Adventure.Characters.UI
{
    /// <summary>What the class and race decide on the sheet, apart from the colours in Legend.uss (.legend--wizard …).</summary>
    public sealed class LegendLook
    {
        const string DefaultClass = "wizard", DefaultRace = "elf";

        /// <summary>
        /// The main ability of classes that do not cast at level 1; two mean the higher one. Every other class, homebrew
        /// too, shows its spellcasting ability, or else its first saving throw.
        /// </summary>
        static readonly Dictionary<string, string[]> Primary = new Dictionary<string, string[]>
        {
            ["barbarian"] = new[] { "ability.str" },
            ["fighter"] = new[] { "ability.str", "ability.dex" },
            ["monk"] = new[] { "ability.dex" },
            ["paladin"] = new[] { "ability.str" },
            ["ranger"] = new[] { "ability.dex" },
            ["rogue"] = new[] { "ability.dex" },
        };

        readonly string @class, race;

        public LegendLook(string classId, string raceId)
        {
            @class = Name(classId) ?? DefaultClass;
            race = Name(raceId) ?? DefaultRace;
        }

        /// <summary>For the builder: neutral teal while there is no class yet.</summary>
        public static LegendLook Building(CharacterDraft d) => new LegendLook(d.ClassId ?? "class.none", d.RaceId);

        /// <summary>"race.half-elf" → "half_elf".</summary>
        static string Name(string id) => string.IsNullOrEmpty(id) ? null : id.Substring(id.IndexOf('.') + 1).Replace('-', '_');

        public string UssClass => "legend--" + @class;

        /// <summary>"scene" → "scene_bard", and what to show when that file is missing.</summary>
        public (string name, string fallback) ClassArt(string kind) => (kind + "_" + @class, kind + "_" + DefaultClass);
        public (string name, string fallback) RaceArt(string kind) => (kind + "_" + race, kind + "_" + DefaultRace);

        /// <summary>The ability that gets the large medallion.</summary>
        public string MainAbility(CharacterSheet sheet)
        {
            AbilityLine main = null;
            if (sheet.Spellcasting != null) main = sheet.Abilities.Find(a => a.FullName == sheet.Spellcasting.AbilityName);
            else if (Primary.TryGetValue(@class, out var ids))
                foreach (var a in ids.Select(id => sheet.Abilities.Find(x => x.Id == id)))
                    if (a != null && (main == null || a.Modifier > main.Modifier)) main = a;
            return (main ?? sheet.Abilities.Find(a => a.SaveProficient) ?? sheet.Abilities.FirstOrDefault())?.Id;
        }
    }
}
