using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The pictures of one view. They are loaded when the view gets a panel and let go when it leaves it, so the big ones
    /// of the previous character do not stay in memory; the view can come back (F7) and gets them again.
    /// A picture that is missing is replaced by its fallback, or left out.
    /// </summary>
    public sealed class LegendArt
    {
        const string Folder = "CharacterBuilder/Art/";

        /// <summary>Big pictures in use by a view. At 0 they are unloaded a moment later by Sweep.</summary>
        static readonly Dictionary<Texture2D, int> Users = new Dictionary<Texture2D, int>();
        static readonly List<Texture2D> Unused = new List<Texture2D>();
        static int sweepFrame;

        readonly List<(VisualElement element, string name, string fallback, bool keep)> wanted = new List<(VisualElement, string, string, bool)>();
        readonly List<Texture2D> held = new List<Texture2D>();
        bool loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Users.Clear();
            Unused.Clear();
            icons = null;
        }

        public LegendArt(VisualElement view)
        {
            view.RegisterCallback<AttachToPanelEvent>(e => { if (e.target == view) Load(); });
            view.RegisterCallback<DetachFromPanelEvent>(e => { if (e.target == view) Release(); });
        }

        /// <summary>Whether there is such a picture.</summary>
        public static bool Has(string name) => Find(name) != null;

        /// <summary>
        /// "Icons/spell.fireball" gives the picture that the list in Icons/map.txt names for this entry; "SmallIcons/spell.fireball"
        /// the simpler drawing of it for sizes under about 34; other names are files.
        /// The list and the pictures are made by Tools/Icons.
        /// </summary>
        public static Texture2D Find(string name)
        {
            if (name == null) return null;
            bool small = name.StartsWith(SmallIcons, StringComparison.Ordinal);
            if (!small && !name.StartsWith(IconFolder, StringComparison.Ordinal)) return Resources.Load<Texture2D>(Folder + name);
            if (icons == null)
            {
                icons = new Dictionary<string, string>();
                var list = Resources.Load<TextAsset>(Folder + IconFolder + "map");
                foreach (var line in (list == null ? "" : list.text).Split('\n'))
                {
                    int space = line.IndexOf(' ');
                    if (space > 0) icons[line.Substring(0, space)] = line.Substring(space + 1).Trim();
                }
            }
            return icons.TryGetValue(name.Substring((small ? SmallIcons : IconFolder).Length), out var picture) ? Resources.Load<Texture2D>(Folder + IconFolder + (small ? "Small/" : "Big/") + picture) : null;
        }
        const string IconFolder = "Icons/", SmallIcons = "SmallIcons/";
        static Dictionary<string, string> icons;

        /// <summary>An element that shows a picture and never takes the pointer.</summary>
        public VisualElement Picture(float x, float y, float width, float height, string name, string fallback = null)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = width;
            e.style.height = height;
            Set(e, name, fallback);
            return e;
        }

        public VisualElement Picture(float x, float y, float width, float height, (string name, string fallback) art) =>
            Picture(x, y, width, height, art.name, art.fallback);

        public void Set(VisualElement element, string name, string fallback = null, bool keep = false)
        {
            var entry = (element, name, fallback, keep);
            wanted.Add(entry);
            if (loaded) Show(entry);
        }

        /// <summary>
        /// The stained-glass icon of a compendium entry ("spell.fire-bolt"); that of its kind ("spell") when it has none.
        /// Small: the simpler drawing, for icons beside a line of text.
        /// </summary>
        public VisualElement Icon(string id, string kind, string ussClass, bool small = false)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(ussClass);
            string folder = small ? SmallIcons : IconFolder;
            Set(e, folder + (string.IsNullOrEmpty(id) ? kind : id), folder + kind, true);
            return e;
        }

        void Load()
        {
            if (loaded) return;
            loaded = true;
            foreach (var entry in wanted) Show(entry);
        }

        void Show((VisualElement element, string name, string fallback, bool keep) entry)
        {
            var texture = Find(entry.name);
            if (texture == null) texture = Find(entry.fallback);
            if (texture == null) return;
            entry.element.style.backgroundImage = new StyleBackground(texture);
            if (entry.keep) return; // icons are small and shared by everything
            Users.TryGetValue(texture, out int users);
            Users[texture] = users + 1;
            held.Add(texture);
        }

        void Release()
        {
            if (!loaded) return;
            loaded = false;
            foreach (var entry in wanted) entry.element.style.backgroundImage = StyleKeyword.Null;
            foreach (var texture in held)
            {
                if (!Users.TryGetValue(texture, out int users)) continue;
                Users[texture] = users - 1;
                if (users == 1 && !Unused.Contains(texture)) Unused.Add(texture);
            }
            held.Clear();
            sweepFrame = Time.frameCount + 2;
        }

        /// <summary>
        /// Unload what no view uses any more. Called every frame by CharacterScreen: two frames after the view has gone, so
        /// that the panel no longer draws with the textures, and pictures the next view shares are kept.
        /// </summary>
        public static void Sweep()
        {
            if (Unused.Count == 0 || Time.frameCount < sweepFrame) return;
            foreach (var texture in Unused)
            {
                if (Users.TryGetValue(texture, out int users) && users > 0) continue;
                Users.Remove(texture);
                if (texture != null) Resources.UnloadAsset(texture);
            }
            Unused.Clear();
        }
    }
}
