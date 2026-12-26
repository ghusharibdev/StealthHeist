# Hadia - full surrender animation

The imported file is `Assets/Animations/Player/Surrender/MotionSmith_surrender_hands_up_take1.fbx`.
Source: https://cosindra.ai/motionsmith/motions/surrender-hands-up
Hadia downloaded Take 1. The source FBX is unchanged.

## What changed

- The animation imports as Humanoid using its own Manny avatar. Unity retargets
  it to Eve; do not copy Eve's Avatar into this different skeleton's importer.
- All 149 frames (about 4.97 seconds at 30 FPS) are retained, including kneeling.
- Root rotation, height, and horizontal travel are baked into the pose, with
  runtime root motion disabled. Eve's player object stays in place.
- PlayerAnimator has a Surrender state without exit transitions or looping.
  PlayerAnimation blends into it on capture and no longer applies procedural hand IK.
- GameManager waits for the clip length plus 0.35 seconds (about 5.32 seconds)
  before Game Over. Guards and controls stop as before. An unavailable animation
  falls back to standing Idle and the original short delay.
- Both production levels use the shared Eve prefab/controller. No scene wiring
  or animation drag-and-drop is required.

## Check in Unity

1. Exit Play Mode and let Unity finish importing and compiling.
2. Start from MainMenu and let a guard catch Eve in Level 1.
3. Confirm the full hands-up and kneeling motion plays, then Game Over appears.
4. Retry. Eve should start normally with working movement and no retained pose.
5. Repeat while crouching or sprinting, then check capture in Level 2.
6. Build and Run for the Android visual check. Check feet, hands, and floor contact.

The FBX import settings are already configured. No manual Rig or Animator setup is
needed. Leave Loop Time off and keep the full frame range. If Unity shows import
warnings about extra Manny spine/neck bones, inspect the retargeted pose on Eve;
those warnings do not by themselves mean the Humanoid avatar is invalid.

## Validation

Android C# compilation passed with the existing LevelSecurity editor-only field
warning. A separate Unity project using the real Eve model, PlayerAnimator,
imported clip, and PlayerAnimation passed 28 Play Mode checks from standing,
crouching, and locomotion states. Checks cover the full clip, kneeling, held final
pose, stable player position, capture duration, and duplicate capture calls.
Its movement component was a test stub; production gameplay, Game Over navigation,
and Android visual appearance still need the walkthrough above.
