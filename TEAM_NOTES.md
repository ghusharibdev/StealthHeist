# Stealth Heist - TEAM_NOTES.md

## How To Use This File

Use [Phase 4](#phase-4-minimum-work-for-csc495) for the remaining work and [Phase 5](#phase-5-release-evidence) for the final phone check. The Phase 1–3 notes record earlier integration and tests.

## Project Summary

Stealth Heist is a third-person Android stealth game set in a museum at night. Sneak past patrols and cameras, collect the keycard, documents, and artifact, then extract. The keycard opens the Vault. Collecting all three required items unlocks the exit. Capture or zero health leads to Game Over and same-level Retry.

The project has two playable museum layouts. Level 2 has stronger security, an optional vault sensor bypass, and an outdoor extraction path.

## Current Build Status

Reviewed GitHub `main` at [`6976714`](https://github.com/ghusharibdev/StealthHeist/commit/6976714) on 22 December 2026. The project uses Unity `6000.6.2f1`. Both levels have objective guidance, keycard and exit locks, guard patrols, surveillance, vault floor sensors, touch controls, a Cinemachine camera, and a Mission Complete Timeline. Capture plays Eve’s surrender animation before Game Over. Retry reloads the current level.

- [`ad873aa`](https://github.com/ghusharibdev/StealthHeist/commit/ad873aa) added per-attempt scoring and a `RunSummary`, vault sensor damage at 10 HP per second in both levels, post-processing on both gameplay cameras, and Level 1 Security and Vault dressing. Each required pickup earns 100 points and extraction earns 50.
- [`d0e2025`](https://github.com/ghusharibdev/StealthHeist/commit/d0e2025) wired security presets into both levels, changed the distraction coin to a Rigidbody with a first-impact sound and guard response, and added the Level 2 vault bypass terminal. Its countdown and Visual Scripting light events are wired in the scene.
- [`6976714`](https://github.com/ghusharibdev/StealthHeist/commit/6976714) added the outdoor Level 2 extraction path, moved its extraction trigger and objective target, updated the NavMesh, and re-enabled the Level 2 guards.

Hadia has implemented the difficulty control and UI Toolkit results panel on the merged branch. The remaining additions are looping music and one AR artifact placement interaction; the combined gameplay still needs regression and phone checks. The existing gameplay HUD and Pause use Canvas. The UI Toolkit HUD prototype is in `WorldTest`.

Earlier desktop Play Mode checks covered the baseline patrols, objective collection, extraction, capture, and same-level Retry. The December 22 changes have code and scene wiring in `main`. Their Play Mode regression check, Android APK, phone tests, and profiling evidence remain open.

## Engine And Technical Stack
Unity 6.6 (`6000.6.2f1`), URP.
Android, Landscape Left, Mobile.
Cinemachine 3 is MANDATORY, not optional. CameraFollow is temporary Phase 1 only, must be deleted by end of Phase 2.
Timeline, mission complete cinematic.
Shader Graph, shared mission glow graph with alarm and exit material variants.
CharacterController, player movement.
Physics.Raycast and OverlapSphere, guard vision, interaction, camera.
Animator plus Mixamo.
SceneManager loads gameplay and results scenes. Pause uses a Canvas overlay inside each gameplay scene.
Git plus 【entity-GitHub¦canonical_name=GitHub】 with LFS.
Input: Active Input Handling = Input System Package (New). GameplayInput reads desktop keyboard/mouse; MobileInput supplies touch joystick/actions through InputSystemUIInputModule pointer events.

## Repo Layout
Assets/Scripts/World/ GameManager attempt state and level security (Maham), MobileInput (Hadia)
Assets/Scripts/UI/ Menus, in-level pause, results, UIManager, and gameplay HUD (Hadia)
Assets/Scripts/Player/ Hadia: player scripts, PlayerFootsteps, Pickup, full ObjectiveManager in Phase 2
Assets/Scripts/AI/ Maham: guard scripts, DoorController, DetectionManager, SecurityCamera
Assets/Prefabs/Player/ Hadia
Assets/Prefabs/Guards/ Maham
Assets/Animations/Player/ Hadia
Assets/Animations/Guards/ Maham
Assets/Scenes/ MainMenu, Main, GameOver, MissionComplete, Level2, PauseMenu, WorldTest, PlayerTest, AITest
Assets/Models/Museum/ aiprintgen Museum Gallery Interior FBX, Phase 3 Main Hall visuals only
Repository: https://github.com/ghusharibdev/StealthHeist

## Team Ownership

| Owner | Remaining implementation | Release checks |
| :--- | :--- | :--- |
| Hadia | Looping music and AR artifact placement; difficulty and UI Toolkit results are implemented. | Touch input, results, music, and AR on the phone. |
| Maham | One measured optimization and any fixes found in the existing gameplay checks. | Presets, guards, scoring, coin, vault bypass, Terrain extraction, Android APK, and profiling. |

### Main Only Workflow

- Pull before editing and before pushing. Use Git LFS for tracked large assets. Stage the scene, prefab, asset, and meta changes that belong together.
- Coordinate edits to shared scenes. Hadia owns the menu and presentation wiring. Maham owns security, gameplay state, and the Android build.
- Use the existing `GameManager` difficulty setter and completed run summary to connect the menu and score panel.

### Ground Rules

- Build the new features into the existing museum levels and production menus. The three existing test scenes remain available for development checks.
- The keycard, documents, and artifact still gate extraction. Keep the optional terminal bypass and the two existing museum levels.
- Keep Cinemachine for gameplay, one DetectionManager and one ObjectiveManager in each level, and the existing collision routes through the museum. Recheck those routes after changing props, navigation, or Terrain.

### Contributions Through Phase 3

- **Ghusharib** built the Level 1 shell, fixed the corridor gap and Vault doorway, set up Build Profiles, integrated both levels and prefabs, and completed the HUD, menus, game flow, and desktop regression work. The release baseline includes sprint animation, an upright camera, changes to room layouts and security, objective guidance, hands-up capture, Game Over, and same-level retry. The ProBuilder walkthrough and Phase 2–3 checks are recorded below.
- **Hadia** supplied the Eve prefab, player movement and animation foundations, and work on player controls, pickups, Cinemachine, and Timeline. Her release responsibilities are listed in Phases 4–5.
- **Maham** owns the guard, detection, and surveillance systems. Her release responsibilities are listed in Phases 4–5.

## Architecture - Scenes, Flow, Persistence
### Scene List
| Scene | Purpose | Build Index |
| :--- | :--- | :--- |
| MainMenu. unity | Start Game, Quit | 0 |
| Main. unity | Level 1 | 1 |
| GameOver. unity | Mission Failed, Restart, Menu | 2 |
| MissionComplete.unity | Mission Complete, Next Level, Replay, Menu | 3 |
| Level2.unity | Second museum mission with outdoor Terrain extraction | 4 |
| PauseMenu.unity | Development reference for the in-game Canvas Pause | Excluded |
Test scenes WorldTest, PlayerTest, AITest are dev only, never in Build Profiles.
Level 2 grew from the Phase 1 placeholder into a playable level with its own layout and patrol difficulty.
The Canvas overlays in Main and Level 2 provide Resume, Restart, Quit to Menu, and Mute.

### Scene Flow
Main Menu opens Level 1. Extraction in either level opens Mission Complete. Its Next Level button appears after Level 1 and opens Level 2. Replay restarts the completed level. Capture opens Game Over, where Retry restarts the current level. Each gameplay scene has its own pause overlay. Pause, Game Over, and Mission Complete can return to Main Menu.

### Persistence
GameManager: DontDestroyOnLoad singleton, survives scene changes, final location MainMenu only. Duplicate in Main deleted.
DetectionManager: Per scene singleton, fresh suspicion per level.
ObjectiveManager: Per scene, fresh objectives per level.
UIManager: Per scene, own Canvas.
Player, Guards, Props: Per scene.
`GameManager` retains the selected difficulty and completed run summary across scene changes. A fresh attempt resets health, score, active time, peak suspicion, alarm status, and bypass state. Pause and Resume keep the current attempt.
If Enter Play Mode has domain reload disabled, enter Play twice to check for stale static state.

### Initialization Order In Main
Phase 1 actual: DetectionManager placeholder, ObjectiveManager placeholder in World, UIManager, Player prefab Eve, Level geometry, Lights, Global Volume.
Phase 2 full: DetectionManager, ObjectiveManager, UIManager, Player prefab, Guard prefab(s), Security cameras, Patrol waypoints, Level geometry, Props, Lights, Particles, Audio sources, Global Volume.
GameManager final location is MainMenu.

### Test Scene Rules
WorldTest: Hadia for release integration. Level shell plus UIManager.
PlayerTest: Hadia only. Player plus dummy corridor plus dummy Interactable cube.
AITest: Maham only. Guard plus 3 to 4 PatrolWaypoints plus dummy player capsule plus Security Camera.
Owner may temporarily place another owner prefab for solo check, must remove before pushing.

## Design Specification
### Level Layout, Actual
Entry: Floor 20 by 40 at (0, 0, 0), Ceiling Y 4, Walls height 4, Left X -10, Right X 10, Back Z -20 with doorway 4 units, gap X -2 to +2.
Corridor: Floor 20 by 20 at (0, -0.1, -30), Ceiling Y 4, Walls X -10 and +10, covers Z -20 to -40. The original floor gap was bridged with Floor_Corridor and Ceiling_Corridor. This wing now serves as the Security control room.
Main Hall: Floor 40 by 40 at Z -60, Walls Left X -20, Right X 20, Far wall Z -80, Near walls Z -40 with doorway 4 units, gap X -2 to +2.
Vault: Floor 20 by 20 at Z -90, Walls Left X -10, Right X 10, Back wall Z -100. Far wall doorway originally 12 units, gap X -6 to +6. Fixed to 4 units with Wall_Filler_Left and Wall_Filler_Right at Z -80, original walls untouched.
Ceiling height 4 for all rooms.
Cover props in Main Hall, minimum 6: 2 crates, 2 display stands, 2 pillars. Cover must block GuardVision raycast. Cover chain from entry to vault, never more than 8 units open floor. Owner: Hadia, Phase 2.
Colliders: Phase 1 actual: ProBuilder floors and walls use MeshCollider. Cube props use BoxCollider. Phase 2 review converting walls to BoxCollider where possible.
Static: All walls, floors, ceilings, props that never move: tick Static, Contribute GI.
Summary: Entry Z 0, Corridor Z -30, Main Hall Z -60, Vault Z -90.

### Player Specification
Walk 3, Sneak crouch 1.5, Gravity -19.62.
CharacterController: Height 1.8, Radius 0.4, Skin Width 0.08.
Camera: MANDATORY Cinemachine. Phase 1 temporary CameraFollow Offset (0, 3.5, 6), Height 3.5, Distance 6, Smooth 5. Final: CinemachineCamera, Third Person Follow, Distance 4.5, Vertical Arm 2.5, Shoulder Offset (0.5, 0.2, 0). Hadia owns the release camera. Cinemachine has replaced CameraFollow.
Interaction distance 2.5, Layer Interactable.
Health starts at 100. In the live chase flow, close guard contact starts capture. The active Vault Floor Sensor deals 10 HP per second. The HUD still needs a visible HP readout.
PC testing: Space = Jump, Left Shift = Sprint, C or Ctrl = Crouch. Shift must NOT be both sprint and crouch.

### Guard Specification
Patrol 2, Chase 4.5, Search 2.5, Return 3.
View radius 15, View angle 60, Wait at waypoint 2 sec.
Crouch multiplier: viewRadius 0.6, viewAngle 0.8.
FSM: Patrol, Suspicious, Chase, Search, Return.
Transitions: Patrol to Suspicious when suspicion 20 to 49. Suspicious to Chase when canSeePlayer true and suspicion 50 or more. Chase to Search when canSeePlayer false for 3 sec. Search to Return when search time 5 sec ends. Return to Patrol when reaches first waypoint.

### Detection Specification
Guard sees player: AddSuspicion 25 per second.
Camera sees player: AddSuspicion 8 per second.
No one sees player: ReduceSuspicion 5 per second.
Guard hearing: Sprint within 6m, AddSuspicion 10 per second, only if player not crouching and moving.
Suspicion 0 to 49: Patrol, bar green to yellow. 50 to 99: Suspicious, bar orange, alarm light glows. At 100 suspicion, Eve plays the full surrender and kneeling animation; Game Over follows after approximately 5.3 seconds.

### Door And Objective Specification
Objectives: 3 Pickups, IDs: Key1, Artifact, Document. Each Trigger collider, rotation 45 deg per sec, emissive material.
Door: Starts Locked, isLocked true. ObjectiveManager OnAllCollected calls DoorController.Unlock for exit door. Vault door Unlock after Key1, separate DoorController with Unlock on Collect Key1.
Exit: Tag Exit, Trigger. If player enters Exit and collected is 3, GameManager.OnMissionComplete. If less than 3, HUD message: Need 3 objectives.

### UI Specification
HUD in Main and Level2: Top Left ObjectiveText Objective: 0 / 3. Top Center DetectionBar-Bg with DetectionBar-Fill. Top Right PauseButton. Bottom Left Joystick. Bottom Right CrouchButton, InteractButton, ThrowButton (Phase 3).
MainMenu: Title, Start Game, Quit. GameOver: Title Mission Failed, Restart, Menu. MissionComplete: Title Mission Complete, Next Level, Replay, Menu. PauseMenu: Title Paused, Resume, Quit to Menu, Mute button.
Safe Area: HUD root respects safe area. PanelSettings Scale With Screen Size, plus USS margin for notch. Test on phone with notch.
Fonts: White bold, size 24 ObjectiveText, size 18 buttons. Background rgba(0,0,0,0.6), rounded corners for detection bar.
The gameplay HUD and pause overlays use Canvas. Add the UI Toolkit score panel to the existing Mission Complete scene.

### Mobile Controls Specification
Joystick: Left half, dynamic origin where finger touches, sets MobileInput.Horizontal and Vertical.
Crouch: Toggle button, sets MobileInput.CrouchHeld, button dark when active.
Interact: Tap button, sets MobileInput.InteractPressed true for one frame, then ResetFrame.
Throw: Tap the button to launch the physical distraction coin.
Pause: Tap the button to call PauseMenuController.Pause.

### Audio Specification - Placement Only, AI Suggests Clips, Human Places
UI clicks: Hadia verifies menu and HUD feedback on phone. Existing reference values are 0.2 sec and volume 0.8.
Footsteps: Hadia, walk interval 0.5, sneak interval 0.9, volume 0.5 walk, 0.3 sneak, place AudioSource, test walk and sneak.
Ambient: Maham, loop, museum night, volume 0.3, place AudioSource, test loop.
Alarm: Maham, loop when suspicion 50 or more, volume 0.6, stop when below 20, place AudioSource, test.
Each owns placing and tuning own audio.

### Particles Specification - Placement Only
DustMotes: Main Hall and Vault, slow floating, 20 particles, no collision. Owner: Hadia, Phase 2, place prefab, test in Play.
FootstepFX: Small puff on each footstep, only when walking, not crouching. Owner: Hadia, place prefab, test.
Alarm sparks: At alarm light when suspicion 100, Cartoon FX. Owner: Maham, Phase 3, place prefab, test.
Each owns own particle prefab and placement.

### Physical Coin Distraction

Press Q or tap Throw to launch `DistractionCoin`. The prefab has a Rigidbody, Collider, and bounce material. `CoinDistraction` applies force at launch and uses its first collision for spatial audio and the investigation cue. Guards within 6 metres receive the cue. Check the first impact on the floor and on cover, then confirm further bounces produce no additional cue.

## Shared Contracts
### Tags
Player, Guard, Interactable, Objective, Exit
### Layers
Layer 6 Player, Layer 7 Guard, Layer 8 Environment, Layer 9 Interactable
### LayerMasks
GuardVision obstacleMask = Environment plus Interactable, not Player.
PlayerInteraction interactableLayer = Interactable.
SecurityCamera obstacleMask = Environment.
### Method Contracts - Do Not Change Without Notice, Code Is AI, Wiring Is Manual
    GameManager.Instance.OnPlayerCaught()
    GameManager.Instance.OnMissionComplete()
    GameManager.Instance.LoadMainMenu()
    GameManager.Instance.LoadLevel(string sceneName)
    GameManager.Instance.RestartCurrentLevel()
    GameManager.Instance.PauseGame()
    GameManager.Instance.ResumeGame()
    DetectionManager.Instance.AddSuspicion(float amount)
    DetectionManager.Instance.ReduceSuspicion(float amount)
    DetectionManager.Instance.suspicion
    ObjectiveManager.Instance.Collect(string id)
    UIManager.Instance.UpdateDetectionBar(float value)
    UIManager.Instance.UpdateObjectiveText(int collected, int total)
    UIManager.Instance.ShowMissionComplete()
    UIManager.Instance.ShowMissionFailed()
    DoorController.Interact()
    DoorController.Unlock()
    MobileInput.Horizontal, Vertical, CrouchHeld, InteractPressed
Null-check every singleton call.
MobileInput rule: PlayerController reads MobileInput first if touch active, else Input.GetAxis. HUD sets MobileInput. Guard scripts do not read MobileInput.
Crouch rule: PlayerController exposes IsCrouching. GuardVision reads via tag Player plus GetComponent. If IsCrouching true, viewRadius 0.6, viewAngle 0.8.
Detection rule: GuardVision, SecurityCamera, and VaultFloorSensor report their cues through DetectionManager. GuardFSM reads the shared suspicion. The attempt summary reads peak suspicion and alarm activation from this flow.

### Integration Wiring - Manual Drag And Assign
| Source | Event | Target | Method |
| :--- | :--- | :--- | :--- |
| Player | OnPlayerCaught | GameManager | OnPlayerCaught |
| Player | OnInteracted | DoorController | Interact |
| Guard | OnPlayerDetected | DetectionManager | AddSuspicion |
| SecurityCamera | OnPlayerDetected | DetectionManager | AddSuspicion |
| Pickup | OnCollected | ObjectiveManager | Collect |
| DetectionManager | OnSuspicionChanged | UIManager | UpdateDetectionBar |
| ObjectiveManager | OnAllCollected | Exit door and extraction | Unlock exit. MissionExit calls GameManager.OnMissionComplete when the player extracts with all three items. |
| ObjectiveManager | OnCollected | UIManager | UpdateObjectiveText |
Menu buttons wire to scene controllers, which call GameManager. Manual wiring in Inspector, not code writing.

## First Time Setup - Manual Plus AI Draft
1. Open the public Stealth Heist repository. Check your collaborator access if you will push changes.
2. Install Git and Git LFS, run git lfs install.
3. Clone: git clone https://github.com/ghusharibdev/StealthHeist.git, cd StealthHeist, git lfs pull.
4. Open 【entity-Unity Hub¦canonical_name=Unity】, Add project from disk, select StealthHeist, Open. Wait Library 3 to 5 minutes.
5. Verify: Scenes MainMenu, Main, GameOver, MissionComplete, Level2, PauseMenu, WorldTest, PlayerTest, AITest. Scripts World, UI, Player, AI. Animations Player and Guards. Prefabs Player and Guards. Console no red errors.
6. Start the integrated game from MainMenu. Hadia verifies scene flow and uses PlayerTest or WorldTest for isolated checks. Maham uses AITest for patrol and sensor work.
Verify the clone URL if Git reports the repository is missing. Install Git LFS if its command is unavailable. Let Unity finish importing before checking pink materials or importing TMP Essentials.

## URP, Lighting And Post Processing - Manual Only
### Creating Materials - Manual
Right-click Project, Create, Material. Shader, Universal Render Pipeline/Lit. Adjust Base Map, Smoothness, Metallic. Save into Assets/Materials.
### Adding Lights - Manual
Right-click Hierarchy, Light, Spot Light. Mode: Baked for static, Realtime for moving only. Limit: Max 2 Realtime lights per scene in Main and Level2. All other lights Baked. Dark museum: Lighting, Environment, Source = Color, pick dark grey.
### Post Processing - Manual
The two gameplay scenes already use a Global Volume. Post-processing is enabled on both gameplay cameras. Maham verifies the existing Bloom and Vignette overrides. Start with Bloom 0.25 and Vignette 0.35 if tuning is needed. Check that darkness, objective glow, and alarm cues remain readable on the phone and record the rendering cost.
### Lightmap Baking - Manual
Static objects: Contribute GI checked, Static ticked. Lights: Mode = Baked. Window, Rendering, Lighting, Generate Lighting. In 6.6, use Unity Compute Light Baker in Project Settings, Graphics, or Progressive baker. Pick one baker, do not mix mid project. Bake time 1 to 5 minutes. Do not close Unity. Owner Level 1 final bake: Hadia. Owner Level 2 bake: Maham.
### Pink Materials
Select material, Shader, Universal Render Pipeline/Lit.

## Build Configuration

The production scene list is `MainMenu`, `Main`, `GameOver`, `MissionComplete`, and `Level2`, in that order. An AR scene belongs in the build list if the viewer uses a separate scene. Keep `MainMenu` at index 0.

For the Android APK, use IL2CPP, ARM64, Landscape Left, Active Input Handling Input System Package (New), and minimum API 26 as the baseline. Validate the final Android profile and ARCore requirements in Unity. Maham owns the build and signing checklist and captures rendering, CPU, and memory results. Hadia verifies touch and the AR viewer.

## Script Specifications and Integration Reference
Use these references with the current C# files. Preserve the shared interfaces and validate Inspector wiring and UnityEvents in Play Mode. Follow the release ownership table for changes that span World, UI, Player, and AI.
### World and UI Scripts
`GameManager.cs` handles capture, pause, retry, and level transitions. It stores the selected difficulty, creates a fresh `AttemptRecord` on each gameplay load, and saves `LastRunSummary` before Mission Complete. Hadia uses this state in the menu and score panel.
MobileInput.cs: Assets/Scripts/World/MobileInput.cs. Static, Horizontal, Vertical, CrouchHeld, InteractPressed, UseTouch, ResetFrame.
UIManager.cs: Assets/Scripts/UI/UIManager.cs. Canvas version, UpdateDetectionBar width, UpdateObjectiveText, ShowMissionComplete, ShowMissionFailed.
MainMenuController.cs: StartGame Load Main, QuitGame Application.Quit.
`GameOverController.cs` retries the current level. `MissionCompleteController.cs` immediately shows standing Eve and the UI Toolkit results, and handles Next Level, Replay, and Menu. `PauseMenuController.cs` controls the Canvas overlay in each gameplay scene.
### Hadia - 7 Scripts, AI Drafted, Human Tests
PlayerController.cs: CharacterController, walk 3, sneak 1.5, gravity -19.62, IsCrouching, Space Jump, Shift Sprint, C Ctrl Crouch, height 1.8 restore.
PlayerInteraction.cs: distance 2.5, interactableLayer, OnInteracted, IInteractable interface in same file.
PlayerAnimation.cs: Speed float, IsCrouching bool, dampTime 0.1.
PlayerHealth.cs: health 100, TakeDamage, OnPlayerCaught.
ObjectiveManager.cs: Final in Assets/Scripts/Player/ObjectiveManager.cs, collectedObjectives, total 3, OnAllCollected, OnCollected, Collect id.
PlayerFootsteps.cs: walkSource, sneakSource, stepInterval 0.5, sneakInterval 0.9.
Pickup.cs: objectiveId, OnCollected, rotationSpeed 45, OnTriggerEnter, rotate in Update.
Cinemachine Setup, MANDATORY: Hadia owns. Main Camera with CinemachineBrain, CinemachineCamera follows Eve. Verify the camera stays upright at spawn, when orbiting, and through doorways.
### Maham - 7 Scripts, AI Drafted, Human Tests
GuardFSM.cs: Patrol, Suspicious, Chase, Search, Return, canSeePlayer, OnPlayerSpotted, read DetectionManager suspicion, no own float.
GuardVision.cs: viewRadius 15, viewAngle 60, obstacleMask, canSeePlayer, OnPlayerDetected, OverlapSphere, Angle, raycast, crouch multipliers 0.6 and 0.8.
GuardPatrol.cs: waypoints, patrolSpeed 2, waitTime 2, MoveTowards, Slerp, loop.
GuardAnimation.cs: Speed float, IsAlert bool.
DoorController.cs: isLocked true, doorPivot, openAngle 90, Interact, Unlock, implements IInteractable.
DetectionManager.cs: Singleton, suspicion 0 to 100, OnSuspicionChanged, AddSuspicion, ReduceSuspicion, decay 5 per sec, 100 calls OnPlayerCaught.
SecurityCamera.cs: rotationAngle 60, rotationSpeed 30, viewDistance 12, obstacleMask, detectionRate 8, OnPlayerDetected, rotate Y, raycast.

## Asset Sources - Manual Import And Place, AI Suggests, Human Places
### Ghusharib’s Original Asset References
Museum Gallery Interior, aiprintgen.com, Level 1 placeholder, Phase 3 Main Hall visuals only, keep old colliders.
【entity-POLYGON¦canonical_name=POLYGON】 Starter Pack, 【entity-Unity Asset Store¦canonical_name=Unity】, placeholder props.
Cartoon FX Remaster Free, 【entity-Unity Asset Store¦canonical_name=Unity】, alarm sparks, dust.
Freesound.org, UI clicks only.
Kenney UI Pack, kenney.nl, menu button images.
### Hadia
Mixamo Thief/Assassin, mixamo.com, player model.
Mixamo Idle, Walking, Sneaking, Running, Picking Up, mixamo.com, player animations.
Office Pack Free, 【entity-Unity Asset Store¦canonical_name=Unity】, furniture.
DOLLHOUSE FREE, 【entity-Unity Asset Store¦canonical_name=Unity】, modular interiors.
Cartoon FX Remaster Free, 【entity-Unity Asset Store¦canonical_name=Unity】, dust, footstep FX.
Particle Pack, 【entity-Unity Asset Store¦canonical_name=Unity】, atmospheric particles.
Freesound.org, footsteps audio only.
### Maham
Mixamo Guard, mixamo.com, guard model.
Mixamo Idle, Walking, Running, Searching, Alert, mixamo.com, guard animations.
Surveillance Camera free, 【entity-Unity Asset Store¦canonical_name=Unity】, camera props.
【entity-POLYGON¦canonical_name=POLYGON】 Starter Pack, 【entity-Unity Asset Store¦canonical_name=Unity】, security props.
Freesound.org, alarm plus ambient audio.
Mixamo: Sign in free 【entity-Adobe¦canonical_name=Adobe】 account, Download FBX for 【entity-Unity¦canonical_name=Unity】, Enable In Place for animations. Each owns importing and placing own assets.

### Museum Asset Reality
The imported Museum Gallery Interior model is a visual exhibit. The ProBuilder shell supplies collision.

## Phase Plan

Phases 1–3 record the original milestones and PC integration. Phases 4–5 contain the active assignments for Hadia and Maham.

### Phase 1, Core, Gate 1 - Manual Plus AI Coding
| Owner | Manual Plus AI Tasks | Status |
| :--- | :--- | :--- |
| Ghusharib | Build Profiles setup, Level 1 geometry, corridor fix, GameManager placement plus AI code test, HUD Canvas placement plus AI code test, Level2 placeholder, integration of Eve | DONE, commit 762e911 |
| Hadia | Player prefab placement, Mixamo import plus rig, Animator setup Idle Walk Sneak, PlayerTest setup, AI code test | DONE |
| Maham | Guard prefab placement, Mixamo import plus rig, Animator setup Idle Walk Run, AITest setup with waypoints plus dummy capsule plus camera, AI code test | Guard patrol and detection verified in the integrated PC baseline. Release tuning is in Phase 4. |
The original gate covered a walkable Main scene, manager and Build Profile setup, player movement, patrols, detection, and HUD updates. See the Phase 2–3 notes for the integrated Play Mode results.

### Phase 2, Vertical Slice, Gate 2 - Manual Plus AI
| Owner | Manual Plus AI Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Vault, HUD, Pause, Game Over, Mission Complete, and prefab integration are complete for PC. Cinemachine replaced CameraFollow and the full ObjectiveManager replaced the placeholder. | Passed in Unity Play Mode on both levels |
| Hadia | Pickup placement 3 in Main, ObjectiveManager placement plus wiring to HUD, PlayerController test fix in PlayerTest, Cinemachine setup in PlayerTest and Main, Prop placement 6 plus cover validation plus DustMotes plus FootstepFX placement, AI code test for each | Collect 3, text updates, footsteps play, Cinemachine follows, cover blocks vision |
| Maham | Guard prefab plus Animator placement in AITest and Main, Waypoint placement in Main, DetectionManager placement plus wiring to HUD, Door placement exit plus vault plus wiring, SecurityCamera placement plus rotation tuning, AI code test for each | Doors lock unlock, camera detects, guard chases, suspicion decays |
Gate 2 test: Sneak, collect, open door, reach exit, caught, pause, restart, all work in Play. Camera is Cinemachine.

### Phase 3, Level 2 Lite Plus Mobile Plus Juice, Gate 3 - Manual Plus AI
| Owner | Manual Plus AI Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Integrate Level 2 prefabs into Main, test Main plus Level 2 flow, Guide Maham 30 min on ProBuilder, AI drafts guide steps, Ghusharib reviews and delivers, Build notes for integration, AI drafts, Ghusharib reviews | Guide done, integration done, notes done |
| Hadia | Mobile joystick wiring in HUD, Timeline cutscene setup for MissionComplete, Exit glow Shader Graph creation, Distraction coin placement plus test, Level 1 final bake, AI code test | Timeline plays, exit glows after 3, throw works, bake done |
| Maham | Level 2 Lite geometry ProBuilder, Level 2 bake, Alarm glow Shader Graph creation, SoundAlert test, Post-processing tuning plus occlusion, Alarm plus ambient audio placement, Alarm sparks placement, AI code test | Level 2 plays, alarm glows, hearing works, post done |
Gate 3 PC integration passed. Android build and phone validation continue in Phase 4.

### Phase 2–3 integration and build notes

Start the game from Main Menu. Both levels require the keycard, artifact, and documents. The keycard unlocks the Vault. The third pickup unlocks the Exit. Go through the Exit and cross the extraction trigger. Level 1 continues to Level 2, which is the final mission.

- PC controls use WASD to move, Shift to sprint, C or Ctrl to crouch, Space to jump, E to interact, and Q to toss a coin. Hold the right mouse button and move the mouse to orbit the camera. The Pause button opens the overlay.
- Android uses a floating joystick and on-screen Crouch, Interact, Throw, and Pause controls. Drag the right side to orbit the camera. The HUD follows the screen safe area.
- Level 2 reuses the ProBuilder shell with a mirrored security route, two gallery dividers, revised pickups, and more security coverage. The imported museum model is a visual exhibit in the hall. The existing shell supplies the room collision.
- Both levels have baked lightmaps, light probes, and occlusion data. A shared Shader Graph supplies separate Exit and Alarm glow materials. Mission Complete plays a two-shot Cinemachine Timeline before showing its buttons.

#### Current room and camera gameplay

| Room | Layout and player decision |
| :--- | :--- |
| Reception | Eve starts behind the security desk. Watch the local patrol, then take either aisle through the benches and exhibits. The entrance patrol is quicker in Level 2. |
| Security | Staggered screens and equipment lockers divide the room into lanes. The keycard is beside the monitoring console. Cross during a gap in the camera sweeps, or approach the console from the front and use Interact to switch off this room’s cameras. Level 2 mirrors the console and adds a second checkpoint camera. |
| Gallery | Stone and metal collections provide distinct landmarks. The archive desk holds the documents. Cover and patrols still determine the safest approach. |
| Vault | The keycard unlocks the Vault door. The artifact is on a dedicated display behind a marked floor sensor. Either side aisle bypasses the sensor. The Level 2 strip is wider and raises suspicion faster. |
| Extraction | Collect all three items, return to Reception, and open the Exit. In Level 1, cross the trigger at the exit. In Level 2, follow the outdoor Terrain path to the trigger. |

- Eve uses a separate looping run animation when sprinting. Standing still with Shift held creates no sprint noise.
- Guard patrols use baked navigation around solid cover. Closed doors cut guard routes. A guard reacts to its own sight and hearing. Repeated coins cannot continuously reset an ongoing investigation.
- The centered suspicion meter explains what exposed Eve with separate messages for guards, cameras, sprint noise, and the Vault floor sensor. Door and console prompts use the current input method.
- The gameplay camera uses an upright Cinemachine rig. It initializes at Eve’s spawn, retracts before solid geometry, and eases back out when there is room. Manual orbit and the Mission Complete Timeline remain available.
- The HUD objective arrow follows the camera heading and displays the current destination and distance. It directs Eve through the next doorway until she reaches the objective’s room, skips pickups already collected, and switches to the Exit after all three items are secured.
- Each level has five guards. Reception, Security, and the Vault each have one guard. The Gallery has two patrols covering its north and south sections. Level 2 has faster reactions and stronger perception.
- Guards have wider cones, longer sight and sprint-hearing ranges, and lower chase thresholds in the deeper rooms. They investigate sprint noise and check a standing player’s exposed head above low cover. Crouching still reduces visibility, and solid walls block sight and attenuate footsteps. The covered spawn gives Eve room to watch the entrance patrol.
- Camera counts are two in Level 1 and four in Level 2.
- Guard contact during a chase, full suspicion, or zero health starts the full hands-up surrender and kneeling animation. Patrols stop, Eve's player object holds position, and Game Over opens after the clip completes (approximately 5.3 seconds). Retry resets the same level.

#### Build and integration check

Use Unity 6000.6.2f1. The build scene order is Main Menu, Main, Game Over, Mission Complete, then Level 2. Start a Play Mode check in Main Menu so the persistent GameManager handles scene transitions.

Automated Play Mode checks passed the full pickup-to-exit flow on both levels, including lock and unlock behavior, HUD changes, pause, cover occlusion, detection decay, Game Over, retry, and the Mission Complete Timeline. Both lightmap and occlusion bakes completed. Room regression checks also cover the upright camera at spawn, orbit, and doorway crossings, the console override, and a side-aisle bypass around the Vault sensor.

**Android status** — Touch controls are implemented. An APK and physical-phone results are still pending. See Phase 4 for the build and test procedure.

#### ProBuilder walkthrough for Maham

1. **Minutes 0–5.** Open Level 2 and identify the reused gallery shell, the entry and vault openings, and the two new divider meshes. Keep ProBuilder object scale at (1, 1, 1).
2. **Minutes 5–15.** Move a divider in a scratch copy of the scene. Use face or edge editing to resize it. In top view, check the patrol paths and verify that Eve can pass on both sides.
3. **Minutes 15–23.** Check collider coverage and playtest sight lines. Crouch behind a crate, then step into a clear lane. Watch the suspicion bar and confirm a guard can patrol without stopping against cover.
4. **Minutes 23–30.** Review which objects contribute to baked lighting and occlusion. Run the bake after static geometry changes. Play from Main Menu and verify pickups, Vault, Exit, and the Next Level transition before handing back changes.

### Phase 4, Minimum Work for CSC495

Work in the existing game scenes in Unity `6000.6.2f1`. Pull `main` and fetch the Git LFS assets before testing. Use the current two-level game and check the features already merged.

#### Hadia

- [x] **Difficulty implementation.** Main Menu has Easy, Normal, and Hard controls, defaults to Normal, and passes the choice through `GameManager.SetDifficulty` before loading Level 1. The merged `LevelSecurity` applies that choice. Combined Play Mode and phone checks remain pending. See [Step 6](HADIA_STEP_6.md).
- [x] **UI Toolkit and score implementation.** MissionComplete immediately shows standing Eve and the UXML/USS results board, reads `GameManager.LastRunSummary`, and connects Next Level, Replay, and Menu. Next Level appears after Level 1 only. Isolated results checks passed before integration; real extraction and phone checks on the merged version remain pending. See [Step 8](HADIA_STEP_8.md).
- [ ] **Music phone mix and sign-off.** Hadia imported Eric Matyas's looping Dark Things as `Resources/Audio/Dark-Things.ogg`, replacing the previous track on 27 December. GameManager loads it automatically through GameplayMusic, with quiet playback, pause/background handling, alarm ducking, and silence outside gameplay. Main Menu > Credits includes the in-game attribution. Import is complete; listen to the loop and verify alarm/footstep/coin balance on the phone. See [music and simplified results setup](HADIA_MUSIC_AND_RESULTS.md).
- [ ] **AR.** Add a View Artifact action to Mission Complete. On a supported Android phone, use AR Foundation and ARCore to detect a surface and place one artifact with a tap. Return to the results on Close. Check that results and replay remain usable if AR is unavailable or camera access is denied.

#### Hadia implementation handoff

**2026-12-27 full surrender animation:** Hadia imported MotionSmith_surrender_hands_up_take1.fbx. The shared player controller now plays its complete Humanoid surrender and kneeling clip (about 4.97s), with the old procedural hand IK removed. Game Over waits for the clip plus 0.35s instead of cutting it off at 1.75s. The source FBX and full frame range are retained; root motion is baked/disabled to keep the player object in place. Android C# compilation and 28 isolated native Play Mode checks passed. See [surrender setup and checks](HADIA_SURRENDER.md). Production-room and phone visual checks remain pending.

**2026-12-27 music replacement:** GameplayMusic now loads Hadia's imported Dark-Things.ogg in both levels. The old HeistLoop.ogg was deleted and its importer metadata moved to the new track where possible to preserve the audio GUID. Main Menu credits and the music guide now name Dark Things by Eric Matyas. OGG header, credits UXML, and Android C# compilation were checked; listening and loop balance remain phone checks. The surrender clip was subsequently imported and connected as recorded above.

**2026-12-27 gameplay brightness:** The shared GameplayVolume profile now applies +0.35 stops of post exposure and reduces vignette intensity from 0.16 to 0.12. Its global volumes cover every room in Main and Level2, including the outdoor extraction path. Existing lightmaps and room lights are retained, so no lighting bake or manual scene setup is needed. Both scene references and enabled camera post-processing were checked; phone brightness/readability still needs a visual check.

**2026-12-27 camera smoothing:** Both gameplay scenes now use gentler automatic yaw recentering (0.4s smoothing, 120 degrees/second limit), a 0.6s delay after manual orbit, 0.14s position following, and 0.38s recovery after wall obstruction. Mouse and touch orbit sensitivity are reduced. Initial spawn framing and immediate wall collision retraction remain intact. Android C# compilation passed; visual checks of sharp turns, stopping, touch orbit, and doorways on both levels remain pending.

**2026-12-25 results cleanup:** Mission Complete shows only mission information, player score/performance, and navigation. Music and icon attribution moved to a separate Main Menu > Credits panel, created automatically without scene wiring. Android C# compilation passed; phone layout and Credits navigation still need a visual check.

**2026-12-25 distraction correction:** The coin prefab hearing radius is now 10m. Guard investigations use reachable NavMesh points and continue through travel/arrival instead of ending after three seconds; brief looking-around and return-to-patrol follow, with a 15-second safety limit. Repeated noises do not reset an active investigation and an active chase keeps priority. See [coin distraction check](HADIA_COIN_DISTRACTION_FIX.md); production-room and phone checks remain pending. AR remains Hadia's next new feature.

**2026-12-25 input fix:** Gameplay polling now uses the installed new Input System through GameplayInput. Old Input API calls were removed from player movement, interaction, coin throwing, camera orbit, and the vault terminal, matching Active Input Handling = New and the existing production UI modules. Touch controls retain their MobileInput bridge. See [input mismatch fix/checks](HADIA_INPUT_FIX.md); regression checks on both levels and the phone remain pending.

**2026-12-25 icon controls:** MobileActionPanel now loads optional Sprint/Crouch/Interact/Throw sprites from `Resources/MobileIcons`, replaces labels when each sprite is present, and preserves safe positioning and toggle highlights. A dedicated PNG importer handles Sprite settings. Recommended Game-icons.net artwork and CC BY attribution are documented in [mobile icon setup](HADIA_MOBILE_ICONS.md). All four PNGs are imported. Hand was renamed Interact, metadata names were aligned with the original GUIDs preserved, and import settings normalize the supplied monochrome masks. Crouch uses the Leremy/Flaticon alternative with updated attribution. Phone recognition/appearance checks remain pending.

**2026-12-25 mobile UI update:** Main and Level2 have a styled, adaptive two-by-two action panel within the safe area, with extra edge padding and controls above the camera-drag target. Mobile Sprint is now a one-tap toggle; crouch and interruptions cancel it. Hadia imported both Kenney Voiceover Pack lines: `Resources/Audio/mission_failed` plays on Game Over and `Resources/Audio/mission_completed` plays on Mission Complete for either level. Both play once and honor Mute. See [mobile UI and voice setup](HADIA_MOBILE_UI_AND_VOICE.md); final Android clipping/readability and device voice playback checks remain pending.

**2026-12-25 feedback audio:** Guard sight, capture, and successful required-objective pickups now use three short Kenney Interface Sounds cues. GameManager owns the shared sources; warning reports are throttled across guards and capture plays once per attempt. The old looping siren is muted while alarm visuals and detection rules remain active. See [feedback sound checks](HADIA_FEEDBACK_SOUNDS.md); listening and phone balance remain pending.

**2026-12-24 presentation change:** At Hadia's request, the MissionComplete scene no longer contains its Timeline director, moving reveal actor component, or sweep cameras. A fixed camera shows Eve standing beside the immediate score board. Old reveal assets remain archived but are unused by this scene.

The merge retains the completed player and UI work: crouch and standing clearance,
camera follow/orbit corrections, replacement footsteps, standing locomotion Blend
Tree, mobile pointer handling and toggle Sprint, difficulty
selection, HP/score HUD, reusable optional loot case, and UI Toolkit results.
Guides: [Step 4](HADIA_STEP_4.md), [Step 5](HADIA_STEP_5.md),
[Step 6](HADIA_STEP_6.md), [Step 7](HADIA_STEP_7.md), and [Step 8](HADIA_STEP_8.md).
These guides record their implementation-time scope; the current checklist here
supersedes their future-step plans. Keep the existing in-level Canvas pause.
Additive pause, an Audio Mixer overhaul, and additional art passes are not new
release requirements. Optional loot is reusable but is not required for release
and no final case placement is claimed. Existing extra result fields and animation
work are retained; they do not expand the completion checklist.

Cross-check the merged difficulty menu/presets, touch Throw/physical coin,
terminal and loot interaction prompts, both scene HUDs, outdoor Level 2 extraction,
and immediate results navigation. Compilation and structural checks do not replace
Play Mode or device sign-off.

#### Maham

- [ ] **Presets, AI, and scoring.** Check Easy, Normal, and Hard from Main Menu. Easy disables two guards, Normal uses the scene's five guards, and Hard adds a Gallery rover and stronger detection. Check that a guard patrols, reacts to sight or sound, and returns to patrol. Verify that the three required pickups and extraction produce 350 points and that Retry starts a fresh attempt.
- [ ] **Physics, health, Visual Scripting, and Terrain.** Verify that a coin's first impact triggers one sound and investigation cue, the Vault sensor deals damage and zero health leads to Game Over, and the Level 2 terminal's light changes when the bypass starts and expires. Check that the 60-second bypass restores the sensor and that the outdoor Terrain path reaches the Level 2 extraction trigger after all three pickups.
- [ ] **Optimization.** Profile one repeatable route on an Android phone. Record CPU frame time, rendering cost, and memory. Make one change based on the measurements and rerun the same route on the same phone. Save the before and after values.
- [ ] **Build.** Produce the final Android APK with the production scenes and AR settings. Record the commit used for the build and provide the tested APK.

### Phase 5, Release Evidence

Hadia and Maham can use one ARCore-capable phone for the final APK check. Start from Main Menu and complete both levels using touch. Check capture and same-level Retry, results and score, music, and AR placement and return. Record the phone model, build commit, test outcomes, one piece of tester feedback, and any fix made in response. Keep the profiling numbers with the test record.

## CSC495 Course Coverage

| Unit | Already in the game | Completion evidence |
| :--- | :--- | :--- |
| 1. Gameplay, HUD, difficulty, and planning | Two levels, playable character, objective HUD, scoring, presets, and team plan. | Select a difficulty from Main Menu and show the final score. |
| 2. Scenes, objects, and assets | Scenes, hierarchies, prefabs, imported assets, ProBuilder rooms, and outdoor Terrain. | Walk the Level 2 Terrain extraction path in the game. |
| 3. Graphics, audio, UI, and animation | URP, Shader Graph, particles, lighting, post-processing, game sounds, Animator, Cinemachine, and Timeline. | Play the music and show the UI Toolkit score board with standing Eve. |
| 4. C#, Visual Scripting, movement, physics, and win/lose | C# events, physical coin, health damage, capture and extraction, and the terminal with random spawning and a Script Machine graph. | Demonstrate coin impact, zero-health capture, and the bypass light and timer. |
| 5. Enemy AI and optimization | Guard sensors, FSM, NavMesh, baked lighting and occlusion, and mobile URP settings. | Show guard behavior and the before and after phone performance measurements. |
| 6. Build, testing, feedback, and AR | Android project and production scenes configured. | Provide the tested APK and phone test record. Place the artifact in AR and return to results. |

### Scope Cuts for the Course Release

- Optional loot, premium cases, bonus scores, and expanded results statistics.
- Extra museum dressing, artwork, rooms, and new enemy types.
- Additive Pause, a full HUD conversion, extra HUD readouts, Blend Trees, and scripted root motion.
- Audio Mixer overhaul, extra cutscenes, a recorded demo, and a required second phone.

Use the current Canvas HUD and pause overlays, Animator states, standing-player results, guard roster, and room assets. Fix issues that block the existing gameplay or the course checks.

## Troubleshooting Reference - Manual Fixes Plus AI Suggestions
| Symptom | Cause | Fix In Unity |
| :--- | :--- | :--- |
| Push rejected | Local behind remote | git pull --rebase origin main then git push origin main |
| Upstream gone | Local main points to deleted branch | git branch --set-upstream-to=origin/main main |
| File too large | LFS missing | Check LFS tracking and coordinate with Hadia |
| Merge conflict in .unity | Scene has overlapping edits | Coordinate the scene merge with Hadia, Maham, and the affected feature owner |
| Missing script reference | Script not pushed or not compiled | Check script pushed and compiled |
| NullReference on singleton | Instance null | Add null check, assign in Inspector |
| Scene not in Build Profiles | Scene not added | Maham checks the active scene list and verifies the launch order |
| Pause does not open | Pause action or Canvas reference is missing | Check the pause button binding and the overlay in each gameplay scene. |
| Time does not resume | TimeScale not reset | Check Resume sets Time.timeScale = 1f |
| Score panel missing | UI Toolkit binding is missing | Check the `UIDocument`, UXML, PanelSettings, and MissionCompleteController. Results now appear immediately. |
| Player resets on level change | Expected | Each level has own spawn |
| Pink materials | Wrong shader | Change to Universal Render Pipeline/Lit |
| IInteractable not found | Interface missing | Ensure PlayerInteraction.cs includes IInteractable, DoorController implements it |
| Duplicate GameManager after Play twice | Fast Enter Play Mode | Add duplicate guard in Awake, destroy new one, remove duplicate in Main, DONE |
| HUD invisible | Canvas HUD is hidden | Check `HUD_Canvas` and the safe-area child in both gameplay scenes. |
| Guard sees through walls | Obstacle mask or collider missing | Check obstacleMask includes Environment, raycast uses obstacleMask, walls have colliders |
| Suspicion never decays | Decay missing | Check DetectionManager Update calls ReduceSuspicion when no one sees player |
| Two suspicion values | GuardFSM has own float | GuardFSM must read DetectionManager.Instance.suspicion, no own float |
| Two ObjectiveManagers | Obsolete placeholder restored | Hadia removes the obsolete World placeholder and verifies the integrated ObjectiveManager |
| CameraFollow still in Main | Obsolete camera component restored | Hadia checks the scene uses the integrated Cinemachine rig |
| Joystick does nothing | Touch flag or wiring missing | Check MobileInput.UseTouch true on Android, HUD PointerDown and PointerUp, PlayerController reads MobileInput first |
| Build fails on Android | Build list, backend, or XR validation | Check Build Configuration, IL2CPP and ARM64, and the ARCore validation results in the active Android profile. |
| Frame rate low | Too many Realtime lights or Bloom high | Reduce Bloom to 0.25, Realtime lights 2 max, bake lights, turn off HDR, MSAA 2x |
| Player falls at doorway | Floor gap -20 to -40 | Check Floor_Corridor at (0, -0.1, -30), Scale (20, 0.2, 20), ProBuilder scales (1,1,1) |
| Player stays short after crouch | Crouch height not restored | Check PlayerController restores height to 1.8 on crouch release |

## Viva Reference

Hadia shows difficulty, the UI Toolkit score board, music, and AR from the final APK. Maham shows guard behavior, the coin, the terminal and its Visual Scripting graph, and the Level 2 Terrain exit. Use the phone test record and profiling measurements as release evidence.
