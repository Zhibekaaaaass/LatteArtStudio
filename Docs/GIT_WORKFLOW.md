# Git workflow (required: "no Git, no project")

1. Captain creates a **private** GitHub repo `LatteArtStudio`, adds the 2 teammates, pushes this folder to `main` (`.gitignore` is included).
   Check: no `.keystore`, no `Library/` in the repo.
2. Each member works on their own branch:
   - `feature/levels-balance` (Tangyt), `feature/pouring-controls` (Mansur), `feature/ui-audio-lang` (Arman)
3. Commit small and often, with clear messages, in your own name (`git config user.name/email`):
   `Add LevelData asset with star thresholds`, `Fix touch over UI blocking pour`, `Add Kazakh strings`.
   NOT one dump commit at the end.
4. Open a **pull request** per feature into `main`; a teammate reviews and merges.
5. Add the repo link in the Canvas comment. Test on phones weekly and commit the fixes.

Tip: use the AI scaffold only as a starting point: read each file of your part, change something, test it on the phone,
and let the commit history show YOUR work growing.
