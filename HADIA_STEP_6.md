# Hadia — Step 6 difficulty selection

The existing Main Menu now includes Easy, Normal, and Hard buttons, a selected
difficulty label, and a green highlight for the current choice. Normal is the
default on a fresh launch. Returning to the menu keeps the current session's
choice. No PlayerPrefs or save system is added.

## Unity and phone checks

1. Exit Play Mode and let Unity import the changed MainMenu scene and script.
2. Open `Assets/Scenes/MainMenu.unity` and press Play.
3. On a fresh launch, check **DIFFICULTY: NORMAL** and the green Normal button.
4. Click Easy, Normal, and Hard. The label and highlight should follow each choice.
5. Choose Hard and press Start Game. Level 1 should open normally.
6. Pause and return to Main Menu. Hard should still be selected. Try Easy and
   start again.
7. Use **Patch And Run** and repeat the selection/start/return checks by touch.
   Confirm the buttons and label are readable and do not overlap Start or Quit.

No additional Inspector wiring is needed. Under **MenuCanvas > MenuPanel** you
should find **EasyButton**, **NormalButton**, **HardButton**, and **DifficultyText**.
The MainMenuController's four UI references should already be assigned.

## Handoff to Maham

The menu calls `GameManager.SetDifficulty()` before `LoadLevel("Main")`.
GameManager's existing attempt creation records the selected difficulty and
retains the selection through Retry, Replay, and Next Level.

Security presets remain Maham's implementation task. The current guard and
camera scripts do not yet apply Easy/Normal/Hard presets. This checkpoint
implements selection and the state handoff; changes to guard counts, detection,
and camera sweeps still need that integration. Results presentation will show
the recorded difficulty in the later results-UI step.

Automated menu checks use the real MainMenuController and attempt-record type
with an isolated GameManager test double. Physical-phone layout and full-game
security behavior require the checks and team handoff above.
