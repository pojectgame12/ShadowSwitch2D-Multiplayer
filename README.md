# Shadow Switch 2D — Multiplayer branch

**Competitive race (two players) using Photon Fusion 2 Shared Mode**

- [Game mode, setup, controls and publishing](MULTIPLAYER.md)
- [Two-client acceptance checklist](MULTIPLAYER_TESTS.md)
- [Screenshot evidence plan](Screenshots/Multiplayer/README.md)

**Status:** Source prepared; official Photon SDK and Fusion App ID must be configured, then Unity compilation, live testing, screenshots, WebGL publishing and remote CI must be completed. This branch preserves previous Homework 8 content below. Its itch.io link is not the new multiplayer submission.

---

# Shadow Switch 2D — Homework 8

## Week 8 submission

- [Part A: dynamic game design](dynamic.md)
- [Part B: Unity Cloud authentication and saving](HOMEWORK8_CLOUD.md)
- [Part C: human playtest protocol and report](Playtest/README.md)
- [Homework 7 questions](PLAYTEST_QUESTIONS.md)

**Play the Homework 8 build:** [Shadow Switch 2D — itch.io](https://projectgame12.itch.io/shadow-switch-2d-homework-8)

**Status (21 December 2026):** Unity Cloud account creation, saving and restoring progress have been demonstrated in the Unity Editor. The Homework 8 WebGL build has been published; the public page is accessible. End-to-end browser gameplay and cloud integration checks, GitHub publication/CI verification and human playtests are not independently verified here. See [recorded evidence](Screenshots/README.md). Do not submit the blank report template as actual evidence.

## Previous work: Homework 7

[Previous build on itch.io](https://projectgame12.itch.io/shadow-switch-homework-6) · [Homework 6 documentation](https://github.com/pojectgame12/Homework6-ShadowSwitch2D/blob/23f5c64d31288cd596ef66571796808e559b6513/README.md)

## Game
Four selectable missions: Tutorial, Easy, Medium and Hard. The existing Shadow Switch game and art are retained. Aim the lamp to activate the bridge, collect the required crystals and reach the exit. See [implementation, controls and level details](README_HW7.md).

## Homework 7: playtesting
- [Five playtest questions](PLAYTEST_QUESTIONS.md)
- [Bot feedback and preliminary answers](BOT_FEEDBACK.md)
- [Actual measurements (18 trials)](BOT_MEASUREMENTS.csv)
- [PlayMode test suite](Assets/Tests/PlayMode/BotPlayModeTests.cs) · [EditMode tests](Assets/Tests/Editor/ShadowSwitch2DTests.cs)

The bots use the game's ordinary input mechanisms and observe gameplay events. Test code depends on the game, not the reverse. No forced wins or teleportation are used by the bots.

## Recorded local verification
- EditMode: 13/13 in the earlier run; final rerun pending.
- PlayMode: final suite passed according to the user's local Unity run; the attached measurements record 18 trials. Simple: 2/4; advanced: 14/14. The advanced bot completed all four levels; the simple bot did not finish Medium and lost Hard.
- These preliminary experiments do not establish optimal balance or verify every randomized layout.

## Run and submission
Open the existing project in Unity 6000.3.25f1. See [the detailed instructions](README_HW7.md) for the scene and controls. Export final Unity XML results, verify all four missions in the Web build, commit source and actual reports, confirm the unchanged course linter passes on the final commit, and verify the published itch.io link. The Homework 8 itch.io page is published; verify gameplay and cloud round-trip in the deployed build on a WebGL-capable browser. The final push and linter result still require confirmation.
