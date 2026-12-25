using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>The reduced-motion setting, and the entrance animation of a page.</summary>
    public static class Motion
    {
        /// <summary>On the root while motion is reduced, so the style sheet can switch its own transitions off.</summary>
        public const string ReducedClass = "reduced-motion";

        const string EnteringClass = "is-entering";

        static bool reduced;

        /// <summary>Raised when Reduced changes. Elements must unsubscribe when they leave the panel.</summary>
        public static event Action Changed;

        /// <summary>No movement: tweens end at once, ambient effects stand still. The game stores the setting itself.</summary>
        public static bool Reduced
        {
            get => reduced;
            set
            {
                if (reduced == value) return;
                reduced = value;
                Changed?.Invoke();
            }
        }

        // Statics live on between plays when the editor does not reload the domain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            reduced = false;
            Changed = null;
        }

        /// <summary>Keep the .reduced-motion class on this element in step with the setting.</summary>
        public static void Track(VisualElement root)
        {
            void Apply() => root.EnableInClassList(ReducedClass, reduced);
            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                Changed -= Apply;
                Changed += Apply;
                Apply();
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ => Changed -= Apply);
            if (root.panel != null) Changed += Apply;
            Apply();
        }

        /// <summary>
        /// Fade the elements in one after the other while they move the last few pixels into place. Call it when the page is
        /// built, before it is shown. It uses inline opacity and translate and removes both at the end, so the style sheet
        /// decides again. The whole row takes no longer than maxStagger plus one element's time.
        /// </summary>
        public static void Enter(IEnumerable<VisualElement> elements, float seconds = 0.35f, float stagger = 0.045f,
            float maxStagger = 0.5f, float fromY = 14, float delay = 0)
        {
            var list = new List<VisualElement>(elements);
            if (list.Count == 0) return;
            float gap = list.Count > 1 ? Mathf.Min(stagger, maxStagger / (list.Count - 1)) : 0;
            for (int i = 0; i < list.Count; i++) Enter(list[i], seconds, delay + i * gap, fromY);
        }

        public static Tween Enter(VisualElement element, float seconds = 0.35f, float delay = 0, float fromY = 14)
        {
            Hint(element, UsageHints.DynamicTransform);
            element.AddToClassList(EnteringClass);
            return Tween.Run(element, seconds, t =>
            {
                element.style.opacity = t;
                element.style.translate = new Translate(0, (1 - t) * fromY);
            }, () =>
            {
                element.style.opacity = StyleKeyword.Null;
                element.style.translate = StyleKeyword.Null;
                element.RemoveFromClassList(EnteringClass);
            }, Ease.OutCubic, delay);
        }

        public static bool IsEntering(VisualElement element) => element.ClassListContains(EnteringClass);

        /// <summary>Usage hints have to be set before the element is in a panel; later this does nothing.</summary>
        public static void Hint(VisualElement element, UsageHints hint)
        {
            if (element.panel == null) element.usageHints |= hint;
        }
    }
}
