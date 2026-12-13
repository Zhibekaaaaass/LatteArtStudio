# Latte Art Studio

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
