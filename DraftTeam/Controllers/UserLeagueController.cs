using DraftTeam.DTOs;
using DraftTeam.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DraftTeam.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserLeagueController : ControllerBase
    {
        private readonly IUserLeagueService _userLeagueService;

        public UserLeagueController(IUserLeagueService userLeagueService)
        {
            _userLeagueService = userLeagueService;
        }

        [HttpPost("{leagueId}/join/{userId}")]
        public async Task<IActionResult> AddUserToLeague(int userId, int leagueId)
        {
            await _userLeagueService.AddUserToLeagueAsync(userId, leagueId);
            return Ok(new { message = "User added to league successfully." });
        }

        [HttpPost("{leagueId}/users/{userId}/picks")]
        public async Task<IActionResult> AddUserLeaguePicks(int leagueId, int userId, [FromBody] AthleteIdsDto picks)
        {
            await _userLeagueService.AddUserLeaguePicksAsync(userId, leagueId, picks);
            return Ok(new { message = "Picks saved successfully." });
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("organized/{userId}")]
        public async Task<IActionResult> GetLeaguesByOrganizer(int userId)
        {
            var response = await _userLeagueService.GetLeaguesByOrganizerAsync(userId);
            return Ok(response);
        }

        [HttpGet("joined/{userId}")]
        public async Task<IActionResult> GetLeaguesByParticipant(int userId)
        {
            var response = await _userLeagueService.GetLeaguesByParticipantAsync(userId);
            return Ok(response);
        }
    }
}
