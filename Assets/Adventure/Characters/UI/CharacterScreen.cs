using System;
using System.Collections.Generic;
using System.IO;
using Adventure.Data;
using UnityEngine;
using UnityEngine.UIElements;
using WorldMap;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// The characters screen over the map: a small button at the top right (or F7) opens the list of saved characters,
    /// the builder and the character sheet. The map camera and the d20 panel are switched off while it is open.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class CharacterScreen : MonoBehaviour
    {
        const string PanelPath = "CharacterBuilder/BuilderPanel", ThemePath = "CharacterBuilder/BuilderTheme";

        UIDocument document;
        PanelSettings ownSettings;
        VisualElement attachedRoot, screen, view;
        Button openButton;
        CharacterRules rules;
        CharacterStore store;

        bool open, resumePending;
        readonly List<Behaviour> paused = new List<Behaviour>();

        Func<Vector2, bool> blocker, previousBlocker;
        bool hooked, asking;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (FindAnyObjectByType<MapCamera>() == null || FindAnyObjectByType<CharacterScreen>() != null) return;
            var go = new GameObject("Character Screen");
            go.SetActive(false); // so the document gets its settings before it is enabled
            var screen = go.AddComponent<CharacterScreen>(); // RequireComponent adds the UIDocument first
            screen.document = go.GetComponent<UIDocument>();
            screen.document.panelSettings = screen.LoadSettings();
            go.SetActive(true);
        }

        /// <summary>The asset made by CharacterUiSetup, or the same settings made here when it is missing.</summary>
        PanelSettings LoadSettings()
        {
            var asset = Resources.Load<PanelSettings>(PanelPath);
            if (asset != null && asset.themeStyleSheet != null) return asset;
            var theme = Resources.Load<ThemeStyleSheet>(ThemePath);
            if (theme == null) Debug.LogError("[Characters] Resources/" + ThemePath + ".tss is missing: the screen has no styles.");
            ownSettings = ScriptableObject.CreateInstance<PanelSettings>();
            ownSettings.name = "BuilderPanel (runtime)";
            Configure(ownSettings, theme);
            return ownSettings;
        }

        /// <summary>One place for the panel's settings, used by the editor setup too.</summary>
        public static void Configure(PanelSettings settings, ThemeStyleSheet theme)
        {
            settings.themeStyleSheet = theme;
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.7f; // mostly height
            settings.sortingOrder = 10;
        }

        void Awake()
        {
            if (document == null) document = GetComponent<UIDocument>();
            blocker = BlocksPointer;
        }

        void OnEnable() => Hook();

        void OnDisable()
        {
            // A document throws its elements away when it is disabled; also the way out when the game stops.
            if (view is BuilderView builder) builder.Flush();
            open = false;
            screen?.RemoveFromHierarchy();
            Unhook();
            Resume();
        }

        void OnDestroy()
        {
            if (ownSettings != null) Destroy(ownSettings);
        }

        /// <summary>Put our elements in the document, again whenever it has made itself a new root.</summary>
        void Attach()
        {
            var root = document.rootVisualElement;
            if (root == null || root == attachedRoot) return;
            attachedRoot = root;
            root.pickingMode = PickingMode.Ignore;
            root.StretchToParentSize();
            if (openButton == null)
            {
                openButton = Ui.Button("Characters    F7", Open, "open-button");
                openButton.focusable = false; // Enter and Space on the map must not press it
            }
            if (screen == null)
            {
                screen = Ui.Box("screen");
                screen.focusable = true; // somewhere to move the focus when leaving a text field
                screen.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            }
            ShowParts();
        }

        void ShowParts()
        {
            if (attachedRoot == null) return;
            if (open)
            {
                openButton.RemoveFromHierarchy();
                attachedRoot.Add(screen);
            }
            else
            {
                screen.RemoveFromHierarchy();
                attachedRoot.Add(openButton);
            }
        }

        // Unity's text field undoes the typing on Esc. Here Esc only leaves the field (see Update).
        static void OnKeyDown(KeyDownEvent e)
        {
            if (e.keyCode == KeyCode.Escape && Ui.IsInTextField(e.target as VisualElement)) e.StopImmediatePropagation();
        }

        void Update()
        {
            Attach();
            LegendArt.Sweep();
            bool f7 = Input.GetKeyDown(KeyCode.F7), escape = Input.GetKeyDown(KeyCode.Escape);
            if (!f7 && !escape) return;
            if (!open)
            {
                if (f7) Open();
                return;
            }
            var focused = Ui.Focused(screen);
            if (Ui.IsInTextField(focused))
            {
                // Esc in the search field of a picker closes the picker at once.
                if (escape && !(view is BuilderView b ? b.CloseOverlay() : view is CharacterSheetView s && s.CloseOverlay())) screen.Focus();
                return;
            }
            if (f7) Close();
            // An open dropdown list lives outside the screen element, and closes on Esc by itself.
            else if (focused == null || focused == screen || screen.Contains(focused)) Back();
        }

        // Not in Close itself: the d20 panel would still see this frame's Esc and close too.
        void LateUpdate()
        {
            if (!resumePending || open) return;
            resumePending = false;
            Unhook();
            Resume();
            Hook();
        }

        // ---------- Open and close ----------
        void Open()
        {
            // The camera would miss the button's release and keep dragging when it comes back.
            if (open || attachedRoot == null || Input.GetMouseButton(1) || Input.GetMouseButton(2)) return;
            open = true;
            if (resumePending) resumePending = false; // closed this frame: everything is still paused
            else
            {
                // Under the d20 panel's hook, or not hooked at all, while the panel is switched.
                Unhook();
                Pause(FindObjectsByType<D20Panel>());
                Pause(FindObjectsByType<MapCamera>());
                Hook();
            }
            ShowParts();
            if (view == null || view is CharacterListView) ShowList();
            screen.Focus();
        }

        void Close()
        {
            if (!open) return;
            if (view is BuilderView builder) builder.Flush();
            open = false;
            resumePending = true;
            ShowParts(); // the view stays in memory, so F7 returns to the same slide
        }

        void Pause(Behaviour[] behaviours)
        {
            foreach (var b in behaviours)
            {
                if (!b.enabled) continue;
                b.enabled = false;
                paused.Add(b);
            }
        }

        void Resume()
        {
            resumePending = false;
            foreach (var b in paused)
                if (b != null) b.enabled = true;
            paused.Clear();
        }

        // ---------- Map pointer ----------
        // D20Panel saves MapCamera.PointerBlocked when it is enabled and puts it back when it is disabled, if it is still
        // on top. So ours comes off before it is switched and goes back on top after: otherwise the two would end up
        // calling each other. 'asking' stops such a loop if something else switches the panel.
        void Hook()
        {
            if (hooked) return;
            previousBlocker = MapCamera.PointerBlocked;
            MapCamera.PointerBlocked = blocker;
            hooked = true;
        }

        void Unhook()
        {
            if (!hooked || MapCamera.PointerBlocked != blocker) return;
            MapCamera.PointerBlocked = previousBlocker;
            previousBlocker = null;
            hooked = false;
        }

        bool BlocksPointer(Vector2 position)
        {
            if (asking) return false;
            asking = true;
            try
            {
                return open || OverButton(position) || (previousBlocker?.Invoke(position) ?? false);
            }
            finally { asking = false; }
        }

        bool OverButton(Vector2 position)
        {
            if (openButton?.panel == null) return false;
            var point = RuntimePanelUtils.ScreenToPanel(openButton.panel, new Vector2(position.x, Screen.height - position.y));
            return openButton.worldBound.Contains(point);
        }

        // ---------- Views ----------
        void Back()
        {
            if (view is BuilderView builder) { if (!builder.CloseOverlay()) builder.Leave(); }
            else if (view is CharacterSheetView sheet) { if (!sheet.CloseOverlay()) ShowList(); }
            else if (!(view is CharacterListView list && list.CancelDelete())) Close();
        }

        void ShowList() => Show(() => new CharacterListView(rules, store)
        {
            OpenSheet = ShowSheet,
            Edit = d => ShowBuilder(d, true),
            New = () => ShowBuilder(new CharacterDraft(), false),
            Close = Close,
        });

        void ShowSheet(CharacterDraft draft) => Show(() => new CharacterSheetView(rules, draft)
        {
            Edit = () => ShowBuilder(draft, true),
            Back = ShowList,
            Save = () => store.Save(draft),
            LevelUp = () => ShowLevelUp(draft),
            PrepareSpells = () => ShowPrepare(draft),
        });

        /// <summary>On a copy, one level higher: it takes the place of the character when it is finished.</summary>
        void ShowLevelUp(CharacterDraft draft) => Show(() =>
        {
            var next = store.Copy(draft);
            rules.SetLevel(next, next.Level + 1);
            return new BuilderView(rules, store, next, true, true)
            {
                Left = () => ShowSheet(draft),
                Finished = ShowSheet,
                CloseScreen = Close,
            };
        });

        /// <summary>After a long rest, on a copy as well.</summary>
        void ShowPrepare(CharacterDraft draft) => Show(() => new BuilderView(rules, store, store.Copy(draft), true, false, true)
        {
            Left = () => ShowSheet(draft),
            Finished = ShowSheet,
            CloseScreen = Close,
        });

        void ShowBuilder(CharacterDraft draft, bool saved) => Show(() => new BuilderView(rules, store, draft, saved)
        {
            Left = ShowList,
            Finished = ShowSheet,
            CloseScreen = Close,
        });

        void Show(Func<VisualElement> create)
        {
            screen.Clear();
            view = null;
            if (!Ui.Try(() =>
                {
                    Prepare();
                    view = create();
                    screen.Add(view);
                }, out var error))
            {
                screen.Clear();
                view = null;
                var box = Ui.Box("page", "page--message");
                box.Add(Ui.ErrorCard("This page could not be shown", error));
                box.Add(Ui.Row(Ui.Button("Characters", ShowList), Ui.Button("Close    F7", Close, "btn--quiet")));
                screen.Add(box);
            }
            screen.Focus();
        }

        void Prepare()
        {
            if (rules == null)
            {
                if (Compendium.Current == null) throw new InvalidOperationException("The compendium is not loaded, so there are no races or classes to show.");
                rules = new CharacterRules(Compendium.Current);
            }
            if (store == null) store = new CharacterStore(Path.Combine(Application.persistentDataPath, "Characters"));
        }
    }
}
