using System;
using System.Collections.Generic;
using System.Linq;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The six abilities as medallions on the brass ring. For the standard array and dice the values lie as tokens in the
    /// ring: click a token and a medallion, in either order, or drag one there. Two medallions trade places the same way.
    /// Point buy and Custom have − and + at each medallion. Method, dice and advice are on the parchment.
    /// </summary>
    internal sealed class AbilitiesSlide : LegendSlide, ILegendLayout
    {
        const float RingX = 610, RingY = 404, RingRadius = 392, TextX = 1262, TextWidth = 608;
        static readonly float[] Angles = { 214, 180, 146, -34, 0, 34 };
        static readonly System.Random Dice = new System.Random();

        public override string Title => "Abilities";
        public override string Intro => "";
        public override bool Wide => false;
        public LegendParchment Parchment => LegendParchment.Side;
        public Rect Page => RaceParts.Page(TextX, TextWidth);

        // What is selected: a token (its place in the pool), or an ability whose medallion was clicked first.
        int heldToken = -1;
        string heldAbility;
        bool confirmRoll;
        /// <summary>This build comes from the slide itself; otherwise the player was elsewhere and nothing is selected any more.</summary>
        bool own;

        List<AbilityLine> lines;
        IReadOnlyList<int> pool;
        /// <summary>For every value of the pool, the ability that has it, or null.</summary>
        string[] owners;
        readonly Dictionary<string, Vector2> places = new Dictionary<string, Vector2>();
        readonly Dictionary<string, VisualElement> marks = new Dictionary<string, VisualElement>();
        string marked;

        bool UsesPool => Draft.AbilityMethod == AbilityMethod.StandardArray || Draft.AbilityMethod == AbilityMethod.Roll;
        bool Holding => heldToken >= 0 || heldAbility != null;

        public bool CloseOverlay()
        {
            if (!Holding && !confirmRoll) return false;
            Drop();
            confirmRoll = false;
            Again();
            return true;
        }

        void Drop()
        {
            heldToken = -1;
            heldAbility = null;
        }

        void Again()
        {
            own = true;
            Refresh();
        }

        void Save()
        {
            own = true;
            Context.Changed();
        }

        void Read()
        {
            if (!own) { Drop(); confirmRoll = false; }
            own = false;
            lines = Rules.Compute(Draft, true).Abilities;
            pool = UsesPool ? Rules.ScorePool(Draft) : Array.Empty<int>();
            owners = new string[pool.Count];
            foreach (var line in lines.Where(l => l.Base.HasValue))
                for (int i = 0; i < pool.Count; i++)
                    if (owners[i] == null && pool[i] == line.Base) { owners[i] = line.Id; break; }
            if (heldToken >= pool.Count || pool.Count == 0) Drop();
        }

        // ---------- Glass ----------
        protected override void FillGlass(VisualElement glass)
        {
            Read();
            places.Clear();
            marks.Clear();
            marked = null;
            var art = Kit.Art;
            bool buying = Draft.AbilityMethod == AbilityMethod.PointBuy;
            bool tokens = pool.Count > 0 && (Holding || owners.Any(o => o == null)), toRoll = UsesPool && pool.Count == 0;

            bool hasClass = Draft.ClassId != null;
            if (hasClass) glass.Add(RaceParts.Round(art, RingX, RingY, 760, Kit.Look.ClassArt("scene").name, Kit.Look.ClassArt("scene").fallback));
            if (tokens || toRoll || buying || !hasClass) glass.Add(art.Picture(230, 24, 760, 760, "ring_dim"));
            RaceParts.Ring(glass, art, RingX, RingY, 1, Draft.RaceId);
            if (hasClass) glass.Add(art.Picture(310, 660, 600, 200, Kit.Look.ClassArt("object")));

            var under = LegendStage.Layer(); // the lights behind the medallions
            glass.Add(under);
            Medallions(glass, under);
            if (tokens) Tokens(glass);
            else if (toRoll) RollFirst(glass);
            else if (buying) Points(glass);
        }

        void Medallions(VisualElement glass, VisualElement under)
        {
            // By class alone, not by the scores: the medallions must not move while the values are set.
            string main = Draft.ClassId == null ? null : Kit.Look.MainAbility(Rules.Compute(new CharacterDraft { ClassId = Draft.ClassId }));
            int mainAt = lines.FindIndex(l => l.Id == main);
            for (int i = 0; i < lines.Count && i < Angles.Length; i++)
            {
                bool big = i == mainAt;
                float angle = Angles[i], radius = RingRadius;
                // The large medallion needs room, as on the character sheet.
                if (mainAt >= 0 && mainAt % 3 == 0 && i == mainAt) angle += i < 3 ? -1 : 1;
                if (mainAt >= 0 && mainAt % 3 == 0 && i == mainAt + 1) angle += i < 3 ? -2 : 2;
                if (big && i % 3 == 1) radius = 374;
                float x = Mathf.Round(RingX + radius * Mathf.Cos(angle * Mathf.Deg2Rad)), y = Mathf.Round(RingY + radius * Mathf.Sin(angle * Mathf.Deg2Rad));
                Medallion(glass, under, lines[i], big, x, y);
            }
        }

        void Medallion(VisualElement glass, VisualElement under, AbilityLine line, bool big, float x, float y)
        {
            string id = line.Id;
            float size = big ? 256 : 184, c = size / 2;
            bool empty = !line.Base.HasValue, held = heldAbility == id;
            places[id] = new Vector2(x, y);

            float light = big ? 324 : 236;
            var mark = Kit.Art.Picture(x - light / 2, y - light / 2, light, light, "gear_on");
            mark.AddToClassList("ability__light");
            mark.EnableInClassList("ability__light--empty", empty && UsesPool);
            mark.EnableInClassList("ability__light--held", held);
            under.Add(mark);
            marks[id] = mark;

            VisualElement medal;
            if (pool.Count > 0)
            {
                var button = Kit.Press(glass, "s:medal:" + id, () => ClickMedal(id), "ability");
                if (!empty) Dragging(button, "token", line.Base.Value.ToString(), target => { if (target != id) Trade(id, target); });
                medal = button;
            }
            else medal = Kit.Box(glass, "ability");
            LegendFrame.Place(medal, x - c, y - c, size, size);
            medal.EnableInClassList("ability--main", big);
            medal.EnableInClassList("ability--held", held);
            var look = Kit.Look.ClassArt(big ? "prime" : "round");
            medal.Add(Kit.Art.Picture(0, 0, size, size, look.name, Draft.ClassId == null ? "round_paladin" : look.fallback));

            RaceParts.Line(medal, line.FullName ?? line.Name, "ability__name", 0, c - (big ? 66 : 48), size, 22, big ? 20 : 18);
            RaceParts.Line(medal, empty ? "\u2013" : Ui.Signed(line.Modifier), "ability__modifier", 0, c - (big ? 44 : 26), size, big ? 70 : 52, big ? 78 : 58);
            RaceParts.Line(medal, empty ? "no value yet" : "score " + line.Score, "ability__score", 0, c + (big ? 26 : 26), size, big ? 24 : 20, big ? 20 : 18);

            // What was placed, and what the race adds.
            bool choosing = Holding && !held && UsesPool;
            string race = line.RacialBonus == 0 ? "" : line.RacialBonus > 0 ? " + " + line.RacialBonus + " race" : " \u2212 " + -line.RacialBonus + " race";
            string words = !empty ? race != "" ? line.Base + race : UsesPool ? line.Base + " placed" : line.Base.ToString()
                : choosing && ValueHeld() != null ? "Place here" : held ? "Pick a value" : race != "" ? race.Trim() : "empty";
            float width = empty ? 132 : 116;
            var plaque = LegendFrame.Place(Ui.Text(words, "plaque", "ability__plaque"), c - width / 2, c + (big ? 64 : 46), width, 42);
            plaque.pickingMode = PickingMode.Ignore;
            bool gold = !empty && race != "";
            plaque.EnableInClassList("plaque--gold", gold);
            Kit.Art.Set(plaque, gold ? "plaque_on" : "plaque");
            medal.Add(plaque);

            if (!UsesPool) Steps(glass, line, x, y + (big ? 64 : 46));
            string score = empty ? "No value yet" : "Score " + line.Score + ", modifier " + Ui.Signed(line.Modifier);
            Kit.Tip(medal, line.FullName ?? line.Name, score, () => Rules.Describe(id), pool.Count > 0);
        }

        void Steps(VisualElement glass, AbilityLine line, float x, float y)
        {
            string id = line.Id;
            bool buy = Draft.AbilityMethod == AbilityMethod.PointBuy;
            int min = buy ? BuilderNumbers.PointBuyMin : BuilderNumbers.CustomMin, max = buy ? BuilderNumbers.PointBuyMax : BuilderNumbers.CustomMax;
            // An unset score starts at the lowest value.
            int score = line.Base ?? min - 1;
            bool more = score < max && (!buy || !line.Base.HasValue || BuilderNumbers.PointCost(score + 1) - BuilderNumbers.PointCost(score) <= Rules.PointsLeft(Draft));
            Step("s:less:" + id, "\u2212", -84, score > min, score - 1);
            Step("s:more:" + id, "+", 84, more, score + 1);

            void Step(string name, string sign, float dx, bool on, int value)
            {
                // Not disabled when it can go no further: it would lose the keyboard's focus.
                var b = Kit.Press(glass, name, () => { if (on && Rules.SetScore(Draft, id, value)) Save(); }, "ability-step");
                LegendFrame.Place(b, x + dx - 24, y - 3, 48, 48);
                b.EnableInClassList("ability-step--off", !on);
                Kit.Art.Set(b, on ? "btn_round" : "btn_round_off");
                if (on) RaceParts.Glass(Kit, b, "btn_round_glass", "ability-step__glass");
                RaceParts.Line(b, sign, "ability-step__sign", 0, 1, 48, 44, 30);
            }
        }

        // ---------- The middle of the ring ----------
        void Tokens(VisualElement glass)
        {
            int left = owners.Count(o => o == null);
            Middle(glass, left == 0 ? "All values placed" : left == 1 ? "1 value left to place" : left + " values left to place", "ring-words", 192, 34, 22);
            int held = heldToken >= 0 ? heldToken : heldAbility == null ? -1 : Array.IndexOf(owners, heldAbility);
            for (int i = 0; i < pool.Count; i++)
            {
                int index = i;
                float x = RingX + (i % 3 - 1) * 128, y = 306 + i / 3 * 128;
                if (i == held)
                {
                    var light = Kit.Art.Picture(x - 90, y - 90, 180, 180, "gear_on");
                    light.style.opacity = 0.55f;
                    glass.Add(light);
                }
                var token = Kit.Press(glass, "s:token:" + i, () => ClickToken(index), "token");
                LegendFrame.Place(token, x - 59, y - 59, 118, 118);
                token.EnableInClassList("token--used", owners[i] != null);
                Kit.Art.Set(token, owners[i] == null ? "token" : "token_spent");
                RaceParts.Line(token, pool[i].ToString(), "token__number", 0, 0, 118, 114, 46);
                Dragging(token, "token", pool[i].ToString(), target => Give(index, target));
            }
            var hint = Kit.Text(glass, Hint(), "ring-hint");
            LegendFrame.Place(hint, RingX - 170, 506, 340, 72);
        }

        string Hint()
        {
            int? value = ValueHeld();
            if (heldToken >= 0) return owners[heldToken] == null ? "Now click the ability that gets the " + value + "." : "Now click the ability that trades for the " + value + ".";
            string name = lines.Find(l => l.Id == heldAbility)?.FullName;
            if (value != null) return "Click another ability to trade the " + value + ", or " + name + " again to take it back.";
            return heldAbility != null ? "Now click the value for " + name + "." : "Click a value and then an ability, or drag it there.";
        }

        int? ValueHeld() => heldToken >= 0 ? pool[heldToken] : lines.Find(l => l.Id == heldAbility)?.Base;

        void RollFirst(VisualElement glass)
        {
            const string Words = "Roll 4d6 six times";
            float width = LegendKit.PlaqueWidth(Words, true);
            var button = LegendFrame.Place(LegendKit.Plaque(Kit.Art, Words, "plaque plaque--next", Roll), RingX - width / 2, 360, width, 56);
            button.name = "s:roll";
            glass.Add(button);
            var hint = Kit.Text(glass, "The best three of each four dice count.", "ring-hint");
            LegendFrame.Place(hint, RingX - 170, 430, 340, 48);
        }

        void Points(VisualElement glass)
        {
            int left = Rules.PointsLeft(Draft);
            Middle(glass, left.ToString(), "ring-number", 250, 160, 170);
            Middle(glass, "of " + BuilderNumbers.PointBuyBudget + " points left", "ring-words", 410, 28, 22);
            var hint = Kit.Text(glass, left == 0 ? "Lower a score to free points for another." : "Raise a score with + at its medallion.", "ring-hint");
            LegendFrame.Place(hint, RingX - 150, 452, 300, 48);
        }

        static void Middle(VisualElement glass, string text, string ussClass, float y, float height, float size) =>
            RaceParts.Line(glass, text, ussClass, RingX - 200, y, 400, height, size);

        // ---------- Placing ----------
        void ClickToken(int index)
        {
            if (heldAbility != null)
            {
                string to = heldAbility;
                if (owners[index] == to) Clear(to); // its own value: take it back
                else Give(index, to);
                return;
            }
            heldToken = heldToken == index ? -1 : index;
            Again();
        }

        void ClickMedal(string id)
        {
            if (heldToken >= 0)
            {
                Give(heldToken, id);
                return;
            }
            bool filled = lines.Find(l => l.Id == id)?.Base != null;
            if (heldAbility == id)
            {
                if (filled) Clear(id);
                else { Drop(); Again(); }
                return;
            }
            if (heldAbility != null && ValueHeld() != null) Trade(heldAbility, id);
            else
            {
                heldAbility = id;
                Again();
            }
        }

        /// <summary>The value goes to the ability; when another one has it, the two trade.</summary>
        void Give(int index, string to)
        {
            Drop();
            if (owners[index] == to) Again();
            else if (owners[index] != null) Trade(owners[index], to);
            else
            {
                FocusNext("s:medal:" + to);
                if (Rules.SetScore(Draft, to, pool[index])) Save();
                else Again();
            }
        }

        /// <summary>By hand rather than with one SetScore, which would take a free copy of an equal value instead.</summary>
        void Trade(string from, string to)
        {
            int? value = lines.Find(l => l.Id == from)?.Base, other = lines.Find(l => l.Id == to)?.Base;
            Drop();
            FocusNext("s:medal:" + to);
            if (value == other) { Again(); return; }
            Rules.SetScore(Draft, from, null);
            Rules.SetScore(Draft, to, value);
            if (other != null) Rules.SetScore(Draft, from, other);
            Save();
        }

        void Clear(string id)
        {
            Drop();
            FocusNext("s:medal:" + id);
            if (Rules.SetScore(Draft, id, null)) Save();
        }

        /// <summary>
        /// Drag a value from the element to a medallion. The button still gets its click when the pointer is let go on it, so
        /// a drag only begins after some way; dropped on nothing it changes nothing.
        /// </summary>
        void Dragging(VisualElement source, string picture, string text, Action<string> drop)
        {
            var stage = Context.Stage;
            Vector2 start = default;
            bool down = false;
            VisualElement ghost = null;
            Vector2 At(Vector2 panelPosition) => stage.WorldToLocal(panelPosition);
            void End()
            {
                down = false;
                ghost?.RemoveFromHierarchy();
                ghost = null;
                Mark(null);
            }
            source.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0) return;
                down = true;
                start = At(e.position);
            }, TrickleDown.TrickleDown);
            source.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!down) return;
                var at = At(e.position);
                if (ghost == null)
                {
                    if ((at - start).sqrMagnitude < 144) return;
                    Kit.Tips.Hide();
                    ghost = Kit.Art.Picture(0, 0, 118, 118, picture);
                    ghost.AddToClassList("token");
                    RaceParts.Line(ghost, text, "token__number", 0, 0, 118, 114, 46);
                    stage.Add(ghost);
                }
                ghost.style.translate = new Translate(at.x - 59, at.y - 59);
                Mark(Nearest(at));
            }, TrickleDown.TrickleDown);
            source.RegisterCallback<PointerUpEvent>(e =>
            {
                if (!down) return;
                string target = ghost == null ? null : Nearest(At(e.position));
                End();
                // After the button has seen the same event.
                if (target != null) stage.schedule.Execute(() => { if (source.panel != null) drop(target); });
            }, TrickleDown.TrickleDown);
            source.RegisterCallback<PointerCancelEvent>(_ => End());
        }

        string Nearest(Vector2 at)
        {
            foreach (var place in places)
                if ((place.Value - at).sqrMagnitude < 118 * 118) return place.Key;
            return null;
        }

        /// <summary>Light up the medallion a dragged value would go to.</summary>
        void Mark(string id)
        {
            if (marked == id) return;
            if (marked != null && marks.TryGetValue(marked, out var old)) old.RemoveFromClassList("ability__light--held");
            marked = id;
            if (id != null && marks.TryGetValue(id, out var now)) now.AddToClassList("ability__light--held");
        }

        // ---------- Parchment ----------
        protected override void Fill(VisualElement root)
        {
            root.AddToClassList("side-page");
            root.style.width = TextWidth;
            var title = Kit.Box(root, "abilities-title");
            RaceParts.Line(title, "Set your abilities", "abilities-title__text", 0, 0, TextWidth, 64, 62);

            var tabs = Kit.Box(root, "picks", "picks--tight");
            Method(tabs, AbilityMethod.StandardArray, "Standard array", 212);
            Method(tabs, AbilityMethod.PointBuy, "Point buy", 162);
            Method(tabs, AbilityMethod.Roll, "Roll", 112);
            Method(tabs, AbilityMethod.Custom, "Custom", 134);
            Kit.Text(root, Explain(), "abilities-help");

            bool rolled = Draft.AbilityMethod == AbilityMethod.Roll && pool.Count > 0;
            if (Draft.AbilityMethod == AbilityMethod.PointBuy) Costs(root);
            if (rolled) Rolls(root);
            Needs(root, rolled);
            // With the dice there is no room for it; the medallions say it too.
            if (!rolled && Data.TryGet<Race>(Draft.RaceId, out var race))
            {
                Data.TryGet<Subrace>(Draft.SubraceId, out var subrace);
                if (race.AbilityBonuses.Count > 0 || subrace != null && subrace.AbilityBonuses.Count > 0)
                {
                    Kit.Heading(root, "Added by your race", null, true, null, TextWidth);
                    RaceParts.Bonuses(Kit, root, Data, race, subrace, true);
                }
            }
            else if (Draft.RaceId == null) Kit.Text(root, "Your race will add to some of these scores.", "kit-text--gap");
            AddSlots(root, BuilderStep.Abilities);
        }

        void Method(VisualElement parent, AbilityMethod method, string text, float width)
        {
            bool on = Draft.AbilityMethod == method;
            RaceParts.Plate(Kit, parent, "s:method:" + method, text, null, width + (on && method != AbilityMethod.StandardArray ? 22 : 0), on, () =>
            {
                if (Draft.AbilityMethod == method) return;
                Drop();
                confirmRoll = false;
                Rules.SetAbilityMethod(Draft, method);
                Context.Changed();
            });
        }

        string Explain()
        {
            switch (Draft.AbilityMethod)
            {
                case AbilityMethod.StandardArray:
                    return "Six fixed values: " + RaceParts.And(BuilderNumbers.StandardArray.Select(v => v.ToString())) +
                        ". Give each one to an ability. Placing a value on a filled ability replaces the old one.";
                case AbilityMethod.PointBuy:
                    return "Every score starts at " + BuilderNumbers.PointBuyMin + ". Raise them up to " + BuilderNumbers.PointBuyMax + " with " +
                        BuilderNumbers.PointBuyBudget + " points. High scores cost more.";
                case AbilityMethod.Roll: return "Each value is the best three of four six-sided dice. The dark die is dropped.";
                default: return "Set each score yourself, from " + BuilderNumbers.CustomMin + " to " + BuilderNumbers.CustomMax + ". Your race is added to that.";
            }
        }

        void Costs(VisualElement root)
        {
            Kit.Heading(root, "What a score costs", null, true, null, TextWidth);
            var table = Kit.Box(root, "costs");
            var names = Kit.Box(table, "costs__names");
            Kit.Text(names, "Score", "costs__name");
            Kit.Text(names, "Points", "costs__name");
            for (int score = BuilderNumbers.PointBuyMin; score <= BuilderNumbers.PointBuyMax; score++)
            {
                var column = Kit.Box(table, "costs__column");
                Kit.Text(column, score.ToString(), "costs__score");
                Kit.Text(column, BuilderNumbers.PointCost(score).ToString(), "costs__points");
            }
        }

        // ---------- Dice ----------
        void Rolls(VisualElement root)
        {
            Kit.Heading(root, "Your rolls", null, true, null, TextWidth);
            var box = Kit.Box(root, "rolls");
            box.style.height = (Draft.Rolls.Count + 1) / 2 * 66;
            // As the tokens lie: highest first.
            var rolls = Draft.Rolls.OrderByDescending(r => r.Sum() - r.Min()).ToList();
            for (int k = 0; k < rolls.Count; k++)
            {
                var dice = rolls[k];
                float x = k % 2 * 312, y = k / 2 * 66;
                int dropped = Array.IndexOf(dice, dice.Min());
                for (int i = 0; i < dice.Length; i++)
                    box.Add(Kit.Art.Picture(x - 6 + i * 52, y, 58, 58, (i == dropped ? "die_spent_" : "die_") + dice[i]));
                RaceParts.Line(box, (dice.Sum() - dice[dropped]).ToString(), "rolls__total", x + 206, y, 70, 56, 40);
            }

            var again = Kit.Box(root, "roll-again");
            void Choice(string name, string text, string classes, Action click)
            {
                var b = LegendKit.Plaque(Kit.Art, text, classes, click);
                b.name = name;
                b.style.width = LegendKit.PlaqueWidth(text);
                b.style.height = 42;
                b.AddToClassList("roll-again__button");
                again.Add(b);
            }
            if (confirmRoll)
            {
                Kit.Text(again, "Throw these values away?", "roll-again__question");
                Choice("s:roll-yes", "Roll again", "plaque plaque--gold", Roll);
                Choice("s:roll-no", "Keep them", "plaque", () => { confirmRoll = false; FocusNext("s:roll"); Again(); });
            }
            else
            {
                Choice("s:roll", "Roll again", "plaque", () => { confirmRoll = true; FocusNext("s:roll-no"); Again(); });
                Kit.Text(again, "This throws these six values away.", "roll-again__note");
            }
        }

        void Roll()
        {
            Drop();
            confirmRoll = false;
            FocusNext("s:token:0");
            Rules.RollAbilities(Draft, () => Dice.Next(1, 7));
            Save();
        }

        // ---------- Advice ----------
        void Needs(VisualElement root, bool brief)
        {
            if (!Data.TryGet<CharacterClass>(Draft.ClassId, out var chosen))
            {
                Kit.Heading(root, "What your class needs", null, true, null, TextWidth);
                Kit.Text(root, "Choose a class to see which abilities it uses.");
                return;
            }
            string name = chosen.Name.ToLowerInvariant();
            Kit.Heading(root, "What " + ("aeiou".IndexOf(name[0]) >= 0 ? "an " : "a ") + name + " needs", null, true, null, TextWidth);
            var spells = Rules.Compute(Draft, true).Spellcasting;
            var list = (AbilitiesWords.Of(chosen.Id) ?? General(chosen)).ToList();
            foreach (string save in chosen.SavingThrows)
                if (list.All(n => n.ability != save)) list.Add((save, null));
            foreach (var (ability, words) in list.Take(brief ? 3 : 4))
            {
                var line = lines.Find(l => l.Id == ability);
                if (line == null) continue;
                bool cast = spells != null && line.Base.HasValue;
                string text = words?.Replace("{spells}", cast ? "Your spells: save DC " + spells.SaveDc + ", " + Ui.Signed(spells.AttackBonus) + " to hit." : "How well your spells work.");
                if (chosen.SavingThrows.Contains(ability)) text = text == null ? "A saving throw you are proficient in." : text + " Also a saving throw you are proficient in.";
                var row = Kit.Box(root, "trait", "need");
                Kit.Chip(row, Icon(ability), "skill", 46);
                var box = Kit.Box(row, "trait__words");
                Kit.Text(box, line.FullName, "trait__name");
                Kit.Text(box, text, "trait__text");
                Kit.Tip(row, line.FullName, null, () => Rules.Describe(ability));
            }
        }

        /// <summary>For classes that are not ours.</summary>
        static IEnumerable<(string ability, string words)> General(CharacterClass c)
        {
            if (c.Spellcasting != null) yield return (c.Spellcasting.SpellcastingAbility, c.Spellcasting.Level > 1 ? "Your spells, from level " + c.Spellcasting.Level + "." : "{spells}");
            foreach (var (ability, words) in new[] { ("ability.con", "Hit points."), ("ability.dex", "Armor Class and initiative.") })
                if (c.Spellcasting?.SpellcastingAbility != ability) yield return (ability, words);
        }

        /// <summary>The abilities have no pictures of their own: a skill or thing that stands for each.</summary>
        static string Icon(string ability)
        {
            switch (ability)
            {
                case "ability.str": return "skill.athletics";
                case "ability.dex": return "skill.acrobatics";
                case "ability.con": return "trait.dwarven-toughness";
                case "ability.int": return "skill.arcana";
                case "ability.wis": return "skill.insight";
                case "ability.cha": return "skill.persuasion";
                default: return null;
            }
        }
    }
}
