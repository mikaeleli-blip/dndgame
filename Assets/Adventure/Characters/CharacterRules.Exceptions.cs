using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    public sealed partial class CharacterRules
    {
        /// <summary>
        /// The only place that names compendium ids: rules the compendium has as prose (or gets wrong), written out as
        /// data. Homebrew with such rules needs a line here; everything else comes from the JSON.
        /// </summary>
        static class Exceptions
        {
            /// <summary>Languages a feature or trait gives. Druidic and Thieves' Cant are not entries in languages.json, so they are plain names.</summary>
            public static readonly Dictionary<string, string[]> Languages = new Dictionary<string, string[]>
            {
                ["feature.druidic"] = new[] { "Druidic" },
                ["feature.thieves-cant"] = new[] { "Thieves' Cant" },
                ["feature.dragon-ancestor"] = new[] { "language.draconic" },
            };

            /// <summary>Proficiencies a feature gives.</summary>
            public static readonly Dictionary<string, string[]> Proficiencies = new Dictionary<string, string[]>
            {
                ["feature.bonus-proficiency"] = new[] { "proficiency.heavy-armor" }, // Life domain
                ["feature.slippery-mind"] = new[] { "proficiency.saving-throw-wis" },
                ["feature.diamond-soul"] = new[]
                {
                    "proficiency.saving-throw-str", "proficiency.saving-throw-dex", "proficiency.saving-throw-con",
                    "proficiency.saving-throw-int", "proficiency.saving-throw-wis", "proficiency.saving-throw-cha",
                },
            };

            /// <summary>Features that let the player choose this many skills.</summary>
            public static readonly Dictionary<string, int> SkillChoices = new Dictionary<string, int> { ["feature.bonus-proficiencies"] = 3 }; // Lore

            /// <summary>Points added to abilities, up to a higher cap.</summary>
            public static readonly Dictionary<string, (string[] abilities, int points, int cap)> ScoreGifts = new Dictionary<string, (string[], int, int)>
            {
                ["feature.primal-champion"] = (new[] { "ability.str", "ability.con" }, 4, 24),
            };

            public static bool IsScoreIncrease(string featureId) => featureId.IndexOf("ability-score-improvement", StringComparison.Ordinal) >= 0;

            /// <summary>Rows of the class table that only say "a feature of your subclass".</summary>
            public static bool IsPlaceholder(string featureId) => SubclassRows.Contains(featureId) || Improvement.IsMatch(featureId);
            static readonly System.Text.RegularExpressions.Regex Improvement = new System.Text.RegularExpressions.Regex(@"-improvement-\d+$", System.Text.RegularExpressions.RegexOptions.Compiled);
            static readonly HashSet<string> SubclassRows = new HashSet<string>
            {
                "feature.primal-path", "feature.bard-college", "feature.divine-domain", "feature.druid-circle", "feature.martial-archetype",
                "feature.monastic-tradition", "feature.sacred-oath", "feature.ranger-archetype", "feature.roguish-archetype",
                "feature.sorcerous-origin", "feature.otherworldly-patron", "feature.arcane-tradition",
            };

            public const string BonusCantrip = "feature.bonus-cantrip", MagicalSecrets = "feature.magical-secrets-", MoreSecrets = "feature.additional-magical-secrets",
                PactOfTheTome = "feature.pact-of-the-tome", AncientSecrets = "feature.eldritch-invocation-book-of-ancient-secrets",
                SpellMastery = "feature.spell-mastery", SignatureSpell = "feature.signature-spell";
            public const string JackOfAllTrades = "feature.jack-of-all-trades", RemarkableAthlete = "feature.remarkable-athlete",
                FastMovement = "feature.fast-movement", AuraOfProtection = "feature.aura-of-protection",
                ImprovedCritical = "feature.improved-critical", SuperiorCritical = "feature.superior-critical";

            /// <summary>Extra hit points per level.</summary>
            public static readonly Dictionary<string, int> HitPointsPerLevel = new Dictionary<string, int>
            {
                ["trait.dwarven-toughness"] = 1,
                ["feature.draconic-resilience"] = 1,
            };

            /// <summary>Armor Class without armor: Base + the abilities.</summary>
            public static readonly Dictionary<string, UnarmoredFormula> Unarmored = new Dictionary<string, UnarmoredFormula>
            {
                ["feature.barbarian-unarmored-defense"] = new UnarmoredFormula("Unarmored Defense 10", 10, true, "ability.dex", "ability.con"),
                ["feature.monk-unarmored-defense"] = new UnarmoredFormula("Unarmored Defense 10", 10, false, "ability.dex", "ability.wis"),
                ["feature.draconic-resilience"] = new UnarmoredFormula("Draconic Resilience 13", 13, true, "ability.dex"),
            };

            /// <summary>Fighting styles exist once per class (feature.fighter-fighting-style-defense, feature.paladin-…), hence the endings.</summary>
            public const string Archery = "fighting-style-archery", Defense = "fighting-style-defense",
                Dueling = "fighting-style-dueling", GreatWeapon = "fighting-style-great-weapon-fighting";

            public const string MartialArts = "feature.martial-arts", PactMagic = "feature.pact-magic";
            public const string BreathWeapon = "trait.breath-weapon", DamageResistance = "trait.damage-resistance";

            /// <summary>Classes that prepare from a spellbook → level 1 spells in the book at class level 1.</summary>
            public static readonly Dictionary<string, int> SpellbookSpells = new Dictionary<string, int> { ["class.wizard"] = 6 };
            /// <summary>Spells a wizard adds to the book at each later level.</summary>
            public const int SpellbookPerLevel = 2;

            /// <summary>For classes with an armor restriction ("Druids will not wear metal armor"): armor that is not metal.</summary>
            public static readonly HashSet<string> NonMetalArmor = new HashSet<string>
            {
                "gear.padded-armor", "gear.leather-armor", "gear.studded-leather-armor", "gear.hide-armor", "gear.shield",
            };

            /// <summary>Favored Enemy: the feature also asks for a language and, for humanoids, two races.</summary>
            public const string HumanoidEnemies = "humanoids";
            /// <summary>Enemy type → names in Language.TypicalSpeakers, where they differ from the type's own name.</summary>
            public static readonly Dictionary<string, string[]> EnemySpeakers = new Dictionary<string, string[]>
            {
                ["aberrations"] = new[] { "Aboleths", "Cloakers" },
                ["fey"] = new[] { "Fey creatures" },
                ["fiends"] = new[] { "Demons", "Devils" },
                ["bugbears"] = new[] { "Goblinoids" }, ["goblins"] = new[] { "Goblinoids" }, ["hobgoblins"] = new[] { "Goblinoids" },
            };
            /// <summary>Humanoid races besides the playable ones (the compendium has no monsters to list them from).</summary>
            public static readonly string[] HumanoidRaces =
            {
                "bugbears", "gnolls", "goblins", "grimlocks", "hobgoblins", "kobolds", "lizardfolk", "merfolk", "orcs", "sahuagin",
            };

            /// <summary>Class and slot whose text says "simple melee weapon" while the data lists all simple weapons.</summary>
            public static readonly HashSet<string> MeleeOnly = new HashSet<string> { "class.paladin equipment/class-2/any-simple-weapon/0" };

            /// <summary>Kits the data lists among artisan's tools although they are not.</summary>
            static readonly HashSet<string> NotArtisansTools = new HashSet<string> { "proficiency.disguise-kit", "proficiency.forgery-kit" };
            public static bool IsExcluded(Choice c, string id) =>
                NotArtisansTools.Contains(id) && c.Description != null && c.Description.IndexOf("artisan", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        sealed class UnarmoredFormula
        {
            public readonly string Label;
            public readonly int Base;
            public readonly bool ShieldAllowed;
            public readonly string[] AbilityIds;
            public UnarmoredFormula(string label, int @base, bool shieldAllowed, params string[] abilityIds)
            {
                Label = label; Base = @base; ShieldAllowed = shieldAllowed; AbilityIds = abilityIds;
            }
        }
    }
}
