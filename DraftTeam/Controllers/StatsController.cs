using DraftTeam.DTOs;
using DraftTeam.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DraftTeam.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        private readonly IStatService _statService;

        public StatsController(IStatService statService)
        {
            _statService = statService;
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{leagueId}/create")]
        public async Task<IActionResult> CreateStats(int leagueId, [FromBody] CreateStatsDto request)
        {
            await _statService.CreateStatsAsync(leagueId, request.Stats);
            return Ok(new { message = "Stats created successfully." });
        }

        [HttpGet("{leagueId}")]
        public async Task<IActionResult> GetStatsByLeague(int leagueId)
        {
            var response = await _statService.GetStatsByLeagueAsync(leagueId);
            return Ok(response);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{leagueId}/calculate/{week}")]
        public async Task<IActionResult> CalculateResults(int leagueId, int week)
        {
            await _statService.CalculateResultsAsync(leagueId, week);
            return Ok(new { message = "Results calculated successfully." });
        }

        [HttpGet("{leagueId}/scoreboard")]
        public async Task<IActionResult> GetWeeklyScores(int leagueId)
        {
            var scores = await _statService.GetWeeklyScoresAsync(leagueId);
            return Ok(new WeeklyScoresResponseDto { LeagueId = leagueId, Players = scores });
        }
    }
}
