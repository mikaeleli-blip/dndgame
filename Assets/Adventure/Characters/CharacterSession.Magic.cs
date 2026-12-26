using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Magic items: attuning, wearing, charges, spells cast from them, potions and scrolls.
    public sealed partial class CharacterSession
    {
        const int MostAttuned = 3, MostRings = 2;

        CharacterInventory Bag => Play.Inventory ?? new CharacterInventory();
        bool IsAttuned(string id) => Play.Inventory?.Attuned?.Contains(id) == true;
        /// <summary>Its magic works: no attunement asked for, or attuned.</summary>
        bool Awake(ItemInfo i) => !i.NeedsAttunement || IsAttuned(i.Id);
        bool AllAwake(ItemInfo i) => !i.MayAttune || IsAttuned(i.Id);

        /// <summary>Something that gives its bonus while it is worn, and asks for no attunement.</summary>
        static bool IsWorn(ItemInfo i) => i.Kind == "magic" && !i.NeedsAttunement && !i.IsWeapon && !IsBook(i) && (i.Magic.Bonuses != null || i.Magic.AbilityScores != null || i.Magic.DamageResistances != null
            || CharacterRules.EffectOf(i) != null && !CharacterRules.IsBag(i.Id) || i.Magic.DamageImmunities != null || i.Magic.ConditionImmunities != null || i.Magic.Speeds != null || i.Magic.Senses != null);
        static bool IsBook(ItemInfo i) => i.Magic?.AbilityScores?.Any(x => x.MaximumIncrease != null) == true;

        // ---------- Its buttons on the item card ----------
        void MagicActions(RollCard card, ItemLine line, ItemInfo item)
        {
            string id = item.Id;
            var m = item.Magic;
            void Act(string label, Func<int, RollCard> run, bool main = false) => card.Actions.Add(new CardAction { Label = label, Main = main, Run = run });

            if (m.HealingDice != null) Act(m.Category == "potion" ? "Drink" : "Use", _ => Drink(id), true);
            else if (item.Spell != null) Act("Read", _ => Read(id), true);
            else if (m.Category == "potion") Act("Drink", _ => Quaff(id), true);
            else if (IsBook(item)) Act("Study", _ => Study(id), true);
            else if (item.Kind == "potion" && PowersOf(item).Length == 0) Act("Use", _ => Quaff(id), true);

            if (item.MayAttune && !line.Attuned)
            {
                if (rules.WhyNotAttuned(draft, id) is string why) card.Notes.Add(why + ".");
                else Act("Attune", _ => Attune(id, true), true);
            }
            if (IsWorn(item)) Act(line.Worn ? "Take off" : "Wear", _ => Don(id, !line.Worn), !line.Worn);

            if (m.Charges != null) card.Notes.Add(ChargesLeft(item) + " of " + MaxCharges(item) + " charges left.");
            if (Awake(item))
            {
                foreach (var spell in m.Spells ?? new List<ItemSpell>())
                    if (data.Find(spell.SpellId) is Spell s)
                        Act(s.Name + (spell.ChargeCost > 0 ? " (" + spell.ChargeCost + ")" : ""), _ => CastFrom(id, spell));
                PowerActions(card, item);
                if (m.Charges != null && m.Spells?.All(s => s.ChargeCost > 0) != true && PowersOf(item).Length == 0 && !ItemPower.OnHit.ContainsKey(m.Id)) Act("Use a charge", _ => UseCharge(id));
            }
            if (line.Attuned) Act("End attunement", _ => Attune(id, false));
            card.Notes.AddRange(rules.Describe(id).Take(2).Select(Shortened));
        }

        // ---------- Attuning and wearing ----------
        public RollCard Attune(string id, bool on)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !item.MayAttune || IsAttuned(id) == on) return null;
            if (!on && item.Magic.Cursed) return Refuse(item.Name, "It will not let go", "The item is cursed: only magic such as Remove Curse ends this.");
            if (on && rules.WhyNotAttuned(draft, id) is string why) return Refuse(item.Name, "It does not answer you", why + ".");
            if (on && Bag.Attuned.Count >= MostAttuned) return Refuse(item.Name, "Attuned to three items already", "End one first: " + string.Join(", ", Bag.Attuned.Select(x => rules.Item(x)?.Name)) + ".");
            if (on && TooManyRings(item) is RollCard full) return full;
            return SetAttuned(item, on);
        }

        /// <summary>For the game: Remove Curse.</summary>
        public RollCard LiftCurse(string id) => IsAttuned(id) ? SetAttuned(rules.Item(id), false) : null;

        RollCard SetAttuned(ItemInfo item, bool on) => Do(() =>
        {
            var before = Sheet;
            Change(i =>
            {
                i.Attuned.Remove(item.Id);
                // Without belt or gauntlets the hammer of thunderbolts lets go.
                if (!on && (item.Is("item.gauntlets-of-ogre-power") || item.Magic.Id.StartsWith("item.belt-of-giant-strength", StringComparison.Ordinal))) i.Attuned.RemoveAll(x => rules.Item(x)?.Is("item.hammer-of-thunderbolts") == true);
                if (on) i.Attuned.Add(item.Id);
            });
            var card = new RollCard { Title = item.Name, Headline = on ? "Attuned" : "No longer attuned", Subtitle = Bag.Attuned.Count + " of " + MostAttuned + " items" };
            if (on) card.Notes.Add("Attuning takes a short rest.");
            card.Notes.AddRange(Differences(before));
            return card;
        });

        RollCard TooManyRings(ItemInfo item) => item.Magic.Category == "ring" && Bag.Attuned.Concat(Bag.Wearing).Count(x => rules.Item(x)?.Magic?.Category == "ring") >= MostRings
            ? Refuse(item.Name, "A ring on each hand already", "Take one off first.") : null;

        /// <summary>Put on or take off what needs no attunement.</summary>
        public RollCard Don(string id, bool on)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !IsWorn(item) || Bag.Wearing.Contains(id) == on) return null;
            if (on && TooManyRings(item) is RollCard full) return full;
            return Do(() =>
            {
                var before = Sheet;
                Change(i =>
                {
                    i.Wearing.Remove(id);
                    if (on) i.Wearing.Add(id);
                });
                var card = new RollCard { Title = item.Name, Headline = on ? "Worn" : "Taken off" };
                card.Notes.AddRange(Differences(before));
                return card;
            });
        }

        /// <summary>"Armor Class 15 to 16": what the change did to the numbers people look at.</summary>
        IEnumerable<string> Differences(CharacterSheet was)
        {
            string Line(string name, int a, int b) => a == b ? null : name + " " + a + " to " + b + ".";
            var lines = new List<string> { Line("Armor Class", was.ArmorClass, Sheet.ArmorClass), Line("Hit points", was.HitPoints, Sheet.HitPoints), Line("Proficiency bonus", was.ProficiencyBonus, Sheet.ProficiencyBonus) };
            for (int i = 0; i < Sheet.Abilities.Count; i++) lines.Add(Line(Sheet.Abilities[i].FullName, was.Abilities[i].Score ?? 0, Sheet.Abilities[i].Score ?? 0));
            if (Sheet.Spellcasting != null) lines.Add(Line("Spell save DC", was.Spellcasting.SaveDc, Sheet.Spellcasting.SaveDc));
            foreach (var x in Sheet.Resistances.Except(was.Resistances)) lines.Add("Resistance to " + x + " damage.");
            foreach (var x in Sheet.Movement.Except(was.Movement).Concat(Sheet.Senses.Except(was.Senses))) lines.Add(char.ToUpperInvariant(x[0]) + x.Substring(1) + ".");
            return lines.Where(l => l != null);
        }

        // ---------- Charges ----------
        int MaxCharges(ItemInfo i) => i.Magic.Charges.Max ?? (Bag.Charges != null && Bag.Charges.TryGetValue(i.Id, out int n) ? n : 1);
        int ChargesLeft(ItemInfo i) => i.Magic?.Charges == null ? 0 : Math.Max(0, MaxCharges(i) - UsedOf(i.Id));

        /// <summary>Inside a Do. Returns what happens to the item when that was the last charge.</summary>
        string SpendCharges(ItemInfo item, int count)
        {
            if (count <= 0) return null;
            Change(i => i.Used[item.Id] = UsedOf(item.Id) + count);
            var charges = item.Magic.Charges;
            var fate = charges.DestroyRoll ?? charges.NonmagicalRoll;
            if (ChargesLeft(item) == 0 && CrumblesAtZero.Contains(item.Magic.Id))
            {
                Change(i => Add(i, item.Id, -1));
                return "That was the last charge: it is gone.";
            }
            if (ChargesLeft(item) > 0) return ChargesLeft(item) + " of " + MaxCharges(item) + " charges left.";
            if (fate == null) return "That was the last charge.";
            int roll = Face(fate.Die);
            if (roll != fate.On) return "The last charge: a " + roll + " on the d" + fate.Die + ", it holds.";
            Change(i =>
            {
                Add(i, item.Id, -1);
                if (charges.DestroyRoll == null && item.Base != null) Add(i, item.Base.Id, 1);
            });
            return "The last charge: a " + roll + " on the d" + fate.Die + (charges.DestroyRoll != null ? ". It crumbles to dust." : ". Its magic is gone.");
        }

        static readonly HashSet<string> CrumblesAtZero = new HashSet<string> { "item.scarab-of-protection", "item.talisman-of-pure-good", "item.talisman-of-ultimate-evil", "item.gem-of-brightness" };

        public RollCard UseCharge(string id)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || item.Magic?.Charges == null || !Awake(item)) return null;
            if (Helpless is string helpless) return Refuse(item.Name, "You cannot act", helpless);
            if (ChargesLeft(item) == 0) return NoCharges(item);
            return Do(() =>
            {
                string left = SpendCharges(item, 1);
                var card = new RollCard { Title = item.Name, Headline = "One charge used", Notes = { left } };
                card.Notes.AddRange(rules.Describe(id).Take(3).Select(Shortened));
                return card;
            });
        }

        static RollCard NoCharges(ItemInfo item) => Refuse(item.Name, "Not enough charges", item.Magic.Charges.RegainAt == null ? "They do not come back." : "Some come back after a long rest.");

        /// <summary>At the end of a long rest: dawn, dusk and rest are one and the same here.</summary>
        List<string> Recharge()
        {
            var notes = new List<string>();
            if (Play.Inventory == null) return notes;
            foreach (var item in Sheet.Items.Select(i => rules.Item(i.Id)).Where(i => i.Magic?.Charges?.RegainAt != null && UsedOf(i.Id) > 0).ToList())
            {
                var c = item.Magic.Charges;
                int used = UsedOf(item.Id), back = c.RegainAll || c.RegainDice == null ? used : Math.Min(used, Math.Max(0, Roll(c.RegainDice, 0, "charges").Total));
                Change(i =>
                {
                    if (used - back > 0) i.Used[item.Id] = used - back;
                    else i.Used.Remove(item.Id);
                });
                notes.Add(item.Name + ": " + ChargesLeft(item) + " of " + MaxCharges(item) + " charges.");
            }
            if (Bag.Today?.Count > 0) Change(i => i.Today.Clear());
            if (Bag.Resting?.Count > 0) Change(i => i.Resting = i.Resting.Where(x => x.Value > 1).ToDictionary(x => x.Key, x => x.Value - 1));
            return notes;
        }

        // ---------- Spells from items ----------
        string CastingAbility => Sheet.Spellcasting == null ? null : Sheet.Abilities.Find(a => a.FullName == Sheet.Spellcasting.AbilityName)?.Id;

        string WhyNoSpells => Play.Raging ? "Not while raging." : Sheet.Untrained != null ? "You are not proficient with " + Sheet.Untrained + ". Take it off to cast." : Helpless;

        /// <param name="charges">Null: ask when more charges make the spell stronger.</param>
        public RollCard CastFrom(string id, ItemSpell from, int? charges = null)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !(data.Find(from.SpellId) is Spell spell) || !Awake(item)) return null;
            if (WhyNoSpells is string why) return Refuse(spell.Name, "You cannot cast now", why);
            int cost = from.ChargeCost ?? 0, left = ChargesLeft(item), level = from.CastLevel ?? spell.Level;
            string today = id + "|" + spell.Id;
            if (cost > left) return NoCharges(item);
            if (from.UsesPerDay is int most && Bag.Today != null && Bag.Today.TryGetValue(today, out int done) && done >= most) return Refuse(spell.Name, "Already cast today", "Back after a long rest.");
            int top = Math.Min(left, cost + (from.MaxCastLevel ?? 9) - level);
            if (from.ExtraChargesRaiseLevel && charges == null && top > cost)
            {
                var ask = new RollCard { Title = spell.Name, Subtitle = item.Name + ". " + left + " charges left. How many?", Quiet = true };
                ask.Notes.AddRange(spell.HigherLevels);
                for (int n = cost; n <= top; n++)
                {
                    int spend = n;
                    ask.Actions.Add(new CardAction { Label = Count(n, "charge") + ", level " + (level + n - cost), Main = n == cost, Run = _ => CastFrom(id, from, spend) });
                }
                return ask;
            }
            int used = charges is int wanted ? Math.Max(cost, Math.Min(wanted, top)) : cost;
            level += used - cost;
            return Do(() =>
            {
                string fate = SpendCharges(item, used), ended = spell.Concentration ? Concentrate(spell) : null;
                if (from.UsesPerDay != null) Change(i => i.Today[today] = (i.Today.TryGetValue(today, out int n) ? n : 0) + 1);
                var line = new SpellLine { Id = spell.Id, Name = spell.Name, Level = spell.Level, AbilityId = CastingAbility, SaveDc = from.SaveDc, AttackBonus = from.AttackBonus, FromItem = true };
                string seen = Appear();
                if (seen != null) fate = (fate == null ? "" : fate + " ") + seen;
                return SpellCard(line, spell, level, "From " + item.Name + (level > spell.Level ? ", at level " + level : "") + (fate == null ? "" : ". " + fate.TrimEnd('.')), null, ended, 1);
            });
        }

        /// <summary>A spell scroll: for spells of the class's own list, with a check when the spell is above what the character can cast.</summary>
        public RollCard Read(string id)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !(item.Spell is Spell spell)) return null;
            if (WhyNoSpells is string why) return Refuse(item.Name, "You cannot cast now", why);
            if (!spell.ClassIds.Contains(draft.ClassId) && !Sheet.FeatureIds.Contains(Ids.UseMagicDevice))
                return Refuse(item.Name, "You cannot read it", "The spell is not on the list of your class.");
            string ability = CastingAbility ?? (data.Find(draft.ClassId) as CharacterClass)?.Spellcasting?.SpellcastingAbility;
            int highest = Sheet.Spellcasting == null ? 0 : Array.FindLastIndex(Sheet.Spellcasting.Slots, n => n > 0);
            return Do(() =>
            {
                Change(i => Add(i, id, -1));
                if (spell.Level > highest)
                {
                    int dc = 10 + spell.Level;
                    var roll = Throw("check", Mod(ability));
                    Hinder(roll, Rolls.Check, ability);
                    return D20Card(item.Name, "Check to cast above your level, DC " + dc, roll, card =>
                    {
                        bool works = card.D20.Total >= dc;
                        card.Headline = works ? "It works" : "The spell is lost with the scroll";
                        card.Bad = !works;
                        if (works) card.Actions.Add(new CardAction { Label = "Cast " + spell.Name, Main = true, Run = _ => FromScroll(item, spell, ability) });
                    });
                }
                return FromScroll(item, spell, ability);
            });
        }

        RollCard FromScroll(ItemInfo item, Spell spell, string ability)
        {
            string ended = null;
            RollCard Build()
            {
                if (spell.Concentration) ended = Concentrate(spell);
                var line = new SpellLine { Id = spell.Id, Name = spell.Name, Level = spell.Level, AbilityId = ability, SaveDc = item.Magic.SaveDc, AttackBonus = item.Magic.AttackBonus, FromItem = true };
                return SpellCard(line, spell, spell.Level, "From a scroll, which turns to dust", null, ended, 1);
            }
            bool hidden = Hidden;
            var card = Build();
            if (Appear() is string seen) card.Notes.Add(seen);
            if (spell.Concentration || hidden) Changed?.Invoke();
            return card;
        }

        // ---------- Potions, dusts and books ----------
        /// <summary>Potions without healing, and the other things that are gone after one use.</summary>
        public RollCard Quaff(string id)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || item.Kind != "potion" || item.Spell != null) return null;
            if (Play.Dead) return Refuse(item.Name, "Too late for that");
            if (Helpless is string helpless && item.Magic.Category != "potion") return Refuse(item.Name, "You cannot act", helpless);
            if (SpecialPotion(item) is RollCard special) return special;
            return Do(() =>
            {
                var toggle = CharacterRules.ToggleOf(item);
                var before = Sheet;
                bool lasts = item.Magic.Category == "potion" && (item.Magic.AbilityScores != null || item.Magic.DamageResistances != null || item.Magic.Speeds != null || toggle != null || Hours(item) > 0);
                Change(i => Add(i, id, -1));
                if (lasts && Play.Potions?.Contains(id) != true)
                {
                    StartWorking(id);
                }
                if (id == "item.potion-of-heroism") Play.TemporaryHitPoints = Math.Max(Play.TemporaryHitPoints, 10);
                var card = new RollCard { Title = item.Name, Headline = lasts ? "It works" : null };
                if (before.Speed != Sheet.Speed) card.Notes.Add("Speed " + before.Speed + " to " + Sheet.Speed + " ft.");
                card.Notes.AddRange(Differences(before));
                if (toggle?.Note != null) card.Notes.Add(toggle.Note);
                card.Notes.AddRange(LikeSpells(item));
                card.Notes.AddRange(rules.Describe(id).Take(2).Select(Shortened));
                card.Notes.Add(LeftOver(id));
                return card;
            });
        }

        /// <summary>From the text: "for 1 hour", "lasts for 24 hours". 0 = nothing that lasts.</summary>
        static int Hours(ItemInfo i)
        {
            if (CharacterRules.ToggleOf(i) is ItemToggle toggle) return toggle.Hours == 0 ? 1000 : toggle.Hours;
            var match = System.Text.RegularExpressions.Regex.Match(string.Join(" ", i.Magic.Description), @"[Ff]or (\d+|an) (hour|minute)");
            if (!match.Success) return 0;
            int n = int.TryParse(match.Groups[1].Value, out int number) ? number : 1;
            return match.Groups[2].Value == "hour" ? n : 1;
        }

        /// <summary>Those that last no longer than this many hours are over.</summary>
        void EndPotions(int hours)
        {
            if (Play.Potions == null || Play.Potions.Count == 0) return;
            foreach (var id in Play.Potions.Where(id => !(rules.Item(id) is ItemInfo i) || Hours(i) <= hours).ToList()) StopWorking(id);
        }

        public RollCard PotionCard(string id)
        {
            if (Play.Potions?.Contains(id) != true) return null;
            var card = new RollCard { Title = rules.Item(id)?.Name, Subtitle = "Still working", Quiet = true };
            card.Notes.AddRange(rules.Describe(id).Take(2).Select(Shortened));
            if (CharacterRules.ToggleOf(rules.Item(id))?.Note is string note) card.Notes.Insert(0, note);
            card.Actions.Add(new CardAction { Label = CharacterRules.ToggleOf(rules.Item(id))?.Off ?? "It wore off", Run = _ => EndPotion(id) });
            return card;
        }

        public RollCard EndPotion(string id) => Play.Potions?.Contains(id) != true ? null : Do(() =>
        {
            StopWorking(id);
            return new RollCard { Title = rules.Item(id)?.Name, Headline = "No longer working" };
        });

        /// <summary>A manual or tome: 48 hours of study, then the score is higher for good and the book is empty.</summary>
        public RollCard Study(string id)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !IsBook(item)) return null;
            return Do(() =>
            {
                var before = Sheet;
                Change(i =>
                {
                    Add(i, id, -1);
                    i.Studied.Add(id);
                });
                var card = new RollCard { Title = item.Name, Headline = "Studied", Subtitle = "48 hours of study over six days" };
                card.Notes.AddRange(Differences(before));
                card.Notes.Add("The book has lost its magic.");
                return card;
            });
        }
    }
}
