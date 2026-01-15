namespace CvSite.Service
{
    // המחלקה מייצגת את החלק "GitHubSettings" בקובץ secrets.json
    public class GitHubOptions
    {
        public const string GitHubSettings = "GitHubSettings";
        public string Username { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}