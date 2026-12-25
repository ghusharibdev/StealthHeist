> Icon update: action labels can now be replaced by PNG icons. Follow [mobile icon setup](HADIA_MOBILE_ICONS.md). Text remains only while each icon is missing.

# Hadia - mobile buttons, Sprint toggle, and mission-failed voice

## Already changed in Main and Level2

The action controls now form a compact two-by-two cluster:

| Top row | |
| --- | --- |
| SPRINT | THROW |
| CROUCH | INTERACT |

The buttons use dark panels, teal borders, bright text, press feedback, and a
short second line explaining each action. Sprint and Crouch show their ON/OFF
states. Interact has a stronger teal background. The joystick uses matching colors.

Both scenes already have MobileActionPanel assigned. The cluster anchors inside
the HUD safe area with extra right/bottom space, adapts to available width/height,
and stays above the transparent camera-drag surface. CanvasSafeArea applies on
startup and updates when the display/safe area changes. The HUD scaler now matches
width/height evenly. No button placement or Inspector wiring is required.

## Sprint now works by tapping

1. Stand up and tap Sprint once. It shows **ON - TAP TO WALK**.
2. Move the joystick: Eve sprints. Let go of the joystick: Eve stops, but Sprint
   stays selected for the next movement.
3. Tap Sprint again to return to walking.
4. Crouch cancels Sprint. Stand up before enabling Sprint again; the button
   explains this with **STAND TO SPRINT** while crouched.
5. Pause, capture, focus loss/background, and restarting/changing scenes clear
   Sprint so Eve does not resume running unexpectedly. Re-enable it with one tap.

Desktop Shift controls remain unchanged.

## Both result voices are imported and connected

Hadia added both Kenney Voiceover Pack lines in `Assets/Resources/Audio`:

- `mission_failed.ogg`: plays once when the Game Over screen opens, after capture.
- `mission_completed.ogg`: plays once when Mission Complete opens, with standing
  Eve and the score board. This applies after both levels.

The code uses these exact existing paths; do not rename or move the files.
No AudioSource or Inspector assignment is needed. Both voices use moderate 2D
playback, honor Mute, do not loop, and stop when leaving their screen. The earlier
capture tone remains at the moment Eve is caught; the failed voice follows on the
Game Over screen. Kenney's Voiceover Pack source/credit is recorded in the Audio
folder's README. The pack is CC0: https://kenney.nl/assets/voiceover-pack .

## Phone check

1. Save and allow Unity to finish importing and compiling.
2. Deploy using Patch And Run (or Build And Run if unavailable).
3. Start from MainMenu. Confirm all four action buttons are visible, especially
   the right edges of Interact and Throw, on your phone in landscape.
4. Test two-thumb joystick/camera movement and every button. Dragging in the
   empty right-hand area should still orbit the camera.
5. Test Sprint with single taps and check its label/color. Test Crouch, then
   Pause/Resume and background/restore.
6. Get caught: hear Mission Failed on Game Over. Complete each level: hear Mission Completed with results. Check Retry, Next Level, and Menu.
7. Repeat the right-edge and button check in Level2. If anything is still clipped,
   send a phone screenshot showing the entire game screen and its edges.

Mobile controls are hidden in ordinary desktop Play Mode by the existing input
setup. The saved button layout can be inspected outside Play Mode; use the phone
for the touch checks. The selected guard/capture/objective sounds and music remain.

Changes are local until committed and pushed. The AR step has not started.

Validation: 104 isolated native Unity checks passed, covering action-button bounds
at five parent sizes, label/press styling, Sprint/crouch/interruption behavior,
safe-area conversion/fallback, optional voice import, Mute, and Game Over button
callbacks. The voice connection used a silent test WAV; it does not validate the
chosen speech or voice quality. The GameManager is a test double in these checks.
Android C# compilation passed with the existing editor-only LevelSecurity field
warning. Both saved scenes passed duplicate-ID/internal-reference checks. Actual
Android edge visibility, readability, and two-thumb use still need the phone check.
