using DraftTeam.Data;
using DraftTeam.DTOs;
using DraftTeam.Models;
using Microsoft.EntityFrameworkCore;

namespace DraftTeam.Services
{
    public class StatService : IStatService
    {
        private readonly AppDbContext _context;

        public StatService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateStatsAsync(int leagueId, List<CreateStatDto> stats)
        {
            var league = await _context.Leagues.FindAsync(leagueId)
                ?? throw new KeyNotFoundException($"League {leagueId} not found.");

            var statEntities = stats.Select(s => new Stat
            {
                LeagueId = leagueId,
                Description = s.Description,
                Multiplier = s.Multiplier,
                IsBinary = s.IsBinary
            }).ToList();

            _context.Stats.AddRange(statEntities);
            await _context.SaveChangesAsync();
        }

        public async Task<LeagueStatsResponseDto> GetStatsByLeagueAsync(int leagueId)
        {
            var stats = await _context.Stats.Where(s => s.LeagueId == leagueId)
                .Select(s => new StatResponseDto
                {
                    StatId = s.Id,
                    Description = s.Description,
                    Multiplier = s.Multiplier,
                    IsBinary = s.IsBinary,
                    LeagueId = s.LeagueId
                }).ToListAsync();

            return new LeagueStatsResponseDto { LeagueId = leagueId, Stats = stats };
        }

        public async Task CalculateResultsAsync(int leagueId, int week)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var league = await _context.Leagues.FindAsync(leagueId)
                    ?? throw new ArgumentException("League not found");

                if (league.Week != week)
                {
                    throw new ArgumentException("Invalid week");
                }

                var userScores = await (
                    from ul in _context.UserLeagues
                    join p in _context.UserLeaguePicks on ul.UserId equals p.UserId
                    join s in _context.AthleteStats on p.AthleteId equals s.AthleteId
                    join st in _context.Stats on s.StatId equals st.Id
                    where ul.LeagueId == leagueId && p.LeagueId == leagueId && s.Week == week
                    group new { s, st } by new { ul.UserId } into g
                    select new
                    {
                        UserId = g.Key.UserId,
                        TotalScore = g.Sum(x => x.s.Count * x.st.Multiplier)
                    }
                ).ToListAsync();

                foreach (var score in userScores)
                {
                    var existingResult = await _context.Results
                        .FirstOrDefaultAsync(r => r.LeagueId == leagueId &&
                                                  r.UserId == score.UserId &&
                                                  r.Week == week);

                    if (existingResult != null)
                    {
                        existingResult.Score = score.TotalScore;
                    }
                    else
                    {
                        _context.Results.Add(new Result
                        {
                            LeagueId = leagueId,
                            UserId = score.UserId,
                            Week = week,
                            Score = score.TotalScore
                        });
                    }
                }

                league.Week = week + 1;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<List<WeeklyScoresDto>> GetWeeklyScoresAsync(int leagueId)
        {
            var results = await _context.Results
                .Where(r => r.LeagueId == leagueId)
                .Include(r => r.User)
                .ToListAsync();

            var grouped = results
                .GroupBy(r => new { r.UserId, r.User.Username })
                .Select(g => new WeeklyScoresDto
                {
                    UserId = g.Key.UserId,
                    UserName = g.Key.Username,
                    WeeklyScores = g.GroupBy(x => x.Week)
                                    .ToDictionary(x => x.Key, x => x.Sum(y => y.Score))
                })
                .ToList();

            return grouped;
        }
    }
}
