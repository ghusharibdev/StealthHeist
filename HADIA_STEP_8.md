> Superseded presentation (2026-12-24): the completion Timeline has been removed from the scene at Hadia's request. Results now appear immediately beside standing Eve. Follow [the current music/results guide](HADIA_MUSIC_AND_RESULTS.md); do not run the old Step 4 reveal setup command. The remaining text below records the earlier implementation.

# Hadia - Step 8: mission results

The production MissionCompleteController now creates a UI Toolkit UIDocument
from the UXML, USS, and PanelSettings in `Assets/Resources/MissionResults`.
It replaces the old results Canvas at runtime. No scene rewiring or setup menu
command is required. Leave the existing controller's Reveal and Results Canvas
references assigned; the existing Timeline and reveal actor are preserved.

The screen reads GameManager.LastRunSummary, the frozen copy taken at extraction:

- Final score, including extraction points.
- Required objectives collected out of three.
- Selected difficulty and active gameplay time (minutes:seconds).
- Optional cases collected and their total haul value, separately from score.
- Whether the alarm triggered during the attempt.
- Level 1 Undetected bonus (zero peak suspicion), or Level 2 High-Value Haul
  bonus (premium case collected). These report the existing bonus rules; they
  do not add new bonus points.

Next Level appears only for a completed Main run and loads Level2. Replay uses
the existing same-level restart. Main Menu returns to MainMenu. The difficulty
selection is retained by GameManager. Repeated navigation taps are ignored once
navigation starts. Button clicks use the existing UI click sound when assigned.

## Test in Unity

1. Exit Play Mode and allow Unity to finish importing and compiling.
2. Open `Assets/Scenes/MainMenu.unity` and press Play.
3. Pick a difficulty and start. Collect the keycard, documents, and artifact,
   open the Exit, and cross the extraction trigger.
4. Watch the existing reveal. The new results should appear only after it ends.
5. Check the selected difficulty, **3 / 3** objectives, and **350** score
   (three objectives at 100 each plus extraction at 50).
6. Check time, alarm, and bonus against the run. Optional loot should be zero
   if no cases have been placed/collected. This step does not place loot cases.
7. Select Next Level. Complete Level2 and check its results have no Next Level
   button. Its premium bonus requires Maham's premium loot case to be collected.
8. Select Replay and confirm it starts the same level with fresh HUD totals.
   On another completion, test Main Menu and confirm the difficulty is retained.

For a quick layout preview, open MissionComplete directly and press Play.
After the reveal, it shows **PREVIEW - NO COMPLETED RUN**, placeholder values,
and no Next Level button. Use a real extraction to verify actual run totals.
Do not add a UIDocument manually: the controller creates one when the scene runs.

## Check on your phone

Save, connect your phone, and use the existing Development Build **Patch And Run**
flow. Complete a level by touch and confirm:

- The reveal finishes before the results appear.
- Text and buttons fit inside the notch/system-bar safe area.
- The screen scrolls if the display is too short to show all its content.
- All visible buttons respond, and quickly tapping twice does not navigate twice.
- Optional haul and final score match the completed attempt.

Layout files: `Results.uxml` defines the elements; `Results.uss` controls their
appearance. `ResultsPanel.asset` uses its own 1280x720 reference settings, so
changing this menu does not change the older prototype panel.

## Validation

All 34 isolated native Unity checks passed. They exercise imported UXML/USS/PanelSettings, frozen
summary values, both levels' bonus rules, preview behavior, safe-area conversion,
compact-layout switching, reveal completion, button callbacks, and navigation
guards. GameManager navigation is replaced with a test double for those checks;
the real scene transitions and phone readability still need the walkthrough above.
Android C# compilation also passed. No APK/device result is claimed.

Step 9 (the additive pause scene) remains separate and has not started.
