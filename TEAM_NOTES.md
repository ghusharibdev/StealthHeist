```markdown
# Stealth Heist — Team Notes

**Repository:** https://github.com/ghusharibdev/StealthHeist
**Engine:** Unity 6.6 (URP — Universal Render Pipeline)
**Target Platform:** Android (mobile)
**Team Size:** 3 members
**Duration:** 2 weeks (prototype, 25%) → 8 weeks (full game) → 2 weeks (polish + viva prep)

---

## For AI Assistants Reading This File

**Ask the member first:**
1. Which member are you? (Ghusharib / Member 2 / Member 3)
2. What day are you on? (Day 1–14 or Week 3–12)

**Then focus only on their sections:**
- Section 7 — Team Structure (their row)
- Section 18 — Free Assets (their column)
- Section 19 — Scripts (only their scripts)
- Section 21–23 — Day-by-Day (only their tasks)

**Give exact manual Unity UI steps:**
- "Right-click in Hierarchy → 3D Object → Cube"
- "In Inspector, click Add Component → search 'CharacterController'"
- "Open Window > Rendering > Lighting, click Generate Lighting"

**Give steps one at a time.** Wait for the member to confirm before giving the next step.

**Follow Unity 6.6 URP rules:** Volume system, not Post-Processing Stack. CinemachineCamera, not CinemachineVirtualCamera. Legacy `Input.GetAxis`. UI Toolkit for runtime UI.

**Null-check every singleton call.** Use the exact signatures in Section 11.

---

## Table of Contents

1. Project Overview
2. Scene Architecture (Multi-Scene)
3. First-Time Setup (Members 2 & 3)
4. Technical Stack
5. URP Setup and Exact Version Information
6. Repository Structure
7. Team Structure & Equal Work Split
8. Daily & Weekly Rhythm
9. Ground Rules
10. Tags and Layers
11. Shared Contracts
12. Integration Wiring
13. Initialization Order in Main.unity
14. Test Scene Rules
15. Solo Work Rules
16. Integration Checkpoints (Saturday)
17. Communication Model
18. Free Assets Per Member
19. Scripts to Generate with AI Per Member
20. Build Settings Setup
21. Week 1 — Day-by-Day Plan
22. Week 2 — Day-by-Day Plan
23. Month 1 — Weeks 3 to 8
24. Month 2 — Weeks 9 to 12
25. Course Outline Coverage Matrix
26. Viva Preparation
27. Troubleshooting

---

## 1. Project Overview

**Stealth Heist** is a third-person 3D mobile stealth game. The player is a thief who must infiltrate a museum at night, avoid patrolling guards, collect three target objectives, unlock the exit, and escape without being caught.

**Core mechanic:** Guards patrol fixed routes. If a guard sees the player through its vision cone and line-of-sight raycast, a global suspicion meter rises. If suspicion reaches 100, the mission fails. The player crouches to move slower and quieter, hides behind obstacles, and uses timing to slip past guards.

**Win condition:** Collect all objectives and reach the exit.
**Lose condition:** Suspicion reaches 100 (caught) or player health reaches 0.

**Why this genre:** Stealth is a natural showcase for finite state machine (FSM) AI — Patrol → Suspicious → Chase → Search → Return — which is a core topic in the course outline (Unit 5). It also demonstrates URP lighting, Shader Graph, post-processing, UI Toolkit, Animator, Cinemachine, Timeline, particles, audio, mobile controls, and multi-scene architecture — the entire course syllabus in one project.

---

## 2. Scene Architecture (Multi-Scene)

The game uses **multi-scene architecture** to demonstrate `SceneManager.LoadScene`, `LoadSceneMode.Additive`, and `UnloadSceneAsync`.

### Scene List

| Scene | Type | Purpose | Build Index |
|-------|------|---------|-------------|
| `MainMenu.unity` | Menu | Start Game, Quit | 0 |
| `Main.unity` | Level | Level 1 (museum heist) | 1 |
| `GameOver.unity` | Menu | Mission Failed — Restart, Menu | 2 |
| `MissionComplete.unity` | Menu | Mission Complete — Next Level, Replay, Menu | 3 |
| `Level2.unity` | Level | Level 2 (vault expansion) — added in Week 3 | 4 |
| `PauseMenu.unity` | Overlay | Loaded additively during gameplay | not in build list |

Test scenes (`WorldTest.unity`, `PlayerTest.unity`, `AITest.unity`) are **dev-only** and never added to Build Settings.

### Scene Flow

```
MainMenu ──[Start]──> Main (Level 1)
              │              │
              │              ├─[P key]──> PauseMenu (additive)
              │              │              ├─[Resume]──> unload, back to Level 1
              │              │              └─[Quit]──> MainMenu
              │              │
              │              ├─[Caught]──> GameOver
              │              │              ├─[Restart]──> Main
              │              │              └─[Menu]──> MainMenu
              │              │
              │              └─[All objectives + exit]──> MissionComplete
              │                              ├─[Next]──> Level2
              │                              ├─[Replay]──> Main
              │                              └─[Menu]──> MainMenu
```

### Persistence Strategy

| Manager | Persistence | Notes |
|---------|-------------|-------|
| `GameManager` | `DontDestroyOnLoad` singleton | Survives scene changes. Handles all loading. |
| `DetectionManager` | Per-scene singleton | Fresh suspicion per level. Static Instance set in Awake. Recreated on each level load. |
| `ObjectiveManager` | Per-scene | Fresh objectives per level. |
| `UIManager` | Per-scene | Each scene has its own UIDocument. |
| Player, Guards, Props | Per-scene | Level-specific layout. |

`GameManager` survives. Everything else resets when a new level loads.

---

## 3. First-Time Setup (Members 2 & 3 — Do This Before Day 1)

### Step 1 — Accept the GitHub Invite
Check your email for a GitHub invitation to `ghusharibdev/StealthHeist`. Click **Accept invitation**.

### Step 2 — Install Git and Git LFS
- Download Git from git-scm.com and install it.
- Download Git LFS from git-lfs.com and install it.
- Open terminal and run: `git lfs install`. You should see: `Git LFS initialized.`

### Step 3 — Clone the Repository
```bash
cd path/to/where/you/want/the/project
git clone https://github.com/ghusharibdev/StealthHeist.git
cd StealthHeist
git lfs pull
```

### Step 4 — Open in Unity Hub
1. Open Unity Hub.
2. Click **Add** → **Add project from disk**.
3. Navigate to the cloned `StealthHeist` folder and select it.
4. Click **Open**.
5. Unity generates `Library/` — 3–5 minutes. Do not close Unity during this.

### Step 5 — Verify the Project
Check `Assets/Scenes/`: should contain `MainMenu.unity`, `Main.unity`, `GameOver.unity`, `MissionComplete.unity`, `PauseMenu.unity`, `PlayerTest.unity`, `AITest.unity`, `WorldTest.unity`.

Check `Assets/Scripts/`: should contain `World/`, `UI/`, `Player/`, `AI/`.

Check `Assets/Animations/`: `Player/` and `Guards/`. Check `Assets/Prefabs/`: `Player/` and `Guards/`.

Console should have no red errors.

### Step 6 — Open Your Test Scene
- **Member 2** → open `PlayerTest.unity`
- **Member 3** → open `AITest.unity`
- Do not open `Main.unity` or any menu scenes.

### Step 7 — Confirm You're Ready
Post in group chat: `"[Your name] ready. Test scene open. Starting Day 1."`

### If Something Goes Wrong
- **"Repository not found"** → invite not accepted. Check email.
- **"git-lfs: command not found"** → install Git LFS from git-lfs.com.
- **Unity shows pink materials** → wait for Unity to compile. If persists, material needs URP shader.
- **TMP Essentials not imported** → Window > TextMeshPro > Import TMP Essential Resources.

---

## 4. Technical Stack

- **Unity 6.6** with **Universal Render Pipeline (URP)**
- **C# scripts** — generated by AI agents, tested in individual scenes
- **UI Toolkit** (UXML + USS) — HUD, menu screens
- **Cinemachine 3** — third-person camera and cutscenes
- **Timeline** — mission-complete cinematic
- **Shader Graph** — one custom emissive material
- **CharacterController** — player movement
- **Physics.Raycast / OverlapSphere** — guard vision and interaction
- **Animator + Mixamo** — free humanoid characters and animations
- **SceneManager** — multi-scene loading (Single + Additive)
- **Git + GitHub with LFS** — version control
- **Android build** — final deliverable APK

---

## 5. URP Setup and Exact Version Information (For AI and Members)

This project uses **Universal Render Pipeline (URP)** in **Unity 6.6 LTS**, not the Built-in Render Pipeline.

### Exact Version Information

#### Unity Editor
- **Unity 6.6 LTS** (6000.6.x)
- Target platform: Android (mobile)
- Default project template: **Universal 3D** (URP)

#### Render Pipeline
- **Universal Render Pipeline (URP)** — bundled with Unity 6.6
- Renderer: `Universal Renderer`
- Shaders: `Universal Render Pipeline/Lit`, `Universal Render Pipeline/Unlit`, `Universal Render Pipeline/Simple Lit`
- Color Space: **Linear**

#### Key Packages
- `com.unity.render-pipelines.universal`
- `com.unity.inputsystem` (Active Input Handling = Both)
- `com.unity.cinemachine` (Cinemachine 3.x)
- `com.unity.textmeshpro` (bundled as `com.unity.ugui`)
- `com.unity.ui` (UI Toolkit runtime)
- `com.unity.probuilder`
- `com.unity.shadergraph` (bundled)

#### Input System
- Legacy Input Manager available (`Input.GetAxis`, `Input.GetKey`)
- New Input System installed
- **Active Input Handling = Both**
- Scripts use **legacy `Input.GetAxis`** unless a task specifies otherwise

#### Cinemachine
- Version: **Cinemachine 3.x**
- Component: `CinemachineCamera` (renamed from `CinemachineVirtualCamera` in Cinemachine 2)
- `CinemachineBrain` on Main Camera

#### Timeline
- Bundled with Unity 6.6
- Use **Window > Sequencing > Timeline**
- Works with Cinemachine for cutscenes

#### Shader Graph
- Bundled with Unity 6.6 (URP)
- Right-click in Project → **Create > Shader Graph > URP > Lit Shader Graph**
- Compiles to a URP-compatible material

#### UI Toolkit
- Runtime UI uses **UIDocument** component
- UXML files in `Assets/Scripts/UI/`
- USS files for styling
- Each scene has its own UIDocument

#### Android Build
- Min API: Android 8.0 (API 26)
- Target API: Automatic
- Scripting Backend: IL2CPP
- Architectures: ARM64
- Default Orientation: Landscape Left

#### Other Settings
- Active Input Handling: Both
- Color Space: Linear
- Api Compatibility Level: .NET Standard 2.1
- Managed Stripping Level: Low

### URP-Specific Setup Notes

#### Creating Materials
1. Right-click in Project → **Create > Material**
2. Shader dropdown → **Universal Render Pipeline/Lit**
3. Adjust Base Map, Smoothness, Metallic
4. Save into `Assets/Materials/`

#### Adding Lights
1. Right-click Hierarchy → **Light > Spot Light**
2. Mode: **Baked** for static, **Realtime** for moving
3. Dark museum: Lighting > Environment > Source = Color, pick dark grey

#### Post-Processing (URP Volume System)
1. Right-click Hierarchy → **Volume > Global Volume**
2. Profile → **New** → save into `Assets/Settings/`
3. **Add Override** → Bloom, Vignette, Color Adjustments, Depth of Field
4. Add a Global Volume to every scene

#### Lightmap Baking
1. Static objects: **Contribute GI** checked
2. Lights: Mode = **Baked**
3. **Window > Rendering > Lighting** → **Generate Lighting**
4. Bakes 1–5 minutes. Do not close Unity.

#### Materials Showing Pink
Select material → Shader → **Universal Render Pipeline/Lit**.

---

## 6. Repository Structure

```
StealthHeist/
├── Assets/
│   ├── Scripts/
│   │   ├── World/         ← Ghusharib (GameManager)
│   │   ├── UI/            ← Ghusharib (UIManager, menu controllers, UXML, USS)
│   │   ├── Player/        ← Member 2 (player scripts + ObjectiveManager)
│   │   └── AI/            ← Member 3 (guard scripts + DoorController + DetectionManager)
│   ├── Prefabs/
│   │   ├── Player/        ← Member 2 (player prefab, props, particles)
│   │   └── Guards/        ← Member 3 (guard prefab, light prefabs)
│   ├── Animations/
│   │   ├── Player/        ← Member 2
│   │   └── Guards/        ← Member 3
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Main.unity
│   │   ├── GameOver.unity
│   │   ├── MissionComplete.unity
│   │   ├── Level2.unity           (Week 3)
│   │   ├── PauseMenu.unity        (additive)
│   │   ├── WorldTest.unity
│   │   ├── PlayerTest.unity
│   │   └── AITest.unity
│   ├── Materials/         ← Ghusharib
│   ├── Audio/             ← Ghusharib
│   ├── Models/            ← shared
│   └── Settings/          ← URP assets (do not edit)
├── Packages/
├── ProjectSettings/
├── TEAM_NOTES.md
├── .gitignore
└── .gitattributes
```

---

## 7. Team Structure & Equal Work Split

### Script Split — 6 / 6 / 6 (Equal)

| Member | Scripts Owned | Count |
|--------|---------------|-------|
| **Ghusharib** | GameManager, UIManager, MainMenuController, GameOverController, MissionCompleteController, PauseMenuController | **6** |
| **Member 2** | PlayerController, CameraFollow, PlayerInteraction, PlayerAnimation, PlayerHealth, ObjectiveManager | **6** |
| **Member 3** | GuardFSM, GuardVision, GuardPatrol, GuardAnimation, DoorController, DetectionManager | **6** |

### Manual Work Split — Equal Total Load

| Member | Manual Responsibilities | Weight |
|--------|------------------------|--------|
| **Ghusharib** | Level geometry (ProBuilder), URP materials, UI Toolkit documents (5 UXML), audio integration, particle placement, lightmap baking, Shader Graph material, builds, integration, scene flow testing | **Heavy** (offset by 6 shorter scripts) |
| **Member 2** | Mixamo character + animations, Animator Controller, Player prefab, prop placement, particle prefabs, Cinemachine setup, Timeline cutscene | **Medium** |
| **Member 3** | Mixamo guard + animations, Animator Controller, Guard prefab, PatrolWaypoint prefab, light placement, lightmap contribute settings, security camera placement, SoundAlert addition | **Medium** |

### Full Role Summary

| Member | Role | Folders Owned | Test Scene |
|--------|------|---------------|------------|
| **Ghusharib** | Core Managers, UI, Level, Integration | `Scripts/World/`, `Scripts/UI/`, `Scenes/`, `Materials/`, `Audio/` | `WorldTest.unity` + all menu/level scenes |
| **Member 2** | Player Systems, Props, Particles, Cinematic | `Scripts/Player/`, `Prefabs/Player/`, `Animations/Player/` | `PlayerTest.unity` |
| **Member 3** | Guard AI, Doors, Detection, Lighting | `Scripts/AI/`, `Prefabs/Guards/`, `Animations/Guards/` | `AITest.unity` |

---

## 8. Daily & Weekly Rhythm

### Daily (Mon–Fri)

**Morning:**
```bash
cd path/to/StealthHeist
git pull
```

**Session:** Open Unity → own test scene → work on Day N task → test in Play mode.

**Evening:**
```bash
git add .
git commit -m "Day N: short description"
git push
```

**Commit format:**
- `Player: add crouch movement`
- `GuardAI: fix vision raycast`
- `World: add GameManager scene loading`
- `UI: add MainMenu UXML`

### Saturday — Integration Checkpoint

- **Ghusharib** pulls everyone's work, merges into `Main.unity`, wires UnityEvents, tests, pushes.
- **Members 2 & 3** support on standby via chat, fix bugs in their own scenes if Ghusharib reports issues.

### Sunday — Bug Fix Day

- Each member fixes bugs found during Saturday integration.
- Push before Sunday night.
- No new features on Sunday — only fixes.

### Weekly Rhythm Summary

| Day | Focus |
|-----|-------|
| Mon–Fri | Solo development in own test scene |
| Sat | Integration checkpoint (Ghusharib merges, tests, pushes) |
| Sun | Bug fixes only |

---

## 9. Ground Rules

1. Work only in your own folder and test scene.
2. Do not open or edit `Main.unity` or menu scenes unless you are Ghusharib.
3. Do not modify another member's folder.
4. Do not modify `.gitignore`, `.gitattributes`, `TEAM_NOTES.md`, or `ProjectSettings/`.
5. All AI-generated code must be tested in your own scene before pushing.
6. Cross-member calls are wired at integration via UnityEvents.
7. Each member imports Mixamo FBX files into their own folder.
8. All scene placement (props, lights, particles) happens at integration by Ghusharib.
9. If a script has a bug, fix it yourself in your own test scene.
10. Member 2 and Member 3 may talk directly, but contracts in Section 11 are fixed.

---

## 10. Tags and Layers

**Tags:** `Player`, `Guard`, `Interactable`, `Objective`, `Exit`

**Layers (User Layer 6–9):**
- Layer 6: `Player`
- Layer 7: `Guard`
- Layer 8: `Environment`
- Layer 9: `Interactable`

---

## 11. Shared Contracts — Do Not Change Without Notice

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

ObjectiveManager.Instance.Collect(string id)

UIManager.Instance.UpdateDetectionBar(float value)
UIManager.Instance.UpdateObjectiveText(int collected, int total)
UIManager.Instance.ShowMissionComplete()
UIManager.Instance.ShowMissionFailed()

DoorController.Interact()
```

Null-check every singleton call:
```csharp
if (GameManager.Instance != null) GameManager.Instance.OnPlayerCaught();
```

---

## 12. Integration Wiring (Ghusharib, every Saturday)

| Source | Event | Target | Method |
|--------|-------|--------|--------|
| Player | OnPlayerCaught | GameManager | OnPlayerCaught |
| Player | OnInteracted | DoorController | Interact |
| Guard | OnPlayerDetected | DetectionManager | AddSuspicion |
| Pickup | OnCollected | ObjectiveManager | Collect |
| DetectionManager | OnSuspicionChanged | UIManager | UpdateDetectionBar |
| ObjectiveManager | OnAllCollected | GameManager | OnMissionComplete |

Menu buttons wire to scene controllers (`MainMenuController`, `GameOverController`, `MissionCompleteController`, `PauseMenuController`), which call `GameManager`.

---

## 13. Initialization Order in Main.unity

1. `DetectionManager`
2. `ObjectiveManager`
3. `UIManager` (with UIDocument)
4. Player prefab
5. Guard prefab(s)
6. Patrol waypoints
7. Level geometry
8. Props
9. Lights
10. Particles
11. Audio sources
12. Global Volume (post-processing)

**Note:** `GameManager` is created in `MainMenu.unity` with `DontDestroyOnLoad` and persists across all scenes. It does NOT appear in `Main.unity`.

---

## 14. Test Scene Rules

- `WorldTest.unity` — Ghusharib only. Level shell + UIManager.
- `PlayerTest.unity` — Member 2 only. Player prefab + dummy corridor + dummy Interactable cube.
- `AITest.unity` — Member 3 only. Guard prefab + 3–4 PatrolWaypoints + dummy player capsule.

Members may temporarily place each other's prefabs for solo checks but must remove before pushing.

---

## 15. Solo Work Rules

**Do not import another member's script in code.**

- Member 2's `PlayerInteraction` uses `IInteractable` interface. Does not import `DoorController`.
- Member 3's `GuardVision` finds player by tag `Player`. Does not import `PlayerHealth`.
- Ghusharib's `GameManager` receives calls via UnityEvents. Does not import Player/Guard/AI scripts.
- Member 3's `DetectionManager` calls `GameManager.Instance.OnPlayerCaught()` — this is a published contract, allowed.

---

## 16. Integration Checkpoints (Saturday)

### First Checkpoint — Week 1, Day 6

- Ghusharib drags Player prefab into `Main.unity`
- Ghusharib drags Guard prefab into `Main.unity`
- Wire Player.OnPlayerCaught → GameManager.OnPlayerCaught
- Wire Guard.OnPlayerDetected → DetectionManager.AddSuspicion
- Test: Player moves, Guard patrols, suspicion rises
- Report bugs in group chat
- Members fix bugs Sunday

### Second Checkpoint — Week 2, Day 10 (mid-week)

- Full vertical slice assembly
- Add doors, pickups, objectives
- Test full loop: sneak → collect → open door → reach exit
- Test caught flow: get spotted → suspicion 100 → GameOver scene
- Report bugs
- Members fix

### Third Checkpoint — Week 2, Day 13

- Full scene flow test: MainMenu → Main → PauseMenu → GameOver → MainMenu → MissionComplete
- Polish pass
- Audio and particles integrated
- Record demo video

### Weekly After Week 2

Every Saturday — same process. Ghusharib integrates, pushes, notifies. Members fix on Sunday.

---

## 17. Communication Model

| Channel | When | Frequency |
|---------|------|-----------|
| Member 2 ↔ Ghusharib | Core questions, integration help | 1–2 messages/week |
| Member 3 ↔ Ghusharib | Core questions, integration help | 1–2 messages/week |
| Member 2 ↔ Member 3 | Only if contract signatures change | Rare |
| Group chat | Saturday integration + Sunday fixes | 2 messages/week |

Ghusharib is the hub. All cross-member dependencies resolved at integration.

---

## 18. Free Assets Per Member

### Ghusharib

| Asset | Source | Purpose |
|-------|--------|---------|
| Museum Gallery Interior | aiprintgen.com | Level geometry |
| POLYGON Starter Pack | Unity Asset Store | Placeholder props |
| Cartoon FX Remaster Free | Unity Asset Store | Alarm sparks, dust |
| Freesound.org | freesound.org | Ambient, alarm, footsteps, UI clicks |
| Kenney UI Pack | kenney.nl | Menu button images |

### Member 2

| Asset | Source | Purpose |
|-------|--------|---------|
| Mixamo — Thief/Assassin character | mixamo.com | Player model |
| Mixamo — Idle, Walking, Sneaking, Running, Picking Up | mixamo.com | Player animations |
| Office Pack - Free | Unity Asset Store | Furniture |
| DOLLHOUSE - FREE | Unity Asset Store | Modular interiors |
| Cartoon FX Remaster Free | Unity Asset Store | Dust, footstep FX |
| Particle Pack | Unity Asset Store | Atmospheric particles |

### Member 3

| Asset | Source | Purpose |
|-------|--------|---------|
| Mixamo — Guard character | mixamo.com | Guard model |
| Mixamo — Idle, Walking, Running, Searching, Alert | mixamo.com | Guard animations |
| Surveillance Camera (free) | Unity Asset Store | Camera props |
| POLYGON Starter Pack | Unity Asset Store | Security props |

**Mixamo download:** Sign in with free Adobe account. Download FBX for Unity. Enable "In Place" for animations.

---

## 19. Scripts to Generate with AI Per Member

### Ghusharib (6 scripts)

**GameManager.cs** — `Scripts/World/`
> "Write a Unity 6 URP C# MonoBehaviour singleton called GameManager with `public static GameManager Instance` and `DontDestroyOnLoad` in Awake. Include methods: `OnPlayerCaught()` (calls `Invoke(nameof(LoadGameOver), 1.5f)`), `OnMissionComplete()` (calls `SceneManager.LoadScene("MissionComplete")`), `LoadMainMenu()`, `LoadLevel(string sceneName)`, `RestartCurrentLevel()`, `PauseGame()` (`Time.timeScale = 0` + `LoadScene("PauseMenu", LoadSceneMode.Additive)`), `ResumeGame()` (`Time.timeScale = 1` + `UnloadSceneAsync("PauseMenu")`). Include public bools `isGamePaused` and `isMissionOver`. Include private `LoadGameOver()`."

**UIManager.cs** — `Scripts/UI/`
> "Write a Unity C# MonoBehaviour called UIManager using UI Toolkit (UIDocument). Include VisualElement references for detection bar, objective counter, and mission status. Query them by name in Start from `rootVisualElement`. Include methods `UpdateDetectionBar(float value)`, `UpdateObjectiveText(int collected, int total)`, `ShowMissionComplete()`, `ShowMissionFailed()`. Null-check the UIDocument to avoid errors in scenes without HUD."

**MainMenuController.cs** — `Scripts/UI/`
> "Write a Unity 6 URP C# MonoBehaviour called MainMenuController. Include `StartGame()` that calls `SceneManager.LoadScene('Main')`, and `QuitGame()` that calls `Application.Quit()` and `Debug.Log('Game Closed')`."

**GameOverController.cs** — `Scripts/UI/`
> "Write a Unity 6 URP C# MonoBehaviour called GameOverController. Include `RestartGame()` that loads `'Main'`, and `GoToMenu()` that loads `'MainMenu'`."

**MissionCompleteController.cs** — `Scripts/UI/`
> "Write a Unity 6 URP C# MonoBehaviour called MissionCompleteController. Include `NextLevel()` that loads `'Level2'`, `Replay()` that loads `'Main'`, and `GoToMenu()` that loads `'MainMenu'`."

**PauseMenuController.cs** — `Scripts/UI/`
> "Write a Unity 6 URP C# MonoBehaviour called PauseMenuController. Include `Resume()` that calls `SceneManager.UnloadSceneAsync('PauseMenu')` and sets `Time.timeScale = 1f`, and `QuitToMenu()` that unloads PauseMenu, sets `Time.timeScale = 1f`, and loads `'MainMenu'`."

### Member 2 (6 scripts) — all in `Scripts/Player/`

**PlayerController.cs**
> "Write a Unity 6 C# MonoBehaviour called PlayerController for a third-person player. Use `Input.GetAxis('Horizontal')` and `Input.GetAxis('Vertical')`. Include crouch toggle with Left Shift. Use CharacterController. Apply gravity. Public speed variables: walkSpeed = 3f, sneakSpeed = 1.5f."

**CameraFollow.cs**
> "Write a Unity C# MonoBehaviour called CameraFollow. Include `public Vector3 offset = new Vector3(0, 2.5f, -4.5f)`, `public float smoothSpeed = 8f`, `public float rotationSpeed = 120f`. Use `Vector3.Lerp` in LateUpdate."

**PlayerInteraction.cs**
> "Write a Unity C# MonoBehaviour called PlayerInteraction. Raycast forward using `Physics.Raycast` with `public float distance = 2.5f` and `public LayerMask interactableLayer`. On E key, if hit object implements `IInteractable`, call `Interact()`. Include `public UnityEvent OnInteracted`."

**PlayerAnimation.cs**
> "Write a Unity C# MonoBehaviour called PlayerAnimation. Read CharacterController velocity and set Animator 'Speed' float and 'IsCrouching' bool. Include `public float dampTime = 0.1f`."

**PlayerHealth.cs**
> "Write a Unity C# MonoBehaviour called PlayerHealth with `public float health = 100f`. Include `TakeDamage(float amount)` and `OnCaught()`. Include `public UnityEvent OnPlayerCaught`."

**ObjectiveManager.cs**
> "Write a Unity C# MonoBehaviour called ObjectiveManager with `public List<string> collectedObjectives`, `public int totalObjectives = 3`, and a `Collect(string id)` method that adds to the list, logs progress, and raises `public UnityEvent OnAllCollected` when all objectives collected."

### Member 3 (6 scripts) — all in `Scripts/AI/`

**GuardFSM.cs**
> "Write a Unity C# MonoBehaviour called GuardFSM implementing an FSM for a stealth guard. States: Patrol, Suspicious, Chase, Search, Return. Each has Enter, Update, Exit. Transitions on `public float suspicionLevel` and `public bool canSeePlayer`. Threshold 50 for Chase. Include `public UnityEvent OnPlayerSpotted`."

**GuardVision.cs**
> "Write a Unity C# MonoBehaviour called GuardVision. Use `Physics.OverlapSphere` with `public float viewRadius = 15f`. For each target, calculate angle with `Vector3.Angle`. If within `public float viewAngle = 60f / 2`, raycast for line of sight with `public LayerMask obstacleMask`. If player visible, set `public bool canSeePlayer = true` and raise `public UnityEvent OnPlayerDetected`."

**GuardPatrol.cs**
> "Write a Unity C# MonoBehaviour called GuardPatrol with `public Transform[] waypoints`, `public float patrolSpeed = 2f`, `public float waitTime = 2f`. Move with `Vector3.MoveTowards`. Rotate with `Quaternion.Slerp`."

**GuardAnimation.cs**
> "Write a Unity C# MonoBehaviour called GuardAnimation that reads GuardFSM state and drives Animator 'Speed' float and 'IsAlert' bool."

**DoorController.cs**
> "Write a Unity C# MonoBehaviour called DoorController with `public bool isLocked = true`, `public Transform doorPivot`, `public float openAngle = 90f`. Include `Interact()` that rotates doorPivot using `Quaternion.Slerp`. Include `Unlock()`."

**DetectionManager.cs**
> "Write a Unity C# singleton MonoBehaviour called DetectionManager with `public static DetectionManager Instance`. Include `public float suspicion` (0-100), `AddSuspicion(float amount)`, `ReduceSuspicion(float amount)` with `Mathf.Clamp`, and `public UnityEvent<float> OnSuspicionChanged`. When suspicion reaches 100, call `GameManager.Instance.OnPlayerCaught()` if not null."

---

## 20. Build Settings Setup (Ghusharib Only)

**File > Build Settings** — add scenes in this exact order:

- Index 0: `MainMenu.unity`
- Index 1: `Main.unity`
- Index 2: `GameOver.unity`
- Index 3: `MissionComplete.unity`
- Index 4: `Level2.unity` (added Week 3)

Do NOT add: `PauseMenu.unity`, `WorldTest.unity`, `PlayerTest.unity`, `AITest.unity`.

---

## 21. Week 1 — Day-by-Day Plan

### Day 1 — Monday
| Member | Task |
|--------|------|
| Ghusharib | Download Museum Gallery Interior. Build entry corridor + main hall in ProBuilder in `WorldTest.unity`. Set up URP materials (walls, floors). |
| Member 2 | Sign up at mixamo.com. Download thief character + Idle, Walk, Sneak animations. Import into `Animations/Player/`. |
| Member 3 | Sign up at mixamo.com. Download guard character + Idle, Walk, Run animations. Import into `Animations/Guards/`. |

### Day 2 — Tuesday
| Member | Task |
|--------|------|
| Ghusharib | Set up URP lighting in `WorldTest`. Create Global Volume with Bloom + Vignette. Add second ProBuilder room (vault). |
| Member 2 | Import character mesh → set Rig to Humanoid → Apply. Set up Animator Controller (Idle/Walk/Sneak) with Speed float and IsCrouching bool. |
| Member 3 | Import guard mesh → set Rig to Humanoid → Apply. Set up Animator Controller (Idle/Walk/Run) with Speed float and IsAlert bool. |

### Day 3 — Wednesday
| Member | Task |
|--------|------|
| Ghusharib | Create HUD UXML + USS (detection bar, objective counter). Save in `Scripts/UI/`. |
| Member 2 | Generate `PlayerController.cs` + `CameraFollow.cs`. Attach to character. Test movement in `PlayerTest`. |
| Member 3 | Generate `GuardFSM.cs` + `GuardPatrol.cs`. Attach to guard. Test patrol in `AITest` with 3 waypoints. |

### Day 4 — Thursday
| Member | Task |
|--------|------|
| Ghusharib | Generate `GameManager.cs` + `UIManager.cs`. Set up `DontDestroyOnLoad` in MainMenu scene. Create MainMenu UXML. |
| Member 2 | Generate `PlayerAnimation.cs` + `PlayerInteraction.cs`. Create dummy interactable cube in `PlayerTest`. Test. |
| Member 3 | Generate `GuardVision.cs`. Create dummy player capsule in `AITest`. Test raycast detection. |

### Day 5 — Friday
| Member | Task |
|--------|------|
| Ghusharib | Generate `MainMenuController.cs`, `GameOverController.cs`, `MissionCompleteController.cs`, `PauseMenuController.cs`. Create UXML for GameOver, MissionComplete, PauseMenu. Wire buttons. |
| Member 2 | Generate `PlayerHealth.cs`. Assemble Player prefab → `Prefabs/Player/`. Test in `PlayerTest`. |
| Member 3 | Generate `GuardAnimation.cs` + `DoorController.cs`. Assemble Guard prefab → `Prefabs/Guards/`. Create PatrolWaypoint prefab. |

### Day 6 — Saturday (Integration #1)
| Member | Task |
|--------|------|
| Ghusharib | Pull all work. Open `Main.unity`. Drag Player prefab + Guard prefab in. Place 3 patrol waypoints. Wire Player.OnPlayerCaught → GameManager. Wire Guard.OnPlayerDetected → DetectionManager. Test: player moves, guard patrols, suspicion rises. Push. Notify team. |
| Member 2 | Standby. Test Player in `Main`. Report bugs. |
| Member 3 | Standby. Test Guard in `Main`. Report bugs. |

### Day 7 — Sunday (Bug Fixes)
| Member | Task |
|--------|------|
| Ghusharib | Fix bugs reported from integration. Re-test. |
| Member 2 | Fix Player bugs found in `Main`. |
| Member 3 | Fix Guard bugs found in `Main`. |

**Week 1 Milestone:** Player moves + crouches + interacts, Guard patrols + detects + chases, HUD shows detection bar, all managers initialize correctly.

---

## 22. Week 2 — Day-by-Day Plan

### Day 8 — Monday
| Member | Task |
|--------|------|
| Ghusharib | Generate `ObjectiveManager.cs` + `DetectionManager.cs`. Set up HUD UXML binding. Add door + exit geometry to `WorldTest`. |
| Member 2 | Generate `ObjectiveManager.cs` (in `Scripts/Player/`). Create Pickup prefab. |
| Member 3 | Generate `DetectionManager.cs` (in `Scripts/AI/`). Add second guard. |

**Note:** ObjectiveManager and DetectionManager both get generated Day 8 by their new owners. Ghusharib does not generate them anymore.

### Day 9 — Tuesday
| Member | Task |
|--------|------|
| Ghusharib | Assemble `Main.unity` skeleton: level geometry + materials + HUD + Lighting bake. Add Global Volume. |
| Member 2 | Create particle prefabs: `DustMotes.prefab`, `FootstepFX.prefab` → `Prefabs/Player/`. Create prop prefabs from Office Pack. |
| Member 3 | Create light prefabs: `SpotLight_Short.prefab`, `SpotLight_Wide.prefab` → `Prefabs/Guards/`. Place security camera props. |

### Day 10 — Wednesday (Integration #2 — Mid-Week)
| Member | Task |
|--------|------|
| Ghusharib | Wire UnityEvents: Pickup.OnCollected → ObjectiveManager.Collect, DetectionManager.OnSuspicionChanged → UIManager.UpdateDetectionBar, ObjectiveManager.OnAllCollected → GameManager.OnMissionComplete. Test full loop: sneak → pick key → open door → reach exit. Test caught flow: get spotted → GameOver. Push. |
| Member 2 | Support. Test Player + Pickup + Door interaction in `Main`. Fix bugs. |
| Member 3 | Support. Test Guard detection + chase + door block in `Main`. Fix bugs. |

### Day 11 — Thursday
| Member | Task |
|--------|------|
| Ghusharib | Fix reference bugs. Test pause menu (`P` key → PauseMenu additive). |
| Member 2 | Fix Player bugs. Set up Cinemachine virtual camera on detection. |
| Member 3 | Fix Guard bugs. Add third guard to level. |

### Day 12 — Friday
| Member | Task |
|--------|------|
| Ghusharib | Create Shader Graph material — glowing alarm or exit sign. Apply to level. |
| Member 2 | Set up Timeline cutscene for MissionComplete scene (camera pan + fade). |
| Member 3 | Polish guard patrol routes. Adjust suspicion thresholds. |

### Day 13 — Saturday (Integration #3)
| Member | Task |
|--------|------|
| Ghusharib | Audio integration (ambient, footsteps, alarm, UI clicks). Place particle prefabs in level. Test full scene flow: MainMenu → Main → PauseMenu → Resume → GameOver → MainMenu → MissionComplete. Re-bake lightmaps. Record 30-second demo. Push. |
| Member 2 | Support. Verify Timeline cutscene plays on MissionComplete scene. |
| Member 3 | Support. Verify all guards patrol correctly in final scene. |

### Day 14 — Sunday (Final Week 2 Push)
| Member | Task |
|--------|------|
| Ghusharib | Fix any remaining bugs. Push. Post demo video to group. |
| Member 2 | Final push. |
| Member 3 | Final push. |

**End of Week 2 Milestone:** Full vertical slice — complete scene flow, dark museum with lighting, sneaking player, FSM guards, working doors, HUD, win/fail screens, audio, particles, Shader Graph material, Timeline cutscene.

---

## 23. Month 1 — Weeks 3 to 8

| Week | Ghusharib | Member 2 | Member 3 |
|------|-----------|----------|----------|
| 3 | Create `Level2.unity` (vault expansion). Add to Build Settings. Reuse Player, Guard, HUD. | Distraction throw ability + Cinemachine on detection polish. | Second guard with alternate patrol route. |
| 4 | Pause menu + main menu polish. Add settings (volume slider). | Timeline cutscene for level complete. Mobile touch joystick. | Guard hearing (SoundAlert sensor). |
| 5 | Save checkpoint system (PlayerPrefs). Shader Graph polish — alarm glow effect. | Animation blend trees (walk↔sneak, walk↔run). | Lighting tuning + security camera rotation. |
| 6 | Post-processing tuning across scenes. Add Color Adjustments, DoF. | Prop variety + particle polish. | Bake lightmaps in Level2. |
| 7 | Art pass with new imported assets. Materials cleanup. | Material optimization, prefab cleanup. | Guard difficulty tuning. |
| 8 | Performance: LOD groups, occlusion culling, baked lights. | Final animation polish. | Final AI polish. |
| 9 | Final build v1.0 (APK). | Android testing on device. | Android testing on device. |

---

## 24. Month 2 — Weeks 9 to 12

| Week | Focus |
|------|-------|
| 10 | Bug fixing, playtesting on real devices, scene flow edge cases |
| 11 | Viva documentation, one-page script summaries, FSM diagram, scene flow diagram |
| 12 | Practice live code changes, dry-run viva, final submission |

---

## 25. Course Outline Coverage Matrix

| Unit | Topic | Covered By | Owner |
|------|-------|-----------|-------|
| 1 | Game overview, HUD, difficulty | UI Toolkit, suspicion thresholds | Ghusharib |
| 2 | Scenes, GameObjects, Prefabs, ProBuilder, Importing | Level design, prefab workflow | All |
| 3 | URP, **Shader Graph**, Particles, Lighting, Post-Processing, Sound, UI Toolkit, Animator, Cinemachine, **Timeline** | All polish systems | All |
| 4 | C# scripting, Physics, Health, Win/Lose | Gameplay scripts | All |
| 5 | FSM AI, Sensors, Performance | GuardFSM, GuardVision, SoundAlert | Member 3 |
| 6 | Building the Project | Final APK | Ghusharib |

**Bold** = explicitly added for viva:

- **Shader Graph:** Ghusharib creates one glowing alarm / exit sign material (Day 12)
- **Timeline:** Member 2 creates MissionComplete cutscene with Cinemachine (Day 12)
- **Sensors:** Member 3 adds hearing (SoundAlert) in Week 4

---

## 26. Viva Preparation

Each member prepares:

1. One-page plain-English summary of all 18 scripts.
2. Hand-drawn Guard FSM diagram with labeled transitions.
3. Hand-drawn Scene Flow diagram (MainMenu → Main → PauseMenu / GameOver / MissionComplete → Level2).
4. One live modification per script (e.g., "change vision range from 15 to 20 in Inspector").
5. Short answers to:
   - Why CharacterController instead of Rigidbody?
   - Why FSM instead of behavior trees?
   - Why UI Toolkit instead of Canvas?
   - Why URP instead of Built-in?
   - Why multi-scene architecture instead of single scene?
   - Why is PauseMenu loaded additively?
   - What does Shader Graph do in our project?
   - What does Timeline do in our project?

Submit to Ghusharib by Week 11 for compilation into `VIVA.md`.

---

## 27. Troubleshooting

- **"Push rejected"** → `git pull --rebase` then `git push`
- **"File too large"** → notify Ghusharib. LFS tracking may need updating.
- **"Merge conflict in .unity"** → notify Ghusharib. Do not resolve scene conflicts yourself.
- **"Missing script reference in Main"** → check script pushed and compiled.
- **"NullReferenceException on singleton"** → add null check: `if (Instance != null)`.
- **"Scene not in Build Settings"** → notify Ghusharib.
- **"PauseMenu doesn't load"** → check `PauseMenu.unity` exists and `LoadSceneMode.Additive` is used.
- **"Time doesn't resume after pause"** → check `Resume()` sets `Time.timeScale = 1f`.
- **"UI missing after scene load"** → each scene needs its own UIDocument.
- **"Player position resets on level change"** → expected; each level has its own spawn.
- **"Pink materials after import"** → change shader to Universal Render Pipeline/Lit.

---

## End Goal

A polished, mobile-ready 3D stealth game featuring:

- Full multi-scene flow (MainMenu, Main, Level2, GameOver, MissionComplete, PauseMenu)
- Dark museum with URP lighting, Shader Graph emissive material, post-processing
- Third-person sneaking player with Mixamo animations
- FSM-driven guards with vision cones and chase behavior
- Working doors, objectives, exit, mobile controls
- Detection meter, objective counter, pause menu, mission screens
- Timeline-driven mission-complete cutscene with Cinemachine
- Ambient audio, footsteps, alarm, UI clicks
- Android APK
- Full viva readiness with scene architecture diagram, FSM diagram, and equal individual contribution
```

---

## Summary of Changes From Previous Version

| Change | Reason |
|--------|--------|
| **6 / 6 / 6 script split** | Equal workload |
| ObjectiveManager moved to Member 2 | Tied to player pickups |
| DetectionManager moved to Member 3 | Tied to guard vision |
| **Mid-week integration (Day 10)** | Catch integration bugs earlier |
| **Saturday integration rhythm** | Consistent weekly pattern |
| **Shader Graph** (Day 12, Ghusharib) | Course Unit 3 requirement |
| **Timeline** (Day 12, Member 2) | Course Unit 3 requirement |
| **SoundAlert** (Week 4, Member 3) | Course Unit 5 sensors requirement |
| Course Outline Coverage Matrix (Section 25) | Viva-ready proof of full coverage |
| DetectionManager singleton clarity (Section 2) | Removed ambiguity |
| GameManager removed from Main.unity initialization | Contradiction fixed |

The plan is now: equal work per member, natural course topic integration, mid-week integration checkpoints, consistent weekly rhythm, and a clear path to an impressive final game.
