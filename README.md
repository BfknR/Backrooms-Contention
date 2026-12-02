# Backrooms Contention Program

A fast, one-thumb arcade game for Android, built solo in Unity and C#.

**[Get it on Google Play](https://play.google.com/store/apps/details?id=dev.ajproductions.backroomscontentionprogram)** · Released October 2026 · v1.0.3

<!-- TODO: add 2-3 gameplay screenshots or a GIF, e.g. ![Gameplay](docs/gameplay.gif) -->

## The game

Infected entities walk out of two doors. Drag each one into the containment zone of its colour before its timer runs out. One wrong drop ends the run, and the game speeds up the longer you survive.

## Credits

- **Design, programming, audio and release:** Adrián Jaime Pastor
- **Art and animation:** <!-- TODO: artist name and link -->

## Stack

| | |
| --- | --- |
| Engine | Unity 6 (6000.3.10f1), Universal Render Pipeline, 2D |
| Language | C# |
| Animation | Spine 3.8 runtime, DOTween |
| Input | Unity Input System |
| Services | AdMob (with UMP consent), Unity IAP ("Remove Ads"), Firebase Analytics, Google Play In-App Review |
| Platform | Android |

## Code structure

All game code lives in [`Assets/Scripts`](Assets/Scripts):

| Folder | What it does |
| --- | --- |
| `Core` | Game flow, game states, pause and scoring |
| `Spawning` | Door spawners, difficulty controller and an object pool for entities |
| `Patients` | Entity behaviour: walking in, wandering, timers, death animation |
| `Platforms` | Colour-coded containment zones |
| `Input` | Drag-and-drop input and input blocking during transitions |
| `Services` | Ads, consent, in-app purchases, analytics and review prompts |
| `Data` | ScriptableObject configs (game settings, difficulty curves) |
| `UI`, `Effects`, `Tutorial`, `Audio`, `Shared`, `Utils` | Screens, juice, onboarding, sound, reusable bits, helpers |
| `Test` | Debug-only helpers (on-screen test buttons, screen-bounds gizmos) |

Other project code:

- [`Assets/Editor`](Assets/Editor): build-time checks.
- [`Assets/VHSEffectURP`](Assets/VHSEffectURP): a URP renderer feature and volume component for the VHS screen effect, written for Render Graph.

## Technical notes

- **Fits any screen.** The play area is computed at runtime from the orthographic camera ([`Utils/ScreenBounds.cs`](Assets/Scripts/Utils/ScreenBounds.cs)), so the layout works on every phone aspect ratio without hand-placed bounds.
- **Movement without physics.** [`ErrandMovement`](Assets/Scripts/Patients/ErrandMovement.cs) walks an entity into its zone, then wanders it with Perlin noise. Smooth, varied and cheap, with no rigidbodies.
- **Difficulty tuned without code.** The spawn interval is an `AnimationCurve` in a ScriptableObject ([`DifficultyCurves`](Assets/Scripts/Data/DifficultyCurves.cs)), so balancing happens in the Inspector.
- **Pooling.** Entities are reused from a pool ([`PatientPool`](Assets/Scripts/Spawning/PatientPool.cs)) instead of being created and destroyed every spawn.
- **Services behind interfaces.** Analytics goes through [`IAnalyticsService`](Assets/Scripts/Services/IAnalyticsService.cs), so gameplay code doesn't depend on Firebase.
- **Safe release builds.** A build preprocessor ([`Editor/GameManagerBuildValidator.cs`](Assets/Editor/GameManagerBuildValidator.cs)) stops the build if a debug override is still enabled in any scene.

## Running it

1. Install [Git LFS](https://git-lfs.com) before cloning; art, audio and plugin binaries are stored with LFS.

   ```bash
   git lfs install
   git clone https://github.com/BfknR/Backrooms-Contention.git
   ```

2. Open the folder in Unity Hub with **Unity 6000.3.10f1**. The first import takes a few minutes.
3. Open `Assets/Scenes/MainScene.unity` and press Play.

In the Editor, AdMob shows its built-in placeholder ads. Release builds need the developer's Android signing key, which is not in this repository.

## License

All rights reserved. The code is public to read as a portfolio sample, not for reuse. Third-party plugins in the project keep their own licenses. See [LICENSE](LICENSE).
