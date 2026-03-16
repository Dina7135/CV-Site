# 🚀 GitHub Portfolio API | .NET 9 Backend

מנוע Backend עוצמתי המאפשר למפתחים להפוך את חשבון ה-GitHub שלהם לפורטפוליו חי ודינמי. המערכת שואבת נתונים בזמן אמת, מבצעת אופטימיזציה לביצועים ומספקת ממשק API נקי לחיפוש וניהול Repositories.

---

## 🌟 יכולות מרכזיות
* **סנכרון מלא עם GitHub:** שליפת נתונים מפורטים (שפות, כוכבים, Pull Requests, קומיטים אחרונים) באמצעות ספריית **Octokit**.
* **מנוע חיפוש מתקדם:** חיפוש ב-Public Repositories עם סינונים מורכבים לפי שפת פיתוח, משתמש ושם פרויקט.
* **אופטימיזציה של ביצועים:** שימוש ב-**In-memory Caching** למניעת קריאות מיותרות ל-API החיצוני ושיפור זמני תגובה.
* **ניהול נתונים חכם:** מנגנון לניקוי Cache אוטומטי ובדיקת שינויים (Activity-based) לשמירה על טריות הנתונים.

---

## 🛠 טכנולוגיות וארכיטקטורה
* **Framework:** .NET 9 Web API
* **Integration:** Octokit.net (GitHub API Client)
* **Design Patterns:** * **Decorator Pattern:** להפרדת לוגיקת ה-Caching מהלוגיקה העסקית.
    * **Options Pattern:** להזרקת הגדרות בצורה מודולרית (Dependency Injection).
* **Tools:** * **Scrutor:** לרישום דינמי של Decorators.
    * **User Secrets:** לניהול מאובטח של Tokens ומידע רגיש.

---

## 🏗 מבנה הפרויקט
הקוד בנוי בצורה מודולרית להפרדת אחריות (Separation of Concerns):
1. **Class Library (Service):** מכיל את הלוגיקה של ההתחברות ל-GitHub והטיפול בנתונים.
2. **Web API:** מספק את ה-Endpoints, מנהל את ה-Middleware ומבצע את ה-Caching.

---

## 🔒 אבטחה (Security)
המערכת נבנתה עם דגש על אבטחת מידע:
* שימוש ב-**Personal Access Tokens** להזדהות מול GitHub.
* הפרדה מוחלטת של סודות מהקוד באמצעות `secrets.json` ומשתני סביבה (Environment Variables) למניעת דליפת מידע ב-Git.

---

## 🚀 איך מריצים?

1. שכללו (Clone) את הפרויקט למחשב המקומי:
   ```bash
   git clone [https://github.com/YourUsername/YourRepoName.git](https://github.com/YourUsername/YourRepoName.git)
צרו טוקן אישי (PAT) ב-GitHub.

הגדירו את הטוקן ב-User Secrets:

Bash
dotnet user-secrets set "GitHubSettings:Token" "your_token_here"
הריצו את הפרויקט:

Bash
dotnet run
📬 צרו קשר
דינה גינזבורג GitHub Profile | dg0533137135@gmail.com
