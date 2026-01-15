using Octokit;

namespace CvSite.Service
{
    public interface IGitHubService
    {
        // שונתה המחלקה המוחזרת ל-PortfolioRepoItem
        Task<IReadOnlyList<PortfolioRepoItem>> GetPortfolioAsync();
        Task<IReadOnlyDictionary<string, DateTimeOffset>> GetLastPushDatesAsync();
        Task<SearchRepositoryResult> SearchRepositoriesAsync(string? repoName, string? language, string? userName);
    }
}