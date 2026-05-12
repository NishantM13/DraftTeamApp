using DraftTeam.DTOs;

namespace DraftTeam.Services
{
    public interface IStatService
    {
        Task CreateStatsAsync(int leagueId, List<CreateStatDto> stats);
        Task<LeagueStatsResponseDto> GetStatsByLeagueAsync(int leagueId);
        Task CalculateResultsAsync(int leagueId, int week);
        Task<List<WeeklyScoresDto>> GetWeeklyScoresAsync(int leagueId);
    }
}
