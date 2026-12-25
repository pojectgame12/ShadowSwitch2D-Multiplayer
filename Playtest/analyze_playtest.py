"""Analyze actual exported Cloud Save snapshots. No synthetic rows are inserted."""
import csv
import json
from collections import defaultdict
from pathlib import Path
from statistics import mean

ROOT = Path(__file__).resolve().parent
MISSIONS = ["Tutorial", "Easy", "Medium", "Hard"]
GROUPS = {"team", "outside"}


def read_csv(name):
    with (ROOT / name).open(newline="", encoding="utf-8-sig") as stream:
        return list(csv.DictReader(stream))


def write_csv(name, rows):
    if not rows:
        raise ValueError(f"No real records for {name}")
    with (ROOT / name).open("w", newline="", encoding="utf-8") as stream:
        writer = csv.DictWriter(stream, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)


def load_actual():
    participants = read_csv("participants.csv")
    feedback = read_csv("feedback.csv")
    notes = json.loads((ROOT / "report_notes.json").read_text(encoding="utf-8"))
    n = int(notes["team_size"])
    if n < 1:
        raise ValueError("Set the real positive team_size in report_notes.json.")
    if not participants or not feedback:
        raise ValueError("Real participant and feedback rows are required.")
    codes = set()
    attempts = []
    for participant in participants:
        code = participant["participant"].strip()
        if not code or code in codes or participant["group"] not in GROUPS or not participant["build"].strip():
            raise ValueError(f"Invalid participant row: {participant}")
        codes.add(code)
        filename = Path(participant["cloud_json"])
        if filename.name != str(filename) or filename.suffix.lower() != ".json":
            raise ValueError("Use a JSON filename inside CloudRecords/, not a path.")
        raw = json.loads((ROOT / "CloudRecords" / filename).read_text(encoding="utf-8"))
        if isinstance(raw, str):
            raw = json.loads(raw)
        if not isinstance(raw, dict) or raw.get("schema") != 1 or not raw.get("attempts"):
            raise ValueError(f"{code}: invalid or empty cloud snapshot.")
        if raw.get("totalAttempts", 0) > len(raw["attempts"]):
            print(f"Warning: {code}: only latest retained attempts are available.")
        seen = set()
        for run in raw["attempts"]:
            if run.get("id") in seen or not run.get("id"):
                raise ValueError(f"{code}: duplicated/missing run ID.")
            seen.add(run["id"])
            if run["mission"] not in MISSIONS or run["outcome"] not in {"won", "lost", "abandoned"}:
                raise ValueError(f"{code}: unknown mission or outcome.")
            if float(run["seconds"]) < 0 or int(run["recoveries"]) < 0:
                raise ValueError(f"{code}: invalid duration/recoveries.")
            attempts.append({
                "participant": code,
                "group": participant["group"],
                "familiarity": participant["familiarity"],
                "build": run.get("build") or participant["build"],
                **{k: run.get(k, "") for k in
                   ("id", "mission", "profile", "outcome", "seconds", "crystals", "required",
                    "recoveries", "bridgeActivations", "minimumEnergy", "finalEnergy", "seed", "finishedUtc")}
            })
        if participant["group"] == "team" and len(seen) < 2:
            raise ValueError(f"{code}: teammate must play several times (at least two recorded attempts).")
    team = sum(p["group"] == "team" for p in participants)
    outside = sum(p["group"] == "outside" for p in participants)
    if team != n or outside < n + 1:
        raise ValueError(f"Need all {n} team members and at least {n+1} outside testers; found {team}/{outside}.")
    if not any(p["group"] == "outside" and p["familiarity"].strip().lower() in
               {"new", "newcomer", "none", "first time"} for p in participants):
        raise ValueError("Include at least one actual newcomer; record familiarity as newcomer.")
    if not codes <= {row["participant"].strip() for row in feedback}:
        raise ValueError("Every participant must provide feedback.")
    for row in feedback:
        if row["participant"].strip() not in codes or any(not row[f"q{i}"].strip() for i in range(1,6)):
            raise ValueError("Feedback requires known participant and all five answers.")
        rating = int(row["difficulty_1_to_5"])
        if not 1 <= rating <= 5:
            raise ValueError("Difficulty rating must be 1–5.")
    return participants, feedback, attempts, notes


def analyze(attempts):
    buckets = defaultdict(list)
    for run in attempts:
        buckets[(run["build"], run["mission"], run["profile"], run["group"])].append(run)
    summaries = []
    for key, runs in sorted(buckets.items()):
        wins = [run for run in runs if run["outcome"] == "won"]
        energy = [float(run["finalEnergy"]) for run in wins if float(run.get("finalEnergy", -1)) >= 0]
        summaries.append(dict(zip(("build", "mission", "profile", "group"), key)) | {
            "participants": len({run["participant"] for run in runs}),
            "attempts": len(runs),
            "wins": len(wins),
            "abandoned": sum(run["outcome"] == "abandoned" for run in runs),
            "win_rate_percent": round(100 * len(wins) / len(runs), 1),
            "mean_win_seconds": round(mean(float(run["seconds"]) for run in wins), 2) if wins else "",
            "mean_recoveries": round(mean(int(run["recoveries"]) for run in runs), 2),
            "mean_final_win_energy": round(mean(energy), 2) if energy else ""
        })
    return summaries


def comparison(rows):
    grouped = defaultdict(dict)
    for row in rows:
        grouped[(row["build"], row["mission"], row["profile"])][row["group"]] = row
    result = []
    for condition, groups in sorted(grouped.items()):
        if not GROUPS <= groups.keys():
            continue
        team, other = groups["team"], groups["outside"]
        time_gap = (
            round(other["mean_win_seconds"] - team["mean_win_seconds"], 2)
            if other["mean_win_seconds"] != "" and team["mean_win_seconds"] != "" else "N/A"
        )
        result.append(dict(zip(("build","mission","profile"),condition)) | {
            "outside_minus_team_win_rate_pp": round(other["win_rate_percent"] - team["win_rate_percent"], 1),
            "outside_minus_team_win_time_s": time_gap,
            "outside_minus_team_recoveries": round(other["mean_recoveries"] - team["mean_recoveries"], 2)
        })
    return result


def main():
    participants, feedback, attempts, notes = load_actual()
    rows = analyze(attempts)
    write_csv("attempts.csv", attempts)
    write_csv("group_summary.csv", rows)
    gaps = comparison(rows)
    text = "# Matched-condition comparison\n\n"
    text += "Outside minus team. A negative win-rate gap and positive time/recovery gap may indicate greater newcomer difficulty. Repeated attempts are not independent; seeds and familiarity can confound comparisons.\n\n"
    if gaps:
        columns = list(gaps[0])
        text += "| " + " | ".join(columns) + " |\n| " + " | ".join(["---"] * len(columns)) + " |\n"
        for row in gaps:
            text += "| " + " | ".join(str(row[c]).replace("|", "/") for c in columns) + " |\n"
    else:
        text += "No matched group conditions. Collect comparable attempts before estimating a difficulty gap.\n"
    (ROOT / "comparison.md").write_text(text, encoding="utf-8")
    print(f"Validated {len(participants)} participants, {len(feedback)} feedback rows and {len(attempts)} real attempts.")


if __name__ == "__main__":
    try:
        main()
    except (ValueError, KeyError, OSError, TypeError) as exc:
        raise SystemExit(f"Cannot analyze: {exc}") from exc
