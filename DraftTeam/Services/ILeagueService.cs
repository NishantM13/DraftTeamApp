using DraftTeam.DTOs;
using DraftTeam.Models;

namespace DraftTeam.Services
{
    public interface ILeagueService
    {
        Task<LeagueResponseDto> CreateLeagueAsync(CreateLeagueDto dto);
        Task<LeagueResponseDto> GetLeagueDetailsAsync(int leagueId);
        Task<List<LeagueResponseDto>> DiscoverLeaguesAsync(int userId, string? code);
    }
}
