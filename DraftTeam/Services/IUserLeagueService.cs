using DraftTeam.DTOs;

namespace DraftTeam.Services
{
    public interface IUserLeagueService
    {
        Task AddUserToLeagueAsync(int userId, int leagueId);
        Task AddUserLeaguePicksAsync(int userId, int leagueId, AthleteIdsDto picks);
        Task<UserLeaguesResponseDto> GetLeaguesByOrganizerAsync(int userId);
        Task<UserLeaguesResponseDto> GetLeaguesByParticipantAsync(int userId);
    }
}
