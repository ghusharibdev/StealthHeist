# Stealth Heist - TEAM_NOTES.md

## How To Use This File
Use Phases 4–5 for the remaining work, the owner of each feature, and the release checks. The Phase 2–3 notes record how the current game was built. The course coverage table identifies what the game demonstrates today and what each owner still needs to deliver.

## Project Summary

Stealth Heist is a third-person Android stealth game set in a museum at night. Sneak past patrols and cameras, collect the keycard, documents, and artifact, then extract. The keycard opens the Vault. Collecting all three required items unlocks the exit. Capture or zero health leads to Game Over and same-level Retry.

The project has two playable museum layouts. Level 2 reuses the building with a different route and stronger security. Difficulty selection, optional vault loot, scored heist results, a security bypass, and artifact viewing extend the same two-level game.

## Current Build Status

Baseline reviewed on GitHub `main` at `aeda54d`, using Unity `6000.6.2f1`. The existing levels have objective guidance, keycard and exit locks, guard patrols on baked NavMeshes, surveillance, a vault floor sensor, coin distraction, mobile HUD controls, Cinemachine, and the Mission Complete Timeline. Capture plays Eve’s surrender before Game Over and Retry returns to the same level.

Earlier desktop Play Mode checks on the matching project files passed patrol, camera clearance, objective pickup, extraction, capture, and same-level Retry. The audit rerun timed out during Unity startup and compilation. The repo documents Android settings and a release procedure. An APK, phone results, and profiling evidence still need verification.

Maham’s `ad873aa` update adds run tracking and scoring in `GameManager`, including 100 points per required pickup and 50 for extraction. It records difficulty, active time, peak suspicion, alarm status, and loot data, and saves a `RunSummary` before Mission Complete. Both levels have 10 HP per second of active vault sensor damage and gameplay-camera post-processing. Level 1 Security and Vault dressing is in place.

The current gameplay HUD is Canvas. The UI Toolkit HUD prototype is present in `WorldTest`. Eve currently uses individual Animator states. The coin follows a scripted arc. The current pause overlay lives in each level.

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
Input: Active Input Handling = Both. Legacy Input.GetAxis plus MobileInput bridge.

## Repo Layout
Assets/Scripts/World/ GameManager attempt state and level security (Maham), MobileInput (Hadia)
Assets/Scripts/UI/ Menus, additive pause, results, UIManager, and gameplay HUD (Hadia)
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

| Owner | Feature groups | Release responsibility |
| :--- | :--- | :--- |
| Hadia | Player and controls, including locomotion, HUD, loot interaction, and the reveal. Menu presentation, including difficulty selection, UI Toolkit results, additive pause, and the audio mix. Artifact AR viewer. | Touch and AR device validation, presentation checks, and the player, scene flow, and AR sections of the viva. |
| Maham | Mission attempt state and scoring, security presets, guards, vault health damage, and loot placement. Vault bypass, countdown, Visual Scripting, and physical coin behavior. Terrain extraction, NavMesh, and URP post-processing. | Android APKs, device profiling, security playtests, and the gameplay systems, Android, and performance sections of the viva. |

### Main Only Workflow

- Pull before editing and before pushing. Use Git LFS for tracked large assets. Stage the scene, prefab, asset, and meta changes that belong together.
- Hadia coordinates the player, menus, and Level 1 presentation. Maham coordinates Level 2, security placement, and scene-list changes. Agree on editing windows for any shared scene and check the affected route together after merging.
- Hadia owns the player and UI-side interfaces. Maham owns the attempt record, security, and level state. Agree on the difficulty, score, loot, pause, and results interfaces before wiring the scenes.

### Ground Rules

- Build the new features into the existing museum levels and production menus. The three existing test scenes remain available for development checks.
- The keycard, documents, and artifact still gate the exit. Optional loot and the terminal bypass are extra routes to rewards. Keep the current two-level layout and use the existing exit door for the Terrain path.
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
| Level2.unity | Level 2 Lite | 4 |
| PauseMenu.unity | Reference scene in the baseline. Hadia converts it into the shared additive production pause screen. | Excluded in baseline. Add at 5 when wired. |
Test scenes WorldTest, PlayerTest, AITest are dev only, never in Build Profiles.
Level 2 grew from the Phase 1 placeholder into a playable level with its own layout and patrol difficulty.
The baseline overlays in Main and Level 2 provide Resume, Restart, Quit to Menu, and Mute. The release plan moves those actions into the shared additive pause screen.

### Scene Flow
Main Menu opens Level 1. Extraction in either level opens Mission Complete. Its Next Level button appears after Level 1 and opens Level 2. Replay restarts the completed level. Capture opens Game Over, where Retry restarts the current level. Each gameplay scene has its own pause overlay. Pause, Game Over, and Mission Complete can return to Main Menu.

### Persistence
GameManager: DontDestroyOnLoad singleton, survives scene changes, final location MainMenu only. Duplicate in Main deleted.
DetectionManager: Per scene singleton, fresh suspicion per level.
ObjectiveManager: Per scene, fresh objectives per level.
UIManager: Per scene, own Canvas.
Player, Guards, Props: Per scene.
GameManager survives scene changes. For release, it keeps the selected difficulty and the completed run summary. Each new attempt resets health, score, loot IDs, time, peak suspicion, alarm status, and bypass state. Opening the additive pause screen is part of the current attempt.
Enter Play Mode can retain static state with domain reload disabled. Check the project’s play settings and test by entering Play twice. Also verify that additive pause loads without resetting any mission state.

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
Suspicion 0 to 49: Patrol, bar green to yellow. 50 to 99: Suspicious, bar orange, alarm light glows. At 100 suspicion, Eve surrenders and Game Over opens after 1.75 seconds.

### Door And Objective Specification
Objectives: 3 Pickups, IDs: Key1, Artifact, Document. Each Trigger collider, rotation 45 deg per sec, emissive material.
Door: Starts Locked, isLocked true. ObjectiveManager OnAllCollected calls DoorController.Unlock for exit door. Vault door Unlock after Key1, separate DoorController with Unlock on Collect Key1.
Exit: Tag Exit, Trigger. If player enters Exit and collected is 3, GameManager.OnMissionComplete. If less than 3, HUD message: Need 3 objectives.

### UI Specification
HUD in Main and Level2: Top Left ObjectiveText Objective: 0 / 3. Top Center DetectionBar-Bg with DetectionBar-Fill. Top Right PauseButton. Bottom Left Joystick. Bottom Right CrouchButton, InteractButton, ThrowButton (Phase 3).
MainMenu: Title, Start Game, Quit. GameOver: Title Mission Failed, Restart, Menu. MissionComplete: Title Mission Complete, Next Level, Replay, Menu. PauseMenu: Title Paused, Resume, Quit to Menu, Mute button.
Safe Area: HUD root respects safe area. PanelSettings Scale With Screen Size, plus USS margin for notch. Test on phone with notch.
Fonts: White bold, size 24 ObjectiveText, size 18 buttons. Background rgba(0,0,0,0.6), rounded corners for detection bar.
The baseline uses a Canvas gameplay HUD. Phase 4 keeps that HUD for touch controls and adds a working UIDocument to the production Mission Complete screen.

### Mobile Controls Specification
Joystick: Left half, dynamic origin where finger touches, sets MobileInput.Horizontal and Vertical.
Crouch: Toggle button, sets MobileInput.CrouchHeld, button dark when active.
Interact: Tap button, sets MobileInput.InteractPressed true for one frame, then ResetFrame.
Throw: Tap button in Phase 3, spawns coin 5m ahead.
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

### Distraction, Phase 3 Simplified
Press Throw, spawn coin prefab 5m ahead, guards in 6m radius go to Suspicious and walk to coin for 3 sec. No inventory, no UI. Owner: Hadia, place coin prefab, test.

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
1. Accept GitHub invite to ghusharibdev/StealthHeist.
2. Install Git and Git LFS, run git lfs install.
3. Clone: git clone https://github.com/ghusharibdev/StealthHeist.git, cd StealthHeist, git lfs pull.
4. Open 【entity-Unity Hub¦canonical_name=Unity】, Add project from disk, select StealthHeist, Open. Wait Library 3 to 5 minutes.
5. Verify: Scenes MainMenu, Main, GameOver, MissionComplete, Level2, PauseMenu, WorldTest, PlayerTest, AITest. Scripts World, UI, Player, AI. Animations Player and Guards. Prefabs Player and Guards. Console no red errors.
6. Start the integrated game from MainMenu. Hadia verifies scene flow and uses PlayerTest or WorldTest for isolated checks. Maham uses AITest for patrol and sensor work.
Troubleshooting: Repo not found = invite not accepted. git-lfs not found = install Git LFS. Pink materials = wait compile, else change shader to URP/Lit. TMP missing = Window, TextMeshPro, Import TMP Essential Resources.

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

The baseline scene list is `MainMenu`, `Main`, `GameOver`, `MissionComplete`, `Level2`, in that order. Append the existing `PauseMenu` when the additive flow is wired. Keep `MainMenu` at index 0. `WorldTest`, `PlayerTest`, and `AITest` are development scenes.

For the Android APK, use IL2CPP, ARM64, Landscape Left, Active Input Handling Both, and minimum API 26 as the baseline. Validate the final Android profile and ARCore requirements in Unity. Maham owns the build and signing checklist and captures rendering, CPU, and memory results. Hadia verifies touch and the AR viewer.

## Script Specifications and Integration Reference
Use these references with the current C# files. Preserve the shared interfaces and validate Inspector wiring and UnityEvents in Play Mode. Follow the release ownership table for changes that span World, UI, Player, and AI.
### World and UI Scripts
`GameManager.cs` handles capture, the current level, pause, retry, and mission results. Maham adds difficulty and attempt tracking here. Hadia uses that state in the menus and HUD.
MobileInput.cs: Assets/Scripts/World/MobileInput.cs. Static, Horizontal, Vertical, CrouchHeld, InteractPressed, UseTouch, ResetFrame.
UIManager.cs: Assets/Scripts/UI/UIManager.cs. Canvas version, UpdateDetectionBar width, UpdateObjectiveText, ShowMissionComplete, ShowMissionFailed.
MainMenuController.cs: StartGame Load Main, QuitGame Application.Quit.
`GameOverController.cs` retries the current level through GameManager. `MissionCompleteController.cs` triggers the reveal, loads Level 2 after Level 1, and supports Replay and Menu. `PauseMenuController.cs` controls the in-level Canvas in the baseline and will load the shared additive pause scene for release.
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
The imported Museum Gallery Interior model is used as a visual exhibit. The ProBuilder shell supplies collision. See Phase 4 for the new artwork, surface materials, and licensing assignments.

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

The current vertical slice starts in Main Menu. Both levels require a keycard, an artifact, and documents. The keycard unlocks the Vault. The third pickup unlocks the Exit by the entrance. Open the Exit and cross the extraction zone to finish the level. Level 1 continues to Level 2. Level 2 is the final mission.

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
| Extraction | Collect all three items, return to the entrance, open the Exit, and cross the extraction trigger. |

- Eve uses a separate looping run animation when sprinting. Standing still with Shift held creates no sprint noise.
- Guard patrols use baked navigation around solid cover. Closed doors cut guard routes. A guard reacts to its own sight and hearing. Repeated coins cannot continuously reset an ongoing investigation.
- The centered suspicion meter explains what exposed Eve with separate messages for guards, cameras, sprint noise, and the Vault floor sensor. Door and console prompts use the current input method.
- The gameplay camera uses an upright Cinemachine rig. It initializes at Eve’s spawn, retracts before solid geometry, and eases back out when there is room. Manual orbit and the Mission Complete Timeline remain available.
- The HUD objective arrow follows the camera heading and displays the current destination and distance. It directs Eve through the next doorway until she reaches the objective’s room, skips pickups already collected, and switches to the Exit after all three items are secured.
- Each level has five guards. Reception, Security, and the Vault each have one guard. The Gallery has two patrols covering its north and south sections. Level 2 has faster reactions and stronger perception.
- Guards have wider cones, longer sight and sprint-hearing ranges, and lower chase thresholds in the deeper rooms. They investigate sprint noise and check a standing player’s exposed head above low cover. Crouching still reduces visibility, and solid walls block sight and attenuate footsteps. The covered spawn gives Eve room to watch the entrance patrol.
- Camera counts are two in Level 1 and four in Level 2.
- Guard contact during a chase, full suspicion, or zero health starts a hands-up surrender. Patrols stop, Eve holds position, and Game Over opens after 1.75 seconds. Retry resets the same level.

#### Build and integration check

Use Unity 6000.6.2f1. The build scene order is Main Menu, Main, Game Over, Mission Complete, then Level 2. Start a Play Mode check in Main Menu so the persistent GameManager handles scene transitions.

Automated Play Mode checks passed the full pickup-to-exit flow on both levels, including lock and unlock behavior, HUD changes, pause, cover occlusion, detection decay, Game Over, retry, and the Mission Complete Timeline. Both lightmap and occlusion bakes completed. Room regression checks also cover the upright camera at spawn, orbit, and doorway crossings, the console override, and a side-aisle bypass around the Vault sensor.

**Android status** — Touch controls are implemented. An APK and physical-phone results are still pending. See Phase 4 for the build and test procedure.

#### ProBuilder walkthrough for Maham

1. **Minutes 0–5.** Open Level 2 and identify the reused gallery shell, the entry and vault openings, and the two new divider meshes. Keep ProBuilder object scale at (1, 1, 1).
2. **Minutes 5–15.** Move a divider in a scratch copy of the scene. Use face or edge editing to resize it. In top view, check the patrol paths and verify that Eve can pass on both sides.
3. **Minutes 15–23.** Check collider coverage and playtest sight lines. Crouch behind a crate, then step into a clear lane. Watch the suspicion bar and confirm a guard can patrol without stopping against cover.
4. **Minutes 23–30.** Review which objects contribute to baked lighting and occlusion. Run the bake after static geometry changes. Play from Main Menu and verify pickups, Vault, Exit, and the Next Level transition before handing back changes.

### Phase 4, Gameplay, Museum Polish, and Android Playability

Use Unity `6000.6.2f1`. Pull `main` and run `git lfs pull` before opening the project. Start a baseline run from `Assets/Scenes/MainMenu.unity`. Use `Main.unity` for Level 1 and `Level2.unity` for Level 2. Test existing behavior before editing so you can isolate regressions.

Start with APK v1 and a baseline playtest. Fix gameplay blockers, add the three replay features, and polish the rooms. Check lighting, navigation, and performance before APK v2 and final device tests. Coordinate edits to both gameplay scenes and commit the room changes with their materials, prefabs, `.meta` files, and updated bake assets.

#### Hadia — Reception, Gallery, and Museum Artwork

1. **Plan the room pass.** Search the Hierarchy for `Reception Furnishings`, `Security Desk`, `Gallery Exhibits and Archive`, and `Gallery Cover`. In Reception, add a visitor directory, exhibit notices, and wall trim around the existing desk. Keep Eve’s spawn cover and both approaches to Security. In Gallery, place framed paintings and plaques near the existing stone and metal exhibits. Use different featured works on Level 2’s `East Exhibit Divider` and `West Exhibit Divider`. Keep the archive desk, the documents pickup, and at least one covered approach readable in play.
2. **Make a reusable painting prefab.** Import an original or licensed image as a Default texture with sRGB enabled and mipmaps on. Start with a 512- or 1024-pixel maximum size and inspect it from Eve’s camera on a phone. Create a quad with the image’s aspect ratio, assign a URP material with the artwork in its Base Map, and build the frame from thin cubes or a lightweight mesh. Remove colliders from the decorative quad and trim. Make a prefab under `Assets/Prefabs/Museum`, place it slightly in front of the wall to avoid flicker, and make material variants for additional paintings. Add a short TextMeshPro plaque where the player can approach it safely. Record the artwork title, creator, item URL, and license. The Met’s Open Access pages mark eligible images with an OA icon. [The Met Open Access](https://www.metmuseum.org/hubs/open-access)
3. **Paint the walls and tile the floors.** Create room-specific materials in `Assets/Materials` using `Universal Render Pipeline/Lit`. Put the tile image with visible grout in Base Map, set its texture Wrap Mode to Repeat, and adjust Tiling until the tile scale looks consistent from the camera. If the texture set includes a normal map, import it as Normal Map and start with a subtle strength. Assign the finish to `Floor_Entry` or `Floor_Main` through the renderer or ProBuilder material assignment. Use a matte material for the walls and add simple baseboards where they do not intrude into doorways. Check both levels for texture seams, flicker, and low-contrast door prompts. [Unity URP material reference](https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader)
4. **Place furniture and lighting.** Reuse current display stands and crates first. Add simple BoxColliders to solid plinths and large display cases. Match the layer of an existing cover prop so guard sight and the camera can respect it. Use baked accent lighting to highlight exhibits and route signs, and keep the palette dark enough to feel like a closed museum. Check visibility from Eve’s camera while standing and crouching.

#### Hadia — Touch Controls, HUD, and Camera Checks

**Step 5 implementation checkpoint, 2026-12-20:** Both levels now include a hold-to-sprint button above Crouch. Sprint uses the existing movement/animation/hearing path; crouch takes priority. Joystick, camera, and sprint pointers release on pause, focus loss, and backgrounding. Transient input cleanup preserves crouch during interruptions, while a new attempt resets it. The joystick has a 10% dead zone. Follow [Hadia's Step 5 phone checks](HADIA_STEP_5.md); device sign-off remains pending.

1. **Work in the Canvas already in the game.** In both scenes inspect `HUD_Canvas` → `HUD Safe Area`, `Mobile Joystick Zone`, `Mobile Camera Drag Zone`, and `Mobile Actions`. Use the existing `CanvasSafeArea`, `MobileControls`, and `MobileLookZone` components. Adjust anchors and button sizes within the safe area while keeping the joystick zone on the left and clear space for orbit on the right. Check for oversized raycast areas that intercept taps, especially around the action buttons. Put any first-run control hint near the existing objective message and leave the center of the screen clear.
2. **Test multitouch and interruptions on APK v1.** Walk with one thumb while orbiting with the other. Use Crouch, Interact, and Throw while walking. Release each finger outside its original zone and test that movement and camera input clear. Open Pause while moving, resume, then background and return. If input sticks, trace pointer ownership in `MobileControls.cs` and `MobileLookZone.cs` and reset their active pointers and `MobileInput` state on focus loss as well as scene changes. Verify each button’s existing Inspector binding after edits. Touch is gated by `Application.isMobilePlatform`, so keyboard and mouse Play Mode checks cover layout and gameplay while a real phone covers the touch path.
3. **Check chase and obstacle traversal.** Attempt the full release route without Shift or Space. Prefer reachable cover and clear bypasses where those solve a blocker. If touch needs sprint, feed a held button into the existing `MobileInput` and `PlayerController` sprint path so it uses the same run animation and noise behavior. Release it on pointer-up, pause, focus loss, and scene changes. Keep crouch, sprint, and stationary hearing behavior consistent.
4. **Check the guide and camera after moving scenery.** In `Objective Guide` verify the camera reference, the ordered pickups (keycard, documents, artifact), the `Extraction Zone`, and `Objective Route Doorways` in Reception-to-Vault order. Update the marker positions if the doorway route moves. Walk the return route and verify the arrow follows the next doorway back toward Reception. In `Cinemachine Gameplay` keep `UprightGameplayCamera`. Check spawn, tight cover, doorway crossing, and camera recovery near newly placed cases.
5. **Verify the screens from Main Menu.** Pick up the keycard in Security, documents in Gallery, and artifact in the Vault. Confirm the Vault unlocks on keycard pickup and the exit unlocks only after all three items are collected. Test Resume, Restart, Quit to Menu, and Mute from each level, first with the baseline Canvas and then with the shared additive pause scene. Get caught on Level 2 and check Retry stays on Level 2. Complete both levels to verify the Timeline and result buttons. Next Level should appear after Level 1 only.

#### Maham — Security, Vault, and Stealth Tuning

1. **Dress the Level 2 secure rooms.** Under `Security Control Room`, group equipment racks, screens, and warning labels around the existing `Security Console`. Give `Floor_Corridor` a separate utility tile material. Keep the keycard and the front approach to the console reachable. Preserve the mirrored route and the checkpoint camera. Under `Vault Collections`, add metal finish panels, anti-slip floor tiles on `Floor_Vault`, and visual markings around `Vault Floor Sensor`. Keep markings aligned to the trigger and light the `Vault Artifact Display`. Keep both side aisles clear of the sensor. Use thin visual geometry around `Door_Vault` and preserve the hinge, moving door collider, and open swing.
2. **Verify room interactions.** Check that the `Security Console` is on the existing interaction layer, and check `SecurityOverride` in the Inspector. Its Linked Cameras list should contain the intended room cameras and its Indicator and Offline Material should reflect the offline state. Enter the cameras’ sight, activate the console, then verify those cameras stop adding suspicion and unrelated cameras stay active. At the Vault, compare standing on the sensor, leaving it, and walking each side aisle. Verify the HUD shows the right detection cue and suspicion decays after leaving danger.
3. **Tune per room before changing the shared guard prefab.** Start in `AITest.unity`, then check the actual instances and checkpoint groups in `Main.unity` and `Level2.unity`. In `GuardVision` adjust one of View Radius, View Angle, or Suspicion Per Second at a time. In `GuardFSM` compare suspicion and chase thresholds and search duration. In `SecurityCamera` check sweep and view angles, rotation speed, and detection rate. Use the selected object’s gizmos to compare the cone against the room. Measure how long a moving player has to react on the same route before and after edits. Verify full-height walls block sight, crouched Eve is protected by intended cover, a coin draws the guard away briefly, and each patrol returns to its route.
4. **Check capture and audio.** Run past a chasing guard, then repeat with camera or sensor suspicion at its maximum. Eve should stop and surrender, nearby guards should stop, and Game Over should follow. Start the audio pass with `Assets/Audio/Phase` and the scene’s `Museum Room Tone`. Use the existing footstep, alarm, and coin cues. Balance ambience beneath the feedback and check the result on a phone speaker with Mute, Pause, and Retry.

#### Production Features, in Integration Order

Start each checkpoint from the real Main Menu and use the two production levels for sign-off. The quick wins establish run state, HUD, and lighting. The later handoffs add the terminal, Terrain extraction, and AR.

##### 1. Difficulty, Health, Score, and the Museum Look

- **Hadia — Difficulty menu.** Add Easy, Normal, and Hard to the existing Main Menu. Default to Normal, show the selection in text, and pass it to `GameManager` before launching Level 1.
  - **Implementation checkpoint, 2026-12-20:** The production Main Menu now has three selection buttons, a selected-difficulty label, and a green highlight. Normal is the fresh-launch default, and returning to the menu keeps the session's choice. Start passes the choice through `GameManager.SetDifficulty()` before loading Main. Follow [Hadia's Step 6 checks](HADIA_STEP_6.md). Maham's security-preset application remains pending.
- **Hadia — HUD, touch, and loot cases.** Add current HP and score to the two Canvas HUDs. Use a reusable `IInteractable` case with a unique ID, value, and emptied visual, plus the existing interaction prompt. Verify each case pays once, turns visibly empty, and resets on Retry. Fit the HUD and the optional terminal panel inside the phone safe area. Keep movement and camera pointer ownership separate.
  - **Implementation checkpoint, 2026-12-20:** Main and Level2 now have wired HP/score readouts under Pause. `LootCase` and `OptionalLootCase.prefab` use the existing interaction prompt and `GameManager.RecordLoot` contract, show an empty state, and reset for a new attempt. Optional loot changes haul, not score or required objectives. Follow [Hadia's Step 7 checks](HADIA_STEP_7.md). Final case placement, values, and premium configuration remain Maham's task; phone checks remain pending.
- **Maham — Security presets and loot placement.** Apply the selected preset before guards begin patrol and use Normal for a direct level start. Easy enables three guards with narrower vision and slower cameras. Normal keeps five with the current per-level settings. Hard uses those five plus one Gallery roving guard, wider vision, faster detection, and quicker camera sweeps. Leave a readable cover route to each required objective. Place a lower-value case on the optional Level 1 Vault route and the premium case on the guarded Level 2 route.
- **Maham — Gameplay lighting.** Verify the existing post-processing on both gameplay cameras and record the rendering cost on Android.
- **Hadia — Sound mix.** Add a licensed, looping 2D music track and an Audio Mixer with Music, Ambience, and SFX groups. Route room tone, alarm, footsteps, UI click, and positional coin sound to their groups. Maham connects the physical coin impact to the SFX group. Hadia tests cue readability on the phone speaker.

##### 2. Results, Pause, and Physics

- **Hadia — Production results and additive pause.** Use a `UIDocument`, UXML, and USS on `MissionComplete`. After the existing Timeline ends, display objective count, score, difficulty, active time, haul, alarm status, and the level bonus. Level 1’s **Undetected** bonus requires zero peak suspicion. Level 2’s **High-Value Haul** requires the premium case. Read Maham’s completed run summary. Keep Next Level, Replay, and Menu, with Next Level shown after Level 1. Convert the existing `PauseMenu` into a UI-only additive scene and bind both gameplay pause buttons to it. Keep a single active EventSystem and AudioListener. Resume unloads the pause screen, and Restart and Menu restore time before changing levels.
  - **Implementation checkpoint, 2026-12-21:** MissionComplete now creates the production UI Toolkit results from UXML/USS and reads the frozen run summary after the reveal. It displays score, objectives, difficulty, active time, optional haul, alarm status, and the level bonus. Next Level is limited to Main; Replay and Menu retain the existing scene flow. See [Hadia's Step 8 checks](HADIA_STEP_8.md). Physical-phone presentation and real extraction-to-results checks remain pending. Additive pause is the separate next step.
- **Hadia — Live locomotion and reveal.** Replace the standing Idle, Walk, and Run transitions with a 1D Blend Tree driven by the existing `Speed` parameter at **0, 3, and 5**. Preserve the crouch state and the Idle state used by surrender, or update the surrender target while preserving IK. Keep the current movement speeds and gravity. In the existing mission reveal, use a short non-in-place step for a reveal-only Eve actor and apply its movement through `OnAnimatorMove()`.
  - **Implementation checkpoint, 2026-12-20:** The standing Blend Tree is implemented, with crouch and surrender Idle retained. The reveal root-motion component and explicit Unity setup command are prepared. Run **Tools → Stealth Heist → Set Up Step 4 Reveal** to create and bind the reveal actor/track in the production scene. Follow [Hadia's Step 4 guide](HADIA_STEP_4.md); production framing, scene flow, and phone checks remain pending.
- **Maham — Physical coin and guard response.** Give the coin a Rigidbody, Collider, and mildly bouncy Physics Material. Launch with `AddForce` and use `OnCollisionEnter` for the impact sound and guard investigation. Resolve each throw once even if the coin bounces. Hadia verifies that the existing keyboard and touch controls still initiate the throw and that the cue is audible.
- **Maham — Vault terminal, timer, and Visual Scripting.** Add an optional **Bypass Vault Sensor** action to the Level 2 Security Console alongside the existing camera override. Spawn green access packets and black security packets at random positions every two seconds. Use a packet-type enum, keyboard and touch movement, and clamp the cursor to the panel edges. Catch green for **10 points**. Missing green or touching black costs **20 terminal integrity**. At zero, reset the terminal attempt. Catching three green packets disables the live vault sensor for **20 gameplay seconds**, with a visible countdown. Use a `Script Machine` graph to change the console light when the bypass starts and expires. Verify that pausing freezes the timer, expiry restores the sensor once, and closing or retrying clears the terminal’s local state.

##### 3. Extraction Terrain and Artifact AR

- **Maham — Level 2 extraction path.** Add a small Terrain outside the existing exit door with a gentle slope and painted path. Move the extraction trigger a short distance along it and update the objective guide target. Keep the existing door and all-three-items check. Verify the Terrain seam, collision, and guard NavMesh boundaries. Hadia checks camera clearance and touch traversal.
- **Hadia — Artifact viewer in Mission Complete.** Add **View Artifact in AR** to the real results UI. Connect the button to the results controller. Use AR Foundation and the Android ARCore provider in optional mode. Start XR on viewer entry, detect a floor or tabletop, and let the player tap to place the recovered artifact. Stop XR and restore the results camera on Close. If AR is unavailable or camera permission is declined, keep the results usable and explain availability beside the action. Test phone entry, placement, return, and replay. Give Maham the tested XR settings for the final Android build.

#### Cross-checks Before Release

| Owner | Cross-check | Expected result |
| :--- | :--- | :--- |
| Hadia | Maham’s run state, difficulty, vault bypass, Terrain exit, and physical coin. | Both levels finish by touch on Normal. Score and difficulty survive the correct transitions. The timer restores the sensor, the Level 2 exit is traversable, and each throw produces one investigation. |
| Maham | Hadia’s menus, additive pause, player animation, sound mix, and artifact viewer. | Results appear after the reveal, pause and retry retain the correct level, Eve crouches and surrenders, and leaving the viewer restores the results screen. |

A complete vertical slice from Main Menu through extraction and same-level Retry is the handoff to the next checkpoint. Each owner records the changed scene or asset, the steps to exercise it, and the observed result.

#### Shared — Art Integration and Baking

1. **Integrate one room at a time.** Compare before and after in Game view. Walk every doorway and intended bypass before and after adding solid props. Hadia coordinates Level 1 presentation and menu saves. Maham coordinates Level 2 and security saves. Agree on an editing window for shared scenes or supply reusable prefabs and materials for placement. Record new asset sources together with their license and attribution.
2. **Bake after static layout changes.** Keep the existing lighting settings asset for each scene. Hadia bakes Level 1 lighting and Maham bakes Level 2. In the Lighting window, generate lighting again after changing static meshes or baked lights. Use `Museum Light Probes` to check that Eve and guards stay readable near the new exhibits. If large occluding geometry changes, rebake each affected scene through the Occlusion Culling window and test the gameplay camera through doorways. [Unity Occlusion Culling window](https://docs.unity.com/en-us/engine/6000.6/manual/cameras/occlusion-culling/window)
3. **Refresh guard paths where colliders move.** Maham opens each affected level, selects `Guard Navigation`, and clicks Bake on the existing NavMesh Surface. The surface uses Physics Colliders, so confirm solid cover is on an included layer and decoration has no accidental collider. Check that the baked path reaches each checkpoint, that guards avoid door collision when a door is closed, and that they can take the intended route when it opens. Save the scene and its updated `GuardNavigation.asset`. [Unity NavMesh Surface reference](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshSurface.html)

#### Android APK and Performance

1. **Maham builds the baseline and final APKs.** In Unity Hub install Android Build Support, SDK and NDK Tools, and OpenJDK for `6000.6.2f1`. Use the Android Build Profile with Export Project and Build App Bundle off for an APK. Verify IL2CPP, ARM64, orientation, application ID, scene order, and the optional AR provider settings. For the final build, disable development profiling, record the build commit and APK checksum, and keep signing keys outside the repository.
2. **Maham measures performance.** Use the development APK with Autoconnect Profiler. Capture CPU frame time, rendering, memory, and the main spike on the same phone and route before and after the changes. Walk Reception → Gallery → Vault → extraction and retry once. Record the changes made in response to the measurements. [Unity Android profiling](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/testing-and-debugging/profile-on-an-android-device)
3. **Hadia verifies the device experience.** Run both levels by touch. Check safe areas, interruption handling, audio cues, character animation, and the artifact viewer on an ARCore-supported phone. Record the phone model, Android version, commit, observed outcome, and tester feedback. Split the second phone checks between Hadia and Maham.

#### Shared — Final Check on Two Physical Phones

| Check | How to pass |
| :--- | :--- |
| Boot and touch | Install the same APK on both phones. Start from Main Menu in landscape. Verify safe areas, two-thumb movement and camera, crouch, interact, throw, and pause. |
| Both missions | Finish both levels by touch. Verify all three pickups, Vault unlock, objective direction, extraction, the results Timeline, and the Level 1 Next Level button. |
| Difficulty and replay | Check Easy, Normal, and Hard in both levels across the team. Finish a run without loot, then test premium loot, health, score, haul, alarm status, active time, and the level bonus in the results. |
| Capture and recovery | Deliberately trigger capture. Watch Eve surrender, confirm Game Over, and retry the same level. Try Pause, Resume, Restart, Mute, Quit to Menu, and returning from the Android home screen. |
| Room and performance | Walk every room, door, and bypass, including the Level 2 Terrain exit. Check cover, patrol and camera clearance, readable cues, and performance. Verify the vault bypass timer and restore. |
| Optional AR | Place the recovered artifact and return to results on a supported phone. Check that ordinary results still work when AR is unavailable or declined. |
| Evidence | Each tester records phone model, Android version, build commit, pass or fail, and repro steps for any issue. Fix and retest crashes, softlocks, and touch blockers before sign-off. |

### Phase 5, Viva and Release

- **Hadia** documents and presents the scene flow, difficulty menu, additive pause, HUD and UI Toolkit results, Blend Tree, mix, and artifact viewer. Include asset credits and the touch and AR test outcomes.
- **Maham** documents and presents scoring and attempt state, guard FSM and presets, terminal Visual Scripting, coin physics, and Terrain extraction. Include the release APK, build commit, checksum, profiling route, and the change made from device feedback.
- Hadia and Maham combine their sections in `VIVA.md` and verify the walkthrough against the same APK.

## CSC495 Course Coverage

| Unit | In the current game | Evidence to add for release |
| :--- | :--- | :--- |
| 1. Design, HUD, and difficulty | Two levels, playable character, objective HUD, start and end conditions, team plan. | Hadia shows difficulty, score, and the gameplay HUD. Maham demonstrates the three security presets and per-attempt scoring. |
| 2. Scenes, objects, and assets | Hierarchies, prefabs, ProBuilder rooms, materials, and imported models and audio. | Maham shows the TerrainData, walkable TerrainCollider, and Level 2 extraction route. |
| 3. Graphics, audio, UI, and animation | URP lighting, Shader Graph, particles, ambience and effects, Canvas, Animator, Cinemachine, and Timeline. | Hadia shows live UI Toolkit results, the Blend Tree, scripted root motion in the reveal, and the mixer routes. Maham shows gameplay-camera post-processing. |
| 4. C#, Visual Scripting, movement, spawning, physics, and win/lose | C# components, events, movement, coin instantiation, triggers, and capture/extraction. | Hadia demonstrates HP, additive pause, and same-level Retry. Maham shows Rigidbody coin collision, panel bounds, timed random spawning, packet rules, and the sensor timer with its Script Machine. |
| 5. AI and optimization | Vision, hearing, surveillance, FSM, NavMesh, occlusion, and mobile URP settings. | Maham records CPU, rendering, and memory measurements before and after on a phone and documents the resulting tuning. |
| 6. Release and AR | Android project settings and documented build steps. | Maham records the APK and build commit. Hadia demonstrates artifact placement and return to results. Hadia and Maham record device outcomes and feedback. |

The in-game terminal applies the movement, spawning, catch/avoid, and timer exercises in the same museum. StealthHeist uses Unity 6.6 URP and Cinemachine for the third-person setup. The exact Built-In FreeLook exercise is evidenced by the existing Lab 5 submission where the course requests that specific setup.

## Release Quality Gates
Verify fixes in the relevant test scene and in the integrated levels. Confirm the Unity Console has no new errors, check the shared contracts, and review the corresponding release notes.

- Complete both levels by touch. Verify all three required pickups, both ways through the Vault, the Level 2 Terrain exit, and the Timeline followed by UI Toolkit results.
- Check the additive Pause, Resume, Restart, and Menu actions, then capture and same-level Retry. Confirm the attempt resets only when a new run starts.
- Check difficulty, HUD health and score, loot and bonus outcomes, the countdown and sensor restore, and one investigation per coin impact.
- Verify Bloom, Vignette, soundtrack, directional coin sound, and the alarm on a phone. Review museum art credits, collision, cover, and guard navigation.
- Verify supported-device AR and the ordinary results flow on a phone without AR access. Review the profiling results and tester feedback.
- Review the same final APK and viva together. Each owner signs off on their implementation and their cross-check.

### Cut List: Do Not Build
Save / checkpoint with PlayerPrefs, cut to Restart Level only.
Settings menu with volume slider, cut to master mute button only.
3 new rooms for Level 2, cut to Level 2 Lite.
Behavior trees, cut, FSM is course topic and viva strength.
Minimap, cut.
Multiple guard types, cut, 1 guard prefab with tuned stats for Level 2.
Custom Blender models, keep ProBuilder plus Mixamo plus POLYGON pack.
Multiplayer, cut.
Inventory UI stays out of scope. The game shows required objectives during play and the optional loot total on the results screen.
Cutscene for every level, cut, one Timeline for MissionComplete only.
Demo video, cut. Viva uses live demo plus docs, no recorded video.
Not cut: Coding, diagrams, summaries, guides, build notes, bug fixes, VIVA merge. These are AI assisted but still to be done, not skipped.

### End Goal
A playable Android stealth game with two museum levels, selectable difficulty, optional loot and vault bypass, a short outdoor extraction, scored results and an optional artifact viewer. The release includes the Android APK, recorded device and performance checks, and a viva grounded in the production gameplay.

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
| Pause does not open | Pause action or scene binding is missing | For the baseline, check the in-level Canvas reference. After the additive change, check the pause button binding and PauseMenu entry in the active scene list. |
| Time does not resume | TimeScale not reset | Check Resume sets Time.timeScale = 1f |
| UI missing | UIDocument missing | Each scene needs own UIDocument plus PanelSettings, or Canvas active in latest HUD |
| Player resets on level change | Expected | Each level has own spawn |
| Pink materials | Wrong shader | Change to Universal Render Pipeline/Lit |
| IInteractable not found | Interface missing | Ensure PlayerInteraction.cs includes IInteractable, DoorController implements it |
| Duplicate GameManager after Play twice | Fast Enter Play Mode | Add duplicate guard in Awake, destroy new one, remove duplicate in Main, DONE |
| HUD invisible | UIDocument or PanelSettings missing | Check PanelSettings, UIDocument Source Asset HUD.uxml in Assets/Scripts/UI, Z-order, GameObject active, or Canvas active in latest HUD |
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
Hadia and Maham prepare the live walkthrough and check it against the release documentation.
1. Show own system in Play, explain manual work: placing, wiring, tuning, plus AI code review.
2. Change one value in Inspector and explain result.
3. Present own 1-page summary, AI drafted, human reviewed.
4. Present the diagrams. Hadia covers scene flow, results, and artifact presentation. Maham covers the guard FSM, sensor bypass, and extraction route.
5. Short answers to:
Why CharacterController instead of Rigidbody?
Why FSM instead of behavior trees?
Why UI Toolkit instead of Canvas in this project? Plus why HUD moved to Canvas in actual implementation?
Why URP instead of Built-in?
Why multi-scene instead of single scene?
How does additive pause keep the current scene and restore input?
What does Shader Graph do in this project?
What does Timeline do in this project?
What is difference between GuardVision and SecurityCamera detection?
How does crouching affect detection?
Why Baked lights for mobile?
How does MobileInput bridge work?
Why Cinemachine instead of custom CameraFollow? Mandatory question.
Hadia and Maham add their implementation and verification notes to the shared VIVA.md.
Good answers:
CharacterController: No physics push, stable on slopes, easy crouch height, no tipping.
FSM: Five states make each guard’s behavior readable and easy to debug. The cameras report suspicion through the shared DetectionManager.
URP: The project uses URP mobile and PC assets, Shader Graph for emissive cues, and Volume post-processing.
Multi-scene: Gameplay and results load as separate scenes. The planned additive pause retains the current level and objective state.
Baked lights: Static lights baked once, 2 Realtime max, mobile frame rate.
Cinemachine: Built-in damping, collision, Third Person Follow, Timeline integration, no custom camera bugs, industry standard. CameraFollow was Phase 1 temporary only.
