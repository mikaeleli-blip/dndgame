using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// A finished character as a stained-glass legend: the class's scene in the brass ring with the abilities around it,
    /// skills and features on the left parchment, spells, attacks and gear on the right, and the name in the sea below.
    /// Everything is placed in units of a 1920x1080 sheet (LegendStage scales it). Styles: Legend.uss.
    /// The wings are in CharacterSheetView.Left, .Right, .Story and .Inventory.
    /// </summary>
    public sealed partial class CharacterSheetView : VisualElement
    {
        const float RingX = 960, RingY = 404, RingRadius = 392;
        const string None = "\u2014";

        public Action Edit, Back, LevelUp, PrepareSpells;

        readonly CharacterRules rules;
        readonly CharacterDraft draft;
        /// <summary>Another one after every change of the gear: see Rebuild.</summary>
        CharacterSheet sheet;
        readonly LegendLook look;
        /// <summary>Of the whole view, except while BuildParts runs: the numbers have their own, which goes with them.</summary>
        LegendArt art;
        readonly LegendStage stage;
        readonly LegendTips tips;
        /// <summary>What stands on the two parchments: the numbers, the character's story, or the gear with the shop.</summary>
        readonly VisualElement numbers = LegendStage.Layer(), story = LegendStage.Layer(), inventory = LegendStage.Layer();
        /// <summary>Always in sight: the abilities on the ring, and the name with hit points and Armor Class.</summary>
        readonly VisualElement circle = LegendStage.Layer(), lower = LegendStage.Layer();
        VisualElement parts;
        readonly List<VisualElement> medals = new List<VisualElement>();
        readonly VisualElement scene, ring, light;
        readonly Button storyButton, inventoryButton;
        Tween turning;
        VisualElement page;
        bool entered;

        public CharacterSheetView(CharacterRules rules, CharacterDraft draft)
        {
            this.rules = rules;
            this.draft = draft;
            session = new CharacterSession(rules, draft, sides => Dice.Next(1, sides + 1)) { Changed = OnPlayed, PrepareSpells = () => PrepareSpells?.Invoke() };
            sheet = session.Sheet;
            look = new LegendLook(draft.ClassId, draft.RaceId);
            this.StretchToParentSize();
            AddToClassList("legend");
            AddToClassList(look.UssClass);
            Motion.Track(this);
            KeyboardFocus.Track(this);

            art = new LegendArt(this);
            scene = Moving(art.Picture(580, 24, 760, 760, look.ClassArt("scene")));
            scene.AddToClassList("scene"); // the picture is square: the style makes it round, the ring covers the edge
            stage = LegendStage.Sheet(art, scene);
            tips = new LegendTips(stage);
            var canvas = stage.Canvas;

            ring = Moving(LegendStage.Layer());
            ring.style.transformOrigin = new TransformOrigin(RingX, RingY);
            ring.Add(art.Picture(410, -36, 1100, 960, look.RaceArt("wreath")));
            ring.Add(art.Picture(410, -36, 1100, 960, "ring"));
            light = Moving(art.Picture(RingX - 404, RingY - 404, 808, 808, "ring_light"));
            light.AddToClassList("ring-light");
            ring.Add(light);
            ring.Add(art.Picture(660, 660, 600, 200, look.ClassArt("object")));
            canvas.Add(ring);

            canvas.Add(numbers);
            page = numbers;
            foreach (var other in new[] { story, inventory })
            {
                canvas.Add(other);
                other.style.display = DisplayStyle.None;
            }
            canvas.Add(circle);
            canvas.Add(stage.Bottom);
            stage.Bottom.Add(lower);
            BuildParts();

            canvas.Add(Plaque("\u2039 Characters", 40, 164, "plaque", () => Back?.Invoke()));
            canvas.Add(Plaque("Edit", 1754, 116, "plaque plaque--gold", () => Edit?.Invoke()));
            if (StoryParts().Count > 0)
            {
                storyButton = Plaque("Story", 1598, 144, "plaque", () => TurnTo(story));
                canvas.Add(storyButton);
            }
            if (session.MaxHitPoints > 0) canvas.Add(Plaque("Rest", StoryParts().Count > 0 ? 1482 : 1638, 106, "plaque", () => Do(null, _ => session.RestCard(), null)));
            if (draft.Complete && sheet.Level < CharacterRules.MaxLevel) canvas.Add(Plaque("Level up", 216, 124, "plaque plaque--gold", () => LevelUp?.Invoke()));
            inventoryButton = Plaque("Inventory", !draft.Complete ? 424 : sheet.Level < CharacterRules.MaxLevel ? 352 : 216, 132, "plaque", () => TurnTo(inventory));
            canvas.Add(inventoryButton);
            if (!draft.Complete) canvas.Add(Text("Draft, not finished", "cap", 216, 33, 200, 20));
            AddTestPage(canvas);
            BuildCardLayer();
            canvas.Add(tips);
            Add(stage);

            RegisterCallback<AttachToPanelEvent>(e => { if (e.target == this) Enter(); });
            light.schedule.Execute(TurnLight).Every(33);
        }

        /// <summary>Everything that shows numbers of the sheet.</summary>
        void BuildParts()
        {
            var whole = art;
            var old = parts;
            parts = new VisualElement { pickingMode = PickingMode.Ignore }; // the pictures come and go with this element
            parts.style.position = Position.Absolute;
            art = new LegendArt(parts);
            foreach (var layer in new[] { numbers, circle, lower }) layer.Clear();
            medals.Clear();
            refresh.Clear();
            // One part that fails must not take the rest of the sheet with it.
            Part(numbers, LeftWing, 58, 130);
            Part(numbers, RightWing, 1450, 130);
            Part(circle, Abilities, 700, 380);
            Part(circle, BuildStatus, 700, 74);
            Part(lower, Lower, 760, 880);
            stage.Canvas.Insert(0, parts); // the new pictures before the old ones go: most are the same
            old?.RemoveFromHierarchy();
            art = whole;
        }

        /// <summary>After a change of the gear, which can touch anything on the sheet.</summary>
        void Rebuild()
        {
            string from = cardFrom?.name;
            tips.WaitForMove();
            sheet = session.Sheet;
            BuildParts();
            ShowInventory();
            RefreshTestPage();
            if (!string.IsNullOrEmpty(from)) cardFrom = page.Q(from) ?? circle.Q(from) ?? lower.Q(from);
        }

        /// <summary>Only in the Unity editor: CharacterSheetView.Test.</summary>
        partial void AddTestPage(VisualElement canvas);
        partial void RefreshTestPage();

        static void Part(VisualElement root, Action<VisualElement> build, float x, float y)
        {
            if (Ui.Try(() => build(root), out var error)) return;
            var note = Text(error, "error", x, y, 400, 120);
            root.Add(note);
        }

        // ---------- Building blocks ----------
        /// <summary>A label at a fixed place on its parent. The text stands in the middle of the height given.</summary>
        static Label Text(string text, string classes, float x, float y, float width, float height)
        {
            var label = Ui.Text(text, classes.Split(' '));
            label.pickingMode = PickingMode.Ignore;
            Place(label, x, y, width, height);
            return label;
        }

        /// <summary>
        /// The same, made smaller when the text is too long for the width. Our own widths set the size; best-fit corrects it
        /// downwards should Unity measure the text wider, and after that it gets an ellipsis. Both also look at the height,
        /// so the box is always at least one line of the font high, around the same middle.
        /// </summary>
        static Label Fitted(string text, string classes, byte[] font, float max, float min, float x, float y, float width, float height)
        {
            float size = LegendText.Fit(font, text, width, max, min), line = Mathf.Ceil(size * LegendText.LineHeight(font)) + 2;
            foreach (var part in (text ?? "").Split('\n').Skip(1)) line += Mathf.Ceil(size * LegendText.LineHeight(font));
            if (line > height) { y -= (line - height) / 2; height = line; }
            var label = Text(text, classes, x, y, width, height);
            Fit(label, font, width, max, min);
            if (size > min) label.style.unityTextAutoSize = new TextAutoSize(TextAutoSizeMode.BestFit, min, size);
            return label;
        }

        static void Fit(Label label, byte[] font, float width, float max, float min)
        {
            label.style.fontSize = LegendText.Fit(font, label.text, width, max, min);
            label.style.overflow = Overflow.Hidden; // the ellipsis needs it
            label.style.textOverflow = TextOverflow.Ellipsis;
        }

        static T Place<T>(T e, float x, float y, float width, float height) where T : VisualElement
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = width;
            e.style.height = height;
            return e;
        }

        static VisualElement Box(string classes, float x, float y, float width, float height)
        {
            var e = Place(new VisualElement { pickingMode = PickingMode.Ignore }, x, y, width, height);
            foreach (var c in classes.Split(' ')) e.AddToClassList(c);
            return e;
        }

        static VisualElement Moving(VisualElement e)
        {
            Motion.Hint(e, UsageHints.DynamicTransform);
            return e;
        }

        Button Plaque(string text, float x, float width, string classes, Action clicked)
        {
            var b = new Button(clicked) { text = text, enableRichText = false };
            b.RemoveFromClassList(Button.ussClassName); // none of the theme's button look
            foreach (var c in classes.Split(' ')) b.AddToClassList(c);
            Place(b, x, 22, width, 42);
            art.Set(b, classes.Contains("gold") ? "plaque_on" : "plaque_btn");
            return b;
        }

        /// <summary>A section title with its rule. The parts after the rule are for the gear's coins and weight.</summary>
        static VisualElement Heading(string text, float x, float y, float width, params VisualElement[] after)
        {
            var row = Box("heading", x, y, width, 46);
            row.Add(Ignored(Ui.Text(text, "heading__text")));
            row.Add(Ignored(Ui.Box("heading__rule")));
            foreach (var e in after) row.Add(e);
            return row;
        }

        static T Ignored<T>(T e) where T : VisualElement
        {
            e.pickingMode = PickingMode.Ignore;
            return e;
        }

        T Tip<T>(T e, string title, string summary, Func<IEnumerable<string>> text = null, string icon = null) where T : VisualElement
        {
            e.pickingMode = PickingMode.Position;
            e.AddManipulator(new LegendTip(tips, new TipText { Title = title, Summary = summary, Text = text, Icon = icon }));
            return e;
        }

        static string Join(string separator, params string[] parts) =>
            string.Join(separator, parts.Where(p => !string.IsNullOrWhiteSpace(p)));

        // ---------- Abilities on the ring ----------
        static readonly float[] Angles = { 214, 180, 146, -34, 0, 34 };

        void Abilities(VisualElement root)
        {
            string main = look.MainAbility(sheet);
            int mainAt = sheet.Abilities.FindIndex(a => a.Id == main);
            for (int i = 0; i < sheet.Abilities.Count && i < Angles.Length; i++)
            {
                bool big = i == mainAt;
                float angle = Angles[i], radius = RingRadius;
                // The large medallion needs room: the one below or above it moves a little, and in the middle of a side it
                // moves inwards, away from the text.
                if (mainAt % 3 == 0 && i == mainAt) angle += i < 3 ? -1 : 1;
                if (mainAt % 3 == 0 && i == mainAt + 1) angle += i < 3 ? -2 : 2;
                if (big && i % 3 == 1) radius = 374;
                float x = RingX + radius * Mathf.Cos(angle * Mathf.Deg2Rad), y = RingY + radius * Mathf.Sin(angle * Mathf.Deg2Rad);
                var medal = Medal(sheet.Abilities[i], big, Mathf.Round(x), Mathf.Round(y));
                medals.Add(medal);
                root.Add(medal);
            }
        }

        VisualElement Medal(AbilityLine a, bool big, float x, float y)
        {
            float size = big ? 256 : 184, c = size / 2;
            var medal = Moving(Box(big ? "medal medal--main" : "medal", x - c, y - c, size, size));
            var glow = art.Picture(-size * 0.1f, -size * 0.1f, size * 1.2f, size * 1.2f, "glow");
            glow.AddToClassList("medal__glow");
            medal.Add(glow);
            medal.Add(art.Picture(0, 0, size, size, look.ClassArt(big ? "prime" : "round")));
            string name = a.FullName ?? a.Name;
            medal.Add(Text(name, "medal__name", c - 90, c - (big ? 68 : 50), 180, big ? 24 : 20));
            medal.Add(Text(a.Score.HasValue ? Ui.Signed(a.Modifier) : None, "medal__modifier", c - 90, c - (big ? 76 : 52), 180, big ? 140 : 96));
            medal.Add(Text(a.Score?.ToString() ?? None, "medal__score", c - 90, c + (big ? 31 : 20), 180, 24));
            var save = Box(a.SaveProficient ? "save save--on" : "save", c - 58, c + (big ? 64 : 46), 116, 42);
            art.Set(save, a.SaveProficient ? "plaque_on" : "plaque");
            save.Add(Ignored(Ui.Text("Save", "save__word")));
            save.Add(Ignored(Ui.Text(Ui.Signed(a.Save), "save__value")));
            Act(save, name + " save " + Ui.Signed(a.Save), a.SaveProficient ? "Proficient" : "Not proficient", null, RollHint, adv => session.Save(a, adv));
            medal.Add(save);
            string score = !a.Score.HasValue ? "No score yet"
                : "Score " + a.Score + (a.RacialBonus != 0 || a.Raised > 0 || a.FromItems != 0 ? " (" + Join(", ", a.Base.ToString(), a.RacialBonus != 0 ? Ui.Signed(a.RacialBonus) + " race" : null, a.Raised > 0 ? Ui.Signed(a.Raised) + " levels" : null, a.FromItems != 0 ? Ui.Signed(a.FromItems) + " magic items" : null) + ")" : "") + ", modifier " + Ui.Signed(a.Modifier);
            return Act(medal, name, score + "\nSaving throw " + Ui.Signed(a.Save) + (a.SaveProficient ? ", proficient" : ""), () => rules.Describe(a.Id), RollHint, adv => session.Check(a, adv));
        }

        // ---------- Name, hit points, Armor Class ----------
        void Lower(VisualElement root)
        {
            HitPoints(root);
            ArmorClass(root);

            string name = string.IsNullOrWhiteSpace(sheet.Name) ? "Unnamed" : sheet.Name.Trim();
            // Letters that hang below the line would touch the text under the name: smaller, and a little higher.
            bool hangs = name.IndexOfAny("gjpqyQJ,;()\u00fe".ToCharArray()) >= 0;
            root.Add(Fitted(name, "name", LegendText.Black, hangs ? 128 : 158, 40, 460, hangs ? 767 : 774, 1000, 218));
            Lineage(root);

            var row = Box("facts", 460, 990, 1000, 60);
            var initiative = Fact(row, Ui.Signed(sheet.Initiative), "Initiative");
            Act(initiative, "Initiative " + Ui.Signed(sheet.Initiative), "Dexterity check for the order in a fight", null, RollHint, adv => session.Initiative(adv));
            var speed = Fact(row, session.Speed + " ft", sheet.Movement.Find(m => m.Split(' ').Length > 1 && char.IsDigit(m.Split(' ')[1][0])) is string way ? "Speed, " + way.Split(' ')[0] : "Speed");
            Tip(speed, "Speed " + sheet.Speed + " ft", Join("\n", sheet.Movement.Concat(sheet.Senses).Select(m => char.ToUpperInvariant(m[0]) + m.Substring(1)).ToArray()));
            refresh.Add(() => ((Label)speed[0]).text = session.Speed + " ft");
            Fact(row, Ui.Signed(sheet.ProficiencyBonus), "Proficiency");
            Fact(row, sheet.PassivePerception.ToString(), "Passive Perception");
            Fact(row, string.IsNullOrEmpty(sheet.Size) ? None : sheet.Size, "Size");
            root.Add(row);
        }

        void Lineage(VisualElement root)
        {
            string type = string.IsNullOrEmpty(sheet.Subclass) ? sheet.Class : sheet.Class + " (" + sheet.Subclass + ")";
            var parts = new[] { Join(", ", Join(" ", sheet.Race, type), "level " + sheet.Level), sheet.Background, sheet.Alignment }
                .Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            float gaps = 45 * (parts.Count - 1);
            float size = LegendText.Fit(LegendText.Line, string.Concat(parts), 1000 - gaps, 30, 16);
            var row = Box("lineage", 460, 946, 1000, 40);
            for (int i = 0; i < parts.Count; i++)
            {
                if (i > 0) row.Add(Ignored(Ui.Box("lineage__gem")));
                var label = Ignored(Ui.Text(parts[i], "lineage__text"));
                label.style.fontSize = size;
                row.Add(label);
            }
            root.Add(row);
        }

        static VisualElement Fact(VisualElement row, string value, string name)
        {
            var box = Ignored(Ui.Box("fact"));
            box.Add(Ignored(Ui.Text(value, "fact__value")));
            box.Add(Ignored(Ui.Text(name, "fact__name")));
            row.Add(box);
            return box;
        }

        void HitPoints(VisualElement root)
        {
            int max = session.MaxHitPoints; // the most there can be now: exhaustion may halve it
            var gem = Box("gem", 26, 822, 252, 252);
            // One petal for each of seven points; the ring for all other numbers.
            var rose = max == 7 ? art.Picture(0, 0, 252, 252, "rose") : null;
            var ringed = Box("gem__ring", 0, 0, 252, 252);
            ringed.Add(art.Picture(0, 0, 252, 252, "rose_ring"));
            var arc = Place(new RadialArc { pickingMode = PickingMode.Ignore }, 30, 30, 192, 192); // channel of the picture: radius 69 to 96
            arc.AddToClassList("hp-arc");
            ringed.Add(arc);
            ringed.Add(art.Picture(0, 0, 252, 252, "rose_ring_glass"));
            gem.Add(ringed);
            if (rose != null) gem.Add(rose);
            var number = Fitted(max > 0 ? max.ToString() : None, "gem__number", LegendText.Black, 120, 40, 72, 26, 108, 176);
            gem.Add(number);
            root.Add(max > 0 ? Act(gem, "Hit points", null, null, "Click for damage, healing and death saves", _ => session.HitPointCard()) : Tip(gem, "Hit points", "Choose a class first"));
            var state = Text("", "lower__title", 290, 891, 200, 50);
            var left = Text("", "lower__line", 290, 933, 200, 24);
            var third = Text("", "lower__line", 290, 957, 200, 24);
            root.Add(state);
            root.Add(left);
            root.Add(third);

            void Update()
            {
                int now = session.HitPoints;
                max = session.MaxHitPoints;
                var play = session.Play;
                number.text = max > 0 ? now.ToString() : None;
                if (rose != null) rose.style.opacity = now == max ? 1 : 0;
                ringed.style.opacity = rose != null && now == max ? 0 : 1;
                arc.EnableInClassList("hp-arc--low", now * 3 <= max);
                arc.SetValue(max > 0 ? now / (float)max : 0);
                state.text = play.Dead ? "Dead" : !session.Down ? "Hit points" : play.Stable ? "Stable" : "Dying";
                bool dying = session.Down && !play.Dead && !play.Stable;
                left.text = dying ? "Saves " + play.DeathSuccesses + " of 3" : now + " of " + max + " left" + (play.TemporaryHitPoints > 0 ? ", +" + play.TemporaryHitPoints + " temp" : "");
                third.text = dying ? "Failures " + play.DeathFailures + " of 3" : sheet.HitDie > 0 ? "Hit dice " + session.HitDiceLeft + " of " + sheet.Level + ", d" + sheet.HitDie : "Hit die " + None;
            }
            refresh.Add(Update);
            Update();

            if (sheet.Warnings.Count == 0) return;
            string title = sheet.Warnings.Count == 1 ? "1 notice" : sheet.Warnings.Count + " notices";
            var notice = Tip(Box("plaque plaque--gold plaque--notice", 286, 992, 132, 42), title, null, () => sheet.Warnings);
            art.Set(notice, "plaque_on");
            var mark = Ignored(Ui.Box("plaque__icon"));
            art.Set(mark, "notice");
            notice.Add(mark);
            notice.Add(Ignored(Ui.Text(title, "plaque__text")));
            root.Add(notice);
        }

        void ArmorClass(VisualElement root)
        {
            var gem = Box("gem", 1654, 832, 230, 246);
            gem.Add(art.Picture(0, 0, 230, 246, "shield"));
            gem.Add(Fitted(sheet.ArmorClass.ToString(), "gem__number", LegendText.Black, 128, 40, 45, 18, 140, 176));
            var lines = ArmorLines();
            root.Add(Tip(gem, "Armor Class " + sheet.ArmorClass, string.Join(" ", lines), () => sheet.Defenses.Concat(sheet.Warnings)));
            root.Add(Text("Armor Class", "lower__title lower--right", 1464, 891, 170, 50));
            for (int i = 0; i < lines.Count && i < 5; i++) root.Add(Fitted(lines[i], "lower__line lower--right", LegendText.Body, 19, 15, 1454, 933 + i * 24, 180, 24));
        }

        /// <summary>"Unarmored 10 + Dex 3" → "Unarmored 10", "+ Dexterity 3".</summary>
        List<string> ArmorLines()
        {
            var lines = (sheet.ArmorClassNote ?? "").Split(new[] { " + " }, StringSplitOptions.RemoveEmptyEntries).ToList();
            for (int i = 1; i < lines.Count; i++)
            {
                foreach (var a in sheet.Abilities)
                    if (a.FullName?.Length > 3 && lines[i].StartsWith(a.FullName.Substring(0, 3) + " ", StringComparison.Ordinal)) lines[i] = a.FullName + lines[i].Substring(3);
                lines[i] = "+ " + lines[i];
            }
            return lines;
        }

        // ---------- Motion ----------
        void Enter()
        {
            if (entered) return; // F7 brings the same view back: no second entrance
            entered = true;
            Settle(scene, 0.5f, 0, 0.96f, Ease.OutCubic);
            Settle(ring, 0.5f, 0.05f, 0.97f, Ease.OutCubic);
            for (int i = 0; i < medals.Count; i++) Settle(medals[i], 0.4f, 0.25f + i * 0.06f, 0.8f, Ease.OutBack);
            Motion.Enter(numbers, 0.45f, 0.15f, 0);
        }

        /// <summary>Fade in and grow to full size.</summary>
        static void Settle(VisualElement e, float seconds, float delay, float from, Func<float, float> ease) =>
            Tween.Run(e, seconds, t =>
            {
                e.style.opacity = Mathf.Clamp01(t);
                float size = Mathf.LerpUnclamped(from, 1, t);
                e.style.scale = new Scale(new Vector2(size, size));
            }, null, ease, delay);

        // The inner light of the brass wanders round the ring once a minute.
        void TurnLight()
        {
            if (!Motion.Reduced) light.style.rotate = new Rotate(Time.realtimeSinceStartup * 6 % 360);
        }

        // ---------- The other side of the page ----------
        /// <summary>For Esc: closes the open tip, or turns back from the story. False when there was nothing to close.</summary>
        public bool CloseOverlay()
        {
            if (tips.Pinned) { tips.Hide(); return true; }
            if (card != null) { CloseCard(); return true; }
            if (page == numbers) return false;
            TurnTo(numbers);
            return true;
        }

        /// <summary>Another page, or back to the numbers from the one that is open.</summary>
        void TurnTo(VisualElement next)
        {
            if (turning != null && turning.Running) return;
            tips.Hide();
            CloseCard();
            VisualElement from = page, to = page == next ? numbers : next;
            page = to;
            if (storyButton != null) storyButton.text = to == story ? "\u2039 Numbers" : "Story";
            inventoryButton.text = to == inventory ? "\u2039 Numbers" : "Inventory";
            if (to == story && story.childCount == 0) Part(story, Story, 58, 130);
            if (to == inventory && inventory.childCount == 0) Part(inventory, Inventory, 58, 130);
            turning = Tween.Run(from, 0.12f, t => from.style.opacity = 1 - t, () =>
            {
                from.style.display = DisplayStyle.None;
                from.style.opacity = 1;
                to.style.display = DisplayStyle.Flex;
                turning = Motion.Enter(to, 0.25f, 0, 10);
            });
        }
    }
}
