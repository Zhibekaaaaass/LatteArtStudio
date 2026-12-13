# Latte Art Studio

**Studio:** Latte Lab Studio  |  **Genre:** 2D casual / simulation  |  **Platform:** Android (portrait)
**Engine:** Unity 6000.6.0f1 (Unity 6)  |  **Language:** C#

Pour milk into espresso with your finger and trace latte art patterns (heart, tulip, rosetta and more).
Main menu -> 9 levels -> **win** (1-3 stars, next level unlocks) or **lose** (score below the 1-star threshold). Progress is saved.

## Team and ownership (one system per person)

| Member | Own system | Main files |
|---|---|---|
| Tangyt Zhibek (captain) | **Levels + balance** (also score validation and the save system) | `Data/LevelData.cs`, `Data/GameConfig.cs`, `Gameplay/PatternLibrary.cs`, `LatteCanvas.Evaluate`, `Core/SaveSystem.cs`, `Editor/LatteArtSetup.cs` |
| Zhaylaubayev Mansur | **Player + controls** (milk pouring, touch input, game feel) | `Gameplay/LatteCanvas.cs` (`Stamp`, textures), `UI/GameController.cs` (`Update`, `Pour`, `ReadPointer`), pitcher and stream visuals |
| Nurzhanuly Arman | **Sound + UI + languages** (menus, HUD, pause, EN / RU / KZ, volume) | `Localization/Loc.cs`, `UI/UIKit.cs`, `UI/GameController.UI.cs`, `Audio/AudioManager.cs` |

Branches: `feature/levels-balance`, `feature/pouring-controls`, `feature/ui-audio-lang`; merged into `main` by pull requests.
Personal notes on AI help and fixes: see `DECISIONS.md`.

## Gameplay and controls
- One finger: drag over the coffee to pour milk. Slow = wide pour, fast = thin line, holding still = milk pools.
- The golden outline is the target. The milk bar shows how much milk is left; FINISH ends the round early.
- Score = overlap / (target + 0.6 x overflow), 0-100. Stars: thresholds per level (see data assets).
- Pause menu: resume, retry, levels, music and SFX volume. Android Back button: pause / go back.
- Languages: English, Russian, Kazakh (Settings). Reset progress is in Settings (two taps).

## Individual contributions

### Tangyt Zhibek - Levels + balance, saves, integration (`feature/levels-balance`)
- Level data as ScriptableObjects: `LevelData` (pattern, milk budget, star thresholds) and `GameConfig` (brush, overflow penalty, level order); menu "Create Data Assets".
- Nine levels with a difficulty curve, scoring formula and win / lose rule.
- Robust save system (`SaveSystem.cs`): temp file, `.bak` backup, broken file renamed to `.corrupt`.
- Android setup, debug and signed build scripts (`Editor/LatteArtSetup.cs`), `.gitignore`, documentation, repository and pull requests.

### Zhaylaubayev Mansur - Player + controls (`feature/pouring-controls`)
Implemented the **Player + controls** system (`Gameplay/LatteCanvas.cs`, `GameController.Pour/Update`):
- Touch input handling and screen-to-cup coordinate conversion (`GameController.Pour`).
- Texture-based milk drawing (`LatteCanvas.Stamp`) with frame-to-frame path interpolation to prevent gaps on fast swipes.
- Velocity-based brush radius scaling (`brushMin` / `brushMax` from `GameConfig`) along with pitcher and milk stream visuals.
- UI hit filtering so tapping HUD or pause buttons does not trigger milk pouring.

### Nurzhanuly Arman - Sound + UI + languages (`feature/ui-audio-lang`)
**Responsibility:** sound, user interface and localization.

- **User interface:** main menu, settings, pause and resume, gameplay HUD, victory and defeat screens, localized text in all screens.
- **Audio:** background music and sound effects, separate music and SFX volume, audio settings saved and restored.
- **Localization:** English, Russian and Kazakh; one central dictionary; translations for menus, buttons, gameplay instructions and level names; dynamic updates through `Loc.Changed` and the `LocText` component; selected language saved through `SaveSystem`; formatted strings for scores, stars and percentages; language index validation.

| File | Responsibility |
|---|---|
| `Assets/Scripts/Localization/Loc.cs` | Translation dictionary, language selection, dynamic text updates |
| `Assets/Scripts/UI/UIKit.cs` | User interface components |
| `Assets/Scripts/UI/GameController.UI.cs` | Menus, settings, pause and gameplay interface |
| `Assets/Scripts/Audio/AudioManager.cs` | Music, sound effects and volume management |

The localization system uses a centralized dictionary instead of text hard-coded in UI elements. Each key has English, Russian and Kazakh versions. When the language changes, the choice is saved and subscribed UI components are notified by an event, so all text updates at once.

## Levels (default balance, editable in data assets)
| # | Pattern | Milk (s) | 1 star | 2 stars | 3 stars |
|---|---|---|---|---|---|
| 1 | Classic Heart | 22 | 32 | 55 | 76 |
| 2 | Double Heart | 22 | 34 | 57.5 | 77.4 |
| 3 | Tulip | 20 | 36 | 60 | 78.8 |
| 4 | Tulip Trio | 20 | 38 | 62.5 | 80.2 |
| 5 | Rosetta | 18 | 40 | 65 | 81.6 |
| 6 | Fern Rosetta | 18 | 42 | 67.5 | 83 |
| 7 | Blossom | 18 | 44 | 70 | 84.4 |
| 8 | Butterfly | 17 | 46 | 72.5 | 85.8 |
| 9 | Heart Rosetta | 16 | 48 | 75 | 86 |

## How to open and run
1. Install Unity 6000.6.0f1 with **Android Build Support** (OpenJDK + Android SDK & NDK Tools). Clone the repository to a folder outside OneDrive (for example `C:\Projects\LatteArtStudio`).
2. Open the project in Unity Hub. First import takes several minutes. If a dialog asks for the Microsoft GDK package, choose No (not needed).
3. Menu **Latte Art > 1. Setup Project** (creates the scene, Android settings, icon and the data assets). Accept the restart if Unity asks.
4. Open `Assets/Scenes/Main.unity` and press Play. No other scene setup is needed: `GameBootstrap` creates camera, UI and audio from code.
5. Android build: **File > Build Profiles > Android > Switch Platform**, then **Latte Art > 2b. Build debug APK** (`Builds/LatteArtStudio_debug.apk`).
6. Signed release (APK + AAB): set the environment variables from `Docs/RELEASE_GUIDE.md`, then **Latte Art > 2. Build SIGNED APK + AAB**. The keystore is never stored in the repository.

## Architecture
`GameBootstrap` -> `GameController` (states: Menu, Levels, Playing, Paused, Result, Settings)
- numbers come from data assets: `GameConfig` (brush, penalty, level order) and `LevelData` (pattern, milk budget, star thresholds), loaded from `Assets/Resources`
- `PatternLibrary` (shapes) -> `LatteCanvas` (256 x 256 texture painter, scoring)
- `SaveSystem` (JSON), `Loc` (3 languages), `AudioManager` (generated sounds), `UIKit` (uGUI built in code)
- One round: touch -> `Pour()` -> `LatteCanvas.Stamp()` -> FINISH -> `Evaluate()` -> `LevelData.StarsFor()` -> `SaveSystem.Submit()` -> result screen.

## Save file
`Application.persistentDataPath/latte_save.json` (Windows editor: `AppData/LocalLow/Latte Lab Studio/Latte Art Studio/`; Android: `Android/data/com.lattelabstudio.latteartstudio/files/`).
Written through a temp file with a `.bak` copy. A broken file is renamed to `.corrupt` and the game starts with fresh progress (no crash).

## Build settings
Android, portrait, minSdk 26 (Android 8.0), IL2CPP, ARMv7 + ARM64, package `com.lattelabstudio.latteartstudio`, version 1.0.
Input: works with the old Input Manager and the new Input System.

## Testing
Tested on two Android phones with the APK build (gameplay shown in the demo videos). The full checklist is in `Docs/TEST_CHECKLIST.md`:
menu, level flow, win and lose screens, pause, three languages, save and load, Back button.

## Store page and privacy
Store page draft: `Docs/STORE_PAGE.md` and `Docs/Store_Page_and_Privacy.pdf`; icon: `Docs/store_icon_512.png`; privacy policy: `Docs/PRIVACY_POLICY.md`.
The game collects no data, has no ads and no purchases, does not use the internet and requests no permissions.

## Asset licences
- No third-party art, audio, fonts files or code packages are included.
- Cup, pitcher, stars and buttons are drawn by our code at runtime; music and sounds are generated by our code.
- App icon `Assets/Art/AppIcon.png`: made by the team.
- Fonts: Unity built-in LegacyRuntime font (Liberation Sans, SIL Open Font License) with the system font as a fallback.
- Translations (English, Russian, Kazakh) written by the team.
- Unity packages come from the standard Unity 2D template (Unity license).

## Known limits
- Sounds are synthesized and simple; real recordings would sound better.
- `GameController.DebugClick` prints a log line for every tap (diagnostic); it is harmless and can be removed.
- Tested on two Android phones.
