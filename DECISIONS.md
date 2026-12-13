# Development Decisions — Latte Art Studio

feature/ui-audio-lang
This log records reported AI-assisted development issues and their corresponding implementations. Source references identify the current implementation; they are not proof that a particular member authored an earlier code change. Documentation dates are distinguished from implementation dates where the latter are unavailable.

## Tangyt Zhibek — Levels, balance and saves

**Development branch:** `feature/levels-balance`

No completed personal AI-decision entries were present in the supplied repository history. This section is reserved for the captain’s own account; no AI prompts or mistakes are attributed to her without confirmation.

A separately verifiable repository change is commit `304e75d` (2026-12-13), recorded under Zhibek's name: it changed the font loading order in `UI/UIKit.cs` to try the built-in font first. The supplied latest main snapshot uses OS fonts first, with a built-in fallback. The history does not establish the AI prompt for that change.

## Zhaylaubayev Mansur — Player and controls

**Development branch:** `feature/pouring-controls`  
**Decision record:** `eb2e6b7` (2026-12-13)
=======
How we used the AI, where it was wrong, and what we changed. Each member has their own section. Dates are 2026.

---
## Tangyt Zhibek - Levels + balance, saves, integration

| Date | What I asked the AI | What it got wrong | What I changed (file) |
|---|---|---|---|
| 12 Dec | Make the whole Latte Art Studio game from the concept document | The first version kept milk budget and star thresholds hard-coded in `PatternLibrary`, which the exam rubric does not allow | Moved all numbers to ScriptableObjects: `LevelData` (per level) and `GameConfig` (brush, penalty, level order); added the menu "Create Data Assets" in `LatteArtSetup.cs` |
| 12 Dec | Setup script for Android settings | It set minSdk 23; Unity 6 refuses anything below API 26 and the setup stopped with an error | Changed to `AndroidApiLevel26` in `LatteArtSetup.cs` |
| 12 Dec | Save system | The first version only had a try/catch; a broken file would silently reset progress | Atomic write through a temp file, `.bak` backup, broken file renamed to `.corrupt`, values clamped (`SaveSystem.cs`) |
| 13 Dec | Git setup | The project was inside OneDrive and the first repository was empty | Moved the project to `C:\Projects`, created one repository, added `.gitignore` (no `Library`, no keystore) |
| 13 Dec | Build to phone | After the laptop switched off, the compile cache was corrupt (`BadImageFormatException`) | Deleted the `Library` folder and let Unity rebuild it |

---
## Zhaylaubayev Mansur - Player + controls (pouring)

**Problem found in testing and fixed**

| Date | What the AI produced | What was wrong | What was changed (file) |
|---|---|---|---|
| 13 Dec | Touch and mouse read through the old `Input` class | Unity 6 uses the new Input System by default, so taps and clicks did nothing | `ReadPointer()` and `BackPressed()` for both input systems (`GameController.cs`) |

**Design decisions**
main

| Decision | Why | Alternative we rejected | File |
|---|---|---|---|
 feature/ui-audio-lang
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

| Brush radius depends on finger speed (slow = wide, fast = thin) and grows when the finger stays still | Imitates real latte pouring and gives the player control | A fixed brush size (no skill needed) | `GameController.Pour`, values in `GameConfig` |
| Stamps are placed along the segment between two frames | No gaps in the line when the finger moves fast | One stamp per frame at the touch point | `Pour`, `LatteCanvas.Stamp` |
| Milk is painted on a 256 x 256 CPU texture | Simple, fast enough on phones, easy to score | Particles or sprites for every drop (hard to compare with the target) | `LatteCanvas.cs` |
| A touch that starts on a button does not pour | The player can press PAUSE or FINISH without spilling milk | Pouring on every touch | `GameController.Update` |

---
## Nurzhanuly Arman - Sound + UI + languages

**Problems found in testing and fixed**

| Date | What the AI produced | What was wrong | What was changed (file) |
|---|---|---|---|
| 13 Dec | The game created its own camera | There was no `AudioListener`, so there was no sound and Unity showed a warning | Added an `AudioListener` in `BuildAll()` (`GameController.UI.cs`) |
| 13 Dec | System font loaded first | Text disappeared in the editor | Built-in font first, system font as fallback (`UIKit.LoadFont`) |
| 13 Dec | Kazakh translations in `Loc.cs` | The AI was unsure about some words, for example the fern rosetta level name | Used the safe wording "Жапырақты розетта" and kept all strings in one place for easy correction |

**Design decisions**

| Decision | Why | Alternative we rejected | File |
|---|---|---|---|
| All texts come from `Loc.T(key)` and `LocText` updates labels when the language changes | One place for English, Russian and Kazakh; the choice is saved | Separate scenes or texts per language | `Loc.cs` |
| Best-fit text in every label | Long Russian and Kazakh words must fit the buttons | Fixed font sizes (text overflows) | `UIKit.Label` |
| Pause menu has its own volume sliders | The player can change volume without leaving the level | Volume only in Settings | `GameController.UI.cs` |
| Sounds and music generated by code | No external audio files, no licence problems | Downloaded sound packs | `AudioManager.cs` |
 main
