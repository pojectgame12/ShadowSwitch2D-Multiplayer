# Shadow Switch 2D — Competitive multiplayer (Photon Fusion 2)

**Implementation status (29 December 2026):** Fusion 2.1.2 was installed and configured locally. A Unity Editor client and a Windows standalone client successfully connected, raced and displayed matching win/loss results. The WebGL build is published at [itch.io](https://projectgame12.itch.io/shadowswitch-2d-multiplayer). Final browser two-client verification, the updated HUD retest, GitHub publication and remote CI remain separate checks. See [recorded evidence](Screenshots/Multiplayer/README.md).
The original uploaded project was preserved in the local `homework8-backup` branch. The implementation is in `multiplayer`; the historical Homework 6 remote is not a submission destination.

## Game mode

A two-player competitive race based on the project's original **Level02: Fading Light**.
Each player controls their own avatar in an identical local copy of the level. Both
must operate the original lamp, align it to activate their own bridge, collect the
required crystal and reach the original exit. The rival appears as a pink, non-colliding
ghost; its position, facing direction, crystal count, light energy and finish status
are synchronized through Photon Fusion 2. Players cannot steal each other's crystals or
switch off each other's lamps. This is an intentional parallel-lane race, not a co-op
shared-physics mode.

The room has a maximum of two players. Once both peers are ready it closes to new peers
and starts a shared four-second countdown. The original 90-second level limit still
applies independently to each lane. On a fall/time-out the failed player waits;
a successful finish by the other peer wins. Two failures or two valid finishes observed
on the same coordinator tick give a draw. The room's initial Master Client alone
replicates the final decision (no separate public game-server process).
This is a class-project implementation using client-controlled states in Shared Mode,
not a cheat-resistant competitive service. Disconnect before a recorded result cancels
the match instead of silently awarding a win.

## One-time setup (required)

1. Unzip the project. In Unity Hub open the directory containing **Assets**,
   **Packages** and **ProjectSettings**. Use Unity **6000.3.25f1**, the original project's version.
   Wait for package restoration and import.
2. For a fresh checkout without Fusion, create/sign in to a Photon account at https://dashboard.photonengine.com/ and create a
   new **Fusion** application. Download a compatible **Photon Fusion 2.1 SDK** (targeted API:
   Fusion 2.1.2) from https://doc.photonengine.com/fusion/v2/getting-started/sdk-download .
   Import the official `.unitypackage` into this project. The SDK was absent from the original backup and was imported locally for the test. For distribution, follow Photon’s SDK license terms and make the dependency setup reproducible.
3. If necessary, install the missing `com.unity.nuget.mono-cecil` package through Unity Package Manager. Use the Fusion setup window (or Photon App Settings) to set your own **App Id Fusion**.
   Configure identical fixed region (for example `eu`) for both clients and use the same
   project/build version and app ID. Do not add account passwords or dashboard keys to GitHub.
4. Select **Shadow Switch > Multiplayer > 1 - Enable Fusion scripts**. It sets
   `SHADOW_FUSION` for Standalone and WebGL. Wait for Unity compilation.
   If the active Build Profile overrides scripting defines, also add `SHADOW_FUSION`
   under that profile's Scripting Defines or disable that override.
5. Select **Shadow Switch > Multiplayer > 2 - Generate network prefab**.
   The editor tool creates `Assets/Resources/ShadowRace/RacePeer.prefab` with
   a Fusion `NetworkObject` and `ShadowRacePeer`. No Rigidbody2D or collider is needed on
   this state/ghost object (the existing local player retains its physics).
6. Select **Fusion > Network Project Config**. Verify **Assemblies to Weave** includes
   `Assembly-CSharp` and **Peer Mode** is Single. Click **Rebuild Object Table**; confirm
   RacePeer is registered as a spawnable NetworkObject. If not, inspect its NetworkObject
   and the console, reimport the prefab, and rebuild. Wait for successful weaving.
7. Select **Shadow Switch > Multiplayer > 3 - Validate source setup**. Ensure
   `ShadowRace` is enabled in the build scene list (already added to the project-wide list).
   Fix any Unity Console errors before running. This validation is not a connectivity test.

## Controls and how to play

1. Open `Assets/Scenes/MainMenu.unity` and press Play, or launch a build.
2. Select **MULTIPLAYER RACE**. Player A clicks **CREATE ROOM**.
3. Share the displayed six-character room code. Player B opens a second client,
   enters the code and clicks **JOIN ROOM**. A wrong/missing/full room should show an error
   and allow another attempt. Use exactly the same app ID/version and region.
4. Wait for 2/2 players and the shared countdown; controls are blocked until it ends.
5. Use A/D or arrows to move, Space/W to jump, E to switch the lamp, J/L or mouse to aim.
   The original touch controls also remain present. Collect the required crystal and cross
   the shadow bridge to the exit. The pink ghost never collides with your copy of the world.
6. Verify the winner and loser see consistent results. A new match requires leaving
   the room and creating a new session.

## Implementation

- `ShadowRace.unity` is a copy of `Level02.unity`, retaining local scene assets and geometry.
- `ShadowRaceLocal.cs` contains mode gating, named race settings, room validation and the
  deterministic decision function used by the coordinator.
- `ShadowRaceScreen.cs` creates a new Fusion `NetworkRunner` per room attempt, starts
  `GameMode.Shared`, spawns one local authority peer, supervises the room and displays
  the lobby/result UI. When the SDK is absent, it shows instructions rather than simulating a connection.
- `ShadowRacePeer.cs` uses Fusion `[Networked]` state, `FixedUpdateNetwork` and `TickTimer`.
  Local authority writes its own data; remote copies render the rival from those values.
- The existing player, lamp, collectibles, goal and time limit are reused. Small race-only
  guards prevent input before the start, block the original single-player transition after
  finishing, and avoid writing multiplayer results into Homework 8 cloud/campaign progress.
- `Assets/Tests/Editor/Multiplayer/ShadowRaceTests.cs` contains 18 EditMode cases for
  room-code normalization/validation and the coordinator's decision logic. Run these in
  Unity Test Runner. They do not replace the two-client test.

## Evidence and publishing

See [manual acceptance checklist](MULTIPLAYER_TESTS.md) and
[screenshot capture instructions](Screenshots/Multiplayer/README.md).
The recorded screenshots are included. Add the final browser and CI screenshots after those tests. Build with Unity's Web platform (install WebGL
Build Support if needed), use the project-wide scene list, and include the active
`SHADOW_FUSION` definition. Unity must finish the build without errors. ZIP the contents
of the Web build directory (index.html at archive root), upload to a new itch.io HTML
game page and select "This file will be played in the browser". Verify the actual
published build connects with two players in independent browser windows.

For submission in a new or intended Homework repository, publish the `multiplayer`
branch from this local Git repository. Check the target URL carefully; do **not** push
to the historical Homework 6 remote. Use GitHub Desktop or `git remote add origin <your-new-repository-url>`
then `git push -u origin multiplayer`. Commit the generated network prefab, exact SDK
and settings needed for graders to build (subject to Photon's distribution terms), and screenshots.
Verify the course linter's real status in GitHub Actions after the final push.
Add the new itch.io URL to README and the GitHub URL to itch.io, then open all required
submission links as a grader. The new public game is already available at https://projectgame12.itch.io/shadowswitch-2d-multiplayer . Add the correct new GitHub URL to that page after publishing the repository.

## Official references

- https://doc.photonengine.com/fusion/v2/fusion-choose
- https://doc.photonengine.com/fusion/v2/tutorials/shared-mode-basics/1-getting-started
- https://doc.photonengine.com/fusion/v2/tutorials/shared-mode-basics/2-scene-and-player
- https://doc.photonengine.com/fusion/v2/manual/network-runner
- https://doc.photonengine.com/fusion/v2/manual/network-object
- https://doc.photonengine.com/fusion/v2/manual/network-project-config
