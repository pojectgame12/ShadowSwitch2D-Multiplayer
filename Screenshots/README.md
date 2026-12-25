# Unity Cloud verification — 21 December 2026

These are unmodified screenshots supplied by the developer from actual Unity testing, not simulated results.

| Evidence | Observation |
|---|---|
| [01 — Sign-up](01-signup.webp) | Account A created; zero attempts and no completed missions. |
| [02 — Save](02-cloud-save.webp) | Account A: cloud save successful; Tutorial completed (6.9 s), one recorded attempt. |
| [03 — Sign-in](03-login-restored-tutorial.webp) | Different account B: progress loaded, Tutorial completed (5.0 s), one recorded attempt. |
| [04 — Restore after Easy](04-login-restored-easy.webp) | Account B: progress loaded, Tutorial 5.0 s + Easy 4.1 s, two attempts; next mission Medium. |
| [05 — Dashboard player list](05-dashboard-player-data.webp) | Two distinct player records with 524 B and 923 B of data. |
| [06 — Dashboard save record](06-dashboard-save-record.webp) | Account B's default-access cloud data row, 923 B, with creation and last-saved times. |

The first two screenshots refer to account A; subsequent login screenshots refer to account B. These developer smoke tests must not be counted as new-player human playtests. The original screenshots contain pseudonymous player identifiers and, in screenshot 06, a partial write-lock value; review and conceal them in public copies if needed. Do not upload passwords or private credentials.

Published page: [Homework 8 on itch.io](https://projectgame12.itch.io/shadow-switch-2d-homework-8). Browser gameplay/cloud round-trip should be verified separately.
