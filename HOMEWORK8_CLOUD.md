# Part B — Unity Cloud login and checkpoint saves

**Implementation status (21 December 2026):** the game is linked to a new Unity Cloud project, Username & Password is enabled, and account creation, cloud writes and recovery after sign-in are documented by actual screenshots. The [Homework 8 build](https://projectgame12.itch.io/shadow-switch-2d-homework-8) is published on itch.io. Full browser verification, final CI, and any untested error paths remain open. See [test screenshots](Screenshots/README.md).

## Install the Homework 8 overlay

1. Back up or commit the existing Homework 7 project. Extract this folder and copy its **contents** into the root of the corresponding existing Unity project (the folder containing Assets, Packages and ProjectSettings). Merge existing folders and accept replacement of the included files. This is an overlay, not a standalone Unity project; keep the existing scenes, artwork, ProjectSettings and all other assets.
2. Open the project in Unity 6000.3.25f1 (the version used in Homework 7). Allow Package Manager to resolve dependencies. The manifest preserves the original dependencies and adds Authentication 3.5.2, Cloud Save 3.4.0 and explicit JSON/IMGUI modules. Commit the regenerated `Packages/packages-lock.json`. Do not copy a lock file from the other game.
3. In the Unity Dashboard, create a new cloud project for this game in your organization. If a course-specific new account is required, first register it and verify you are in the intended organization. Use a separate project for each game, with distinct names. User action is needed; project ownership and credentials cannot be bundled.
4. In Unity Editor, select the relevant new project under **Edit > Project Settings > Services** (or the Services menu) and link it. If the project is already linked, unlink the old project before linking the new one. Never overwrite the old cloud project accidentally. If necessary, set the active environment to Production or the agreed course environment.
5. In the Dashboard's Player Authentication service, enable the **Username & Password** identity provider. Enable/initialize Cloud Save for the new project. The project ID is written by the editor when it is linked; do not manually copy another game's project ID or commit account secrets.
6. Open the normal start scene and press Play. Click **Cloud sign in / sign up**. Use a unique test username (3–20 letters/numbers/allowed symbols) and a password with 8–30 characters, uppercase, lowercase, number and symbol. Avoid real names, reused passwords and sensitive personal information. The implementation does not contain a fixed password.
7. Choose **Sign up** for a new account; **Sign in** for a returning account. The progress dialog must say Cloud progress loaded and display the player ID. Close the panel to choose any mission, or use **Continue** to enter the first incomplete mission. Guest play works but does not upload or automatically merge data.
8. Complete or exit a mission. Return to the main menu and open the account panel. Wait for **Cloud saved successfully** before closing the game or signing out. If saving fails, click Retry pending cloud save; if disconnected, reconnect the same account first. Signing out is blocked while pending saves remain.
9. Verify the saved record in Unity Dashboard > Cloud Save > Player Data using the displayed player ID. A record is a private default-access Player Data value containing JSON. The game does not send a username or password to Cloud Save. Do not expose player IDs or credentials in a public repository if unnecessary; use pseudonyms in the report and crop screenshots.
10. Sign out, restart the editor/browser game, sign in again and verify the same progress. Try a different new account and confirm its history is empty. Return to the original account and confirm its progress is restored. Test failed credentials and network error handling.

## What is saved, and when?

The saved JSON contains schema version, four mission completion flags, best completion times, lifetime attempt count and the latest 200 attempt records. Records contain an anonymous run ID, finish timestamp, level index/name, profile, application build version, outcome (won/lost/abandoned), elapsed gameplay seconds, collected/required crystals, recoveries, bridge activations, minimum/final energy (where applicable) and seed (where applicable). The checkpoint is a completed/failed/abandoned attempt, not an exact player position. Closing the browser mid-attempt does not guarantee a record. The four selectable missions determine the resume checkpoint; the first incomplete mission is suggested, and the last mission is offered again when all are completed.

The runtime automatically creates a persistent account panel; no scene edits or Inspector script wiring are required. New source is in a Homework8 script folder, and the existing gameplay calls the progress tracking code. Authentication initializes only when Sign up or Sign in is requested; existing offline gameplay/bot tests do not require an account or network.

The authentication SDK may cache its session token. Explicit Sign out clears it; passwords are not stored in PlayerPrefs, source, cloud records or application logs. No real-name identifiers are required. Cloud records are isolated by the Unity authenticated player ID. This is client-side course telemetry, not an authoritative competitive system. Use one active instance per account: simultaneous clients could overwrite a snapshot. A failed write remains pending in memory and is not guaranteed to survive a browser close. A failed load must never be treated as empty data.

## Verification checklist and screenshot evidence

| Test | Actual result / evidence |
|---|---|
| New username sign-up | Passed in Unity Editor: [account A created, zero attempts](Screenshots/01-signup.webp). |
| Win one mission | Passed: [account A saved successfully, Tutorial completed in 6.9 s, 1 attempt](Screenshots/02-cloud-save.webp). |
| Sign in and restore progress | Passed: [account B, Tutorial restored, 5.0 s, 1 attempt](Screenshots/03-login-restored-tutorial.webp). After completing Easy and signing in again, [same account B, Tutorial 5.0 s, Easy 4.1 s, 2 attempts, Continue: Medium](Screenshots/04-login-restored-easy.webp). |
| Separate player data | [Dashboard lists two distinct player records, 524 B and 923 B](Screenshots/05-dashboard-player-data.webp); account B's record is shown [here](Screenshots/06-dashboard-save-record.webp). A controlled fresh-account isolation test remains unverified. |
| Inspect cloud record | Passed: dashboard shows saved default-access data, including key/value row and last saved time. Key used by code: `shadow_hw8_2d_v1`. |
| Wrong password | Not documented. |
| Retry/exit uncompleted mission | Not documented. |
| Failed save/retry | Not documented. |
| WebGL on itch.io | Public page published; test registration, sign-in, save and restore in the actual browser build. |
| Existing Unity tests | Previous Homework 7 results available; final Homework 8 rerun not documented. |
| GitHub Actions course linter | Pending latest push and green check. |

The screenshots are actual user-provided captures. Accounts A and B are different test accounts; do not conflate their times or attempt totals. These are developer smoke tests, not the required human playtest sample.

### Screenshot directory

See [Screenshots/README.md](Screenshots/README.md) for the original capture descriptions. Review the images before publishing; they display pseudonymous Unity player IDs and a partial write-lock value in the dashboard, but no passwords. If needed obscure IDs consistently in a public copy while preserving the original evidence privately.

## Publishing

Build WebGL from the original scenes using the project version above. Upload the build contents (index.html, Build, TemplateData; not the Unity source project) as a ZIP to the appropriate itch.io page and mark the file as playable in browser. Test in a fresh browser tab/incognito window with an actual test account, capture evidence, and replace any outdated itch.io links in README with the actual Homework 8 build link. Add the GitHub source link to the itch.io page. Keep the course's existing GitHub Actions workflow unchanged; fix formatting in the final project and confirm the newest commit has a green linter. Do not claim that a generated code overlay is a verified Unity build.

## Official documentation

- Unity Authentication username/password: https://docs.unity.com/en-us/authentication/platform-signin/username-password
- Unity Authentication session handling: https://docs.unity.com/en-us/authentication/session-management
- Unity Cloud Save SDK: https://docs.unity.com/en-us/cloud-save/tutorials/unity-sdk
- Unity Cloud Save getting started: https://docs.unity.com/en-us/cloud-save/get-started

## This game's specific integration

- Start scene: `Assets/Scenes/MainMenu.unity`.
- Cloud Save key: `shadow_hw8_2d_v1`.
- Metrics: time, won/lost/abandoned, crystal count, bridge activations, minimum and final lamp energy. Seed is -1 because these layouts are not seeded.
- The four selectable missions are saved as checkpoints. Existing local story campaign medals/journal/achievements are kept in a separate per-account local PlayerPrefs namespace while signed in. They are **not** cross-device synced; cloud progression and performance are. Guest retains the original offline namespace.
- Return to the main menu to view saved progress. In a story-campaign result, return through the hub/menu.

Before each playtest deployment, set a distinct **Version** in Unity Player Settings (for example HW8-pretest-1 and HW8-retest-2). Each attempt records Application.version, so the analyzer can distinguish builds in one player's snapshot. Do not mix test and real human records under the same test player account.
