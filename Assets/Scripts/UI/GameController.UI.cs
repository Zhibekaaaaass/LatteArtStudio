using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LatteArt
{
    /// <summary>Owner: Nurzhanuly Arman. Builds every screen in code: menu, level select, settings, HUD, result.</summary>
    public partial class GameController
    {
        Canvas canvas; RectTransform safeRoot;
        GameObject menuPanel, levelsPanel, settingsPanel, gamePanel, resultPanel, pausePanel;
        RectTransform gameRect, coffeeRect, pitcherRect, stream, milkFillRect, levelGrid, resultMenuBtnRect;
        Text levelTitle, starsTotalText, resultTitle, resultVerdict, resultScore, resultInfo, resultBest, langLabel;
        LocText resetLoc;
        readonly List<Slider> musicSliders = new List<Slider>(), sfxSliders = new List<Slider>();
        Image[] resultStars = new Image[3];
        Button nextBtn;
        bool resetArmed;

        static readonly Vector2 V0 = Vector2.zero;

        RectTransform Panel(string name)
        {
            var r = UIKit.Node(name, safeRoot);
            UIKit.Stretch(r);
            return r;
        }

        void BuildAll()
        {
            if (Camera.main == null)
            {
                var cg = new GameObject("Main Camera"); cg.tag = "MainCamera";
                var cam = cg.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = UIKit.Cream; cam.orthographic = true;
            }
#if UNITY_2023_1_OR_NEWER
            if (FindFirstObjectByType<AudioListener>() == null)
#else
            if (FindObjectOfType<AudioListener>() == null)
#endif
                Camera.main.gameObject.AddComponent<AudioListener>();
#if UNITY_2023_1_OR_NEWER
            var es = FindFirstObjectByType<EventSystem>();
#else
            var es = FindObjectOfType<EventSystem>();
#endif
            if (es == null)
            {
                var eg = new GameObject("EventSystem");
                eg.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                eg.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                eg.AddComponent<StandaloneInputModule>();
#endif
            }

            var cgo = new GameObject("Canvas");
            cgo.transform.SetParent(transform, false);
            canvas = cgo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = ((float)Screen.height / Screen.width) < (1920f / 1080f) ? 1f : 0f;
            cgo.AddComponent<GraphicRaycaster>();

            // background
            var bg = UIKit.Node("Background", cgo.transform); UIKit.Stretch(bg);
            var bgi = bg.gameObject.AddComponent<Image>(); bgi.color = UIKit.Cream; bgi.raycastTarget = false;
            UIKit.Img(bg, "Blob1", UIKit.Circle, new Color(0.78f, 0.49f, 0.25f, 0.10f), new Vector2(1300, 1300), new Vector2(-450, 900));
            UIKit.Img(bg, "Blob2", UIKit.Circle, new Color(0.36f, 0.62f, 0.45f, 0.08f), new Vector2(1000, 1000), new Vector2(500, -900));

            safeRoot = UIKit.Node("SafeArea", cgo.transform);
            Rect sa = Screen.safeArea;
            safeRoot.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            safeRoot.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
            safeRoot.offsetMin = safeRoot.offsetMax = V0;

            latte = new LatteCanvas();
            menuLatte = new LatteCanvas();

            BuildMenu(); BuildLevels(); BuildSettings(); BuildGame(); BuildResult(); BuildPause();
        }

        // ---------- cup ----------
        void BuildCup(Transform parent, Vector2 pos, float size, Texture coffeeTex, Texture targetTex, out RectTransform coffeeRt)
        {
            var holder = UIKit.Node("Cup", parent); holder.anchoredPosition = pos;
            Vector2 S(float k) { return new Vector2(size * k, size * k); }
            Color saucer = new Color(0.95f, 0.92f, 0.88f);
            UIKit.Img(holder, "Shadow", UIKit.Circle, new Color(0, 0, 0, 0.12f), S(1.22f), new Vector2(0, -14));
            UIKit.Img(holder, "Saucer", UIKit.Circle, saucer, S(1.22f), V0);
            UIKit.Img(holder, "SaucerRing", UIKit.Circle, new Color(0.9f, 0.87f, 0.82f), S(1.08f), V0);
            UIKit.Img(holder, "Handle", UIKit.Circle, Color.white, new Vector2(size * 0.23f, size * 0.18f), new Vector2(size * 0.53f, 0));
            UIKit.Img(holder, "HandleHole", UIKit.Circle, new Color(0.9f, 0.87f, 0.82f), new Vector2(size * 0.12f, size * 0.085f), new Vector2(size * 0.575f, 0));
            UIKit.Img(holder, "Rim", UIKit.Circle, Color.white, S(1.0f), V0);
            UIKit.Img(holder, "RimIn", UIKit.Circle, new Color(0.93f, 0.91f, 0.88f), S(0.95f), V0);

            var c = UIKit.Node("Coffee", holder); c.sizeDelta = S(0.9f);
            var ci = c.gameObject.AddComponent<RawImage>(); ci.texture = coffeeTex; ci.raycastTarget = false;
            coffeeRt = c;
            if (targetTex != null)
            {
                var t = UIKit.Node("Target", holder); t.sizeDelta = S(0.9f);
                var ti = t.gameObject.AddComponent<RawImage>(); ti.texture = targetTex; ti.raycastTarget = false;
            }
        }

        // ---------- main menu ----------
        void BuildMenu()
        {
            var p = Panel("Menu"); menuPanel = p.gameObject;
            UIKit.LocLabel(p, "title1", 150, UIKit.Espresso, new Vector2(0, 800), new Vector2(1060, 190));
            UIKit.LocLabel(p, "title2", 100, UIKit.Caramel, new Vector2(0, 672), new Vector2(1060, 130));
            menuLatte.ShowPatternArt(PatternLibrary.Get(PatternType.Heart));
            RectTransform dummy;
            BuildCup(p, new Vector2(0, 200), 640f, menuLatte.CoffeeTex, null, out dummy);
            UIKit.LocBtn(p, "play", new Vector2(0, -290), new Vector2(560, 150), UIKit.Mint, ShowLevels, 68);
            UIKit.LocBtn(p, "settings", new Vector2(0, -480), new Vector2(560, 130), UIKit.Caramel, ShowSettings, 52);
            UIKit.LocBtn(p, "quit", new Vector2(0, -650), new Vector2(560, 120), UIKit.Stone, Application.Quit, 48);
            UIKit.Label(p, "Latte Lab Studio  -  v1.0", 32, new Color(0.24f, 0.14f, 0.09f, 0.6f), new Vector2(0, -850), new Vector2(900, 60), FontStyle.Normal);
        }

        // ---------- level select ----------
        void BuildLevels()
        {
            var p = Panel("Levels"); levelsPanel = p.gameObject;
            UIKit.LocLabel(p, "select_level", 90, UIKit.Espresso, new Vector2(0, 790), new Vector2(1000, 120));
            starsTotalText = UIKit.Label(p, "", 44, UIKit.Caramel, new Vector2(0, 700), new Vector2(1000, 70));
            levelGrid = UIKit.Node("Grid", p);
            UIKit.LocBtn(p, "back", new Vector2(0, -790), new Vector2(420, 120), UIKit.Caramel, ShowMenu, 52);
        }

        void RebuildLevelGrid()
        {
            foreach (Transform c in levelGrid) Destroy(c.gameObject);
            for (int i = 0; i < LevelCount; i++)
            {
                int idx = i;
                bool unlocked = SaveSystem.IsUnlocked(i);
                Vector2 pos = new Vector2((i % 3 - 1) * 340f, 430f - (i / 3) * 430f);
                var b = UIKit.Btn(levelGrid, null, pos, new Vector2(310, 390), unlocked ? UIKit.Caramel : UIKit.Stone,
                    () => { if (SaveSystem.IsUnlocked(idx)) StartLevel(idx); });
                UIKit.Label(b.transform, (i + 1).ToString(), 120, Color.white, new Vector2(0, 90), new Vector2(290, 140));
                UIKit.Label(b.transform, Loc.T(cfg.levels[i].NameKey), 36, Color.white, new Vector2(0, -35), new Vector2(280, 100), FontStyle.Bold, true);
                if (unlocked)
                {
                    int st = SaveSystem.Data.stars[i];
                    for (int s = 0; s < 3; s++)
                        UIKit.Img(b.transform, "Star", UIKit.Star, s < st ? UIKit.Gold : new Color(0.3f, 0.2f, 0.12f, 0.35f),
                            new Vector2(76, 76), new Vector2((s - 1) * 86f, -135f));
                }
                else UIKit.Label(b.transform, Loc.T("locked"), 40, new Color(1, 1, 1, 0.9f), new Vector2(0, -135), new Vector2(280, 60));
            }
        }

        // ---------- shared volume sliders (settings + pause) ----------
        void BuildVolume(Transform parent, float yMusicLabel, float ySlider1, float ySfxLabel, float ySlider2, float width)
        {
            UIKit.LocLabel(parent, "music", 48, UIKit.Espresso, new Vector2(0, yMusicLabel), new Vector2(width, 70));
            musicSliders.Add(UIKit.Slide(parent, new Vector2(0, ySlider1), new Vector2(width, 100), SaveSystem.Data.music,
                v => { SaveSystem.Data.music = v; AudioManager.ApplyVolumes(); }));
            UIKit.LocLabel(parent, "sfx", 48, UIKit.Espresso, new Vector2(0, ySfxLabel), new Vector2(width, 70));
            sfxSliders.Add(UIKit.Slide(parent, new Vector2(0, ySlider2), new Vector2(width, 100), SaveSystem.Data.sfx,
                v => { SaveSystem.Data.sfx = v; }));
        }

        void SyncSliders()
        {
            foreach (var s in musicSliders) s.SetValueWithoutNotify(SaveSystem.Data.music);
            foreach (var s in sfxSliders) s.SetValueWithoutNotify(SaveSystem.Data.sfx);
        }

        // ---------- settings ----------
        void BuildSettings()
        {
            var p = Panel("Settings"); settingsPanel = p.gameObject;
            UIKit.LocLabel(p, "settings", 100, UIKit.Espresso, new Vector2(0, 720), new Vector2(1000, 130), true);
            BuildVolume(p, 540, 450, 320, 230, 820);
            UIKit.LocLabel(p, "language", 48, UIKit.Espresso, new Vector2(0, 80), new Vector2(820, 70));
            var lb = UIKit.Btn(p, "", new Vector2(0, -30), new Vector2(560, 120), UIKit.Mint, CycleLanguage, 52);
            langLabel = UIKit.Label(lb.transform, "", 52, Color.white, Vector2.zero, new Vector2(520, 100));
            var rb = UIKit.Btn(p, "", new Vector2(0, -290), new Vector2(700, 120), UIKit.Rose, OnResetClicked, 44);
            resetLoc = UIKit.LocLabel(rb.transform, "reset", 44, Color.white, Vector2.zero, new Vector2(660, 100), true);
            UIKit.LocBtn(p, "back", new Vector2(0, -620), new Vector2(420, 120), UIKit.Caramel, LeaveSettings, 52);
        }

        void OnResetClicked()
        {
            if (!resetArmed) { resetArmed = true; resetLoc.Set("reset_confirm"); return; }
            SaveSystem.ResetProgress(); resetArmed = false; resetLoc.Set("reset_done");
        }

        // ---------- gameplay HUD ----------
        void BuildGame()
        {
            var p = Panel("Game"); gamePanel = p.gameObject; gameRect = p;
            UIKit.LocBtn(p, "pause", new Vector2(-340, 850), new Vector2(300, 110), UIKit.Caramel, Pause, 44);
            UIKit.LocBtn(p, "retry", new Vector2(340, 850), new Vector2(300, 110), UIKit.Caramel, () => StartLevel(levelIndex), 44);
            levelTitle = UIKit.Label(p, "", 64, UIKit.Espresso, new Vector2(0, 730), new Vector2(1000, 100));
            UIKit.LocLabel(p, "hint", 34, new Color(0.24f, 0.14f, 0.09f, 0.75f), new Vector2(0, 640), new Vector2(1040, 80), false, FontStyle.Normal);

            BuildCup(p, new Vector2(0, 60), 820f, latte.CoffeeTex, latte.TargetTex, out coffeeRect);

            UIKit.LocLabel(p, "milk", 36, UIKit.Espresso, new Vector2(0, -500), new Vector2(400, 50), true);
            var barBg = UIKit.Img(p, "MilkBg", UIKit.Rounded, new Color(0.85f, 0.78f, 0.70f), new Vector2(800, 56), new Vector2(0, -560));
            var fill = UIKit.Img(barBg.transform, "MilkFill", UIKit.Rounded, UIKit.MilkWhite, V0, V0);
            milkFillRect = fill.rectTransform;
            milkFillRect.anchorMin = V0; milkFillRect.anchorMax = Vector2.one;
            milkFillRect.offsetMin = new Vector2(6, 6); milkFillRect.offsetMax = new Vector2(-6, -6);

            UIKit.LocBtn(p, "finish", new Vector2(0, -720), new Vector2(560, 130), UIKit.Mint, Finish, 58);

            var st = UIKit.Img(p, "Stream", UIKit.Rounded, new Color(1f, 0.99f, 0.95f, 0.95f), new Vector2(14, 190), V0);
            stream = st.rectTransform; stream.pivot = new Vector2(0.5f, 0f);
            var pi = UIKit.Img(p, "Pitcher", UIKit.Pitcher, new Color(1, 1, 1, 0.92f), new Vector2(256, 256), V0);
            pitcherRect = pi.rectTransform;
            pitcherRect.pivot = new Vector2(UIKit.PitcherTip.x / UIKit.PitcherTexSize, UIKit.PitcherTip.y / UIKit.PitcherTexSize);
            stream.gameObject.SetActive(false);
        }

        // ---------- pause ----------
        void BuildPause()
        {
            var p = Panel("Pause"); pausePanel = p.gameObject;
            UIKit.Img(p, "Dim", null, new Color(0, 0, 0, 0.6f), new Vector2(3000, 4000), V0, true);
            UIKit.Img(p, "Card", UIKit.Rounded, UIKit.Cream, new Vector2(860, 1260), V0, true);
            UIKit.LocLabel(p, "pause", 100, UIKit.Espresso, new Vector2(0, 490), new Vector2(760, 130), true);
            UIKit.LocBtn(p, "resume", new Vector2(0, 310), new Vector2(580, 120), UIKit.Mint, Resume, 52);
            UIKit.LocBtn(p, "retry", new Vector2(0, 160), new Vector2(580, 110), UIKit.Caramel, () => StartLevel(levelIndex), 48);
            UIKit.LocBtn(p, "levels", new Vector2(0, 20), new Vector2(580, 110), UIKit.Stone, ShowLevels, 48);
            BuildVolume(p, -170, -250, -380, -460, 680);
        }

        // ---------- result popup (win / lose) ----------
        void BuildResult()
        {
            var p = Panel("Result"); resultPanel = p.gameObject;
            UIKit.Img(p, "Dim", null, new Color(0, 0, 0, 0.6f), new Vector2(3000, 4000), V0, true);
            UIKit.Img(p, "Card", UIKit.Rounded, UIKit.Cream, new Vector2(860, 1060), V0, true);
            resultTitle = UIKit.Label(p, "", 100, UIKit.Espresso, new Vector2(0, 410), new Vector2(780, 130));
            resultVerdict = UIKit.Label(p, "", 44, UIKit.Mint, new Vector2(0, 320), new Vector2(780, 70));
            for (int i = 0; i < 3; i++)
                resultStars[i] = UIKit.Img(p, "Star" + i, UIKit.Star, UIKit.Gold, new Vector2(190, 190), new Vector2((i - 1) * 220f, 170f));
            resultScore = UIKit.Label(p, "", 80, UIKit.Caramel, new Vector2(0, 10), new Vector2(780, 110));
            resultInfo = UIKit.Label(p, "", 38, UIKit.Espresso, new Vector2(0, -70), new Vector2(780, 60), FontStyle.Normal);
            resultBest = UIKit.Label(p, "", 40, UIKit.Mint, new Vector2(0, -135), new Vector2(780, 60));
            UIKit.LocBtn(p, "retry", new Vector2(-210, -290), new Vector2(340, 120), UIKit.Caramel, () => StartLevel(levelIndex), 50);
            nextBtn = UIKit.LocBtn(p, "next", new Vector2(210, -290), new Vector2(340, 120), UIKit.Mint, () => StartLevel(levelIndex + 1), 50);
            var mb = UIKit.LocBtn(p, "levels", new Vector2(0, -420), new Vector2(340, 100), UIKit.Stone, ShowLevels, 44);
            resultMenuBtnRect = mb.GetComponent<RectTransform>();
        }
    }
}
