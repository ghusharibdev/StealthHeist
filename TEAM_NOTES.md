# Stealth Heist - TEAM_NOTES.md

## How To Use This File
Phases 4–5 contain the current tasks and Unity walkthroughs. Before making changes in Unity, read the ownership and scene-editing rules. Validate changes in the relevant test scene and in the integrated game. The viva uses a live demo and reviewed notes.

## Project Summary
Stealth Heist is a 3D third person mobile stealth game. Player infiltrates a museum at night, avoids guards, collects 3 objectives, unlocks exit, escapes.
Win: Collect 3 and reach exit.
Lose: Suspicion reaches 100, or health reaches 0, GameOver.
Core loop: Sneak, use cover, time patrols, collect, unlock, escape.
Scope: One museum, one vault, two levels. Level 2 is Level 2 Lite: same building, new layout, harder patrols. No new building, no new guard type, no save, no settings menu.

## Engine And Technical Stack
Unity 6.6 (6000.6) Supported release, URP.
Android, Landscape Left, Mobile.
Cinemachine 3 is MANDATORY, not optional. CameraFollow is temporary Phase 1 only, must be deleted by end of Phase 2.
Timeline, mission complete cinematic.
Shader Graph, alarm glow plus exit glow.
CharacterController, player movement.
Physics.Raycast and OverlapSphere, guard vision, interaction, camera.
Animator plus Mixamo.
SceneManager loads gameplay and results scenes. Pause uses a Canvas overlay inside each gameplay scene.
Git plus 【entity-GitHub¦canonical_name=GitHub】 with LFS.
Input: Active Input Handling = Both. Legacy Input.GetAxis plus MobileInput bridge.

## Repo Layout
Assets/Scripts/World/ Hadia: GameManager, MobileInput
Assets/Scripts/UI/ Hadia: UIManager, menu controllers, HUD.uxml, styles.uss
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

The Phase 2–3 integration notes record the playable PC baseline. Phases 4–5 cover museum polish, Android testing, and release.

| Owner | Current ownership |
| :--- | :--- |
| Hadia | Player, camera, pickups, HUD and mobile input, menu and scene flow, shared scene integration, Reception and Gallery art in both levels, and the final viva document. |
| Maham | Guards, cameras, doors, sensors, and stealth balance, Security and Vault art in both levels, Android builds, device performance, and build notes. |

### Main Only Workflow

- Pull before editing and before pushing. Use Git LFS for tracked large assets. Stage only the files included in your change.
- Hadia coordinates edits to shared scenes, including Main, Level2, and the menus. Maham can edit an agreed scene or section during a reserved window. Use prefabs and materials for handoffs and avoid editing the same scene at the same time.
- Hadia owns World, UI, and Player changes and can use WorldTest and PlayerTest. Maham owns AI and Android Build Profiles and can use AITest. Coordinate changes to the shared gameplay contracts before pushing.
- If a scene rebase conflicts, stop and coordinate with Hadia before resolving it. Preserve both edits and verify the merged scene in Unity. Both owners test the integrated game.

### Ground Rules

- Keep the current two-level museum. Phase 4 includes visual and audio polish, mobile usability fixes, and stealth tuning. Keep pickup, exit, and interaction routes intact.
- Use material changes, prefab additions, or filler geometry as appropriate. Preserve the original ProBuilder collision shell and keep ProBuilder scale at (1, 1, 1).
- Use Cinemachine for the player camera. Keep one active DetectionManager and one active ObjectiveManager per level, with scripts in their owners’ folders.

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
| PauseMenu.unity | Standalone reference scene. The playable overlays are in Main and Level2. | Excluded |
Test scenes WorldTest, PlayerTest, AITest are dev only, never in Build Profiles.
Level 2 grew from the Phase 1 placeholder into a playable level with its own layout and patrol difficulty.
Pause is an overlay in Main and Level 2, with Resume, Restart, Quit to Menu, and Mute.

### Scene Flow
Main Menu opens Level 1. Extraction in either level opens Mission Complete. Its Next Level button appears after Level 1 and opens Level 2. Replay restarts the completed level. Capture opens Game Over, where Retry restarts the current level. Each gameplay scene has its own pause overlay. Pause, Game Over, and Mission Complete can return to Main Menu.

### Persistence
GameManager: DontDestroyOnLoad singleton, survives scene changes, final location MainMenu only. Duplicate in Main deleted.
DetectionManager: Per scene singleton, fresh suspicion per level.
ObjectiveManager: Per scene, fresh objectives per level.
UIManager: Per scene, own Canvas.
Player, Guards, Props: Per scene.
GameManager survives. Everything else resets on new level.
Fast Enter Play Mode: Unity 6.6 reloads scene only, statics not reset. Every singleton handles duplicates in Awake: if Instance exists and is not this, destroy this GameObject and return. Test by pressing Play twice.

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
Health 100, Guard touch damage 25, plus suspicion spike 30.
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
Latest HUD reality: Canvas HUD, positioning fixed, detection bar width method, UIManager Canvas version. UIDocument failed to render.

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
Detection rule: Only GuardVision and SecurityCamera call AddSuspicion. GuardFSM reads DetectionManager.Instance.suspicion, does not keep own float.

### Integration Wiring - Manual Drag And Assign
| Source | Event | Target | Method |
| :--- | :--- | :--- | :--- |
| Player | OnPlayerCaught | GameManager | OnPlayerCaught |
| Player | OnInteracted | DoorController | Interact |
| Guard | OnPlayerDetected | DetectionManager | AddSuspicion |
| SecurityCamera | OnPlayerDetected | DetectionManager | AddSuspicion |
| Pickup | OnCollected | ObjectiveManager | Collect |
| DetectionManager | OnSuspicionChanged | UIManager | UpdateDetectionBar |
| ObjectiveManager | OnAllCollected | GameManager | OnMissionComplete |
| ObjectiveManager | OnCollected | UIManager | UpdateObjectiveText |
Menu buttons wire to scene controllers, which call GameManager. Manual wiring in Inspector, not code writing.

## First Time Setup - Manual Plus AI Draft
1. Accept GitHub invite to ghusharibdev/StealthHeist.
2. Install Git and Git LFS, run git lfs install.
3. Clone: git clone https://github.com/ghusharibdev/StealthHeist.git, cd StealthHeist, git lfs pull.
4. Open 【entity-Unity Hub¦canonical_name=Unity】, Add project from disk, select StealthHeist, Open. Wait Library 3 to 5 minutes.
5. Verify: Scenes MainMenu, Main, GameOver, MissionComplete, Level2, PauseMenu, WorldTest, PlayerTest, AITest. Scripts World, UI, Player, AI. Animations Player and Guards. Prefabs Player and Guards. Console no red errors.
6. Open the relevant test scene. Hadia uses PlayerTest, WorldTest and the menu scenes. Maham uses AITest.
Troubleshooting: Repo not found = invite not accepted. git-lfs not found = install Git LFS. Pink materials = wait compile, else change shader to URP/Lit. TMP missing = Window, TextMeshPro, Import TMP Essential Resources.

## URP, Lighting And Post Processing - Manual Only
### Creating Materials - Manual
Right-click Project, Create, Material. Shader, Universal Render Pipeline/Lit. Adjust Base Map, Smoothness, Metallic. Save into Assets/Materials.
### Adding Lights - Manual
Right-click Hierarchy, Light, Spot Light. Mode: Baked for static, Realtime for moving only. Limit: Max 2 Realtime lights per scene in Main and Level2. All other lights Baked. Dark museum: Lighting, Environment, Source = Color, pick dark grey.
### Post Processing - Manual
Right-click Hierarchy, Volume, Global Volume. Profile, New, save into Assets/Settings. Add Override, Bloom, Vignette, Color Adjustments. Mobile values: Bloom 0.25, Vignette 0.35, Smoothness 0.4, Contrast 10, Saturation 10. Add Global Volume to every scene. Do not use HDR on mobile if frame rate drops. Maham maintains the mobile post-processing settings.
### Lightmap Baking - Manual
Static objects: Contribute GI checked, Static ticked. Lights: Mode = Baked. Window, Rendering, Lighting, Generate Lighting. In 6.6, use Unity Compute Light Baker in Project Settings, Graphics, or Progressive baker. Pick one baker, do not mix mid project. Bake time 1 to 5 minutes. Do not close Unity. Owner Level 1 final bake: Hadia. Owner Level 2 bake: Maham.
### Pink Materials
Select material, Shader, Universal Render Pipeline/Lit.

## Build Configuration - Manual Plus AI Draft Notes
File, Build Profiles, add scenes in exact order:
Index 0 MainMenu, 1 Main, 2 GameOver, 3 MissionComplete, 4 Level2.
Do NOT add PauseMenu, WorldTest, PlayerTest, AITest.
Check before every APK: Platform Android, Texture Compression ASTC, Scripting Backend IL2CPP, ARM64, Min API 26, Target API Automatic, Orientation Landscape Left, Active Input Handling Both.
Maham owns APK v1, APK v2, Build Profiles, signing and build notes. Hadia verifies scene order and mobile flow before the final build. Both install the same final APK on their own physical Android phone and record their results.

## Script Specifications and Integration Reference
These specifications are a reference for existing scripts and follow-up fixes. Preserve the shared interfaces, cache references outside Update, and validate Inspector wiring and UnityEvents in Play Mode. Hadia owns release fixes for World, UI, and Player. Maham owns AI.
### World and UI Scripts
GameManager.cs: Assets/Scripts/World/GameManager.cs. Singleton, DontDestroyOnLoad, isGamePaused, isMissionOver. Methods: OnPlayerCaught, OnMissionComplete, LoadMainMenu, LoadLevel, RestartCurrentLevel, PauseGame, ResumeGame, LoadGameOver private.
MobileInput.cs: Assets/Scripts/World/MobileInput.cs. Static, Horizontal, Vertical, CrouchHeld, InteractPressed, UseTouch, ResetFrame.
UIManager.cs: Assets/Scripts/UI/UIManager.cs. Canvas version, UpdateDetectionBar width, UpdateObjectiveText, ShowMissionComplete, ShowMissionFailed.
MainMenuController.cs: StartGame Load Main, QuitGame Application.Quit.
GameOverController.cs: RestartGame Load Main, GoToMenu Load MainMenu.
MissionCompleteController.cs: NextLevel Load Level2, Replay Load Main, GoToMenu Load MainMenu.
PauseMenuController.cs: Resume Unload PauseMenu plus Time.timeScale 1f, QuitToMenu Unload plus Time.timeScale 1f plus Load MainMenu.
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

### Phase 4, Museum Polish and Android Playability

Use Unity `6000.6.2f1`. Pull `main` and run `git lfs pull` before opening the project. Start a baseline run from `Assets/Scenes/MainMenu.unity`. Use `Main.unity` for Level 1 and `Level2.unity` for Level 2. Test existing behavior before editing so you can isolate regressions.

Start with APK v1 and a baseline playtest. Fix gameplay blockers and polish the rooms, then check lighting, navigation, and performance. Finish with APK v2 and final device tests. Coordinate edits to both gameplay scenes and commit the room changes with their materials, prefabs, `.meta` files, and updated bake assets.

#### Hadia — Reception, Gallery, and Museum Artwork

1. **Plan the room pass.** Search the Hierarchy for `Reception Furnishings`, `Security Desk`, `Gallery Exhibits and Archive`, and `Gallery Cover`. In Reception, add a visitor directory, exhibit notices, and wall trim around the existing desk. Keep Eve’s spawn cover and both approaches to Security. In Gallery, place framed paintings and plaques near the existing stone and metal exhibits. Use different featured works on Level 2’s `East Exhibit Divider` and `West Exhibit Divider`. Keep the archive desk, the documents pickup, and at least one covered approach readable in play.
2. **Make a reusable painting prefab.** Import an original or licensed image as a Default texture with sRGB enabled and mipmaps on. Start with a 512- or 1024-pixel maximum size and inspect it from Eve’s camera on a phone. Create a quad with the image’s aspect ratio, assign a URP material with the artwork in its Base Map, and build the frame from thin cubes or a lightweight mesh. Remove colliders from the decorative quad and trim. Make a prefab under `Assets/Prefabs/Museum`, place it slightly in front of the wall to avoid flicker, and make material variants for additional paintings. Add a short TextMeshPro plaque where the player can approach it safely. Record the artwork title, creator, item URL, and license. The Met’s Open Access pages mark eligible images with an OA icon. [The Met Open Access](https://www.metmuseum.org/hubs/open-access)
3. **Paint the walls and tile the floors.** Create room-specific materials in `Assets/Materials` using `Universal Render Pipeline/Lit`. Put the tile image with visible grout in Base Map, set its texture Wrap Mode to Repeat, and adjust Tiling until the tile scale looks consistent from the camera. If the texture set includes a normal map, import it as Normal Map and start with a subtle strength. Assign the finish to `Floor_Entry` or `Floor_Main` through the renderer or ProBuilder material assignment. Use a matte material for the walls and add simple baseboards where they do not intrude into doorways. Check both levels for texture seams, flicker, and low-contrast door prompts. [Unity URP material reference](https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader)
4. **Place furniture and lighting.** Reuse current display stands and crates first. Add simple BoxColliders to solid plinths and large display cases. Match the layer of an existing cover prop so guard sight and the camera can respect it. Use baked accent lighting to highlight exhibits and route signs, and keep the palette dark enough to feel like a closed museum. Check visibility from Eve’s camera while standing and crouching.

#### Hadia — Touch Controls, HUD, Camera, and Scene Flow

1. **Work in the Canvas already in the game.** In both scenes inspect `HUD_Canvas` → `HUD Safe Area`, `Mobile Joystick Zone`, `Mobile Camera Drag Zone`, and `Mobile Actions`. Use the existing `CanvasSafeArea`, `MobileControls`, and `MobileLookZone` components. Adjust anchors and button sizes within the safe area while keeping the joystick zone on the left and clear space for orbit on the right. Check for oversized raycast areas that intercept taps, especially around the action buttons. Put any first-run control hint near the existing objective message and leave the center of the screen clear.
2. **Test multitouch and interruptions on APK v1.** Walk with one thumb while orbiting with the other. Use Crouch, Interact, and Throw while walking. Release each finger outside its original zone and test that movement and camera input clear. Open Pause while moving, resume, then background and return. If input sticks, trace pointer ownership in `MobileControls.cs` and `MobileLookZone.cs` and reset their active pointers and `MobileInput` state on focus loss as well as scene changes. Verify each button’s existing Inspector binding after edits. Touch is gated by `Application.isMobilePlatform`, so keyboard and mouse Play Mode checks cover layout and gameplay while a real phone covers the touch path.
3. **Check chase and obstacle traversal.** Attempt the full release route without Shift or Space. Prefer reachable cover and clear bypasses where those solve a blocker. If touch needs sprint, feed a held button into the existing `MobileInput` and `PlayerController` sprint path so it uses the same run animation and noise behavior. Release it on pointer-up, pause, focus loss, and scene changes. Keep crouch, sprint, and stationary hearing behavior consistent.
4. **Check the guide and camera after moving scenery.** In `Objective Guide` verify the camera reference, the ordered pickups (keycard, documents, artifact), the `Extraction Zone`, and `Objective Route Doorways` in Reception-to-Vault order. Update the marker positions if the doorway route moves. Walk the return route and verify the arrow follows the next doorway back toward Reception. In `Cinemachine Gameplay` keep `UprightGameplayCamera`. Check spawn, tight cover, doorway crossing, and camera recovery near newly placed cases.
5. **Verify the screens from Main Menu.** Pick up the keycard in Security, documents in Gallery, and artifact in the Vault. Confirm the Vault unlocks on keycard pickup and the exit unlocks only after all three items are collected. Test both `PauseMenu_Canvas` overlays and their Resume, Restart, Quit to Menu, and Mute buttons. Get caught on Level 2 and check Retry stays on Level 2. Complete both levels to verify the Timeline and result buttons. Next Level should appear after Level 1 only.

#### Maham — Security, Vault, and Stealth Tuning

1. **Dress the secure rooms.** Under `Security Control Room`, group equipment racks, screens, and warning labels around the existing `Security Console`. Give `Floor_Corridor` a separate utility tile material. Keep the keycard and the front approach to the console reachable. On Level 2, preserve the mirrored route and the checkpoint camera. Under `Vault Collections`, add metal finish panels, anti-slip floor tiles on `Floor_Vault`, and visual markings around `Vault Floor Sensor`. Keep markings aligned to the trigger and light the `Vault Artifact Display`. Keep both side aisles clear of the sensor. Use thin visual geometry around `Door_Vault` and preserve the hinge, moving door collider, and open swing.
2. **Verify room interactions.** Check that the `Security Console` is on the existing interaction layer, and check `SecurityOverride` in the Inspector. Its Linked Cameras list should contain the intended room cameras and its Indicator and Offline Material should reflect the offline state. Enter the cameras’ sight, activate the console, then verify those cameras stop adding suspicion and unrelated cameras stay active. At the Vault, compare standing on the sensor, leaving it, and walking each side aisle. Verify the HUD shows the right detection cue and suspicion decays after leaving danger.
3. **Tune per room before changing the shared guard prefab.** Start in `AITest.unity`, then check the actual instances and checkpoint groups in `Main.unity` and `Level2.unity`. In `GuardVision` adjust one of View Radius, View Angle, or Suspicion Per Second at a time. In `GuardFSM` compare suspicion and chase thresholds and search duration. In `SecurityCamera` check sweep and view angles, rotation speed, and detection rate. Use the selected object’s gizmos to compare the cone against the room. Measure how long a moving player has to react on the same route before and after edits. Verify full-height walls block sight, crouched Eve is protected by intended cover, a coin draws the guard away briefly, and each patrol returns to its route.
4. **Check capture and audio.** Run past a chasing guard, then repeat with camera or sensor suspicion at its maximum. Eve should stop and surrender, nearby guards should stop, and Game Over should follow. Start the audio pass with `Assets/Audio/Phase` and the scene’s `Museum Room Tone`. Use the existing footstep, alarm, and coin cues. Balance ambience beneath the feedback and check the result on a phone speaker with Mute, Pause, and Retry.

#### Shared — Art Integration and Baking

1. **Integrate one room at a time.** Compare before and after in Game view. Walk every doorway and intended bypass before and after adding solid props. Hadia coordinates shared scene saves. Maham takes an agreed editing window or supplies reusable prefabs and materials for placement. Record new asset sources together with their license and attribution.
2. **Bake after static layout changes.** Keep the existing lighting settings asset for each scene. Hadia bakes Level 1 lighting and Maham bakes Level 2. In the Lighting window, generate lighting again after changing static meshes or baked lights. Use `Museum Light Probes` to check that Eve and guards stay readable near the new exhibits. If large occluding geometry changes, rebake each affected scene through the Occlusion Culling window and test the gameplay camera through doorways. [Unity Occlusion Culling window](https://docs.unity.com/en-us/engine/6000.6/manual/cameras/occlusion-culling/window)
3. **Refresh guard paths where colliders move.** Maham opens each affected level, selects `Guard Navigation`, and clicks Bake on the existing NavMesh Surface. The surface uses Physics Colliders, so confirm solid cover is on an included layer and decoration has no accidental collider. Check that the baked path reaches each checkpoint, that guards avoid door collision when a door is closed, and that they can take the intended route when it opens. Save the scene and its updated `GuardNavigation.asset`. [Unity NavMesh Surface reference](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshSurface.html)

#### Maham — Android APK and Performance

1. **Set up the editor.** In Unity Hub add Android Build Support, Android SDK & NDK Tools, and OpenJDK for `6000.6.2f1`. In Unity open File → Build Profiles, add or select the Android profile, and switch to it. Set Export Project and Build App Bundle to Off for a standalone APK. Confirm IL2CPP, ARM64, minimum API 26, Landscape Left, and Active Input Handling Both. Use the scene order in Build Configuration. [Unity Android setup](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/sdksetup/install-dependencies) · [Unity Android build steps](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/building-and-delivering/build-process)
2. **Build and install APK v1.** Enable USB debugging on your test phone, connect it, accept the debugging prompt, and select it as Run Device. Build and Run, saving the APK under `Builds/Android`. Record the commit, editor version, Android settings, APK filename, and device model. Give Hadia that same APK for baseline tests. If needed, install from the Android SDK with `adb install -r <path-to-apk>`.
3. **Profile the same route before and after changes.** For a profiling build, use Development Build and Autoconnect Profiler, then Build and Run. In the Unity Profiler compare frame time and memory on the same phone while crossing Reception, panning across the Gallery, approaching the Vault, and retrying. Record spikes and the main contributor. If textures dominate, reduce import sizes or reuse materials. If rendering dominates, start with shadow distance, realtime light count, and expensive effects on the mobile URP settings. Retest the same route after each change. [Unity device profiling](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/profiler/profiling-applications)
4. **Build the final APK from the agreed commit.** Disable Development Build and Autoconnect Profiler. Keep the application ID and use the same signing key for APK updates. Increment Bundle Version Code and record the version and commit. Keep keys and passwords outside the repository. Share the exact same APK with both testers and record the filename and SHA-256 (PowerShell `Get-FileHash -Algorithm SHA256`) in the build notes.

#### Shared — Final Check on Two Physical Phones

| Check | How to pass |
| :--- | :--- |
| Boot and touch | Install the same APK on both phones. Start from Main Menu in landscape. Verify safe areas, two-thumb movement and camera, crouch, interact, throw, and pause. |
| Both missions | Finish both levels by touch. Verify all three pickups, Vault unlock, objective direction, extraction, the results Timeline, and the Level 1 Next Level button. |
| Capture and recovery | Deliberately trigger capture. Watch Eve surrender, confirm Game Over, and retry the same level. Try Pause, Resume, Restart, Mute, Quit to Menu, and returning from the Android home screen. |
| Room and performance | Walk every room, door, and bypass. Check legible signs, tile and wall materials, cover, patrol navigation, camera clearance, audio, and sustained play without blocking stutter. |
| Evidence | Each tester records phone model, Android version, build commit, pass or fail, and repro steps for any issue. Fix and retest crashes, softlocks, and touch blockers before sign-off. |

### Phase 5, Viva and Release

- **Hadia** draws the scene-flow diagram from Main Menu, through the results and Next Level after Level 1, to the final results after Level 2. Include the in-level pause overlay and the same-level Retry branch. Merge the game overview, artwork credits, player controls, camera, and Timeline explanation into `VIVA.md`. For the live demo, start from Main Menu, show a pickup and its HUD update, then demonstrate Pause and one Cinemachine or player setting.
- **Maham** adds a diagram for Patrol, Suspicious, Chase, Search, and Return, using the transitions in `GuardFSM.cs`. Include the Android install steps, build settings, APK checksum, and device performance results. In the live demo show line of sight blocked by cover, a coin investigation, the Security Console, and the Level 2 route. Change one Inspector value and explain its effect.
- **Both** review `VIVA.md` against the final build, confirm the asset credits, and run the live demo from the same release commit.

## Course Coverage - Manual Systems Plus AI Code
This section credits contributions across the project. Current release ownership is in Phases 4–5.

| Unit | Topic | Covered By Manual Plus AI | Contributor |
| :--- | :--- | :--- | :--- |
| 1 | Game overview, HUD, difficulty | UI Toolkit, suspicion thresholds, HUD wiring | Ghusharib |
| 2 | Scenes, GameObjects, Prefabs, ProBuilder, Importing | Level design, prefab placement | All |
| 3 | URP, Shader Graph, Particles, Lighting, Post-Processing, Sound, UI Toolkit, Animator, Cinemachine, Timeline | All polish systems, manual setup, AI code | All, each owns 1 polish piece |
| 4 | C# scripting, Physics, Health, Win/Lose | Gameplay placement, wiring, and testing | All |
| 5 | FSM AI, Sensors, Performance | GuardFSM placement, GuardVision placement, SecurityCamera placement, SoundAlert test | Maham |
| 6 | Building the Project | APK v1 and v2, two physical Android phone checks, and build notes | Maham builds, Hadia and Maham test |
Shader Graph: Maham maintains the alarm glow and Hadia maintains the exit glow. Hadia maintains the HUD.
Timeline: Hadia MissionComplete cutscene with Cinemachine. Cinemachine mandatory.
Sensors: Maham security camera plus hearing.

## Release Quality Gates
Verify fixes in the relevant test scene and in the integrated levels. Confirm the Unity Console has no new errors, check the shared contracts, and review the corresponding release notes.

- Both levels can be completed by touch. All three pickups are required before extraction, and the Mission Complete Timeline plays on both levels.
- Pause, Resume, Quit to Menu, and capture → Game Over → same-level Retry work.
- Both gameplay scenes use the upright Cinemachine rig, updated bakes, and readable alarm and exit effects. Check UI sounds, footsteps, ambient sound, alarm, and particles during play.
- Review museum art and credits. New props preserve routes, collision, cover, and guard navigation.
- Maham documents both APKs. Hadia and Maham verify the final APK on two physical Android phones using the Phase 4 test matrix.
- Hadia merges the reviewed viva, diagrams, summaries, and release notes with Maham’s contributions.

### Cut List: Do Not Build
Save / checkpoint with PlayerPrefs, cut to Restart Level only.
Settings menu with volume slider, cut to master mute button only.
3 new rooms for Level 2, cut to Level 2 Lite.
Behavior trees, cut, FSM is course topic and viva strength.
Minimap, cut.
Multiple guard types, cut, 1 guard prefab with tuned stats for Level 2.
Custom Blender models, keep ProBuilder plus Mixamo plus POLYGON pack.
Multiplayer, cut.
Inventory UI, cut, objectives counted, not inventory grid.
Cutscene for every level, cut, one Timeline for MissionComplete only.
Demo video, cut. Viva uses live demo plus docs, no recorded video.
Not cut: Coding, diagrams, summaries, guides, build notes, bug fixes, VIVA merge. These are AI assisted but still to be done, not skipped.

### End Goal
Polished, mobile-ready 3D stealth game: Full multi-scene flow, dark museum with URP lighting, two Shader Graph emissive materials, post-processing, third-person sneaking player with Mixamo animations and footsteps audio, FSM guards with vision cones and chase, rotating security cameras, working doors, objectives, exit, mobile controls, detection meter, objective counter, pause menu, mission screens, Timeline cutscene with Cinemachine, ambient plus footsteps plus alarm plus UI audio, Android APK, viva ready with a live demo and reviewed documentation.

## Troubleshooting Reference - Manual Fixes Plus AI Suggestions
| Symptom | Cause | Fix In Unity |
| :--- | :--- | :--- |
| Push rejected | Local behind remote | git pull --rebase origin main then git push origin main |
| Upstream gone | Local main points to deleted branch | git branch --set-upstream-to=origin/main main |
| File too large | LFS missing | Check LFS tracking and coordinate with Hadia |
| Merge conflict in .unity | Scene edited by two owners | Stop and coordinate resolution with Hadia |
| Missing script reference | Script not pushed or not compiled | Check script pushed and compiled |
| NullReference on singleton | Instance null | Add null check, assign in Inspector |
| Scene not in Build Profiles | Scene not added | Maham checks Build Profiles and confirms scene order with Hadia |
| Pause does not open | Embedded pause overlay or button is unassigned | In the affected scene, check PauseButton calls PauseMenuController.Pause and the controller references PauseMenu_Canvas |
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
| Build fails on Android | Build list or backend wrong | Check Build Profiles 0 to 4, IL2CPP plus ARM64, Min API 26 |
| Frame rate low | Too many Realtime lights or Bloom high | Reduce Bloom to 0.25, Realtime lights 2 max, bake lights, turn off HDR, MSAA 2x |
| Player falls at doorway | Floor gap -20 to -40 | Check Floor_Corridor at (0, -0.1, -30), Scale (20, 0.2, 20), ProBuilder scales (1,1,1) |
| Player stays short after crouch | Crouch height not restored | Check PlayerController restores height to 1.8 on crouch release |

## Viva Reference - Live Demo Plus Docs, Both To Be Done
Hadia and Maham prepare the live demo and review the release documentation.
1. Show own system in Play, explain manual work: placing, wiring, tuning, plus AI code review.
2. Change one value in Inspector and explain result.
3. Present own 1-page summary, AI drafted, human reviewed.
4. Present the diagrams. Maham covers the guard FSM, and Hadia covers scene flow, Cinemachine, and Timeline.
5. Short answers to:
Why CharacterController instead of Rigidbody?
Why FSM instead of behavior trees?
Why UI Toolkit instead of Canvas in this project? Plus why HUD moved to Canvas in actual implementation?
Why URP instead of Built-in?
Why multi-scene instead of single scene?
How does the in-level pause overlay stop and restore input?
What does Shader Graph do in this project?
What does Timeline do in this project?
What is difference between GuardVision and SecurityCamera detection?
How does crouching affect detection?
Why Baked lights for mobile?
How does MobileInput bridge work?
Why Cinemachine instead of custom CameraFollow? Mandatory question.
Maham submits the guard, build, and phone-test notes to Hadia. Hadia reviews and merges both sections into VIVA.md.
Good answers:
CharacterController: No physics push, stable on slopes, easy crouch height, no tipping.
FSM: Five states make each guard’s behavior readable and easy to debug. The cameras report suspicion through the shared DetectionManager.
URP: Mobile friendly, Volume post-processing, Shader Graph, future proof, Built-in deprecated.
Multi-scene: Gameplay and results load as separate scenes. The in-level pause overlay retains the current level and objectives.
Baked lights: Static lights baked once, 2 Realtime max, mobile frame rate.
Cinemachine: Built-in damping, collision, Third Person Follow, Timeline integration, no custom camera bugs, industry standard. CameraFollow was Phase 1 temporary only.
