# Hadia — Step 7 health, score, and optional loot

Both gameplay HUDs now show **HP** and **Score** below Pause, inside the existing
safe area. HP follows PlayerHealth and turns red at 25% health or lower. Score
reads GameManager's current attempt. The UI references are already assigned in
Main and Level2; no additional HUD wiring is needed.

## Check the HUD

1. Exit Play Mode, let Unity import the changes, and start from MainMenu.
2. Start a level. Check **HP: 100 / 100** and **Score: 0** below Pause.
3. Collect a required objective. Score should increase by 100 each time.
4. Briefly cross the active Vault floor sensor. HP should decrease. Existing
   sensor/capture behavior still applies, so move off it before being caught.
5. Retry the level. HP and score should return to the new attempt's values.
6. Repeat in Level2 and use Patch And Run for the phone checks.

Extraction adds 50 points to the completed run. The scored results screen is the
next planned step.

## Test the reusable loot case

The prefab is already created:

`Assets/Prefabs/Mission/OptionalLootCase.prefab`

For a temporary integration test:

1. Open Main, outside Play Mode.
2. Drag OptionalLootCase from the Project panel into a clear space near Eve's
   spawn. Keep it out of walls, doors, existing props, and the intended route.
3. Select the instance and find **Loot Case** in the Inspector.
4. Set **Case Id** to `main_test_loot_01`, **Loot Value** to `100`, and leave
   **Premium** off. Filled Visual and Empty Visual are already wired.
5. Confirm the root's **Layer** is Interactable. Its solid BoxCollider should
   remain enabled. Keep the child parts' colliders removed.
6. Save the scene, start from MainMenu, and face the case within 3 metres.
7. Look for **Open optional loot case**. Press E or tap Interact on the phone.
8. The gold collection/closed lid should disappear, leaving an open, empty case.
   A message confirms the haul. Interacting again must not reward it twice.
9. Retry. The case should be full and collectible again.

Optional loot increases **haul**, not score or the three required objectives.
It does not unlock the exit. A test case worth 100 adds 100 to haul once; it
should not change the Score label. Haul will be displayed on the results screen
in the later results-UI step.

## Handoff for final placement

Maham owns final case locations and values: a lower-value case on the optional
Level 1 Vault route and a premium case on the guarded Level 2 route. Replace or
remove the temporary test instance as part of that pass. Each placed case needs
a unique Case Id; duplicated IDs deliberately share one payout record.

Suggested ID format: `main_vault_side_01` and `level2_vault_premium_01`.
Enable Premium for the Level 2 premium case so the completed run can earn the
existing High-Value Haul bonus. Keep the root collider and layer intact, check
camera clearance, and rebake affected guard navigation after final placement.

If the prefab is accidentally removed, **Tools > Stealth Heist > Create Loot
Case Prefab** recreates it using existing project materials. When the prefab
already exists, the command selects it without overwriting custom edits.

Automated checks use the real HUD, health, objective, attempt-record, loot, and
interaction code with an isolated GameManager test double. They cover damage,
score updates, one-time payouts, duplicate IDs, premium loot, new-attempt resets,
pause, wall blocking, and the actual interaction ray. Final room placement,
phone readability, and physical touch interaction still need the checks above.
