# Test checklist (run on each of the 3 phones)

Phone: ________  Android: ____  FPS: ____

- [ ] Installs from the signed APK, starts to menu, portrait, icon visible
- [ ] Menu -> Play -> level select; level 2+ locked until level 1 has >= 1 star
- [ ] Pouring: outline visible, slow = wide, fast = thin, still = pooling; pitcher and stream follow the finger
- [ ] Milk bar drains; at 0 the result appears; FINISH works
- [ ] WIN screen (stars animate, NEXT) and LOSE screen (TRY AGAIN, need score X)
- [ ] Pause: stops pouring, RESUME / RETRY / LEVELS, volume sliders work; minimizing the app pauses
- [ ] Languages EN / RU / KZ: all texts fit buttons, Kazakh letters (ә ғ қ ң ө ұ ү һ і) show correctly
- [ ] Quit and relaunch: stars, best scores, volume and language are still there
- [ ] Broken save test: damage latte_save.json (e.g. put random text) -> game starts without crash, file renamed .corrupt
- [ ] Android Back button: Playing -> pause, Result -> levels, Levels -> menu
- [ ] 30+ FPS during pouring; no crash after 10 minutes
- [ ] Safe area OK (notch / rounded corners)
