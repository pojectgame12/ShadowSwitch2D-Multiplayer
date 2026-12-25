# Multiplayer acceptance test checklist

Status: **NOT EXECUTED IN UNITY**. The attached backup did not include Fusion or a
configured Fusion application; this environment does not have the Unity Editor or
.NET SDK. These tests must be executed locally. Record actual outcomes rather than
using this table as a claim of passing tests.

| ID | Test | Expected result | Actual |
|---|---|---|---|
| T01 | Open project with Fusion disabled | Main menu and original levels load; race menu shows installer instructions | Pending |
| T02 | Import Fusion, enable scripts, generate prefab, rebuild object table | No compile/import/weaver errors, race scene and prefab included | Pending |
| T03 | Editor Test Runner, EditMode, ShadowRaceTests | All 18 test cases pass | Pending |
| T04 | A creates room | Valid six-character code, 1/2 players, movement blocked | Pending |
| T05 | B enters wrong code | Connection error; B can retry | Pending |
| T06 | B joins A's correct code | Same room code, 2/2 players, shared countdown, pink ghost on both | Pending |
| T07 | Move/jump with A and B separately | Own controls only; remote ghost moves, does not collide | Pending |
| T08 | A changes lamp/collects crystal | A's bridge/collectible state stays local; B sees updated rival light/crystal counters | Pending |
| T09 | A reaches exit without crystal | No win; original crystal rule remains in force | Pending |
| T10 | A wins then reverse with B in fresh match | A/B both see matching win/loss result in each round | Pending |
| T11 | One falls; surviving rival finishes | Failed player waits; surviving rival wins | Pending |
| T12 | Both fail | Both see DRAW | Pending |
| T13 | A leaves before match resolves | Remaining player receives cancellation; no false win | Pending |
| T14 | Leave and create fresh room | New runner, new room, no stale state | Pending |
| T15 | Play a single-player mission | Original controls, result, and cloud progression still work | Pending |
| T16 | Real WebGL build on itch.io, two independent clients | Same room, playable race and consistent results | Pending |
| T17 | GitHub final push | Course linter completes with green check | Pending |
| T18 | GitHub, itch.io and required third submission link | Accessible to grader; reciprocal project links work | Pending |

Capture real evidence listed in `Screenshots/Multiplayer/README.md`.
