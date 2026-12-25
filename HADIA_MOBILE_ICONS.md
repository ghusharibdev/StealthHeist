> Import completed, 25 December 2026: all four PNGs are now in MobileIcons.
> Hand was renamed Interact and metadata names were corrected without changing
> their GUIDs. The Crouch artwork is the Leremy/Flaticon alternative. Run
> **Tools > Stealth Heist > Refresh Mobile Icons**, then Patch And Run.
> Unity import settings make the supplied monochrome icons white/transparent;
> the source PNGs remain unchanged. The original download guidance follows.

# Hadia - icon action buttons

All four actual icon files are now imported. The automatic importer makes the
provided monochrome symbols white/transparent without changing their source PNGs.
The source table and setup instructions are retained below for reference.

| Action | Suggested artwork | Save as |
| --- | --- | --- |
| Sprint | https://game-icons.net/1x1/lorc/sprint.html | Sprint.png |
| Crouch | Leremy: https://www.flaticon.com/free-icon/crouch_10049476 | Crouch.png |
| Interact | https://game-icons.net/1x1/lorc/hand.html | Interact.png |
| Throw | https://game-icons.net/1x1/delapouite/throwing-ball.html | Throw.png |

## Download and import

1. Open each link and select **PNG (W/T)**, meaning a white icon on a transparent
   background. If the page shows its editor instead, choose white foreground
   and transparent background, then PNG. Avoid SVG and the black-background variant.
2. Save the PNGs to Downloads. If a link opens a picture, right-click the picture
   and choose **Save image as**.
3. Rename each file exactly as shown in the table, keeping `.png` as its extension.
4. Exit Unity Play Mode. In the Project panel, open
   **Assets > Resources > MobileIcons**. This folder is already created.
5. Drag the four renamed PNGs from Downloads into that folder.
6. Let Unity finish compiling/importing. The new MobileIconImporter automatically
   sets Sprite (2D and UI), Single mode, transparency, no mipmaps, and a maximum
   size of 512. There is no Inspector image assignment to do.
7. Start a fresh run and deploy using Patch And Run for the phone check.

If an imported PNG remains a text button, verify the exact folder/name, then run
**Tools > Stealth Heist > Refresh Mobile Icons** outside Play Mode and restart the
run. There must be only one sprite for each Resources name.

## What changes when the files are imported

- The large action labels/subtitles are replaced individually by centered icons.
- The existing button target sizes and responsive safe-area layout stay in use.
- Sprint/Crouch use the green button state while selected. Sprint's symbol is
  subdued while crouched; stand before enabling Sprint.
- Interact retains its stronger teal background. All four symbols ignore
  raycasts, so tapping the artwork still reaches its button.
- Any missing icon keeps its text label instead of creating an empty control.

## Credits

Sprint/Interact/Throw use Game-icons.net artwork by Lorc and Delapouite under
CC BY 3.0. Crouch uses the Leremy/Flaticon alternative under its attribution
license. The results board credits both sources; the source/license record is in
`Assets/Resources/MobileIcons/CREDITS.txt`. PNG files are preserved. Unity remaps
the monochrome color/opacity channels and resizes/tints the rendered sprites.

On your phone, confirm all four icons are recognizable, taps work on the symbols,
and the Sprint/Crouch highlights still toggle. Check both levels and keep the
existing button layout/toggle behavior tests in mind. These changes are local
until committed/pushed.

Validation: all 48 isolated native Unity checks passed for automatic sprite
import, missing/partial icon fallback, replacing labels, nonblocking icon images,
icon bounds and sizing, and Sprint/Crouch active/dimmed states. The tests use plain
PNG fixtures, not the downloaded artwork. Android C# compilation passed, with the
existing LevelSecurity editor-only field warning. The real PNGs and their
recognizability/contrast still require your import and phone check above.

Actual-asset validation: 20 native Unity checks passed using copies of the four
real downloaded PNGs. Each loads as a Sprite through its runtime Resources path,
with transparent background and a visible white silhouette. Phone appearance and
control use still need the Refresh Mobile Icons / Patch And Run check.
