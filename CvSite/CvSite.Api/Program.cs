using CvSite.Service;
using Octokit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection; // נדרש עבור GetRequiredService

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------
// ** התחלת שלב 6.4: חיבור Caching ורישום Services מחדש **
// ------------------------------------------------------------------

// 1. רישום שירותי Caching בזיכרון
builder.Services.AddMemoryCache();

// 2. רישום Options: מחברים את הגדרות GitHubSettings מקובץ secrets.json למחלקת GitHubOptions
builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection(GitHubOptions.GitHubSettings));

// 3. רישום GitHubService האמיתי כ-Transient
builder.Services.AddTransient<GitHubService>();

// 4. רישום IGitHubService כ-Scoped, באמצעות ה-Decorator (CachedGitHubService)
builder.Services.AddScoped<IGitHubService, CachedGitHubService>(provider =>
{
    // מזריק את ה-Service האמיתי ואת IMemoryCache לתוך ה-Decorator
    var concreteService = provider.GetRequiredService<GitHubService>();
    var cache = provider.GetRequiredService<IMemoryCache>();
    return new CachedGitHubService(concreteService, cache);
});

// ------------------------------------------------------------------
// ** סוף רישום Services **
// ------------------------------------------------------------------

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ------------------------------------------------------------------
// ** התחלת Endpoints - עדכון GetPortfolio **
// ------------------------------------------------------------------

// 1. GetPortfolio - מחזירה את תיק העבודות האישי של המשתמש (כעת עם Caching ונתונים מלאים)
app.MapGet("/api/portfolio", async (IGitHubService gitHubService) =>
{
    try
    {
        // gitHubService הוא ה-CachedGitHubService, שמטפל אוטומטית ב-Cache
        var repositories = await gitHubService.GetPortfolioAsync();

        // המיפוי משתמש כעת במאפיינים החדשים של PortfolioRepoItem
        var result = repositories.Select(repo => new
        {
            repo.Name,
            repo.HtmlUrl,
            repo.LastCommit,
            repo.StargazersCount,
            PullRequestsCount = repo.PullRequestsCount, // הוספת מספר ה-PRs
            MainLanguage = repo.MainLanguage,
            Languages = repo.Languages // הוספת אוסף השפות המלא
        }).ToList();

        return Results.Ok(result);
    }
    catch (AuthorizationException)
    {
        // מחזיר שגיאת 401 אם הטוקן לא תקין או חסרות הרשאות
        return Results.Unauthorized();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
}).WithOpenApi();


// 2. SearchRepositories - חיפוש רפוזטורים ציבוריים (ללא שינוי, ממשיך להשתמש ב-Service המקורי דרך ה-Decorator)
app.MapGet("/api/search", async (IGitHubService gitHubService, string? name, string? language, string? user) =>
{
    try
    {
        var searchResult = await gitHubService.SearchRepositoriesAsync(name, language, user);

        var result = searchResult.Items.Select(item => new
        {
            item.Name,
            item.HtmlUrl,
            item.Language,
            item.StargazersCount,
            OwnerUsername = item.Owner.Login
        }).ToList();

        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
}).WithOpenApi();

// ------------------------------------------------------------------
// ** סוף Endpoints **
// ------------------------------------------------------------------

app.Run();

// קוד הדוגמה של WeatherForecast הוסר.