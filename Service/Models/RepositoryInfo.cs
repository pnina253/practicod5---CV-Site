namespace Service.Models;

public class RepositoryInfo
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public List<string> Languages { get; init; } = new();
    public DateTimeOffset? LastCommitDate { get; init; }
    public int Stars { get; init; }
    public int? PullRequestsCount { get; init; }
    public string HtmlUrl { get; init; } = string.Empty;
    public string? Homepage { get; init; }
}
