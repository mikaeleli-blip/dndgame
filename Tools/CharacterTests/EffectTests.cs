using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Characters;
using Adventure.Data;

// Hands, and what magic items do beyond the numbers in the compendium.
static partial class Program
{
    static AttackLine LineOf(CharacterSession s, string gear) => s.Sheet.Attacks.Find(a => a.GearId == gear);

    static void Hands()
    {
        var s = Session(Knight()); // Str 16, Dex 14, dueling, longsword, shield, light crossbow
        Check(s.Attack(LineOf(s, "gear.crossbow-light")).Bad && s.Has("gear.crossbow-bolt") == 20, "a crossbow beside a shield");
        Fall(12, 5);
        var card = s.Attack(LineOf(s, "gear.longsword"));
        Check(Says(card, "You draw the longsword.") && s.HandOf("gear.longsword") == "in hand", "drawn by attacking");
        Press(card, "Undo");
        Check(s.HandOf("gear.longsword") == null, "undone");
        s.Take("gear.shortsword", 2);
        s.Take("gear.greatsword", 1);
        Check(s.Attack(LineOf(s, "gear.greatsword")).Bad, "a greatsword beside a shield");
        Check(s.Hold("gear.shortsword", true).Bad && !Has(s.ItemCard("gear.shortsword"), "Hold in other hand"), "no free hand");

        int ac = s.Sheet.ArmorClass;
        Press(s.Attack(LineOf(s, "gear.greatsword")), "Take off the shield");
        Equal(s.Sheet.ArmorClass, ac - 2, "without the shield");
        Fall(12, 3, 4);
        card = s.Attack(LineOf(s, "gear.greatsword"));
        Equal((card.Dice[0].Total, s.HandOf("gear.greatsword")), (10, "in hand"), "2d6 + 3, no dueling");
        Check(s.Hold("gear.shortsword", true).Bad, "it takes both");

        // Two-weapon fighting.
        Fall(12, 4);
        card = s.Attack(LineOf(s, "gear.shortsword"));
        Check(Says(card, "put the greatsword away") && card.Dice[0].Total == 9, "4 + 3, dueling 2");
        card = Press(card, "Draw shortsword too");
        Equal((s.HandOf("gear.shortsword"), card.Headline), ("one in each hand", "In your other hand"), "a pair");
        Fall(12, 4);
        card = s.Attack(LineOf(s, "gear.shortsword"));
        Equal(card.Dice[0].Total, 7, "no dueling with two weapons");
        Fall(10, 4);
        card = Press(card, "Other hand: shortsword");
        Equal((card.D20.Total, card.Dice[0].Total, card.Subtitle), (15, 4, "Other hand, as a bonus action"), "to hit as always, no modifier to damage");
        Check(card.Actions.All(x => !x.Label.StartsWith("Other hand")), "once");
        Fall(5);
        Equal(Press(card, "Advantage").Subtitle, "Other hand, as a bonus action", "still");
        s.Drop("gear.shortsword", 1);
        Equal(s.HandOf("gear.shortsword"), "in hand", "one left");
        Fall(12, 5);
        card = s.Attack(LineOf(s, "gear.longsword"));
        Check(card.Actions.All(x => !x.Label.StartsWith("Draw") && !x.Label.StartsWith("Other")), "a longsword is not light");
        s.Hold("gear.shortsword", true);
        Equal((s.HandOf("gear.longsword"), s.HandOf("gear.shortsword")), ("in hand", "in the other hand"), "both held");
        Fall(12, 5);
        card = s.Attack(LineOf(s, "gear.longsword"));
        Check(!Has(card, "In two hands") && card.Dice[0].Total == 8, "the other hand is full");
        Check(Says(s.Wear("gear.shield", true), "You put the shortsword away"), "the shield needs that hand");
        Equal((s.HandOf("gear.longsword"), s.HandOf("gear.shortsword")), ("in hand", null), "gone from it");
        s.Ready("gear.longsword", false);
        Equal(s.HandOf("gear.longsword"), null, "put away");

        // The fighting style adds the modifier; a negative one always counts.
        s = Session(Quick("human", null, "fighter", null, new[] { 15, 13, 14, 8, 12, 10 }, "leather", "two-weapon", "handaxe"));
        s.Wear("gear.shield", false);
        s.Take("gear.dagger", 2);
        if (s.Sheet.FeatureIds.Any(f => f.EndsWith("fighting-style-two-weapon-fighting")))
        {
            s.Hold("gear.dagger"); s.Hold("gear.dagger", true);
            Fall(12, 2);
            card = s.Attack(LineOf(s, "gear.dagger"));
            Fall(12, 2);
            Equal(Press(card, "Other hand: dagger").Dice[0].Total, 5, "2 + 3 with the style");
        }
        else Check(false, "the style exists");

        s = Session(Mage());
        s.Take("gear.dagger", 2); s.Hold("gear.dagger"); s.Hold("gear.dagger", true);
        Fall(1, 1, 1);
        Check(Says(s.Cast(SpellOf(s, "burning-hands")), "hands are full"), "a free hand for the spell");
        Fall();
    }

    static CharacterSession Wearing(CharacterDraft d, params string[] ids)
    {
        var s = Session(d);
        foreach (var id in ids)
        {
            for (int i = 0; i < 3; i++) Next.Enqueue(1); // for items with something to roll
            s.Take(id, 1);
            Next.Clear();
            if (rules.Item(id).Kind == "armor") s.Wear(id, true);
            if (rules.Item(id).NeedsAttunement) Check(s.Attune(id, true)?.Bad == false, id + " attuned");
            else if (rules.Item(id).Kind == "magic") s.Don(id, true);
        }
        return s;
    }

    static void MagicEffects()
    {
        var s = Wearing(Mage(), "item.cloak-of-elvenkind");
        Fall(3, 15); Equal(s.Skill(s.Sheet.Skills.Find(x => x.Name == "Stealth")).D20.Kept, 15, "cloak of elvenkind");
        Fall(3); Equal(s.Skill(s.Sheet.Skills.Find(x => x.Name == "Acrobatics")).D20.Kept, 3, "Stealth only");
        int passive = Session(Mage()).Sheet.PassivePerception;
        s = Wearing(Mage(), "item.rod-of-alertness");
        Equal(s.Sheet.PassivePerception, passive + 5, "rod of alertness, passive");
        Fall(3, 15); Equal(s.Initiative().D20.Kept, 15, "and initiative");
        s = Wearing(Mage(), "item.eyes-of-the-eagle");
        Fall(3); Check(Says(s.Skill(s.Sheet.Skills.Find(x => x.Name == "Perception")), "relies on sight"), "eyes of the eagle: a note");
        s = Wearing(Mage(), "item.mantle-of-spell-resistance", "item.cloak-of-displacement");
        Fall(3); Check(Says(s.Save(s.Sheet.Abilities[3]), "Mantle of Spell Resistance: advantage against spells"), "a note on saves");
        Check(s.Sheet.Defenses.Count == 1 && Says(s.HitPointCard(), "Cloak of Displacement"), "defenses");

        int hp = Session(Knight()).Sheet.HitPoints;
        s = Wearing(Knight(), "item.berserker-axe|gear.greataxe");
        Equal(s.Sheet.HitPoints, hp + 1, "berserker axe: 1 per level");
        Fall(15, 4, 5); Equal(s.Attack(LineOf(s, "gear.longsword")).D20.Kept, 4, "other weapons suffer");
        s = Wearing(Mage(), "item.bracers-of-archery");
        s.Take("gear.longbow", 1);
        Check(LineOf(s, "gear.longbow").Proficient && LineOf(s, "gear.longbow").DamageModifier == s.Sheet.Abilities[1].Modifier + 2, "bracers of archery");
        s = Wearing(Mage(), "item.elven-chain");
        Equal(s.Sheet.Untrained, null, "anyone can wear elven chain");
        s = Wearing(Knight(), "item.demon-armor");
        var fist = s.Sheet.Attacks.Find(a => a.GearId == null);
        Equal((fist.Dice, fist.DamageType, s.Sheet.Languages.Contains("Abyssal")), ("1d8", "slashing", true), "demon armor");
        Check(s.Wear("item.demon-armor", false).Bad, "it stays on");

        var dwarf = Quick("dwarf", "hill-dwarf", "cleric", "life", new[] { 14, 8, 13, 10, 15, 12 });
        s = Wearing(dwarf, "item.boots-of-striding-and-springing");
        Equal(s.Sheet.Speed, 30, "boots of striding: 30 at least");
        s = Wearing(Mage(), "item.belt-of-dwarvenkind");
        Check(s.Sheet.Languages.Contains("Dwarvish"), "belt of dwarvenkind");

        // Giant strength, gauntlets and hammer.
        const string hammer = "item.hammer-of-thunderbolts";
        s = Session(Knight());
        s.Take(hammer, 1);
        Check(s.Attune(hammer, true).Bad, "not without belt and gauntlets");
        s.Take("item.belt-of-giant-strength-hill", 1); s.Attune("item.belt-of-giant-strength-hill", true);
        s.Take("item.gauntlets-of-ogre-power", 1); s.Attune("item.gauntlets-of-ogre-power", true);
        s.Attune(hammer, true);
        Equal(s.Sheet.Abilities[0].Score, 25, "21 + 4");

        s = Session(Knight());
        Fall(3); s.Take("item.armor-of-resistance|gear.chain-mail", 1);
        s.Wear("item.armor-of-resistance|gear.chain-mail", true); s.Attune("item.armor-of-resistance|gear.chain-mail", true);
        Check(s.Sheet.Resistances.Contains("fire") && Says(s.ItemCard("item.armor-of-resistance|gear.chain-mail"), "fire"), "a 3: fire");

        // Weight.
        s = Session(Knight());
        s.Take("gear.rations-1-day", 100);
        double lb = s.Sheet.CarriedLb;
        s.Take("item.bag-of-holding", 1);
        Check(s.Sheet.CarriedLb < lb - 150, "the bag carries the food");
        Fall();
    }

    static void MagicToggles()
    {
        var s = Wearing(Mage(), "item.boots-of-speed");
        int speed = s.Speed;
        var card = Press(s.ItemCard("item.boots-of-speed"), "Click the heels");
        Equal(s.Speed, speed * 2, "twice as fast");
        Press(card, "Undo"); Equal(s.Speed, speed, "undone");
        Press(s.ItemCard("item.boots-of-speed"), "Click the heels");
        s.Attune("item.boots-of-speed", false);
        Check(s.Speed == speed && (s.Play.Potions?.Count ?? 0) == 0, "off with the attunement");

        s = Wearing(Mage(), "item.ring-of-invisibility");
        Press(s.ItemCard("item.ring-of-invisibility"), "Turn invisible");
        Check(s.Suffers("invisible"), "invisible");
        Fall(2, 15, 3);
        card = s.Attack(s.Sheet.Attacks.Find(a => a.Weapon));
        Check(card.D20.Kept == 15 && Says(card, "visible again") && !s.Suffers("invisible"), "advantage, and seen");
        Press(s.ItemCard("item.ring-of-invisibility"), "Turn invisible");
        Fall(1, 1, 1); Check(Says(s.Cast(SpellOf(s, "burning-hands")), "visible again") && !s.Suffers("invisible"), "a spell too");
        Next.Clear();

        s = Wearing(Knight(), "item.animated-shield");
        int ac = s.Sheet.ArmorClass;
        Check(LineOf(s, "gear.crossbow-light").Blocked != null, "held");
        Press(s.ItemCard("item.animated-shield"), "Animate");
        Check(s.Sheet.ArmorClass == ac && LineOf(s, "gear.crossbow-light").Blocked == null, "it hovers: hands free, still protected");
        s.ShortRest();
        Check(s.Sheet.ShieldArm != null, "over after a minute");

        s = Session(Mage());
        ac = s.Sheet.ArmorClass; speed = s.Speed;
        s.Take("item.potion-of-speed", 1); s.Quaff("item.potion-of-speed");
        Equal((s.Sheet.ArmorClass, s.Speed), (ac + 2, speed * 2), "haste");
        Fall(3, 15); Equal(s.Save(s.Sheet.Abilities[1]).D20.Kept, 15, "Dexterity saves");
        s.EndPotion("item.potion-of-speed");
        Equal((s.Sheet.ArmorClass, s.Speed), (ac, speed), "over");

        s = Session(Knight());
        s.Take("item.potion-of-heroism", 1); s.Quaff("item.potion-of-heroism");
        Fall(10, 4); Equal(s.Save(s.Sheet.Abilities[0]).D20.Total, 10 + s.Sheet.Abilities[0].Save + 4, "bless on a save");
        Fall(10); Equal(s.Check(s.Sheet.Abilities[0]).D20.Total, 13, "not on a check");
        s.ShortRest();
        s.Take("item.potion-of-growth", 1); s.Quaff("item.potion-of-growth");
        Fall(3, 15); Equal(s.Check(s.Sheet.Abilities[0]).D20.Kept, 15, "large: Strength");
        Fall(12, 5, 4);
        card = s.Attack(LineOf(s, "gear.longsword"));
        Equal(card.Dice.Sum(x => x.Total), 14, "8 + 2 + 1d4");
        s.EndPotion("item.potion-of-growth");
        s.Take("item.potion-of-diminution", 1); s.Quaff("item.potion-of-diminution");
        Fall(12, 5, 4); Equal(s.Attack(LineOf(s, "gear.longsword")).Dice[0].Total, 6, "10 − 4");
        s.Take("item.oil-of-sharpness", 1);
        int plain = LineOf(s, "gear.longsword").AttackBonus;
        Press(s.ItemCard("item.oil-of-sharpness"), "Use", "Drink");
        Press(s.Quaff("item.oil-of-sharpness"), "Longsword");
        Equal(LineOf(s, "gear.longsword").AttackBonus, plain + 3, "oil of sharpness");
        s.LongRest();
        Equal(LineOf(s, "gear.longsword").AttackBonus, plain, "gone after an hour");
        Fall();
    }

    static RollCard Press(RollCard card, string either, string or) => Press(card, Has(card, either) ? either : or);

    static void MagicPowers()
    {
        var s = Wearing(Mage(), "item.ring-of-the-ram");
        var ask = Press(s.ItemCard("item.ring-of-the-ram"), "Ram (1–3)");
        Fall(1, 2, 3, 4, 10); // dice first, then the d20
        var card = Press(ask, "2 charges, 4d10");
        Equal((card.D20.Total, card.Dice[0].Total), (17, 10), "+7, 4d10");
        Check(Says(s.ItemCard("item.ring-of-the-ram"), "1 of 3 charges"), "one left");

        s = Wearing(Mage(), "item.pearl-of-power");
        Check(Press(s.ItemCard("item.pearl-of-power"), "Regain a slot").Bad, "nothing to regain");
        s.ToggleSlot(1, true);
        int left = s.SlotsLeft(1);
        Press(Press(s.ItemCard("item.pearl-of-power"), "Regain a slot"), "Level 1");
        Equal(s.SlotsLeft(1), left + 1, "a slot is back");
        Check(Press(s.ItemCard("item.pearl-of-power"), "Regain a slot").Bad, "once a day");

        s = Session(Knight());
        s.Take("item.horn-of-blasting", 1);
        Fall(1, 1, 1, 1, 1, 50);
        card = Press(s.ItemCard("item.horn-of-blasting"), "Blow the horn");
        Check(card.Notes[0].StartsWith("DC 15 Constitution save: half") && s.Has("item.horn-of-blasting") == 1, "it holds");
        Fall(1, 1, 1, 1, 1, 20, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
        card = Press(s.ItemCard("item.horn-of-blasting"), "Blow the horn");
        Check(s.Has("item.horn-of-blasting") == 0, "20 percent: gone");
        Press(card, "Take the damage");
        Equal(s.HitPoints, s.MaxHitPoints - 10, "10d6");

        s = Session(Knight());
        s.Take("item.horn-of-valhalla-silver", 1);
        Fall(2, 2); Equal(Press(s.ItemCard("item.horn-of-valhalla-silver"), "Summon").Dice[0].Total, 6, "2d4 + 2");
        for (int i = 0; i < 6; i++) s.LongRest();
        Check(Press(s.ItemCard("item.horn-of-valhalla-silver"), "Summon").Bad, "not for 7 days");
        s.LongRest();
        Fall(2, 2); Check(!Press(s.ItemCard("item.horn-of-valhalla-silver"), "Summon").Bad, "again");

        s.Take("item.chime-of-opening", 1);
        for (int i = 0; i < 10; i++) Press(s.ItemCard("item.chime-of-opening"), "Strike");
        Equal(s.Has("item.chime-of-opening"), 0, "ten times");

        s.Take("item.dagger-of-venom", 1); s.Hold("item.dagger-of-venom");
        Fall(15, 2);
        card = s.Attack(LineOf(s, "item.dagger-of-venom"));
        Fall(5, 5);
        card = Press(card, "Venom");
        Check(card.Dice.Count == 2 && card.Dice[1].Total == 10 && Says(card, "DC 15 Constitution save"), "2d10 poison");
        Fall(15, 2);
        Check(!Has(s.Attack(LineOf(s, "item.dagger-of-venom")), "Venom"), "once a day");

        s = Session(Mage());
        s.Take("item.bag-of-tricks-gray", 1);
        Fall(7); Equal(Press(s.ItemCard("item.bag-of-tricks-gray"), "Pull out an animal").Headline, "Dire Wolf", "a 7");
        s = Wearing(Mage(), "item.wand-of-wonder");
        Fall(18); card = Press(s.ItemCard("item.wand-of-wonder"), "Wave it (1)");
        Check(Has(card, "Cast Gust of Wind"), "two rows in one cell of the source");
        Fall(72); card = Press(s.ItemCard("item.wand-of-wonder"), "Wave it (1)");
        Fall(1, 1, 1, 1, 1, 1, 1, 1); Check(Says(Press(card, "Cast Fireball"), "DC 15"), "fireball from the wand");

        s = Session(Knight());
        s.Take("item.periapt-of-wound-closure", 1); s.Attune("item.periapt-of-wound-closure", true);
        s.Damage(s.HitPoints);
        Check(s.DeathSave().Headline == "Stable", "periapt of wound closure");
        s.Heal(1);
        Fall(3); s.SpendHitDie();
        Equal(s.HitPoints, 1 + 2 * (3 + s.Sheet.Abilities[2].Modifier), "hit dice doubled");

        s = Session(Knight());
        Fall(1); s.Take("item.luck-blade|gear.longsword", 1); s.Attune("item.luck-blade|gear.longsword", true);
        Fall(2); card = s.Check(s.Sheet.Abilities[0]);
        Fall(17); card = Press(card, "Luck Blade: roll again");
        Equal(card.D20.Kept, 17, "luck");
        Fall(2); Check(!Has(s.Check(s.Sheet.Abilities[0]), "Luck Blade: roll again"), "once a day");
        Fall();
    }

    /// <summary>No item is forgotten, no number is made up, and every button of every item works.</summary>
    static void MagicEverything()
    {
        var known = new HashSet<string>(CharacterRules.ItemsWithEffects.Concat(CharacterRules.ItemsByName).Concat(ItemPower.Of.Keys).Concat(ItemPower.OnHit.Keys).Concat(ItemPower.HitNotes.Keys));
        foreach (var id in known.Concat(ItemPower.TextOnly)) Check(data.Find(id) is MagicItem, id + " exists");
        foreach (var m in data.MagicItems.Where(m => m.VariantIds.Count == 0 && m.Category != "scroll"))
        {
            bool numbers = m.Bonuses != null || m.AbilityScores != null || m.DamageResistances != null || m.DamageImmunities != null || m.ConditionImmunities != null || m.Speeds != null
                || m.Senses != null || m.HealingDice != null || m.Spells?.Count > 0 || m.Consumable && m.SpellEffectIds?.Count > 0;
            Check(numbers || known.Contains(m.Id) || ItemPower.TextOnly.Contains(m.Id), m.Id + " does something, or is known as text only");
            Check(!(known.Contains(m.Id) && ItemPower.TextOnly.Contains(m.Id) && !m.Id.Contains("mithral")), m.Id + " is not both");
            if (m.Charges != null && m.Spells?.All(x => x.ChargeCost > 0) != true)
                Check(ItemPower.Of.ContainsKey(m.Id) || ItemPower.OnHit.ContainsKey(m.Id) || m.Spells?.Count > 0 || m.Id == "item.nine-lives-stealer", m.Id + " uses its charges");
        }
        foreach (var (id, p) in ItemPower.Of.Concat(ItemPower.OnHit).SelectMany(x => x.Value.Select(p => (x.Key, p))))
        {
            string text = string.Join(" ", data.Get<MagicItem>(id).Description);
            void Says(string part) => Check(text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0, id + ", " + p.Label + ": the text says \"" + part + "\"");
            if (p.Save != null) Says(p.Save.Replace(" save", ""));
            if (p.Dice != null) Says(p.Dice);
            if (p.ToHit != null) Says("+" + p.ToHit);
            if (p.Days > 0) Check(text.Contains(p.Days + " days") || p.Days == 10 && text.Contains("ten days"), id + ": days");
            if (p.Table)
            {
                var rows = CharacterSession.TableOf(data.Get<MagicItem>(id), out int sides);
                for (int face = 1; face <= sides; face++) Equal(rows.Count(r => r.from <= face && face <= r.to), 1, id + ": the table has one row for " + face);
            }
        }

        // Press everything, two deep, with dice that fall anywhere.
        var chance = new Random(5);
        foreach (var m in data.MagicItems.Where(m => m.VariantIds.Count == 0))
        {
            string id = rules.Forms(m.Id).FirstOrDefault();
            if (id == null) continue;
            var d = chance.Next(2) == 0 ? Knight() : Mage();
            CharacterSession Fresh()
            {
                var copy = Newtonsoft.Json.JsonConvert.DeserializeObject<CharacterDraft>(Newtonsoft.Json.JsonConvert.SerializeObject(d));
                var s = new CharacterSession(rules, copy, n => chance.Next(1, n + 1));
                s.Take(id, 2);
                if (copy.Play.Inventory != null && rules.Item(id).NeedsAttunement) copy.Play.Inventory.Attuned.Add(id);
                s = new CharacterSession(rules, copy, n => chance.Next(1, n + 1));
                if (rules.Item(id).Kind == "armor") s.Wear(id, true);
                s.Damage(3);
                return s;
            }
            int count = Fresh().ItemCard(id)?.Actions.Count ?? 0;
            Check(count > 0, id + " has buttons");
            for (int i = 0; i < count; i++)
            {
                var s = Fresh();
                var first = s.ItemCard(id);
                if (i >= first.Actions.Count) continue;
                var card = first.Actions[i].Run(1);
                for (int j = 0; card != null && j < card.Actions.Count; j++)
                {
                    var next = card.Actions[j].Run(1);
                    foreach (var note in next?.Notes ?? new List<string>()) Check(!string.IsNullOrWhiteSpace(note), id + ": an empty note");
                }
                foreach (var note in card?.Notes ?? new List<string>()) Check(!string.IsNullOrWhiteSpace(note), id + ", " + first.Actions[i].Label + ": an empty note");
                foreach (var a in s.Sheet.Attacks) s.Attack(a);
                foreach (var a in s.Sheet.Abilities) s.Save(a);
            }
        }
    }
}
