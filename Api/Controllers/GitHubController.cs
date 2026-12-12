using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.Models;

namespace Api.Controllers;

[ApiController]
[Route("api/github")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet("portfolio")]
    public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
    {
        return Ok(await _gitHubService.GetPortfolioAsync());
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<RepositoryInfo>>> SearchRepositories(
        [FromQuery, RegularExpression(@"[a-zA-Z0-9_.-]{1,100}")] string? repoName = null,
        [FromQuery, StringLength(60), RegularExpression(@"[\p{L}\p{N} #+_.()-]+")] string? language = null,
        [FromQuery, RegularExpression(@"[a-zA-Z0-9-]{1,39}")] string? userName = null,
        [FromQuery, Range(1, 20)] int page = 1)
    {
        return Ok(await _gitHubService.SearchRepositoriesAsync(repoName, language, userName, page));
    }
}
