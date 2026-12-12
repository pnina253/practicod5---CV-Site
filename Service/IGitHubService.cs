using Service.Models;

namespace Service;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolioAsync();

    Task<List<RepositoryInfo>> SearchRepositoriesAsync(
        string? repoName = null, string? language = null, string? userName = null, int page = 1);

    Task<DateTimeOffset?> GetLastUserActivityAsync();
}
