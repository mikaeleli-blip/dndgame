using UnityEngine;
using WorldMap;

namespace Adventure
{
    /// <summary>Manual roller. Nothing in this view mutates the world or a character.</summary>
    public sealed class D20Panel : MonoBehaviour
    {
        const float Width = 396, Height = 506, Margin = 14;
        static readonly string[] Names = { "Check", "Attack", "Save", "Initiative", "Death save" };
        static readonly string[] Modes = { "Normal", "Advantage", "Disadvantage" };
        static readonly Color Ink = new Color32(17, 26, 33, 255);
        static readonly Color Paper = new Color32(249, 242, 218, 255);
        static readonly Color Quiet = new Color32(180, 200, 201, 255);
        static readonly Color Gold = new Color32(239, 193, 114, 255);
        static readonly Color Tile = new Color32(43, 59, 69, 255);
        static readonly Color Highlight = new Color32(64, 86, 95, 255);
        static readonly Color Good = new Color32(140, 225, 186, 255);
        static readonly Color Bad = new Color32(255, 157, 137, 255);

        readonly int[] modifiers = new int[5];
        readonly int[] targets = { 15, 15, 15, 0, 10 };
        readonly System.Random random = new System.Random();
        readonly string[] history = new string[3];
        System.Func<Vector2, bool> previousBlocker;
        GUIStyle text;
        bool open;
        RollKind kind;
        int mode;
        D20Result? last;
        int Index => (int)kind;
        float Scale => Mathf.Min(Mathf.Min(Screen.width / (Width + 2 * Margin),
            Screen.height / (Height + 2 * Margin)), Mathf.Max(1, Screen.height / 1080f));
        Rect Bounds => new Rect(Margin, Margin, open ? Width : 110, open ? Height : 38);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            var map = Object.FindAnyObjectByType<MapCamera>();
            if (map != null && !map.TryGetComponent<D20Panel>(out _))
                map.gameObject.AddComponent<D20Panel>();
        }

        void OnEnable()
        {
            previousBlocker = MapCamera.PointerBlocked;
            MapCamera.PointerBlocked = BlocksPointer;
        }

        void OnDisable()
        {
            if (MapCamera.PointerBlocked == BlocksPointer)
                MapCamera.PointerBlocked = previousBlocker;
        }

        bool BlocksPointer(Vector2 position)
        {
            var point = new Vector2(position.x, Screen.height - position.y) / Scale;
            return Bounds.Contains(point) || (previousBlocker?.Invoke(position) ?? false);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F8)) open = !open;
            if (!open) return;
            if (Input.GetKeyDown(KeyCode.Escape)) open = false;
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Roll();
        }

        int Die() => random.Next(1, 21);
        static string Signed(int number) => number.ToString("+0;-0;+0");

        void Roll()
        {
            var result = D20.Roll(kind, modifiers[Index], targets[Index], mode == 1, mode == 2, Die);
            last = result;
            for (int i = history.Length - 1; i > 0; i--) history[i] = history[i - 1];
            string target = kind == RollKind.Initiative ? "" : " vs " + result.Target;
            history[0] = Names[Index] + "    " + result.Total + target + "    " + Verdict(result.Outcome);
        }

        static string Verdict(RollOutcome outcome)
        {
            switch (outcome)
            {
                case RollOutcome.CriticalHit: return "Critical hit";
                case RollOutcome.DoubleFailure: return "Two failures";
                case RollOutcome.RegainHitPoint: return "Regain 1 HP";
                case RollOutcome.DeathSuccess: return "One success";
                case RollOutcome.DeathFailure: return "One failure";
                default: return outcome.ToString();
            }
        }

        void OnGUI()
        {
            if (Screen.width < 1 || Screen.height < 1) return;
            if (text == null) text = new GUIStyle(GUI.skin.label) { padding = new RectOffset(), wordWrap = false };
            Matrix4x4 matrix = GUI.matrix;
            Color color = GUI.color;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1));
            GUI.color = Color.white;
            GUI.BeginGroup(Bounds);
            if (!open)
            {
                if (Button(new Rect(0, 0, 110, 38), "d20    F8", true)) open = true;
            }
            else DrawPanel();
            GUI.EndGroup();
            GUI.matrix = matrix;
            GUI.color = color;
        }

        void DrawPanel()
        {
            Fill(new Rect(0, 0, Width, Height), Ink);
            Fill(new Rect(0, 0, Width, 3), Gold);
            Label(18, 10, 240, 30, "D20   /   Roll dice", 18, Paper, true);
            if (Button(new Rect(303, 10, 75, 28), "Close", false)) open = false;
            for (int i = 0; i < Names.Length; i++)
            {
                int x = i < 3 ? 18 + 68 * i : 222 + 77 * (i - 3);
                int w = i < 3 ? 64 : i == 3 ? 73 : 79;
                if (Button(new Rect(x, 50, w, 34), Names[i], Index == i) && i != Index)
                {
                    kind = (RollKind)i;
                    last = null;
                }
            }
            for (int i = 0; i < Modes.Length; i++)
                if (Button(new Rect(18 + 121 * i, 91, 117, 33), Modes[i], mode == i) && i != mode)
                {
                    mode = i;
                    last = null;
                }

            Label(18, 131, 174, 23, "Total modifier", 13, Quiet);
            Stepper(18, ref modifiers[Index], -30, 50, true);
            if (kind == RollKind.DeathSave || kind == RollKind.Initiative)
            {
                bool death = kind == RollKind.DeathSave;
                Label(205, 131, 174, 23, death ? "Fixed DC" : "Order", 13, Quiet);
                Label(205, 156, 174, 35, death ? "10" : "Highest first", 16, Paper, true);
            }
            else
            {
                Label(205, 131, 174, 23, kind == RollKind.Attack ? "Armor Class" : "Difficulty Class", 13, Quiet);
                Stepper(205, ref targets[Index], 0, 60, false);
            }

            string hint = kind == RollKind.Check ? "Passive score   " + D20.Passive(modifiers[Index], mode == 1, mode == 2)
                : kind == RollKind.Attack ? "Natural 1 misses. Natural 20 hits critically."
                : kind == RollKind.Save ? "Meet or beat the DC, even on a 1 or 20."
                : kind == RollKind.Initiative ? "Include Dexterity in the modifier."
                : "Only add bonuses that apply to death saves.";
            Label(18, 196, 360, 24, hint, 13, Quiet);
            if (Button(new Rect(18, 227, 360, 41), "Roll d20     [ Enter ]", true)) Roll();
            Fill(new Rect(18, 280, 360, 100), Tile);
            if (last.HasValue) DrawResult(last.Value);
            else
            {
                Label(18, 291, 360, 34, mode == 0 ? "1d20" : mode == 1 ? "2d20  /  Keep highest" : "2d20  /  Keep lowest",
                    19, Paper, true, true);
                Label(18, 328, 360, 30, "Set the total bonus or penalty, then roll.", 14, Quiet, false, true);
            }

            Label(18, 389, 220, 24, "RECENT ROLLS", 12, Gold, true);
            if (Button(new Rect(310, 389, 68, 24), "Clear", false))
            {
                System.Array.Clear(history, 0, history.Length);
                last = null;
            }
            for (int i = 0; i < history.Length; i++)
                Label(18, 416 + 24 * i, 360, 22, history[i] ?? "—", 13, i == 0 ? Paper : Quiet);
        }

        void DrawResult(D20Result result)
        {
            var outcome = result.Outcome;
            bool failed = outcome == RollOutcome.Failure || outcome == RollOutcome.Miss ||
                          outcome == RollOutcome.DeathFailure || outcome == RollOutcome.DoubleFailure;
            Color accent = failed ? Bad : outcome == RollOutcome.Initiative ? Gold : Good;
            Label(20, 290, 88, 74, result.Total.ToString(), 36, Paper, true, true);
            string raw = result.Second.HasValue ? $"Dice {result.First} and {result.Second}   /   Kept {result.Kept}" : $"Die {result.First}";
            Label(114, 286, 258, 24, raw, 13, Quiet);
            Label(114, 311, 258, 28, Verdict(outcome), 19, accent, true);
            string vs = result.Kind == RollKind.Initiative ? "" :
                (result.Kind == RollKind.Attack ? "   vs AC " : "   vs DC ") + result.Target;
            Label(114, 343, 258, 24, $"{result.Kept} {Signed(result.Modifier)} = {result.Total}" + vs, 14, Paper);
        }

        void Stepper(int x, ref int value, int min, int max, bool signed)
        {
            int change = 0;
            if (Button(new Rect(x, 156, 40, 35), "−", false)) change = -1;
            if (Button(new Rect(x + 133, 156, 40, 35), "+", false)) change = 1;
            if (change != 0)
            {
                value = Mathf.Clamp(value + change, min, max);
                last = null;
            }
            Label(x + 40, 156, 93, 35, signed ? Signed(value) : value.ToString(), 19, Paper, true, true);
        }

        static void Fill(Rect box, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Label(float x, float y, float w, float h, string value, int size, Color color, bool bold = false, bool center = false)
        {
            text.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            text.fontSize = size;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.normal.textColor = color;
            GUI.Label(new Rect(x, y, w, h), value, text);
        }

        bool Button(Rect box, string value, bool active)
        {
            bool hover = box.Contains(Event.current.mousePosition);
            Fill(box, active ? (hover ? Paper : Gold) : (hover ? Highlight : Tile));
            Label(box.x, box.y, box.width, box.height, value, box.height > 34 ? 16 : 13, active ? Ink : Paper, active, true);
            return GUI.Button(box, GUIContent.none, GUIStyle.none);
        }
    }
}
