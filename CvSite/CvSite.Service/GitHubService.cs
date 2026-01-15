using Octokit;
using Microsoft.Extensions.Options; // ** נוסף
using System.Collections.Generic;
using System.Linq;

namespace CvSite.Service 
{
    public class GitHubService : IGitHubService
{
    private readonly GitHubClient _gitHubClient;

    // הקונסטרקטור מעודכן: מקבל את ההגדרות באמצעות IOptions<GitHubOptions>
    public GitHubService(IOptions<GitHubOptions> options)
    {
        var settings = options.Value;

        // יצירת GitHubClient באמצעות הטוקן והשם משתמש
        if (!string.IsNullOrWhiteSpace(settings.Token))
        {
            // הזדהות עם שם המשתמש והטוקן
            _gitHubClient = new GitHubClient(new ProductHeaderValue(settings.Username))
            {
                Credentials = new Credentials(settings.Token)
            };
        }
        else
        {
            // אם אין טוקן (בשימוש עבור SearchRepositories) - נשתמש בלקוח ציבורי
            _gitHubClient = new GitHubClient(new ProductHeaderValue("CvSiteApp"));
        }
    }

        // שאר הפונקציות נשארות כפי שהן
        public async Task<IReadOnlyList<PortfolioRepoItem>> GetPortfolioAsync()
        {
            // GetAllForCurrent דורש טוקן תקף בחשבון GitHubClient
            var repositories = await _gitHubClient.Repository.GetAllForCurrent();
            var portfolioList = new List<PortfolioRepoItem>();

            foreach (var repo in repositories)
            {
                // א. איסוף נתונים על שפות (מחזיר IReadOnlyList<RepositoryLanguage>)
                var repoLanguagesList = await _gitHubClient.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);

                // ב. המרת הרשימה למילון (Dictionary) כפי שמצפה PortfolioRepoItem
                var languagesDictionary = repoLanguagesList.ToDictionary(
                    lang => lang.Name,
                    lang => lang.NumberOfBytes
                );

                // ג. איסוף נתונים על Pull Requests פתוחים (Open)
                var pullRequestRequest = new PullRequestRequest
                {
                    State = ItemStateFilter.Open // ניתן לשנות ל-ItemStateFilter.All אם רוצים ספירה כוללת
                };
                var pullRequests = await _gitHubClient.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name, pullRequestRequest);

                portfolioList.Add(new PortfolioRepoItem
                {
                    Name = repo.Name,
                    HtmlUrl = repo.HtmlUrl,
                    // PushedAt הוא DateTimeOffset?, לכן משתמשים ב-?? כדי להבטיח ערך
                    LastCommit = repo.PushedAt ?? DateTimeOffset.MinValue,
                    StargazersCount = repo.StargazersCount,
                    MainLanguage = repo.Language ?? "N/A",
                    PullRequestsCount = pullRequests.Count, // מספר ה-Pull Requests הפתוחים
                    Languages = languagesDictionary // *** התיקון: מעביר את המילון שהומר ***
                });
            }

            return portfolioList;
        }
        public async Task<IReadOnlyDictionary<string, DateTimeOffset>> GetLastPushDatesAsync()
        {
            // משתמשים בפונקציה GetAllForCurrent כדי לשלוף את כל הרפוזטורים האישיים
            var repositories = await _gitHubClient.Repository.GetAllForCurrent();

            // ממירים את הרשימה למילון (Dictionary)
            // מפתח (Key) = שם הרפוזטורי
            // ערך (Value) = חותמת הזמן של ה-Push האחרון
            var pushDates = repositories
                .ToDictionary(
                    repo => repo.Name,
                    repo => repo.PushedAt ?? DateTimeOffset.MinValue // משתמשים ב-MinValue אם הערך Null
                );

            return pushDates;
        }
        // פונקציית החיפוש נשארת כפי שהיא (עם התיקון משלב קודם)
        // פונקציית החיפוש המתוקנת
        public async Task<SearchRepositoryResult> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        {
            var searchTerms = new List<string>();

            if (!string.IsNullOrWhiteSpace(repoName))
            {
                searchTerms.Add(repoName);
            }

            // הוספת סינון לפי שפה (בצורה language:csharp)
            if (!string.IsNullOrWhiteSpace(language))
            {
                searchTerms.Add($"language:{language}");
            }

            // הוספת סינון לפי משתמש (בצורה user:octocat)
            if (!string.IsNullOrWhiteSpace(userName))
            {
                searchTerms.Add($"user:{userName}");
            }

            // מחברים את כל חלקי החיפוש למחרוזת אחת
            var queryString = string.Join(" ", searchTerms);

            // אם אין מונחי חיפוש, נחזיר תוצאה ריקה או שגיאה
            if (string.IsNullOrWhiteSpace(queryString))
            {
                // אפשרות 1: להחזיר תוצאה ריקה אם אין קריטריון חיפוש
                return new SearchRepositoryResult();
            }

            var request = new SearchRepositoriesRequest(queryString); // *** התיקון: שימוש בבנאי (Constructor) ***

            // אין צורך להגדיר את Q שוב, כיוון שהוגדר בבנאי

            var result = await _gitHubClient.Search.SearchRepo(request);
            return result;

        }
    }
}