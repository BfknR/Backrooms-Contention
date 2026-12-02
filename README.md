<p align="center">
  <img src="docs/icon.png" width="120" alt="Backrooms Contention Program icon">
</p>

<h1 align="center">Backrooms Contention Program</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.3-000000?logo=unity&logoColor=white" alt="Unity 6000.3">
  <img src="https://img.shields.io/badge/C%23-.NET-512BD4?logo=dotnet&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Spine-3.8-FF4000" alt="Spine 3.8">
  <img src="https://img.shields.io/badge/Firebase-Analytics-FFCA28?logo=firebase&logoColor=black" alt="Firebase Analytics">
  <img src="https://img.shields.io/badge/platform-Android-3DDC84?logo=android&logoColor=white" alt="Platform: Android">
  <a href="https://play.google.com/store/apps/details?id=dev.ajproductions.backroomscontentionprogram"><img src="https://img.shields.io/badge/Google%20Play-live-414141?logo=googleplay&logoColor=white" alt="Live on Google Play"></a>
  <img src="https://img.shields.io/badge/status-released%20v1.0.3-E8B400" alt="Status: released, v1.0.3">
</p>

A fast, one-thumb arcade game for Android, built in Unity and C#, with art by Daniel Caparrós. Released on Google Play in October 2026.

<p align="center">
  <img src="docs/key-art.jpg" alt="Backrooms Contention Program key art">
</p>

## Play it

Get it on **[Google Play](https://play.google.com/store/apps/details?id=dev.ajproductions.backroomscontentionprogram)**, or watch the **[gameplay video](https://www.youtube.com/watch?v=XZNGgT-ZnC8)**.

<p align="center">
  <img src="docs/screenshot-1.jpg" width="24%" alt="Store screenshot 1">
  <img src="docs/screenshot-2.jpg" width="24%" alt="Store screenshot 2">
  <img src="docs/screenshot-3.jpg" width="24%" alt="Store screenshot 3">
  <img src="docs/screenshot-4.jpg" width="24%" alt="Store screenshot 4">
</p>

Infected entities walk out of two doors. Drag each one into the containment zone of its colour before its timer runs out. One wrong drop ends the run, and the game speeds up the longer you survive.

## Features

- **One-finger drag and drop** with haptics, screen shake and VHS-style post-processing.
- **Difficulty that ramps up** over time: entities spawn faster and a second door opens.
- **Interactive tutorial** with a talking guide character.
- **End-of-run recap** that piles up every entity you contained, with confetti when you beat your record.
- **Free with ads**, with a one-time "Remove Ads" purchase and GDPR consent handled through Google's UMP.

## Credits

- **Design, programming, audio and release:** Adrián Jaime Pastor
- **Art and animation:** Daniel Caparrós
- **VHS effect:** [VHSEffectURP](https://github.com/zulubo/VHSEffectURP) by Zach Tsiakalis-Brown (MIT)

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
- [`Assets/VHSEffectURP`](Assets/VHSEffectURP): the VHS screen effect, used unmodified from [zulubo/VHSEffectURP](https://github.com/zulubo/VHSEffectURP) under the MIT license.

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
