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
| 2026-12-13 | Map finger touch input to cup coordinates so milk pours where the player touches on Android | Treated raw screen pixels as cup UVs without normalizing to the cup bounds, causing the milk stream to appear offset from the finger on tall phone aspect ratios | `GameController.cs` (`Pour` / `Update`) — converted screen touch coordinates relative to the cup's actual bounds before calling `LatteCanvas.Stamp` |
| 2026-12-13 | Change milk stream thickness depending on finger movement speed (slow = wide pool, fast = thin line) | Used a fixed brush radius in `LatteCanvas` and hardcoded values instead of scaling dynamically, which felt flat compared to real pitcher control | `LatteCanvas.cs` (`Stamp`), `GameConfig` — mapped finger velocity between `brushMin` and `brushMax` so slow pours form a wide microfoam base and fast cuts draw thin lines |
| 2026-12-13 | Draw smooth continuous milk lines when swiping fast during rosetta wiggles or heart cuts | Stamped only one circle per `Update()` frame, leaving visible dotted gaps between stamps on fast finger movements | `LatteCanvas.cs` (`Stamp`) — added distance-based interpolation between the previous and current UV points to fill the stroke evenly |
| 2026-12-13 | Prevent milk from pouring when the player taps Pause or other HUD buttons | Processed touch input directly without checking UI raycasts, so pressing Pause accidentally spilled milk onto the espresso | `GameController.cs` (`Update` / `Pour`) — added a UI pointer check so taps over UI elements are ignored during pouring |

## Nurzhanuly Arman - Sound + UI + languages
| Date | What I asked the AI | What it got wrong | What I changed (file / commit) |
|---|---|---|---|
| | *e.g. Kazakh text translation* | | |
*Think about: Kazakh letters in the font, long Russian/Kazakh text fitting buttons, saved volume, pause behaviour, safe area.*