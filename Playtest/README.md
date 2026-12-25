# Part C — Human playtesting (complete after deploying the game)

## Before the test
1. Record team size N. Recruit every teammate plus at least N+1 people outside the course, including people who have never played the game. If N=1, that means the one teammate plus at least two external players. Each teammate must play several times.
2. Assign pseudonymous codes T01, T02, ... and E01, E02, ...; use a unique test account per person. Do not collect passwords or identifying personal data. Record familiarity and test build/commit. Set a distinct Unity Player Version for the initial test and every retest; the Cloud Save record stores Application.version per attempt.
3. Give participants the same starting instructions and level sequence; avoid explaining solutions that would bias the newcomer group. Ask them to play Tutorial/Easy/Medium/Hard where feasible. Record order, attempts, quits and observed issues; allow repeated attempts. For comparisons, use matching mission, profile and preferably seed.
4. Ask all five original Homework 7 questions, together with perceived difficulty (1–5), clarity, frustration and suggestions. The questions in ../PLAYTEST_QUESTIONS.md specify candidate parameters. Ask each player about the actual tested values; if comparing variants, record build/version and use both values consistently. Do not claim a comparison that was not performed.

## Files to complete
- `participants.csv`: one row per actual player, with pseudonym, team/outside group, familiarity, JSON snapshot filename, build and notes.
- `feedback.csv`: one row per participant/mission feedback session, answering Q1–Q5 and recording real observations. See ../PLAYTEST_QUESTIONS.md for the exact original questions.
- `CloudRecords/`: save each participant's actual JSON progress snapshot as e.g. T01.json. In Unity Dashboard > Cloud Save > Player Data, locate the recorded player ID and copy the JSON value of the game's save key into a file. If shown as an escaped JSON string, keep it as-is; the analyzer accepts JSON strings or objects. Never include credentials.
- `report_notes.json`: replace empty fields with actual process, group comparison interpretation, changes applied, retest results and limitations. Do not invent text or metrics.
- `REPORT_TEMPLATE.pdf` and `REPORT_TEMPLATE.md`: blank planning/report template, NOT actual playtest evidence. Use them as a structure for the completed report.

## Analyze and create the real report
Run the following from this Playtest directory with Python 3:
```bash
python analyze_playtest.py
```
The script validates participant groups and real snapshot/feedback files, outputs `attempts.csv` and `group_summary.csv` (stratified by mission/profile), and writes `comparison.md`. It reports success rate among all ended attempts (including abandoned), mean successful time, mean recoveries and energy if that variant measures it. Compare matched conditions and the exact difficulty gap, but note the small sample size and repeated attempts within players. Inspect the output, change the game based on actual feedback and retest. Clearly distinguish pre-change and post-change builds; do not pool distinct builds in analysis.

Then edit REPORT_TEMPLATE.md with real data and export as `Playtest_Report.pdf` (Word/Markdown editor or the optional generator):
```bash
python -m pip install reportlab
python make_playtest_report.py
```
The generator requires actual feedback/participant data and all report notes; it refuses to treat absent observations as results. Review the PDF after generating it. Commit the final PDF to GitHub and upload it to Moodle. Include screenshots of real cloud evidence only when safe to share. No participant-level credentials or unnecessary private IDs should be published.
