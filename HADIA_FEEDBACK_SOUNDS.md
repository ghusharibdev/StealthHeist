# Hadia - spotting, capture, and objective sounds

The three cues are already connected. No Inspector or scene wiring is required.
Let Unity finish importing/compiling, then start from MainMenu.

| Event | Kenney source file | Runtime copy |
| --- | --- | --- |
| A guard first sees Eve | error_001.ogg | Resources/Feedback/GuardSpotted.ogg |
| Eve is caught | error_003.ogg | Resources/Feedback/PlayerCaught.ogg |
| Keycard, archive documents, or artifact collected | confirmation_001.ogg | Resources/Feedback/ObjectiveCollected.ogg |

The original imported pack remains in `Assets/Audio/interface_sounds`. These
three small copies in Resources are the ones used by the game. Kenney's CC0
license is included beside them as KENNEY_LICENSE.txt.

## Behavior

- GameManager creates one GameplayFeedback component automatically for both levels.
- Guard vision reports trigger a short warning. Camera sight, sprint hearing,
  and the floor sensor do not pretend a guard has seen Eve.
- Multiple guards and continuous sight share one warning. Brief loss of sight
  does not restart it. A new warning needs at least 1.5 seconds without a guard
  sight report and a 3-second interval since the last warning.
- Capture plays once, overriding any warning/pickup sound. Retry resets it.
- Objective feedback follows the real successful objective/scoring event. A
  repeated or invalid pickup cannot replay the chime or award more points.
- The old continuous siren is disabled. Alarm lights, particles, suspicion,
  capture rules, and music ducking remain in place.
- Cues use quiet 2D sources (spotting 0.22, capture 0.30, pickup 0.26). Existing
  Mute applies. No new cues start while paused or after the mission ends,
  except the one capture cue that intentionally follows the capture latch.

## Simple Unity test

1. Exit Play Mode and wait for import and compilation.
2. Open MainMenu, press Play, and start Main.
3. Collect the keycard: hear one confirmation. Collect the archive documents
   and artifact too; each should play the same confirmation once.
4. Briefly enter a guard's sight: hear a warning. Staying in sight should not
   repeat it every frame, and two guards seeing Eve should not stack warnings.
5. Hide, allow a few seconds, then let a guard see Eve again. A new warning
   should be allowed.
6. Let Eve get caught: hear the different capture cue once during surrender.
   The previous looping siren should be gone; Game Over/Retry still work.
7. Retry and confirm the cues work again. Repeat the pickup/guard check in Level2.
8. Test Pause and Mute, then use Patch And Run to check phone loudness with music.

These replace/add sound feedback only. Scoring, guard vision, required objectives,
and the existing capture sequence retain their gameplay rules.

The selected clips still need your listening/phone sign-off. All 32 isolated
native Unity checks passed. They verify decoding, duration/levels, successful objective events, warning suppression,
capture/reset behavior, and preservation of alarm state. Rendering/player/door
dependencies are replaced by small test doubles in the isolated test project,
with the manager/feedback initialization performed explicitly for editor tests.
Android C# compilation passed, with the existing editor-only LevelSecurity field
warning. Native clip lengths: warning 0.165s, capture 0.533s, pickup 0.290s.
Changes are local until committed/pushed.
