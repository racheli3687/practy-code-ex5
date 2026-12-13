using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace service
{
    public interface IGithubService
    {
        Task<IReadOnlyList<RepositoryInfo>> GetPortfolioAsync();

        Task<IReadOnlyList<RepositorySummary>> SearchRepositoriesAsync(
            string? name = null,
            string? language = null,
            string? userName = null);
        Task<DateTimeOffset?> GetLastActivityAsync();
    }
}
