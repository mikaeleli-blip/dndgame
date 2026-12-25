using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// Whether the player is using the keyboard right now. Clicking an element focuses it too, but then no focus ring,
    /// lift or tooltip should stay behind. The root gets the class .keyboard-focus, for focus rings in the style sheet:
    /// .keyboard-focus .btn:focus { ... }
    /// </summary>
    public static class KeyboardFocus
    {
        public const string Class = "keyboard-focus";

        public static bool Active { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => Active = false;

        public static void Track(VisualElement root)
        {
            root.RegisterCallback<PointerDownEvent>(_ => Set(root, false), TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(_ => Set(root, true), TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationMoveEvent>(_ => Set(root, true), TrickleDown.TrickleDown);
        }

        static void Set(VisualElement root, bool active)
        {
            Active = active;
            root.EnableInClassList(Class, active);
        }
    }
}
