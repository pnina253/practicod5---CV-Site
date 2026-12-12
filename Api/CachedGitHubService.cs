using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Service;
using Service.Models;

namespace Api;

public class CachedGitHubService : IGitHubService
{
    private const string PortfolioCacheKey = "github-portfolio";
    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;
    private readonly bool _checkActivityOnCacheHit;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private record CachedPortfolio(List<RepositoryInfo> Data, DateTimeOffset? LastActivity);

    public CachedGitHubService(
        IGitHubService inner, IMemoryCache cache, IOptions<GitHubOptions> options)
    {
        _inner = inner;
        _cache = cache;
        _checkActivityOnCacheHit = options.Value.CheckActivityOnCacheHit;
    }

    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        await _refreshLock.WaitAsync();
        try
        {
            var lastActivity = _checkActivityOnCacheHit
                ? await GetLastUserActivityAsync()
                : null;

            if (_cache.TryGetValue(PortfolioCacheKey, out CachedPortfolio? cached) &&
                cached is not null &&
                (lastActivity is null || lastActivity <= cached.LastActivity))
            {
                return cached.Data;
            }

            var portfolio = await _inner.GetPortfolioAsync();

            // זמן הפעילות נמדד לפני שליפת המאגרים כדי לזהות עדכון בזמן השליפה.
            _cache.Set(PortfolioCacheKey, new CachedPortfolio(portfolio, lastActivity),
                TimeSpan.FromMinutes(5));

            return portfolio;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public Task<List<RepositoryInfo>> SearchRepositoriesAsync(
        string? repoName = null, string? language = null, string? userName = null, int page = 1)
        => _inner.SearchRepositoriesAsync(repoName, language, userName, page);

    public Task<DateTimeOffset?> GetLastUserActivityAsync()
        => _inner.GetLastUserActivityAsync();
}
