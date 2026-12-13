using service;
using Microsoft.Extensions.Caching.Memory;

namespace myProject5.api.cache
{
    public class GithubCachedService: IGithubService
    {

        private record CachedPortfolio(
    IReadOnlyList<RepositoryInfo> Data,
    DateTimeOffset? LastActivity);
        private readonly IGithubService _githubService;
        private readonly IMemoryCache _cache;

        public GithubCachedService(IGithubService githubService, IMemoryCache cache )
        {
            _githubService = githubService;
            _cache = cache;
        }

        public async Task<IReadOnlyList<RepositoryInfo>> GetPortfolioAsync()
        {
            const string key = "portfolio";

            // 1. שואלים את GitHub: מתי הייתה הפעולה האחרונה?
            var currentActivity = await _githubService.GetLastActivityAsync();

            // 2. אם יש ב-Cache נתונים והפעילות לא השתנתה, מחזירים אותם
            if (_cache.TryGetValue(key, out CachedPortfolio? cached)
                && cached != null
                && cached.LastActivity == currentActivity)
            {
                return cached.Data;
            }

            // 3. אחרת שולפים מחדש ושומרים יחד עם תאריך הפעילות
            var portfolio = await _githubService.GetPortfolioAsync();
            _cache.Set(key, new CachedPortfolio(portfolio, currentActivity));

            return portfolio;
        }

        public Task<IReadOnlyList<RepositorySummary>> SearchRepositoriesAsync(
            string? name = null,
            string? language = null,
            string? userName = null)
        {
            return _githubService.SearchRepositoriesAsync(name, language, userName);
        }
        public Task<DateTimeOffset?> GetLastActivityAsync()
        {
            return _githubService.GetLastActivityAsync();
        }
    }
}
