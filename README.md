# Latte Art Studio

feature/ui-audio-lang
![Latte Art Studio icon](Assets/Art/AppIcon.png)

Latte Art Studio is a 2D mobile simulation game in which players create latte art by pouring milk into espresso and tracing a target pattern. The game combines touch-based drawing, speed-sensitive pouring, accuracy-based scoring and progressive level unlocking.

| Project information | Details |
|---|---|
| Studio | Latte Lab Studio |
| Genre | 2D casual / simulation |
| Platform | Android, portrait orientation |
| Engine | Unity 6 — 6000.6.0f1 |
| Language | C# |
| Interface | Unity UI (uGUI) |
| Version | 1.0 (release configuration) |
| Android package | `com.lattelabstudio.latteartstudio` |
| Minimum Android API | 26 (Android 8.0), as configured by the setup script |
| Team | Tangyt Zhibek (captain), Zhaylaubayev Mansur, Nurzhanuly Arman |

## Gameplay

1. Select **Play** from the main menu and choose an unlocked level.
2. Drag a finger inside the cup to pour milk along the golden target outline. Slow movement produces a wide stroke, fast movement produces a thin stroke, and holding still creates a wider pool.
3. Monitor the remaining milk in the HUD. Select **Finish** or use the available milk to complete the attempt.
4. Review the score, coverage, overflow and earned stars. A result of at least one star unlocks the next level.
5. Retry the level to improve the score, or return to level selection.

## Features

- Nine progressively challenging latte art patterns with configurable milk budgets and star thresholds.
- Touch input on Android and mouse input for editor testing, with continuous texture-based strokes and UI hit filtering.
- Animated pitcher and milk stream, milk budget indicator, star ratings and win/lose results.
- Main menu, level selection, settings, gameplay HUD, pause and result screens.
- English, Russian and Kazakh localization, with event-driven updates of localized UI labels.
- Procedurally generated background music, pouring sounds, button clicks, victory and failure sounds.
- Separate music and sound effect controls in settings and pause menus.
- Local JSON storage of best scores, stars, volume preferences and language; progress reset preserves preferences.

## Level progression and scoring

| Level | Pattern | Milk budget (s) | 1 star | 2 stars | 3 stars |
|---:|---|---:|---:|---:|---:|
| 1 | Classic Heart | 22 | 32 | 55 | 76 |
| 2 | Double Heart | 22 | 34 | 57.5 | 77.4 |
| 3 | Tulip | 20 | 36 | 60 | 78.8 |
| 4 | Tulip Trio | 20 | 38 | 62.5 | 80.2 |
| 5 | Rosetta | 18 | 40 | 65 | 81.6 |
| 6 | Fern Rosetta | 18 | 42 | 67.5 | 83 |
| 7 | Blossom | 18 | 44 | 70 | 84.4 |
| 8 | Butterfly | 17 | 46 | 72.5 | 85.8 |
| 9 | Heart Rosetta | 16 | 48 | 75 | 86 |

The level values are stored in `Assets/Resources/Levels/`. The shared brush and scoring settings are stored in `Assets/Resources/GameConfig.asset`.

The score is calculated in `LatteCanvas.Evaluate`:

```text
Score = clamp(100 × covered target pixels / (target pixels + 0.6 × overflow pixels), 0, 100)
```

Only pixels with milk opacity greater than 0.5 count toward coverage or overflow. `LevelData.StarsFor` converts the unrounded score into a star rating. This rewards accurate coverage while penalizing milk outside the target.

## Team contributions

| Member | System ownership | Main source files (relative to `Assets/Scripts/`) |
|---|---|---|
| Tangyt Zhibek | Levels, balance, scoring, persistence and build integration | `Data/LevelData.cs`, `Data/GameConfig.cs`, `Gameplay/PatternLibrary.cs`, `Gameplay/LatteCanvas.cs` (`Evaluate`), `Core/SaveSystem.cs`; `Assets/Editor/LatteArtSetup.cs` |
| Zhaylaubayev Mansur | Player input, pouring mechanics and game feel | `UI/GameController.cs` (`Pour`, `Update`), `Gameplay/LatteCanvas.cs` (`Stamp`) |
| Nurzhanuly Arman | Sound, UI and localization | `Audio/AudioManager.cs`, `UI/UIKit.cs`, `UI/GameController.UI.cs`, `Localization/Loc.cs` |

### Tangyt Zhibek — Levels and balance

The level system defines pattern types, milk budgets and star thresholds through ScriptableObject assets. The scoring system evaluates coverage and overflow, and the save system stores best scores and progression. Editor tools configure the Android project and automate APK/AAB builds.

### Zhaylaubayev Mansur — Player and controls

The pouring system maps screen coordinates into cup coordinates, stamps soft milk marks into a texture and interpolates between consecutive positions to avoid gaps. Smoothed pointer velocity determines brush thickness, with additional pooling when the pointer remains nearly stationary. UI pointer filtering prevents gameplay input when interacting with interface controls.

### Nurzhanuly Arman — Sound, UI and localization

The UI system builds screens and reusable controls in C# with a scalable portrait canvas and safe-area anchors. `UIKit` provides buttons, labels, sliders and generated sprites. `GameController.UI` builds the menus, level grid, gameplay HUD, pause screen and results.

`Loc` stores translations by key in a centralized dictionary. `Loc.Set` saves the selected language and raises `Loc.Changed`; `LocText` subscribes to the event and refreshes active labels. Dynamic values such as scores and star totals use formatted translations.

`AudioManager` generates audio clips at runtime and plays music, pouring audio and one-shot effects through separate AudioSources. The volume sliders read and update shared save data; music changes are applied immediately, and sound effects use the selected SFX level. Settings are written to disk on the relevant save events.

System ownership describes the team's assigned responsibilities. The Git history and [DECISIONS.md](DECISIONS.md) provide separate records of documented work and development decisions.

## Architecture

```text
GameBootstrap
  └── GameController (navigation, input, level lifecycle)
      ├── GameConfig / LevelData (balance assets)
      ├── PatternLibrary → LatteCanvas (patterns, painting, scoring)
      ├── UIKit / GameController.UI (screens and controls)
      ├── Loc / LocText (translations)
      ├── AudioManager (runtime audio)
      └── SaveSystem (local JSON persistence)
```

Game states: `Menu`, `Levels`, `Playing`, `Paused`, `Result`, `Settings`.

`GameBootstrap` initializes the game after scene loading. The controller loads save data and initializes localization and audio before building the interface. Progress and preferences are stored in `Application.persistentDataPath/latte_save.json`. A temporary file and backup are used for saves; unreadable save files are quarantined with a `.corrupt` suffix, with backup or default data used when necessary.

## Open and build

### Run in Unity

1. Clone the repository using GitHub Desktop or Git.
2. Install Unity **6000.6.0f1** with Android Build Support, Android SDK/NDK and OpenJDK.
3. Add the repository folder (containing `Assets`, `Packages` and `ProjectSettings`) to Unity Hub and open it.
4. If initial scene/build configuration is needed, select **Latte Art > 1. Setup Project (scene + Android settings)**. This generates the main scene and configures Android settings; use it only when setup is required.
5. Open the main scene and press **Play**. Game initialization is handled by `GameBootstrap`.

### Android build

- Quick test: **Latte Art > 2b. Build debug APK (quick test)** → `Builds/LatteArtStudio_debug.apk`.
- Signed release: **Latte Art > 2. Build SIGNED APK + AAB (release)** → `Builds/LatteArtStudio.apk` and `Builds/LatteArtStudio.aab`.
- Release signing requires a private keystore and the environment variables described in [Docs/RELEASE_GUIDE.md](Docs/RELEASE_GUIDE.md). Never commit signing credentials.

## Testing and release status

The source project contains the gameplay, UI, audio, localization, save system and Android build tools. The controller requests a target frame rate of 60 FPS; this is a configuration value, not a measured performance result.

The repository snapshot does not contain completed device test results or APK/AAB binaries. The release verification procedure is documented in [Docs/TEST_CHECKLIST.md](Docs/TEST_CHECKLIST.md), including installation, level progression, touch accuracy, pause, localization, settings persistence, save recovery and FPS checks on three Android devices. Device models, Android versions and measured FPS are not reported without test evidence.

## Assets and dependencies

Gameplay sprites and audio are generated procedurally by the project's C# code. The application icon is stored at `Assets/Art/AppIcon.png`. Interface text uses OS dynamic fonts (Roboto, Noto Sans, Arial or Helvetica) with Unity's built-in `LegacyRuntime.ttf` as a fallback if font creation fails. The project uses Unity packages declared in `Packages/manifest.json`, including uGUI, Input System and URP. The source snapshot does not show integrated advertising or in-app purchase SDKs.

## Documentation

- [Development decisions and AI-assisted work](DECISIONS.md)
- [Android release guide](Docs/RELEASE_GUIDE.md)
- [Device testing checklist](Docs/TEST_CHECKLIST.md)
- [Store page information](Docs/STORE_PAGE.md)
- [Privacy policy source](Docs/PRIVACY_POLICY.md)

---

**Latte Lab Studio — Tangyt Zhibek, Zhaylaubayev Mansur and Nurzhanuly Arman.**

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
main
