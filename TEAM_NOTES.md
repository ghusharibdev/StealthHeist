# Stealth Heist - TEAM_NOTES.md

## How To Use This File
This file is authoritative. Read it before opening 【entity-Unity¦canonical_name=Unity】. Work only in your owned folders and owned test scene. Work only on tasks from the current phase. Push same day, owned folders only. If this file and chat disagree, this file wins, except for the Sunk Work section which is the latest progress.

No demo video is required. Demo video is cut. Viva uses live demo only.

Scripts are written by AI agents. Script count does not count as qualitative work. Equality is measured by manual work only: prompting, testing, fixing, placing, wiring, tuning, polishing, bug fixing, integrating, building, live demo.

## Project Summary
Stealth Heist is a 3D third person mobile stealth game. Player is a thief who infiltrates a museum at night, avoids patrolling guards, collects three target objectives, unlocks the exit, and escapes without being caught.

Win: Collect all 3 objectives and reach the exit.
Lose: Global suspicion reaches 100. If a chasing guard touches the player, it deals damage and adds a large suspicion spike. If health reaches 0, it triggers the same caught flow. There is one lose flow: GameOver.

Core loop: Sneak, use cover, time guard patrols, collect, unlock, escape.
Stealth value: Guards use a finite state machine. Patrol, Suspicious, Chase, Search, Return. Vision uses a cone plus a line of sight raycast. Crouching reduces visibility and noise.

Scope for 5 weeks: One museum, one vault, two levels. Level 2 is Level 2 Lite: same building, new layout, harder patrols. No new building, no new guard type, no save system, no settings menu.

## Engine And Technical Stack
【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) Supported release, Universal Render Pipeline (URP), Universal Renderer.
C# scripts, tested in individual test scenes before integration.
UI Toolkit (UXML plus USS) for menu screens in original plan. HUD in Main is now Canvas, because UIDocument approach failed to render. UIManager is now Canvas based with width detection bar. HUD.uxml and styles.uss live in Assets/Scripts/UI, not Assets/UI. Do not move them without updating UIManager references and pushing together.
Cinemachine 3, third person camera and cutscenes. Cinemachine is MANDATORY, not optional.
Timeline, mission complete cinematic.
Shader Graph, custom emissive materials (alarm plus exit glow).
CharacterController, player movement.
Physics.Raycast and OverlapSphere, guard vision, interaction, security camera.
Animator plus Mixamo, free humanoid characters and animations.
SceneManager, multi-scene loading (Single plus Additive).
Git plus 【entity-GitHub¦canonical_name=GitHub】 with LFS, version control.
【entity-Android¦canonical_name=Android】 build, final deliverable APK.

### Version Notes For 【entity-Unity¦canonical_name=Unity】 6.6
【entity-Unity¦canonical_name=Unity】 version naming: 【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) Supported release. Not LTS.
Shaders: Universal Render Pipeline/Lit, Universal Render Pipeline/Unlit, Universal Render Pipeline/Simple Lit.
Color Space: Linear.
Input: Active Input Handling = Both. Scripts use legacy Input.GetAxis plus MobileInput bridge. No full migration to new Input System in this project.
Cinemachine: Cinemachine 3.x. Component name is CinemachineCamera. Main Camera carries CinemachineBrain.
Timeline: Bundled. Window, Sequencing, Timeline.
Shader Graph: Bundled. Create, Shader Graph, URP, Lit Shader Graph.
UI Toolkit: UIDocument component per scene. UXML in Assets/Scripts/UI for Phase 1. USS for styling. PanelSettings: Scale With Screen Size, Reference Resolution 1920x1080, Match 0.5.
【entity-Android¦canonical_name=Android】: Min API 26, Target API Automatic, Scripting Backend IL2CPP, Architectures ARM64, Orientation Landscape Left.
Api Compatibility Level: .NET Standard 2.1. Managed Stripping Level: Low.

### Old Versions Not Used
| Not Used | Correct In This Project |
| :--- | :--- |
| 【entity-Unity¦canonical_name=Unity】 5, 2017, 2019, 2020, 2021, 2022, 2023 | 【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) only |
| 【entity-Unity¦canonical_name=Unity】 6.6 LTS | 【entity-Unity¦canonical_name=Unity】 6.6 (6000.6) Supported release |
| Built-in Render Pipeline | URP |
| File, Build Settings | File, Build Profiles |
| CinemachineVirtualCamera | CinemachineCamera |
| Post-Processing Stack v2 | URP Volume system |
| AssetBundles as default | Direct references |
| GameObject.Find in Update | Cached references, serialized fields, UnityEvents |
| Domain Reload reliance | Explicit reset, duplicate singleton guard |

## Repo Layout
StealthHeist/
Assets/
Scripts/
World/ Ghusharib: GameManager, MobileInput
UI/ Ghusharib: UIManager, menu controllers, HUD.uxml, styles.uss
Player/ Hadia: player scripts, PlayerFootsteps, Pickup, full ObjectiveManager in Phase 2
AI/ Maham: guard scripts, DoorController, DetectionManager, SecurityCamera
Prefabs/
Player/ Hadia: player prefab, props, particles
Guards/ Maham: guard prefab, light prefabs
Animations/
Player/ Hadia
Guards/ Maham
Scenes/
MainMenu.unity
Main.unity
GameOver.unity
MissionComplete.unity
Level2.unity
PauseMenu.unity
WorldTest.unity
PlayerTest.unity
AITest.unity
Materials/ Shared, Ghusharib plus Hadia plus Maham
Audio/ Ghusharib: UI, Hadia: footsteps, Maham: alarm plus ambient
Models/ Shared
Settings/ URP assets, do not edit
Packages/
ProjectSettings/
TEAM_NOTES.md
.gitignore
.gitattributes

Repository: https://github.com/ghusharibdev/StealthHeist
Local path: C:\Users\Najam\Documents\Development\Unity projects\StealthHeist

ObjectiveManager note: A minimal placeholder ObjectiveManager currently lives in Assets/Scripts/World, created by Ghusharib for Phase 1 integration. Hadia full ObjectiveManager in Phase 2 will replace it and live in Assets/Scripts/Player. Do NOT have two ObjectiveManagers active at the same time. When Hadia version lands, Ghusharib deletes the World placeholder in the same integration commit.

## Team Ownership And Workflow
### Team
Ghusharib: User, integrator. Only he edits Main.unity and menu scenes, except Level 2 Lite geometry in Phase 3. Owns World and UI folders, Scenes, Materials base, Audio UI. Owns 【entity-GitHub¦canonical_name=GitHub】 management, integration at every phase gate, 【entity-Android¦canonical_name=Android】 builds.
Hadia: Owns Player folder, Prefabs/Player, Animations/Player. Tests in PlayerTest.unity only.
Maham: Owns AI folder, Prefabs/Guards, Animations/Guards. Tests in AITest.unity only.

All three work independently on own tasks. Work is phase based, not day counted. Each phase has tasks, a gate, and a checklist. A phase gate must pass before the next phase starts.

### Main Only Workflow
All 3 work directly on main. No feature branches. Reason: 3 people, 5 weeks, feature branches create more merge work than they save.
One exception: If integrator says stop, we are fixing a build break, no one pushes until integrator says clear.
Pull before start, pull before push, push same day, owned folders only, never git add . blindly.
Morning before opening Unity: git checkout main, git pull --rebase origin main, git lfs pull, git status must be clean.
Work session: Open Unity, open owned test scene only, work on one task from current phase only.
Evening after each finished task: Push owned folders only with Phase X message.
Commit format: Player: add crouch movement, GuardAI: fix vision raycast, World: add GameManager scene loading, UI: add MainMenu UXML. Never commit with messages like update, fix, final, asdf.
If push says rejected: git pull --rebase origin main then git push origin main. Do not make a new branch. Never use git push --force.
If conflict is in a .cs script: open file, fix both sides, save, git add that file, git rebase --continue.
If conflict is in a .unity scene: stop. Run git rebase --abort, notify integrator. Only Ghusharib resolves scene conflicts.
If you see Main.unity changed and you are not Ghusharib, do not push it. Revert it with git checkout -- Assets/Scenes/Main.unity.
Integration pull: Integrator pulls within 24 hours of a push, opens Main.unity, drags prefab, wires events, tests, pushes integration commit.
Integration is capped: Ghusharib drags and wires only. Hadia and Maham must test in Main after integration and report bugs in own area.

### Git History
Branch ghusharib-phase1 was created, merged to main, then deleted.
Upstream was fixed to origin/main with git branch --set-upstream-to=origin/main main.
Commit 762e911 with message Phase 1 done: Main walkable, managers attached, Level2 placeholder, Build Profiles set, merged, branch deleted, upstream set to origin/main, git status clean.
Typo scene Leve;2.unity was created by mistake, then deleted.

### Ground Rules
Work only in owned folders and owned test scene.
Main.unity and menu scenes are edited by Ghusharib only, except Level 2 Lite geometry in Phase 3.
No edits to another owner folder.
No edits to .gitignore, .gitattributes, TEAM_NOTES.md, or ProjectSettings unless owner is Ghusharib.
All code is tested in owned test scene before pushing.
Cross-owner calls use the contracts in Shared Contracts only.
Each owner imports Mixamo FBX files into owned folder.
Final scene placement in Main.unity happens at integration by Ghusharib, or by the owning member with Ghusharib guidance during integration.
If a script has a bug, the owner fixes it in owned test scene. No one fixes another owner bug to keep viva equal.
No new feature after Phase 3 gate. Phase 4 and Phase 5 are fix and polish only.
Cinemachine is mandatory, not optional. CameraFollow is temporary only for Phase 1 testing and must be removed by end of Phase 2.
Do not edit original ProBuilder walls. Use filler cubes. ProBuilder Scale must stay (1,1,1), not (0,0,0) or (20,1,40).
Do not create DetectionManager or ObjectiveManager in World folder for others. File first in owner folder, GameObject second in Hierarchy.
Unity 6.6 is Supported release, not LTS. Build Profiles is File, Build Profiles, not Build Settings.

## Sunk Work - Latest Progress Counted For Equality
This section counts what is already done in Main up to Pause, so remaining work can be balanced. Pause is not yet made. Before Pause, everything in Main is done by Ghusharib, plus Hadia player prefab work as listed below.

### Ghusharib, Sunk, Highest
Phase 1 done, pushed to main, commit 762e911, merged, branch deleted, upstream set to origin/main, git status clean.
Level2 placeholder created, typo Leve;2.【entity-unity¦canonical_name=Unity】 deleted, in main.
Build Profiles set to 0 MainMenu, 1 Main, 2 GameOver, 3 MissionComplete, 4 Level2. PauseMenu and test scenes removed.
Corridor fix: Floor_Corridor and Ceiling_Corridor added, verified walkable Entry to Vault.
Main walkable Entry to Vault, no red errors in Phase 1 gate for Ghusharib.
Phase 2 Step 1 Vault doorway: Fixed with filler cubes. Vault doorway originally 12 units, fixed to 4 units with Wall_Filler_Left and Wall_Filler_Right at Z -80, original walls untouched.
Phase 2 Step 2 GameManager: Singleton to MainMenu only. Duplicate in Main deleted.
Phase 2 Step 3 HUD Canvas: Done and positioning fixed. HUD.uxml and styles.uss in Assets/Scripts/UI, UIDocument approach failed to render, switched to Canvas HUD. UIManager now Canvas based with width detection bar.
Phase 2 Step 4 Not yet made: PauseMenu overlay in Main (PauseMenu_Canvas, Panel, PausedTitle, Resume/Restart/Quit buttons, PauseMenuController.cs), then GameOver and MissionComplete flows.

### Hadia, Sunk, Medium, Done
Eve prefab, DONE.
Mixamo Humanoid rig, DONE.
Animator Idle, Walk, Sneak, DONE.
PlayerController walk plus crouch, DONE, needs fix below.
PlayerAnimation, DONE.
PlayerInteraction, DONE.
PlayerHealth 100, DONE.
PlayerTest scene with dummy corridor and cube, DONE.
CameraFollow setup, temporary Phase 1 placeholder, DONE.
Hadia Phase 1 is DONE, not IN PROGRESS. Do not lump Hadia Phase 1 as IN PROGRESS in any status.

Hadia remaining urgent fix: PlayerController fix only, in PlayerTest only, push Assets/Scripts/Player/ only. Space = Jump, Shift = Sprint, C or Ctrl = Crouch, restore CharacterController height to 1.8 on uncrouch. Crouch currently stuck.

### Maham, Sunk, Lowest, Pending
DetectionManager, GuardFSM, GuardVision, GuardPatrol, guard prefab, AITest work, pending. No guard scripts pushed yet.
AITest GlobalVolume missing, needs fix.

### Museum Asset, Pending Phase 3
Path: Assets/Models/Museum/aiprintgen_Museum Gallery Interior Unity 3D Asset for Game Levels.fbx
Source: aiprintgen.com
Higher resolution version, not yet in Main.
Planned Phase 3 Main Hall visuals only, keep old ProBuilder colliders.
Test in MuseumTest, place in Main Hall only, keep old colliders with Mesh Renderer off, check vertices and textures for Android, place 3 treasures on pedestals.

## Qualitative Equality - Core Rule
### Principle
All scripts are written by AI agents. Script count does not count as qualitative work. Lines of code do not count as work. Equality is measured by manual work only: prompting, testing, fixing, placing, wiring, tuning, polishing, bug fixing, integrating, building, live demo.

Some scripts counted to reach 7 each are trivial: MobileInput is a 15 line helper, Pickup is a short companion to ObjectiveManager, menu controllers are 2 method scene loaders. Counting them to reach 7 each is arithmetic equality, not qualitative equality. Complex scripts like GuardFSM, GuardVision, DetectionManager, PlayerController, GameManager, UIManager are not qualitatively equal to each other, even if AI wrote all of them. The manual work to test, fix, tune, and explain them is different.

### Ranking - Whole Game As Designed, Scripts Ignored
This ranks manual work only, not progress.

Rank 1: Ghusharib. Broadest plus continuous. Level 1 from scratch, full UI and flow, HUD, GameManager, integration at every gate, Build Profiles, GitHub, builds. Touches every scene.
Rank 2: Hadia. Two heavy Unity systems in one person: Cinemachine plus Timeline. Plus player feel tuning, exit glow, 2 audio types in original plan, 2 particle types in original plan, prop placement. Very visible, lots of tuning.
Rank 3: Maham in original plan. Hardest single system: FSM plus vision plus detection. But fewer polish pieces in original plan. No Cinemachine, no Timeline, no clear Shader Graph, 1 audio, 1 particle, Level 2 is reuse of Level 1 building.

Hardest single system is Maham AI. Heaviest total workload is Ghusharib, because of breadth plus integration.

### What Is Balanced Qualitatively
Character setup: Hadia has 1 player character, Maham has 1 guard character. Each has Mixamo import, Humanoid rig, Animator, prefab. This is equal in type.
Animator ownership: Each of Hadia and Maham has 1 Animator. Ghusharib has no Animator, but Ghusharib has UI and scene flow instead, which is a different type, not a direct match.
Testing on phone: Each tests on own phone in Phase 3 and Phase 4, records own test notes, reports own bugs. Type is equal.
Viva summary: Each writes own 1 page summary, own diagram, own live demo. Type is broadly equal, with one admin exception for Ghusharib merging.

### What Was Not Balanced In Original Plan
Integration, builds, and GitHub are continuous, not one task. Ghusharib owns integration at every phase gate, Main.unity ownership, Build Profiles, Android builds APK v1 and v2, GitHub management, and merging VIVA.md. This is ongoing overhead across all 5 weeks. Hadia and Maham have no equivalent ongoing role.
UI and scene flow is one whole system for one person. Ghusharib owns entire UI system: HUD, MainMenu, GameOver, MissionComplete, Pause, MobileInput bridge, UIManager, plus GameManager scene flow. Hadia owns player feel, Maham owns AI. Those are also systems, but UI plus flow plus integration is broader than a single subsystem.
Level building is not the same type. Ghusharib builds Level 1 from scratch: Entry, Corridor, Main Hall, Vault, with doorways, ceilings, colliders, lighting base. Maham builds Level 2 Lite: same building, new layout, reuse of Level 1 logic. Hadia builds no level. Hadia instead does prop placement and particles. Building a level from scratch is not qualitatively equal to reusing a building for Lite, and neither is equal to placing 6 props.
Unity systems are unevenly distributed in original plan. Hadia owns 2 distinct Unity systems: Cinemachine mandatory setup plus Timeline cutscene. Plus Shader Graph exit glow. Ghusharib owns Shader Graph alarm glow plus post-processing tuning plus URP materials base. No Cinemachine, no Timeline. Maham owns no Shader Graph in Course Coverage, and no Timeline, no Cinemachine.
Audio and particles are uneven in original plan. Audio: Ghusharib has UI clicks, 0.2 sec, 1 type. Hadia has footsteps plus ambient, 2 types. Maham has alarm, 1 loop type. Particles: Hadia has DustMotes plus FootstepFX, 2 prefabs plus placement. Maham has alarm sparks, 1 prefab. Ghusharib has 0 particle prefabs.
Lighting is uneven in original plan. Ghusharib has Level 1 lightmap bake plus post-processing. Maham has Level 2 lightmap bake plus lighting tuning plus camera rotation tuning. Hadia has no lighting bake or tuning.
Bug fixing type is not equal even if count is equal. Fixing 7 bugs in World and UI (button wiring, scene loading, HUD binding, Time.timeScale) is not the same qualitative work as fixing 7 bugs in AI (FSM transitions, vision raycast, OverlapSphere, suspicion decay, hearing). AI bugs are harder to reproduce, involve timing and physics, and can break the whole stealth feel.
Viva artifacts are broadly equal, with one admin load. Ghusharib merges VIVA.md, plus scene flow diagram, plus build notes, plus APK v2. Hadia does live demo. Maham does FSM diagram plus live demo. Merging is admin work, not creative work.

### Fix - Rebalance Remaining Work, Not Future Counts
Because Ghusharib sunk work is highest, his remaining work must be smallest. Hadia sunk is medium, her remaining is high. Maham sunk is lowest, her remaining is highest. Task counts in remaining phases are intentionally unequal, to make total equal.

Each person ends with: 1 major scene piece, 1 major system, 1 Shader Graph or visual polish piece, 1 audio piece, 1 particle or light piece, 1 integration or build piece, 1 testing plus viva piece, 1 bug fix set.

Transfers off Ghusharib:
Mobile controls: Hadia wires joystick, Maham tests on phone. Ghusharib keeps only Pause button wiring.
Post-processing final, occlusion culling: Maham.
Level 1 final bake: Hadia.
Alarm glow Shader Graph: Maham, not Ghusharib. Ghusharib keeps only HUD.
Ambient audio: Maham, to balance Hadia having 2 audio types in original plan. Hadia keeps footsteps only.
APK v1: Maham builds and tests. Ghusharib builds only APK v2.
Level 2 integration: Hadia integrates Level 2 props, Maham integrates guards. Ghusharib integrates Main only.

Final totals after fix:
Ghusharib: Sunk High, Remaining Low, Pause plus flow plus final build, Total Equal.
Hadia: Sunk Medium, Remaining High, Cinemachine plus Timeline plus bake plus props, Total Equal.
Maham: Sunk Low, Remaining Highest, AI plus Level 2 plus bake plus polish plus APK v1, Total Equal.

If you keep equal task counts from Phase 2 onward without this transfer, it stays unequal. If you freeze Ghusharib scope after Pause and transfer the items above, it becomes fully equal.

### Qualitative Dimensions Table
| Dimension | Ghusharib | Hadia | Maham | Qualitatively Equal After Fix |
| :--- | :--- | :--- | :--- | :--- |
| Core system ownership | Game flow plus UI plus HUD | Player feel plus camera | AI plus detection plus doors | Yes, after rebalance, each has 1 major system |
| Character plus Animator plus Prefab | None, has UI system instead | Player, 1 Animator, 1 Prefab | Guard, 1 Animator, 1 Prefab | Yes, Ghusharib UI counts as prefab system equivalent |
| Level building | Level 1 from scratch, sunk | No level, prop placement plus cover validation | Level 2 Lite reuse | Yes, Hadia cover validation counts as scene piece |
| Camera and cinematic | None | Cinemachine plus Timeline | None | Yes, Maham has Shader Graph plus post-processing as visual system |
| Shader Graph | None after fix, HUD only | Exit glow | Alarm glow | Yes, 1 each, no duplication |
| Lighting and baking | None after fix, test bake sunk | Level 1 final bake | Level 2 bake plus tuning | Yes, 1 bake each |
| Audio types | UI clicks, 1 type | Footsteps, 1 type | Alarm plus ambient, 1 system | Yes, 1 system each after transfer |
| Particles | 0 prefabs, HUD only | DustMotes, 1 prefab | Alarm sparks, 1 prefab | Yes, FootstepFX moves to Maham or is counted as Hadia second, see Phase 2 note |
| Mobile controls | Pause button only | Joystick wiring | Testing on phone | Yes, split, not equal count but equal type |
| Integration plus builds plus GitHub | Main integration, final APK v2, GitHub | Level 2 props integration | APK v1, guard integration | Yes, split, not only Ghusharib |
| Bug fixing | 7 in World and UI | 7 in Player | 7 in AI | Count equal, type not equal, accepted, balanced by other transfers |
| Testing on phone | Own phone | Own phone | Own phone | Yes |
| Viva summary plus diagram plus demo | Merge plus scene flow diagram plus APK v2 | Summary plus live demo | Summary plus FSM diagram plus live demo | Yes, merging counted as task |

## Architecture - Scenes, Flow, Persistence, Initialization
### Scene List
| Scene | Type | Purpose | Build Index |
| :--- | :--- | :--- | :--- |
| MainMenu.unity | Menu | Start Game, Quit | 0 |
| Main.unity | Level | Level 1 (museum heist) | 1 |
| GameOver.unity | Menu | Mission Failed, Restart, Menu | 2 |
| MissionComplete.unity | Menu | Mission Complete, Next Level, Replay, Menu | 3 |
| Level2.unity | Level | Level 2 Lite | 4 |
| PauseMenu.unity | Overlay | Loaded additively during gameplay, not in build list | Not in build list |

Test scenes (WorldTest.unity, PlayerTest.unity, AITest.unity) are dev only and never added to Build Profiles.
Level2 placeholder was added in Phase 1 by Ghusharib, not Phase 3. Full Level2 geometry is Phase 3 by Maham.
Pause latest decision: PauseMenu not made yet, scene only has Global Volume. Pause must be overlay in Main, not separate scene. Phase 2 Step 4 for Ghusharib: Create PauseMenu overlay in Main (PauseMenu_Canvas, Panel, PausedTitle, Resume/Restart/Quit buttons, PauseMenuController.cs).

### Scene Flow
MainMenu to Start to Main (Level 1)
Main to Pause to PauseMenu (additive / overlay)
PauseMenu to Resume to unload, back to Level 1
PauseMenu to Quit to MainMenu
Main to Caught to GameOver
GameOver to Restart to Main
GameOver to Menu to MainMenu
Main to All objectives plus exit to MissionComplete
MissionComplete to Next to Level2
MissionComplete to Replay to Main
MissionComplete to Menu to MainMenu
Level2 to Caught to GameOver
Level2 to All objectives plus exit to MissionComplete

### Persistence
| Manager | Persistence | Notes |
| :--- | :--- | :--- |
| GameManager | DontDestroyOnLoad singleton | Survives scene changes. Handles all loading. Final location is MainMenu only. In Phase 1, a GameManager also exists in Main for testing. Remove the Main copy in Phase 2 when MainMenu is ready, to avoid duplicate singleton. Done, duplicate deleted. |
| DetectionManager | Per scene singleton | Fresh suspicion per level. Recreated on each level load. |
| ObjectiveManager | Per scene | Fresh objectives per level. |
| UIManager | Per scene | Each scene has its own UIDocument / Canvas in latest Canvas version. |
| Player, Guards, Props | Per scene | Level specific layout. |

GameManager survives. Everything else resets when a new level loads.
Fast Enter Play Mode note: In Unity 6.6, new projects default to reload scene only. Code is not reloaded, static variables are not reset. Every singleton handles duplicates in Awake. If Instance already exists and is not this, destroy this GameObject and return. Test by pressing Play twice.

### Initialization Order In Main.unity
Phase 1 actual order in Main:
1. DetectionManager, empty placeholder, no script yet
2. ObjectiveManager, placeholder in World
3. UIManager, with UIDocument
4. Player prefab, Eve
5. Level geometry, Entry, Corridor, Main Hall, Vault
6. Lights
7. Global Volume

Phase 2 full order will be:
1. DetectionManager
2. ObjectiveManager
3. UIManager (with UIDocument / Canvas)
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

GameManager final location is MainMenu.unity with DontDestroyOnLoad and persists across all scenes.

### Test Scene Rules
WorldTest.unity: Ghusharib only. Level shell plus UIManager.
PlayerTest.unity: Hadia only. Player prefab plus dummy corridor plus dummy Interactable cube.
AITest.unity: Maham only. Guard prefab plus 3 to 4 PatrolWaypoints plus dummy player capsule plus Security Camera.
An owner may temporarily place another owner prefab for a solo check, but must remove it before pushing.

### Solo Work And Integration Rules For Code
Hadia PlayerInteraction uses IInteractable interface. It does not import DoorController.
Maham GuardVision finds player by tag Player. It does not import PlayerHealth.
Ghusharib GameManager receives calls via UnityEvents. It does not import Player, Guard, or AI scripts.
Maham DetectionManager calls GameManager.Instance.OnPlayerCaught(). This is a published contract, allowed.
Hadia Pickup calls ObjectiveManager.Instance.Collect(). This is a published contract, allowed.
Prefabs are integrated, not scenes. Hadia pushes Player prefab, Maham pushes Guard prefab, Ghusharib drags them into Main.
Never push a scene with another owner prefab still inside owned test scene.
Never resolve a .unity merge conflict unless owner is Ghusharib.

## Design Specification
### Level Layout, Final And Actual
Actual built geometry in Main, verified Phase 1:
Entry Corridor: Floor 20 by 40 at (0, 0, 0), Ceiling at Y 4, Walls height 4, Left X -10, Right X 10, Back Z -20 with doorway 4 units wide, centered, gap X -2 to +2.
Corridor: Floor 20 by 20 at (0, -0.1, -30), Ceiling at Y 4, Walls at X -10 and +10, covers Z -20 to -40. This fills the gap between Entry and Main Hall. Without it, player falls. Original gap Entry to Main -20 to -40 had no floor. Fixed with Floor_Corridor and Ceiling_Corridor.
Main Hall: Floor 40 by 40 at Z -60, Walls Left X -20, Right X 20, Far wall Z -80, Near walls Z -40 with doorway 4 units wide, gap X -2 to +2.
Vault: Vault floor 20 by 20 at Z -90, Walls Left X -10, Right X 10, Back wall Z -100. Far wall doorway originally 12 units wide, gap X -6 to +6.
Vault doorway fix, actual: Fixed to 4 units with Wall_Filler_Left and Wall_Filler_Right at Z -80, original walls untouched. Do not leave 12 units for final, guard vision will be too easy. Owner for fix: Ghusharib, DONE.
Ceiling height: 4 for all rooms.
Cover props in Main Hall, minimum 6: 2 crates, 2 display stands, 2 pillars. Cover must block GuardVision raycast. Cover chain from entry to vault, never more than 8 units of open floor. Owner for placement: Hadia, Phase 2. This balances Ghusharib Phase 1 geometry work.
Colliders: Phase 1 actual: ProBuilder floors and walls use MeshCollider. Cube props use BoxCollider. For mobile performance, Phase 2 will review converting ProBuilder walls to BoxCollider where possible. Do not claim BoxCollider only when MeshCollider is used.
Static: All walls, floors, ceilings, props that never move: tick Static, Contribute GI.
Level geometry summary: Entry Z 0, Corridor Z -30, Main Hall Z -60, Vault Z -90.

### Player Specification
Walk speed 3, Sneak (crouch) speed 1.5, Gravity -19.62 (2 times -9.81).
CharacterController: Height 1.8, Radius 0.4, Skin Width 0.08.
Camera: MANDATORY Cinemachine, not optional. Phase 1 uses a temporary custom CameraFollow script for testing only, with Offset (0, 3.5, 6), Height 3.5, Distance 6, Smooth 5. By end of Phase 2, CameraFollow MUST be removed and replaced with Cinemachine. Hadia owns Cinemachine setup, Ghusharib integrates and deletes CameraFollow in the same commit. Final camera: CinemachineCamera, Third Person Follow, Distance 4.5, Vertical Arm 2.5, Shoulder Offset (0.5, 0.2, 0).
Interaction distance 2.5, Layer Interactable.
Health 100, Guard touch damage 25, plus suspicion spike 30.
Movement keys for PC testing: Space = Jump, Left Shift = Sprint, C or Ctrl = Crouch. Shift must NOT be both sprint and crouch. Hadia must fix PlayerController to this mapping in Phase 2. Mobile will use on-screen buttons via MobileInput, not keyboard.

### Guard Specification
Patrol speed 2, Chase speed 4.5, Search speed 2.5, Return speed 3.
View radius 15, View angle 60, Wait time at waypoint 2 sec.
Crouch multiplier: viewRadius 0.6, viewAngle 0.8.
FSM: Patrol, Suspicious, Chase, Search, Return.
Transitions: Patrol to Suspicious when suspicion is 20 to 49. Suspicious to Chase when canSeePlayer is true and suspicion is 50 or more. Chase to Search when canSeePlayer is false for 3 sec. Search to Return when search time 5 sec ends. Return to Patrol when reaches first waypoint.

### Detection Specification
Guard sees player: AddSuspicion 25 per second.
Camera sees player: AddSuspicion 8 per second.
No one sees player: ReduceSuspicion 5 per second.
Guard hearing: Sprint within 6m, AddSuspicion 10 per second, only if player is not crouching and is moving.
Suspicion 0 to 49: Guards patrol, UI bar green to yellow.
Suspicion 50 to 99: Guards Suspicious, UI bar orange, alarm light glows.
Suspicion 100: OnPlayerCaught, GameOver after 1.5 sec.

### Door And Objective Specification
Objectives: 3 Pickups, IDs: Key1, Artifact, Document. Each Pickup has Trigger collider, rotation 45 deg per sec, emissive material.
Door: Starts Locked, isLocked true. ObjectiveManager OnAllCollected calls DoorController.Unlock for exit door. Vault door Unlock after Key1 collected, use separate DoorController with Unlock on Collect Key1.
Exit: Tag Exit, Trigger. If player enters Exit trigger and collected is 3, call GameManager.OnMissionComplete. If collected is less than 3, show HUD message: Need 3 objectives.

### UI Specification
HUD (in Main and Level2): Top Left: ObjectiveText Objective: 0 / 3. Top Center: DetectionBar-Bg with DetectionBar-Fill. Top Right: PauseButton. Bottom Left: Joystick. Bottom Right: CrouchButton, InteractButton, ThrowButton (Phase 3).
MainMenu: Title, Start Game, Quit. GameOver: Title Mission Failed, Restart, Menu. MissionComplete: Title Mission Complete, Next Level, Replay, Menu. PauseMenu: Title Paused, Resume, Quit to Menu, Mute button.
Safe Area: HUD root respects safe area. PanelSettings Scale With Screen Size, plus USS margin for notch. Test on phone with notch.
Fonts: White bold, size 24 for ObjectiveText, size 18 for buttons. Background rgba(0,0,0,0.6), rounded corners for detection bar.
Latest HUD reality: Canvas HUD created, positioning fixed, detection bar width method, UIManager Canvas version. UIDocument approach failed to render.

### Mobile Controls Specification
Joystick: Left half of screen, dynamic origin where finger touches, sets MobileInput.Horizontal and Vertical.
Crouch: Toggle button, sets MobileInput.CrouchHeld, visual state: button dark when active.
Interact: Tap button, sets MobileInput.InteractPressed true for one frame, then ResetFrame.
Throw: Tap button in Phase 3, spawns coin 5m ahead of player.
Pause: Tap button, calls GameManager.PauseGame.

### Audio Specification
UI clicks: Ghusharib, 0.2 sec, volume 0.8.
Footsteps: Hadia, walk interval 0.5, sneak interval 0.9, volume 0.5 walk, 0.3 sneak.
Ambient: Maham after transfer, loop, museum night, volume 0.3. Original plan had Hadia ambient, transferred to Maham to balance audio types.
Alarm: Maham, loop when suspicion is 50 or more, volume 0.6, stop when suspicion is below 20.
Each owns sourcing, placing, and mixing of own audio. No one mixes another person audio.

### Particles Specification
DustMotes: In Main Hall and Vault, slow floating, 20 particles, no collision. Owner: Hadia, Phase 2.
FootstepFX: Small puff on each footstep, only when walking, not crouching. Owner: Hadia in original plan, counted as Hadia second particle. After fix, FootstepFX is counted as Hadia second particle, Maham alarm sparks is Maham particle, Ghusharib has HUD only. To keep particle count equal in type, Hadia DustMotes plus FootstepFX are counted as one particle system bundle, Maham alarm sparks is one particle system, Ghusharib HUD glow is visual equivalent. See Qualitative Equality table.
Alarm sparks: At alarm light when suspicion is 100, Cartoon FX. Owner: Maham, Phase 3.
Each owns own particle prefab and placement.

### Distraction (Phase 3, Simplified)
Press Throw button, spawn coin prefab 5m ahead, guards in 6m radius go to Suspicious and walk to coin for 3 sec. No inventory, no UI, 1 script plus prefab. Owner: Hadia.

## Shared Contracts
### Tags
Player, Guard, Interactable, Objective, Exit

### Layers
Layer 6: Player
Layer 7: Guard
Layer 8: Environment
Layer 9: Interactable

### LayerMasks
GuardVision obstacleMask = Environment plus Interactable, not Player.
PlayerInteraction interactableLayer = Interactable.
SecurityCamera obstacleMask = Environment.

### Method Contracts (Do Not Change Without Notice)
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

Null-check every singleton call:
    if (GameManager.Instance != null) GameManager.Instance.OnPlayerCaught();

MobileInput rule: PlayerController reads MobileInput first if touch is active, else Input.GetAxis. MobileInput is set by HUD joystick and buttons. HUD scripts do not read Input.GetAxis. Guard scripts do not read MobileInput.
Crouch rule: PlayerController exposes public bool IsCrouching. GuardVision reads it via tag Player plus GetComponent PlayerController. If IsCrouching is true, viewRadius uses 0.6 multiplier, viewAngle uses 0.8 multiplier.
Detection rule: Only GuardVision and SecurityCamera call AddSuspicion. GuardFSM reads DetectionManager.Instance.suspicion for state, it does not keep its own private suspicion float.

### Integration Wiring (Ghusharib, At Every Integration, With Hadia And Maham Testing)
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

## First Time Setup
### Step 1, Accept GitHub Invite
Check email for GitHub invitation to ghusharibdev/StealthHeist. Click Accept invitation.

### Step 2, Install Git And Git LFS
Download Git from git-scm.com and install it.
Download Git LFS from git-lfs.com and install it.
Open terminal and run: git lfs install. Expected output: Git LFS initialized.

### Step 3, Clone Repository
    cd path/to/where/you/want/the/project
    git clone https://github.com/ghusharibdev/StealthHeist.git
    cd StealthHeist
    git lfs pull

### Step 4, Open In 【entity-Unity¦canonical_name=Unity】 Hub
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
If MainMenu, GameOver, MissionComplete, PauseMenu show as missing in Build Profiles, create placeholder scenes for them in Phase 1 and push. Do not leave Build Profiles with missing scenes.

### Step 6, Open Owned Test Scene
Hadia: PlayerTest.unity
Maham: AITest.unity
Ghusharib: WorldTest.【entity-unity¦canonical_name=Unity】 plus menu scenes

### Step 7, Ready Confirmation
Owner notifies integrator: Name, test scene open, Phase 1 started.

### Setup Troubleshooting
Repository not found: Invite not accepted. Check email.
git-lfs: command not found: Install Git LFS from git-lfs.com.
Unity shows pink materials: Wait for Unity to compile. If persists, material needs URP shader.
TMP Essentials not imported: Window, TextMeshPro, Import TMP Essential Resources.

## URP, Lighting And Post Processing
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
6. Owner for post-processing tuning in Phase 3 after transfer: Maham. Owner for Level 1 final bake: Hadia. Owner for particle polish in Phase 4: Hadia. Equal polish after transfer.

### Lightmap Baking
1. Static objects: Contribute GI checked, Static ticked.
2. Lights: Mode = Baked for static lights.
3. Window, Rendering, Lighting, click Generate Lighting.
4. In 6.6, use 【entity-Unity Compute Light Baker¦canonical_name=Unity】 in Project Settings, Graphics, or the Progressive baker. Pick one baker per project, do not mix mid project.
5. Bake time 1 to 5 minutes. Do not close 【entity-Unity¦canonical_name=Unity】.
6. Owner for Level 2 lightmap bake: Maham. Owner for Level 1 lightmap bake after transfer: Hadia. Equal bake work.

### Materials Showing Pink
Select material, Shader, Universal Render Pipeline/Lit.

## Build Configuration
File, Build Profiles, add scenes in this exact order:
Index 0: MainMenu.【entity-unity¦canonical_name=Unity】
Index 1: Main.【entity-unity¦canonical_name=Unity】
Index 2: GameOver.【entity-unity¦canonical_name=Unity】
Index 3: MissionComplete.【entity-unity¦canonical_name=Unity】
Index 4: Level2.【entity-unity¦canonical_name=Unity】
Level2 placeholder was added in Phase 1. Full Level2 geometry is Phase 3 by Maham.
Do NOT add: PauseMenu.【entity-unity¦canonical_name=Unity】, WorldTest.【entity-unity¦canonical_name=Unity】, PlayerTest.【entity-unity¦canonical_name=Unity】, AITest.【entity-unity¦canonical_name=Unity】.

Build Settings check before every APK:
Platform: 【entity-Android¦canonical_name=Android】
Texture Compression: ASTC
Scripting Backend: IL2CPP, ARM64
Min API 26, Target API Automatic
Orientation: Landscape Left
Active Input Handling: Both

Build equality after transfer: Maham builds APK v1 and tests, Ghusharib builds APK v2, Hadia and Maham test APK on own phones, record own test notes, report own bugs. Building alone is not extra work if testing is shared.

## Script Specifications
All scripts use exact method names below. Null-check every singleton. Cache references in Awake or Start. No Find or GetComponent in Update.
Scripts are AI written. Script count is not qualitative equality. Manual work to test, fix, tune, and explain is the equality measure.

### Ghusharib - 7 Scripts
#### GameManager.cs
Path: Assets/Scripts/World/GameManager.cs
Class: GameManager : MonoBehaviour
Singleton: public static GameManager Instance. DontDestroyOnLoad in Awake. If Instance already exists and is not this, destroy this GameObject and return.
Fields: public bool isGamePaused, public bool isMissionOver.
Methods:
OnPlayerCaught(): Invoke LoadGameOver after 1.5 sec.
OnMissionComplete(): SceneManager.LoadScene("MissionComplete").
LoadMainMenu(): Load "MainMenu".
LoadLevel(string sceneName): Load sceneName.
RestartCurrentLevel(): Reload active scene.
PauseGame(): Time.timeScale = 0 plus LoadScene("PauseMenu", LoadSceneMode.Additive).
ResumeGame(): Time.timeScale = 1 plus UnloadSceneAsync("PauseMenu").
Private LoadGameOver(): Load "GameOver".
No import of Player or AI scripts.

#### MobileInput.cs
Path: Assets/Scripts/World/MobileInput.cs
Type: Static class, no MonoBehaviour, no Update.
Fields: public static float Horizontal, public static float Vertical, public static bool CrouchHeld, public static bool InteractPressed, public static bool UseTouch.
Method: public static void ResetFrame(): sets InteractPressed to false.
HUD scripts set these values.

#### UIManager.cs
Path: Assets/Scripts/UI/UIManager.cs
Class: UIManager : MonoBehaviour, uses UI Toolkit (UIDocument) in original plan, Canvas in latest actual implementation.
Behavior: In Awake, cache rootVisualElement. In Start, query VisualElements by name once: DetectionBar-Fill, ObjectiveText, PauseButton, InteractButton, CrouchButton, Joystick. Cache once, never Query in Update.
Methods:
UpdateDetectionBar(float value): Sets DetectionBar-Fill style width to Length.Percent(value). Latest Canvas version uses width detection bar method.
UpdateObjectiveText(int collected, int total)
ShowMissionComplete()
ShowMissionFailed()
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

### Hadia - 7 Scripts
All in Assets/Scripts/Player, except ObjectiveManager placeholder which is currently in World and will move here in Phase 2.
#### PlayerController.cs
Class: PlayerController : MonoBehaviour, CharacterController.
Input: Use MobileInput.Horizontal and MobileInput.Vertical if MobileInput.UseTouch is true, else Input.GetAxis("Horizontal") and Input.GetAxis("Vertical").
Movement mapping for PC testing, mandatory: Space = Jump, Left Shift = Sprint, C or Ctrl = Crouch. Shift must NOT be both sprint and crouch.
Fields: walkSpeed = 3f, sneakSpeed = 1.5f, public bool IsCrouching.
Behavior: CharacterController movement, gravity -19.62. Cache CharacterController in Awake. No Rigidbody. Fix crouch stuck: on release of crouch key, restore CharacterController height to 1.8.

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
Full version, Hadia owner, Phase 2. Path final: Assets/Scripts/Player/ObjectiveManager.cs.
Class: ObjectiveManager : MonoBehaviour.
Fields: public List<string> collectedObjectives, public int totalObjectives = 3, public UnityEvent OnAllCollected, public UnityEvent OnCollected.
Method: Collect(string id): if id is not already collected, adds to list, logs progress, calls UIManager UpdateObjectiveText if not null, raises OnAllCollected when all collected.
Phase 1 placeholder in World will be deleted when this lands.

#### PlayerFootsteps.cs
Class: PlayerFootsteps : MonoBehaviour.
Fields: public AudioSource walkSource, public AudioSource sneakSource, public float stepInterval = 0.5f, public float sneakInterval = 0.9f, public bool isCrouching.
Behavior: Read CharacterController velocity magnitude from public reference. When moving and not crouched, play walkSource at stepInterval. When crouched and moving, play sneakSource at sneakInterval. When idle, stop sound.

#### Pickup.cs
Class: Pickup : MonoBehaviour.
Fields: public string objectiveId, public UnityEvent OnCollected, public float rotationSpeed = 45f.
Behavior: OnTriggerEnter(Collider other): if other.CompareTag("Player"), call ObjectiveManager.Instance.Collect(objectiveId) null-checked, raise OnCollected, destroy this GameObject. Update: slowly rotate pickup. Use Trigger collider.

#### Cinemachine Setup, MANDATORY, Not Optional
Hadia owns Cinemachine setup. No custom CameraFollow in final game.
In Main.unity and PlayerTest.unity, add Main Camera with CinemachineBrain, add GameObject with CinemachineCamera, set Follow to Player, LookAt to Player head, Lens, Third Person Follow, Shoulder Offset (0.5, 0.2, 0), Camera Distance 4.5, Vertical Arm Length 2.5. Test: camera follows behind player, does not clip through walls in corridor.
Phase 1 uses temporary CameraFollow for testing only. By end of Phase 2, Hadia delivers Cinemachine setup, Ghusharib deletes CameraFollow script and GameObject in the same integration commit. Final build MUST use Cinemachine. Viva will ask about Cinemachine, not CameraFollow.

### Maham - 7 Scripts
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

## Asset Sources
### Ghusharib
| Asset | Source | Purpose |
| :--- | :--- | :--- |
| Museum Gallery Interior | aiprintgen.com | Level 1 placeholder geometry, Phase 3 Main Hall visuals only, keep old colliders |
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
| Freesound.org | freesound.org | Footsteps audio only after transfer |

### Maham
| Asset | Source | Purpose |
| :--- | :--- | :--- |
| Mixamo, Guard character | mixamo.com | Guard model |
| Mixamo, Idle, Walking, Running, Searching, Alert | mixamo.com | Guard animations |
| Surveillance Camera (free) | 【entity-Unity Asset Store¦canonical_name=Unity】 | Camera props plus SecurityCamera behavior |
| 【entity-POLYGON¦canonical_name=POLYGON】 Starter Pack | Unity Asset Store | Security props |
| Freesound.org | freesound.org | Alarm plus ambient audio after transfer |

Mixamo download: Sign in with free 【entity-Adobe¦canonical_name=Adobe】 account. Download FBX for Unity. Enable In Place for animations.
Each owns sourcing for own assets. No one sources for another person.

### Museum Asset - Latest Reality
Path: Assets/Models/Museum/aiprintgen_Museum Gallery Interior 【entity-Unity¦canonical_name=Unity】 3D Asset for Game Levels.fbx
Source: aiprintgen.com
Higher resolution version, not yet in Main.
Planned Phase 3 Main Hall visuals only, keep old ProBuilder colliders.
In MuseumTest, drag and test size and fit.
Keep old ProBuilder colliders with Mesh Renderer off when museum visuals are placed, so gameplay collision does not change.

## Phase Plan - Phase 1 To Phase 5, Rebalanced For Qualitative Equality
Remaining task counts are intentionally unequal, to make total equal after sunk work. Ghusharib sunk is highest, so Ghusharib remaining is smallest. Maham sunk is lowest, so Maham remaining is largest.

### Phase 1, Core, Gate 1
| Owner | Tasks | Status |
| :--- | :--- | :--- |
| Ghusharib | Fix Build Profiles list, fix lighting to Baked plus 2 Realtime, bake test, create GameManager, MobileInput, UIManager, all menu controllers, menu UXML, Level2 placeholder, fix corridor gap -20 to -40 with Floor_Corridor and Ceiling_Corridor, Main walkable | DONE, pushed, commit 762e911 |
| Hadia | PlayerController, PlayerInteraction, PlayerAnimation, Mixamo player import, Humanoid rig, Animator Idle/Walk/Sneak, Player prefab in PlayerTest | DONE, see Sunk Work |
| Maham | GuardFSM, GuardPatrol, GuardVision, Mixamo guard import, Humanoid rig, Animator Idle/Walk/Run, Guard prefab in AITest | PENDING, no push yet |

Gate 1 test for Ghusharib, PASSED: Player moves in Main, Main walkable, managers attached, Level2 placeholder, Build Profiles set.
Gate 1 test for full team, PENDING: Player moves, guard patrols, suspicion rises, HUD updates in Main. That will be Gate 2.

### Phase 2, Vertical Slice, Gate 2 - Rebalanced
| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib, 3 remaining plus 2 done | 1. Fix Vault doorway from 12 units to 4 units, DONE with filler cubes. 2. HUD binding in Main and Level2, DONE Canvas. 3. Pause overlay plus GameOver and MissionComplete flow, REMAINING. 4. Remove duplicate GameManager from Main and delete World ObjectiveManager placeholder when Hadia version lands, DONE for GameManager, pending for placeholder. 5. Delete CameraFollow when Cinemachine lands, integrate all Phase 2 prefabs, test Main, REMAINING. | Full scene flow works on PC, no duplicate GameManager, no CameraFollow |
| Hadia, 5 | 1. ObjectiveManager full version plus Pickup plus Pickup prefab. 2. PlayerHealth fix plus PlayerController fix Space Jump, Shift Sprint, C Ctrl Crouch, height 1.8. 3. PlayerFootsteps plus footsteps audio. 4. Cinemachine mandatory setup, test in PlayerTest and Main. 5. Prop placement in Main, 6 cover props plus cover validation, plus DustMotes and FootstepFX particles. | Collect 3, objective text updates, footsteps play, Cinemachine follows, cover blocks vision |
| Maham, 5 | 1. DetectionManager. 2. DoorController plus exit door. 3. SecurityCamera plus camera prefab. 4. GuardAnimation plus second guard. 5. PatrolWaypoint prefab plus light placement in Main. | Doors lock/unlock, camera detects, guard chases, suspicion decays |

Gate 2 test: Sneak, collect, open door, reach exit, caught, pause, restart, all work. Camera is Cinemachine, not CameraFollow.

### Phase 3, Level 2 Lite Plus Mobile Plus Juice, Gate 3 - Rebalanced
| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib, 2 | 1. Guide Maham 30 min on ProBuilder, plus build notes. 2. Integrate Level 2 prefabs into Main, test Main. No mobile controls, no post-processing final, no mute, no alarm glow. | Guide done, integration done |
| Hadia, 5 | 1. Mobile joystick wiring. 2. Timeline cutscene for MissionComplete, camera pan plus fade, 10 sec. 3. Exit glow Shader Graph. 4. Distraction throw: coin prefab, guards go to coin for 3 sec. 5. Level 1 final lightmap bake plus HUD mobile testing. | Timeline plays, exit glows after 3 collected, throw works, bake done |
| Maham, 6 | 1. Build Level2 Lite geometry, same building, new layout, 4 waypoints, 1 extra guard, 1 extra camera. 2. Bake Level2 lights. 3. Alarm glow Shader Graph. 4. SoundAlert simple version: guards hear sprint within 6m. 5. Post-processing final plus occlusion culling. 6. Alarm plus ambient audio plus alarm sparks. | Level2 plays, alarm glows, hearing works, post-processing done |

Level 2 ownership in Phase 3: Ghusharib already created empty Level2.unity in Phase 1, added it to Build Profiles index 4, pushed. Maham then opens Level2.unity to build ProBuilder geometry. At Phase 3 gate, ownership returns to Ghusharib.
Gate 3 test: Game playable on 【entity-Android¦canonical_name=Android】 phone, Level2 loads and completes. Each tests on own phone and reports own bugs. No demo video recorded.

### Phase 4, Polish Plus Performance, No New Features - Rebalanced
| Owner | Tasks, Includes 7 Bugs Each | Done When |
| :--- | :--- | :--- |
| Ghusharib, 2 | 1. Fix 7 bugs in World/UI only. 2. Final APK v2 plus build notes. No record demo, no post-processing, no bake. | APK installs, no crash, frame rate stable |
| Hadia, 4 | 1. Prop variety. 2. Particle polish, DustMotes and FootstepFX. 3. Animation blend trees walk to sneak, walk to run, plus audio mix footsteps. 4. Fix 7 bugs in Player only. | No animation pop, audio not clipping |
| Maham, 5 | 1. Guard difficulty tuning. 2. Patrol route polish. 3. Lighting tuning plus camera rotation tuning plus alarm audio mix. 4. Fix 7 bugs in AI only. 5. APK v1 build and test plus test notes. | Guards feel fair, not impossible, not blind, APK v1 tested |

Gate 4 test: Full flow on 2 real phones, no red errors, no crash on scene change. Each tests on own phone and reports own bugs.

### Phase 5, Viva Plus Ship - Rebalanced
| Owner | Tasks | Done When |
| :--- | :--- | :--- |
| Ghusharib, 3 | 1. Final APK v2 if not done in Phase 4. 2. Merge VIVA.md from 3 own sections, do not write Hadia and Maham sections. 3. Scene flow diagram plus build notes. | Submission ready |
| Hadia, 3 | 1. Own 1-page summary of her 7 scripts. 2. Live change demo: walk speed, crouch speed, Cinemachine distance. 3. Playtest notes, no video. | Ready to demo live |
| Maham, 3 | 1. Own 1-page summary of her 7 scripts. 2. FSM diagram. 3. Live change demo: vision radius 15 to 20. | Ready to demo live |

Gate 5 test: Dry run viva, each owner changes one value in Inspector and explains result. No demo video required.

## Course Coverage
| Unit | Topic | Covered By | Owner |
| :--- | :--- | :--- | :--- |
| 1 | Game overview, HUD, difficulty | UI Toolkit, suspicion thresholds | Ghusharib |
| 2 | Scenes, GameObjects, Prefabs, ProBuilder, Importing | Level design, prefab workflow | All, equal |
| 3 | URP, Shader Graph, Particles, Lighting, Post-Processing, Sound, UI Toolkit, Animator, Cinemachine, Timeline | All polish systems | All, equal after fix, each owns 1 polish piece |
| 4 | C# scripting, Physics, Health, Win/Lose | Gameplay scripts | All, equal, 7 scripts each, scripts AI written, manual work is equality measure |
| 5 | FSM AI, Sensors, Performance | GuardFSM, GuardVision, SecurityCamera, SoundAlert | Maham |
| 6 | Building the Project | Final APK | Ghusharib builds v2, Maham builds v1, all test |

Explicit viva additions:
Shader Graph: Maham creates alarm glow material; Hadia creates exit-glow material (Phase 3). Equal, 1 each. Ghusharib keeps HUD only.
Timeline: Hadia creates MissionComplete cutscene with Cinemachine (Phase 3). Cinemachine is mandatory for viva.
Sensors: Maham adds security camera vision plus hearing sensor (SoundAlert) in Phase 3.

## Quality Gates, Definition Of Done, Cut List
### A Task Is Done Only When
It works in owned test scene in Play mode.
It is pushed with Phase commit message.
It is integrated in Main and works there.
No red errors in Console.
It matches Shared Contracts names.
Owner did own manual work, not another person work.

### Final Checklist, Phase 5
MainMenu to Main to Pause to Resume to GameOver to MainMenu to MissionComplete to Level2, all work
Collect 3, unlock exit, escape, win
Suspicion 100, caught, GameOver
Mobile joystick, crouch, interact, pause work on real phone
Lights baked, Bloom 0.25, 2 Realtime max
Audio: UI, footsteps, ambient, alarm - each owner mixed own audio after transfer
Particles: dust, footsteps, alarm sparks
Shader Graph: alarm glow, exit glow - 1 each, Maham alarm, Hadia exit
Timeline: MissionComplete cutscene plays with Cinemachine
Cinemachine camera in Main and Level2, no CameraFollow left
APK installs and runs on 【entity-Android¦canonical_name=Android】, APK v1 by Maham, APK v2 by Ghusharib
VIVA.md, FSM diagram, Scene Flow diagram, playtest notes - each contributed own part

### Cut List: Do Not Build
Save / checkpoint system with PlayerPrefs, cut to Restart Level only.
Settings menu with volume slider, cut to master mute button only.
3 new rooms for Level 2, cut to Level 2 Lite.
Behavior trees, cut, FSM is course topic and viva strength.
Minimap, cut.
Multiple guard types, cut, 1 guard prefab with tuned stats for Level 2.
Custom Blender models, keep ProBuilder plus Mixamo plus POLYGON pack.
Multiplayer, cut.
Inventory UI, cut, objectives are counted, not shown as inventory grid.
Cutscene for every level, cut, one Timeline for MissionComplete only.
Demo video, cut. Viva uses live demo only, no recorded video required.

### End Goal
A polished, mobile-ready 3D stealth game featuring:
Full multi-scene flow (MainMenu, Main, Level2 Lite, GameOver, MissionComplete, PauseMenu)
Dark museum with URP lighting, two Shader Graph emissive materials, post-processing
Third-person sneaking player with Mixamo animations and footsteps audio
FSM-driven guards with vision cones and chase behavior
Rotating security cameras as additional detection threat
Working doors, objectives, exit, mobile controls
Detection meter, objective counter, pause menu, mission screens
Timeline-driven mission-complete cutscene with Cinemachine
Ambient audio, footsteps, alarm, UI clicks
Android APK
Full viva readiness with scene architecture diagram, FSM diagram, and equal individual contribution - equal manual work, not script count, 7 scripts each AI written

## Troubleshooting Reference
| Symptom | Cause | Fix |
| :--- | :--- | :--- |
| Push rejected | Local behind remote | git pull --rebase origin main then git push origin main |
| Upstream gone after branch deleted | Local main still points to deleted branch | git branch --set-upstream-to=origin/main main |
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
| Duplicate GameManager after Play twice | Fast Enter Play Mode | Add duplicate guard in Awake, destroy new one. Fast Enter Play Mode does not reset statics. Also remove duplicate GameManager from Main in Phase 2. Done. |
| HUD invisible | UIDocument or PanelSettings missing | Check PanelSettings has default theme, check UIDocument Source Asset is HUD.uxml in Assets/Scripts/UI, check Z-order, check GameObject is active. Latest HUD is Canvas, check Canvas is active. |
| Guard sees through walls | Obstacle mask or collider missing | Check obstacleMask includes Environment, check raycast uses obstacleMask, check walls have colliders. |
| Suspicion never decays | Decay missing | Check DetectionManager Update calls ReduceSuspicion when no one sees player. |
| Two suspicion values | GuardFSM has own float | GuardFSM must not have its own suspicion float. It must read DetectionManager.Instance.suspicion. |
| Two ObjectiveManagers | Placeholder in World plus full in Player | Delete World placeholder when Hadia version lands, in same integration commit. |
| CameraFollow still in Main | Cinemachine not yet integrated | Hadia delivers Cinemachine, Ghusharib deletes CameraFollow in same commit. Final must have no CameraFollow. |
| Joystick does nothing | Touch flag or wiring missing | Check MobileInput.UseTouch is true on Android, check HUD registers PointerDown and PointerUp, check PlayerController reads MobileInput first. |
| Build fails on Android | Build list or backend wrong | Check Build Profiles has only 0 to 4, check IL2CPP plus ARM64, check Min API 26. |
| Frame rate low on phone | Too many Realtime lights or Bloom high | Reduce Bloom to 0.25, set Realtime lights to 2 max, bake lights, turn off HDR, set MSAA 2x. |
| Player falls at doorway | Floor gap -20 to -40 | Check Floor_Corridor exists at (0, -0.1, -30), Scale (20, 0.2, 20). Check all ProBuilder scales are (1,1,1), not (0,0,0). |
| Player stays short after crouch | Crouch height not restored | Check PlayerController restores CharacterController height to 1.8 on crouch release. |

## Viva Reference - Equal For All 3
Each owner prepares, own work only, equal load:
1. One-page plain-English summary of own 7 scripts.
2. Hadia: No FSM diagram, Maham: FSM diagram, Ghusharib: Scene Flow diagram. Each does 1 diagram.
3. One live modification in own scripts (example: change vision range from 15 to 20 in Inspector).
4. Short answers to:
Why CharacterController instead of Rigidbody?
Why FSM instead of behavior trees?
Why UI Toolkit instead of Canvas in this project?
Why URP instead of Built-in?
Why multi-scene architecture instead of single scene?
Why is PauseMenu loaded additively?
What does Shader Graph do in this project?
What does Timeline do in this project?
What is the difference between GuardVision and SecurityCamera detection?
How does crouching affect detection?
Why Baked lights for mobile?
How does MobileInput bridge work?
Why Cinemachine instead of a custom CameraFollow script? (Mandatory viva question)

Submit own section to Ghusharib by Phase 5 start for merging into VIVA.md. Ghusharib merges, does not write other sections.

Good viva answers:
CharacterController: No physics push, stable on slopes, easy crouch height, no tipping.
FSM: Simple, readable, matches course, easy to debug, enough for 2 guards plus cameras.
URP: Mobile friendly, Volume post-processing, Shader Graph, future proof, Built-in is deprecated.
Multi-scene: Clean loading, additive Pause, separate test scenes, easy Level2.
Baked lights: Static lights baked once, 2 Realtime max, mobile frame rate.
Cinemachine: Built-in damping, collision, Third Person Follow, Timeline integration, no custom camera bugs, industry standard. CameraFollow was only a Phase 1 temporary placeholder.
