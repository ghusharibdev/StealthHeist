# Stealth Heist - TEAM_NOTES.md

## How To Use This File
This file is authoritative. Read it before opening 【entity-Unity¦canonical_name=Unity】. Work only in owned folders and owned test scene. Work only on current phase. Push same day, owned folders only.
Two types of work count, both must be done, none skipped:
1. Manual 【entity-Unity¦canonical_name=Unity】 work: building, placing, wiring, tuning, baking, testing on phone, building APK, live demo. This is heavy work.
2. AI assisted work: coding, MD files, diagrams, summaries, guides, build notes, bug fix drafts. AI drafts, human prompts, reviews, corrects, presents. This is light work but still to be done, not skipped.
No demo video. Viva is live demo in Unity plus docs below, no recorded video.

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
SceneManager, Single plus Additive.
Git plus 【entity-GitHub¦canonical_name=GitHub】 with LFS.
Input: Active Input Handling = Both. Legacy Input.GetAxis plus MobileInput bridge.

## Repo Layout
Assets/Scripts/World/ Ghusharib: GameManager, MobileInput
Assets/Scripts/UI/ Ghusharib: UIManager, menu controllers, HUD.uxml, styles.uss
Assets/Scripts/Player/ Hadia: player scripts, PlayerFootsteps, Pickup, full ObjectiveManager in Phase 2
Assets/Scripts/AI/ Maham: guard scripts, DoorController, DetectionManager, SecurityCamera
Assets/Prefabs/Player/ Hadia
Assets/Prefabs/Guards/ Maham
Assets/Animations/Player/ Hadia
Assets/Animations/Guards/ Maham
Assets/Scenes/ MainMenu, Main, GameOver, MissionComplete, Level2, PauseMenu, WorldTest, PlayerTest, AITest
Assets/Models/Museum/ aiprintgen Museum Gallery Interior FBX, Phase 3 Main Hall visuals only
Repository: https://github.com/ghusharibdev/StealthHeist
Local: C:\Users\Najam\Documents\Development\ 【entity-Unity¦canonical_name=Unity】 projects\StealthHeist

## Team Ownership
Ghusharib: Integrator. Only he edits Main. 【entity-unity¦canonical_name=Unity】 and menu scenes, except Level 2 Lite geometry in Phase 3. Owns World and UI folders, Scenes. Owns integration, Build Profiles, APK builds.
Hadia: Owns Player folder, Prefabs/Player, Animations/Player. Tests in PlayerTest only.
Maham: Owns AI folder, Prefabs/Guards, Animations/Guards. Tests in AITest only.
All work independently. Phase based, no day counting.

### Main Only Workflow
All work on main. No feature branches.
Pull before start, pull before push, push same day, owned folders only, never git add . blindly.
Morning: git checkout main, git pull --rebase origin main, git lfs pull, git status clean.
If push rejected: git pull --rebase origin main then git push origin main. Never git push --force.
If conflict in .cs: fix, add that file, git rebase --continue.
If conflict in . 【entity-unity¦canonical_name=Unity】: stop, git rebase --abort, notify Ghusharib. Only Ghusharib resolves scene conflicts.
If you see Main. 【entity-unity¦canonical_name=Unity】 changed and you are not Ghusharib, do not push it. Revert with git checkout -- Assets/Scenes/Main.【entity-unity¦canonical_name=Unity】.
Integration: Ghusharib drags and wires only. Hadia and Maham test in Main after integration and report in own area.

### Ground Rules
Do not edit original ProBuilder walls. Use filler cubes. ProBuilder Scale must stay (1,1,1).
Do not create DetectionManager or ObjectiveManager in World for others. File first in owner folder, GameObject second in Hierarchy.
Cinemachine mandatory. CameraFollow temporary only.
No new feature after Phase 3 gate. Phase 4 and Phase 5 are playtest, tune, fix, docs.

### AI Assisted Work - Still To Be Done, Not Skipped
AI does first draft for: coding, MD files, diagrams, summaries, guides, build notes, bug fix suggestions.
Human still must do: prompt, review, correct, test in Unity, present in viva.
AI assisted tasks are in Phase Plan below and in Viva. They are not skipped. They are light work compared to manual Unity work, but they must be delivered.
List of AI assisted to-be-done items, all required:
Coding for 21 scripts, AI drafts, human tests in Unity.
VIVA.md, AI drafts sections, human reviews, Ghusharib merges.
FSM diagram, AI drafts, Maham reviews and corrects.
Scene flow diagram, AI drafts, Ghusharib reviews and corrects.
1-page summary per person, AI drafts, each reviews own.
Build notes for APK v1 and v2, AI drafts, builder reviews.
Guide for ProBuilder, AI drafts steps, Ghusharib delivers 30 min guide to Maham, Maham builds Level 2.
Bug fix drafts, AI suggests, human tests fix in owned test scene.

## Qualitative Equality - Manual Plus AI Assisted, Both Counted
### Principle
Scripts are AI written. Script count alone does not prove equality.
Equality is measured by: manual Unity work (heavy) plus AI assisted work (light, prompt plus review plus present). Both must be done.
A manual task is real if you must do it in Unity Inspector, Hierarchy, Scene view, or on phone. An AI task is real if you must prompt, review, correct, and present it. Neither type is skipped.

### Ranking - Whole Game, Manual Plus AI
Rank 1: Ghusharib. Broadest plus continuous. Level 1 from scratch, full UI and flow, HUD, GameManager placement, integration at every gate, Build Profiles, APK builds. Touches every scene.
Rank 2: Hadia. Two heavy Unity systems: Cinemachine plus Timeline. Plus player feel tuning, exit glow, prop placement, cover validation, mobile joystick wiring, bake.
Rank 3: Maham in original plan. Hardest single system: FSM plus vision plus detection. But fewer polish pieces in original plan. No Cinemachine, no Timeline, Level 2 is reuse.
Hardest single system is Maham AI. Heaviest total is Ghusharib, because of breadth plus integration.

### Sunk Work - Counted
Ghusharib, sunk, highest:
Level 1 geometry: Entry, Corridor, Main Hall, Vault. Corridor gap fix with Floor_Corridor and Ceiling_Corridor. Vault doorway fix with Wall_Filler_Left and Wall_Filler_Right at Z -80, original walls untouched, 12 units to 4 units. GameManager placement in MainMenu only, duplicate in Main deleted. HUD Canvas placement plus UIManager wiring, detection bar width method. Build Profiles set: 0 MainMenu, 1 Main, 2 GameOver, 3 MissionComplete, 4 Level2. Level2 placeholder. Integration of Eve into Main. Commit 762e911, branch merged and deleted, upstream origin/main, status clean.
Hadia, sunk, medium, DONE:
Eve prefab placement. Mixamo import, Humanoid rig, Animator Idle, Walk, Sneak. PlayerController walk plus crouch placement and test. PlayerAnimation, PlayerInteraction, PlayerHealth placement. PlayerTest with dummy corridor and cube. CameraFollow placement, temporary.
Hadia Phase 1 is DONE, not IN PROGRESS.
Hadia remaining fix, manual test in PlayerTest only: Space = Jump, Shift = Sprint, C or Ctrl = Crouch, restore CharacterController height to 1.8 on uncrouch. Crouch currently stuck.
Maham, sunk, lowest:
Nothing pushed yet. DetectionManager, GuardFSM, GuardVision, GuardPatrol, guard prefab, AITest still pending. AITest GlobalVolume missing.
Museum asset, pending Phase 3: Assets/Models/Museum/aiprintgen_Museum Gallery Interior FBX, higher resolution, not yet in Main. Phase 3 Main Hall visuals only, keep old ProBuilder colliders with Mesh Renderer off.

### Fix - Remaining Must Be Unequal To Make Total Equal
Because Ghusharib sunk is highest, his remaining manual must be smallest. Maham sunk is lowest, her remaining manual must be largest. AI assisted docs are distributed equally: each has 1 summary, 1 diagram or build notes set, 7 bugs to fix with AI help.
Each person ends with 1 of each manual bucket plus 1 of each AI bucket: 1 level piece, 1 prefab plus wiring piece, 1 camera or visual system, 1 lighting or baking piece, 1 particle or audio placement piece, 1 UI or mobile piece, 1 build plus phone test piece, plus 1 summary, 1 diagram or notes set, 7 bugs fixed with AI help.

Transfers off Ghusharib, manual:
Mobile joystick wiring: Hadia. Ghusharib keeps only Pause button wiring.
Post-processing tuning plus occlusion: Maham.
Level 1 final bake: Hadia.
Alarm glow Shader Graph: Maham, not Ghusharib. Ghusharib keeps HUD only.
Ambient audio placement: Maham. Hadia keeps footsteps only.
APK v1 build plus phone test: Maham. Ghusharib builds only APK v2.
Level 2 props integration: Hadia. Level 2 guards integration: Maham. Ghusharib integrates Main only.

AI assisted transfers, to keep AI work equal:
Guide: Ghusharib delivers 30 min ProBuilder guide to Maham, AI drafts steps, Ghusharib reviews. This is counted, not filler, and is Ghusharib AI assisted task.
Build notes: Maham writes APK v1 notes, Ghusharib writes APK v2 notes, AI drafts, each reviews own. Equal.
Diagrams: Maham FSM diagram, Ghusharib scene flow diagram, AI drafts, each reviews own. Hadia has Timeline plus Cinemachine diagrams as part of Timeline work, equal.
Summaries: Each writes 1-page summary, AI drafts, each reviews own. Equal.
Bugs: Each fixes 7 bugs in own area with AI help, human tests fix in Unity. Equal count, type differs, balanced by other transfers.

Final totals:
Ghusharib: Sunk High, Remaining Manual Low, AI docs: guide plus VIVA merge plus scene flow diagram plus APK v2 notes plus 7 bugs, Total Equal.
Hadia: Sunk Medium, Remaining Manual High, AI docs: 1-page summary plus Timeline notes plus 7 bugs, Total Equal.
Maham: Sunk Low, Remaining Manual Highest, AI docs: 1-page summary plus FSM diagram plus APK v1 notes plus 7 bugs, Total Equal.

### Buckets Table - Total, Manual Plus AI
| Bucket | Ghusharib | Hadia | Maham |
| :--- | :--- | :--- | :--- |
| Level piece, manual | Level 1 geometry, sunk | Prop placement plus cover validation | Level 2 Lite geometry |
| Prefab plus wiring, manual | HUD plus Pause plus integration | Pickup plus ObjectiveManager plus joystick | Guard plus waypoints plus doors plus cameras plus detection |
| Camera or visual, manual | HUD Canvas plus detection bar visual | Cinemachine plus Timeline plus exit glow | SecurityCamera placement plus alarm glow |
| Lighting or baking, manual | Test bake, sunk | Level 1 final bake | Level 2 bake plus post-processing plus occlusion |
| Particle or audio, manual | UI clicks placement | DustMotes plus FootstepFX plus footsteps audio | Alarm sparks plus alarm plus ambient audio |
| UI or mobile, manual | HUD plus Pause plus GameOver plus MissionComplete wiring | Mobile joystick wiring | Detection to HUD wiring |
| Build plus phone test, manual | APK v2 plus phone test | Phone test | APK v1 plus phone test |
| Summary, AI assisted | 1-page summary, AI drafts, Ghusharib reviews | 1-page summary, AI drafts, Hadia reviews | 1-page summary, AI drafts, Maham reviews |
| Diagram or notes, AI assisted | Scene flow diagram plus APK v2 notes plus VIVA merge | Timeline notes plus build notes for Timeline | FSM diagram plus APK v1 notes |
| Bugs, AI assisted | 7 bugs in World/UI, AI suggests, Ghusharib tests | 7 bugs in Player, AI suggests, Hadia tests | 7 bugs in AI, AI suggests, Maham tests |
| Guide, AI assisted | Delivers 30 min ProBuilder guide to Maham, AI drafts steps | Receives guide, builds props | Receives guide, builds Level 2 |

## Architecture - Scenes, Flow, Persistence
### Scene List
| Scene | Purpose | Build Index |
| :--- | :--- | :--- |
| MainMenu. unity | Start Game, Quit | 0 |
| Main. unity | Level 1 | 1 |
| GameOver. unity | Mission Failed, Restart, Menu | 2 |
| MissionComplete.unity | Mission Complete, Next Level, Replay, Menu | 3 |
| Level2.unity | Level 2 Lite | 4 |
| PauseMenu.unity | Overlay, not in build list | Not in build list |
Test scenes WorldTest, PlayerTest, AITest are dev only, never in Build Profiles.
Level 2 grew from the Phase 1 placeholder into a playable level with its own layout and patrol difficulty.
Pause is an overlay in Main and Level 2, with Resume, Restart, Quit to Menu, and Mute.

### Scene Flow
MainMenu to Start to Main. Main to Pause to PauseMenu overlay. Pause to Resume to Main. Pause to Quit to MainMenu. Main to Caught to GameOver. GameOver to Restart to Main. GameOver to Menu to MainMenu. Main to All objectives plus exit to MissionComplete. MissionComplete to Next to Level2. MissionComplete to Replay to Main. MissionComplete to Menu to MainMenu. Level2 to Caught to GameOver. Level2 to All objectives plus exit to MissionComplete.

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
WorldTest: Ghusharib only. Level shell plus UIManager.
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
Camera: MANDATORY Cinemachine. Phase 1 temporary CameraFollow Offset (0, 3.5, 6), Height 3.5, Distance 6, Smooth 5. Final: CinemachineCamera, Third Person Follow, Distance 4.5, Vertical Arm 2.5, Shoulder Offset (0.5, 0.2, 0). Hadia owns setup, Ghusharib deletes CameraFollow in same integration commit.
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
Suspicion 0 to 49: Patrol, bar green to yellow. 50 to 99: Suspicious, bar orange, alarm light glows. 100: OnPlayerCaught, GameOver after 1.5 sec.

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
Pause: Tap button, calls GameManager.PauseGame.

### Audio Specification - Placement Only, AI Suggests Clips, Human Places
UI clicks: Ghusharib, 0.2 sec, volume 0.8, place AudioSource, test click.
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
6. Open owned test scene: Hadia PlayerTest, Maham AITest, Ghusharib WorldTest plus menu scenes.
Troubleshooting: Repo not found = invite not accepted. git-lfs not found = install Git LFS. Pink materials = wait compile, else change shader to URP/Lit. TMP missing = Window, TextMeshPro, Import TMP Essential Resources.

## URP, Lighting And Post Processing - Manual Only
### Creating Materials - Manual
Right-click Project, Create, Material. Shader, Universal Render Pipeline/Lit. Adjust Base Map, Smoothness, Metallic. Save into Assets/Materials.
### Adding Lights - Manual
Right-click Hierarchy, Light, Spot Light. Mode: Baked for static, Realtime for moving only. Limit: Max 2 Realtime lights per scene in Main and Level2. All other lights Baked. Dark museum: Lighting, Environment, Source = Color, pick dark grey.
### Post Processing - Manual
Right-click Hierarchy, Volume, Global Volume. Profile, New, save into Assets/Settings. Add Override, Bloom, Vignette, Color Adjustments. Mobile values: Bloom 0.25, Vignette 0.35, Smoothness 0.4, Contrast 10, Saturation 10. Add Global Volume to every scene. Do not use HDR on mobile if frame rate drops. Owner after transfer: Maham.
### Lightmap Baking - Manual
Static objects: Contribute GI checked, Static ticked. Lights: Mode = Baked. Window, Rendering, Lighting, Generate Lighting. In 6.6, use Unity Compute Light Baker in Project Settings, Graphics, or Progressive baker. Pick one baker, do not mix mid project. Bake time 1 to 5 minutes. Do not close Unity. Owner Level 1 final bake: Hadia. Owner Level 2 bake: Maham.
### Pink Materials
Select material, Shader, Universal Render Pipeline/Lit.

## Build Configuration - Manual Plus AI Draft Notes
File, Build Profiles, add scenes in exact order:
Index 0 MainMenu, 1 Main, 2 GameOver, 3 MissionComplete, 4 Level2.
Do NOT add PauseMenu, WorldTest, PlayerTest, AITest.
Check before every APK: Platform Android, Texture Compression ASTC, Scripting Backend IL2CPP, ARM64, Min API 26, Target API Automatic, Orientation Landscape Left, Active Input Handling Both.
Build equality: Maham builds APK v1 and tests on phone, writes APK v1 build notes with AI draft, reviews own. Ghusharib builds APK v2 and tests on phone, writes APK v2 build notes with AI draft, reviews own. Hadia tests APK on own phone. Building is manual work, testing on phone is manual work. Build notes are AI assisted, still to be done, not skipped.

## Script Specifications - Code Is AI, Placement And Testing Is Manual, Still To Be Done
All scripts use exact method names below. Null-check every singleton. Cache references in Awake or Start. No Find or GetComponent in Update. Manual work is: drag script onto GameObject, assign serialized fields in Inspector, wire UnityEvents, test in Play, tune values in Inspector. AI drafts code, human tests it. Coding is still a to-be-done item, AI assisted, not skipped.
### Ghusharib - 7 Scripts, AI Drafted, Human Tests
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
Cinemachine Setup, MANDATORY: Hadia owns. Main Camera with CinemachineBrain, GameObject with CinemachineCamera, Follow Player, LookAt Player head, Third Person Follow, Shoulder Offset (0.5, 0.2, 0), Distance 4.5, Vertical Arm 2.5. Test: follows behind, does not clip walls. Ghusharib deletes CameraFollow in same integration commit.
### Maham - 7 Scripts, AI Drafted, Human Tests
GuardFSM.cs: Patrol, Suspicious, Chase, Search, Return, canSeePlayer, OnPlayerSpotted, read DetectionManager suspicion, no own float.
GuardVision.cs: viewRadius 15, viewAngle 60, obstacleMask, canSeePlayer, OnPlayerDetected, OverlapSphere, Angle, raycast, crouch multipliers 0.6 and 0.8.
GuardPatrol.cs: waypoints, patrolSpeed 2, waitTime 2, MoveTowards, Slerp, loop.
GuardAnimation.cs: Speed float, IsAlert bool.
DoorController.cs: isLocked true, doorPivot, openAngle 90, Interact, Unlock, implements IInteractable.
DetectionManager.cs: Singleton, suspicion 0 to 100, OnSuspicionChanged, AddSuspicion, ReduceSuspicion, decay 5 per sec, 100 calls OnPlayerCaught.
SecurityCamera.cs: rotationAngle 60, rotationSpeed 30, viewDistance 12, obstacleMask, detectionRate 8, OnPlayerDetected, rotate Y, raycast.

## Asset Sources - Manual Import And Place, AI Suggests, Human Places
### Ghusharib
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
Path: Assets/Models/Museum/aiprintgen_Museum Gallery Interior 【entity-Unity¦canonical_name=Unity】 3D Asset for Game Levels.fbx. Higher resolution, not yet in Main. Phase 3 Main Hall visuals only, keep old ProBuilder colliders with Mesh Renderer off.

## Phase Plan - Manual Plus AI Assisted, Both To Be Done, None Skipped
Remaining task counts are intentionally unequal for manual work, to make total equal after sunk work. AI assisted docs are equal: each has 1 summary, 1 diagram or notes set, 7 bugs.

### Phase 1, Core, Gate 1 - Manual Plus AI Coding
| Owner | Manual Plus AI Tasks | Status |
| :--- | :--- | :--- |
| Ghusharib | Build Profiles setup, Level 1 geometry, corridor fix, GameManager placement plus AI code test, HUD Canvas placement plus AI code test, Level2 placeholder, integration of Eve | DONE, commit 762e911 |
| Hadia | Player prefab placement, Mixamo import plus rig, Animator setup Idle Walk Sneak, PlayerTest setup, AI code test | DONE |
| Maham | Guard prefab placement, Mixamo import plus rig, Animator setup Idle Walk Run, AITest setup with waypoints plus dummy capsule plus camera, AI code test | PENDING |
Gate 1 for Ghusharib PASSED: Main walkable, managers attached, Build Profiles set. Gate 1 for full team PENDING: Player moves, guard patrols, suspicion rises, HUD updates in Main. That will be Gate 2.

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
Gate 3 test: Game playable on Android phone, Level 2 loads and completes. Each tests on own phone. No video.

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

**Android status** — Touch controls are implemented. An APK and physical-phone results are still pending. The current integration machine has no Unity 6000.6.2f1 Android Build Support module installed and no phone connected through ADB. Maham can make APK v1 on a machine with that editor, Android Build Support, SDK, NDK, and OpenJDK. Switch the build target to Android, retain the five enabled scenes, and verify IL2CPP, ARM64, minimum API 26, Landscape Left, and Active Input Handling set to Both. [Unity Android setup](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/getting-started/sdksetup)

#### ProBuilder walkthrough for Maham

1. **Minutes 0–5.** Open Level 2 and identify the reused gallery shell, the entry and vault openings, and the two new divider meshes. Keep ProBuilder object scale at (1, 1, 1).
2. **Minutes 5–15.** Move a divider in a scratch copy of the scene. Use face or edge editing to resize it. In top view, check the patrol paths and verify that Eve can pass on both sides.
3. **Minutes 15–23.** Check collider coverage and playtest sight lines. Crouch behind a crate, then step into a clear lane. Watch the suspicion bar and confirm a guard can patrol without stopping against cover.
4. **Minutes 23–30.** Review which objects contribute to baked lighting and occlusion. Run the bake after static geometry changes. Play from Main Menu and verify pickups, Vault, Exit, and the Next Level transition before handing back changes.

### Phase 4, Android Playtest and Release Readiness

Ghusharib’s core game and scene integration are complete for the PC milestone. The remaining work starts with APK v1 and focuses on phone testing and fixes. The Phase 5 viva work below still applies.

| Owner | Next work | Done when |
| :--- | :--- | :--- |
| Maham | Build and install APK v1. Record its commit, phone model, OS, and build settings. Use both levels to tune the five patrols, camera sweeps, detection, door navigation, and capture. Record sustained frame rate and problem rooms, especially the Gallery and Vault. Profile AI, lighting, or effects if there are slowdowns. Fix and retest AI issues. | APK v1 boots on a real phone and both levels feel fair with touch controls. Guards respect cover and doors, the capture sequence ends in Game Over, and performance findings are recorded. |
| Hadia | Use APK v1 to complete both levels entirely by touch. Check simultaneous joystick movement and camera orbit, crouch, interact, and coin throw. Check the objective arrow, pickups, camera clearance, and surrender animation on a smaller or notched screen. Check that controls recover after pause and after switching away from the game. Sprint and jump are keyboard-only today. Verify that the touch route remains playable in chases and at every obstacle, and fix any input or camera blockers. | Both levels and retries work with touch alone, buttons are reachable, movement does not stick, and the camera and animations stay readable on the test phone. |
| Ghusharib | Integrate the verified fixes and review the HUD safe area, Pause, Game Over, restart, and level transitions on-device. Build APK v2 from the agreed commit after v1 blockers are resolved. Retest and record the final build and results. | The final APK installs and completes the release checklist on both test phones. |

Keep the existing Phase 4 bug-fix records for each owner.

**Android release check** — Install the same final APK on two physical Android phones. On each, play Main Menu → Level 1 → Level 2 → Mission Complete using touch. Also let a guard catch Eve, confirm hands-up → Game Over → Retry, and verify Pause → Resume and Quit to Menu. Record phone model, OS, build commit, results, and performance issues. Sign off when there are no crashes, softlocks, or touch blockers.

### Phase 5, Viva Plus Ship - Manual Plus AI Docs, Still To Be Done
| Owner | Manual Plus AI Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Final APK v2 build plus phone test if not done, Live demo in Unity: show Pause plus flow, 1-page summary, AI drafts, Ghusharib reviews, Scene flow diagram, AI drafts, Ghusharib reviews and corrects, Merge VIVA.md, AI helps merge, Ghusharib reviews and merges | Ready to demo live, docs done, merge done |
| Hadia | Live demo in Unity: show player plus Cinemachine plus Timeline, change walk speed, crouch speed, Cinemachine distance in Inspector and explain, 1-page summary, AI drafts, Hadia reviews | Ready to demo live, docs done |
| Maham | Live demo in Unity: show guard plus vision plus Level 2, change vision radius 15 to 20 in Inspector and explain, 1-page summary, AI drafts, Maham reviews, FSM diagram, AI drafts, Maham reviews and corrects | Ready to demo live, docs done |
Gate 5 test: Dry run viva, each changes one value in Inspector and explains result, plus docs reviewed. No video. Docs are AI assisted but still to be done, not skipped.

## Course Coverage - Manual Systems Plus AI Code
| Unit | Topic | Covered By Manual Plus AI | Owner |
| :--- | :--- | :--- | :--- |
| 1 | Game overview, HUD, difficulty | UI Toolkit, suspicion thresholds, HUD wiring | Ghusharib |
| 2 | Scenes, GameObjects, Prefabs, ProBuilder, Importing | Level design, prefab placement | All |
| 3 | URP, Shader Graph, Particles, Lighting, Post-Processing, Sound, UI Toolkit, Animator, Cinemachine, Timeline | All polish systems, manual setup, AI code | All, each owns 1 polish piece |
| 4 | C# scripting, Physics, Health, Win/Lose | Gameplay placement plus wiring plus testing, code is AI, still to be done | All |
| 5 | FSM AI, Sensors, Performance | GuardFSM placement, GuardVision placement, SecurityCamera placement, SoundAlert test | Maham |
| 6 | Building the Project | Final APK build plus phone test plus build notes, AI drafts notes | Ghusharib builds v2, Maham builds v1, all test |
Shader Graph: Maham alarm glow, Hadia exit glow, 1 each. Ghusharib HUD only.
Timeline: Hadia MissionComplete cutscene with Cinemachine. Cinemachine mandatory.
Sensors: Maham security camera plus hearing.

## Quality Gates - Playable Plus Docs, Both To Be Done
A task is done only when: It works in owned test scene in Play. It is pushed with Phase commit. It is integrated in Main and works there. No red errors. It matches Shared Contracts names. Owner did own manual work plus AI review. AI docs for that task are reviewed and pushed.
Final checklist, Phase 5, all tested by playing plus docs reviewed:
MainMenu to Main to Pause to Resume to GameOver to MainMenu to MissionComplete to Level2, all work
Collect 3, unlock exit, escape, win
Suspicion 100, caught, GameOver
Mobile joystick, crouch, interact, pause work on real phone
Lights baked, Bloom 0.25, 2 Realtime max
Audio: UI, footsteps, ambient, alarm, each placed and tuned by owner
Particles: dust, footsteps, alarm sparks, each placed by owner
Shader Graph: alarm glow, exit glow, 1 each
Timeline: MissionComplete cutscene plays with Cinemachine
Cinemachine camera in Main and Level2, no CameraFollow left
APK installs and runs on Android, v1 by Maham, v2 by Ghusharib, build notes done for both
VIVA.md merged, FSM diagram done, Scene flow diagram done, 1-page summaries done, all AI assisted and human reviewed
Playtest on phone done by each, bugs fixed with AI help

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
Polished, mobile-ready 3D stealth game: Full multi-scene flow, dark museum with URP lighting, two Shader Graph emissive materials, post-processing, third-person sneaking player with Mixamo animations and footsteps audio, FSM guards with vision cones and chase, rotating security cameras, working doors, objectives, exit, mobile controls, detection meter, objective counter, pause menu, mission screens, Timeline cutscene with Cinemachine, ambient plus footsteps plus alarm plus UI audio, Android APK, viva ready with live demo plus docs, equal manual plus AI work, not script count.

## Troubleshooting Reference - Manual Fixes Plus AI Suggestions
| Symptom | Cause | Fix In Unity |
| :--- | :--- | :--- |
| Push rejected | Local behind remote | git pull --rebase origin main then git push origin main |
| Upstream gone | Local main points to deleted branch | git branch --set-upstream-to=origin/main main |
| File too large | LFS missing | Notify Ghusharib |
| Merge conflict in .unity | Scene edited by two owners | Notify Ghusharib, do not resolve alone |
| Missing script reference | Script not pushed or not compiled | Check script pushed and compiled |
| NullReference on singleton | Instance null | Add null check, assign in Inspector |
| Scene not in Build Profiles | Scene not added | Notify Ghusharib, check File, Build Profiles |
| Pause does not load | Pause missing or wrong mode | Check PauseMenu exists and LoadSceneMode.Additive, PauseMenu NOT in build list |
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
| Two ObjectiveManagers | Placeholder plus full | Delete World placeholder when Hadia version lands, same integration commit |
| CameraFollow still in Main | Cinemachine not integrated | Hadia delivers Cinemachine, Ghusharib deletes CameraFollow same commit |
| Joystick does nothing | Touch flag or wiring missing | Check MobileInput.UseTouch true on Android, HUD PointerDown and PointerUp, PlayerController reads MobileInput first |
| Build fails on Android | Build list or backend wrong | Check Build Profiles 0 to 4, IL2CPP plus ARM64, Min API 26 |
| Frame rate low | Too many Realtime lights or Bloom high | Reduce Bloom to 0.25, Realtime lights 2 max, bake lights, turn off HDR, MSAA 2x |
| Player falls at doorway | Floor gap -20 to -40 | Check Floor_Corridor at (0, -0.1, -30), Scale (20, 0.2, 20), ProBuilder scales (1,1,1) |
| Player stays short after crouch | Crouch height not restored | Check PlayerController restores height to 1.8 on crouch release |

## Viva Reference - Live Demo Plus Docs, Both To Be Done
Each owner prepares live demo plus docs, own work only, AI assisted docs still to be done:
1. Show own system in Play, explain manual work: placing, wiring, tuning, plus AI code review.
2. Change one value in Inspector and explain result.
3. Present own 1-page summary, AI drafted, human reviewed.
4. Present own diagram, AI drafted, human reviewed: Maham FSM diagram, Ghusharib scene flow diagram, Hadia Timeline notes.
5. Short answers to:
Why CharacterController instead of Rigidbody?
Why FSM instead of behavior trees?
Why UI Toolkit instead of Canvas in this project? Plus why HUD moved to Canvas in actual implementation?
Why URP instead of Built-in?
Why multi-scene instead of single scene?
Why is PauseMenu loaded additively?
What does Shader Graph do in this project?
What does Timeline do in this project?
What is difference between GuardVision and SecurityCamera detection?
How does crouching affect detection?
Why Baked lights for mobile?
How does MobileInput bridge work?
Why Cinemachine instead of custom CameraFollow? Mandatory question.
Submit own section to Ghusharib by Phase 5 start for merging into VIVA.md. Ghusharib merges with AI help, reviews and merges. Merging is still to be done, not skipped.
Good answers:
CharacterController: No physics push, stable on slopes, easy crouch height, no tipping.
FSM: Simple, readable, matches course, easy to debug, enough for 2 guards plus cameras.
URP: Mobile friendly, Volume post-processing, Shader Graph, future proof, Built-in deprecated.
Multi-scene: Clean loading, additive Pause, separate test scenes, easy Level2.
Baked lights: Static lights baked once, 2 Realtime max, mobile frame rate.
Cinemachine: Built-in damping, collision, Third Person Follow, Timeline integration, no custom camera bugs, industry standard. CameraFollow was Phase 1 temporary only.
