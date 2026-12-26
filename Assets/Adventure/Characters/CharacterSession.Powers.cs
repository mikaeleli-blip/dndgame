using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Adventure.Data;

namespace Adventure.Characters
{
    // Magic items that do more than cast a spell: their powers, what is switched on, and what they add to the rolls.
    public sealed partial class CharacterSession
    {
        IEnumerable<ActiveEffect> Effects => Sheet.Effects;
        static ItemPower[] PowersOf(ItemInfo i) => i.Magic != null && ItemPower.Of.TryGetValue(i.Magic.Id, out var p) ? p : Array.Empty<ItemPower>();
        static string PoolOf(ItemInfo i) => PowersOf(i).Select(p => p.Pool).FirstOrDefault(p => p != null);
        int PoolLeft(ItemInfo i) => (Bag.Charges != null && Bag.Charges.TryGetValue(i.Id, out int n) ? n : int.TryParse(PoolOf(i), out int all) ? all : 1) - UsedOf(i.Id);
        int DoneToday(string key) => Bag.Today != null && Bag.Today.TryGetValue(key, out int n) ? n : 0;
        int RestsLeft(string id) => Bag.Resting != null && Bag.Resting.TryGetValue(id, out int n) ? n : 0;
        bool IsWorking(string id) => Play.Potions?.Contains(id) == true;

        // ---------- What the items add to a roll ----------
        void MagicHelps(D20Throw roll, Rolls kind, string abilityId, string skillId = null, bool initiative = false)
        {
            foreach (var x in Effects)
            {
                var e = x.Effect;
                bool Hits(string ids) => ItemEffect.Lists(ids, abilityId) || ItemEffect.Lists(ids, skillId) || initiative && ItemEffect.Lists(ids, "initiative");
                if (kind == Rolls.Check && Hits(e.Checks) || kind == Rolls.Save && Hits(e.Saves)) Bend(roll, true, x.Name);
                if (kind == Rolls.Check && Hits(e.BadChecks) || kind == Rolls.Save && Hits(e.BadSaves)) Bend(roll, false, x.Name);
                if (!e.Bless || kind == Rolls.Check) continue;
                int more = Face(4);
                roll.Modifier += more;
                roll.Reasons.Add(x.Name + ": +" + more + " (1d4)");
            }
        }

        IEnumerable<string> MagicCheckNotes(string skillId) => Effects.Where(x => x.Effect.CheckNote?.StartsWith(skillId + ": ", StringComparison.Ordinal) == true).Select(x => x.Name + x.Effect.CheckNote.Substring(skillId.Length));
        IEnumerable<string> MagicSaveNotes() => Effects.Where(x => x.Effect.SaveNote != null).Select(x => x.Name + ": " + x.Effect.SaveNote);

        /// <summary>"This property can't be used again until the next dawn": one die of the roll again.</summary>
        CardAction Luck(D20Throw roll, Func<RollCard> show)
        {
            var blade = Sheet.Items.Find(i => rules.Item(i.Id).Is("item.luck-blade") && i.Attuned && DoneToday(i.Id + "|luck") == 0);
            return blade == null ? null : new CardAction { Label = "Luck Blade: roll again", Run = _ => Do(() =>
            {
                Change(i => i.Today[blade.Id + "|luck"] = 1);
                int face = Face(20);
                if (roll.TwoDice && roll.Second < roll.First) roll.Second = face;
                else roll.First = face;
                roll.Reasons.Add("Luck Blade: a " + face + " now");
                return show();
            }) };
        }

        /// <summary>The items' part of an attack that hit. 'again' shows the card anew after something was added.</summary>
        void MagicHits(RollCard card, AttackLine a, List<DiceThrow> damage, HashSet<string> used, Func<string, RollCard> again)
        {
            foreach (var item in new[] { a.GearId, a.AmmunitionId }.Select(id => rules.Item(id)).Where(i => i?.Magic != null && AllAwake(i)))
            {
                if (ItemPower.HitNotes.TryGetValue(item.Magic.Id, out var x) && (!x.onTwenty || card.D20.Kept == 20)) card.Notes.Add(x.note);
                if (!ItemPower.OnHit.TryGetValue(item.Magic.Id, out var powers)) continue;
                foreach (var p in powers)
                {
                    if (used.Contains(p.Label)) { if (p.Save != null) card.Notes.Add(p.Label + ": " + p.Save + ". " + p.Text); continue; }
                    if (p.Cost > ChargesLeft(item) || p.PerDay > 0 && DoneToday(item.Id + "|" + p.Label) >= p.PerDay) continue;
                    for (int n = p.Cost; n <= Math.Max(p.Cost, Math.Min(p.Most, ChargesLeft(item))); n++)
                    {
                        int spend = n;
                        card.Actions.Add(new CardAction { Label = p.Label + (p.Cost > 0 ? " (" + n + ")" : ""), Run = _ => Do(() =>
                        {
                            used.Add(p.Label);
                            string left = SpendCharges(item, spend);
                            if (p.PerDay > 0) Change(i => i.Today[item.Id + "|" + p.Label] = DoneToday(item.Id + "|" + p.Label) + 1);
                            if (p.Dice != null) damage.Add(Roll(Times(p.Dice, spend), 0, p.Kind + ", " + p.Label.ToLowerInvariant()));
                            return again(left);
                        }) });
                    }
                }
            }
        }

        /// <summary>"2d10" for three charges → "6d10".</summary>
        static string Times(string dice, int times)
        {
            int d = dice.IndexOf('d');
            return times <= 1 || d < 0 ? dice : int.Parse(dice.Substring(0, d)) * times + dice.Substring(d);
        }

        /// <summary>Growth, Diminution, and the damage of the sword of life stealing.</summary>
        void Resize(List<DiceThrow> damage, List<string> notes)
        {
            foreach (var x in Effects.Where(x => x.Effect.Growth != 0 && damage.Count > 0))
                if (x.Effect.Growth > 0) damage.Add(Roll("1d4", 0, "more damage, " + x.Name));
                else
                {
                    int less = Math.Min(Face(4), Math.Max(0, damage[0].Total - 1));
                    damage[0].Text.Flat -= less;
                    notes.Add(x.Name + ": " + less + " less damage");
                }
        }

        /// <summary>An attack or a spell ends it. Inside a Do. Returns what to say, or null.</summary>
        string Appear()
        {
            var ending = Effects.Where(x => x.Effect.Invisible).Select(x => x.ItemId).ToList();
            if (ending.Count == 0) return null;
            foreach (var id in ending) StopWorking(id);
            return "You are visible again.";
        }
        bool Hidden => Effects.Any(x => x.Effect.Invisible);

        // ---------- Switching on and off ----------
        void StartWorking(string id)
        {
            if (!IsWorking(id)) Play.Potions = (Play.Potions ?? new List<string>()).Concat(new[] { id }).ToList();
            if (CharacterRules.ToggleOf(rules.Item(id))?.Effect.Invisible == true && !Play.Conditions.Contains("condition.invisible")) Play.Conditions.Add("condition.invisible");
            Reckon();
        }

        void StopWorking(string id)
        {
            Play.Potions = Play.Potions?.Where(x => x != id).ToList();
            if (CharacterRules.ToggleOf(rules.Item(id))?.Effect.Invisible == true) Play.Conditions.Remove("condition.invisible");
            Reckon();
        }

        /// <summary>What was dropped, taken off or is no longer attuned stops.</summary>
        void StopWhatIsGone()
        {
            if (Play.Potions == null) return;
            foreach (var id in Play.Potions.Where(x => rules.Item(x) is ItemInfo i && i.Kind != "potion" && (Has(x) == 0 || !Awake(i) || CharacterRules.ToggleOf(i)?.Worn == true && ItemOf(x)?.Worn != true)).ToList()) StopWorking(id);
        }

        public RollCard Switch(string id, bool on)
        {
            var item = rules.Item(id);
            var t = CharacterRules.ToggleOf(item);
            if (Has(id) == 0 || t?.On == null || IsWorking(id) == on || !Awake(item)) return null;
            if (Helpless is string helpless) return Refuse(item.Name, "You cannot act", helpless);
            if (on && t.Worn && ItemOf(id)?.Worn != true) return Refuse(item.Name, rules.IsShield(id) ? "Hold it first" : "Wear it first");
            if (on && t.Daily && DoneToday(id + "|on") > 0) return Refuse(item.Name, "Already used today", "Back after a long rest.");
            return Do(() =>
            {
                var before = Sheet;
                if (on)
                {
                    StartWorking(id);
                    if (t.Daily) Change(i => i.Today[id + "|on"] = 1);
                }
                else StopWorking(id);
                var card = new RollCard { Title = item.Name, Headline = on ? t.Effect.Invisible ? "Invisible" : "It works" : "Ended" };
                if (before.Speed != Sheet.Speed) card.Notes.Add("Speed " + before.Speed + " to " + Sheet.Speed + " ft.");
                card.Notes.AddRange(Differences(before));
                if (on && t.Note != null) card.Notes.Add(t.Note);
                if (on && t.Effect.Invisible) card.Notes.Add("Until you attack or cast a spell.");
                return card;
            });
        }

        // ---------- Powers ----------
        void PowerActions(RollCard card, ItemInfo item)
        {
            if (!AllAwake(item)) return;
            void Act(string label, Func<int, RollCard> run, bool main = false) => card.Actions.Add(new CardAction { Label = label, Main = main, Run = run });
            var toggle = CharacterRules.ToggleOf(item);
            if (toggle?.On != null) Act(IsWorking(item.Id) ? toggle.Off : toggle.On, _ => Switch(item.Id, !IsWorking(item.Id)), true);
            foreach (var p in PowersOf(item))
                Act(p.Label + (p.Cost > 0 ? " (" + p.Cost + (p.Most > p.Cost ? "–" + p.Most : "") + ")" : ""), _ => Invoke(item.Id, p), p.Gone);
            if (PoolOf(item) != null) card.Notes.Add(PoolLeft(item) + " left.");
            if (RestsLeft(item.Id) > 0) card.Notes.Add("It works again after " + Count(RestsLeft(item.Id), "long rest") + ".");
            if (rules.KindOfArmor(item, Play.Inventory) is string kind) card.Notes.Add("Resistance to " + kind + " damage.");
            if (CharacterRules.IsBag(item.Id)) card.Notes.Add("It takes " + Sheet.InBagsLb.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " lb off what you carry. Getting something out of it takes an action.");
        }

        /// <param name="charges">Null: ask, when more charges do more.</param>
        public RollCard Invoke(string id, ItemPower p, int? charges = null)
        {
            var item = rules.Item(id);
            if (Has(id) == 0 || !AllAwake(item) || Array.IndexOf(PowersOf(item), p) < 0) return null;
            if (Helpless is string helpless && !p.Heals) return Refuse(item.Name, "You cannot act", helpless);
            string key = id + "|" + p.Label;
            if (p.Cost > ChargesLeft(item)) return NoCharges(item);
            if (p.PerDay > 0 && DoneToday(key) >= p.PerDay) return Refuse(item.Name, "Already used today", "Back after a long rest.");
            if (RestsLeft(id) > 0) return Refuse(item.Name, "Not yet", "It works again after " + Count(RestsLeft(id), "long rest") + ".");
            if (p.Heals && Down) return Refuse(item.Name, "Not at 0 hit points");
            int top = Math.Min(p.Most, ChargesLeft(item));
            if (charges == null && top > p.Cost)
            {
                var ask = new RollCard { Title = p.Label, Subtitle = item.Name + ". " + ChargesLeft(item) + " charges left. How many?", Quiet = true };
                for (int n = p.Cost; n <= top; n++)
                {
                    int spend = n;
                    ask.Actions.Add(new CardAction { Label = Count(n, "charge") + (p.Dice == null ? "" : ", " + Times(p.Dice, n)), Main = n == p.Cost, Run = _ => Invoke(id, p, spend) });
                }
                return ask;
            }
            if (id == "item.pearl-of-power") return Pearl(item, key);
            int used = Math.Max(p.Cost, Math.Min(charges ?? p.Cost, Math.Max(p.Cost, top)));
            return Do(() =>
            {
                int left = ChargesLeft(item);
                string fate = SpendCharges(item, used);
                bool second = item.Is("item.ring-of-x-ray-vision") && DoneToday(key) > 0;
                if (p.PerDay > 0 || item.Is("item.ring-of-x-ray-vision")) Change(i => i.Today[key] = DoneToday(key) + 1);
                if (p.Days > 0) Change(i => i.Resting[id] = p.Days);
                if (p.Gone) Change(i => Add(i, id, -1));
                if (p.Pool != null)
                {
                    Change(i => i.Used[id] = UsedOf(id) + 1);
                    if (PoolLeft(item) > 0) fate = PoolLeft(item) + " left.";
                    else { Change(i => Add(i, id, -1)); fate = "That was the last one. The " + One(id) + " is used up."; }
                }
                if (p.Table) return FromTable(item, p, fate);

                var dice = new List<DiceThrow>();
                if (p.Dice != null) dice.Add(Roll(Times(p.Dice, used), p.Dexterity ? Mod("ability.dex") : 0, p.Kind));
                void Finish(RollCard card)
                {
                    if (card.D20 != null) Critical(card, dice);
                    else card.Dice.AddRange(dice);
                    card.Headline = card.Headline ?? p.Head;
                    if (p.Save != null) card.Notes.Insert(0, p.Save + (p.Half ? ": half damage on a success" : ": no effect on a success"));
                    if (p.Text != null) card.Notes.Add(p.Text);
                    if (p.Reaction) card.Notes.Add("As a reaction.");
                    if (fate != null) card.Notes.Add(fate);
                }
                string subtitle = item.Name + (used > 0 ? ", " + Count(used, "charge") : "");
                if (p.ToHit != null || p.Dexterity && p.Dice == null)
                {
                    var roll = Throw("to hit", p.ToHit ?? Mod("ability.dex") + Sheet.ProficiencyBonus);
                    Hinder(roll, Rolls.Attack, "ability.dex");
                    var hit = D20Card(p.Label, subtitle, roll, Finish);
                    if (Appear() is string seen) hit.Notes.Add(seen);
                    return hit;
                }
                var plain = new RollCard { Title = p.Label, Subtitle = subtitle };
                Finish(plain);
                if (p.Heals) { Regain(dice[0].Total); plain.Subtitle = HitPointLine(); }
                if (second) plain.Notes.Insert(0, "Again before a long rest: DC 15 Constitution save, or a level of exhaustion.");
                if (second) plain.Actions.Add(new CardAction { Label = "Roll the save", Main = true, Run = _ => SaveOr("ability.con", 15, item.Name, "One level of exhaustion", () => Exhaust(1)) });
                if (item.Is("item.horn-of-blasting") && Face(100) <= 20) Explode(plain, item);
                if (p.Label == "Break the staff") Retribution(plain, item, left);
                if (item.Is("item.dust-of-sneezing-and-choking")) plain.Actions.Add(new CardAction { Label = "Your own save", Main = true, Run = _ => SaveOr("ability.con", 15, item.Name, "Incapacitated", () => AddCondition("condition.incapacitated")) });
                if (item.Is("item.rod-of-lordly-might") && p.Dice != null && Play.HitPointsLost > 0) plain.Actions.Add(new CardAction { Label = "Regain half", Main = true, Run = _ => Heal(dice[0].Total / 2) });
                return plain;
            });
        }

        /// <summary>A save of the character against something of its own.</summary>
        RollCard SaveOr(string abilityId, int dc, string title, string bad, Func<RollCard> fails)
        {
            var a = Sheet.Abilities.Find(x => x.Id == abilityId);
            var roll = Throw("save", a.Save);
            Hinder(roll, Rolls.Save, abilityId);
            MagicHelps(roll, Rolls.Save, abilityId);
            return D20Card(title, a.FullName + " save, DC " + dc, roll, card =>
            {
                bool good = card.D20.Total >= dc;
                card.Headline = good ? "Resisted" : bad;
                card.Bad = !good;
                if (!good) card.Actions.Add(new CardAction { Label = "It happens", Main = true, Run = _ => fails() });
            });
        }

        void Explode(RollCard card, ItemInfo item)
        {
            var fire = Roll("10d6", 0, "fire damage to you");
            Change(i => Add(i, item.Id, -1));
            card.Dice.Add(fire);
            card.Notes.Insert(0, "The horn explodes and is destroyed!");
            card.Actions.Add(new CardAction { Label = "Take the damage", Main = true, Run = _ => Damage(fire.Total) });
        }

        void Retribution(RollCard card, ItemInfo item, int charges)
        {
            Change(i => Add(i, item.Id, -1));
            bool away = Face(100) <= 50;
            card.Headline = away ? "You are gone to another plane" : "You are in the blast";
            card.Bad = true;
            card.Notes.Insert(0, "It had " + Count(charges, "charge") + ": " + 8 * charges + ", " + 6 * charges + " and " + 4 * charges + " force damage by distance.");
            if (!away && charges > 0) card.Actions.Add(new CardAction { Label = "Take " + 16 * charges, Main = true, Run = _ => Damage(16 * charges) });
        }

        RollCard Pearl(ItemInfo item, string key)
        {
            var spent = Enumerable.Range(1, 9).Where(l => Slots(l) > SlotsLeft(l)).ToList();
            if (spent.Count == 0) return Refuse(item.Name, "No slot is used up");
            var ask = new RollCard { Title = item.Name, Subtitle = "Which slot? Up to 3rd level", Quiet = true };
            foreach (int l in spent.Where(l => l <= 3))
                ask.Actions.Add(new CardAction { Label = "Level " + l, Main = true, Run = _ => Do(() =>
                {
                    Change(i => i.Today[key] = 1);
                    Play.SlotsSpent[l] = Math.Max(0, Slots(l) - SlotsLeft(l) - 1);
                    return new RollCard { Title = item.Name, Headline = "A level " + l + " slot is back" };
                }) });
            return ask.Actions.Count > 0 ? ask : Refuse(item.Name, "Only slots up to 3rd level come back");
        }

        // ---------- Tables ----------
        /// <summary>The rows "01-05 | text" of the first table in the description. A deck has no numbers: every row is one card.</summary>
        public static List<(int from, int to, string text)> TableOf(MagicItem m, out int sides)
        {
            var rows = new List<(int, int, string)>();
            sides = 0;
            foreach (var line in m.Description.SelectMany(d => d.Split('\n')).Where(d => d.StartsWith("|", StringComparison.Ordinal)))
            {
                var cells = line.Trim('|', ' ').Split('|').Select(c => c.Trim()).ToArray();
                if (cells.Length < 2 || cells[0].StartsWith("--", StringComparison.Ordinal)) continue;
                var head = Regex.Match(cells[0], @"^d(\d+)$");
                if (head.Success) { if (sides > 0) break; sides = int.Parse(head.Groups[1].Value); continue; }
                if (sides == 0)
                {
                    if (cells[0] != "Playing Card") rows.Add((rows.Count + 1, rows.Count + 1, cells[0] + ": " + cells[1].TrimEnd('*')));
                    continue;
                }
                // Two rows of the source ended up in one cell: "… happened. 16-20 You cast gust of wind."
                var parts = Regex.Split(cells[0] + " " + string.Join(": ", cells.Skip(1)), @"(?<=^|[.\)] )(\d{1,3}(?:-\d{2,3})?) (?=[A-Z0-9])");
                for (int i = 1; i + 1 < parts.Length; i += 2)
                {
                    var ends = parts[i].Split('-').Select(int.Parse).ToArray();
                    rows.Add((ends[0], ends.Length > 1 ? ends[1] : ends[0], parts[i + 1].Trim()));
                }
            }
            if (sides == 0) sides = rows.Count;
            return rows;
        }

        RollCard FromTable(ItemInfo item, ItemPower p, string fate)
        {
            var rows = TableOf(item.Magic, out int sides);
            int face = Face(sides);
            string text = rows.Find(r => r.from <= face && face <= r.to).text ?? "Nothing happens.";
            var card = new RollCard { Title = item.Name, Subtitle = "d" + sides + ": " + face };
            if (text.Length <= 60) card.Headline = text.TrimEnd('.');
            else card.Notes.Add(text);
            if (p.Text != null) card.Notes.Add(p.Text);
            if (fate != null) card.Notes.Add(fate);
            var cast = Regex.Match(text, @"^You cast ([a-z ]+?)(?: on |\.|$)");
            if (cast.Success && data.Spells.FirstOrDefault(s => s.Name.Equals(cast.Groups[1].Value, StringComparison.OrdinalIgnoreCase)) is Spell spell)
                card.Actions.Add(new CardAction { Label = "Cast " + spell.Name, Main = true, Run = _ => Do(() =>
                {
                    string ended = spell.Concentration ? Concentrate(spell) : null;
                    var line = new SpellLine { Id = spell.Id, Name = spell.Name, Level = spell.Level, AbilityId = CastingAbility, SaveDc = 15, FromItem = true };
                    return SpellCard(line, spell, spell.Level, "From " + item.Name, null, ended, 1);
                }) });
            return card;
        }

        // ---------- Potions with an effect of their own ----------
        /// <summary>Oil of sharpness asks for a weapon; potions of poison hurt.</summary>
        RollCard SpecialPotion(ItemInfo item)
        {
            if (item.Is("item.oil-of-sharpness"))
            {
                var ask = new RollCard { Title = item.Name, Subtitle = "On which weapon?", Quiet = true };
                foreach (var w in Sheet.Items.Where(i => rules.Item(i.Id) is ItemInfo x && x.IsWeapon && x.Base.AmmunitionId == null && (x.Base.Damage?.TypeId == "damage.slashing" || x.Base.Damage?.TypeId == "damage.piercing")))
                    ask.Actions.Add(new CardAction { Label = w.Name, Main = true, Run = _ => Do(() =>
                    {
                        Change(i => { Add(i, item.Id, -1); i.Oiled = w.Id; });
                        StartWorking(item.Id);
                        return new RollCard { Title = item.Name, Headline = "+3 to attack and damage", Subtitle = w.Name + ", for 1 hour", Notes = { LeftOver(item.Id) } };
                    }) });
                return ask.Actions.Count > 0 ? ask : Refuse(item.Name, "No slashing or piercing weapon");
            }
            if (!item.Is("item.potion-of-poison")) return null;
            return Do(() =>
            {
                var poison = Roll("3d6", 0, "poison damage");
                Change(i => Add(i, item.Id, -1));
                var card = new RollCard { Title = item.Name, Headline = "It is poison!", Bad = true, Dice = { poison }, Notes = { "DC 13 Constitution save, or poisoned: 3d6 again at the start of each turn, 1d6 less after each save.", LeftOver(item.Id) } };
                card.Actions.Add(new CardAction { Label = "Take the damage", Main = true, Run = _ => Damage(poison.Total) });
                card.Actions.Add(new CardAction { Label = "Roll the save", Stays = true, Run = _ => SaveOr("ability.con", 13, item.Name, "Poisoned", () => AddCondition(Poisoned)) });
                return card;
            });
        }

        /// <summary>"Works like the spell Gaseous Form", for potions and oils.</summary>
        IEnumerable<string> LikeSpells(ItemInfo item) => (item.Magic.SpellEffectIds ?? new List<string>()).Select(data.Find).OfType<Spell>().Select(s => "It works like the spell " + s.Name + ".");
    }
}
