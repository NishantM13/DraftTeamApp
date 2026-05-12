using DraftTeam.DTOs;
using DraftTeam.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DraftTeam.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LeagueController : ControllerBase
    {
        private readonly ILeagueService _leagueService;

        public LeagueController(ILeagueService leagueService)
        {
            _leagueService = leagueService;
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateLeague(CreateLeagueDto dto)
        {
            var result = await _leagueService.CreateLeagueAsync(dto);
            return Ok(result);
        }

        [HttpGet("{leagueId}")]
        public async Task<IActionResult> GetLeagueDetails(int leagueId)
        {
            var result = await _leagueService.GetLeagueDetailsAsync(leagueId);
            return Ok(result);
        }

        [HttpGet("discover/{userId}")]
        public async Task<IActionResult> DiscoverLeagues(int userId, string? code = null)
        {
            var leagues = await _leagueService.DiscoverLeaguesAsync(userId, code);
            return Ok(new UserLeaguesResponseDto { UserId = userId, Leagues = leagues });
        }
    }
}
