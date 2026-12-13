# Release guide: signed build, 3 phones, store-ready

## 1. Create the keystore (once, captain)
Unity > Player Settings > Publishing Settings > Keystore Manager > Create new (or `keytool`). Keep it OUTSIDE the repo, back it up.
Never commit it (`.gitignore` blocks *.keystore).

## 2. Build signed APK + AAB
Set environment variables, then restart Unity:
- Windows (PowerShell): `setx LATTE_KEYSTORE_PATH "D:\keys\latte.keystore"` (same for LATTE_KEYSTORE_PASS, LATTE_KEY_ALIAS, LATTE_KEY_PASS)
- Mac/Linux: export the same variables in your shell profile.
Menu **Latte Art > 2. Build SIGNED APK + AAB**. Output: `Builds/LatteArtStudio.apk` and `.aab`.

## 3. Test on 3 different phones
Install the APK (USB or share file). On each phone check `Docs/TEST_CHECKLIST.md` and write in README: model, Android version, FPS (30+ needed).
FPS check: Unity Profiler over USB, or `adb shell dumpsys gfxinfo <package>`.

## 4. Store page (up to "Publish")
`Docs/STORE_PAGE.md` + `Docs/Store_Page_and_Privacy.pdf` (icon 512 included in `Docs/store_icon_512.png`).
Still to make: feature graphic 1024x500, 4-8 real phone screenshots (take them from the phones), publish privacy policy on a public URL
(GitHub Pages / Google Sites) and put the link in the store page.
Replace the placeholder e-mail with a real one.
