# Playtest gate — 0.1.0

Record pass/fail and console output for each item. These are acceptance steps, not claims of completed Unity tests.

## Scene and controls
- [ ] Open Prototype scene, press Play; exactly one camera, environment, player and HUD appear.
- [ ] Mouse look and WASD work. No falling off dock. Transition from dock to shore works.
- [ ] Escape opens pause, stops attacks, and releases cursor; Resume restores capture.
- [ ] Journal opens with J and closes without starting an unintended cast.

## Fishing
- [ ] Click from spawn to cast; bobber and line visible.
- [ ] Early click cancels; missing bite resets; right-click cancels.
- [ ] Successful hook begins reel; holding too long snaps line; alternate hold and release until catch completes.
- [ ] First two successful fish add shells and entries to journal; third successful encounter triggers Goldfred on a fresh save.

## Combat
- [ ] Environment darkens and rod swaps for blaster.
- [ ] Aim at fish, fire; hit reduces health; missed shots do not.
- [ ] Eight shots exhaust magazine; R or continued firing reloads; ammo replenishes.
- [ ] Fan and tracking darts can be dodged; splash warning precedes damage only within circle.
- [ ] Shift dodge has cooldown and temporary invulnerability; avoid platform edges.
- [ ] Boss enters phase two at half health, attacks accelerate.
- [ ] Victory awards shells/trophy once, destroys attacks, shows result; Enter returns to fishing.
- [ ] Defeat leaves prior currency intact, removes attacks, and permits a retry.

## Progression / persistence
- [ ] Upgrade subtracts correct shell cost and increases next encounter damage.
- [ ] Insufficient funds and max level are handled.
- [ ] Stop and restart Play; shells, fish count, trophy count and level persist.
- [ ] Back up then remove the generated save (Unity Application.persistentDataPath/gone-fishing-save-v1.json) to replay the initial reveal.

## Export
- [ ] Run editor design smoke checks.
- [ ] Build target desktop executable, launch outside editor; re-test input, rendering, save and quit.
- [ ] Check no red errors in console or player log.
