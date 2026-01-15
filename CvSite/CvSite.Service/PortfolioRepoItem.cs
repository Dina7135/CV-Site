using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CvSite.Service
{
    public class PortfolioRepoItem
    {
        public string Name { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
        public DateTimeOffset LastCommit { get; set; }
        public int StargazersCount { get; set; }
        public int PullRequestsCount { get; set; } // חדש
        public string MainLanguage { get; set; } = string.Empty;
        public IReadOnlyDictionary<string, long> Languages { get; set; } = new Dictionary<string, long>(); // חדש
    }
}
