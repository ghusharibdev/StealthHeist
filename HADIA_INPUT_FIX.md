# Hadia - Input System mismatch fix

The project is set to **Input System Package (New)** and the production UI
already uses InputSystemUIInputModule. The red exception came from gameplay
scripts still calling UnityEngine.Input.GetKeyDown/GetAxisRaw/GetMouseButton.

GameplayInput now reads Keyboard.current and Mouse.current from the installed
Input System package. Movement, crouch, sprint, jump, interaction, coin throwing,
mouse camera orbit, and the vault-terminal keyboard controls all use it.
Missing keyboard/mouse devices return neutral values, so desktop key checks on
a touch-only phone cannot throw a legacy-input backend exception.

The mobile joystick, touch-look zone, icons, and Sprint toggle still use the
existing MobileInput bridge and UI pointer events. The prior Mouse X sensitivity
is retained. Both levels share these scripts; no per-level Inspector wiring or
new Input Actions asset is required.

## Unity check

1. Exit Play Mode and allow Unity to finish compiling the updated scripts.
2. Keep **Edit > Project Settings > Player > Other Settings > Configuration >
   Active Input Handling** set to **Input System Package (New)**. This is already
   the saved project value. There is no need to switch to Both.
3. Clear the Console so old exceptions are removed from the display.
4. Start from MainMenu and enter Main. Test WASD/arrows, C/Ctrl, Shift, Space, E,
   Q, and right-mouse camera orbit. Confirm no new red input exceptions appear.
5. Repeat in Level2. Check the terminal cursor and Escape to close the terminal.
6. Use Patch And Run (or Build And Run) to deploy the scripts to your phone.
   Check joystick movement, look, Interact, Throw, Crouch, and Sprint toggling.

These are local changes until committed/pushed. Android C# compilation passed;
the existing editor-only LevelSecurity field warning is unrelated to input.

Validation: 25 isolated Play Mode checks passed with virtual keyboard/mouse
devices, covering neutral reads with absent devices, WASD/arrows, opposing keys,
crouch keys, Shift hold/release, Space/E/Q/Escape press edges, non-repeating held
actions, mouse orbit/sensitivity, delta reset, and device removal. The test routes
simulated input to its isolated Game View so headless editor focus does not
interfere. It does not change the main project's Input System settings. Both
production levels and physical touch input still need the walkthrough above.
