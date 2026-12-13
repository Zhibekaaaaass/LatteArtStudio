# Development Decisions — Latte Art Studio

This log records reported AI-assisted development issues and their corresponding implementations. Source references identify the current implementation; they are not proof that a particular member authored an earlier code change. Documentation dates are distinguished from implementation dates where the latter are unavailable.

## Tangyt Zhibek — Levels, balance and saves

**Development branch:** `feature/levels-balance`

No completed personal AI-decision entries were present in the supplied repository history. This section is reserved for the captain’s own account; no AI prompts or mistakes are attributed to her without confirmation.

A separately verifiable repository change is commit `304e75d` (2026-12-13), recorded under Zhibek's name: it changed the font loading order in `UI/UIKit.cs` to try the built-in font first. The supplied latest main snapshot uses OS fonts first, with a built-in fallback. The history does not establish the AI prompt for that change.

## Zhaylaubayev Mansur — Player and controls

**Development branch:** `feature/pouring-controls`  
**Decision record:** `eb2e6b7` (2026-12-13)

| Date | What I asked the AI | What it got wrong | What I changed (file / commit) |
|---|---|---|---|
| 2026-12-13 | Map finger touch input to cup coordinates so milk pours where the player touches on Android | Treated raw screen pixels as cup UVs without normalizing to the cup bounds, causing the milk stream to appear offset from the finger on tall phone aspect ratios | `GameController.cs` (`Pour` / `Update`) — converted screen touch coordinates relative to the cup's actual bounds before calling `LatteCanvas.Stamp` |
| 2026-12-13 | Change milk stream thickness depending on finger movement speed (slow = wide pool, fast = thin line) | Used a fixed brush radius in `LatteCanvas` and hardcoded values instead of scaling dynamically, which felt flat compared to real pitcher control | `LatteCanvas.cs` (`Stamp`), `GameConfig` — mapped finger velocity between `brushMin` and `brushMax` so slow pours form a wide microfoam base and fast cuts draw thin lines |
| 2026-12-13 | Draw smooth continuous milk lines when swiping fast during rosetta wiggles or heart cuts | Stamped only one circle per `Update()` frame, leaving visible dotted gaps between stamps on fast finger movements | `LatteCanvas.cs` (`Stamp`) — added distance-based interpolation between the previous and current UV points to fill the stroke evenly |
| 2026-12-13 | Prevent milk from pouring when the player taps Pause or other HUD buttons | Processed touch input directly without checking UI raycasts, so pressing Pause accidentally spilled milk onto the espresso | `GameController.cs` (`Update` / `Pour`) — added a UI pointer check so taps over UI elements are ignored during pouring |

The entries above are preserved from Mansur's existing record. In the current source, velocity-to-radius calculation and distance-based interpolation are implemented in `UI/GameController.cs` (`Pour`), which calls `Gameplay/LatteCanvas.cs` (`Stamp`). The current Git snapshot records Mansur's decision and contribution documentation; it does not independently establish authorship of the earlier code.

## Nurzhanuly Arman — Sound, UI and languages

**Development branch:** `feature/ui-audio-lang`  
**Decision record:** `8800cb2` (2026-12-13)  
**Date convention:** 2026-12-13 is the documentation date, not a verified date for each original fix.

| Date recorded | What I asked the AI | What it got wrong | Resolution in the current source (file / method) |
|---|---|---|---|
| 2026-12-13 | Implement localization in English, Russian and Kazakh. | Some Kazakh letters appeared as square symbols. | `UI/UIKit.cs` — `LoadFont()` attempts dynamic OS fonts (Roboto, Noto Sans, Arial, Helvetica), then uses `LegacyRuntime.ttf` if font creation fails. `Label()` assigns the selected font to UI text. |
| 2026-12-13 | Implement separate music and sound effect volume controls that retain the selected values. | Music and sound volume settings were lost when the application restarted. | `UI/GameController.UI.cs` — `BuildVolume()` initializes sliders from `SaveSystem.Data.music` and `.sfx` and updates those fields. `SyncSliders()` synchronizes the settings and pause controls. `UI/GameController.cs` saves data when leaving settings, pausing the application or quitting. `Core/SaveSystem.cs` persists and reloads the JSON data; `Audio/AudioManager.cs` reads the stored levels for playback. |
| 2026-12-13 | Create UI buttons that support all three interface languages. | Longer translated labels did not fit inside some buttons. | `UI/UIKit.cs` — `Label()` enables `resizeTextForBestFit`, sets the minimum font size to 16 and the maximum to the requested size, and enables horizontal wrapping. `Btn()` and `LocBtn()` use these shared label helpers for button text. |

### Technical design

The current localization implementation uses a centralized translation dictionary instead of separate hardcoded translations in every button. `Loc.Set()` updates the saved language and invokes `Loc.Changed`; `LocText.Refresh()` retrieves and displays the selected translation. Audio preferences use the existing JSON save system rather than separate temporary slider values. Shared UI helpers apply font and sizing rules consistently across screens.

The three reported issues are grounded in Arman's account and the resolutions are grounded in the inspected source. The specific original fix commits and device retest results are not available in the supplied history; the implementation descriptions do not claim otherwise.
