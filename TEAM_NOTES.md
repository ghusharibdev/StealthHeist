```markdown
# Stealth Heist — Team Notes

**Repository:** https://github.com/ghusharibdev/StealthHeist
**Engine:** Unity 6.6 (URP — Universal Render Pipeline)
**Target Platform:** Android (mobile)
**Team Size:** 3 members
**Duration:** 2 weeks (prototype, 25%) → 8 weeks (full game) → 2 weeks (polish + viva prep)

---

## Table of Contents

1. Project Overview
2. Scene Architecture (Multi-Scene)
3. First-Time Setup (Members 2 & 3)
4. Technical Stack
5. URP Setup and Exact Version Information
6. Repository Structure
7. Team Structure
8. Daily Workflow
9. Ground Rules
10. Tags and Layers
11. Shared Contracts
12. Integration Wiring
13. Initialization Order in Main.unity
14. Test Scene Rules
15. Solo Work Rules
16. Weekly Integration Process
17. Communication Model
18. Free Assets Per Member
19. Scripts to Generate with AI Per Member
20. Build Settings Setup
21. Week 1 — Day-by-Day Plan
22. Week 2 — Day-by-Day Plan
23. Month 1 — Weeks 3 to 8
24. Month 2 — Weeks 9 to 12
25. Viva Preparation
26. Troubleshooting

---

## 1. Project Overview

**Stealth Heist** is a third-person 3D mobile stealth game. The player is a thief who must infiltrate a museum at night, avoid patrolling guards, collect three target objectives, unlock the exit, and escape without being caught.

**Core mechanic:** Guards patrol fixed routes. If a guard sees the player through its vision cone and line-of-sight raycast, a global suspicion meter rises. If suspicion reaches 100, the mission fails. The player crouches to move slower and quieter, hides behind obstacles, and uses timing to slip past guards.

**Win condition:** Collect all objectives and reach the exit.
**Lose condition:** Suspicion reaches 100 (caught) or player health reaches 0.

**Why this genre:** Stealth is a natural showcase for finite state machine (FSM) AI — Patrol → Suspicious → Chase → Search → Return — which is a core topic in the course outline (Unit 5). It also demonstrates URP lighting, post-processing, UI Toolkit, Animator, Cinemachine, particles, audio, mobile controls, and multi-scene architecture — the entire course syllabus in one project.

---

## 2. Scene Architecture (Multi-Scene)

The game uses **multi-scene architecture** to demonstrate `SceneManager.LoadScene`, `LoadSceneMode.Additive`, and `UnloadSceneAsync` — all covered in the "What is a Scene" lecture.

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
| `DetectionManager` | Per-scene | Fresh suspicion per level. Reset on scene load. |
| `ObjectiveManager` | Per-scene | Fresh objectives per level. |
| `UIManager` | Per-scene | Each scene has its own UIDocument. |
| Player, Guards, Props | Per-scene | Level-specific layout. |

`GameManager` survives. Everything else resets when a new level loads.

---

## 3. First-Time Setup (Members 2 & 3 — Do This Before Day 1)

You have been added as a collaborator to the repo. You do not yet have the project on your laptop. Follow these steps once.

### Step 1 — Accept the GitHub Invite
Check your email for a GitHub invitation to `ghusharibdev/StealthHeist`. Click **Accept invitation**.

### Step 2 — Install Git and Git LFS
- Download Git from git-scm.com and install it.
- Download Git LFS from git-lfs.com and install it.
- Open terminal and run:
  ```bash
  git lfs install
  ```
- You should see: `Git LFS initialized.`

### Step 3 — Clone the Repository
In terminal:
```bash
cd path/to/where/you/want/the/project
git clone https://github.com/ghusharibdev/StealthHeist.git
cd StealthHeist
git lfs pull
```
The `git lfs pull` command downloads the large binary files (FBX, PNG, etc.). This takes a few minutes.

### Step 4 — Open in Unity Hub
1. Open Unity Hub.
2. Click **Add** → **Add project from disk**.
3. Navigate to the cloned `StealthHeist` folder and select it.
4. Click **Open**.
5. Unity will generate the `Library/` folder — this takes 3–5 minutes on first launch. Do not close Unity during this.

### Step 5 — Verify the Project
Once Unity opens, check the **Project window**:
- `Assets/Scenes/` should contain: `MainMenu.unity`, `Main.unity`, `GameOver.unity`, `MissionComplete.unity`, `PlayerTest.unity`, `AITest.unity`, `WorldTest.unity`.
- `Assets/Scripts/` should contain `Core/`, `World/`, `UI/`, `Player/`, `AI/`.
- `Assets/Animations/` should contain `Player/` and `Guards/`.
- `Assets/Prefabs/` should contain `Player/`, `Guards/`, `Props/`, `Lights/`.
- The Console should have no red errors.

If any scene or folder is missing, run `git pull` from the terminal and let Unity reimport.

### Step 6 — Open Your Test Scene
- **Member 2** → open `PlayerTest.unity`
- **Member 3** → open `AITest.unity`
- Do not open `Main.unity` or any menu scenes.

### Step 7 — Confirm You're Ready
Post in the group chat:
> "[Your name] ready. Test scene open. Starting Day 1."

Then begin your Day 1 tasks from Section 21.

### If Something Goes Wrong
- **"Repository not found"** → your GitHub invite was not accepted. Check email.
- **"git: command not found"** → Git is not installed. Install from git-scm.com.
- **"git-lfs: command not found"** → install Git LFS from git-lfs.com.
- **Unity shows missing scenes** → `git pull` and let Unity reimport.
- **Unity shows pink materials** → URP assets not imported. Wait for Unity to finish compiling (bottom-right spinner).
- **Console shows `TMP Essentials not imported`** → Go to **Window > TextMeshPro > Import TMP Essential Resources** → Import.

---

## 4. Technical Stack

- **Unity 6.6** with **Universal Render Pipeline (URP)** — mobile-optimized rendering, post-processing, baked lighting
- **C# scripts** — generated by AI agents, tested in individual scenes
- **UI Toolkit** (UXML + USS) — detection bar, objective counter, menu screens
- **Cinemachine 3** — third-person camera and detection cutscene
- **CharacterController** — player movement (not Rigidbody; gives precise control)
- **Physics.Raycast / OverlapSphere** — guard vision detection
- **Animator + Mixamo** — free humanoid characters and animations
- **SceneManager** — multi-scene loading (Single + Additive)
- **Git + GitHub with LFS** — version control for large assets
- **Android build** — final deliverable APK

---

## 5. URP Setup and Exact Version Information (For AI and Members)

This project uses **Universal Render Pipeline (URP)** in **Unity 6.6 LTS**, not the Built-in Render Pipeline. All manual Unity steps must follow URP workflows. All AI-generated code and instructions must use Unity 6.6 APIs only.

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
- `com.unity.render-pipelines.universal` — URP core
- `com.unity.inputsystem` — Input System (Active Input Handling = Both)
- `com.unity.cinemachine` — Cinemachine 3.x
- `com.unity.textmeshpro` — bundled as `com.unity.ugui` in Unity 6
- `com.unity.ui` — UI Toolkit runtime
- `com.unity.probuilder` — ProBuilder for level geometry

#### Input System
- Legacy Input Manager is available (`Input.GetAxis`, `Input.GetKey`)
- New Input System package is installed
- **Active Input Handling = Both**
- Scripts use **legacy `Input.GetAxis`** unless a task specifies otherwise

#### Cinemachine
- Version: **Cinemachine 3.x**
- Component: `CinemachineCamera` (renamed from `CinemachineVirtualCamera` in Cinemachine 2)
- `CinemachineBrain` on Main Camera

#### UI Toolkit
- Runtime UI uses **UI Toolkit** with `UIDocument` component
- UXML files in `Assets/UI/`
- USS files for styling
- Each scene has its own UIDocument (UI is per-scene)

#### TextMeshPro
- Bundled into Unity 6 UGUI
- Namespace: `TMPro`
- For UI Toolkit, use `Label` elements, not TextMeshPro

#### Android Build
- Minimum API Level: Android 8.0 (API 26)
- Target API Level: Automatic (highest installed)
- Scripting Backend: IL2CPP
- Target Architectures: ARM64
- Default Orientation: Landscape Left

#### Other Settings
- Active Input Handling: Both
- Color Space: Linear
- Api Compatibility Level: .NET Standard 2.1
- Scripting Backend: IL2CPP for Android
- Managed Stripping Level: Low

### URP-Specific Setup Notes

#### Creating Materials
Do not use the Standard shader. In URP:
1. Right-click in Project window → **Create > Material**
2. Change **Shader** dropdown to **Universal Render Pipeline/Lit**
3. Adjust **Base Map** and **Smoothness** / **Metallic**
4. Save into `Assets/Materials/` (Ghusharib's folder)

#### Adding Lights
1. Right-click in Hierarchy → **Light > Spot Light** (or Point Light)
2. Set **Mode** to **Baked** for static, **Realtime** for moving
3. Adjust Intensity, Range, Spot Angle
4. Dark museum: **Window > Rendering > Lighting > Environment > Environment Lighting > Source = Color**, pick dark grey

#### Post-Processing (URP Volume System)
Do not use the old Post-Processing Stack. URP uses Volumes:
1. Right-click in Hierarchy → **Volume > Global Volume**
2. Click **New** next to Profile → save into `Assets/Settings/`
3. **Add Override** → Bloom, Vignette, Color Adjustments, Depth of Field
4. Adjust intensities in the Inspector

**Add a Global Volume to every scene** (MainMenu, Main, Level2, GameOver, MissionComplete). Volume Profiles don't cross scenes.

#### Lightmap Baking (URP)
1. Static objects: **Contribute GI** checked in Mesh Renderer
2. Lights to be baked: Mode = **Baked**
3. **Window > Rendering > Lighting** → **Generate Lighting**
4. Bakes in 1–5 minutes. Do not close Unity.
5. Lightmaps saved next to the scene file

#### URP Cameras
Main Camera uses **Universal Additional Camera Data** (auto-added). Do not remove.
Cinemachine virtual cameras use **CinemachineCamera** in Cinemachine 3.x.

#### Materials Showing Pink
Fix: Select material → change Shader to **Universal Render Pipeline/Lit** → reassign Base Map texture if needed.

#### Color Space
URP projects default to **Linear**. Do not change.

#### Layers and Culling Masks
Assign correct **LayerMask** fields in the Inspector. AI-generated code often sets a default that doesn't match your layers — always verify.

### AI Assistant Rule

When generating instructions or code for this project:
- Use **Unity 6.6 APIs only**
- For URP: use the **Volume system**, not Post-Processing Stack v2
- For Cinemachine: use **CinemachineCamera**, not CinemachineVirtualCamera
- For input: default to **legacy `Input.GetAxis` / `Input.GetKey`**
- For UI: default to **UI Toolkit** for runtime UI
- For scenes: use `SceneManager.LoadScene` for single mode, `LoadSceneMode.Additive` for overlays
- If unsure about an API, say so and ask the member to check in Unity

---

## 6. Repository Structure

```
StealthHeist/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/          ← Ghusharib (managers, scene controllers)
│   │   ├── World/         ← Ghusharib (doors, pickups)
│   │   ├── UI/            ← Ghusharib (UIManager)
│   │   ├── Player/        ← Member 2
│   │   └── AI/            ← Member 3
│   ├── Prefabs/
│   │   ├── Player/        ← Member 2
│   │   ├── Guards/        ← Member 3
│   │   ├── Props/         ← Member 2
│   │   └── Lights/        ← Member 3
│   ├── Animations/
│   │   ├── Player/        ← Member 2
│   │   └── Guards/        ← Member 3
│   ├── Scenes/
│   │   ├── MainMenu.unity         ← Ghusharib (Build Index 0)
│   │   ├── Main.unity             ← Ghusharib (Build Index 1)
│   │   ├── GameOver.unity         ← Ghusharib (Build Index 2)
│   │   ├── MissionComplete.unity  ← Ghusharib (Build Index 3)
│   │   ├── Level2.unity           ← Ghusharib (Build Index 4, added Week 3)
│   │   ├── PauseMenu.unity        ← Ghusharib (additive, not in build list)
│   │   ├── WorldTest.unity        ← Ghusharib (dev only)
│   │   ├── PlayerTest.unity       ← Member 2 (dev only)
│   │   └── AITest.unity           ← Member 3 (dev only)
│   ├── UI/
│   │   ├── MainMenu.uxml
│   │   ├── HUD.uxml
│   │   ├── PauseMenu.uxml
│   │   ├── GameOver.uxml
│   │   ├── MissionComplete.uxml
│   │   └── styles.uss
│   ├── Materials/         ← Ghusharib
│   ├── Audio/             ← Ghusharib
│   ├── Models/            ← shared (import only, do not rename)
│   └── Settings/          ← URP assets (do not edit)
├── Packages/
├── ProjectSettings/
├── TEAM_NOTES.md
├── .gitignore
└── .gitattributes
```

---

## 7. Team Structure

| Member | Role | Folders Owned | Test Scene |
|--------|------|---------------|------------|
| **Ghusharib** | Core Systems, Scene Controllers, Level Geometry, UI, Integration | `Scripts/Core/`, `Scripts/World/`, `Scripts/UI/`, `Scenes/`, `Materials/`, `Audio/`, `UI/` | `WorldTest.unity` + owns all menu/level scenes |
| **Member 2** | Player Systems, Props, Particles | `Scripts/Player/`, `Prefabs/Player/`, `Animations/Player/`, `Prefabs/Props/` | `PlayerTest.unity` |
| **Member 3** | Guard AI, Doors, Lighting | `Scripts/AI/`, `Prefabs/Guards/`, `Animations/Guards/`, `Prefabs/Lights/` | `AITest.unity` |

---

## 8. Daily Workflow

**Morning:**
```bash
cd path/to/StealthHeist
git pull
```

**During session:**
- Open Unity → open only your own test scene
- Work on your assigned day's tasks
- Test in Play mode before committing

**Evening:**
```bash
git add .
git commit -m "Day N: short description of work"
git push
```

**Commit message format:**
- `Player: add crouch movement with Shift key`
- `GuardAI: fix vision cone raycast ignoring walls`
- `Core: add GameManager scene loading methods`
- `UI: add MainMenu UXML layout`

Never use generic messages like `update`, `fix`, `changes`.

**Every Sunday:** Ghusharib integrates into `Main.unity` and tests the full scene flow. Push your work before Sunday night.

---

## 9. Ground Rules

1. Work only in your assigned folder and test scene.
2. Do not open or edit `Main.unity`, `MainMenu.unity`, `GameOver.unity`, `MissionComplete.unity`, `PauseMenu.unity`, or `Level2.unity` unless you are Ghusharib.
3. Do not modify another member's folder.
4. Do not modify `.gitignore`, `.gitattributes`, `TEAM_NOTES.md`, or `ProjectSettings/`.
5. All AI-generated code must be tested in your own scene before pushing.
6. Cross-member calls are wired at integration via UnityEvents.
7. Each member imports Mixamo FBX files into their own folder.
8. All scene placement (props, lights, particles) happens at integration by Ghusharib.
9. If a script has a bug, fix it yourself in your own test scene.
10. Member 2 and Member 3 may talk directly if needed, but the contracts in Section 11 are fixed.

---

## 10. Tags and Layers

**Tags** (Edit > Project Settings > Tags and Layers):
`Player`, `Guard`, `Interactable`, `Objective`, `Exit`

**Layers** (User Layer 6–9):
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

During solo work, reference these only via UnityEvents or null-checked singletons.

---

## 12. Integration Wiring (Ghusharib, every Sunday)

| Source | Event | Target | Method |
|--------|-------|--------|--------|
| Player | OnPlayerCaught | GameManager | OnPlayerCaught |
| Player | OnInteracted | DoorController | Interact |
| Guard | OnPlayerDetected | DetectionManager | AddSuspicion |
| Pickup | OnCollected | ObjectiveManager | Collect |
| DetectionManager | OnSuspicionChanged | UIManager | UpdateDetectionBar |
| ObjectiveManager | OnAllCollected | GameManager | OnMissionComplete |

Menu scene buttons wire to their scene's controller scripts (`MainMenuController`, `GameOverController`, `MissionCompleteController`, `PauseMenuController`). These controllers call `GameManager` methods.

---

## 13. Initialization Order in Main.unity

Place GameObjects top to bottom in this order:

1. `GameManager` (only if not using `DontDestroyOnLoad` — otherwise loaded from MainMenu and persists)
2. `DetectionManager`
3. `ObjectiveManager`
4. `UIManager` (with UIDocument)
5. Player prefab
6. Guard prefab(s)
7. Patrol waypoints
8. Level geometry
9. Props
10. Lights
11. Particles
12. Audio sources
13. Global Volume (post-processing)

**Recommended:** `GameManager` is created in `MainMenu.unity` with `DontDestroyOnLoad`. It persists across all scenes. Other managers are per-scene.

---

## 14. Test Scene Rules

- `WorldTest.unity` — Ghusharib only. Core managers + level shell.
- `PlayerTest.unity` — Member 2 only. Player prefab + dummy corridor.
- `AITest.unity` — Member 3 only. Guard prefab + 3–4 PatrolWaypoints.

Members may temporarily place each other's prefabs for solo checks, but must remove them before pushing.

---

## 15. Solo Work Rules

**Do not reference another member's script directly in code.**

- Member 2's `PlayerInteraction` uses `IInteractable` interface + UnityEvents. Does not import `DoorController`.
- Member 3's `GuardVision` finds player by tag `Player` and raises `OnPlayerDetected`. Does not import `PlayerHealth`.
- Ghusharib's `GameManager` exposes public methods, receives calls via UnityEvents.

**Null-check singletons:**
```csharp
if (GameManager.Instance != null)
    GameManager.Instance.OnPlayerCaught();
```

---

## 16. Weekly Integration Process (Ghusharib Only)

Every Sunday:

1. `git pull` to fetch everyone's work.
2. Open `Main.unity`.
3. Drag updated Player prefab from `Assets/Prefabs/Player/`.
4. Drag updated Guard prefab from `Assets/Prefabs/Guards/`.
5. Place new props from `Assets/Prefabs/Props/`.
6. Place new lights from `Assets/Prefabs/Lights/`.
7. Wire UnityEvents (Section 12).
8. Bake lightmaps (**Window > Rendering > Lighting > Generate Lighting**).
9. Test full loop in `Main`: sneak → pick objective → open door → reach exit → MissionComplete, or get caught → GameOver.
10. Test full scene flow: MainMenu → Main → PauseMenu → Resume → GameOver → MainMenu.
11. Fix integration bugs.
12. Commit: `git commit -m "Integration: Week N into Main + scene flow"` → push.
13. Notify team in group chat.

---

## 17. Communication Model

| Channel | When | Frequency |
|---------|------|-----------|
| Member 2 ↔ Ghusharib | Core questions, integration help | 1–2 messages/week |
| Member 3 ↔ Ghusharib | Core questions, integration help | 1–2 messages/week |
| Member 2 ↔ Member 3 | Only if contract signature changes | Rare |
| Group chat | Sunday "Main updated" + Monday pulls | Weekly |

Ghusharib is the hub. All cross-member dependencies resolved at integration.

---

## 18. Free Assets Per Member

### Ghusharib

| Asset | Source | Purpose |
|-------|--------|---------|
| Museum Gallery Interior | aiprintgen.com | Level reference geometry |
| POLYGON Starter Pack | Unity Asset Store | Placeholder props |
| Cartoon FX Remaster Free | Unity Asset Store | Alarm sparks |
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

**Download instructions:** Sign in to mixamo.com with a free Adobe account. Download FBX for Unity. Enable "In Place" for all animations.

---

## 19. Scripts to Generate with AI Per Member

### Ghusharib (8 scripts)

**GameManager.cs (updated for multi-scene)**
> "Write a Unity 6 URP C# MonoBehaviour singleton called GameManager with `public static GameManager Instance` and `DontDestroyOnLoad` in Awake. Include methods: `OnPlayerCaught()` (calls `Invoke(nameof(LoadGameOver), 1.5f)`), `OnMissionComplete()` (calls `SceneManager.LoadScene("MissionComplete")`), `LoadMainMenu()` (`LoadScene("MainMenu")`), `LoadLevel(string sceneName)`, `RestartCurrentLevel()`, `PauseGame()` (`Time.timeScale = 0` + `LoadScene("PauseMenu", LoadSceneMode.Additive)`), `ResumeGame()` (`Time.timeScale = 1` + `UnloadSceneAsync("PauseMenu")`). Include public bools `isGamePaused` and `isMissionOver`. Include private method `LoadGameOver()` that loads the GameOver scene."

**UIManager.cs (UI Toolkit)**
> "Write a Unity C# MonoBehaviour called UIManager using UI Toolkit (UIDocument). Include VisualElement references for detection bar, objective counter, and mission status. Query them by name in Start from `rootVisualElement`. Include methods `UpdateDetectionBar(float value)`, `UpdateObjectiveText(int collected, int total)`, `ShowMissionComplete()`, `ShowMissionFailed()`. Null-check the UIDocument to avoid errors in scenes without HUD."

**ObjectiveManager.cs**
> "Write a Unity C# MonoBehaviour called ObjectiveManager with `public List<string> collectedObjectives`, `public int totalObjectives = 3`, and a `Collect(string id)` method that adds to the list, logs progress, and raises `public UnityEvent OnAllCollected` when all objectives are collected."

**DetectionManager.cs**
> "Write a Unity C# singleton MonoBehaviour called DetectionManager with `public static DetectionManager Instance`. Include `public float suspicion` (0-100), `AddSuspicion(float amount)`, `ReduceSuspicion(float amount)` with `Mathf.Clamp`, and `public UnityEvent<float> OnSuspicionChanged`. When suspicion reaches 100, call `GameManager.Instance.OnPlayerCaught()`."

**MainMenuController.cs**
> "Write a Unity 6 URP C# MonoBehaviour called MainMenuController using `UnityEngine.SceneManagement`. Include public method `StartGame()` that calls `SceneManager.LoadScene("Main")`, and `QuitGame()` that calls `Application.Quit()` and `Debug.Log('Game Closed')`."

**GameOverController.cs**
> "Write a Unity 6 URP C# MonoBehaviour called GameOverController. Include public method `RestartGame()` that calls `SceneManager.LoadScene("Main")`, and `GoToMenu()` that calls `SceneManager.LoadScene("MainMenu")`."

**MissionCompleteController.cs**
> "Write a Unity 6 URP C# MonoBehaviour called MissionCompleteController. Include public method `NextLevel()` that calls `SceneManager.LoadScene("Level2")`, `Replay()` that loads `"Main"`, and `GoToMenu()` that loads `"MainMenu"`."

**PauseMenuController.cs**
> "Write a Unity 6 URP C# MonoBehaviour called PauseMenuController. Include `Resume()` that calls `SceneManager.UnloadSceneAsync("PauseMenu")` and sets `Time.timeScale = 1f`, and `QuitToMenu()` that unloads PauseMenu, sets `Time.timeScale = 1f`, and loads `"MainMenu"`."

### Member 2 (5 scripts)

**PlayerController.cs**
> "Write a Unity 6 C# MonoBehaviour called PlayerController for a third-person player. Use `Input.GetAxis("Horizontal")` and `Input.GetAxis("Vertical")`. Include crouch toggle with Left Shift. Use CharacterController. Apply gravity. Public speed variables."

**CameraFollow.cs**
> "Write a Unity C# MonoBehaviour called CameraFollow that smoothly follows a target. Include `public Vector3 offset`, `public float smoothSpeed`, `public float rotationSpeed`. Use `Vector3.Lerp` in LateUpdate."

**PlayerInteraction.cs**
> "Write a Unity C# MonoBehaviour called PlayerInteraction. Raycast forward using `Physics.Raycast` with `public float distance` and `public LayerMask interactableLayer`. On E key press, if hit object implements `IInteractable`, call `Interact()`. Include `public UnityEvent OnInteracted`."

**PlayerAnimation.cs**
> "Write a Unity C# MonoBehaviour called PlayerAnimation that reads CharacterController velocity and sets Animator 'Speed' float and 'IsCrouching' bool."

**PlayerHealth.cs**
> "Write a Unity C# MonoBehaviour called PlayerHealth with `public float health = 100f`. Include `TakeDamage(float amount)` and `OnCaught()`. Include `public UnityEvent OnPlayerCaught`."

### Member 3 (5 scripts)

**GuardFSM.cs**
> "Write a Unity C# MonoBehaviour called GuardFSM implementing an FSM for a stealth guard. States: Patrol, Suspicious, Chase, Search, Return. Each has Enter, Update, Exit. Transitions on `public float suspicionLevel` and `public bool canSeePlayer`. Include `public UnityEvent OnPlayerSpotted`."

**GuardVision.cs**
> "Write a Unity C# MonoBehaviour called GuardVision. Use `Physics.OverlapSphere` with `public float viewRadius`. For each target, calculate angle with `Vector3.Angle`. If within `public float viewAngle / 2`, raycast for line of sight with `public LayerMask obstacleMask`. If player visible, set `public bool canSeePlayer = true` and raise `public UnityEvent OnPlayerDetected`."

**GuardPatrol.cs**
> "Write a Unity C# MonoBehaviour called GuardPatrol with `public Transform[] waypoints`. Move with `Vector3.MoveTowards` at `public float patrolSpeed`. Wait `public float waitTime` at each. Rotate with `Quaternion.Slerp`."

**GuardAnimation.cs**
> "Write a Unity C# MonoBehaviour called GuardAnimation that reads GuardFSM state and drives Animator 'Speed' float and 'IsAlert' bool."

**DoorController.cs**
> "Write a Unity C# MonoBehaviour called DoorController with `public bool isLocked = true`, `public Transform doorPivot`, `public float openAngle = 90f`. Include `Interact()` that rotates doorPivot toward openAngle using `Quaternion.Slerp`. Include `Unlock()` that sets `isLocked = false`."

---

## 20. Build Settings Setup (Ghusharib Only)

1. **File > Build Settings**
2. Add scenes in this exact order:
   - Index 0: `MainMenu.unity`
   - Index 1: `Main.unity`
   - Index 2: `GameOver.unity`
   - Index 3: `MissionComplete.unity`
   - Index 4: `Level2.unity` (added in Week 3)
3. Do **not** add `PauseMenu.unity` — it loads additively at runtime
4. Do **not** add `WorldTest.unity`, `PlayerTest.unity`, `AITest.unity`
5. Switch platform to Android, then build APK

**Note:** `MainMenu` must be index 0 so the game starts there.

---

## 21. Week 1 — Day-by-Day Plan

### Day 1
| Member | Task |
|--------|------|
| Ghusharib | Download Museum Gallery Interior. Build entry corridor + main hall in ProBuilder in `WorldTest.unity`. |
| Member 2 | Sign up at mixamo.com. Download thief character + Idle, Walk, Sneak animations. Import into `Animations/Player/`. |
| Member 3 | Sign up at mixamo.com. Download guard character + Idle, Walk, Run animations. Import into `Animations/Guards/`. |

### Day 2
| Member | Task |
|--------|------|
| Ghusharib | **Create `MainMenu.unity`, `GameOver.unity`, `MissionComplete.unity`, `PauseMenu.unity`** from Basic URP template. Add Canvas + UI Toolkit UIDocument to each. Add **Global Volume** to each scene with Bloom + Vignette. |
| Member 2 | Set up Animator Controller (Idle/Walk/Sneak). Attach to character. |
| Member 3 | Set up Animator Controller (Idle/Walk/Run). Attach to guard. |

### Day 3
| Member | Task |
|--------|------|
| Ghusharib | Write `MainMenuController.cs`, `GameOverController.cs`, `MissionCompleteController.cs`, `PauseMenuController.cs`. Create UXML for menus. Wire buttons. Set up `GameManager` with `DontDestroyOnLoad` in MainMenu scene. |
| Member 2 | Generate `PlayerController.cs` + `CameraFollow.cs`. Test movement in `PlayerTest`. |
| Member 3 | Generate `GuardFSM.cs` + `GuardPatrol.cs`. Test patrol in `AITest`. |

### Day 4
| Member | Task |
|--------|------|
| Ghusharib | Generate `GameManager.cs` (with scene loading) + `UIManager.cs`. Test scene flow: MainMenu → Main → GameOver → MainMenu. |
| Member 2 | Generate `PlayerAnimation.cs` + `PlayerInteraction.cs`. Test. |
| Member 3 | Generate `GuardVision.cs`. Test raycast detection. |

### Day 5
| Member | Task |
|--------|------|
| Ghusharib | Generate `ObjectiveManager.cs` + `DetectionManager.cs`. Set up HUD UXML with detection bar. |
| Member 2 | Generate `PlayerHealth.cs`. Assemble Player prefab → `Prefabs/Player/`. |
| Member 3 | Generate `GuardAnimation.cs` + `DoorController.cs`. Assemble Guard prefab → `Prefabs/Guards/`. |

### Day 6
| Member | Task |
|--------|------|
| Ghusharib | Test all Core scripts. Verify UI Toolkit loads in `WorldTest` and HUD appears in `Main`. Test `P` key loads PauseMenu additively. |
| Member 2 | Create placeholder `InteractableTest.cs` cube in `PlayerTest`. Test interaction. |
| Member 3 | Create `PatrolWaypoint` prefab. Place 3–4 waypoints in `AITest`. Test guard loop. |

### Day 7 — Pre-Integration
| Member | Task |
|--------|------|
| All | Final test in own scene. Push. Post status in group chat: "Done: X. Blocked: Y. Ready for integration." |

---

## 22. Week 2 — Day-by-Day Plan

### Day 8
| Member | Task |
|--------|------|
| Ghusharib | Bug fixes on Core scripts. Test scene flow again after fixes. |
| Member 2 | Bug fixes on Player scripts. |
| Member 3 | Bug fixes on Guard scripts. |

### Day 9
| Member | Task |
|--------|------|
| Ghusharib | Assemble `Main.unity` skeleton (geometry + materials + Core managers + HUD). |
| Member 2 | Create particle prefabs: `DustMotes.prefab`, `FootstepFX.prefab`, `AlarmSparks.prefab` → `Prefabs/Props/`. |
| Member 3 | Create light prefabs: `SpotLight_Short.prefab`, `SpotLight_Wide.prefab`, `AlarmLight.prefab` → `Prefabs/Lights/`. |

### Day 10 — Integration Day
| Member | Task |
|--------|------|
| Ghusharib | Drag Player + Guard prefabs into `Main`. Place waypoints. Wire UnityEvents. **Test full scene flow: MainMenu → Main → get caught → GameOver → Restart → Main → Mission Complete → Mission Complete scene → Next Level button.** |
| Member 2 | Support integration. Test Player in `Main`. Fix bugs. |
| Member 3 | Support integration. Test Guard in `Main`. Fix bugs. |

### Day 11
| Member | Task |
|--------|------|
| Ghusharib | Fix reference bugs. Re-bake lightmaps in `Main`. Test pause menu again. |
| Member 2 | Fix Player bugs in `Main`. Test interaction with doors. |
| Member 3 | Fix Guard bugs in `Main`. Test detection and chase. |

### Day 12
| Member | Task |
|--------|------|
| Ghusharib | Polish menu UXML (fonts, buttons, layout). Test all menu buttons. |
| Member 2 | Add Cinemachine camera on detection. |
| Member 3 | Add second guard with different patrol route. |

### Day 13
| Member | Task |
|--------|------|
| Ghusharib | Audio integration (ambient, footsteps, alarm, UI clicks). Place particle prefabs. Test audio in all scenes. |
| Member 2 | Polish prop placement. |
| Member 3 | Polish lighting. Re-bake lightmaps. |

### Day 14 — Final Push
| Member | Task |
|--------|------|
| Ghusharib | Record 30-second demo showing scene flow. Final push. |
| Member 2 | Final push. |
| Member 3 | Final push. |

**End of Week 2:** Vertical slice — full scene flow (MainMenu → Main → PauseMenu → GameOver → MainMenu → MissionComplete), dark museum level, sneaking player, patrolling guard with vision, working doors, HUD, win/fail screens.

---

## 23. Month 1 — Weeks 3 to 8

| Week | Ghusharib | Member 2 | Member 3 |
|------|-----------|----------|----------|
| 3 | **Create `Level2.unity`** (vault expansion). Add to Build Settings index 4. Reuse Player, Guard, HUD, Global Volume. | Distraction throw ability + Cinemachine setup | Second guard with different patrol route |
| 4 | Pause menu polish + main menu polish | Mobile touch joystick | Guard hearing with SoundAlert |
| 5 | Save checkpoint system (PlayerPrefs) | Animation blend trees | Lighting tuning + security cameras |
| 6 | Post-processing tuning across scenes | Prop variety + more particles | Bake lightmaps in Level2 |
| 7 | Art pass with new imported assets | Clean up prefabs, material optimization | Guard difficulty tuning |
| 8 | Performance (LOD, occlusion culling, baked lights) | Final animation polish | Final AI polish |
| 9 | Final build v1.0 (APK) | Android testing | Android testing |

---

## 24. Month 2 — Weeks 10 to 12

| Week | Focus |
|------|-------|
| 10 | Bug fixing, playtesting on real devices, scene flow edge cases |
| 11 | Viva documentation, one-page script summaries, FSM diagram, scene flow diagram |
| 12 | Practice live code changes, dry-run viva, final submission |

---

## 25. Viva Preparation

Each member prepares:

1. One-page plain-English summary of all 18 core scripts.
2. Hand-drawn Guard FSM diagram with labeled transitions.
3. Hand-drawn Scene Flow diagram (MainMenu → Main → PauseMenu / GameOver / MissionComplete → Level2).
4. One live modification per script (e.g., "change vision range from 10 to 15 in Inspector").
5. Short answers to:
   - Why CharacterController instead of Rigidbody?
   - Why FSM instead of behavior trees?
   - Why UI Toolkit instead of Canvas?
   - Why URP instead of Built-in?
   - Why multi-scene architecture instead of single scene?
   - Why is `PauseMenu` loaded additively instead of via `LoadScene`?

Submit to Ghusharib by Week 11 for compilation into `VIVA.md`.

---

## 26. Troubleshooting

- **"Push rejected"** → `git pull --rebase` then `git push`
- **"File too large"** → notify Ghusharib. LFS tracking may need updating.
- **"Merge conflict in .unity"** → notify Ghusharib. Do not resolve scene conflicts yourself.
- **"Missing script reference in Main"** → check script is pushed and compiled. Ping owner in group chat.
- **"NullReferenceException on singleton"** → add null check: `if (Instance != null)`.
- **"Scene not in Build Settings"** → notify Ghusharib. Scene must be added with correct index.
- **"PauseMenu doesn't load"** → check `PauseMenu.unity` exists in `Assets/Scenes/` and `LoadSceneMode.Additive` is used.
- **"Time doesn't resume after pause"** → check `Resume()` sets `Time.timeScale = 1f`.
- **"UI missing after scene load"** → each scene needs its own UIDocument. UI is per-scene, not global.
- **"Player position resets on level change"** → expected; each level scene has its own player spawn.

---

## End Goal

A polished, mobile-ready 3D stealth game with:

- Full multi-scene flow (MainMenu, Main, Level2, GameOver, MissionComplete, PauseMenu)
- Dark museum level with URP lighting and post-processing
- Sneaking third-person player with animations
- FSM-driven guards with vision cones and chase behavior
- Working doors, objectives, and exit
- Detection meter, objective counter, pause menu, mission screens
- Ambient audio, footsteps, alarm
- Android APK
- Full viva readiness with scene architecture diagram
```

---

## What Changed From Previous Version

1. **Added Section 2 — Scene Architecture** with full diagram and persistence strategy
2. **Added `MainMenu`, `GameOver`, `MissionComplete`, `PauseMenu`, `Level2` scenes** to repo structure and Build Settings
3. **Added 4 new scripts** to Ghusharib: `MainMenuController`, `GameOverController`, `MissionCompleteController`, `PauseMenuController`
4. **Updated `GameManager` prompt** to include `LoadMainMenu`, `LoadLevel`, `RestartCurrentLevel`, pause handling
5. **Updated `DetectionManager` prompt** to auto-trigger `GameManager.OnPlayerCaught()` at 100 suspicion
6. **Updated Day 2 (Week 1)** — Ghusharib creates all menu scenes
7. **Updated Day 10 (Week 2)** — Integration now tests full scene flow
8. **Updated Month 1 Week 3** — Ghusharib creates `Level2.unity`
9. **Added Section 20 — Build Settings Setup** with exact scene indices
10. **Added viva questions** on scene architecture
11. **Added troubleshooting** for scene-related issues
12. **Added UI Toolkit note** — each scene needs its own UIDocument

**Effect on workload:** Ghusharib +6 hours total across 3 weeks (absorbed). Member 2 and Member 3 unchanged.

**Effect on impressiveness:** Now fully demonstrates multi-scene architecture from the course outline, additive loading for pause, and sequential level progression. Viva-ready.
