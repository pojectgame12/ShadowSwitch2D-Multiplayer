# Multiplayer acceptance test record

**Recorded local session:** 28 December 2026. The screenshots show a Unity Editor client and a Windows standalone client connected to Photon Fusion 2.1.2. Status refers only to actual evidence available; unobserved tests are not marked as passed.

| ID | Test | Status / evidence |
|---|---|---|
| T01 | Open project and original main menu | Passed — menu screenshot and local run |
| T02 | Configure Fusion 2.1.2, App ID, Mono.Cecil, generate network prefab and compile | Passed during initial local setup — the generated prefab and successful connection were observed |
| T03 | Execute the 18 EditMode cases | Not reported — run Unity Test Runner |
| T04 | Create room | Passed — screenshot 02, room 8124B3, 1/2 players |
| T05 | Wrong/nonexistent/full room | Pending |
| T06 | Second client joins same room | Passed — screenshot 03, room B3AE03, 2/2 players |
| T07 | Own movement and rival position display | Demonstrated — screenshot 03 shows both player sprites at different positions |
| T08 | Crystal and light values shown for both peers | Demonstrated — screenshot 03 shows different crystal and light values; screenshots 04–05 show corresponding end-state values |
| T09 | Exit without crystal is not a win | Pending |
| T10 | Successful finish; both clients agree on outcome | Passed in recorded round — screenshots 04 and 05 show YOU WIN!/YOU LOSE in the same room |
| T11 | One falls; surviving rival finishes | Pending |
| T12 | Both fail / draw | Pending |
| T13 | Disconnect before resolution cancels match | Pending |
| T14 | Leave and start a fresh room | Pending dedicated retest |
| T15 | Single-player gameplay and cloud progression regression | Menu preserved; full regression pending |
| T16 | WebGL build publicly available on itch.io | Published — public page and Web Player entry point checked on 29 December 2026 |
| T17 | Play published WebGL race in two independent browser sessions | Pending. Remote browser reported no WebGL support, so it could not verify live gameplay |
| T18 | Final HUD status correction and timer freezing | Pending retest after the presentation-only code update |
| T19 | Course linter on final GitHub commit | Pending publication and actual CI run |
| T20 | Reciprocal itch.io / GitHub links and grader visibility | Pending final repository URL / verification |

## Evidence

All original screenshots are in [Screenshots/Multiplayer](Screenshots/Multiplayer/README.md).

The current public game is [ShadowSwitch 2D - Multiplayer](https://projectgame12.itch.io/shadowswitch-2d-multiplayer).

## Final submission checklist

- [ ] Run the final HUD and WebGL two-client checks.
- [ ] Run Unity EditMode tests and save actual results, if feasible.
- [ ] Publish the `multiplayer` branch to the intended GitHub repository.
- [ ] Check the existing course workflow and capture its green result on the final commit.
- [ ] Add the correct GitHub URL to the itch.io page.
- [ ] Open all links as an anonymous grader.
