using Microsoft.AspNetCore.Mvc;
using service;

namespace myProject5.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GithubController : ControllerBase
{
    private readonly IGithubService _githubService;

    public GithubController(IGithubService githubService)
    {
        _githubService = githubService;
    }

    // GET api/github/portfolio
    [HttpGet("portfolio")]
    public async Task<ActionResult<IReadOnlyList<RepositoryInfo>>> GetPortfolio()
    {
        var portfolio = await _githubService.GetPortfolioAsync();
        return Ok(portfolio);
    }

    // GET api/github/search?name=...&language=...&userName=...
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<RepositorySummary>>> Search(
        [FromQuery] string? name,
        [FromQuery] string? language,
        [FromQuery] string? userName)
    {
        var results = await _githubService.SearchRepositoriesAsync(name, language, userName);
        return Ok(results);
    }
}