# התחלה מהירה — ShadowSwitch 2D Multiplayer

הפרויקט מבוסס על הגיבוי של מטלה 8. הענף הפעיל הוא `multiplayer`.
המשחק המקורי נשמר בענף `homework8-backup`. תיקיות Library, Logs, Temp ועותק
מקונן ישן לא נכללו בקובץ ההפצה — Unity מייצרת מחדש את קבצי המטמון.

## לפני הבדיקה הראשונה

1. חלץ את הקובץ ZIP ופתח את התיקייה ב־Unity Hub (גרסה 6000.3.25f1).
2. צור אפליקציה מסוג Fusion ב־https://dashboard.photonengine.com/ והורד את
   חבילת Photon Fusion 2.1 הרשמית. ייבא את חבילת ה־UnityPackage לפרויקט.
   ה־SDK לא נמצא בגיבוי ולכן אינו כלול בקובץ הזה.
3. הזן את ה־App ID שלך בשדה App Id Fusion ב־Photon App Settings; השתמש
   באותו אזור (למשל eu) ובאותו App ID בשני המחשבים/ההרצות.
4. בתפריט Unity בחר:
   - Shadow Switch > Multiplayer > 1 - Enable Fusion scripts
   - המתן לסיום קומפילציה.
   - Shadow Switch > Multiplayer > 2 - Generate network prefab
   - Fusion > Network Project Config > Rebuild Object Table
   - Shadow Switch > Multiplayer > 3 - Validate source setup
5. פתח את הסצנה MainMenu והפעל. לחץ MULTIPLAYER RACE.
6. בהרצה הראשונה לחץ CREATE ROOM, ובהרצה שנייה הקלד את הקוד ולחץ JOIN ROOM.
   בדוק ששני השחקנים מתחילים לאחר הספירה לאחור ושהדמות הוורודה מסונכרנת.
7. בדוק את הניצחון וההפסד משני הצדדים, צלם תמונות מסך אמיתיות, והרץ את
   ShadowRaceTests ב־Unity Test Runner.

## הגשה

- בקובץ MULTIPLAYER.md מופיעים הוראות מלאות באנגלית ותיאור המנגנון.
- בקובץ MULTIPLAYER_TESTS.md יש רשימת בדיקות קבלה. כרגע הן מסומנות Pending ולא עברו הרצה.
- הוסף את המאגר המקומי הקיים ל־GitHub Desktop, ובחר לפרסם לענף multiplayer במאגר המיועד למטלה.
  אין לדחוף למאגר הישן של מטלה 6, שמוגדר כ־historical-homework6.
- בנה WebGL ופרסם ב־itch.io. הוסף את שני הקישורים בפועל ובדוק GitHub Actions.
- צילומי המסך הישנים הם ממטלה 8, לא הוכחה למטלת ריבוי המשתתפים.

**חשוב:** נכתבה תשתית Fusion אמיתית, אך עדיין לא בוצעו קומפילציה ב־Unity או
בדיקת רשת חיה עקב היעדר ה־SDK, App ID ו־Unity Editor בסביבה שבה הוכן הגיבוי.
