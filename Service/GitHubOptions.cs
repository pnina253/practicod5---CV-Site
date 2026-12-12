namespace Service;

public class GitHubOptions
{
    public string Username { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public bool CheckActivityOnCacheHit { get; set; }
}
