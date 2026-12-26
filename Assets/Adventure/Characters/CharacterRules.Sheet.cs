using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // From the choices to the numbers.
    public sealed partial class CharacterRules
    {
        /// <param name="starting">Only the gear and money from the builder, without what happened while playing.</param>
        public CharacterSheet Compute(CharacterDraft d, bool starting = false)
        {
            var a = Resolve(d);
            var s = new CharacterSheet
            {
                Name = d.Name ?? "",
                Race = a.Subrace == null ? a.Race?.Name : a.Subrace.Name.Contains(a.Race.Name) ? a.Subrace.Name : a.Subrace.Name + " (" + a.Race.Name + ")",
                Class = a.Class?.Name, Subclass = a.Subclass?.Name, Background = a.Background?.Name,
                Alignment = (Data.Find(d.AlignmentId) as Alignment)?.Name, Size = a.Race?.Size,
                Level = a.Level, ProficiencyBonus = D20.ProficiencyBonus(a.Level),
                Speed = a.Race?.Speed ?? 0, HitDie = a.Class?.HitDie ?? 0,
            };
            var inventory = starting ? null : d.Play?.Inventory;
            var working = starting ? new List<string>() : Working(d, inventory);
            var active = starting ? new List<ItemInfo>() : ActiveItems(inventory, working);
            FillEffects(d, s, active, working);
            int Items(Func<ItemBonuses, int> bonus) => active.Sum(i => i.Magic.Bonuses == null ? 0 : bonus(i.Magic.Bonuses));
            s.ProficiencyBonus += Items(b => b.ProficiencyBonus);

            foreach (var x in Data.Abilities)
            {
                int? own = TotalScore(d, a, x.Id), score = ItemScore(own, x.Id, inventory, active);
                var line = new AbilityLine
                {
                    Id = x.Id, Name = x.Name, FullName = x.FullName, Base = BaseScore(d, x.Id), RacialBonus = RacialBonus(a, x.Id),
                    Raised = Raised(a, x.Id), FromItems = (score ?? 0) - (own ?? 0), Score = score, Modifier = Modifier(score), SaveProficient = HasSave(a, x.Id),
                };
                line.Save = line.Modifier + (line.SaveProficient ? s.ProficiencyBonus : 0);
                s.Abilities.Add(line);
            }
            int Mod(string ability) => s.Abilities.Find(x => x.Id == ability)?.Modifier ?? 0;

            bool Has(string feature) => a.FeatureIds.Contains(feature);
            // Jack of All Trades rounds down and counts for every check; Remarkable Athlete rounds up, for Strength, Dexterity and Constitution.
            int Half(string ability) => Has(Exceptions.RemarkableAthlete) && (ability == "ability.str" || ability == "ability.dex" || ability == "ability.con") ? (s.ProficiencyBonus + 1) / 2
                : Has(Exceptions.JackOfAllTrades) ? s.ProficiencyBonus / 2 : 0;
            int aura = (Has(Exceptions.AuraOfProtection) ? Math.Max(1, Mod("ability.cha")) : 0) + Items(b => b.SavingThrows), checks = Items(b => b.AbilityChecks);
            foreach (var line in s.Abilities)
            {
                line.CheckBonus = Half(line.Id) + checks;
                line.Save += aura;
            }

            foreach (var skill in Data.Skills.OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                bool Covers(string id) => Data.Find(id) is Proficiency p && p.Reference == skill.Id;
                var line = new SkillLine { Id = skill.Id, Name = skill.Name, AbilityName = FullAbilityName(skill.AbilityScore) };
                line.Proficient = a.Gained.Any(Covers);
                line.Expertise = line.Proficient && a.Expertise.Any(Covers);
                line.Modifier = Mod(skill.AbilityScore) + (line.Expertise ? 2 * s.ProficiencyBonus : line.Proficient ? s.ProficiencyBonus : Half(skill.AbilityScore)) + checks;
                s.Skills.Add(line);
            }

            s.Initiative = Mod("ability.dex") + Half("ability.dex") + checks;
            bool alert = s.Effects.Any(x => ItemEffect.Lists(x.Effect.Checks, "skill.perception"));
            s.PassivePerception = (alert ? 5 : 0) + D20.Passive(s.Skills.Find(x => x.Id == "skill.perception")?.Modifier ?? Mod("ability.wis"));
            if (a.Class != null)
            {
                int con = Mod("ability.con"), perLevel = a.FeatureIds.Sum(f => Exceptions.HitPointsPerLevel.TryGetValue(f, out int hp) ? hp : 0) + s.Effects.Sum(x => x.Effect.HitPointsPerLevel);
                s.HitPoints = Math.Max(1, a.Class.HitDie + con + perLevel);
                for (int level = 2; level <= a.Level; level++)
                    s.HitPoints += Math.Max(1, (d.HitPointRolls != null && d.HitPointRolls.TryGetValue(level, out int roll) ? roll : FixedHitPoints(a.Class.HitDie)) + con) + perLevel;
            }

            s.FeatureIds.UnionWith(a.FeatureIds);
            s.LevelTable = a.Class == null ? null : LevelRow(a.Class.Id, null, a.Level)?.ClassSpecific;
            s.BreathWeapon = a.Features.Select(f => f.Key).OfType<RacialTrait>().Select(t => t.TraitSpecific?.BreathWeapon).FirstOrDefault(b => b != null);
            FillProficiencies(a, s);
            s.SpellAttackBonus = Items(b => b.SpellAttack) + s.Effects.Sum(x => x.Effect.SpellAttack);
            s.SpellDcBonus = Items(b => b.SpellSaveDc);
            FillItems(d, a, s, inventory);
            FillArmor(a, s, Mod, inventory, active);
            // Both need the armor to be settled: the monk wears none, the barbarian no heavy armor.
            var wornGear = s.Items.Where(x => x.Worn && Item(x.Id).Kind == "armor").Select(x => Item(x.Id).Base).ToList();
            if (wornGear.Count == 0) s.Speed += s.LevelTable?.UnarmoredMovement ?? 0;
            if (Has(Exceptions.FastMovement) && wornGear.All(g => g?.ArmorCategory != "Heavy")) s.Speed += 10;
            s.CriticalFrom = Has(Exceptions.SuperiorCritical) ? 18 : Has(Exceptions.ImprovedCritical) ? 19 : 20;
            QuickenSpeed(s);
            FillItemGifts(s, active);
            FillWornEffects(d, s, s.Items.Where(x => x.Worn).Select(x => Item(x.Id)).Where(i => i.Kind == "armor" && i.Magic != null && (!i.NeedsAttunement || inventory?.Attuned?.Contains(i.Id) == true)).ToList(), inventory, working);
            s.InBagsLb = InBags(s, inventory);
            s.CarriedLb -= s.InBagsLb;
            if (s.CarriedLb > s.CapacityLb) s.Warnings.Insert(0, "Carrying " + Number(s.CarriedLb) + " lb, more than the " + s.CapacityLb + " lb your Strength allows");
            FillHands(s, inventory, working);
            FillAttacks(a, s, Mod, inventory);
            FillSpells(a, s, Mod);
            FillFeatures(a, s, Mod);

            s.Personality = TextOr(d.Personality, a, "personality");
            s.Ideals = TextOr(d.Ideals, a, "ideal");
            s.Bonds = TextOr(d.Bonds, a, "bond");
            s.Flaws = TextOr(d.Flaws, a, "flaw");
            return s;
        }

        // ---------- Abilities ----------
        static int? BaseScore(CharacterDraft d, string id) => d.BaseScores != null && d.BaseScores.TryGetValue(id, out int v) ? v : (int?)null;

        static int RacialBonus(Analysis a, string id) => a.Bonuses.Concat(PickedBonuses(a)).Where(b => b.AbilityScore == id).Sum(b => b.Bonus);

        /// <summary>From the picks as they are, because spell counts need them before Check has run.</summary>
        static IEnumerable<AbilityBonus> PickedBonuses(Analysis a) => a.Nodes.Where(n => n.Slot.Kind == "ability" && !n.Increase && a.Picks.ContainsKey(n.Slot.Key))
            .SelectMany(n => n.Entries.Where(e => e.Bonus != null && a.Picks[n.Slot.Key].Contains(e.Key)).Select(e => e.Bonus));

        /// <summary>Base and racial bonus.</summary>
        static int? StartScore(CharacterDraft d, Analysis a, string id) => BaseScore(d, id) is int v
            ? (int)Math.Max(1, Math.Min(BuilderNumbers.ScoreCap, (long)v + RacialBonus(a, id))) : (int?)null;

        /// <summary>Points from Ability Score Improvements, from the picks as they are.</summary>
        static int Raised(Analysis a, string id) => a.Nodes.Where(n => n.Increase && a.Picks.ContainsKey(n.Slot.Key)).Sum(n => a.Picks[n.Slot.Key].Count(k => k == id));

        static int? TotalScore(CharacterDraft d, Analysis a, string id)
        {
            if (!(StartScore(d, a, id) is int score)) return null;
            score = Math.Min(BuilderNumbers.ScoreCap, score + Raised(a, id));
            foreach (var gift in Exceptions.ScoreGifts)
                if (a.FeatureIds.Contains(gift.Key) && gift.Value.abilities.Contains(id)) score = Math.Min(gift.Value.cap, score + gift.Value.points);
            return score;
        }

        static int Modifier(int? score) => score is int s ? D20.AbilityModifier(s) : 0;

        bool HasSave(Analysis a, string abilityId) => (a.Class != null && Safe(a.Class.SavingThrows).Contains(abilityId))
            || a.Gained.Any(id => Data.Find(id) is Proficiency p && KindOf(p) == "save" && p.Reference == abilityId);

        // ---------- Proficiencies ----------
        void FillProficiencies(Analysis a, CharacterSheet s)
        {
            var all = a.Gained.Select(id => Data.Find(id) as Proficiency).Where(p => p != null).ToList();
            foreach (var p in all)
            {
                string kind = KindOf(p);
                if (kind == "tool") s.ToolProficiencies.Add(p.Name + (a.Expertise.Contains(p.Id) ? " (expertise)" : ""));
                if (kind != "armor" && kind != "weapon") continue;
                // "Simple weapons" makes "Daggers" superfluous.
                var gear = GearOf(p);
                if (all.Any(o => o != p && KindOf(o) == kind && gear.IsProperSubsetOf(GearOf(o)))) continue;
                (kind == "armor" ? s.ArmorProficiencies : s.WeaponProficiencies).Add(p.Name);
            }
            foreach (var id in a.Gained)
                if (Data.Find(id) is Language l) s.Languages.Add(l.Name);
                else if (id.IndexOf('.') < 0) s.Languages.Add(id); // Druidic, Thieves' Cant
        }

        // ---------- Items ----------
        void FillItems(CharacterDraft d, Analysis a, CharacterSheet s, CharacterInventory inventory)
        {
            void Add(string id, long quantity)
            {
                var line = s.Items.Find(i => i.Id == id);
                if (Item(id) == null || quantity <= 0 && line == null) return;
                if (line == null) s.Items.Add(line = new ItemLine { Id = id, Name = Item(id).Name });
                line.Quantity = (int)Math.Max(0, Math.Min(int.MaxValue, line.Quantity + quantity));
                if (line.Quantity == 0) { s.Items.Remove(line); return; }
                line.WeightLb = PieceWeight(id) * line.Quantity;
            }
            if (d.EquipmentMode == EquipmentMode.Package)
            {
                foreach (var i in Safe(a.Class?.StartingEquipment)) Add(i.Equipment, i.Quantity);
                foreach (var i in Safe(a.Background?.StartingEquipment)) Add(i.Equipment, i.Quantity);
                foreach (var n in a.Nodes.Where(n => n.Slot.Kind == "equipment"))
                    foreach (var leaf in n.Picked.SelectMany(e => e.Leaves)) Add(leaf.Id, leaf.Count);
                var gold = a.Background?.StartingGold;
                if (gold != null && Array.IndexOf(Coins, gold.Unit) >= 0) s.Copper = gold.ToCopper();
            }
            else
            {
                foreach (var p in d.Purchases ?? new Dictionary<string, int>())
                    if (Data.Find(p.Key) is Gear g && IsForSale(g)) Add(p.Key, (long)p.Value * Math.Max(1, g.BundleSize ?? 1));
                s.Copper = CopperLeft(d);
            }
            if (inventory != null)
            {
                foreach (var change in inventory.Changes ?? new Dictionary<string, int>()) Add(change.Key, change.Value);
                s.Copper = Math.Max(0, s.Copper + inventory.Copper);
                foreach (var item in s.Items)
                {
                    item.PutAway = inventory.PutAway?.Contains(item.Id) == true && Item(item.Id).IsWeapon;
                    item.Attuned = inventory.Attuned?.Contains(item.Id) == true;
                    item.Worn = inventory.Wearing?.Contains(item.Id) == true;
                }
            }
            s.CarriedLb = s.Items.Sum(i => Data.Find(i.Id) is Gear g && g.Category == "mounts-and-vehicles" ? 0 : i.WeightLb ?? 0);
            s.CapacityLb = s.Abilities.Find(x => x.Id == "ability.str")?.Score * BuilderNumbers.CarryPerStrength;
        }

        // ---------- Armor Class ----------
        /// <summary>Wear whatever gives the highest Armor Class: armor or none, with or without a shield.</summary>
        void FillArmor(Analysis a, CharacterSheet s, Func<string, int> mod, CharacterInventory inventory, List<ItemInfo> active)
        {
            var armors = new List<ItemInfo>();
            ItemInfo shield = null;
            // A magic bonus counts once the armor is attuned to, if it asks for that.
            int Magic(ItemInfo i) => i.Magic?.Bonuses == null || i.NeedsAttunement && inventory?.Attuned?.Contains(i.Id) != true ? 0 : i.Magic.Bonuses.ArmorClass;
            int ShieldBonus(ItemInfo i) => (i.Base.ArmorClass.Bonus ?? 0) + Magic(i);
            bool dressed = inventory?.Dressed == true;
            bool Trained(ItemInfo i) => a.GearProficiency.Contains(i.Base.Id) || i.Is("item.elven-chain");
            foreach (var item in s.Items)
            {
                var info = Item(item.Id);
                if (info.Kind != "armor" || info.Base?.ArmorClass == null) continue;
                var g = info.Base;
                if (dressed)
                {
                    // Worn by the player's own choice, trained or not.
                    if (item.Id != (IsShield(g) ? inventory.ShieldId : inventory.ArmorId)) continue;
                    if (IsShield(g)) shield = info;
                    else armors.Add(info);
                    if (Trained(info)) continue;
                    s.Untrained = s.Untrained == null ? info.Name : s.Untrained + " and " + info.Name;
                    continue;
                }
                if (!Trained(info)) s.Warnings.Add("Not proficient with " + info.Name + ": not worn");
                else if (a.Class?.ArmorRestriction != null && !Exceptions.NonMetalArmor.Contains(g.Id)) s.Warnings.Add(info.Name + " not worn: " + a.Class.ArmorRestriction);
                else if (!IsShield(g)) armors.Add(info);
                else if (shield == null || ShieldBonus(info) > ShieldBonus(shield)) shield = info;
            }

            bool bracers = active.Any(i => i.Id == Exceptions.BracersOfDefense);
            int best = int.MinValue;
            ItemInfo wornItem = null;
            bool withShield = false;
            void Try(int ac, string note, ItemInfo armor, bool shieldAllowed)
            {
                if (dressed && (armors.Count > 0 && armor == null || shield != null && !shieldAllowed)) return;
                foreach (bool use in shield != null && shieldAllowed ? new[] { true, false } : new[] { false })
                {
                    if (dressed && shield != null && !use) continue;
                    int total = ac + (use ? ShieldBonus(shield) : 0) + (armor == null && !use && bracers ? 2 : 0);
                    if (total <= best) continue;
                    best = total;
                    wornItem = armor;
                    withShield = use;
                    s.ArmorClassNote = note + (use ? " + " + shield.Name.ToLowerInvariant() + " " + ShieldBonus(shield) : "") + (armor == null && !use && bracers ? " + Bracers of Defense 2" : "");
                }
            }

            int dex = mod("ability.dex");
            if (active.Any(i => i.Id == Exceptions.RobeOfTheArchmagi)) Try(15 + dex, "Robe of the Archmagi 15 + Dex " + Plainly(dex), null, true);
            foreach (var id in a.FeatureIds)
                if (Exceptions.Unarmored.TryGetValue(id, out var f))
                    Try(f.Base + f.AbilityIds.Sum(mod), f.Label + string.Concat(f.AbilityIds.Select(x => " + " + ShortAbilityName(x) + " " + Plainly(mod(x)))), null, f.ShieldAllowed);
            Try(10 + dex, "Unarmored 10 + Dex " + Plainly(dex), null, true);
            bool defense = HasStyle(a, Exceptions.Defense);
            bool Loud(ItemInfo i) => i.Base.StealthDisadvantage == true && !i.Is(Exceptions.MithralArmor);
            foreach (var item in armors.OrderBy(i => Loud(i) ? 1 : 0))
            {
                var g = item.Base;
                int magic = Magic(item);
                bool addDex = g.ArmorClass.AddDexterity == true;
                int bonus = !addDex ? 0 : Math.Min(dex, g.ArmorClass.MaxDexterityBonus ?? int.MaxValue);
                Try((g.ArmorClass.Base ?? 10) + bonus + magic + (defense ? 1 : 0), item.Name + " " + ((g.ArmorClass.Base ?? 10) + magic)
                    + (addDex ? " + Dex " + Plainly(bonus) : ""), item, true);
            }
            s.ArmorClass = best;
            var worn = wornItem?.Base;
            if (worn != null && defense) s.ArmorClassNote += " + Defense 1";
            foreach (var i in active)
                if (i.Magic.Bonuses?.ArmorClass > 0)
                {
                    s.ArmorClass += i.Magic.Bonuses.ArmorClass;
                    s.ArmorClassNote += " + " + i.Name + " " + i.Magic.Bonuses.ArmorClass;
                }

            foreach (var item in s.Items)
                if (Item(item.Id).Kind == "armor") item.Worn = item.Id == wornItem?.Id || withShield && item.Id == shield.Id;
            // What the armor itself gives, resistance for example.
            foreach (var i in new[] { wornItem, withShield ? shield : null })
                if (i?.Magic != null && (!i.NeedsAttunement || inventory?.Attuned?.Contains(i.Id) == true)) FillItemGifts(s, new List<ItemInfo> { i });
            if (worn != null)
            {
                if (Loud(wornItem))
                {
                    s.Warnings.Add("Disadvantage on Stealth (" + worn.Name + ")");
                    var stealth = s.Skills.Find(x => x.Id == "skill.stealth");
                    if (stealth != null) stealth.Disadvantage = worn.Name;
                }
                int need = wornItem.Is(Exceptions.MithralArmor) ? 0 : worn.StrengthMinimum ?? 0;
                if (s.Effects.Any(x => x.Effect.NoArmorSlowdown)) need = 0;
                if (s.Abilities.Find(x => x.Id == "ability.str")?.Score < need && a.Race?.HeavyArmorSpeedPenalty != false)
                {
                    s.Speed = Math.Max(0, s.Speed - 10);
                    s.Warnings.Add("Speed −10: Strength " + need + " needed for " + worn.Name);
                }
            }
            if (s.Untrained != null)
                s.Warnings.Add("Not proficient with " + s.Untrained + ": disadvantage on checks, saves and attacks with Strength and Dexterity" + (CastsAt(a.Class, a.Level) || a.RacialSpells.Count > 0 ? ", and no spells" : ""));
            if (withShield)
            {
                var weapons = s.Items.Where(i => !i.PutAway).Select(i => Item(i.Id)).Where(i => i.IsWeapon).Select(i => i.Base).ToList();
                if (weapons.Count > 0 && weapons.All(g => g.HasProperty("property.two-handed")))
                    s.Warnings.Add("The shield cannot be used with a two-handed weapon (" + string.Join(", ", weapons.Select(g => g.Name)) + "): Armor Class " + (best - ShieldBonus(shield)) + " without it");
            }
        }

        /// <summary>For "Dex 3" and "Dex −1".</summary>
        static string Plainly(int n) => n < 0 ? "−" + -n : n.ToString();

        static bool HasStyle(Analysis a, string style) => a.FeatureIds.Any(f => f.EndsWith(style, StringComparison.Ordinal));

        // ---------- Hands ----------
        void FillHands(CharacterSheet s, CharacterInventory inventory, List<string> working)
        {
            s.ShieldArm = s.Items.Find(i => i.Worn && IsShield(i.Id))?.Id;
            if (inventory != null && s.ShieldArm != null && Safe(working).Contains(s.ShieldArm)) s.ShieldArm = null; // an animated shield hovers
            foreach (var id in Safe(inventory?.Held))
            {
                var item = s.Items.Find(i => i.Id == id);
                if (item == null || item.PutAway || Item(id)?.IsWeapon != true || s.InHand.Count(x => x == id) >= item.Quantity) continue;
                bool both = Item(id).Base.HasProperty("property.two-handed");
                if (s.InHand.Count > 0 && (both || s.ShieldArm != null || s.InHand.Count > 1 || Item(s.InHand[0]).Base.HasProperty("property.two-handed"))) continue;
                s.InHand.Add(id);
            }
        }

        // ---------- Attacks ----------
        void FillAttacks(Analysis a, CharacterSheet s, Func<string, int> mod, CharacterInventory inventory)
        {
            int str = mod("ability.str"), dex = mod("ability.dex"), bestOfBoth = Math.Max(str, dex);
            bool small = a.Race?.Size == "Small";
            // Martial arts work without armor and shield only.
            var martialArts = a.FeatureIds.Contains(Exceptions.MartialArts) && !s.Items.Any(i => i.Worn && Item(i.Id).Kind == "armor")
                ? LevelRow(a.Class.Id, null, a.Level)?.ClassSpecific?.MartialArts : null;
            var heavy = new List<string>();

            foreach (var item in s.Items)
            {
                var info = Item(item.Id);
                if (item.PutAway || !info.IsWeapon) continue;
                var g = info.Base;
                bool wakes = info.Magic != null && (!info.NeedsAttunement || inventory?.Attuned?.Contains(info.Id) == true);
                var bonuses = wakes ? info.Magic.Bonuses : null;
                bool sun = wakes && info.Is(Exceptions.SunBlade), finesse = sun || g.HasProperty("property.finesse");
                string damageType = sun ? "damage.radiant" : g.Damage?.TypeId;
                bool ranged = g.WeaponRange == "Ranged", twoHanded = g.HasProperty("property.two-handed");
                bool monk = martialArts != null && g.HasProperty("property.monk");
                int ability = monk || finesse ? bestOfBoth : ranged ? dex : str;
                bool proficient = a.GearProficiency.Contains(g.Id) || s.Effects.Any(x => ItemEffect.Lists(x.Effect.Weapons, g.Id)) || sun && a.GearProficiency.Contains("gear.shortsword");
                int gift = s.Effects.Where(x => ItemEffect.Lists(x.Effect.Weapons, g.Id)).Sum(x => x.Effect.WeaponDamage);
                // Oil of sharpness: +3, beside the bonus of the weapon itself.
                bool oiled = inventory?.Oiled == item.Id && s.Effects.Any(x => x.ItemId == Oil);
                int hitBonus = (bonuses?.Attack ?? 0) + (oiled ? 3 : 0), harm = (bonuses?.Damage ?? 0) + (oiled ? 3 : 0) + gift;
                // Monk weapons may use the Martial Arts die once it is the larger one.
                string dice = g.Damage?.Dice, largerDie = monk && dice != null && martialArts.DiceValue > DiceText.Parse(dice).Dice.Select(x => x.sides).DefaultIfEmpty(0).Max() ? martialArts.ToString() : null;
                dice = largerDie ?? dice;
                string twoHandedDice = g.TwoHandedDamage == null || largerDie != null && martialArts.DiceValue > DiceText.Parse(g.TwoHandedDamage.Dice).Dice.Select(x => x.sides).DefaultIfEmpty(0).Max() ? null : g.TwoHandedDamage.Dice;
                var note = new List<string>();
                // A shield leaves one hand.
                string blocked = s.ShieldArm == null ? null : twoHanded ? "It takes both hands" : g.AmmunitionId != null ? "It takes a free hand to load" : null;
                if (s.ShieldArm != null) twoHandedDice = null;
                if (blocked != null) note.Add(twoHanded ? "Not with a shield: needs both hands" : "Not with a shield: needs a hand to load");
                if (small && g.HasProperty("property.heavy"))
                {
                    note.Add("Disadvantage: heavy weapon, Small character");
                    heavy.Add(g.Name);
                }
                if (twoHandedDice != null) note.Add(DamageText(twoHandedDice, ability + harm, null) + " two-handed");
                if (g.ThrownRangeFt != null) note.Add("Thrown " + Range(g.ThrownRangeFt));
                else if (g.RangeFt != null) note.Add("Range " + Range(g.RangeFt));
                if (g.HasProperty("property.reach")) note.Add("Reach");
                if (twoHanded) note.Add("Two-handed");
                if (g.HasProperty("property.loading")) note.Add("Loading");
                var extra = wakes ? Exceptions.ExtraOf(info.Magic.Id, NameOf(damageType)?.ToLowerInvariant()) : null;
                if (extra != null) note.Insert(0, (extra.OnTwenty ? "On a 20" : extra.When ?? "Always") + ": +" + extra.Dice + " " + extra.Type);
                if (info.NeedsAttunement && !wakes) note.Add("Not attuned: no magic");
                bool empty = g.AmmunitionId != null && s.Items.All(i => i.Id != g.AmmunitionId);
                if (!ranged && !twoHanded && HasStyle(a, Exceptions.Dueling)) note.Add("Dueling: +2 damage in one hand with no other weapon");
                if (!ranged && (twoHanded || g.TwoHandedDamage != null) && HasStyle(a, Exceptions.GreatWeapon)) note.Add("Great Weapon Fighting: reroll 1s and 2s with two hands");
                if (oiled) note.Add("Oil of Sharpness: +3");
                if (Safe(g.Special).Count > 0) note.Add("Special rules");
                // Magic ammunition has a line of its own beside the plain one.
                var ammunition = g.AmmunitionId == null ? new List<ItemInfo>() : s.Items.Select(i => Item(i.Id)).Where(i => i.Magic?.Category == "ammunition" && i.Base.Id == g.AmmunitionId).ToList();
                if (!empty || ammunition.Count == 0) ammunition.Insert(0, null);
                foreach (var shot in ammunition) s.Attacks.Add(new AttackLine
                {
                    Name = info.Name + (shot == null ? "" : ", " + shot.Name), GearId = info.Id, AmmunitionId = shot?.Id ?? g.AmmunitionId, Proficient = proficient,
                    Note = note.Count > 0 || empty && shot == null ? string.Join("; ", empty && shot == null ? note.Concat(new[] { "No ammunition (" + NameOf(g.AmmunitionId) + ")" }) : note) : null,
                    Extra = extra,
                    AttackBonus = hitBonus + (shot?.Magic.Bonuses?.Attack ?? 0) + ability + (proficient ? s.ProficiencyBonus : 0) + (ranged && HasStyle(a, Exceptions.Archery) ? 2 : 0),
                    Damage = g.Damage == null ? "—" : DamageText(dice, ability + harm + (shot?.Magic.Bonuses?.Damage ?? 0), damageType),
                    Dice = dice, TwoHandedDice = twoHandedDice, DamageModifier = ability + harm + (shot?.Magic.Bonuses?.Damage ?? 0),
                    DamageType = NameOf(damageType)?.ToLowerInvariant(),
                    AbilityId = (monk || finesse ? dex > str : ranged) ? "ability.dex" : "ability.str",
                    Melee = !ranged, Weapon = true, Finesse = finesse, TwoHanded = twoHanded, Blocked = blocked,
                    Disadvantage = small && g.HasProperty("property.heavy") ? "heavy weapon, Small character" : Jealousy(s, item.Id),
                });
            }
            if (heavy.Count > 0) s.Warnings.Add("Small: disadvantage on attacks with " + string.Join(", ", heavy));

            int fist = martialArts != null ? bestOfBoth : str;
            bool claws = s.Effects.Any(x => Item(x.ItemId).Is("item.demon-armor"));
            string fistDice = claws ? "1d8" : martialArts?.ToString() ?? "1";
            s.Attacks.Add(new AttackLine
            {
                Name = "Unarmed strike", Proficient = true, AttackBonus = fist + s.ProficiencyBonus + (claws ? 1 : 0),
                Damage = DamageText(fistDice, fist + (claws ? 1 : 0), claws ? "damage.slashing" : "damage.bludgeoning"),
                Dice = fistDice, DamageModifier = fist + (claws ? 1 : 0), DamageType = claws ? "slashing" : "bludgeoning", Melee = true,
                AbilityId = martialArts != null && dex > str ? "ability.dex" : "ability.str",
                Note = martialArts != null ? "Martial Arts: also as a bonus action after an Attack action with it or a monk weapon" : null,
            });
        }

        static string Jealousy(CharacterSheet s, string id) => s.Effects.Find(x => x.Effect.Jealous && x.ItemId != id)?.Name is string axe ? "the curse of the " + axe : null;

        /// <summary>"1d8+3 slashing"; fixed damage is added up ("4 bludgeoning", never below 0).</summary>
        string DamageText(string dice, int modifier, string typeId)
        {
            string text = int.TryParse(dice, out int flat) ? Math.Max(0, flat + modifier).ToString()
                : modifier == 0 ? dice : dice + (modifier < 0 ? "−" + -modifier : "+" + modifier);
            return typeId == null ? text : text + " " + NameOf(typeId)?.ToLowerInvariant();
        }

        // ---------- Spells ----------
        SpellLine Line(string spellId, string note, string ability) =>
            Data.Find(spellId) is Spell s ? new SpellLine { Id = s.Id, Name = s.Name, Level = s.Level, Note = note, AbilityId = ability } : null;

        void FillSpells(Analysis a, CharacterSheet s, Func<string, int> mod)
        {
            foreach (var kv in a.RacialSpells)
            {
                var trait = kv.Value.TraitSpecific;
                var given = trait.Spells.Find(x => x.Spell == kv.Key);
                bool once = Data.Find(kv.Key) is Spell racial && !racial.IsCantrip;
                string source = a.Fixed.TryGetValue(kv.Key, out var from) ? from : a.Race?.Name;
                var line = Line(kv.Key, Join(", ", source, FullAbilityName(trait.SpellcastingAbility), once ? given?.Usage : null), trait.SpellcastingAbility);
                if (once) { line.OncePer = "long-rest"; line.CastLevel = Math.Max(line.Level, given?.CastLevel ?? 0); }
                s.RacialSpells.Add(line);
            }
            foreach (var n in a.Nodes)
                if (n.Slot.Kind == "spell" && n.Slot.Step == BuilderStep.Race)
                    foreach (var leaf in n.Picked.SelectMany(e => e.Leaves))
                        s.RacialSpells.Add(Line(leaf.Id, Join(", ", n.GrantSource, FullAbilityName((Data.Find(n.Owner) as RacialTrait)?.TraitSpecific?.SpellcastingAbility)),
                            (Data.Find(n.Owner) as RacialTrait)?.TraitSpecific?.SpellcastingAbility));

            if (!CastsAt(a.Class, a.Level)) return;
            string ability = a.Class.Spellcasting.SpellcastingAbility;
            int attack = s.ProficiencyBonus + mod(ability) + s.SpellAttackBonus, dc = 8 + s.ProficiencyBonus + mod(ability) + s.SpellDcBonus;
            var block = s.Spellcasting = new SpellcastingBlock
            {
                AbilityName = FullAbilityName(ability), AttackBonus = attack, SaveDc = dc, PactMagic = a.FeatureIds.Contains(Exceptions.PactMagic),
            };
            var row = LevelRow(a.Class.Id, null, a.Level).Spellcasting;
            for (int l = 1; l <= 9; l++) block.Slots[l] = row.Slots(l);
            IEnumerable<SpellLine> Picked(string key) => a.Picks.TryGetValue(SpellsPrefix + key, out var p) ? p.Select(id => Line(id, null, ability)).Where(x => x != null) : Enumerable.Empty<SpellLine>();
            block.Cantrips.AddRange(Picked("cantrips"));
            foreach (var id in a.AlwaysPrepared) block.Spells.Add(Line(id, SubclassLabel(a.Subclass) + ", always prepared", ability));
            block.Spells.AddRange(Picked("known"));
            block.Spells.AddRange(Picked("secrets").Concat(Picked("lore-secrets")).Where(x => x.Level > 0));
            block.Cantrips.AddRange(Picked("secrets").Concat(Picked("lore-secrets")).Concat(Picked("tome")).Where(x => x.Level == 0));
            foreach (var x in Picked("ancient-secrets")) { x.Note = "Rituals from the Book of Shadows"; x.RitualOnly = true; block.Special.Add(x); }
            foreach (var (level, _) in Arcana(s.LevelTable))
                foreach (var x in Picked("arcanum-" + level)) { x.Note = "Mystic Arcanum, once per long rest"; x.OncePer = "long-rest"; x.CastLevel = level; block.Special.Add(x); }
            foreach (int level in new[] { 1, 2 })
                foreach (var x in Picked("mastery-" + level)) { x.Note = "Spell Mastery, at will"; x.AtWill = true; block.Special.Add(x); }
            foreach (var x in Picked("signature")) { x.Note = "Signature Spells, once per rest without a slot"; x.OncePer = "short-rest"; x.CastLevel = 3; block.Special.Add(x); }
            block.Spells.AddRange(Picked("prepared"));
            block.Spellbook.AddRange(Picked("book"));
        }

        // ---------- Features ----------
        void FillFeatures(Analysis a, CharacterSheet s, Func<string, int> mod)
        {
            var ancestry = a.Features.Select(f => f.Key).OfType<RacialTrait>().FirstOrDefault(t => t.TraitSpecific?.DamageType != null)?.TraitSpecific;
            // Of a feature that came again in a better version, only the last; and no rows that only point elsewhere.
            var latest = a.Features.GroupBy(f => FamilyOf(f.Key)).ToDictionary(g => g.Key, g => g.Last().Key);
            foreach (var kv in a.Features)
            {
                var def = kv.Key;
                string family = FamilyOf(def);
                if (latest[family] != def || def is ClassFeature && (Exceptions.IsScoreIncrease(def.Id) || Exceptions.IsPlaceholder(def.Id) && (a.Subclass != null || a.Level > 1))) continue;
                // A chosen option (Fighting Style: Defense) stands in for the feature it belongs to.
                if (a.Features.Any(o => o.Key != def && ParentOf(o.Key) is string parent && FamilyOf(Data.Find(parent)) == family)) continue;
                var line = new FeatureLine { Name = def.Name, Source = kv.Value, RefId = def.Id };
                line.Description.AddRange(Describe(def.Id));
                if (def.Id == Exceptions.DamageResistance && ancestry != null)
                    line.Description.Add("Yours: resistance to " + NameOf(ancestry.DamageType)?.ToLowerInvariant() + " damage.");
                if (def.Id == Exceptions.BreathWeapon && ancestry?.BreathWeapon is BreathWeapon b)
                {
                    var damage = Safe(b.Damage).FirstOrDefault();
                    line.Description.Add("Yours: " + Area(b.AreaOfEffect) + ", " + damage?.DiceAt(a.Level) + " " + NameOf(damage?.DamageType)?.ToLowerInvariant()
                        + ", " + FullAbilityName(b.Dc?.DcType) + " save DC " + (8 + mod(b.Dc?.SourceAbility) + s.ProficiencyBonus) + ".");
                }
                var chosen = a.Nodes.Where(n => n.Owner != null && FamilyOf(Data.Find(n.Owner)) == family).SelectMany(n => n.Picked).Where(e => e.Nested.Count == 0 || e.Leaves.Count > 0)
                    .SelectMany(e => e.Nested.Count > 0 ? e.Leaves.Select(l => DisplayName(Data.Find(l.Id))) : new[] { e.Label }).ToList();
                if (chosen.Count > 0) line.Description.Add("Chosen: " + string.Join(", ", chosen) + ".");
                s.Features.Add(line);
            }
            if (a.Background?.Feature != null)
                s.Features.Add(new FeatureLine
                {
                    Name = a.Background.Feature.Name, Source = a.Background.Name, RefId = a.Background.Id,
                    Description = Plain(Safe(a.Background.Feature.Description)),
                });
        }

        static string ParentOf(Definition def) => (def as ClassFeature)?.Parent ?? (def as RacialTrait)?.Parent;

        static string TextOr(string own, Analysis a, string key) => !string.IsNullOrWhiteSpace(own) ? own
            : string.Join(" ", a.Nodes.Where(n => n.Slot.Key == BackgroundPrefix + key).SelectMany(n => n.Picked).Select(e => e.Label));
    }
}
