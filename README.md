# ShadowSwitch 2D — Multiplayer

A two-player competitive platform race built on the original Shadow Switch 2D game using Unity 6.3 LTS and Photon Fusion 2 Shared Mode.

**Play in your browser:** [ShadowSwitch 2D – Multiplayer on itch.io](https://projectgame12.itch.io/shadowswitch-2d-multiplayer)

- **Unity:** 6000.3.25f1
- **Photon Fusion SDK:** 2.1.2 Stable (Build 2279)
- **Game mode:** Competitive race, two players
- **Network topology:** Photon Fusion Shared Mode
- **Git branch:** `multiplayer` (the original single-player work is preserved)

## Game design

Both players race through identical copies of the original Fading Light level. Each player must collect the required crystal, use the lamp to illuminate the shadow bridge, cross the gap and reach the exit before their opponent.

The players cannot collide with each other or interfere with each other's local lamp or crystal. The remote player appears as a pink ghost. The game synchronizes the opponent's position, facing direction, crystal count, light energy and race status. A room coordinator shares the final result so that the winner and loser receive consistent outcomes.

The two-player limit and synchronized countdown ensure that both players start the same match. If both fail or both finish within the same coordinator evaluation tick, the game declares a draw. The room is cancelled if a player disconnects before a result is recorded. Shared Mode is suitable for a small class project, rather than a cheat-resistant competitive service.

## How to play

1. Open the [published game](https://projectgame12.itch.io/shadowswitch-2d-multiplayer) and select **Run game**.
2. Select **MULTIPLAYER RACE** at the bottom of the main menu.
3. Player A selects **CREATE ROOM** and shares the six-character room code.
4. Player B opens another running copy of the game, enters the same code and selects **JOIN ROOM**.
5. Wait until the room has two players and the countdown ends.
6. Collect the crystal, activate the shadow bridge and race towards the exit.
7. Select **LEAVE ROOM** after the results to return to the menu and start a new match.

Both clients must connect using the same Photon application, region and compatible build.

| Input | Action |
|---|---|
| A / D or Left / Right | Move |
| Space / W | Jump |
| E | Toggle the lamp |
| J / L or mouse | Aim the lamp |
| On-screen arrow, LIGHT, JUMP, − and + buttons | Touch-style controls |

## Screenshots from the actual two-player test

The screenshots below were captured on **28 December 2026** during a local test using a Unity Editor client and a Windows standalone build. They are not mock-ups.

### 1. Multiplayer entry

The original single-player menu remains available, with an additional Multiplayer Race button.

![Main menu with Multiplayer Race](Screenshots/Multiplayer/01-main-menu.webp)

### 2. Create a room and wait for another player

The first client successfully connects to Photon, creates a room and displays a six-character code and the 1/2-player status. A second client uses the code to join.

![Room created with one connected player](Screenshots/Multiplayer/02-create-room.webp)

### 3. Two connected players and synchronized interaction

Both players are in room B3AE03. The local character and pink rival are visible. The local player has collected one crystal, while the opponent has not yet collected a crystal; the HUD also displays each player's light energy.

![Two-player gameplay showing both players and their progress](Screenshots/Multiplayer/03-two-player-gameplay.webp)

### 4. Consistent results

In the same room, one player reached the exit and received **YOU WIN!**, while the other client received **YOU LOSE**. The test demonstrated consistent win/loss results on the two clients.

| Winning client | Losing client |
|---|---|
| ![Winning client](Screenshots/Multiplayer/04-winner.webp) | ![Losing client](Screenshots/Multiplayer/05-loser.webp) |

The result screenshots were taken before a final presentation-only adjustment to the rival status (the earlier build displayed "Cancelled" after a recorded result). The corrected HUD should display Won/Lost/Draw and keep the displayed time fixed at the recorded result. This cosmetic adjustment needs final retesting; the screenshots preserve the original observed result.

## Implementation

- `Assets/Scenes/ShadowRace.unity`: the dedicated multiplayer scene derived from the original level.
- `Assets/Scripts/Multiplayer/ShadowRaceLocal.cs`: named race constants, local race state, code validation and decision rules.
- `Assets/Scripts/Multiplayer/ShadowRaceScreen.cs`: room creation and joining, runner lifecycle, opponent HUD, countdown and results.
- `Assets/Scripts/Multiplayer/ShadowRacePeer.cs`: Fusion `NetworkBehaviour` with synchronized player state and remote ghost rendering.
- `Assets/Editor/ShadowRaceSetup.cs`: one-time setup menu for enabling Fusion and generating the network prefab.
- `Assets/Tests/Editor/Multiplayer/ShadowRaceTests.cs`: 18 declared EditMode test cases for code validation and race-decision logic.

Photon manages room connections and replication. The Shared Mode room coordinator determines the result, while each client retains its original gameplay physics. Constants cover the race capacity, room-code length, countdown and existing gameplay tuning.

## Run the Unity project

Open the project in Unity **6000.3.25f1**. The official Photon Fusion SDK is required. See [the multiplayer setup guide](MULTIPLAYER.md) for the SDK, App ID, generated prefab and build configuration. If the SDK is not present, import Fusion 2.1.2 and configure your own Fusion App ID locally. Missing Mono.Cecil can be resolved through Package Manager by installing `com.unity.nuget.mono-cecil`.

Then open `Assets/Scenes/MainMenu.unity` and press Play. For a two-client desktop test, build for Windows via **File → Build Profiles → Windows**, start the standalone game and run the Editor client separately. For the browser build, use the Web platform and the same room configuration.

## Test and publication status

| Check | Result |
|---|---|
| Fusion SDK installed and Unity compilation | Confirmed locally before the final HUD adjustment |
| Windows standalone build | Confirmed |
| Room creation with Photon | Passed |
| Second client joining the same room | Passed |
| Two-player gameplay and rival state | Demonstrated |
| Winner and loser agree on match result | Passed in the recorded match |
| WebGL build and public itch.io page | Published; public page and Web Player entry point accessible |
| Two-player race in published WebGL build | Pending final browser verification |
| Final updated HUD / unusual race outcomes / EditMode test suite | Pending final verification |
| GitHub Actions course linter | Passed ✅ |

See the [detailed acceptance checklist](MULTIPLAYER_TESTS.md) for the distinction between observed and pending tests.

## Previous work

The original Shadow Switch 2D game, single-player levels, Homework 7 playtests and Homework 8 cloud progression remain available.

- [Homework 8 cloud documentation](HOMEWORK8_CLOUD.md)
- [Homework 7 documentation](README_HW7.md)
- [Homework 8 published game](https://projectgame12.itch.io/shadow-switch-2d-homework-8)

## References

- [Photon Fusion Shared Mode — getting started](https://doc.photonengine.com/fusion/v2/tutorials/shared-mode-basics/1-getting-started)
- [Photon Fusion Network Runner](https://doc.photonengine.com/fusion/v2/manual/network-runner)

---

## Homework 10 – final game / Android preparation

See [Homework 10 – Start here](Homework10/START_HERE_HE.md) for the updated source, mobile controls, APK exporter, trailer, peer playtest templates and competition registration.
Android installation/build instructions: [ANDROID_BUILD_HE.md](Homework10/ANDROID_BUILD_HE.md).
Mobile controls: LEFT/RIGHT, JUMP, LIGHT, AIM +/-; MENU/RETRY/HINT in single-player levels. On Android multiplayer, tap ENTER CODE to use the system keyboard, and COPY to share the room code.
The updated source has not yet been compiled or tested in Unity/Android; run the [final test plan](Homework10/FINAL_TEST_PLAN_HE.md) on actual devices before uploading. Peer review requires actual gameplay of another team's game.
