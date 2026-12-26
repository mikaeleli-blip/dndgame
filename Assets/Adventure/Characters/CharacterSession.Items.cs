using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Gear and money while playing: the player wears, uses and drops; the game gives, sells and pays.
    public sealed partial class CharacterSession
    {
        /// <summary>What "Use" does with things that go down by one. Dice: thrown at a target.</summary>
        static readonly Dictionary<string, (string label, string done, string dice, string damage)> Consumables = new Dictionary<string, (string, string, string, string)>
        {
            ["gear.acid-vial"] = ("Throw", null, "2d6", "acid damage"),
            ["gear.alchemists-fire-flask"] = ("Throw", null, "1d4", "fire damage at the start of each of its turns"),
            ["gear.holy-water-flask"] = ("Throw", null, "2d6", "radiant damage to a fiend or undead"),
            ["gear.oil-flask"] = ("Throw", null, null, null),
            ["gear.antitoxin-vial"] = ("Drink", "Advantage on saves against poison for 1 hour", null, null),
            ["gear.rations-1-day"] = ("Eat", "Fed for a day", null, null),
            ["gear.torch"] = ("Light", "Bright light for 20 feet, dim light for 20 more, for 1 hour", null, null),
            ["gear.candle"] = ("Light", "Bright light for 5 feet, dim light for 5 more, for 1 hour", null, null),
        };

        public static IEnumerable<string> KnownConsumables => Consumables.Keys;

        /// <summary>Goes down by using it: supplies, kits, ammunition, potions and scrolls.</summary>
        public static bool IsUsedUp(ItemInfo i) => i.Kind == "potion" || i.Base != null && !i.IsWeapon && (Consumables.ContainsKey(i.Id) || i.Base.Uses != null || i.Base.GearCategory == "Ammunition");

        /// <summary>Pieces carried.</summary>
        public int Has(string id) => ItemOf(id)?.Quantity ?? 0;
        ItemLine ItemOf(string id) => Sheet.Items.Find(i => i.Id == id);

        // ---------- Changes ----------
        /// <summary>On a copy, because the one before belongs to Undo. The sheet is worked out again.</summary>
        void Change(Action<CharacterInventory> change)
        {
            var next = Play.Inventory?.Copy() ?? new CharacterInventory();
            change(next);
            Play.Inventory = next;
            Reckon();
            StopWhatIsGone();
        }

        /// <summary>The sheet again. A lower maximum (an amulet taken off) never takes the last hit point.</summary>
        void Reckon()
        {
            bool down = Down;
            Sheet = rules.Compute(draft);
            Play.HitPointsLost = Math.Max(0, Math.Min(Play.HitPointsLost, down ? MaxHitPoints : MaxHitPoints - 1));
        }

        /// <summary>Counted from what is carried now: after an edit in the builder a saved difference can be larger than that.</summary>
        void Add(CharacterInventory i, string id, int pieces)
        {
            i.Changes.TryGetValue(id, out int change);
            int start = rules.Compute(draft, true).Items.Find(x => x.Id == id)?.Quantity ?? 0;
            long now = Math.Max(0, Math.Min(MostPieces, Math.Max(0L, (long)start + change) + pieces));
            if (now == start) i.Changes.Remove(id);
            else i.Changes[id] = (int)(now - start);
            if (now > 0) return;
            i.PutAway.Remove(id);
            i.Used.Remove(id);
            i.Charges.Remove(id);
            i.Attuned.Remove(id);
            i.Wearing.Remove(id);
            i.Held.RemoveAll(x => x == id);
            i.Resting.Remove(id);
            if (i.Oiled == id) i.Oiled = null;
            if (i.ArmorId == id) i.ArmorId = null;
            if (i.ShieldId == id) i.ShieldId = null;
        }
        const int MostPieces = 99999;
        const long MostCopper = 100000000000;

        /// <summary>From what the purse holds now, for the same reason.</summary>
        void Pay(CharacterInventory i, long copper) =>
            i.Copper = Math.Min(MostCopper, Math.Max(0, Sheet.Copper + copper)) - rules.Compute(draft, true).Copper;

        // ---------- Words ----------
        string One(string id) => (rules.Item(id)?.Name ?? id).ToLowerInvariant();
        string Many(string id) => One(id).Contains(" +") ? One(id).Replace(" +", "s +") : One(id) + "s";

        /// <summary>"3 gp, 5 sp".</summary>
        public static string Money(long copper)
        {
            if (copper <= 0) return "0 gp";
            var parts = new List<string>();
            if (copper >= 100) parts.Add((copper / 100).ToString("#,0", CultureInfo.InvariantCulture) + " gp");
            if (copper / 10 % 10 > 0) parts.Add(copper / 10 % 10 + " sp");
            if (copper % 10 > 0) parts.Add(copper % 10 + " cp");
            return string.Join(", ", parts);
        }

        string Purse => "You have " + Money(Sheet.Copper);
        string Piled(string id, int pieces) => pieces == 1 ? rules.Item(id).Name : rules.Item(id).Name + " \u00d7 " + pieces;

        // ---------- One thing carried ----------
        public RollCard ItemCard(string id)
        {
            var item = ItemOf(id);
            if (item == null) return null;
            var info = rules.Item(id);
            var gear = info.Base;
            string weight = item.WeightLb > 0 ? item.WeightLb.Value.ToString("0.##", CultureInfo.InvariantCulture) + " lb" : null;
            var card = new RollCard { Title = item.Name, Quiet = true };
            card.Subtitle = string.Join(", ", new[] { item.Quantity > 1 ? "You have " + item.Quantity : null, item.Worn ? "worn" : item.PutAway ? "put away" : HandOf(id), item.Attuned ? "attuned" : null, weight }.Where(x => x != null));
            string facts = rules.Summary(id);
            if (!string.IsNullOrEmpty(facts)) card.Notes.Add(facts);
            void Act(string label, Func<int, RollCard> run, bool main = false) => card.Actions.Add(new CardAction { Label = label, Main = main, Run = run });

            if (info.Kind == "armor" && gear.ArmorClass != null)
            {
                if (item.Worn) Act("Take off", _ => Wear(id, false), true);
                else if (rules.WhyNotWorn(draft, id) is string why) card.Notes.Add(why);
                else Act(rules.IsShield(id) ? "Hold" : "Wear", _ => Wear(id, true), true);
            }
            if (info.IsWeapon) HandActions(card, item);
            if (info.Magic != null) MagicActions(card, item, info);
            else if (Consumables.TryGetValue(id, out var use)) Act(use.label, _ => UseUp(id), true);
            else if (gear?.Uses is int uses)
            {
                card.Notes.Add(uses - UsedOf(id) + " of " + uses + " uses left" + (item.Quantity > 1 ? " in the open one." : "."));
                Act("Use", _ => UseUp(id), true);
            }
            if (gear?.Contents?.Count > 0) Act("Unpack", _ => Unpack(id), true);
            if (item.Quantity > 1) card.Amount = 1;
            Act("Drop", n => Drop(id, item.Quantity > 1 ? n : 1));
            return card;
        }

        /// <summary>"in hand", "in both hands" for a pair, "in the other hand", or null.</summary>
        public string HandOf(string id) => !InHand(id) ? null : Sheet.InHand.Count(x => x == id) > 1 ? "one in each hand" : Sheet.InHand[0] == id ? "in hand" : "in the other hand";

        int UsedOf(string id) => Play.Inventory?.Used != null && Play.Inventory.Used.TryGetValue(id, out int n) ? n : 0;

        // ---------- Wearing ----------
        /// <summary>Armor takes the place of other armor, a shield of another shield.</summary>
        public RollCard Wear(string id, bool on)
        {
            var info = rules.Item(id);
            if (Has(id) == 0 || info.Kind != "armor") return null;
            var g = info.Base;
            if (on && rules.WhyNotWorn(draft, id) is string why) return Refuse(info.Name, "Not worn", why);
            if (!on && info.Is("item.demon-armor") && IsAttuned(id)) return Refuse(info.Name, "It will not come off", "The armor is cursed: only magic such as Remove Curse ends this.");
            string second = on && rules.IsShield(id) && Sheet.InHand.Count > 1 ? Sheet.InHand[1] : null;
            return Do(() =>
            {
                Change(i =>
                {
                    // What the sheet had chosen by itself stays on until it is changed.
                    if (!i.Dressed)
                    {
                        i.ArmorId = Sheet.Items.Find(x => x.Worn && rules.Item(x.Id).Kind == "armor" && !rules.IsShield(x.Id))?.Id;
                        i.ShieldId = Sheet.Items.Find(x => x.Worn && rules.IsShield(x.Id))?.Id;
                        i.Dressed = true;
                    }
                    if (rules.IsShield(id)) i.ShieldId = on ? id : null;
                    else i.ArmorId = on ? id : null;
                });
                var card = new RollCard { Title = info.Name, Headline = "Armor Class " + Sheet.ArmorClass, Subtitle = on ? "Worn" : "Taken off" };
                string time = on ? g.DonTime : g.DoffTime;
                if (time != null) card.Notes.Add((on ? "Putting it on takes " : "Taking it off takes ") + time + ".");
                if (second != null && Sheet.ShieldArm != null) card.Notes.Add("You put the " + One(second) + " away: that hand holds the shield now.");
                if (on && Sheet.Untrained != null) card.Notes.Add(Sheet.Warnings.Find(w => w.StartsWith("Not proficient", StringComparison.Ordinal)) + ".");
                return card;
            });
        }

        public RollCard Ready(string id, bool ready)
        {
            if (Has(id) == 0 || !rules.Item(id).IsWeapon) return null;
            return Do(() =>
            {
                Change(i =>
                {
                    i.PutAway.RemoveAll(x => x == id);
                    if (ready) return;
                    i.PutAway.Add(id);
                    i.Held.RemoveAll(x => x == id);
                });
                return new RollCard { Title = rules.Item(id).Name, Headline = ready ? "Ready" : "Put away", Subtitle = ready ? "It is among your attacks again" : "No longer among your attacks" };
            });
        }

        // ---------- Using ----------
        public RollCard Drink(string id)
        {
            if (Has(id) == 0 || !(rules.Item(id).Magic is MagicItem potion) || potion.HealingDice == null) return null;
            if (Play.Dead) return Refuse(potion.Name, "Too late for a potion");
            return Do(() =>
            {
                bool wasDown = Down;
                var roll = Roll(potion.HealingDice, 0, "hit points");
                int healed = Regain(roll.Total);
                Change(i => Add(i, id, -1));
                var card = new RollCard { Title = potion.Name, Subtitle = HitPointLine(), Dice = { roll } };
                if (wasDown) card.Headline = "Conscious again";
                if (healed < roll.Total) card.Notes.Add("Now at full hit points.");
                card.Notes.Add(LeftOver(id));
                return card;
            });
        }

        string LeftOver(string id) => Has(id) == 0 ? "That was the last one." : Has(id) + " left.";

        public RollCard UseUp(string id)
        {
            if (Has(id) == 0) return null;
            string name = rules.Item(id).Name;
            if (Helpless is string helpless) return Refuse(name, "You cannot act", helpless);
            if (data.Find(id) is Gear kit && kit.Uses is int uses)
                return Do(() =>
                {
                    bool empty = UsedOf(id) + 1 >= uses;
                    Change(i =>
                    {
                        i.Used[id] = UsedOf(id) + 1;
                        if (!empty) return;
                        i.Used.Remove(id);
                        Add(i, id, -1);
                    });
                    var card = new RollCard { Title = name, Headline = "One use spent", Notes = { empty ? "The kit is used up." : uses - UsedOf(id) + " of " + uses + " uses left." } };
                    if (id == "gear.healers-kit") card.Notes.Insert(0, "It stabilizes a creature at 0 hit points, without a check.");
                    return card;
                });
            if (!Consumables.TryGetValue(id, out var use)) return null;
            return Do(() =>
            {
                Change(i => Add(i, id, -1));
                string left = LeftOver(id);
                if (use.label != "Throw") return new RollCard { Title = name, Headline = use.done, Notes = { left } };
                // An improvised weapon, thrown: Dexterity, no proficiency.
                var roll = Throw("to hit", Mod("ability.dex"));
                ArmorHinders(roll, "ability.dex");
                Hinder(roll, Rolls.Attack, "ability.dex");
                var damage = new List<DiceThrow>();
                if (use.dice != null) damage.Add(Roll(use.dice, 0, use.damage));
                return D20Card(name, "Thrown up to 20 feet", roll, card =>
                {
                    Critical(card, damage);
                    if (id == "gear.oil-flask") card.Notes.Add("On a hit the target is covered in oil: 5 more fire damage if it burns within 1 minute.");
                    if (id == "gear.alchemists-fire-flask") card.Notes.Add("It burns until someone puts it out: an action and a DC 10 Dexterity check.");
                    card.Notes.Add(left);
                });
            });
        }

        public RollCard Unpack(string id)
        {
            if (Has(id) == 0 || !(data.Find(id) is Gear pack) || !(pack.Contents?.Count > 0)) return null;
            return Do(() =>
            {
                Change(i =>
                {
                    Add(i, id, -1);
                    foreach (var x in pack.Contents) Add(i, x.GearId, x.Quantity);
                });
                return new RollCard { Title = pack.Name, Headline = "Unpacked", Notes = { string.Join(", ", pack.Contents.Select(x => Piled(x.GearId, x.Quantity))) + "." } };
            });
        }

        public RollCard Drop(string id, int pieces)
        {
            pieces = Math.Min(pieces, Has(id));
            if (pieces <= 0) return ItemCard(id);
            return Do(() =>
            {
                Change(i => Add(i, id, -pieces));
                return new RollCard { Title = Piled(id, pieces), Headline = "Dropped", Subtitle = Has(id) > 0 ? "You still carry " + Has(id) : null };
            });
        }

        // ---------- For the game: loot, merchants, rewards ----------
        // The sheet has no buttons for these: the player gets items and money from the game only.

        /// <summary>From a merchant, at list price. A bundle is 20 arrows, or one of most things.</summary>
        public RollCard Buy(string id, int bundles)
        {
            if (!(rules.PriceOf(id) is long price)) return null;
            if (bundles <= 0) return null;
            long cost = price * bundles;
            if (cost > Sheet.Copper) return Refuse(rules.Item(id).Name, "Too expensive", "That costs " + Money(cost) + ". " + Purse + ".");
            return Do(() =>
            {
                Change(i => { Pay(i, -cost); Add(i, id, bundles * rules.BundleOf(id)); });
                return new RollCard { Title = Piled(id, bundles * rules.BundleOf(id)), Headline = "Bought for " + Money(cost), Subtitle = Purse + " left" };
            });
        }

        /// <summary>Found, given or looted. A magic item needs its precise id: see CharacterRules.Forms.</summary>
        public RollCard Take(string id, int bundles)
        {
            if (rules.Item(id) == null || bundles <= 0) return null;
            return Do(() =>
            {
                Change(i =>
                {
                    Add(i, id, bundles * rules.BundleOf(id));
                    // A luck blade or a necklace of fireballs: how many it has is rolled once.
                    if ((rules.Item(id).Magic?.Charges?.MaxDice ?? CharacterRules.FoundDice(rules.Item(id)) ?? PoolOf(rules.Item(id))) is string dice && !i.Charges.ContainsKey(id)) i.Charges[id] = Roll(dice, 0, "charges").Total;
                });
                return new RollCard { Title = Piled(id, bundles * rules.BundleOf(id)), Headline = "Added to your gear", Subtitle = "You carry " + Has(id) };
            });
        }

        public RollCard Sell(string id, int pieces)
        {
            pieces = Math.Min(pieces, Has(id));
            if (pieces <= 0) return null;
            long worth = rules.WorthOf(id, pieces);
            if (worth <= 0) return Refuse(rules.Item(id).Name, "Worth less than a copper", "Sell more of them at once.");
            return Do(() =>
            {
                Change(i => { Pay(i, worth); Add(i, id, -pieces); });
                return new RollCard { Title = Piled(id, pieces), Headline = "Sold for " + Money(worth), Subtitle = Purse };
            });
        }

        /// <summary>Copper pieces found (+) or spent (−).</summary>
        public RollCard Coins(long copper)
        {
            if (copper == 0) return null;
            if (Sheet.Copper + copper < 0) return Refuse("Money", "Not enough", "That is " + Money(-copper) + ". " + Purse + ".");
            return Do(() =>
            {
                Change(i => Pay(i, copper));
                return new RollCard { Title = "Money", Headline = Money(Math.Abs(copper)) + (copper > 0 ? " added" : " spent"), Subtitle = Purse + "." };
            });
        }
    }
}
