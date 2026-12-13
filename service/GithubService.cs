using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using Octokit;
namespace service
{
    public class GithubService : IGithubService
    {
        private readonly GitHubClient _client;
        private readonly string _userName;

        // א. בנאי: יוצר את החיבור ל-GitHub
        public GithubService(IOptions<GithubOptions> options)
        {
            _userName = options.Value.UserName;
            _client = new GitHubClient(new Octokit.ProductHeaderValue("my-portfolio-app"))
            {
                Credentials = new Credentials(options.Value.Token)
            };
        }

        // ב. תיק העבודות
        public async Task<IReadOnlyList<RepositoryInfo>> GetPortfolioAsync()
        {
            var repos = await _client.Repository.GetAllForUser(_userName);
            var result = new List<RepositoryInfo>();

            foreach (var repo in repos)
            {
                var languages = await _client.Repository.GetAllLanguages(repo.Id);
                var pulls = await _client.PullRequest.GetAllForRepository(
                    repo.Id, new PullRequestRequest { State = ItemStateFilter.All });
                var lastCommit = await GetLastCommitDateAsync(repo.Id);

                result.Add(new RepositoryInfo(
                    repo.Name,
                    repo.HtmlUrl,
                    languages.Select(l => l.Name).ToList(),
                    lastCommit,
                    repo.StargazersCount,
                    pulls.Count));
            }

            return result;
        }

        // ג. חיפוש
        public async Task<IReadOnlyList<RepositorySummary>> SearchRepositoriesAsync(
            string? name = null, string? language = null, string? userName = null)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(name)) parts.Add(name);
            if (!string.IsNullOrWhiteSpace(language)) parts.Add($"language:{language}");
            if (!string.IsNullOrWhiteSpace(userName)) parts.Add($"user:{userName}");

            if (parts.Count == 0) return new List<RepositorySummary>();

            var request = new SearchRepositoriesRequest(string.Join(" ", parts));
            var response = await _client.Search.SearchRepo(request);

            return response.Items
                .Select(r => new RepositorySummary(r.Name, r.HtmlUrl, r.Language, r.StargazersCount))
                .ToList();
        }
        public async Task<DateTimeOffset?> GetLastActivityAsync()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _userName, new ApiOptions { PageSize = 1, PageCount = 1 });

            return events.FirstOrDefault()?.CreatedAt;
        }

        // ד. פונקציית עזר פרטית
        private async Task<DateTimeOffset?> GetLastCommitDateAsync(long repoId)
        {
            try
            {
                var commits = await _client.Repository.Commit.GetAll(
                    repoId, new ApiOptions { PageSize = 1, PageCount = 1 });
                return commits.FirstOrDefault()?.Commit.Author.Date;
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                return null; // ריפוזיטורי ריק
            }
        }

    }
}

