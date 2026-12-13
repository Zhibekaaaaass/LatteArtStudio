using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LatteArt
{
    /// <summary>
    /// Game flow (menu / levels / play / pause / result), touch input, milk pouring and scoring glue.
    /// Pouring + input: Mansur. Scoring/progression: Tangyt. UI screens: Arman (GameController.UI.cs).
    /// Reads all numbers from GameConfig / LevelData data assets.
    /// </summary>
    public partial class GameController : MonoBehaviour
    {
        enum State { Menu, Levels, Playing, Paused, Result, Settings }
        State state;

        LatteCanvas latte, menuLatte;
        GameConfig cfg;
        LevelData level;
        Pattern pattern;
        int levelIndex;
        float milkLeft = 1f, smoothSpeed, still;
        Vector2 lastPos;
        bool wasPouring, inputBlocked;

        int LevelCount { get { return Mathf.Min(cfg.levels.Length, SaveSystem.MaxLevels); } }

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.Portrait;
            SaveSystem.Load();
            Loc.Init();
            cfg = GameConfig.Instance;
            UIKit.Init();
            AudioManager.Create(gameObject);
            BuildAll();
            ShowMenu();
        }

        void OnApplicationPause(bool paused)
        {
            if (!paused) return;
            if (state == State.Playing) Pause();
            if (SaveSystem.Data != null) SaveSystem.Save();
        }
        void OnApplicationQuit() { SaveSystem.Save(); }

        // ---------------- navigation ----------------
        void HideAll()
        {
            menuPanel.SetActive(false); levelsPanel.SetActive(false); settingsPanel.SetActive(false);
            gamePanel.SetActive(false); resultPanel.SetActive(false); pausePanel.SetActive(false);
            AudioManager.SetPouring(false);
        }

        void ShowMenu() { HideAll(); menuPanel.SetActive(true); state = State.Menu; }

        void ShowLevels()
        {
            HideAll(); RebuildLevelGrid();
            starsTotalText.text = Loc.T("stars_total", SaveSystem.TotalStars(), LevelCount * 3);
            levelsPanel.SetActive(true); state = State.Levels;
        }

        void ShowSettings()
        {
            HideAll(); SyncSliders(); langLabel.text = Loc.LangNames[Loc.Lang];
            settingsPanel.SetActive(true); state = State.Settings;
            resetArmed = false; resetLoc.Set("reset");
        }

        void LeaveSettings() { SaveSystem.Save(); ShowMenu(); }

        void CycleLanguage()
        {
            Loc.Set((Loc.Lang + 1) % 3);
            langLabel.text = Loc.LangNames[Loc.Lang];
        }

        void StartLevel(int i)
        {
            if (i < 0 || i >= LevelCount) { ShowLevels(); return; }
            levelIndex = i;
            level = cfg.levels[i];
            pattern = PatternLibrary.Get(level.pattern);
            latte.SetPattern(pattern);
            latte.Clear(); latte.Apply();
            milkLeft = 1f; UpdateMilkBar();
            levelTitle.text = (i + 1) + ". " + Loc.T(level.NameKey);
            HideAll();
            gamePanel.SetActive(true);
            pitcherRect.anchoredPosition = new Vector2(120f, 560f);
            stream.gameObject.SetActive(false);
            state = State.Playing;
            wasPouring = false; inputBlocked = true; smoothSpeed = 0f; still = 0f;
        }

        void Pause()
        {
            if (state != State.Playing) return;
            state = State.Paused;
            wasPouring = false;
            stream.gameObject.SetActive(false);
            AudioManager.SetPouring(false);
            SyncSliders();
            pausePanel.SetActive(true);
        }

        void Resume()
        {
            if (state != State.Paused) return;
            pausePanel.SetActive(false);
            state = State.Playing;
            inputBlocked = true;   // ignore the touch that pressed Resume until it is released
        }

        void UpdateMilkBar()
        {
            milkFillRect.anchorMax = new Vector2(Mathf.Max(0.001f, milkLeft), 1f);
        }

        // ---------------- per-frame ----------------
        void Update()
        {
            if (BackPressed()) HandleBack();

            bool down, pressedNow; Vector2 sp; int fingerId;
            ReadPointer(out down, out pressedNow, out sp, out fingerId);
            if (pressedNow) DebugClick(sp);   // diagnostic: remove when everything works
            if (state != State.Playing) return;

            if (pressedNow)
                inputBlocked = EventSystem.current != null &&
                    (fingerId >= 0 ? EventSystem.current.IsPointerOverGameObject(fingerId) : EventSystem.current.IsPointerOverGameObject());
            if (!down) inputBlocked = false;

            if (down && !inputBlocked && milkLeft > 0f)
            {
                Pour(sp);
            }
            else
            {
                wasPouring = false; smoothSpeed = 0f; still = 0f;
                stream.gameObject.SetActive(false);
                AudioManager.SetPouring(false);
            }
        }



        // Diagnostic: prints what is under the pointer and which input module is active.
        void DebugClick(Vector2 pos)
        {
            var es = EventSystem.current;
            if (es == null) { Debug.LogWarning("[Click] NO EventSystem"); return; }
            var res = new List<RaycastResult>();
            es.RaycastAll(new PointerEventData(es) { position = pos }, res);
            Debug.Log("[Click] pos=" + pos + "  top hit=" + (res.Count == 0 ? "NOTHING" : res[0].gameObject.name + " (parent " + res[0].gameObject.transform.parent.name + ")") +
                      "  module=" + (es.currentInputModule == null ? "NONE" : es.currentInputModule.GetType().Name));
        }

        // Works with the old Input Manager AND the new Input System (Unity 6 default).
        static bool BackPressed()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var k = UnityEngine.InputSystem.Keyboard.current;
            return k != null && k.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        static void ReadPointer(out bool down, out bool pressedNow, out Vector2 pos, out int fingerId)
        {
            down = false; pressedNow = false; pos = Vector2.zero; fingerId = -1;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var ts = UnityEngine.InputSystem.Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.isPressed)
            {
                down = true;
                pressedNow = ts.primaryTouch.press.wasPressedThisFrame;
                pos = ts.primaryTouch.position.ReadValue();
                fingerId = ts.primaryTouch.touchId.ReadValue();
                return;
            }
            var m = UnityEngine.InputSystem.Mouse.current;
            if (m != null)
            {
                down = m.leftButton.isPressed;
                pressedNow = m.leftButton.wasPressedThisFrame;
                pos = m.position.ReadValue();
            }
#else
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                down = t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
                pressedNow = t.phase == TouchPhase.Began;
                pos = t.position; fingerId = t.fingerId;
            }
            else
            {
                down = Input.GetMouseButton(0);
                pressedNow = Input.GetMouseButtonDown(0);
                pos = Input.mousePosition;
            }
#endif
        }

        /// <summary>Core mechanic: converts touch position to cup space, stamps milk along the finger path.</summary>
        void Pour(Vector2 screenPos)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(coffeeRect, screenPos, null, out local);
            Vector2 cp = local / (coffeeRect.rect.width * 0.5f);
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            if (!wasPouring) { lastPos = cp; smoothSpeed = 0f; still = 0f; }

            float dist = (cp - lastPos).magnitude;
            smoothSpeed = Mathf.Lerp(smoothSpeed, dist / dt, 0.25f);
            still = smoothSpeed < cfg.poolingStillSpeed ? still + dt : 0f;

            // slow = fat pour, fast = thin line, holding still = pooling (all numbers from GameConfig)
            float r = Mathf.Lerp(cfg.brushMax, cfg.brushMin, Mathf.Clamp01(smoothSpeed / cfg.speedForThinBrush))
                      + cfg.poolingBonus * Mathf.Clamp01(still * cfg.poolingRamp);
            float stepLen = Mathf.Max(0.01f, r * 0.35f);
            int n = Mathf.Max(1, Mathf.CeilToInt(dist / stepLen));
            for (int k = 1; k <= n; k++) latte.Stamp(Vector2.Lerp(lastPos, cp, k / (float)n), r);
            latte.Apply();
            lastPos = cp; wasPouring = true;

            Vector2 pl;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(gameRect, screenPos, null, out pl);
            pitcherRect.anchoredPosition = pl + new Vector2(0f, 190f);
            stream.gameObject.SetActive(true);
            stream.anchoredPosition = pl;
            stream.sizeDelta = new Vector2(10f + r * 110f + Mathf.Sin(Time.time * 40f) * 1.5f, 190f);

            AudioManager.SetPouring(true);
            milkLeft -= dt / level.pourSeconds;
            if (milkLeft <= 0f) { milkLeft = 0f; UpdateMilkBar(); Finish(); return; }
            UpdateMilkBar();
        }

        // ---------------- finish / scoring ----------------
        void Finish()
        {
            if (state != State.Playing) return;
            state = State.Result;
            stream.gameObject.SetActive(false);
            AudioManager.SetPouring(false);

            EvalResult res = latte.Evaluate(cfg.spillPenalty);
            int stars = level.StarsFor(res.score);   // 0 stars = LOSE, 1-3 = WIN
            int score = Mathf.RoundToInt(res.score);
            bool newBest = SaveSystem.Submit(levelIndex, stars, score);
            ShowResult(stars, score, res, newBest);
        }

        void HandleBack()
        {
            switch (state)
            {
                case State.Playing: Pause(); break;
                case State.Paused: Resume(); break;
                case State.Result: ShowLevels(); break;
                case State.Levels: ShowMenu(); break;
                case State.Settings: LeaveSettings(); break;
                case State.Menu: Application.Quit(); break;
            }
        }

        void ShowResult(int stars, int score, EvalResult res, bool newBest)
        {
            bool win = stars >= 1;
            resultTitle.text = Loc.T(win ? "win_" + stars : "lose_title");
            resultVerdict.text = Loc.T(win ? "level_win" : "level_fail");
            resultVerdict.color = win ? UIKit.Mint : UIKit.Rose;
            resultScore.text = Loc.T("score", score);
            resultInfo.text = Loc.T("cov", Mathf.RoundToInt(res.coverage), Mathf.RoundToInt(res.spill));
            resultBest.text = win
                ? (newBest ? Loc.T("new_best") + "   " : "") + Loc.T("best", SaveSystem.Data.best[levelIndex])
                : Loc.T("need_pass", Mathf.CeilToInt(level.oneStar));
            resultBest.color = win ? UIKit.Mint : UIKit.Rose;
            bool hasNext = win && levelIndex + 1 < LevelCount;
            nextBtn.gameObject.SetActive(hasNext);
            resultMenuBtnRect.anchoredPosition = hasNext ? new Vector2(0f, -420f) : new Vector2(210f, -290f);
            resultPanel.SetActive(true);
            if (win) AudioManager.Win(); else AudioManager.Fail();
            StartCoroutine(PopStars(stars));
        }

        IEnumerator PopStars(int earned)
        {
            for (int i = 0; i < 3; i++)
            {
                resultStars[i].rectTransform.localScale = Vector3.zero;
                resultStars[i].color = i < earned ? UIKit.Gold : new Color(0.3f, 0.25f, 0.2f, 0.45f);
            }
            for (int i = 0; i < 3; i++)
            {
                float t = 0f;
                while (t < 0.35f)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(t / 0.35f);
                    float s = i < earned ? 1f + 0.35f * Mathf.Sin(k * Mathf.PI) : 1f;
                    resultStars[i].rectTransform.localScale = Vector3.one * (Mathf.Min(1f, k * 1.4f) * s);
                    yield return null;
                }
                resultStars[i].rectTransform.localScale = Vector3.one;
                if (i < earned) yield return new WaitForSecondsRealtime(0.12f);
            }
        }
    }
}
