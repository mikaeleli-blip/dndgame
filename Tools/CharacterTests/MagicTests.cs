using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// Conditions, exhaustion, magic items and prepared spells.
static partial class Program
{
    static CharacterDraft Mage(int level = 1)
    {
        var d = Quick("human", null, "wizard", null, new[] { 8, 14, 13, 15, 12, 10 }, "fire-bolt", "magic-missile", "burning-hands"); // Int 16, Dex 15, Con 14
        for (int l = 2; l <= level; l++)
        {
            rules.SetLevel(d, l);
            if (d.SubclassId == null && rules.Subclasses(d.ClassId, l).Count > 0) rules.SetSubclass(d, rules.Subclasses(d.ClassId, l)[0].Id);
            for (int guard = 0; guard < 100; guard++)
            {
                var slot = AllSlots(d).FirstOrDefault(s => s.Required && !s.Done && s.Options.Any(o => o.Blocked == null && !s.Selected.Contains(o.Key)));
                if (slot == null) break;
                rules.Pick(d, slot.Key, slot.Options.First(o => o.Blocked == null && !slot.Selected.Contains(o.Key)).Key);
            }
        }
        return d;
    }

    /// <summary>Every entry the character screens can show has a picture, and every picture is used.</summary>
    static void Icons()
    {
        string folder = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(folder, "Assets"))) folder = Path.GetDirectoryName(folder);
        folder = Path.Combine(folder, "Assets/Adventure/Characters/Resources/CharacterBuilder/Art/Icons");
        var map = File.ReadAllLines(Path.Combine(folder, "map.txt")).Select(l => l.Split(' ')).ToDictionary(l => l[0], l => l[1]);
        foreach (string size in new[] { "Big", "Small" })
        {
            var files = Directory.GetFiles(Path.Combine(folder, size), "*.png").Select(Path.GetFileNameWithoutExtension).ToHashSet();
            foreach (var kv in map) Check(files.Contains(kv.Value), kv.Key + ": " + size + " picture " + kv.Value);
            foreach (var f in files) Check(map.ContainsValue(f), size + " " + f + " is used");
        }
        foreach (var def in data.Spells.Cast<Definition>().Concat(data.Gear).Concat(data.MagicItems).Concat(data.Features).Concat(data.All<RacialTrait>()).Concat(data.Skills).Concat(data.Languages)
            .Concat(data.All<Condition>()).Concat(data.All<Ability>()).Concat(data.All<DamageType>()).Concat(data.All<Feat>()).Concat(data.All<Background>()).Concat(data.All<GearCategory>()))
            Check(map.ContainsKey(def.Id), def.Id + " has an icon");
        foreach (var def in rules.Stock()) foreach (var id in rules.Forms(def.Id)) Check(map.ContainsKey(rules.IconOf(id)), id + " has an icon");
    }

    static void Conditions()
    {
        var d = Knight(); // Str 16, Dex 14
        var s = Session(d);
        AbilityLine str = s.Sheet.Abilities[0], dex = s.Sheet.Abilities[1], con = s.Sheet.Abilities[2];
        var sword = s.Sheet.Attacks.Find(a => a.GearId == "gear.longsword");
        foreach (var c in data.All<Condition>()) Check(s.ConditionCard(c.Id).Title == c.Name, c.Id + " has a card");

        s.AddCondition("condition.poisoned");
        Fall(15, 4); Equal(s.Check(str).D20.Kept, 4, "poisoned: checks");
        Fall(15, 4, 5); var hit = s.Attack(sword); Equal(hit.D20.Kept, 4, "poisoned: attacks");
        Check(Says(hit, "Disadvantage: poisoned"), "and says why");
        Fall(15); Equal(s.Save(con).D20.Kept, 15, "not saves");
        Fall(15, 4); Equal(s.Initiative().D20.Kept, 4, "initiative is a check");
        s.RemoveCondition("condition.poisoned");
        Fall(15); Equal(s.Check(str).D20.Kept, 15, "over");

        s.AddCondition("condition.invisible");
        Fall(4, 15, 5); Equal(s.Attack(sword).D20.Kept, 15, "invisible: advantage");
        s.AddCondition("condition.blinded");
        Fall(4, 15, 5); Equal(s.Attack(sword).D20.Kept, 4, "both cancel out");
        s.RemoveCondition("condition.blinded"); s.RemoveCondition("condition.invisible");

        s.AddCondition("condition.restrained");
        Equal(s.Speed, 0, "restrained: speed");
        Fall(15, 4); Equal(s.Save(dex).D20.Kept, 4, "Dexterity save");
        Fall(15); Equal(s.Save(str).D20.Kept, 15, "Strength save not");
        s.AddCondition("condition.prone");
        Check(Press(s.ConditionCard("condition.prone"), "Stand up").Bad && s.Suffers("prone"), "no standing up at speed 0");
        s.RemoveCondition("condition.restrained");
        Check(Says(Press(s.ConditionCard("condition.prone"), "Stand up"), "15 ft") && !s.Suffers("prone"), "half of 30 ft");

        s.AddCondition("condition.stunned");
        Check(s.Save(dex).Headline == "Fails by itself" && s.Save(str).D20 == null, "stunned: Strength and Dexterity saves fail");
        Fall(15); Equal(s.Save(con).D20.Kept, 15, "Constitution does not");
        Check(s.Attack(sword).Bad && s.Use(FeatureOf(s, "Second Wind")).Bad, "stunned: no actions");
        Press(s.RemoveCondition("condition.stunned"), "Undo");
        Check(s.Suffers("stunned"), "undo");
        s.RemoveCondition("condition.stunned");
        Check(s.AddCondition("condition.nonsense") == null && s.RemoveCondition("condition.stunned") == null, "unknown, or not there");

        s.Damage(s.HitPoints);
        Check(s.Suffers("unconscious") && s.Suffers("prone") && s.Speed == 0 && s.Attack(sword).Bad, "at 0 hit points");
        s.Heal(3);
        Check(!s.Suffers("unconscious") && s.Suffers("prone") && s.Speed == 30, "awake, still on the ground");
        s.LongRest();
        Check(!s.Suffers("prone"), "up after the night");

        s = Session(Mage());
        s.Play.Concentration = "spell.detect-magic";
        Check(Says(s.AddCondition("condition.paralyzed"), "Concentration on Detect Magic ends") && s.Play.Concentration == null, "paralyzed: concentration");
        Check(s.Cast(SpellOf(s, "magic-missile")).Bad && s.SlotsLeft(1) == 2, "no casting, no slot used");
        Fall();
    }

    static void Exhaustions()
    {
        var s = Session(Knight()); // 12 hit points
        s.Damage(3);
        s.Exhaust(1);
        Fall(15, 4); Equal(s.Check(s.Sheet.Abilities[0]).D20.Kept, 4, "level 1: checks");
        Fall(15); Equal(s.Save(s.Sheet.Abilities[2]).D20.Kept, 15, "not saves yet");
        s.Exhaust(1); Equal(s.Speed, 15, "level 2: half speed");
        s.AddCondition("condition.exhaustion");
        Fall(15, 4); Equal(s.Save(s.Sheet.Abilities[2]).D20.Kept, 4, "level 3: saves");
        s.Exhaust(1); Equal((s.MaxHitPoints, s.HitPoints), (6, 6), "level 4: 9 of 12 become 6 of 6");
        s.Exhaust(-1); Equal((s.MaxHitPoints, s.HitPoints), (12, 6), "whole maximum, not healed");
        s.Exhaust(2); Equal(s.Speed, 0, "level 5");
        var dead = s.Exhaust(1);
        Check(s.Play.Dead && s.Down, "level 6");
        Press(dead, "Undo");
        s.LongRest(); Equal((s.Play.Exhaustion, s.HitPoints), (4, 6), "one level less, full up to the halved maximum");

        // Frenzy costs a level.
        var d = Quick("half-orc", null, "barbarian", null, new[] { 15, 13, 14, 8, 12, 10 });
        rules.SetLevel(d, 3); rules.SetSubclass(d, "subclass.berserker");
        s = Session(d);
        Press(s.Use(FeatureOf(s, "Rage")), "Frenzy");
        s.Use(FeatureOf(s, "Rage"));
        Equal((s.Play.Raging, s.Play.Exhaustion), (false, 1), "after a frenzy");
        s.Use(FeatureOf(s, "Rage")); s.Use(FeatureOf(s, "Rage"));
        Equal(s.Play.Exhaustion, 1, "a plain rage costs nothing");
        rules.SetLevel(d, 6);
        s = Session(d);
        s.AddCondition("condition.frightened");
        s.Use(FeatureOf(s, "Rage"));
        Check(!s.Suffers("frightened") && s.AddCondition("condition.charmed").Headline == "Immune", "Mindless Rage");
        Fall();
    }

    static void MagicWorn()
    {
        var s = Session(Knight()); // AC 18
        s.Take("item.ring-of-protection", 1);
        Equal(s.Sheet.ArmorClass, 18, "nothing yet");
        int save = s.Sheet.Abilities[0].Save;
        var card = s.Attune("item.ring-of-protection", true);
        Equal((s.Sheet.ArmorClass, s.Sheet.Abilities[0].Save), (19, save + 1), "ring of protection");
        Check(Says(card, "Armor Class 18 to 19"), "and says so");
        Press(card, "Undo"); Equal(s.Sheet.ArmorClass, 18, "undo");
        s.Attune("item.ring-of-protection", true);
        s.Take("item.cloak-of-protection", 1); s.Attune("item.cloak-of-protection", true);
        Equal(s.Sheet.ArmorClass, 20, "and the cloak");
        s.Take("item.amulet-of-health", 1);
        int hp = s.MaxHitPoints; s.Attune("item.amulet-of-health", true);
        Equal((s.Sheet.Abilities[2].Score, s.MaxHitPoints), (19, hp + 2), "Constitution 15 to 19");
        s.Take("item.gauntlets-of-ogre-power", 1);
        Check(s.Attune("item.gauntlets-of-ogre-power", true).Bad, "a fourth");
        s.Damage(s.MaxHitPoints - 1);
        s.Attune("item.amulet-of-health", false);
        Equal((s.MaxHitPoints, s.HitPoints), (hp, 1), "taking it off does not knock you out");
        int hits = s.Sheet.Attacks[0].AttackBonus;
        s.Attune("item.gauntlets-of-ogre-power", true);
        Equal((s.Sheet.Abilities[0].Score, s.Sheet.CapacityLb), (19, 285), "ogre power, and carrying");
        s.Drop("item.gauntlets-of-ogre-power", 1);
        Equal((s.Sheet.Abilities[0].Score, s.Play.Inventory.Attuned.Count), (16, 2), "dropped");
        s.LongRest(); Equal(s.Sheet.ArmorClass, 20, "a rest changes nothing");

        // Armor and shields.
        s = Session(Knight());
        s.Take("item.armor-2|gear.plate-armor", 1);
        Equal((rules.Item("item.armor-2|gear.plate-armor").Name, s.Sheet.ArmorClass), ("Plate Armor +2", 22), "18 + 2 + shield, worn by itself");
        s.Take("item.shield-1", 1);
        Equal((s.Sheet.ArmorClass, rules.Item("item.shield-1").Name), (23, "Shield +1"), "the better shield");
        s.Wear("item.shield-1", false); Equal(s.Sheet.ArmorClass, 20, "off");
        s.Take("item.dragon-scale-mail-red", 1); s.Wear("item.dragon-scale-mail-red", true);
        Check(s.Sheet.Resistances.Count == 0, "not attuned");
        Equal(s.Sheet.ArmorClass, 16, "plain scale mail 14 + 2");
        s.Attune("item.dragon-scale-mail-red", true);
        Check(s.Sheet.ArmorClass == 17 && s.Sheet.Resistances.Contains("fire"), "attuned");
        Check(s.Sheet.Skills.Find(x => x.Name == "Stealth").Disadvantage != null, "still loud");
        s.Take("item.mithral-armor|gear.chain-mail", 1); s.Wear("item.mithral-armor|gear.chain-mail", true);
        Check(s.Sheet.Skills.Find(x => x.Name == "Stealth").Disadvantage == null, "mithral is quiet");

        // Others.
        s = Session(Mage());
        int ac = s.Sheet.ArmorClass, dc = s.Sheet.Spellcasting.SaveDc;
        s.Take("item.bracers-of-defense", 1); s.Attune("item.bracers-of-defense", true);
        Equal(s.Sheet.ArmorClass, ac + 2, "bracers of defense");
        s.Take("item.robe-of-the-archmagi", 1); s.Attune("item.robe-of-the-archmagi", true);
        Equal((s.Sheet.ArmorClass, s.Sheet.Spellcasting.SaveDc), (ac + 7, dc + 2), "robe: 15 + Dex, and spells");
        Fall(1, 1, 1);
        Check(Says(s.Cast(SpellOf(s, "burning-hands")), "DC " + (dc + 2)), "the robe counts for the spell");
        Fall();
    }

    static void MagicWeapons()
    {
        var s = Session(Knight());
        var plain = s.Sheet.Attacks.Find(a => a.GearId == "gear.longsword");
        const string plus = "item.weapon-2|gear.longsword";
        s.Take(plus, 1);
        var a2 = s.Sheet.Attacks.Find(a => a.GearId == plus);
        Equal((a2.Name, a2.AttackBonus, a2.DamageModifier), ("Longsword +2", plain.AttackBonus + 2, plain.DamageModifier + 2), "+2");
        s.Take("item.weapon-2", 1);
        Equal(s.Has("item.weapon-2"), 0, "a weapon of no kind does not exist");

        s.Wear("gear.shield", false);
        const string flame = "item.flame-tongue|gear.greatsword";
        s.Take(flame, 1);
        var line = s.Sheet.Attacks.Find(a => a.GearId == flame);
        Check(line.Extra == null && line.Note.Contains("Not attuned"), "asleep");
        s.Attune(flame, true);
        line = s.Sheet.Attacks.Find(a => a.GearId == flame);
        Fall(12, 3, 4);
        var card = s.Attack(line);
        Fall(5, 6);
        card = Press(card, "Ablaze");
        Equal((card.Dice.Count, card.Dice[1].Total), (2, 11), "2d6 fire");
        s.Take("item.vicious-weapon|gear.dagger", 1);
        line = s.Sheet.Attacks.Find(a => a.GearId == "item.vicious-weapon|gear.dagger");
        Fall(20, 3, 2, 5, 5);
        card = s.Attack(line);
        Equal(card.Dice.Last().Total, 10, "2d6 more on a 20, not doubled");
        Fall(19, 3); Equal(s.Attack(line).Dice.Count, 1, "not on a 19");

        // Magic ammunition stands beside the plain one.
        s.Take("item.ammunition-1|gear.crossbow-bolt", 2);
        var bows = s.Sheet.Attacks.Where(a => a.GearId == "gear.crossbow-light").ToList();
        Equal((bows.Count, bows[1].AttackBonus - bows[0].AttackBonus), (2, 1), "two lines");
        Fall(10, 4); s.Attack(bows[1]);
        Equal((s.Has("item.ammunition-1|gear.crossbow-bolt"), s.Has("gear.crossbow-bolt")), (1, 20), "the magic one flies");

        s.Take("item.berserker-axe|gear.greataxe", 1); s.Attune("item.berserker-axe|gear.greataxe", true);
        Check(s.Attune("item.berserker-axe|gear.greataxe", false).Bad, "cursed");
        s.LiftCurse("item.berserker-axe|gear.greataxe");
        Check(!s.Play.Inventory.Attuned.Contains("item.berserker-axe|gear.greataxe"), "remove curse");
        Check(s.Attune("item.holy-avenger|gear.longsword", true) == null, "not carried");
        s.Take("item.holy-avenger|gear.longsword", 1);
        Check(s.Attune("item.holy-avenger|gear.longsword", true).Bad, "paladins only");
        foreach (var id in CharacterRules.ItemsByName) Check(data.Find(id) is MagicItem, id + " exists");
        Fall();
    }

    static void MagicCharges()
    {
        var s = Session(Mage());
        const string wand = "item.wand-of-fireballs";
        s.Take(wand, 1);
        Check(!Has(s.ItemCard(wand), "Fireball (1)"), "not attuned");
        s.Attune(wand, true);
        var ask = Press(s.ItemCard(wand), "Fireball (1)");
        Check(Has(ask, "1 charge, level 3") && Has(ask, "7 charges, level 9"), "how many charges");
        Fall(1, 2, 3, 4, 5, 6, 1, 2, 3, 4);
        var card = Press(ask, "3 charges, level 5");
        Equal((card.Dice[0].Total, s.SlotsLeft(1)), (31, 2), "10d6, no slot");
        Check(Says(card, "DC 15"), "the wand's DC");
        Check(Says(s.ItemCard(wand), "4 of 7 charges"), "4 left");
        Fall(6);
        Check(Says(s.LongRest(), "7 of 7"), "1d6 + 1 back, not above 7");
        ask = Press(s.ItemCard(wand), "Fireball (1)");
        Fall(1); // the last charge
        for (int i = 0; i < 14; i++) Next.Enqueue(1);
        Press(ask, "7 charges, level 9");
        Equal(s.Has(wand), 0, "a 1: dust");
        Fall();

        s.Take("item.wand-of-magic-missiles", 1); // no attunement
        ask = Press(s.ItemCard("item.wand-of-magic-missiles"), "Magic Missile (1)");
        Fall(1, 2, 3); Press(ask, "1 charge, level 1");
        s.Take("item.circlet-of-blasting", 1);
        Fall(10, 3, 3);
        card = Press(s.ItemCard("item.circlet-of-blasting"), "Scorching Ray");
        Equal(card.D20.Modifier, 5, "its own attack bonus");
        Check(Press(s.ItemCard("item.circlet-of-blasting"), "Scorching Ray").Bad, "once a day");
        Fall(1); s.LongRest(); // the wand's 1d6 + 1
        Fall(10, 3, 3); Press(s.ItemCard("item.circlet-of-blasting"), "Scorching Ray");

        Fall(4); s.Take("item.necklace-of-fireballs", 1);
        Check(Says(s.ItemCard("item.necklace-of-fireballs"), "7 of 7"), "1d6 + 3 beads");
        s.AddCondition("condition.stunned");
        Check(s.CastFrom("item.wand-of-magic-missiles", data.Get<MagicItem>("item.wand-of-magic-missiles").Spells[0]).Bad, "stunned");
        Fall();
    }

    static void MagicUsed()
    {
        var s = Session(Mage());
        const string scroll = "item.spell-scroll-3rd|spell.fireball";
        s.Take(scroll, 2);
        Equal(rules.Item(scroll).Name, "Scroll of Fireball", "name");
        Check(rules.Item("item.spell-scroll-3rd|spell.wish") == null && rules.Item("item.spell-scroll-3rd") == null, "the level must fit");
        Fall(9); // 9 + 3 against 13
        var card = Press(s.ItemCard(scroll), "Read");
        Check(card.Bad && !Has(card, "Cast Fireball") && s.Has(scroll) == 1, "lost");
        Fall(10);
        card = Press(s.ItemCard(scroll), "Read");
        Fall(1, 1, 1, 1, 1, 1, 1, 1);
        card = Press(card, "Cast Fireball");
        Check(card.Dice[0].Total == 8 && Says(card, "DC 15") && s.Has(scroll) == 0, "cast");
        s.Take("item.spell-scroll-1st|spell.cure-wounds", 1);
        Check(s.Read("item.spell-scroll-1st|spell.cure-wounds").Bad && s.Has("item.spell-scroll-1st|spell.cure-wounds") == 1, "not a wizard's spell");

        s.Take("item.potion-of-giant-strength-hill", 1);
        Press(s.ItemCard("item.potion-of-giant-strength-hill"), "Drink");
        Equal((s.Sheet.Abilities[0].Score, s.Play.Potions.Count), (21, 1), "a giant's strength");
        s.ShortRest();
        Check(s.Sheet.Abilities[0].Score < 21 && s.Play.Potions.Count == 0, "over after an hour");
        s.Take("item.potion-of-resistance-fire", 1);
        card = Press(s.ItemCard("item.potion-of-resistance-fire"), "Drink");
        Check(s.Sheet.Resistances.Contains("fire") && Says(s.HitPointCard(), "Resistant, half damage: fire"), "resistance");
        Press(card, "Undo"); Check(s.Sheet.Resistances.Count == 0 && s.Has("item.potion-of-resistance-fire") == 1, "undo");
        Press(s.ItemCard("item.potion-of-resistance-fire"), "Drink");
        Press(s.PotionCard("item.potion-of-resistance-fire"), "It wore off"); Check(s.Sheet.Resistances.Count == 0, "wore off");

        s.Take("item.tome-of-clear-thought", 1);
        int score = s.Sheet.Abilities[3].Score.Value;
        Press(s.ItemCard("item.tome-of-clear-thought"), "Study");
        s.LongRest();
        Equal((s.Sheet.Abilities[3].Score, s.Has("item.tome-of-clear-thought")), (score + 2, 0), "wiser for good");
        s.Take("item.goggles-of-night", 1); Press(s.ItemCard("item.goggles-of-night"), "Wear");
        Check(s.Sheet.Senses.Contains("darkvision 60 ft"), "goggles");
        s.Take("item.periapt-of-proof-against-poison", 1); Press(s.ItemCard("item.periapt-of-proof-against-poison"), "Wear");
        Equal(s.AddCondition("condition.poisoned").Headline, "Immune", "proof against poison");

        Check(rules.Forms("item.weapon").Count > 100 && rules.Forms("gear.torch").Single() == "gear.torch" && rules.Forms("item.nothing").Count == 0, "forms");
        Fall();
    }

    static void Preparing()
    {
        var d = Mage(3);
        var s = Session(d);
        Check(s.CanPrepare && !d.Play.MayPrepare, "only after a long rest");
        var card = s.LongRest();
        Check(d.Play.MayPrepare && !Has(card, "Prepare spells"), "now");
        bool asked = false; s.PrepareSpells = () => asked = true;
        Press(s.LongRest(), "Prepare spells"); Check(asked, "the sheet opens the page");
        s = Session(Knight()); s.LongRest();
        Check(!s.CanPrepare && !s.Play.MayPrepare, "a fighter has none");
        var sorcerer = Quick("human", null, "sorcerer", null, new[] { 8, 14, 13, 12, 10, 15 });
        Check(!Session(sorcerer).CanPrepare, "sorcerers know their spells");
        Fall();
    }
}
