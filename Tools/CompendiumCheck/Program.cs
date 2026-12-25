using System;
using System.IO;
using System.Linq;
using Adventure.Data;

// Usage: dotnet run --project Tools/CompendiumCheck [-- path/to/Compendium]
// Exit code 0 only with no errors and no warnings.
static class Program
{
    static int Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : FindCompendium();
        var c = Compendium.Load(root);
        foreach (var e in c.Errors.Take(200)) Console.WriteLine("ERROR: " + e);
        foreach (var w in c.Warnings.Take(200)) Console.WriteLine("warning: " + w);
        if (c.Errors.Count + c.Warnings.Count > 400) Console.WriteLine("(lists cut at 200 each)");
        Console.WriteLine(c.Summary());

        // Typed spot checks: the C# fields carry the right values.
        int failed = 0;
        void Expect(string what, object actual, object expected)
        {
            if (Equals(actual, expected)) return;
            Console.WriteLine("FAIL: " + what + " = " + actual + ", expected " + expected);
            failed++;
        }
        if (c.Ok)
        {
            var fireball = c.Get<Spell>("spell.fireball");
            Expect("fireball level", fireball.Level, 3);
            Expect("fireball school", fireball.SchoolId, "school.evocation");
            Expect("fireball save", fireball.SaveAbilityIds.FirstOrDefault(), "ability.dex");
            Expect("longsword damage", c.Get<Gear>("gear.longsword").Damage?.Dice, "1d8");
            Expect("longsword versatile", c.Get<Gear>("gear.longsword").TwoHandedDamage?.Dice, "1d10");
            Expect("shield AC bonus", c.Get<Gear>("gear.shield").ArmorClass?.Bonus, 2);
            Expect("plate AC", c.Get<Gear>("gear.plate-armor").ArmorClass?.Base, 18);
            Expect("explorer's pack items", c.Get<Gear>("gear.explorers-pack").Contents?.Count > 0, true);
            Expect("wizard 5 third-level slots", c.Level("class.wizard", 5)?.Spellcasting?.Slots(3), 2);
            Expect("wizard 20 ninth-level slots", c.Level("class.wizard", 20)?.Spellcasting?.Slots(9), 1);
            Expect("rogue 11 sneak attack", c.Level("class.rogue", 11)?.ClassSpecific?.SneakAttack?.ToString(), "6d6");
            Expect("barbarian 20 unlimited rages", c.Level("class.barbarian", 20)?.ClassSpecific?.UnlimitedRages, true);
            Expect("druid 4 wild shape CR", c.Level("class.druid", 4)?.ClassSpecific?.WildShapeMaxCr, 0.5);
            Expect("wizard hit die", c.Get<CharacterClass>("class.wizard").HitDie, 6);
            Expect("dwarf speed", c.Get<Race>("race.dwarf").Speed, 25);
            Expect("wand of fireballs attunement", c.Get<MagicItem>("item.wand-of-fireballs").RequiresAttunement, true);
            var breath = c.Get<RacialTrait>("trait.draconic-ancestry-red").TraitSpecific?.BreathWeapon;
            Expect("red dragonborn breath at level 11", breath?.Damage.FirstOrDefault()?.DiceAt(11), "4d6");
            Expect("wizard spell list has fireball", c.SpellsFor("class.wizard").Contains(fireball), true);

            // Structured fields
            Expect("fireball range", fireball.RangeFt, 150);
            Expect("fireball area", fireball.AreaOfEffect?.Type + " " + fireball.AreaOfEffect?.Size, "sphere 20");
            Expect("fireball damage with a 9th-level slot", At(fireball.Damage.FirstOrDefault()?.AtSlotLevel, 9), "14d6");
            Expect("fireball save", fireball.SaveSuccess, "half");
            Expect("lightning bolt width", c.Get<Spell>("spell.lightning-bolt").AreaOfEffect?.WidthFt, 5);
            Expect("flame strike height", c.Get<Spell>("spell.flame-strike").AreaOfEffect?.HeightFt, 40);
            Expect("eldritch blast beams at 11", At(c.Get<Spell>("spell.eldritch-blast").Damage.FirstOrDefault()?.Instances, 11), 3);
            Expect("cure wounds healing", At(c.Get<Spell>("spell.cure-wounds").Healing?.AtSlotLevel, 1), "1d8 + MOD");
            var revivify = c.Get<Spell>("spell.revivify");
            Expect("revivify consumes 300 gp", revivify.MaterialConsumed && revivify.MaterialCost?.Quantity == 300, true);
            var wand = c.Get<MagicItem>("item.wand-of-fireballs");
            Expect("wand of fireballs charges", wand.Charges?.Max, 7);
            Expect("wand of fireballs casts fireball", wand.Spells?.FirstOrDefault()?.SpellId, "spell.fireball");
            Expect("staff of power AC bonus", c.Get<MagicItem>("item.staff-of-power").Bonuses?.ArmorClass, 2);
            Expect("rage activation", c.Get<ClassFeature>("feature.rage").Activation?.Unit, "bonus-action");
            Expect("rage uses", c.Get<ClassFeature>("feature.rage").Uses?.CountFrom, "rageCount");
            Expect("ki pool", c.Get<ClassFeature>("feature.ki").Resource?.CountFrom, "kiPoints");
            Expect("flurry of blows cost", c.Get<ClassFeature>("feature.flurry-of-blows").Spends?.Amount, 1);
            Expect("red dragonborn resistance", c.Get<RacialTrait>("trait.draconic-ancestry-red").DamageResistances?.FirstOrDefault(), "damage.fire");

            // Monsters
            var goblin = c.Get<Monster>("monster.goblin");
            Expect("goblin AC", goblin.ArmorClassValue, 15);
            Expect("goblin scimitar", goblin.Actions.FirstOrDefault()?.Damage?.FirstOrDefault()?.Dice, "1d6+2");
            Expect("goblin scimitar average", goblin.Actions.FirstOrDefault()?.Damage?.FirstOrDefault()?.Average, 5);
            Expect("goblin CR", goblin.ChallengeRating, 0.25);
            var bite = c.Get<Monster>("monster.giant-spider").Actions.FirstOrDefault(a => a.Name == "Bite");
            Expect("giant spider poison", bite?.Save?.Damage?.FirstOrDefault()?.Dice + " " + bite?.Save?.OnSuccess, "2d8 half");
            var wyrmBreath = c.Get<Monster>("monster.brass-dragon-wyrmling").Actions.FirstOrDefault(a => a.Name.StartsWith("Breath"));
            Expect("brass wyrmling breath recharge", wyrmBreath?.Usage?.RechargeOn, 5);
            Expect("brass wyrmling breath options", wyrmBreath?.Options?.Count, 2);
            Expect("acolyte first-level slots", At(c.Get<Monster>("monster.acolyte").Spellcasting?.FirstOrDefault()?.Slots, 1), 3);
            Expect("CR 1/4 monsters", c.MonstersOfCr(0.25).Count(), 32);
            var specter = c.Get<Monster>("monster.specter");
            Expect("specter flies and hovers", specter.Speed?.WalkFt == 0 && specter.Speed?.FlyFt == 50 && specter.Speed.Hover, true);
            var red = c.Get<Monster>("monster.adult-red-dragon");
            Expect("adult red dragon legendary actions", red.LegendaryActionsPerRound, 3);
            var fireBreath = red.Actions.FirstOrDefault(a => a.Name == "Fire Breath");
            Expect("adult red dragon fire breath", fireBreath?.Save?.Dc + " " + fireBreath?.Save?.Damage?.FirstOrDefault()?.Dice + " " + fireBreath?.Usage?.RechargeOn, "21 18d6 5");
            Expect("lich ninth-level slots", At(c.Get<Monster>("monster.lich").Spellcasting?.FirstOrDefault()?.Slots, 9), 1);
            var unarmed = c.Get<Monster>("monster.vampire-vampire").Actions.FirstOrDefault(a => a.Name == "Unarmed Strike");
            Expect("vampire unarmed strike forms", unarmed?.Forms != null ? string.Join(",", unarmed.Forms) : null, "vampire");
            Expect("archmage resists damage from spells", c.Get<Monster>("monster.archmage").DamageResistances.Any(d => d.FromSpells && d.TypeIds.Count == 0), true);
            var glabrezu = c.Get<Monster>("monster.glabrezu").Actions.FirstOrDefault(a => a.Name == "Multiattack")?.Multiattack;
            Expect("glabrezu casts a spell in its multiattack", glabrezu?.Options?.Any(o => o.Any(p => p.CastSpell && p.Action == "Innate Spellcasting")), true);
            var tarrasque = c.Get<Monster>("monster.tarrasque");
            Expect("tarrasque CR", tarrasque.ChallengeRating, 30.0);
            Expect("tarrasque XP", tarrasque.Xp, 155000);
        }

        bool clean = c.Ok && c.Warnings.Count == 0 && failed == 0;
        Console.WriteLine(clean ? "OK" : c.Errors.Count + " errors, " + c.Warnings.Count + " warnings, " + failed + " failed checks");
        return clean ? 0 : 1;
    }

    static T At<T>(System.Collections.Generic.Dictionary<int, T> table, int key) =>
        table != null && table.TryGetValue(key, out var v) ? v : default;

    static string FindCompendium()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "Compendium", "spells"))) return Path.Combine(dir.FullName, "Compendium");
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "Compendium", "spells"))) return Path.Combine(dir.FullName, "Compendium");
        throw new DirectoryNotFoundException("Run from inside the repository or pass the Compendium folder.");
    }
}
