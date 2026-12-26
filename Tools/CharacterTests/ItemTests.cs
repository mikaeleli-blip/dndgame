using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// Gear and money while playing: wear, use, buy, sell, drop, weight.
static partial class Program
{
    static CharacterDraft Knight() => Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "chain-mail", "dueling", "longsword", "shield", "crossbow-light", "dungeoneers");

    static void ItemWearing()
    {
        var d = Knight(); // Str 16, Dex 14
        var s = Session(d);
        Equal(s.Sheet.ArmorClass, 18, "chain mail and shield");
        var before = s.Sheet;
        var card = s.Wear("gear.chain-mail", false);
        Equal((s.Sheet.ArmorClass, card.Headline), (14, "Armor Class 14"), "10 + 2 + shield");
        Check(s.Sheet != before && before.ArmorClass == 18, "a new sheet");
        Check(s.Sheet.Items.Single(i => i.Worn).Id == "gear.shield", "the shield stays");
        Check(s.Sheet.Skills.Find(x => x.Name == "Stealth").Disadvantage == null, "quiet without the mail");
        s.Wear("gear.shield", false);
        Equal(s.Sheet.ArmorClass, 12, "nothing on");
        Press(card = s.Wear("gear.chain-mail", true), "Undo");
        Equal(s.Sheet.ArmorClass, 12, "undone, and the sheet with it");
        s.Wear("gear.chain-mail", true);
        s.Take("gear.plate-armor", 1);
        Equal(s.Sheet.ArmorClass, 16, "new armor is not put on by itself once the player has chosen");
        s.Wear("gear.plate-armor", true);
        Equal((s.Sheet.ArmorClass, s.Sheet.Items.Count(i => i.Worn)), (18, 1), "one suit at a time");
        s.Drop("gear.plate-armor", 1);
        Equal(s.Sheet.ArmorClass, 12, "worn armor dropped");
        s.LongRest();
        Equal(s.Sheet.ArmorClass, 12, "a rest changes no gear");

        // Weapons.
        int attacks = s.Sheet.Attacks.Count;
        s.Ready("gear.longsword", false);
        Check(s.Sheet.Attacks.Count == attacks - 1 && s.Sheet.Attacks.All(a => a.GearId != "gear.longsword"), "put away");
        Check(Has(s.ItemCard("gear.longsword"), "Ready"), "can be readied");
        s.Ready("gear.longsword", true);
        Equal(s.Sheet.Attacks.Count, attacks, "ready again");

        // Not proficient: by choice only, and with the drawbacks.
        d = Quick("human", null, "wizard", null, new[] { 8, 14, 13, 15, 12, 10 }, "fire-bolt", "magic-missile");
        s = Session(d);
        int ac = s.Sheet.ArmorClass;
        s.Take("gear.chain-mail", 1);
        Equal(s.Sheet.ArmorClass, ac, "not worn by itself");
        s.Wear("gear.chain-mail", true);
        Equal((s.Sheet.ArmorClass, s.Sheet.Untrained), (16, "Chain Mail"), "worn all the same");
        Equal(s.Cast(SpellOf(s, "magic-missile")).Headline, "No spells in this armor", "no spells");
        Fall(15, 4);
        Equal(s.Save(s.Sheet.Abilities[1]).D20.Kept, 4, "disadvantage on Dexterity saves");
        Fall(15);
        Equal(s.Save(s.Sheet.Abilities[3]).D20.Kept, 15, "not on Intelligence");
        s.Wear("gear.chain-mail", false);
        Equal((s.Sheet.ArmorClass, s.Sheet.Untrained), (ac, null), "off again");

        d = Quick("human", null, "druid", null, new[] { 8, 13, 14, 10, 15, 12 }, "leather");
        s = Session(d);
        s.Take("gear.half-plate-armor", 1);
        Check(s.Wear("gear.half-plate-armor", true).Bad && !Has(s.ItemCard("gear.half-plate-armor"), "Wear"), "druids wear no metal");

        d = Quick("human", null, "monk", null, new[] { 10, 15, 13, 8, 14, 12 });
        s = Session(d);
        Equal((s.Sheet.ArmorClass, s.Sheet.Attacks.Last().Dice), (15, "1d4"), "10 + 3 + 2");
        s.Take("gear.shield", 1);
        s.Wear("gear.shield", true);
        Equal((s.Sheet.ArmorClass, s.Sheet.Attacks.Last().Dice), (15, "1"), "10 + 3 + shield, and no martial arts");
    }

    static void ItemUsing()
    {
        var d = Knight();
        var s = Session(d);
        Check(Press(s.Attack(s.Sheet.Attacks.Find(a => a.AmmunitionId != null)), "Take off the shield") != null, "two hands for a crossbow");
        var bow = s.Sheet.Attacks.Find(a => a.AmmunitionId != null);
        int bolts = s.Has("gear.crossbow-bolt");
        Equal(bolts, 20, "bolts");
        Fall(12, 5);
        var card = s.Attack(bow);
        Equal(s.Has("gear.crossbow-bolt"), 19, "one shot");
        Check(Says(card, "19 crossbow bolts left"), "said");
        Fall(3);
        card = Press(card, "Disadvantage");
        Equal(s.Has("gear.crossbow-bolt"), 19, "still one shot");
        Press(card, "Undo");
        Equal(s.Has("gear.crossbow-bolt"), 20, "back in the quiver");
        s.Drop("gear.crossbow-bolt", 19);
        Fall(12, 5);
        Check(Says(s.Attack(bow), "the last of your"), "last bolt");
        Check(s.Attack(bow).Bad && s.Has("gear.crossbow-bolt") == 0, "none left");
        Fall();
        Check(s.Sheet.Attacks.Find(a => a.GearId == bow.GearId).Note.Contains("No ammunition"), "noted on the sheet");

        const string potion = "item.potion-of-healing-common";
        s.Take(potion, 2);
        s.Damage(9);
        Fall(3, 2);
        card = s.Drink(potion);
        Equal((card.Dice[0].Total, s.HitPoints, s.Has(potion)), (7, s.MaxHitPoints - 2, 1), "2d4 + 2");
        Press(card, "Undo");
        Equal((s.HitPoints, s.Has(potion)), (s.MaxHitPoints - 9, 2), "undone, both");
        s.Damage(3);
        Fall(1, 1);
        Equal(s.Drink(potion).Headline, "Conscious again", "from 0");
        Equal(s.HitPoints, 4, "4 hit points");

        s.Take("gear.healers-kit", 1);
        for (int i = 0; i < 9; i++) s.UseUp("gear.healers-kit");
        Check(Says(s.ItemCard("gear.healers-kit"), "1 of 10 uses left"), "one use");
        s.UseUp("gear.healers-kit");
        Equal(s.Has("gear.healers-kit"), 0, "used up");
        s.Take("gear.healers-kit", 1);
        Check(Says(s.ItemCard("gear.healers-kit"), "10 of 10"), "a new one is full");

        Check(s.Suffers("prone"), "fell down at 0");
        Press(s.ConditionCard("condition.prone"), "Stand up");
        s.Take("gear.acid-vial", 1);
        Fall(14, 3, 6);
        card = s.UseUp("gear.acid-vial");
        Equal((card.D20.Total, card.Dice[0].Total, s.Has("gear.acid-vial")), (16, 9, 0), "Dex 2, no proficiency");
        Check(s.UseUp("gear.acid-vial") == null, "none left to throw");

        double weight = s.Sheet.CarriedLb;
        s.Unpack("gear.dungeoneers-pack");
        Equal((s.Has("gear.dungeoneers-pack"), s.Has("gear.torch"), s.Has("gear.rations-1-day")), (0, 10, 10), "unpacked");
        Check(Math.Abs(s.Sheet.CarriedLb - weight) < 0.001, "weighs the same");
        s.UseUp("gear.torch");
        Equal(s.Has("gear.torch"), 9, "one lit");
        foreach (var id in CharacterSession.KnownConsumables) Check(data.Find(id) is Gear, id + " exists");
        Fall();
    }

    static void ItemMoney()
    {
        var d = Knight();
        var s = Session(d);
        Equal(s.Sheet.Copper, 1500L, "15 gp");
        Check(s.Buy("gear.plate-armor", 1).Bad && s.Has("gear.plate-armor") == 0, "too expensive");
        s.Buy("gear.arrow", 2);
        Equal((s.Has("gear.arrow"), s.Sheet.Copper), (40, 1300L), "two bundles");
        s.Sell("gear.arrow", 15);
        Equal((s.Has("gear.arrow"), s.Sheet.Copper), (25, 1375L), "5 cp each");
        s.Sell("gear.arrow", 999);
        Equal((s.Has("gear.arrow"), s.Sheet.Copper), (0, 1500L), "never more than there are");
        s.Take("gear.sling-bullet", 1);
        Check(s.Sell("gear.sling-bullet", 4).Bad && s.Has("gear.sling-bullet") == 20, "worth nothing");
        Check(s.Coins(-1501).Bad, "not enough");
        s.Coins(-1500);
        Equal(s.Sheet.Copper, 0L, "all spent");
        s.Coins(253);
        Equal(CharacterSession.Money(s.Sheet.Copper), "2 gp, 5 sp, 3 cp", "in words");
        Equal(CharacterSession.Money(0), "0 gp", "nothing");
        Check(s.ItemCard("gear.arrow") == null, "no card for what is not there");

        // Weight.
        Equal(s.Sheet.CapacityLb, 240, "Str 16");
        Check(s.Sheet.Warnings.All(w => !w.StartsWith("Carrying")), "light enough");
        double weight = s.Sheet.CarriedLb;
        s.Take("gear.wagon", 1);
        Equal(s.Sheet.CarriedLb, weight, "a wagon is not on the back");
        s.Take("gear.chest", 10);
        Check(s.Sheet.Warnings.Any(w => w.StartsWith("Carrying")), "ten chests are too much");

        // The starting gear can still be edited.
        d.EquipmentMode = EquipmentMode.Gold;
        d.Purchases.Clear();
        s = Session(d);
        Equal((s.Has("gear.chest"), s.Has("gear.longsword")), (10, 0), "found things stay");
        Equal(rules.Compute(d, true).Items.Count, 0, "the builder shows the start only");
        s.Coins(-s.Sheet.Copper);
        s.Coins(100);
        Equal(s.Sheet.Copper, 100L, "counted from what is there");
        d.EquipmentMode = EquipmentMode.Package;
        d.Play.Inventory = null;
        s = Session(d);
        s.Drop("gear.longsword", 1);
        d.EquipmentMode = EquipmentMode.Gold;
        s = Session(d);
        s.Take("gear.longsword", 1);
        Equal(s.Has("gear.longsword"), 1, "one taken is one there");

        // On disk.
        string folder = Path.Combine(Path.GetTempPath(), "items-" + Guid.NewGuid().ToString("N"));
        var store = new CharacterStore(folder);
        store.Save(d);
        Equal(rules.Compute(store.List().Single(x => x.Id == d.Id)).Items.Count, 1, "saved");
        d.Play.HitPointsLost = 3;
        store.Save(d);
        var twin = store.Duplicate(d);
        Equal((twin.Play.HitPointsLost, rules.Compute(twin).Items.Count), (0, 1), "a copy is rested and has the gear");
        Directory.Delete(folder, true);

        d.Play.Inventory = new CharacterInventory { Changes = null, PutAway = null, Used = null, Dressed = true, ArmorId = "nonsense" };
        s = Session(d);
        s.Take("gear.torch", 1);
        Equal(s.Has("gear.torch"), 1, "a damaged file still works");
    }

    /// <summary>Class, background and starting gear of a finished character are fixed; the rest can be edited.</summary>
    static void FinishedStays()
    {
        var d = Knight();
        d.Started = true;
        var gear = rules.Compute(d).Items.Select(i => i.Id + i.Quantity).ToList();
        long copper = rules.Compute(d).Copper;
        void Same(string what)
        {
            var now = rules.Compute(d);
            Check(now.Items.Select(i => i.Id + i.Quantity).SequenceEqual(gear) && now.Copper == copper && d.ClassId == "class.fighter", what + " changes no gear");
        }
        Check(!rules.Steps(d).Contains(BuilderStep.Equipment), "no Equipment page");
        rules.SetClass(d, "class.wizard"); Same("class");
        rules.SetClass(d, null); Same("no class");
        rules.SetBackground(d, null); Same("background");
        rules.SetEquipmentMode(d, EquipmentMode.Gold); Same("gold");
        Check(!rules.Buy(d, "gear.torch", 1), "no shop");
        foreach (var slot in rules.Slots(d, BuilderStep.Equipment))
            foreach (var option in slot.Options) { rules.Pick(d, slot.Key, option.Key); rules.Remove(d, slot.Key, option.Key); Same(slot.Key); }
        rules.SetRace(d, "race.half-orc");
        Equal(d.RaceId, "race.half-orc", "race can change");
        rules.SetLevel(d, 3);
        rules.SetSubclass(d, "subclass.champion");
        Equal((d.Level, d.SubclassId), (3, "subclass.champion"), "levels go on");
        Same("race and level");
        Equal(rules.Validate(d).Count(i => i.Step == BuilderStep.Equipment), 0, "nothing missing");

        // A choice that is gone (homebrew removed) can be made again.
        var first = rules.Slots(d, BuilderStep.Equipment)[0];
        d.Choices.Remove(first.Key);
        Check(rules.Steps(d).Contains(BuilderStep.Equipment), "the page is back");
        Check(rules.Pick(d, first.Key, first.Options.First(o => o.Blocked == null).Key), "and the choice can be made");
        d.ClassId = "class.gone";
        rules.SetClass(d, "class.fighter");
        Equal(d.ClassId, "class.fighter", "a lost class can be replaced");

        // Files from before.
        string folder = Path.Combine(Path.GetTempPath(), "started-" + Guid.NewGuid().ToString("N"));
        var store = new CharacterStore(folder);
        d = Knight();
        store.Save(d);
        Check(!d.Started && store.List().Single().Started, "an older finished character counts as finished");
        Check(store.Duplicate(store.List().Single()).Started, "a copy too");
        d.Complete = false;
        store.Save(d);
        Check(!store.List().Single().Started, "a draft does not");
        Directory.Delete(folder, true);
    }

    /// <summary>Everything there is, with every button on its card.</summary>
    static void ItemEverything()
    {
        foreach (var (seed, d) in new[] { (77, Knight()), (78, Mage(5)), (79, Knight()), (80, Mage()) }) Everything(new Random(seed), d);
    }

    static void Everything(Random random, CharacterDraft d)
    {
        var s = new CharacterSession(rules, d, sides => random.Next(1, sides + 1));
        s.Coins(100000000);
        Check(rules.Stock().Count > 220 && rules.Stock().Select(x => x.Id).Distinct().Count() == rules.Stock().Count, "stock");
        foreach (var def in rules.Stock())
        {
            Check(Array.IndexOf(CharacterRules.StockOrder, rules.KindOfItem(def.Id)) >= 0, def.Id + " has a kind");
            var forms = rules.Forms(def.Id);
            Check(forms.Count > 0 && forms.All(f => rules.Item(f) != null), def.Id + " can be carried");
            string id = forms[random.Next(forms.Count)];
            int had = s.Has(id);
            if (rules.PriceOf(id) != null) s.Buy(id, 1);
            s.Take(id, 1);
            Check(s.Has(id) > had && rules.Item(id).Name.Length > 0 && rules.Describe(id).Count > 0, id + " carried");
            Check(!s.ItemCard(id).Actions.Any(a => a.Label == "Sell" || a.Label == "Buy" || a.Label.StartsWith("Take for")), id + ": no trade from the sheet");
            for (int round = 0; round < 2; round++)
                foreach (string label in s.ItemCard(id).Actions.Select(a => a.Label).ToList())
                {
                    if (s.ItemCard(id) == null) s.Take(id, 2);
                    if (!Has(s.ItemCard(id), label)) continue;
                    var card = Press(s.ItemCard(id), label, 1);
                    Check(card != null && !string.IsNullOrEmpty(card.Title) && card.Notes.All(n => !string.IsNullOrWhiteSpace(n)), id + ": " + label);
                    Check(s.Sheet.Copper >= 0 && s.Sheet.Items.All(i => i.Quantity > 0) && s.Sheet.ArmorClass >= 10 && s.HitPoints >= 0 && s.HitPoints <= s.MaxHitPoints
                        && s.Play.Inventory.Attuned.Count <= 3, id + ": " + label + " leaves a sound sheet");
                    if (s.ItemCard(id) == null) s.Take(id, 2);
                }
            foreach (var attuned in s.Play.Inventory.Attuned.ToList()) s.LiftCurse(attuned);
            foreach (var worn in s.Play.Inventory.Wearing.ToList()) s.Don(worn, false);
            if (s.Down || random.Next(10) == 0) { s.Heal(999); s.LongRest(); }
        }
    }
}
