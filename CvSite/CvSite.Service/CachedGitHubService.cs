using Microsoft.Extensions.Caching.Memory;
using Octokit;

namespace CvSite.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _decorated;
        private readonly IMemoryCache _memoryCache;
        private const string PortfolioCacheKey = "GitHubPortfolio"; // מפתח ה-Cache
        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5); // זמן ריענון
        public Task<IReadOnlyDictionary<string, DateTimeOffset>> GetLastPushDatesAsync()
        {
            return _decorated.GetLastPushDatesAsync();
        }
        public CachedGitHubService(IGitHubService decorated, IMemoryCache memoryCache)
        {
            _decorated = decorated;
            _memoryCache = memoryCache;
        }

        public async Task<IReadOnlyList<PortfolioRepoItem>> GetPortfolioAsync()
        {
            // 1. נסיון שליפה ראשוני מה-Cache
            if (_memoryCache.TryGetValue(PortfolioCacheKey, out IReadOnlyList<PortfolioRepoItem>? cachedPortfolio))
            {
                // ** הנתונים קיימים ב-Cache - מתחילים בבדיקת עדכון **

                // 2. קריאה מהירה ל-GitHub לבדיקת חותמות הזמן העדכניות
                var currentPushDates = await _decorated.GetLastPushDatesAsync();

                // 3. השוואת חותמות הזמן
                bool cacheIsStale = false;

                // עוברים על הפורטפוליו השמור במטמון
                foreach (var cachedRepo in cachedPortfolio!)
                {
                    // מנסים למצוא את התאריך העדכני שלו מול GitHub
                    if (currentPushDates.TryGetValue(cachedRepo.Name, out DateTimeOffset latestPushDate))
                    {
                        // אם התאריך המעודכן גדול יותר מהתאריך השמור (כלומר, היה Push חדש)
                        if (latestPushDate > cachedRepo.LastCommit)
                        {
                            cacheIsStale = true;
                            break; // מספיק שאחד לא עדכני כדי שכל ה-Cache יהיה מיושן
                        }
                    }
                    // אם רפוזטורי קיים ב-Cache אבל לא נמצא יותר (נמחק), גם נבצע ריענון
                    else
                    {
                        cacheIsStale = true;
                        break;
                    }
                }

                // 4. החלטה: האם צריך לרענן?
                if (!cacheIsStale)
                {
                    // אם הכל עדכני, מחזירים מה-Cache וגומרים
                    return cachedPortfolio!;
                }
                // אם ה-Cache מיושן (Stale), נמשיך לבדיקה הבאה ונרענן (שלב 5)
            }

            // 5. אם אין ב-Cache, או שה-Cache מיושן (Stale) - שלוף את הנתונים המלאים
            var portfolio = await _decorated.GetPortfolioAsync();

            // 6. שמירה ב-Cache: חשוב - כאן לא מגדירים זמן תפוגה מוחלט (Absolute Expiration)
            // ה-Cache יישאר בזיכרון עד שהמערכת תחליט לנקות אותו מסיבות לחץ זיכרון (Memory Pressure)
            _memoryCache.Set(PortfolioCacheKey, portfolio);

            return portfolio;
        }
        // הפונקציה Search אינה מוטמעת ב-Cache מכיוון שהיא משתנה תדיר
        public Task<SearchRepositoryResult> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        {
            return _decorated.SearchRepositoriesAsync(repoName, language, userName);
        }
    }
}