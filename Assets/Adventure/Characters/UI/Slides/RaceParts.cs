using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>Pieces that the Race, Abilities, Background and Bio slides share. Styles: LegendSlidesA.uss.</summary>
    internal static class RaceParts
    {
        /// <summary>The page lies this much left of its text, so that the edge of a plate is not cut off.</summary>
        public const float Edge = 6;

        /// <summary>The scrolling page for text at x, 'width' wide.</summary>
        public static Rect Page(float x, float width) => new Rect(x - Edge, 70, width + 34, 824);

        // ---------- Text ----------
        /// <summary>A line at a fixed place, centred on the height given. The fonts have tall lines, so the element may be higher.</summary>
        public static Label Line(VisualElement parent, string text, string ussClass, float x, float y, float width, float height, float size)
        {
            float need = Mathf.Ceil(size * 1.5f);
            if (need > height)
            {
                y -= (need - height) / 2;
                height = need;
            }
            var label = LegendFrame.Place(Ui.Text(text, ussClass), x, y, width, height);
            label.pickingMode = PickingMode.Ignore;
            label.style.fontSize = size;
            parent.Add(label);
            return label;
        }

        /// <summary>"Choose your race" and the giant name under it.</summary>
        public static void Title(VisualElement glass, string kicker, string title, float top, float largest)
        {
            Line(glass, kicker, "kicker", 48, 88, 640, 40, 34);
            Line(glass, title, "big-title", 41, top, 640, largest, LegendText.Fit(LegendText.Black, title, 545, largest, 30));
        }

        /// <summary>A wrapping text on the glass.</summary>
        public static Label Words(VisualElement glass, string text, float x, float y, float width, float height)
        {
            var label = LegendFrame.Place(Ui.Text(text, "glass-text"), x, y, width, height);
            label.pickingMode = PickingMode.Ignore;
            glass.Add(label);
            return label;
        }

        public static string And(IEnumerable<string> words)
        {
            var list = words.ToList();
            return list.Count < 2 ? string.Concat(list) : string.Join(", ", list.Take(list.Count - 1)) + " and " + list[list.Count - 1];
        }

        /// <summary>"Int" for "ability.int" (the compendium has "INT").</summary>
        public static string Short(Compendium data, string abilityId)
        {
            string name = data.Find(abilityId)?.Name ?? "";
            return name.Length == 0 ? name : name.Substring(0, 1).ToUpperInvariant() + name.Substring(1).ToLowerInvariant();
        }

        // ---------- Pictures ----------
        /// <summary>"race.half-elf" → "half_elf", as the pictures are named.</summary>
        public static string ArtName(string id) => id.Substring(id.IndexOf('.') + 1).Replace('-', '_');

        /// <summary>A square picture cut round; a ring drawn over it hides the edge.</summary>
        public static VisualElement Round(LegendArt art, float centerX, float centerY, float size, string name, string fallback = null)
        {
            var e = art.Picture(centerX - size / 2, centerY - size / 2, size, size, name, fallback);
            e.AddToClassList("round-picture");
            return e;
        }

        /// <summary>The brass ring, and the wreath of a race around it, at a scale of the sheet's size.</summary>
        public static void Ring(VisualElement glass, LegendArt art, float centerX, float centerY, float scale, string raceId)
        {
            float x = centerX - 550 * scale, y = centerY - 440 * scale, w = 1100 * scale, h = 960 * scale;
            if (raceId != null) glass.Add(art.Picture(x, y, w, h, "wreath_" + ArtName(raceId), "wreath_human"));
            glass.Add(art.Picture(x, y, w, h, "ring"));
        }

        /// <summary>The coloured part of something chosen, in the class's colour, over the brass of its own picture.</summary>
        public static void Glass(LegendKit kit, VisualElement parent, string name, string ussClass)
        {
            var glass = kit.Box(parent, "class-glass", ussClass);
            kit.Art.Set(glass, name);
        }

        // ---------- Plates ----------
        /// <summary>A plate that shows a tick and the class's glass when chosen.</summary>
        public static Button Plate(LegendKit kit, VisualElement parent, string name, string text, string note, float width, bool on, Action click)
        {
            var plate = kit.Press(parent, name, click, "pick-plate");
            plate.style.width = width;
            plate.EnableInClassList("pick-plate--on", on);
            kit.Art.Set(plate, on ? "skill_on" : "skill");
            if (on)
            {
                Glass(kit, plate, "skill_on_glass", "pick-plate__glass");
                plate.Add(kit.Art.Picture(18, 15, 27, 27, "tick"));
            }
            float left = on ? 50 : 29, noteWidth = string.IsNullOrEmpty(note) ? 0 : LegendText.Width(LegendText.Body, note, 16.5f) + 8;
            float room = width - left - 24, size = LegendText.Fit(LegendText.Heading, text, room - noteWidth, 21.5f, 16);
            if (noteWidth > 0 && LegendText.Width(LegendText.Heading, text, size) > room - noteWidth)
            {
                noteWidth = 0; // the name comes first
                size = LegendText.Fit(LegendText.Heading, text, room, 21.5f, 15);
            }
            var label = Line(plate, text, "pick-plate__name", left, 12, room - noteWidth + 4, 33, size);
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            if (noteWidth > 0) Line(plate, note, "pick-plate__note", width - 28 - noteWidth, 13, noteWidth, 32, 16.5f);
            return plate;
        }

        /// <summary>
        /// One plate for every pick of the slot, with its name or "Choose"; a click opens the picker beside the page.
        /// With a caption the plates say below what they are for.
        /// </summary>
        public static void Picks(LegendKit kit, VisualElement parent, ChoiceSlot slot, float width, string caption, RacePicker picker, BuilderContext context)
        {
            int left = slot.Options.Count(o => o.Blocked == null && !slot.Selected.Contains(o.Key));
            for (int i = 0; i < slot.Choose; i++)
            {
                int index = i;
                var option = i < slot.Selected.Count ? slot.Options.Find(o => o.Key == slot.Selected[index]) : null;
                bool on = i < slot.Selected.Count;
                var box = kit.Box(parent, "picks__one");
                string name = "s:pick:" + slot.Key + ":" + i;
                Button plate = null;
                plate = Plate(kit, box, name, on ? Label(slot, option?.Label ?? SlideUi.Name(context.Rules.Data, slot.Selected[i])) : "Choose",
                    on ? caption == null ? option?.Group : null : caption == null ? left + " left" : null, width, on, () => picker.Toggle(slot, index, plate));
                if (on && option?.RefId != null) kit.Tip(plate, option.RefId, true);
                if (caption != null) kit.Text(box, caption, "cap", "picks__caption").style.width = width - 8;
            }
        }

        /// <summary>"Draconic Ancestry (Black)" and "Fighting Style: Archery" under their own heading are "Black" and "Archery".</summary>
        public static string Label(ChoiceSlot slot, string label)
        {
            label = label ?? "";
            if (slot.Title == null || !label.StartsWith(slot.Title, StringComparison.OrdinalIgnoreCase)) return label;
            string rest = label.Substring(slot.Title.Length);
            if (rest.StartsWith(": ", StringComparison.Ordinal)) return rest.Substring(2);
            return rest.StartsWith(" (", StringComparison.Ordinal) && rest.EndsWith(")", StringComparison.Ordinal) ? rest.Substring(2, rest.Length - 3) : label;
        }

        // ---------- What a race gives ----------
        /// <summary>"+2 Dexterity  +1 Intelligence from High Elf" in big numbers. 'always' names the race too.</summary>
        public static void Bonuses(LegendKit kit, VisualElement parent, Compendium data, Race race, Subrace subrace, bool always)
        {
            var parts = new List<(string number, string name, string from)>();
            void Add(IEnumerable<AbilityBonus> bonuses, string from)
            {
                foreach (var b in bonuses) parts.Add((Ui.Signed(b.Bonus), SlideUi.AbilityName(data, b.AbilityScore), from));
            }
            Add(race.AbilityBonuses, always ? race.Name : null);
            if (subrace != null) Add(subrace.AbilityBonuses, subrace.Name);
            if (parts.Count == 0) return;
            if (parts.Count >= data.Abilities.Count && parts.All(p => p.number == parts[0].number))
                parts = new List<(string, string, string)> { (parts[0].number, "to every ability", always ? race.Name : null) };
            var row = kit.Box(parent, "bonuses");
            foreach (var (number, name, from) in parts)
            {
                var one = kit.Box(row, "bonus");
                var big = kit.Text(one, number, "bonus__number");
                big.EnableInClassList("bonus__number--small", parts.Count > 2);
                kit.Text(one, name + (from == null ? "" : "\nfrom " + from), "bonus__name");
            }
        }

        // ---------- Rows of pictures that may be longer than their place ----------
        /// <summary>A place on the glass that scrolls sideways, with the wheel too. It keeps its position in 'store'.</summary>
        public static ScrollView Sideways(VisualElement glass, float x, float y, float width, float height, float content, float start, Action<float> store)
        {
            var view = new ScrollView(ScrollViewMode.Horizontal) { verticalScrollerVisibility = ScrollerVisibility.Hidden };
            view.AddToClassList("sideways");
            LegendFrame.Place(view, x, y, width, height);
            var inner = new VisualElement { pickingMode = PickingMode.Ignore };
            inner.style.width = content;
            inner.style.height = height - 14;
            inner.style.flexShrink = 0;
            view.Add(inner);
            glass.Add(view);
            view.RegisterCallback<WheelEvent>(e =>
            {
                view.scrollOffset = new Vector2(view.scrollOffset.x + (Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y) ? e.delta.x : e.delta.y) * Ui.WheelStep, 0);
                e.StopPropagation();
            }, TrickleDown.TrickleDown);
            bool ready = start <= 0;
            view.horizontalScroller.valueChanged += v => { if (ready) store(v); };
            // As soon as the sizes are known, so that it is not seen jumping; and once more, since that event may not come.
            void Restore()
            {
                if (ready || !(inner.layout.width > 0) || !(view.contentViewport.layout.width > 0)) return;
                view.horizontalScroller.highValue = Mathf.Max(0, content - view.contentViewport.layout.width);
                view.scrollOffset = new Vector2(start, 0);
            }
            inner.RegisterCallback<GeometryChangedEvent>(_ => Restore());
            view.schedule.Execute(() => { Restore(); ready = true; }).StartingIn(50);
            view.contentContainer.RegisterCallback<FocusInEvent>(e => { if (KeyboardFocus.Active && e.target is VisualElement v) view.ScrollTo(v); });
            return view;
        }

        /// <summary>The scroll position kept, or one that shows the chosen picture when that would be out of sight.</summary>
        public static float InSight(float scroll, float room, int chosen, float first, float pitch)
        {
            float left = first + chosen * pitch;
            return chosen < 0 || left >= scroll && left + pitch <= scroll + room ? scroll : Mathf.Max(0, left - (room - pitch) / 2);
        }

        /// <summary>Keep an upright list's position over a rebuild, without the one frame at the top.</summary>
        public static void KeepScroll(ScrollView view, float start, Action<float> store)
        {
            SlideUi.KeepScroll(view, start, store);
            SlideUi.ScrollToFocus(view);
            if (start <= 0) return;
            bool done = false;
            view.contentContainer.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                float room = view.contentViewport.layout.height, all = view.contentContainer.layout.height;
                if (done || !(room > 0) || !(all > 0)) return;
                done = true;
                view.verticalScroller.highValue = Mathf.Max(0, all - room);
                view.scrollOffset = new Vector2(0, start);
            });
        }
    }
}
