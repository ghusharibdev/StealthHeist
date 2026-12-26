# Hadia - background music and simple completion screen

## What is already changed

- MissionComplete no longer contains the Timeline director, the two sweep
  cameras, the Cinemachine Brain, or the actor's scripted walking component.
- A fixed camera shows Eve in her standing Idle pose on the left. The results
  board appears immediately on the right, with the existing score and buttons.
- The same completion scene serves both levels. Next Level appears after Main
  only; Replay and Main Menu keep their existing behavior.
- GameManager creates one GameplayMusic component automatically. It loads
  `Resources/Audio/Dark-Things`, uses a looping 2D AudioSource at 0.09 volume,
  fades in, pauses with Pause/background/focus loss, stops outside gameplay,
  and reduces its level to 35% while the alarm is active. Existing Mute applies.
- No music object needs to be added to either gameplay scene. Do not add another
  source or another GameManager, and do not run the old Step 4 Reveal setup menu.

## Current music (27 December 2026)

Hadia selected **Dark Things (looping)** by Eric Matyas and
imported it as `Assets/Resources/Audio/Dark-Things.ogg`. The old music file was
deleted. The current file is present with an
OGG header and its Unity importer metadata. It matches the Resources path used
by GameplayMusic. No further clip assignment is needed.

Main Menu > Credits lists the track, Eric Matyas, and
www.soundimage.org. Source and attribution information are recorded in
`Assets/Resources/Audio/README.txt`.

The earlier Sound-generated track was not imported and is not the game music.
For the imported clip, use Streaming in Unity's Audio Import Settings if needed,
then Apply. Keep the original OGG extension.

## Test before your next build

1. Start Main from MainMenu. Listen for at least a minute so you hear a loop join.
   Check that the transition is unobtrusive; the new track's seam still
   needs a listening check on the actual game/phone.
2. Walk, sprint, and throw a coin. Their cues should remain audible above music.
3. Trigger an alarm: the music should become quieter. It recovers when suspicion
   falls below 20, matching the existing alarm's behavior.
4. Pause and Resume. Music pauses and continues; Mute/Unmute controls it along
   with the other game audio. Try backgrounding and restoring the phone too.
5. Get caught. Gameplay music should stop for capture/Game Over. Retry should
   start a fresh quiet loop with no duplicate source.
6. Complete Main. The score board must appear immediately beside standing Eve:
   no camera sweep, walking step, or wait for a Timeline. Check 350 points after
   all three required items plus extraction, and use Next Level.
7. Complete Level2. Check the same standing-player layout and Replay/Menu; there
   should be no Next Level button after this final level.

For a quick visual check, open `Assets/Scenes/MissionComplete.unity` directly
and press Play. It shows the preview board with placeholder statistics until a
real completed attempt exists. The camera/actor/board changes are already saved
in that scene; no Inspector rewiring is required.

## See it on the phone

Save your project and use the existing Android Development Build **Patch And Run**
flow, or **Build And Run** if patching is unavailable. Because this adds an audio
asset, allow Unity to finish importing it before deploying. Test the loop and
effect balance on the phone speaker and check that Eve and the score board fit
the screen safe area. The board can scroll on shorter screens.

Old Timeline/step assets remain in the project as unused historical assets; the
production completion scene does not reference or play them. Changes are local
until committed and pushed; this task does not publish another commit.

Validation: 26 isolated native Unity checks passed for playback configuration,
pause/background/stop decisions, alarm ducking state, immediate UI visibility,
and navigation callbacks, using a silent test clip and GameManager test double.
Android C# compilation passed (with the existing LevelSecurity editor-only-field
warning). Scene structure checks found no dangling internal references or
duplicate IDs. Actual music sound, the loop join, camera framing, and physical
touch behavior still require the walkthrough above.
