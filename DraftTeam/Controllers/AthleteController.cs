using DraftTeam.DTOs;
using DraftTeam.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DraftTeam.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AthleteController : ControllerBase
    {
        private readonly IAthleteService _athleteService;

        public AthleteController(IAthleteService athleteService)
        {
            _athleteService = athleteService;
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{leagueId}/create")]
        public async Task<IActionResult> CreateAthletes(int leagueId, [FromBody] CreateAthletesDto request)
        {
            await _athleteService.CreateAthletesAsync(leagueId, request.Athletes);
            return Ok(new { message = "Athletes created successfully." });
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{athleteId}/stats/{week}")]
        public async Task<IActionResult> AddAthleteStats(int athleteId, int week, [FromBody] AthleteStatsDto dto)
        {
            await _athleteService.AddAthleteStatsAsync(athleteId, week, dto);
            return Ok(new { message = "Athlete stats added successfully." });
        }

        [HttpGet("{leagueId}")]
        public async Task<IActionResult> GetAthletesByLeague(int leagueId)
        {
            var response = await _athleteService.GetAthletesByLeagueAsync(leagueId);
            return Ok(response);
        }

        [HttpGet("{leagueId}/week/{week}")]
        public async Task<IActionResult> GetAthleteWeeklyStats(int leagueId, int week)
        {
            var stats = await _athleteService.GetAthleteWeeklyStatsAsync(leagueId, week);
            return Ok(new AthleteWeeklyStatsResponseDto { LeagueId = leagueId, Week = week, Athletes = stats });
        }
    }
}
