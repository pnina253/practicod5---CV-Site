using System.Net;
using Microsoft.Extensions.Options;
using Octokit;
using Service.Models;

namespace Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _portfolioClient;
    private readonly GitHubClient _searchClient = new(new ProductHeaderValue("CvSite"));
    private readonly string _username;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        var settings = options.Value;
        _username = settings.Username.Trim();
        _portfolioClient = new GitHubClient(new ProductHeaderValue("CvSite"))
        {
            Credentials = new Credentials(settings.Token.Trim())
        };
    }

    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        var repositories = await _portfolioClient.Repository.GetAllForCurrent();
        var portfolio = new List<RepositoryInfo>();

        // תיק העבודות פתוח לציבור, ולכן מציג רק מאגרים ציבוריים של בעלת האתר.
        foreach (var repo in repositories.Where(repo => !repo.Private &&
            string.Equals(repo.Owner.Login, _username, StringComparison.OrdinalIgnoreCase)))
        {
            portfolio.Add(await BuildRepositoryInfoAsync(repo));
        }

        return portfolio;
    }

    private async Task<RepositoryInfo> BuildRepositoryInfoAsync(Repository repo)
    {
        var languages = await _portfolioClient.Repository.GetAllLanguages(repo.Id);

        DateTimeOffset? lastCommitDate = null;
        if (!string.IsNullOrWhiteSpace(repo.DefaultBranch))
        {
            try
            {
                var commits = await _portfolioClient.Repository.Commit.GetAll(
                    repo.Id, new CommitRequest { Sha = repo.DefaultBranch },
                    new ApiOptions { PageSize = 1, PageCount = 1 });
                lastCommitDate = commits.FirstOrDefault()?.Commit.Committer?.Date;
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                // במאגר ריק אין תאריך קומיט.
            }
        }

        var pullRequests = await _portfolioClient.PullRequest.GetAllForRepository(
            repo.Id, new PullRequestRequest { State = ItemStateFilter.All });

        return new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = languages.Select(language => language.Name).ToList(),
            LastCommitDate = lastCommitDate,
            Stars = repo.StargazersCount,
            PullRequestsCount = pullRequests.Count,
            HtmlUrl = repo.HtmlUrl,
            Homepage = repo.Homepage
        };
    }

    public async Task<List<RepositoryInfo>> SearchRepositoriesAsync(
        string? repoName = null, string? language = null, string? userName = null, int page = 1)
    {
        var request = new PublicRepositorySearchRequest(repoName, language)
        {
            User = userName?.Trim(),
            Page = page,
            PerPage = 50
        };

        var result = await _searchClient.Search.SearchRepo(request);

        return result.Items.Where(repo => !repo.Private).Select(repo => new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = repo.Language is null ? new List<string>() : new List<string> { repo.Language },
            Stars = repo.StargazersCount,
            HtmlUrl = repo.HtmlUrl,
            Homepage = repo.Homepage
        }).ToList();
    }

    public async Task<DateTimeOffset?> GetLastUserActivityAsync()
    {
        var events = await _portfolioClient.Activity.Events.GetAllUserPerformed(
            _username, new ApiOptions { PageSize = 1, PageCount = 1 });

        return events.FirstOrDefault()?.CreatedAt;
    }
}
