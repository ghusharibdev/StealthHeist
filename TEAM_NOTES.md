# Stealth Heist — Team Notes

## Tags (create in Project Settings > Tags and Layers)
Player, Guard, Objective, Key, Door, Exit, Interactable

## Layers (create in Project Settings > Tags and Layers)
Player, Guard, Environment, Interactable

## Shared Systems
- GameManager.Instance — singleton, manages win/lose/pause/restart
- DetectionManager.AddSuspicion(float amount) — call from GuardVision
- PlayerInteraction raycasts on Interactable layer, calls IInteractable.Interact()
- Pickup calls ObjectiveManager.Collect(string id) when collected

## Folder Ownership
- Person A: Assets/Scripts/Player/, Assets/Prefabs/Player/, Assets/Animations/Player/
- Person B: Assets/Scripts/AI/, Assets/Prefabs/Guards/, Assets/Animations/Guards/
- Person C: Assets/Scripts/World/, Assets/Scripts/UI/, Assets/Scenes/, Assets/Materials/, Assets/Audio/
- Integration (you): Main.unity, Prefabs/ root

## Rules
1. Never edit another person's folder.
2. Never open Main.unity unless you're integrating.
3. Pull before starting work. Push before sleeping.
4. Test scenes: PlayerTest.unity, AITest.unity, WorldTest.unity
5. Ask in group chat if you need a file from another folder.

## Weekly Integration
Every Sunday, integration owner pulls all, merges into Main.unity, tests, pushes.