# בנייה ל-Android – קובץ APK

## 1. התקנת סביבת העבודה
ב-Unity Hub → Installs → Unity 6000.3.25f1 → Add modules, התקינו Android Build Support, Android SDK & NDK Tools ו-OpenJDK אם אינם מותקנים.

## 2. פתיחת הפרויקט
פתחו את הפרויקט המעודכן; המתינו לסיום הקומפילציה. בדקו שה-Photon Fusion App ID הקיים שלכם עדיין מוגדר תחת Fusion Hub. הארכיון מכיל את SDK Fusion ו-RacePeer אך אינו מכיל את קובץ App ID המקומי. בפתיחה חדשה יש להגדיר את אותו החשבון וה-App ID של הפרויקט הקודם.

## 3. יצירת APK
- File → Build Profiles → Android → Switch Platform (אם טרם הוחלף).
- ודאו כי MainMenu היא הסצנה הראשונה ו-ShadowRace כלולה ברשימת הסצנות. הפקודה החדשה משתמשת בכל הסצנות המסומנות ב-EditorBuildSettings, לא בייצוא הישן של Homework 3/4.
- בתפריט Unity: **Shadow Switch → Homework 10 → Build Android APK**.
- אם הפקודה החליפה פלטפורמה, המתינו לקומפילציה והפעילו אותה שוב.
- הפקודה מגדירה Landscape, APK (לא AAB), IL2CPP ו-ARM64; אם אין מזהה חבילה מתאים, מגדירה com.shadowswitch.game. ניתן להשאיר מזהה קיים של הפרויקט. היא אינה מחליפה חתימה מותאמת או מפתחות.
- רק בהצלחה של Unity יופיע: `Builds/Android/ShadowSwitch2D.apk`.

## 4. בדיקת מכשיר
העתיקו את ה-APK למכשיר Android והתקינו בהתאם להגדרות המכשיר. בדקו מסכי תפריט, Tutorial, רמה רגילה ומולטיפלייר. בצעו בדיקת שני מכשירים לפי תכנית הבדיקות. APK עם חתימה שונה מהתקנה קיימת עשוי לדרוש שימוש בגרסת ההתקנה הקודמת או הסרתה (גבו נתונים קודם).

## 5. העלאה ל-itch.io
התחברו לדף https://projectgame12.itch.io/shadowswitch-2d-multiplayer, לחצו Edit game → Upload files והעלו את **ה-APK שנוצר בפועל**. סמנו Android והקפידו לא להסיר את ה-WebGL הקיים. בדקו שהקובץ מוצע להורדה מהדף.

אין APK בנוי בארכיון זה, מפני שמנוע Unity וכלי Android אינם זמינים כאן.
