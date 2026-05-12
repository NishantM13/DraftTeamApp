using DraftTeam.DTOs;

namespace DraftTeam.Services
{
    public interface IAthleteService
    {
        Task CreateAthletesAsync(int leagueId, List<CreateAthleteDto> athletes);
        Task AddAthleteStatsAsync(int athleteId, int week, AthleteStatsDto dto);
        Task<LeagueAthletesResponseDto> GetAthletesByLeagueAsync(int leagueId);
        Task<List<AthleteWeeklyStatsDto>> GetAthleteWeeklyStatsAsync(int leagueId, int week);
    }
}
