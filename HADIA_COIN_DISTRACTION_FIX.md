# Hadia - coin distraction check

The Throw action should draw nearby, non-chasing guards to the coin's impact.
This update addresses two limits in the previous behavior: only 6 metres of
hearing and a fixed 3-second investigation that could expire during the walk.

## Changed

- The shared coin prefab now reaches guards within 10 metres of its first impact.
- The guard chooses a nearby, reachable NavMesh point, including when a coin
  hits a wall/prop above the floor. Unreachable noise points are ignored.
- The guard remains investigating while travelling, then briefly looks around
  at the impact area before returning to its patrol route.
- A 15-second safety limit recovers if the route becomes blocked.
- Further coins/bounces do not redirect or extend the active investigation.
- A real sighting can still start a chase. Coins do not cancel an active chase,
  and paused/captured guards do not start new investigations.

Both Main and Level2 already reference this same DistractionCoin prefab. The
scripts and prefab are updated; no scene rewiring or geometry/NavMesh rebake is
required for this code change. Existing guard navigation remains in use.

## Test it properly

1. Exit Play Mode and wait for compilation. Start Main from MainMenu.
2. Stay out of a patrolling guard's sight (crouch behind cover if needed).
3. Face a clear patch of floor near the guard and press Q or tap Throw.
4. The landing point must be within about 10 metres of the guard and reachable
   through open routes. Watch the guard walk to it, look around, then walk back.
5. Repeat with another throw after the investigation ends. Rapid repeated throws
   should not keep resetting the same guard forever.
6. Try during an active chase: the guard should keep prioritizing Eve.
7. Repeat in Level2, then deploy with Patch And Run for the phone check.

You may hear the coin from farther away than a guard's hearing radius. The sound
coming from your speaker alone does not mean a distant or chasing guard accepted
the distraction. The coin attracts guards to its landing point, not to Eve.

## Hadia's next work in the current team notes

The next new feature is **View Artifact in AR** from Mission Complete: surface
detection, tap-to-place one artifact, Close returning to results, and graceful
handling of unsupported phones or denied camera permission. It has not started.
Music implementation is complete; phone mix/sign-off and the final two-level
touch/regression checks plus release evidence remain to be recorded.

This update is local until committed/pushed, alongside the input-system fix.

Validation: 18 isolated Play Mode checks passed using actual Rigidbody collision,
NavMesh building/agents, and the real CoinDistraction/GuardFSM/GuardPatrol scripts.
A guard about 9m from the impact travelled beyond the old 3-second cutoff,
reached the noise, looked around, and returned to patrol. Checks also cover an
out-of-range guard, reachable-ground projection, unreachable targets, repeated
noise, pause, chase priority, and timeout recovery. Vision/detection/capture are
small test doubles in this isolated fixture; production-room sight lines and
phone behavior still require the walkthrough above. Android C# compilation passed
with the existing editor-only LevelSecurity field warning.
