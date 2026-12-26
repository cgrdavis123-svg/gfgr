# Gone Fishing. Gone Wrong.
**Working title · Prototype 0.1.0 · Unity 6 / C#**

A cozy first-person fishing game that unexpectedly becomes an arcade-style boss shooter.
This is a source project and first vertical-slice implementation, not a compiled game.

## Get playing
1. Extract the ZIP. Open Unity Hub and install Unity 6.0 LTS (project created against 6000.0.43f1; a compatible Unity 6.0 patch should work).
2. In Hub, choose Add > Add project from disk and select the extracted `GoneFishingGoneWrong` folder.
3. Let Unity import and compile. Open `Assets/Scenes/Prototype.unity`, or use **Gone Fishing > Open Prototype**.
4. Press Play. Click the Game view to capture the mouse.
5. Cast, wait for the bite, click to hook, then alternate holding and releasing the mouse to reel without breaking the line. The first two successful catches are safe. The third triggers the encounter.
6. Shoot the boss, dodge attacks, reload and return to fishing. Your catches, shell balance, upgrades and trophies persist locally.

The scene builds the placeholder world at runtime, so the Scene view only contains a bootstrap before Play.
The project uses the built-in render pipeline and legacy Input Manager for a dependency-light first import. The world material helper also recognizes URP Lit, so URP can be enabled later using Unity's normal pipeline setup.
If Unity reports input-related exceptions, set Active Input Handling to Input Manager (Old) or Both in Project Settings > Player, then restart the editor.

## Controls
| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look / aim |
| LMB | Cast, hook, reel / fire |
| RMB | Cancel fishing |
| Shift | Combat dodge with brief invulnerability |
| R | Reload |
| U | Buy blaster upgrade while fishing |
| J | Catch journal |
| Esc | Pause / resume |
| Enter | Leave encounter result screen |

## Prototype systems
- Procedural low-poly lakeside, wooden platform, trees and lake.
- Five fish definitions: three ordinary species and two boss possibilities.
- Fishing sequence: cast, unpredictable bite timing, hook window, tension-managed reeling.
- Guaranteed first boss after two ordinary fish; after first victory, encounter selection uses weighted rarity.
- Single boss controller with scaling health and two attack phases, three attack patterns (fan, tracking darts, splash).
- First-person movement constrained to land/dock; boss battle stays inside platform.
- Blaster ammo, reload, damage scaling, dodge cooldown, invulnerability.
- Shell economy, blaster upgrades, journal and JSON save.
- Win/loss/resume flow, pause, boss HP, health, tension, attack warning and result HUD.
- Optional model and soundtrack hooks. No branded assets or music are included.

## Art and soundtrack handoff
Choose **Gone Fishing > Create Editable Game Config**. This generates a persistent ScriptableObject assigned to the scene. Spiral can import original FBX/GLB-derived prefabs and audio clips and assign them to the config. Models need to be authored/converted to Unity units (one unit = one meter). The boss visual uses local +Z toward the player. The weapon prefabs are child objects of a first-person camera viewmodel; align around their local origin, +Z forward.

The boss has a simple fixed hitbox independent of its model. Resize/tune it as geometry becomes final. Both boss species currently share the same moveset and optional boss prefab; split into individual boss-specific definitions and controllers when designs exist.
Audio clips are optional; add partner-supplied ambience, music, and effect clips to the config to hear them. Nothing is fetched.

## Build / verify
- From Unity: **Gone Fishing > Run Design Smoke Checks**.
- Then follow `Docs/PLAYTEST.md` for the full manual QA sequence.
- Switch to a desktop target via Build Profiles. Use **Gone Fishing > Build Current Desktop Target**, or standard Unity Build Profiles.
- A Unity installation is required to perform compilation, runtime validation and desktop export. No Unity Editor or C# compiler was available in the creation environment; the source and packaging were checked structurally only.

## Code layout
```
Assets/Scripts/Core/       Game bootstrap, state flow, config, saves
Assets/Scripts/World/      Runtime placeholder environment and walkable zones
Assets/Scripts/Player/     Movement, camera, weapons and health
Assets/Scripts/Fishing/    Fish selection, bite and tension gameplay
Assets/Scripts/Combat/     Boss state machine, enemy projectiles, telegraphs
Assets/Scripts/UI/         Prototype HUD and menus
Assets/Editor/             Setup, smoke checks and build menu
```

## Current scope
The title, location, names, balance numbers and visual details are provisional.
The prototype is deliberately single-player and offline. No Steam integration, controller support, production art, final audio, individual boss animation, advanced inventory, accessibility settings or balancing pass yet. The immediate goal is validating whether the fishing-to-combat reveal is fun.
