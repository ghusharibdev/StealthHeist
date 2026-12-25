> Updated 2026-12-25: mobile Sprint now uses one-tap ON/OFF, and the action buttons have a responsive dark/teal layout. Follow [the current mobile UI/voice guide](HADIA_MOBILE_UI_AND_VOICE.md). The hold-to-sprint instructions below describe the earlier version.

# Hadia — Step 5 mobile controls

Both Main and Level2 now have a **Sprint** button above Crouch, inside the
existing HUD Safe Area. It uses `MobileSprintButton` pointer events; no OnClick
Inspector binding is required. The existing joystick, camera zone, and action
buttons keep separate pointer ownership.

## Test on the phone

1. Exit Play Mode and save your work. Wait for Unity to finish compiling.
2. Use your Android development profile's **Patch And Run**.
3. Start a level. Push the left joystick fully and **hold Sprint** with another
   finger. Eve should run. Sprint turns green while held.
4. Release Sprint while keeping the joystick pushed. Eve should walk again.
5. Slide the Sprint finger off the button. Sprint should cancel immediately.
6. Hold Sprint while standing still. Eve should stay still, without running in
   place or creating sprint-hearing suspicion.
7. Crouch and try Sprint. Eve should remain crouched. Crouching cancels a held
   sprint, so stand up and press Sprint again when ready to run.
8. Move with one thumb and orbit with the other. Use a third finger for held
   Sprint if testing movement, orbit, and sprint simultaneously.
9. While moving/running, open Pause. Resume and lift/re-touch the controls: no
   old movement, camera drag, or sprint should restart automatically. Crouch
   should stay toggled if Eve was crouched.
10. Return to the Android home screen while holding movement/Sprint. Reopen the
    game. All held controls should be released; crouch should remain toggled.
11. Get caught, Retry, and change levels. Check that movement and camera work
    again and that sprint is not stuck on.
12. Repeat the main checks in Level2. Verify the buttons remain inside the phone's
    safe area and that Interact and Throw still work while moving.

The joystick has a 10% dead zone to reduce accidental movement. Normal walking
and crouching still use the analog stick's strength. For the full run animation,
push the joystick fully while holding Sprint.

## Inspect in Unity if needed

Open Main or Level2 and expand:

`HUD_Canvas > HUD Safe Area > Mobile Actions > SprintButton`

SprintButton should have an Image, Button, and **Mobile Sprint Button** component,
with a child label reading Sprint. Button OnClick is intentionally empty: sprint
starts on pointer-down and ends on pointer-up or pointer-exit.

The existing mobile controls remain hidden in desktop Play Mode. Use Shift for
desktop sprint testing. The phone exercises the actual touch input path.

## Behavior and ownership

- The button sets `MobileInput.SprintHeld`; PlayerController uses the same sprint
  path as keyboard Shift. The Blend Tree, footsteps, and guard hearing continue
  to use the player's existing movement state.
- Pause and interruption cleanup release pointer owners and transient inputs.
  `ReleaseHeldControls()` preserves the crouch toggle so interruptions do not
  stand Eve up from cover. A new attempt's full reset clears crouch and sprint.
- Buttons reject action requests during pause and after the mission ends.
- Physical-phone results still need to be recorded after the checks above.
