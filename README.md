# Backrooms Contention Program

Mobile arcade game for Android, built solo in Unity and C# (art by a collaborator).
**[Get it on Google Play](https://play.google.com/store/apps/details?id=dev.ajproductions.backroomscontentionprogram)** · Released October 2026 · v1.0.3

Infected entities walk out of two doors. Drag each one into the containment zone of its colour before its timer runs out. One wrong drop ends the run, and the game speeds up the longer you survive.

## Stack

Unity 6 (6000.3) · C# · Spine animation · AdMob · Unity IAP · Firebase Analytics · Google Play In-App Review

## Code structure

All game code lives in `Assets/Scripts`:

| Folder | What it does |
| --- | --- |
| `Core` | Game flow, game states, pause and scoring |
| `Spawning` | Door spawners, difficulty controller and an object pool for entities |
| `Patients` | Entity behaviour: walking in, wandering, timers, death animation |
| `Input` | Drag-and-drop input and input blocking during transitions |
| `Services` | Ads, consent, in-app purchases, analytics and review prompts |
| `Data` | ScriptableObject configs (game settings, difficulty curves) |
| `UI`, `Effects`, `Tutorial`, `Audio`, `Utils` | Screens, juice, onboarding, sound, helpers |

## Technical notes

- **Fits any screen.** The play area is computed at runtime from the orthographic camera (`Utils/ScreenBounds.cs`), so the layout works on every phone aspect ratio without hand-placed bounds.
- **Movement without physics.** `ErrandMovement` walks an entity into its zone, then wanders it with Perlin noise. Smooth, varied and cheap, with no rigidbodies.
- **Difficulty tuned without code.** The spawn interval is an `AnimationCurve` in a ScriptableObject (`DifficultyCurves`), so balancing happens in the Inspector.
- **Pooling.** Entities are reused from a pool (`PatientPool`) instead of being created and destroyed every spawn.
- **Services behind interfaces.** Analytics goes through `IAnalyticsService`, so gameplay code doesn't depend on Firebase.
- **Safe release builds.** A build preprocessor (`Editor/GameManagerBuildValidator.cs`) stops the build if a debug override is still enabled in any scene.

## Running it

Open the project in Unity 6000.3.10f1 and press Play.
