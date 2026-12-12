using Octokit;

namespace Service;

internal class PublicRepositorySearchRequest : SearchRepositoriesRequest
{
    private readonly string? _language;

    public PublicRepositorySearchRequest(string? repoName, string? language)
        : base(string.IsNullOrWhiteSpace(repoName) ? "stars:>=0" : $"\"{repoName.Trim()}\"")
    {
        if (!string.IsNullOrWhiteSpace(repoName))
            In = new[] { InQualifier.Name };

        Fork = ForkQualifier.IncludeForks;
        _language = language?.Trim();
    }

    public override IReadOnlyList<string> MergedQualifiers()
    {
        var qualifiers = base.MergedQualifiers().ToList();
        qualifiers.Add("is:public");

        // GitHub מקבל גם שמות שפות שלא קיימים ב-enum של Octokit.
        if (!string.IsNullOrWhiteSpace(_language))
            qualifiers.Add($"language:\"{_language}\"");

        return qualifiers;
    }
}
