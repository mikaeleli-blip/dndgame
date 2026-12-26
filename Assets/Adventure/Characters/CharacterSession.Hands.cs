using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;

namespace Adventure.Characters
{
    // Two hands: a shield takes one, a two-handed weapon both when it attacks. Attacking draws the weapon.
    public sealed partial class CharacterSession
    {
        bool IsTwoHanded(string id) => rules.Item(id)?.Base?.HasProperty("property.two-handed") == true;
        bool IsLightMelee(string id) => rules.Item(id)?.Base is Gear g && g.HasProperty("property.light") && g.WeaponRange != "Ranged";
        bool InHand(string id) => Sheet.InHand.Contains(id);
        /// <summary>No hand for the gestures of a spell. A two-handed weapon can be held in one hand for a moment.</summary>
        bool HandsFull => Sheet.InHand.Count + (Sheet.ShieldArm == null ? 0 : 1) >= 2;

        RollCard ShieldInTheWay(string title, string why)
        {
            var card = Refuse(title, why, "Your " + One(Sheet.ShieldArm) + " is on your arm. Taking it off takes an action.");
            card.Actions.Add(new CardAction { Label = "Take off the shield", Main = true, Run = _ => Wear(Sheet.ShieldArm, false) });
            return card;
        }

        /// <summary>Weapons to have in the hands, the main one first. Inside a Do. Returns what to say about it, or null.</summary>
        string Draw(string id, bool otherHand = false)
        {
            var before = Sheet.InHand.ToList();
            Change(i =>
            {
                i.PutAway.RemoveAll(x => x == id);
                i.Held = otherHand ? new List<string> { before[0], id }
                    : before.Count > 1 && !IsTwoHanded(id) ? new List<string> { id, before[1] } : new List<string> { id };
            });
            var away = before.ToList();
            foreach (var x in Sheet.InHand) away.Remove(x);
            string drawn = "You draw the " + One(id);
            return away.Count == 0 ? drawn + "." : drawn + " and put the " + string.Join(" and the ", away.Select(One)) + " away. Only one of these is free in a turn.";
        }

        /// <summary>Take a weapon in the main hand, or a second one in the other hand.</summary>
        public RollCard Hold(string id, bool otherHand = false)
        {
            if (Has(id) == 0 || !rules.Item(id).IsWeapon) return null;
            string name = rules.Item(id).Name;
            if (Helpless is string helpless) return Refuse(name, "You cannot act", helpless);
            if (otherHand)
            {
                if (Sheet.ShieldArm != null) return ShieldInTheWay(name, "No free hand");
                if (IsTwoHanded(id)) return Refuse(name, "It takes both hands");
                if (Sheet.InHand.Count == 0) otherHand = false;
                else if (IsTwoHanded(Sheet.InHand[0])) return Refuse(name, "No free hand", "The " + One(Sheet.InHand[0]) + " takes both.");
                else if (Has(id) <= (Sheet.InHand[0] == id ? 1 : 0)) return Refuse(name, "You have only one");
            }
            return Do(() =>
            {
                string note = Draw(id, otherHand);
                var card = new RollCard { Title = name, Headline = otherHand ? "In your other hand" : "In your hand", Notes = { note } };
                if (otherHand && Sheet.InHand.All(IsLightMelee)) card.Notes.Add("Two light weapons: after an attack with one, a bonus action attacks with the other.");
                return card;
            });
        }

        void HandActions(RollCard card, ItemLine item)
        {
            void Act(string label, Func<int, RollCard> run, bool main = false) => card.Actions.Add(new CardAction { Label = label, Main = main, Run = run });
            string id = item.Id;
            if (!InHand(id)) Act("Take in hand", _ => Hold(id), true);
            if (CanHoldSecond(id)) Act("Hold in other hand", _ => Hold(id, true));
            if (item.PutAway) Act("Ready", _ => Ready(id, true));
            else Act("Put away", _ => Ready(id, false));
        }

        bool CanHoldSecond(string id) => Sheet.ShieldArm == null && Sheet.InHand.Count == 1 && !IsTwoHanded(id) && !IsTwoHanded(Sheet.InHand[0]) && Has(id) > (Sheet.InHand[0] == id ? 1 : 0);

        // ---------- Two-weapon fighting ----------
        /// <summary>After an attack with a light melee weapon: the bonus action with the other one, or drawing one.</summary>
        void OtherHand(RollCard card, AttackLine a)
        {
            if (a.OtherHand || !a.Melee || !a.Weapon || !IsLightMelee(a.GearId) || Sheet.ShieldArm != null) return;
            if (Sheet.InHand.Count == 2)
            {
                string other = Sheet.InHand[Sheet.InHand[0] == a.GearId ? 1 : 0];
                if (IsLightMelee(other) && Sheet.Attacks.Find(x => x.GearId == other) is AttackLine line)
                    card.Actions.Add(new CardAction { Label = "Other hand: " + One(other), Run = _ => Strike(InOtherHand(line), null) });
            }
            else if (Sheet.Items.Find(i => IsLightMelee(i.Id) && !i.PutAway && CanHoldSecond(i.Id)) is ItemLine second)
                card.Actions.Add(new CardAction { Label = "Draw " + One(second.Id) + " too", Run = _ => Hold(second.Id, true) });
        }

        /// <summary>The ability modifier is not added to the damage, unless it is negative or the fighting style allows it.</summary>
        AttackLine InOtherHand(AttackLine a)
        {
            var line = a.Copy();
            line.OtherHand = true;
            line.TwoHandedDice = null;
            if (!HasStyle("two-weapon-fighting")) line.DamageModifier -= Math.Max(0, Mod(a.AbilityId));
            return line;
        }

        bool HasStyle(string style) => Sheet.FeatureIds.Any(f => f.EndsWith("fighting-style-" + style, StringComparison.Ordinal));
    }
}
