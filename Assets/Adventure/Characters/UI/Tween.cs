using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// One running animation on an element, driven by the panel's own scheduler. It waits while the element is not in a
    /// panel. A slow frame counts as 50 ms at most, so an animation is still seen after a page that took long to build.
    /// </summary>
    public sealed class Tween
    {
        const float LongestStep = 0.05f;

        readonly float seconds;
        readonly Func<float, float> ease;
        readonly Action<float> step;
        readonly Action done;
        IVisualElementScheduledItem item;
        float delay, elapsed;
        double last = -1;

        public bool Running { get; private set; } = true;

        Tween(float seconds, float delay, Func<float, float> ease, Action<float> step, Action done)
        {
            this.seconds = seconds;
            this.delay = delay;
            this.ease = ease ?? Ease.OutCubic;
            this.step = step;
            this.done = done;
        }

        /// <summary>
        /// Calls step with 0 to 1 (eased) over the given time, then done. With reduced motion, or no time to fill, both are
        /// called at once with the end value and the tween is already finished.
        /// </summary>
        public static Tween Run(VisualElement on, float seconds, Action<float> step, Action done = null,
            Func<float, float> ease = null, float delay = 0)
        {
            var tween = new Tween(seconds, delay, ease, step, done);
            if (Motion.Reduced || seconds <= 0) tween.Finish();
            else
            {
                step(tween.ease(0));
                tween.item = on.schedule.Execute(tween.Tick).Every(1); // once per panel update
            }
            return tween;
        }

        /// <summary>Stop where it is; done is not called.</summary>
        public void Stop()
        {
            Running = false;
            item?.Pause();
        }

        /// <summary>Jump to the end.</summary>
        public void Finish()
        {
            if (!Running) return;
            Stop();
            step(1);
            done?.Invoke();
        }

        void Tick()
        {
            if (!Running) return;
            double now = Time.realtimeSinceStartupAsDouble;
            float passed = last < 0 ? 0 : Mathf.Min((float)(now - last), LongestStep);
            last = now;
            if (delay > 0)
            {
                delay -= passed;
                if (delay > 0) return;
                passed = -delay;
            }
            elapsed += passed;
            if (elapsed >= seconds || Motion.Reduced) Finish();
            else step(ease(elapsed / seconds));
        }
    }

    public static class Ease
    {
        public static readonly Func<float, float> Linear = t => t;
        public static readonly Func<float, float> OutCubic = t => 1 - (1 - t) * (1 - t) * (1 - t);
        public static readonly Func<float, float> InOutSine = t => 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI);
        /// <summary>Goes about 10% past the end and settles.</summary>
        public static readonly Func<float, float> OutBack = t => 1 + 2.70158f * (t - 1) * (t - 1) * (t - 1) + 1.70158f * (t - 1) * (t - 1);
    }
}
