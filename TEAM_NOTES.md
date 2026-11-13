# Stealth Heist - TEAM_NOTES.md

| Field | Value |
| :--- | :--- |
| Repository | https://github.com/ghusharibdev/StealthHeist |
| Engine | 【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) Supported release, URP |
| Target | Android, Landscape Left, Mobile |
| Team | Ghusharib, Hadia, Maham |
| Duration | 5 weeks, phase based |
| Game | 3D third person mobile stealth, museum at night |

## Contents

1. Project Summary
2. Engine and Technical Stack
3. Repository Layout
4. Team and Ownership
5. Work Method: Phases and At-A-Time Integration
6. Architecture: Scenes, Flow, Persistence, Initialization
7. Design Specification
8. Shared Contracts
9. First Time Setup
10. URP, Lighting and Post Processing
11. Build Configuration
12. Script Specifications
13. Asset Sources
14. Phase Plan: Phase 1 to Phase 5
15. Course Coverage
16. Quality Gates, Definition of Done, Cut List
17. Troubleshooting
18. Viva Reference

---

## 1. Project Summary

Stealth Heist is a 3D third person mobile stealth game. The player is a thief who infiltrates a museum at night, avoids patrolling guards, collects three target objectives, unlocks the exit, and escapes without being caught.

Win condition: Collect all 3 objectives and reach the exit.
Lose condition: Global suspicion reaches 100. If a chasing guard touches the player, it deals damage and adds a large suspicion spike. If health reaches 0, it triggers the same caught flow. There is one lose flow: GameOver.

Core loop: Sneak, use cover, time guard patrols, collect, unlock, escape.
Stealth value: Guards use a finite state machine. Patrol, Suspicious, Chase, Search, Return. Vision uses a cone plus a line of sight raycast. Crouching reduces visibility and noise.

Scope for 5 weeks: One museum, one vault, two levels. Level 2 is Level 2 Lite: same building, new layout, harder patrols. No new building, no new guard type, no save system, no settings menu.

---

## 2. Engine and Technical Stack

- Unity 6.6 (6000.6) Supported release, Universal Render Pipeline (URP)
- C# scripts, tested in individual test scenes before integration
- UI Toolkit (UXML plus USS), HUD, menu screens, mobile touch controls
- Cinemachine 3, third person camera and cutscenes
- Timeline, mission complete cinematic
- Shader Graph, custom emissive materials (alarm plus exit glow)
- CharacterController, player movement
- Physics.Raycast and OverlapSphere, guard vision, interaction, security camera
- Animator plus Mixamo, free humanoid characters and animations
- SceneManager, multi-scene loading (Single plus Additive)
- Git plus GitHub with LFS, version control
- Android build, final deliverable APK

### Version Notes for Unity 6.6

- Unity version naming: Unity 6.6 (6000.6) Supported release. Not LTS.
- Render Pipeline: Universal Render Pipeline (URP), Universal Renderer.
- Shaders: Universal Render Pipeline/Lit, Universal Render Pipeline/Unlit, Universal Render Pipeline/Simple Lit.
- Color Space: Linear.
- Input: Active Input Handling = Both. Scripts use legacy Input.GetAxis plus MobileInput bridge. No full migration to new Input System in this project.
- Cinemachine: Cinemachine 3.x. Component name is CinemachineCamera. Main Camera carries CinemachineBrain.
- Timeline: Bundled. Window, Sequencing, Timeline.
- Shader Graph: Bundled. Create, Shader Graph, URP, Lit Shader Graph.
- UI Toolkit: UIDocument component per scene. UXML in Assets/UI. USS for styling. PanelSettings: Scale With Screen Size, Reference Resolution 1920x1080, Match 0.5.
- Android: Min API 26, Target API Automatic, Scripting Backend IL2CPP, Architectures ARM64, Orientation Landscape Left.
- Api Compatibility Level: .NET Standard 2.1. Managed Stripping Level: Low.

### Old Versions Not Used

| Not Used | Correct in This Project |
| :--- | :--- |
| Unity 5, 2017, 2019, 2020, 2021, 2022, 2023 | Unity 6.6 (6000.6) only |
| Unity 6.6 LTS | Unity 6.6 (6000.6) Supported release |
| Built-in Render Pipeline | URP |
| File, Build Settings | File, Build Profiles |
| CinemachineVirtualCamera | CinemachineCamera |
| Post-Processing Stack v2 | URP Volume system |
| AssetBundles as default | Direct references |
| GameObject.Find in Update | Cached references, serialized fields, UnityEvents |
| Domain Reload reliance | Explicit reset, duplicate singleton guard |

---

## 3. Repository Layout

```
StealthHeist/
├── Assets/
│   ├── Scripts/
│   │   ├── World/         Ghusharib: GameManager, MobileInput
│   │   ├── UI/            Ghusharib: UIManager, menu controllers
│   │   ├── Player/        Hadia: player scripts, ObjectiveManager, PlayerFootsteps, Pickup
│   │   └── AI/            Maham: guard scripts, DoorController, DetectionManager, SecurityCamera
│   ├── UI/                Ghusharib: HUD.uxml, styles.uss, menu UXML, PanelSettings
│   ├── Prefabs/
│   │   ├── Player/        Hadia: player prefab, props, particles
│   │   └── Guards/        Maham: guard prefab, light prefabs
│   ├── Animations/
│   │   ├── Player/        Hadia
│   │   └── Guards/        Maham
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Main.unity
│   │   ├── GameOver.unity
│   │   ├── MissionComplete.unity
│   │   ├── Level2.unity
│   │   ├── PauseMenu.unity
│   │   ├── WorldTest.unity
│   │   ├── PlayerTest.unity
│   │   └── AITest.unity
│   ├── Materials/         Ghusharib plus Hadia (exit glow shader)
│   ├── Audio/             Ghusharib: UI, Hadia: footsteps plus ambient, Maham: alarm
│   ├── Models/            Shared
│   └── Settings/          URP assets, do not edit
├── Packages/
├── ProjectSettings/
├── TEAM_NOTES.md
├── .gitignore
└── .gitattributes
```

HUD UXML and USS live in Assets/UI, not in Assets/Scripts/UI.

---

## 4. Team and Ownership

### Script Ownership

| Owner | Scripts | Count |
| :--- | :--- | :--- |
| Ghusharib | GameManager, MobileInput, UIManager, MainMenuController, GameOverController, MissionCompleteController, PauseMenuController | 6 plus 1 tiny helper |
| Hadia | PlayerController, PlayerInteraction, PlayerAnimation, PlayerHealth, ObjectiveManager, PlayerFootsteps, Pickup, Cinemachine setup | 8 |
| Maham | GuardFSM, GuardVision, GuardPatrol, GuardAnimation, DoorController, DetectionManager, SecurityCamera | 7 |

Pickup is a short companion to ObjectiveManager. MobileInput is a 15 line helper.

### Manual Work Ownership

| Owner | Manual Responsibilities |
| :--- | :--- |
| Ghusharib | Level 1 ProBuilder geometry, URP materials, 5 UXML plus USS plus mobile controls, alarm Shader Graph, UI click audio, integration at every phase gate, Android builds, GitHub management, conflict resolution |
| Hadia | Mixamo player plus animations, Player Animator, Player prefab, prop placement, particle prefabs plus placement in Main, Cinemachine, Timeline cutscene, exit glow Shader Graph, footsteps plus ambient audio sourcing |
| Maham | Mixamo guard plus animations, Guard Animator, Guard prefab, PatrolWaypoint prefab, light placement in Main, Level 2 Lite ProBuilder geometry, Level 2 lightmap bake, security camera props, alarm audio sourcing, SoundAlert sensor (Phase 3, simple version) |

### Folder and Test Scene Ownership

| Owner | Folders | Test Scene |
| :--- | :--- | :--- |
| Ghusharib | Scripts/World, Scripts/UI, Assets/UI, Scenes, Materials, Audio (UI) | WorldTest.unity plus all menu and level scenes |
| Hadia | Scripts/Player, Prefabs/Player, Animations/Player | PlayerTest.unity |
| Maham | Scripts/AI, Prefabs/Guards, Animations/Guards | AITest.【entity-unity¦canonical_name=Unity】 |

### Ground Rules

1. Work only in owned folders and owned test scene.
2. Main.【entity-unity¦canonical_name=Unity】 and menu scenes are edited by Ghusharib only, except Level 2 Lite geometry in Phase 3 (see Section 5).
3. No edits to another owner's folder.
4. No edits to .gitignore, .gitattributes, TEAM_NOTES.md, or ProjectSettings unless owner is Ghusharib.
5. All code is tested in owned test scene before pushing.
6. Cross-owner calls use the contracts in Section 8 only.
7. Each owner imports Mixamo FBX files into owned folder.
8. Final scene placement in Main.unity happens at integration by Ghusharib, or by the owning member with Ghusharib guidance during integration.
9. If a script has a bug, the owner fixes it in owned test scene.
10. No new feature after Phase 3 gate. Phase 4 and Phase 5 are fix and polish only.

---

## 5. Work Method: Phases and At-A-Time Integration

## 5A. Git Workflow for Consistency (All 3 Must Follow This)

### Rule 1: Same Base, Always

- 【entity-Unity¦canonical_name=Unity】 version: 【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) for all 3. Check in ProjectSettings/ProjectVersion.txt.
- Git LFS installed for all 3. Run `git lfs install` once.
- Never work without pulling first. If you work on old code, you will create a conflict.

### Rule 2: Daily Loop, Same for Everyone

Morning, before opening 【entity-Unity¦canonical_name=Unity】:
```bash
git pull --rebase
git lfs pull
git status
```

`git status` must be clean before you start. If it shows changes you did not make, stop and pull again.

Work session:
- Open Unity, open owned test scene only.
- Work on one task from current phase only.

Evening, after each finished task:
```bash
git status
git add .
git commit -m "Phase X: short description"
git push
```

Commit format, always same:
- `Player: add crouch movement`
- `GuardAI: fix vision raycast`
- `World: add GameManager scene loading`
- `UI: add MainMenu UXML`

Never commit with messages like “update”, “fix”, “final”, “asdf”. Integrator cannot tell what changed.

### Rule 3: Before Push Checklist

Run `git status` and check:
- Only files from owned folders are listed.
- No file from another owner's folder.
- No file from Library, Temp, Logs, .vs, UIElementsSchema.
- No test scene with another owner's prefab still inside it.

If you see `Main.unity` changed and you are not Ghusharib, do not push it. Revert it:
```bash
git checkout -- Assets/Scenes/Main.unity
```

### Rule 4: If Push Is Rejected

Do not force push. Do this:
```bash
git pull --rebase
```
If it says conflict, do this:
- If conflict is in a .cs script: open file, fix both sides, save, then `git add .`, `git rebase --continue`.
- If conflict is in a .unity scene: stop. Do not fix it. Run `git rebase --abort`, notify integrator. Only Ghusharib resolves scene conflicts.
- Then `git push` again.

Never use `git push --force`.

### Rule 5: What Is Never Committed

These are in .gitignore and must stay ignored:
- Library/
- Temp/
- Logs/
- Obj/
- Build/
- *.csproj, *.sln, .vs/

If `git status` shows Library files, your .gitignore is broken. Notify Ghusharib, do not push.

### Rule 6: Branch Rule for This Project

All 3 work directly on `main` for this 5 week project. No feature branches. Reason: 3 people, 5 weeks, feature branches create more merge work than they save.

One exception: If integrator says “stop, we are fixing a build break”, no one pushes until integrator says “clear”.

### Rule 7: Integration Pull

Integrator (Ghusharib) pulls within 24 hours of a push:
```bash
git pull --rebase
git lfs pull
```

Then opens Main.unity, drags prefab, wires events, tests, pushes integration commit:
```bash
git add .
git commit -m "Phase X: integrate Eve into Main"
git push
```

### Consistency Checklist, Every Push Must Pass

- [ ] Pulled before starting work
- [ ] Worked only in owned folder and owned test scene
- [ ] Tested in Play mode in owned test scene
- [ ] `git status` shows only owned files
- [ ] Commit message uses Phase X format
- [ ] Pushed, notified integrator with task name

No day counting is used. Work is organized in 5 phases. Each phase has tasks, a gate, and a checklist. A phase gate must pass before the next phase starts.

### Daily Loop

Morning: Pull latest.
```bash
git pull --rebase
```
Session: Open 【entity-Unity¦canonical_name=Unity】, open owned test scene, work on one task from current phase, test in Play mode.
Evening, after each finished task: Push.
```bash
git add .
git commit -m "Phase X: short description"
git push
```
Commit format examples: `Player: add crouch movement`, `GuardAI: fix vision raycast`, `World: add GameManager scene loading`, `UI: add MainMenu UXML`.

### At-A-Time Integration

Integration happens the moment a task is complete, not on a fixed weekday.

Sequence:
1. Owner finishes one task in owned test scene, tests in Play, pushes.
2. Owner notifies the integrator that the task is ready to integrate, with task name and test scene name.
3. Integrator (Ghusharib) pulls within 24 hours, opens Main.unity, drags prefab or wires event, tests.
4. Integrator reports result: integrated and working, or bug description.
5. Owner fixes bug in owned test scene, pushes again. Integrator re-integrates.
6. No owner edits Main.unity directly except Ghusharib, except Level 2 Lite geometry in Phase 3.

Rule: A new task is not started while the previous task has an open integration bug.

### Phase Gates

Each phase ends with a gate test in Main.unity. See Section 14 for gate checklists.

### Weekly Rhythm Summary

| Timing | Focus |
| :--- | :--- |
| Every work day | Solo task in owned test scene, push after each task |
| Within 24 hours of push | At-a-time integration by Ghusharib |
| End of each phase | Phase gate test in Main, bug fix, push |
| Phase 4 and Phase 5 | Bug fix, performance, viva only. No new features. |

---

## 6. Architecture: Scenes, Flow, Persistence, Initialization

### Scene List

| Scene | Type | Purpose | Build Index |
| :--- | :--- | :--- | :--- |
| MainMenu.unity | Menu | Start Game, Quit | 0 |
| Main.unity | Level | Level 1 (museum heist) | 1 |
| GameOver.unity | Menu | Mission Failed, Restart, Menu | 2 |
| MissionComplete.unity | Menu | Mission Complete, Next Level, Replay, Menu | 3 |
| Level2.unity | Level | Level 2 Lite | 4 |
| PauseMenu.unity | Overlay | Loaded additively during gameplay | Not in build list |

Test scenes (WorldTest.unity, PlayerTest.unity, AITest.unity) are dev only and never added to Build Profiles.

### Scene Flow

```
MainMenu -> [Start] -> Main (Level 1)
Main -> [Pause] -> PauseMenu (additive)
PauseMenu -> [Resume] -> unload, back to Level 1
PauseMenu -> [Quit] -> MainMenu
Main -> [Caught] -> GameOver
GameOver -> [Restart] -> Main
GameOver -> [Menu] -> MainMenu
Main -> [All objectives plus exit] -> MissionComplete
MissionComplete -> [Next] -> Level2
MissionComplete -> [Replay] -> Main
MissionComplete -> [Menu] -> MainMenu
Level2 -> [Caught] -> GameOver
Level2 -> [All objectives plus exit] -> MissionComplete
```

### Persistence

| Manager | Persistence | Notes |
| :--- | :--- | :--- |
| GameManager | DontDestroyOnLoad singleton | Survives scene changes. Handles all loading. Created only in MainMenu. |
| DetectionManager | Per scene singleton | Fresh suspicion per level. Recreated on each level load. |
| ObjectiveManager | Per scene | Fresh objectives per level. |
| UIManager | Per scene | Each scene has its own UIDocument. |
| Player, Guards, Props | Per scene | Level specific layout. |

GameManager survives. Everything else resets when a new level loads.

Fast Enter Play Mode note: In Unity 6.6, new projects default to reload scene only. Code is not reloaded, static variables are not reset. Every singleton handles duplicates in Awake. If Instance already exists and is not this, destroy this GameObject and return. Test by pressing Play twice.

### Initialization Order in Main.unity

1. DetectionManager
2. ObjectiveManager
3. UIManager (with UIDocument)
4. Player prefab
5. Guard prefab(s)
6. Security cameras
7. Patrol waypoints
8. Level geometry
9. Props
10. Lights
11. Particles
12. Audio sources
13. Global Volume (post-processing)

GameManager is created in MainMenu.【entity-unity¦canonical_name=Unity】 with DontDestroyOnLoad and persists across all scenes. It does not appear in Main.unity or Level2.unity.

### Test Scene Rules

- WorldTest.unity: Ghusharib only. Level shell plus UIManager.
- PlayerTest.unity: Hadia only. Player prefab plus dummy corridor plus dummy Interactable cube.
- AITest.unity: Maham only. Guard prefab plus 3 to 4 PatrolWaypoints plus dummy player capsule plus Security Camera.
- An owner may temporarily place another owner's prefab for a solo check, but must remove it before pushing.

### Solo Work and Integration Rules for Code

- Hadia PlayerInteraction uses IInteractable interface. It does not import DoorController.
- Maham GuardVision finds player by tag Player. It does not import PlayerHealth.
- Ghusharib GameManager receives calls via UnityEvents. It does not import Player, Guard, or AI scripts.
- Maham DetectionManager calls GameManager.Instance.OnPlayerCaught(). This is a published contract, allowed.
- Hadia Pickup calls ObjectiveManager.Instance.Collect(). This is a published contract, allowed.
- Prefabs are integrated, not scenes. Hadia pushes Player prefab, Maham pushes Guard prefab, Ghusharib drags them into Main.
- Never push a scene with another owner's prefab still inside owned test scene.
- Never resolve a .unity merge conflict unless owner is Ghusharib.

---

## 7. Design Specification

### 7.1 Level Layout, Final

- Entry Corridor: Floor 20 by 40 at (0, 0, 0), Ceiling at Y 4, Walls height 4, Left X -10, Right X 10, Back Z -20 with doorway 3 units wide, centered.
- Main Hall: Floor 40 by 40 at Z -60, Walls Left X -20, Right X 20, Far wall Z -80, Near walls Z -40 with doorway aligning to entry, 3 units wide.
- Vault: Far wall replaced with two walls Left and Right to create doorway 4 units wide. Vault floor 20 by 20 at Z -90, Walls Left X -10, Right X 10, Back wall Z -100.
- Ceiling height: 4 for all rooms.
- Cover props in Main Hall, minimum 6: 2 crates, 2 display stands, 2 pillars. Cover must block GuardVision raycast. Cover chain from entry to vault, never more than 8 units of open floor.
- Colliders: Every wall, floor, ceiling gets a collider. Floors and walls: Box Collider. Props: Box Collider. No Mesh Collider for ProBuilder walls.
- Static: All walls, floors, ceilings, props that never move: tick Static, Contribute GI.

### 7.2 Player Specification

- Walk speed 3, Sneak (crouch) speed 1.5, Gravity -19.62 (2 times -9.81).
- CharacterController: Height 1.8, Radius 0.4, Skin Width 0.08.
- Camera: CinemachineCamera, Third Person Follow, Distance 4.5, Vertical Arm 2.5, Shoulder Offset (0.5, 0.2, 0).
- Interaction distance 2.5, Layer Interactable.
- Health 100, Guard touch damage 25, plus suspicion spike 30.

### 7.3 Guard Specification

- Patrol speed 2, Chase speed 4.5, Search speed 2.5, Return speed 3.
- View radius 15, View angle 60, Wait time at waypoint 2 sec.
- Crouch multiplier: viewRadius 0.6, viewAngle 0.8.
- FSM: Patrol, Suspicious, Chase, Search, Return.
- Transitions: Patrol to Suspicious when suspicion is 20 to 49. Suspicious to Chase when canSeePlayer is true and suspicion is 50 or more. Chase to Search when canSeePlayer is false for 3 sec. Search to Return when search time 5 sec ends. Return to Patrol when reaches first waypoint.

### 7.4 Detection Specification

- Guard sees player: AddSuspicion 25 per second.
- Camera sees player: AddSuspicion 8 per second.
- No one sees player: ReduceSuspicion 5 per second.
- Guard hearing: Sprint within 6m, AddSuspicion 10 per second, only if player is not crouching and is moving.
- Suspicion 0 to 49: Guards patrol, UI bar green to yellow.
- Suspicion 50 to 99: Guards Suspicious, UI bar orange, alarm light glows.
- Suspicion 100: OnPlayerCaught, GameOver after 1.5 sec.

### 7.5 Door and Objective Specification

- Objectives: 3 Pickups, IDs: Key1, Artifact, Document. Each Pickup has Trigger collider, rotation 45 deg per sec, emissive material.
- Door: Starts Locked, isLocked true. ObjectiveManager OnAllCollected calls DoorController.Unlock for exit door. Vault door Unlock after Key1 collected, use separate DoorController with Unlock on Collect Key1.
- Exit: Tag Exit, Trigger. If player enters Exit trigger and collected is 3, call GameManager.OnMissionComplete. If collected is less than 3, show HUD message: Need 3 objectives.

### 7.6 UI Specification

- HUD (in Main and Level2): Top Left: ObjectiveText "Objective: 0 / 3". Top Center: DetectionBar-Bg with DetectionBar-Fill. Top Right: PauseButton. Bottom Left: Joystick. Bottom Right: CrouchButton, InteractButton, ThrowButton (Phase 3).
- MainMenu: Title, Start Game, Quit. GameOver: Title Mission Failed, Restart, Menu. MissionComplete: Title Mission Complete, Next Level, Replay, Menu. PauseMenu: Title Paused, Resume, Quit to Menu, Mute button.
- Safe Area: HUD root respects safe area. PanelSettings Scale With Screen Size, plus USS margin for notch. Test on phone with notch.
- Fonts: White bold, size 24 for ObjectiveText, size 18 for buttons. Background rgba(0,0,0,0.6), rounded corners for detection bar.

### 7.7 Mobile Controls Specification

- Joystick: Left half of screen, dynamic origin where finger touches, sets MobileInput.Horizontal and Vertical.
- Crouch: Toggle button, sets MobileInput.CrouchHeld, visual state: button dark when active.
- Interact: Tap button, sets MobileInput.InteractPressed true for one frame, then ResetFrame.
- Throw: Tap button in Phase 3, spawns coin 5m ahead of player.
- Pause: Tap button, calls GameManager.PauseGame.

### 7.8 Audio Specification

- UI clicks: Ghusharib, 0.2 sec, volume 0.8.
- Footsteps: Hadia, walk interval 0.5, sneak interval 0.9, volume 0.5 walk, 0.3 sneak.
- Ambient: Hadia, loop, museum night, volume 0.3.
- Alarm: Maham, loop when suspicion is 50 or more, volume 0.6, stop when suspicion is below 20.

### 7.9 Particles Specification

- DustMotes: In Main Hall and Vault, slow floating, 20 particles, no collision.
- FootstepFX: Small puff on each footstep, only when walking, not crouching.
- Alarm sparks: At alarm light when suspicion is 100, Cartoon FX.

### 7.10 Distraction (Phase 3, Simplified)

Press Throw button, spawn coin prefab 5m ahead, guards in 6m radius go to Suspicious and walk to coin for 3 sec. No inventory, no UI, 1 script plus prefab.

---

## 8. Shared Contracts

### Tags

Player, Guard, Interactable, Objective, Exit

### Layers

- Layer 6: Player
- Layer 7: Guard
- Layer 8: Environment
- Layer 9: Interactable

### LayerMasks

- GuardVision obstacleMask = Environment plus Interactable, not Player.
- PlayerInteraction interactableLayer = Interactable.
- SecurityCamera obstacleMask = Environment.

### Method Contracts (Do Not Change Without Notice)

```
GameManager.Instance.OnPlayerCaught()
GameManager.Instance.OnMissionComplete()
GameManager.Instance.LoadMainMenu()
GameManager.Instance.LoadLevel(string sceneName)
GameManager.Instance.RestartCurrentLevel()
GameManager.Instance.PauseGame()
GameManager.Instance.ResumeGame()

DetectionManager.Instance.AddSuspicion(float amount)
DetectionManager.Instance.ReduceSuspicion(float amount)
DetectionManager.Instance.suspicion // float 0 to 100, read only from other scripts

ObjectiveManager.Instance.Collect(string id)

UIManager.Instance.UpdateDetectionBar(float value)
UIManager.Instance.UpdateObjectiveText(int collected, int total)
UIManager.Instance.ShowMissionComplete()
UIManager.Instance.ShowMissionFailed()

DoorController.Interact()
DoorController.Unlock()

MobileInput.Horizontal // float -1 to 1, set by joystick or keyboard fallback
MobileInput.Vertical // float -1 to 1
MobileInput.CrouchHeld // bool
MobileInput.InteractPressed // bool, one frame
```

Null-check every singleton call:
```csharp
if (GameManager.Instance != null) GameManager.Instance.OnPlayerCaught();
```

MobileInput rule: PlayerController reads MobileInput first if touch is active, else Input.GetAxis. MobileInput is set by HUD joystick and buttons. HUD scripts do not read Input.GetAxis. Guard scripts do not read MobileInput.

Crouch rule: PlayerController exposes public bool IsCrouching. GuardVision reads it via tag Player plus GetComponent PlayerController. If IsCrouching is true, viewRadius uses 0.6 multiplier, viewAngle uses 0.8 multiplier.

Detection rule: Only GuardVision and SecurityCamera call AddSuspicion. GuardFSM reads DetectionManager.Instance.suspicion for state, it does not keep its own private suspicion float.

### Integration Wiring (Ghusharib, at every integration)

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

Menu buttons wire to scene controllers (MainMenuController, GameOverController, MissionCompleteController, PauseMenuController), which call GameManager.

---

## 9. First Time Setup

### Step 1, Accept GitHub Invite

Check email for GitHub invitation to ghusharibdev/StealthHeist. Click Accept invitation.

### Step 2, Install Git and Git LFS

- Download Git from git-scm.com and install it.
- Download Git LFS from git-lfs.com and install it.
- Open terminal and run: `git lfs install`. Expected output: Git LFS initialized.

### Step 3, Clone Repository

```bash
cd path/to/where/you/want/the/project
git clone https://github.com/ghusharibdev/StealthHeist.git
cd StealthHeist
git lfs pull
```

### Step 4, Open in 【entity-Unity¦canonical_name=Unity】 Hub

1. Open 【entity-Unity¦canonical_name=Unity】 Hub.
2. Click Add, Add project from disk.
3. Navigate to cloned StealthHeist folder and select it.
4. Click Open.
5. Unity generates Library, 3 to 5 minutes. Do not close Unity during this.

### Step 5, Verify Project

Check Assets/Scenes: MainMenu.unity, Main.unity, GameOver.unity, MissionComplete.unity, Level2.unity, PauseMenu.unity, WorldTest.unity, PlayerTest.unity, AITest.unity.
Check Assets/Scripts: World, UI, Player, AI.
Check Assets/Animations: Player and Guards. Check Assets/Prefabs: Player and Guards.
Console has no red errors.

### Step 6, Open Owned Test Scene

- Hadia: PlayerTest.【entity-unity¦canonical_name=Unity】
- Maham: AITest.【entity-unity¦canonical_name=Unity】
- Ghusharib: WorldTest.【entity-unity¦canonical_name=Unity】 plus menu scenes

### Step 7, Ready Confirmation

Owner notifies integrator: Name, test scene open, Phase 1 started.

### Setup Troubleshooting

- Repository not found: Invite not accepted. Check email.
- git-lfs: command not found: Install Git LFS from git-lfs.com.
- Unity shows pink materials: Wait for Unity to compile. If persists, material needs URP shader.
- TMP Essentials not imported: Window, TextMeshPro, Import TMP Essential Resources.

---

## 10. URP, Lighting and Post Processing

### Creating Materials

1. Right-click in Project, Create, Material.
2. Shader dropdown, Universal Render Pipeline/Lit.
3. Adjust Base Map, Smoothness, Metallic.
4. Save into Assets/Materials.

### Adding Lights, Mobile Rule

1. Right-click Hierarchy, Light, Spot Light.
2. Mode: Baked for static, Realtime for moving only.
3. Limit: Maximum 2 Realtime lights per scene in Main and Level2. All other lights Baked.
4. Dark museum: Lighting, Environment, Source = Color, pick dark grey.

### Post Processing (URP Volume System)

1. Right-click Hierarchy, Volume, Global Volume.
2. Profile, New, save into Assets/Settings.
3. Add Override, Bloom, Vignette, Color Adjustments.
4. Mobile values: Bloom Intensity 0.25, Vignette Intensity 0.35, Smoothness 0.4, Color Adjustments Contrast 10, Saturation 10.
5. Add a Global Volume to every scene. Do not use HDR on mobile if frame rate drops.

### Lightmap Baking

1. Static objects: Contribute GI checked, Static ticked.
2. Lights: Mode = Baked for static lights.
3. Window, Rendering, Lighting, click Generate Lighting.
4. In 6.6, use 【entity-Unity¦canonical_name=Unity】 Compute Light Baker in Project Settings, Graphics, or the Progressive baker. Pick one baker per project, do not mix mid project.
5. Bake time 1 to 5 minutes. Do not close Unity.

### Materials Showing Pink

Select material, Shader, Universal Render Pipeline/Lit.

---

## 11. Build Configuration (Ghusharib Only)

File, Build Profiles, add scenes in this exact order:

- Index 0: MainMenu.unity
- Index 1: Main.unity
- Index 2: GameOver.unity
- Index 3: MissionComplete.unity
- Index 4: Level2.unity (added Phase 3 by Ghusharib)

Do NOT add: PauseMenu.unity, WorldTest.unity, PlayerTest.unity, AITest.unity.

Build Settings check before every APK:
- Platform: Android
- Texture Compression: ASTC
- Scripting Backend: IL2CPP, ARM64
- Min API 26, Target API Automatic
- Orientation: Landscape Left
- Active Input Handling: Both

---

## 12. Script Specifications

All scripts use exact method names below. Null-check every singleton. Cache references in Awake or Start. No Find or GetComponent in Update.

### 12.1 Ghusharib

#### GameManager.cs
Path: Assets/Scripts/World/GameManager.cs
Class: GameManager : MonoBehaviour
Singleton: public static GameManager Instance. DontDestroyOnLoad in Awake. If Instance already exists and is not this, destroy this GameObject and return.
Fields: public bool isGamePaused, public bool isMissionOver.
Methods:
- OnPlayerCaught(): Invoke LoadGameOver after 1.5 sec.
- OnMissionComplete(): SceneManager.LoadScene("MissionComplete").
- LoadMainMenu(): Load "MainMenu".
- LoadLevel(string sceneName): Load sceneName.
- RestartCurrentLevel(): Reload active scene.
- PauseGame(): Time.timeScale = 0 plus LoadScene("PauseMenu", LoadSceneMode.Additive).
- ResumeGame(): Time.timeScale = 1 plus UnloadSceneAsync("PauseMenu").
- Private LoadGameOver(): Load "GameOver".
No import of Player or AI scripts.

#### MobileInput.cs
Path: Assets/Scripts/World/MobileInput.cs
Type: Static class, no MonoBehaviour, no Update.
Fields: public static float Horizontal, public static float Vertical, public static bool CrouchHeld, public static bool InteractPressed, public static bool UseTouch.
Method: public static void ResetFrame(): sets InteractPressed to false.
HUD scripts set these values.

#### UIManager.cs
Path: Assets/Scripts/UI/UIManager.cs
Class: UIManager : MonoBehaviour, uses UI Toolkit (UIDocument).
Behavior: In Awake, cache rootVisualElement. In Start, query VisualElements by name once: DetectionBar-Fill, ObjectiveText, PauseButton, InteractButton, CrouchButton, Joystick. Cache once, never Query in Update.
Methods:
- UpdateDetectionBar(float value): Sets DetectionBar-Fill style width to Length.Percent(value).
- UpdateObjectiveText(int collected, int total)
- ShowMissionComplete()
- ShowMissionFailed()
Null-check UIDocument. Register PointerDown and PointerUp for touch buttons to set MobileInput values.

#### MainMenuController.cs
Path: Assets/Scripts/UI/MainMenuController.cs
Methods: StartGame(): SceneManager.LoadScene("Main"). QuitGame(): Application.Quit() plus Debug.Log("Game Closed").

#### GameOverController.cs
Path: Assets/Scripts/UI/GameOverController.cs
Methods: RestartGame(): Load "Main". GoToMenu(): Load "MainMenu".

#### MissionCompleteController.cs
Path: Assets/Scripts/UI/MissionCompleteController.cs
Methods: NextLevel(): Load "Level2". Replay(): Load "Main". GoToMenu(): Load "MainMenu".

#### PauseMenuController.cs
Path: Assets/Scripts/UI/PauseMenuController.cs
Methods: Resume(): UnloadSceneAsync("PauseMenu") plus Time.timeScale = 1f. QuitToMenu(): Unload PauseMenu, Time.timeScale = 1f, Load "MainMenu".

### 12.2 Hadia

All in Assets/Scripts/Player.

#### PlayerController.cs
Class: PlayerController : MonoBehaviour, CharacterController.
Input: Use MobileInput.Horizontal and MobileInput.Vertical if MobileInput.UseTouch is true, else Input.GetAxis("Horizontal") and Input.GetAxis("Vertical").
Crouch: Toggle with Left Shift or MobileInput.CrouchHeld.
Fields: walkSpeed = 3f, sneakSpeed = 1.5f, public bool IsCrouching.
Behavior: CharacterController movement, gravity -19.62. Cache CharacterController in Awake. No Rigidbody.

#### PlayerInteraction.cs
Class: PlayerInteraction : MonoBehaviour.
Fields: public float distance = 2.5f, public LayerMask interactableLayer, public UnityEvent OnInteracted.
Behavior: Raycast forward using Physics.Raycast. On E key or MobileInput.InteractPressed, if hit object implements IInteractable, call Interact().
Interface in same file: public interface IInteractable { void Interact(); }

#### PlayerAnimation.cs
Class: PlayerAnimation : MonoBehaviour.
Behavior: Read CharacterController velocity, set Animator Speed float and IsCrouching bool. Field: public float dampTime = 0.1f. Cache Animator and PlayerController in Awake.

#### PlayerHealth.cs
Class: PlayerHealth : MonoBehaviour.
Fields: public float health = 100f, public UnityEvent OnPlayerCaught.
Methods: TakeDamage(float amount): reduces health, clamps 0 to 100, if health is 0 calls OnCaught(). OnCaught(): raises OnPlayerCaught. Null-check GameManager if called.

#### ObjectiveManager.cs
Class: ObjectiveManager : MonoBehaviour.
Fields: public List<string> collectedObjectives, public int totalObjectives = 3, public UnityEvent OnAllCollected, public UnityEvent OnCollected.
Method: Collect(string id): if id is not already collected, adds to list, logs progress, calls UIManager UpdateObjectiveText if not null, raises OnAllCollected when all collected.

#### PlayerFootsteps.cs
Class: PlayerFootsteps : MonoBehaviour.
Fields: public AudioSource walkSource, public AudioSource sneakSource, public float stepInterval = 0.5f, public float sneakInterval = 0.9f, public bool isCrouching.
Behavior: Read CharacterController velocity magnitude from public reference. When moving and not crouched, play walkSource at stepInterval. When crouched and moving, play sneakSource at sneakInterval. When idle, stop sound.

#### Pickup.cs
Class: Pickup : MonoBehaviour.
Fields: public string objectiveId, public UnityEvent OnCollected, public float rotationSpeed = 45f.
Behavior: OnTriggerEnter(Collider other): if other.CompareTag("Player"), call ObjectiveManager.Instance.Collect(objectiveId) null-checked, raise OnCollected, destroy this GameObject. Update: slowly rotate pickup. Use Trigger collider.

#### Cinemachine Setup (No CameraFollow Script)
Hadia does not write a custom CameraFollow script. In Main.unity and PlayerTest.unity, add Main Camera with CinemachineBrain, add GameObject with CinemachineCamera, set Follow to Player, LookAt to Player head, Lens, Third Person Follow, Shoulder Offset (0.5, 0.2, 0), Camera Distance 4.5, Vertical Arm Length 2.5. Test: camera follows behind player, does not clip through walls in corridor.

### 12.3 Maham

All in Assets/Scripts/AI.

#### GuardFSM.cs
Class: GuardFSM : MonoBehaviour, FSM.
States: Patrol, Suspicious, Chase, Search, Return. Each has Enter, Update, Exit.
Fields: public bool canSeePlayer (set by GuardVision), public UnityEvent OnPlayerSpotted.
Behavior: Read suspicion from DetectionManager.Instance.suspicion if not null, do not keep a private suspicion float. Threshold 50 for Chase when canSeePlayer is true, 50 for Suspicious when not seen but suspicion is high.

#### GuardVision.cs
Class: GuardVision : MonoBehaviour.
Fields: public float viewRadius = 15f, public float viewAngle = 60f, public LayerMask obstacleMask, public bool canSeePlayer, public UnityEvent OnPlayerDetected.
Behavior: Physics.OverlapSphere with viewRadius. For each target with tag Player, calculate angle with Vector3.Angle. If within viewAngle, raycast for line of sight with obstacleMask. If player visible, set canSeePlayer = true and raise OnPlayerDetected. If player IsCrouching is true, use viewRadius times 0.6 and viewAngle times 0.8. Do not call AddSuspicion directly in Update, raise event. Cache PlayerController once.

#### GuardPatrol.cs
Class: GuardPatrol : MonoBehaviour.
Fields: public Transform[] waypoints, public float patrolSpeed = 2f, public float waitTime = 2f.
Behavior: Move with Vector3.MoveTowards. Rotate with Quaternion.Slerp. Wait at each waypoint for waitTime, then go to next. Loop waypoints.

#### GuardAnimation.cs
Class: GuardAnimation : MonoBehaviour.
Behavior: Read GuardFSM state, drive Animator Speed float and IsAlert bool. Cache Animator and GuardFSM in Awake.

#### DoorController.cs
Class: DoorController : MonoBehaviour, implements IInteractable.
Fields: public bool isLocked = true, public Transform doorPivot, public float openAngle = 90f.
Methods: Interact(): if isLocked is true, log Locked and return, else rotate doorPivot using Quaternion.Slerp. Unlock().
Do not import PlayerInteraction script, use interface name only.

#### DetectionManager.cs
Class: DetectionManager : MonoBehaviour, singleton.
Fields: public static DetectionManager Instance, public float suspicion (0 to 100), public UnityEvent<float> OnSuspicionChanged.
Behavior: Awake sets Instance, if duplicate destroy. Methods: AddSuspicion(float amount), ReduceSuspicion(float amount) with Mathf.Clamp. Update: if no guard sees player, call ReduceSuspicion(5 times Time.deltaTime). When suspicion reaches 100, call GameManager.Instance.OnPlayerCaught() if not null. Raise OnSuspicionChanged on every change.

#### SecurityCamera.cs
Class: SecurityCamera : MonoBehaviour.
Fields: public float rotationAngle = 60f, public float rotationSpeed = 30f, public float viewDistance = 12f, public LayerMask obstacleMask, public float detectionRate = 8f, public UnityEvent OnPlayerDetected.
Behavior: Rotate camera head on Y axis between plus/minus rotationAngle using Quaternion.Slerp. From camera forward direction, use Physics.Raycast with viewDistance and obstacleMask. If raycast hits object tagged Player, raise OnPlayerDetected and call DetectionManager.Instance.AddSuspicion(rate times Time.deltaTime), null-checked.

---

## 13. Asset Sources

### Ghusharib

| Asset | Source | Purpose |
| :--- | :--- | :--- |
| Museum Gallery Interior | aiprintgen.com | Level 1 placeholder geometry, replace with ProBuilder plus 【entity-POLYGON¦canonical_name=POLYGON】 for final if license unclear |
| 【entity-POLYGON¦canonical_name=POLYGON】 Starter Pack | 【entity-Unity Asset Store¦canonical_name=Unity】 | Placeholder props |
| Cartoon FX Remaster Free | 【entity-Unity Asset Store¦canonical_name=Unity】 | Alarm sparks, dust |
| Freesound.org | freesound.org | UI clicks only |
| Kenney UI Pack | kenney.nl | Menu button images |

### Hadia

| Asset | Source | Purpose |
| :--- | :--- | :--- |
| Mixamo, Thief/Assassin character | mixamo.com | Player model |
| Mixamo, Idle, Walking, Sneaking, Running, Picking Up | mixamo.com | Player animations |
| Office Pack - Free | 【entity-Unity Asset Store¦canonical_name=Unity】 | Furniture |
| DOLLHOUSE - FREE | 【entity-Unity Asset Store¦canonical_name=Unity】 | Modular interiors |
| Cartoon FX Remaster Free | 【entity-Unity Asset Store¦canonical_name=Unity】 | Dust, footstep FX |
| Particle Pack | 【entity-Unity Asset Store¦canonical_name=Unity】 | Atmospheric particles |
| Freesound.org | freesound.org | Footsteps plus ambient audio |

### Maham

| Asset | Source | Purpose |
| :--- | :--- | :--- |
| Mixamo, Guard character | mixamo.com | Guard model |
| Mixamo, Idle, Walking, Running, Searching, Alert | mixamo.com | Guard animations |
| Surveillance Camera (free) | Unity Asset Store | Camera props plus SecurityCamera behavior |
| 【entity-POLYGON¦canonical_name=POLYGON】 Starter Pack | Unity Asset Store | Security props |
| Freesound.org | freesound.org | Alarm plus alert audio |

Mixamo download: Sign in with free 【entity-Adobe¦canonical_name=Adobe】 account. Download FBX for 【entity-Unity¦canonical_name=Unity】. Enable "In Place" for animations.

---

## 14. Phase Plan: Phase 1 to Phase 5

### Phase 1, Core, Gate 1

| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Fix Build Profiles list, fix lighting to Baked plus 2 Realtime, bake test, move HUD UXML to Assets/UI, create GameManager, MobileInput, UIManager, all menu controllers, menu UXML | GameManager loads scenes, UIManager updates HUD in WorldTest, no red errors |
| Hadia | PlayerController, PlayerInteraction, PlayerAnimation, Mixamo player import, Humanoid rig, Animator Idle/Walk/Sneak, Player prefab in PlayerTest | Player moves, crouches, interacts with dummy cube, animations blend |
| Maham | GuardFSM, GuardPatrol, GuardVision, Mixamo guard import, Humanoid rig, Animator Idle/Walk/Run, Guard prefab in AITest | Guard patrols 3 waypoints, detects dummy capsule, raises event |

Gate 1 test: Player moves, guard patrols, suspicion rises, HUD updates in Main.

### Phase 2, Vertical Slice, Gate 2

| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Level geometry final: entry doorway 3 units, vault doorway 4 units, cover props, exit door geometry, HUD binding, Pause additive flow, GameOver and MissionComplete flow | Full scene flow works on PC |
| Hadia | ObjectiveManager, Pickup, PlayerHealth, PlayerFootsteps, Pickup prefab, prop placement, particle prefabs DustMotes and FootstepFX | Collect 3, objective text updates, footsteps play |
| Maham | DetectionManager, SecurityCamera, DoorController, GuardAnimation, PatrolWaypoint prefab, second guard, camera prefab | Doors lock/unlock, camera detects, guard chases, suspicion decays |

Gate 2 test: Sneak, collect, open door, reach exit, caught, pause, restart, all work.

### Phase 3, Level 2 Lite plus Mobile plus Juice, Gate 3

| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Create empty Level2, add to Build Profiles index 4, guide Maham 30 min on ProBuilder, build mobile controls: joystick, crouch, interact, pause buttons, master mute button | Mobile controls work on phone |
| Hadia | Mobile joystick wiring, Timeline cutscene for MissionComplete (camera pan plus fade, 10 sec), exit glow Shader Graph, distraction throw: coin prefab, guards go to coin for 3 sec | Timeline plays, exit glows after 3 collected, throw works |
| Maham | Build Level2 Lite geometry (same building, new layout, 4 waypoints, 1 extra guard, 1 extra camera), bake Level2 lights, alarm glow Shader Graph, SoundAlert simple version: guards hear sprint within 6m | Level2 plays, alarm glows, hearing works |

Level 2 ownership in Phase 3: Ghusharib creates empty Level2.unity, adds it to Build Profiles index 4, pushes. Maham then opens Level2.unity to build ProBuilder geometry. At Phase 3 gate, ownership returns to Ghusharib.
Gate 3 test: Game playable on 【entity-Android¦canonical_name=Android】 phone, Level2 loads and completes, demo recorded.

### Phase 4, Polish plus Performance, No New Features

| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Bake all lights, occlusion culling on, post-processing tuning, fix top 20 bugs, final APK v1, record demo | APK installs, no crash, frame rate stable |
| Hadia | Prop variety, particle polish, animation blend trees walk to sneak, walk to run, audio mix footsteps plus ambient | No animation pop, audio not clipping |
| Maham | Guard difficulty tuning, patrol route polish, lighting tuning, camera rotation tuning, alarm audio mix | Guards feel fair, not impossible, not blind |

Gate 4 test: Full flow on 2 real phones, no red errors, no crash on scene change.

### Phase 5, Viva plus Ship

| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib | Final APK v2, VIVA.md compilation, scene flow diagram, build notes | Submission ready |
| Hadia | One page summary of her 8 scripts, live change demo: walk speed, crouch speed | Ready to demo live |
| Maham | One page summary of her 7 scripts, FSM diagram, live change demo: vision radius 15 to 20 | Ready to demo live |

Gate 5 test: Dry run viva, each owner changes one value in Inspector and explains result.

---

## 15. Course Coverage

| Unit | Topic | Covered By | Owner |
| :--- | :--- | :--- | :--- |
| 1 | Game overview, HUD, difficulty | UI Toolkit, suspicion thresholds | Ghusharib |
| 2 | Scenes, GameObjects, Prefabs, ProBuilder, Importing | Level design, prefab workflow | All |
| 3 | URP, Shader Graph, Particles, Lighting, Post-Processing, Sound, UI Toolkit, Animator, Cinemachine, Timeline | All polish systems | All |
| 4 | C# scripting, Physics, Health, Win/Lose | Gameplay scripts | All |
| 5 | FSM AI, Sensors, Performance | GuardFSM, GuardVision, SecurityCamera, SoundAlert | Maham |
| 6 | Building the Project | Final APK | Ghusharib |

Explicit viva additions:
- Shader Graph: Ghusharib creates alarm glow material; Hadia creates exit-glow material (Phase 3).
- Timeline: Hadia creates MissionComplete cutscene with Cinemachine (Phase 3).
- Sensors: Maham adds security camera vision plus hearing sensor (SoundAlert) in Phase 3.

---

## 16. Quality Gates, Definition of Done, Cut List

### A Task Is Done Only When

- It works in owned test scene in Play mode.
- It is pushed with Phase commit message.
- It is integrated in Main and works there.
- No red errors in Console.
- It matches Section 8 contract names.

### Final Checklist, Phase 5

- [ ] MainMenu to Main to Pause to Resume to GameOver to MainMenu to MissionComplete to Level2, all work
- [ ] Collect 3, unlock exit, escape, win
- [ ] Suspicion 100, caught, GameOver
- [ ] Mobile joystick, crouch, interact, pause work on real phone
- [ ] Lights baked, Bloom 0.25, 2 Realtime max
- [ ] Audio: UI, footsteps, ambient, alarm
- [ ] Particles: dust, footsteps, alarm sparks
- [ ] Shader Graph: alarm glow, exit glow
- [ ] Timeline: MissionComplete cutscene plays
- [ ] APK installs and runs on Android
- [ ] VIVA.md, FSM diagram, Scene Flow diagram, demo video 60 sec

### Cut List: Do Not Build

- Save / checkpoint system with PlayerPrefs, cut to Restart Level only.
- Settings menu with volume slider, cut to master mute button only.
- 3 new rooms for Level 2, cut to Level 2 Lite.
- Behavior trees, cut, FSM is course topic and viva strength.
- Minimap, cut.
- Multiple guard types, cut, 1 guard prefab with tuned stats for Level 2.
- Custom Blender models, keep ProBuilder plus Mixamo plus 【entity-POLYGON¦canonical_name=POLYGON】 pack.
- Multiplayer, cut.
- Inventory UI, cut, objectives are counted, not shown as inventory grid.
- Cutscene for every level, cut, one Timeline for MissionComplete only.

### End Goal

A polished, mobile-ready 3D stealth game featuring:
- Full multi-scene flow (MainMenu, Main, Level2 Lite, GameOver, MissionComplete, PauseMenu)
- Dark museum with URP lighting, two Shader Graph emissive materials, post-processing
- Third-person sneaking player with Mixamo animations and footsteps audio
- FSM-driven guards with vision cones and chase behavior
- Rotating security cameras as additional detection threat
- Working doors, objectives, exit, mobile controls
- Detection meter, objective counter, pause menu, mission screens
- Timeline-driven mission-complete cutscene with Cinemachine
- Ambient audio, footsteps, alarm, UI clicks
- Android APK
- Full viva readiness with scene architecture diagram, FSM diagram, and equal individual contribution

---

## 17. Troubleshooting

| Symptom | Cause | Fix |
| :--- | :--- | :--- |
| Push rejected | Local behind remote | git pull --rebase then git push |
| File too large | LFS tracking missing | Notify Ghusharib. LFS tracking may need updating. |
| Merge conflict in .unity | Scene edited by two owners | Notify Ghusharib. Do not resolve scene conflicts alone. |
| Missing script reference in Main | Script not pushed or not compiled | Check script pushed and compiled. |
| NullReferenceException on singleton | Instance null | Add null check: if (Instance != null). |
| Scene not in Build Profiles | Scene not added | Notify Ghusharib. Check File, Build Profiles, not Build Settings. |
| PauseMenu does not load | PauseMenu missing or wrong mode | Check PauseMenu.unity exists and LoadSceneMode.Additive is used, and PauseMenu is NOT in build list. |
| Time does not resume after pause | TimeScale not reset | Check Resume() sets Time.timeScale = 1f. |
| UI missing after scene load | UIDocument missing | Each scene needs its own UIDocument, plus PanelSettings assigned. |
| Player position resets on level change | Expected | Each level has its own spawn. |
| Pink materials after import | Wrong shader | Change shader to Universal Render Pipeline/Lit. |
| IInteractable not found | Interface missing | Ensure PlayerInteraction.cs includes IInteractable interface definition in same file, and DoorController.cs implements it. |
| Duplicate GameManager after Play twice | Fast Enter Play Mode | Add duplicate guard in Awake, destroy new one. Fast Enter Play Mode does not reset statics. |
| HUD invisible | UIDocument or PanelSettings missing | Check PanelSettings has default theme, check UIDocument Source Asset is HUD.uxml in Assets/UI, check Z-order, check GameObject is active. |
| Guard sees through walls | Obstacle mask or collider missing | Check obstacleMask includes Environment, check raycast uses obstacleMask, check walls have colliders. |
| Suspicion never decays | Decay missing | Check DetectionManager Update calls ReduceSuspicion when no one sees player. |
| Two suspicion values | GuardFSM has own float | GuardFSM must not have its own suspicion float. It must read DetectionManager.Instance.suspicion. |
| Joystick does nothing | Touch flag or wiring missing | Check MobileInput.UseTouch is true on Android, check HUD registers PointerDown and PointerUp, check PlayerController reads MobileInput first. |
| Build fails on Android | Build list or backend wrong | Check Build Profiles has only 0 to 4, check IL2CPP plus ARM64, check Min API 26. |
| Frame rate low on phone | Too many Realtime lights or Bloom high | Reduce Bloom to 0.25, set Realtime lights to 2 max, bake lights, turn off HDR, set MSAA 2x. |

---

## 18. Viva Reference

Each owner prepares:
1. One-page plain-English summary of all owned scripts.
2. Hand-drawn Guard FSM diagram with labeled transitions.
3. Hand-drawn Scene Flow diagram (MainMenu to Main to PauseMenu / GameOver / MissionComplete to Level2).
4. One live modification per script (example: change vision range from 15 to 20 in Inspector).
5. Short answers to:
   - Why CharacterController instead of Rigidbody?
   - Why FSM instead of behavior trees?
   - Why UI Toolkit instead of Canvas in this project?
   - Why URP instead of Built-in?
   - Why multi-scene architecture instead of single scene?
   - Why is PauseMenu loaded additively?
   - What does Shader Graph do in this project?
   - What does Timeline do in this project?
   - What is the difference between GuardVision and SecurityCamera detection?
   - How does crouching affect detection?
   - Why Baked lights for mobile?
   - How does MobileInput bridge work?

Submit to Ghusharib by Phase 5 start for compilation into VIVA.md.

Good viva answers:
- CharacterController: No physics push, stable on slopes, easy crouch height, no tipping.
- FSM: Simple, readable, matches course, easy to debug, enough for 2 guards plus cameras.
- URP: Mobile friendly, Volume post-processing, Shader Graph, future proof, Built-in is deprecated.
- Multi-scene: Clean loading, additive Pause, separate test scenes, easy Level2.
- Baked lights: Static lights baked once, 2 Realtime max, mobile frame rate.
