> Superseded presentation (2026-12-24): the completion Timeline has been removed from the scene at Hadia's request. Results now appear immediately beside standing Eve. Follow [the current music/results guide](HADIA_MUSIC_AND_RESULTS.md); do not run the old Step 4 reveal setup command. The remaining text below records the earlier implementation.

# Hadia — Step 4 animation setup and checks

The gameplay Animator now uses a `Speed` Blend Tree: Idle at 0, Walking at 3,
and Running at 5. Crouch Idle and Sneaking Forward remain separate. The standalone
Idle state and the base layer's IK pass remain available for surrender.
Gameplay movement still comes from the CharacterController.

## Apply the reveal setup in Unity

1. Exit Play Mode and save your current work.
2. Wait for Unity to finish importing and compiling the new scripts.
3. Choose **Tools > Stealth Heist > Set Up Step 4 Reveal**.
4. Look for **Step 4 reveal ready** in the Console.

The command opens MissionComplete additively if necessary, saves its changes, and
returns to your original active scene. It creates or updates:

- `Assets/Animations/Player/Reveal/RecoveryStep.anim`.
- `Assets/Animations/Player/Reveal/RevealAnimator.controller`.
- A separate **Eve Reveal Actor** in MissionComplete, using Eve's source model.
- An **Eve Recovery Step** animation track in the existing reveal Timeline, bound
  to the actor's Animator. The existing camera shots remain in place.
- `MissionRevealRootMotion` on the reveal actor, with its Reveal field assigned
  to **MissionComplete Timeline**.

Running the command again updates the same actor and track. It does not add a
second Eve. It saves MissionComplete and the reveal animation assets, so save
any manual edits to that scene before invoking it.

## Check locomotion

1. Start Play Mode from MainMenu and start Level 1.
2. Walk, stop, and sprint with Shift. Check that transitions blend without a T-pose.
3. Tap C while standing, walk while crouched, then stop. Eve should remain crouched.
4. Stand up, then deliberately get caught. Verify the hands-up surrender and Retry.
5. Repeat the basic checks in Level 2.

To inspect the tree, open `Assets/Animations/Player/PlayerAnimator.controller`
in the Animator window, then double-click **Locomotion**. It should show a 1D
Blend Tree using Speed with thresholds **0, 3, 5**. The separate **Idle** state
is retained for surrender and is not the default gameplay state.

## Check the reveal

1. Open `Assets/Scenes/MissionComplete.unity` and press Play for a quick preview.
2. Eve should take a short step beside the recovered artifact during the wide shot.
3. The close shot should still focus on the artifact. Eve must not cover it or
   slide continuously through the display.
4. The results buttons should appear after the existing reveal finishes.
5. Exit Play Mode. For integration, start from MainMenu and finish a mission;
   verify the reveal, Replay, Menu, and Level 1's Next Level action.
6. Patch And Run on the phone and check framing, crouch, and the reveal by touch.

The reveal actor intentionally has no gameplay movement, interaction, or health
components. Do not enable root motion on gameplay Eve.

## How the reveal motion works

The existing Walking FBX is in-place. The setup command makes a separate humanoid
clip from it and authors a forward RootT.z trajectory for a 0.6-second step.
`MissionRevealRootMotion.OnAnimatorMove()` applies the Animator's root delta while
the step plays (0.2 to 0.8 seconds into the reveal). It ignores vertical root
movement and limits travel to 0.6 metres to keep Eve beside the display. Held
poses and the close shot cannot keep moving the actor. The existing gameplay
FBX clips remain unchanged.

Automated checks use a temporary, separate Unity project. Production framing,
the full scene flow, and the phone presentation still require the checks above.
