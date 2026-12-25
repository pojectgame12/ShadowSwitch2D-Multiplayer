"""Make the actual course PDF only after authentic data and notes have been entered."""
from html import escape
from reportlab.lib import colors
from reportlab.lib.enums import TA_LEFT
from reportlab.lib.pagesizes import A4, landscape
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import mm
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle
from analyze_playtest import ROOT, load_actual, analyze, comparison

styles = getSampleStyleSheet()
styles.add(ParagraphStyle(name="CellText", fontName="Helvetica", fontSize=8.5, leading=11, alignment=TA_LEFT))
styles.add(ParagraphStyle(name="HeaderCell", parent=styles["CellText"], fontName="Helvetica-Bold", textColor=colors.white))
styles["Normal"].fontSize = 10
styles["Normal"].leading = 14
styles["Title"].textColor = colors.HexColor("#172A46")
styles["Heading2"].textColor = colors.HexColor("#172A46")


def p(s, style="Normal"):
    return Paragraph(escape(str(s)).replace("\n", "<br/>"), styles[style])


def table(headers, data, widths):
    rows = [[p(x, "HeaderCell") for x in headers]] + [[p(x if x != "" else "N/A", "CellText") for x in row] for row in data]
    t = Table(rows, colWidths=[x * mm for x in widths], repeatRows=1, hAlign="LEFT")
    t.setStyle(TableStyle([
        ("BACKGROUND", (0,0), (-1,0), colors.HexColor("#172A46")),
        ("ROWBACKGROUNDS", (0,1), (-1,-1), [colors.white, colors.HexColor("#EEF4F7")]),
        ("VALIGN", (0,0), (-1,-1), "TOP"), ("TOPPADDING", (0,0), (-1,-1), 6),
        ("BOTTOMPADDING", (0,0), (-1,-1), 6),
        ("LINEBELOW", (0,0), (-1,0), 1, colors.HexColor("#268080")),
    ]))
    return t


def footer(canvas, doc):
    canvas.setFont("Helvetica", 8)
    canvas.setFillColor(colors.HexColor("#52647C"))
    canvas.drawString(16*mm, 9*mm, "Homework 8  |  Human playtesting")
    canvas.drawRightString(landscape(A4)[0]-16*mm, 9*mm, f"Page {doc.page}")


def main():
    participants, feedback, attempts, notes = load_actual()
    required = ["game", "date", "method", "comparison_interpretation", "improvements_applied",
                "retest_results", "limitations", "source_url", "itch_url"]
    if any(not str(notes.get(key, "")).strip() for key in required):
        raise ValueError("Complete every field in report_notes.json with actual information.")
    result = analyze(attempts)
    gaps = comparison(result)
    if not gaps:
        raise ValueError("Collect at least one matched condition for team and outside players.")
    story = [p(notes["game"] + " - Human Playtest Report", "Title"),
             p("Homework 8 | " + notes["date"]), Spacer(1, 8*mm),
             p("1. Method", "Heading2"),
             p(f"Team size: {notes['team_size']}. Participants: {len(participants)}. Recorded attempts: {len(attempts)}."),
             p(notes["method"]), Spacer(1, 4*mm),
             table(["Participant","Group","Familiarity","Build","Notes"],
                   [[r["participant"],r["group"],r["familiarity"],r["build"],r["notes"]] for r in participants],
                   [32,28,32,45,123]), Spacer(1, 5*mm), p("2. Player feedback", "Heading2")]
    feedback_rows = []
    for r in feedback:
        context = f"{r['participant']} / {r['mission']} / {r['profile']} / {r['build']}"
        feedback_rows.extend([[context if i == 1 else "", f"Q{i}", r[f"q{i}"]] for i in range(1,6)])
        feedback_rows += [["","Difficulty (1-5)",r["difficulty_1_to_5"]],["","Observations",r["observations"]],["","Suggestions",r["suggestions"]]]
    story += [p("Q1-Q5 refer to the original Homework 7 question file."),
              table(["Player / condition", "Question", "Observed or reported answer"],feedback_rows,[71,33,156]),
              Spacer(1,5*mm), p("3. Cloud results", "Heading2")]
    story += [table(["Build","Mission","Profile","Group","People","Runs","Wins","Aband.","Win %","Win s","Recov.","Energy"],
                   [[r[k] for k in ("build","mission","profile","group","participants","attempts","wins",
                                    "abandoned","win_rate_percent","mean_win_seconds","mean_recoveries","mean_final_win_energy")]
                    for r in result], [39,28,28,23,14,14,14,18,18,20,20,20]),
              p("Win rate includes all recorded ended attempts; time and energy average successful runs. N/A = not measured or no wins."),
              Spacer(1,4*mm), table(["Build","Mission","Profile","Outside - team win rate (pp)","Outside - team time (s)","Outside - team recoveries"],
                                    [list(r.values()) for r in gaps],[50,40,40,45,45,40]),
              p(notes["comparison_interpretation"]), p("4. Changes made and retest", "Heading2"),
              p(notes["improvements_applied"]), p(notes["retest_results"]),
              p("5. Limitations and links", "Heading2"), p(notes["limitations"]),
              p("Source: " + notes["source_url"]),p("Browser build: " + notes["itch_url"])]
    output = ROOT / "Playtest_Report.pdf"
    SimpleDocTemplate(str(output), pagesize=landscape(A4), leftMargin=16*mm, rightMargin=16*mm,
                      topMargin=13*mm, bottomMargin=17*mm, title=notes["game"] + " Playtest Report").build(story, onFirstPage=footer, onLaterPages=footer)
    print(output)


if __name__ == "__main__":
    try:
        main()
    except (ValueError, KeyError, OSError, TypeError) as exc:
        raise SystemExit(f"Cannot create report: {exc}") from exc
