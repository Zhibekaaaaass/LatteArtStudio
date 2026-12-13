# DECISIONS.md

Rule from the exam: write what you asked the AI, what it got **wrong**, and what **you changed**.

Every member writes ONLY their own real lines, in their own words, and commits them from their own branch.

Delete the hints in italics. Do not copy lines written for someone else. Do not invent: examples below are prompts, not content.

---

## Tangyt Zhibek - Levels + balance / saves

| Date | What I asked the AI | What it got wrong | What I changed (file / commit) |
|---|---|---|---|
| | *e.g. level data structure* | | |

*Think about: scoring formula, star thresholds you tuned after playtests, broken save file test, which numbers moved to data assets.*

## Zhaylaubayev Mansur - Player + controls (pouring)

| Date | What I asked the AI | What it got wrong | What I changed (file / commit) |
|---|---|---|---|
| | *e.g. brush speed -> thickness* | | |

*Think about: touch vs mouse input, finger on UI buttons, stamp spacing, game feel tuning on a real phone.*

## Nurzhanuly Arman - Sound + UI + languages

**Branch:** `feature/ui-audio-lang`

| Date | What I asked the AI | What it got wrong | What I changed (file / commit) |
|---|---|---|---|
| [Date] | I asked the AI to implement English, Russian and Kazakh localization. | Some Kazakh characters appeared as square symbols because the selected font did not support all the required characters. | [Confirm actual fix: selected a compatible font or configured a font fallback in `UI/UIKit.cs`.] |
| [Date] | I asked the AI to implement separate volume controls for background music and sound effects. | The volume settings were not preserved after restarting the application. | [Confirm actual fix: connected audio preferences to the save system and restored the saved values during initialization in `Audio/AudioManager.cs`.] |
| [Date] | I asked the AI to create UI buttons supporting three languages. | Longer Russian and Kazakh translations did not fit inside some buttons. | [Confirm actual fix: adjusted text sizing or button layout in `UI/UIKit.cs` or `UI/GameController.UI.cs`.] |
