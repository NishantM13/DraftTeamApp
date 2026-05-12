using DraftTeam.Data;
using DraftTeam.DTOs;
using DraftTeam.Models;
using Microsoft.EntityFrameworkCore;

namespace DraftTeam.Services
{
    public class AthleteService : IAthleteService
    {
        private readonly AppDbContext _context;

        public AthleteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAthletesAsync(int leagueId, List<CreateAthleteDto> athletes)
        {
            var league = await _context.Leagues.FindAsync(leagueId)
                ?? throw new KeyNotFoundException($"League {leagueId} not found.");

            var athleteEntities = athletes.Select(a => new Athlete
            {
                LeagueId = leagueId,
                Name = a.Name,
                Description = a.Description
            }).ToList();

            _context.Athletes.AddRange(athleteEntities);
            await _context.SaveChangesAsync();
        }

        public async Task AddAthleteStatsAsync(int athleteId, int week, AthleteStatsDto dto)
        {
            var athlete = await _context.Athletes.FirstOrDefaultAsync(a => a.Id == athleteId)
                ?? throw new ArgumentException("Athlete not found");

            var leagueStats = await _context.Stats.Where(s => s.LeagueId == athlete.LeagueId).ToListAsync();
            var providedStatIds = dto.Stats.Select(s => s.StatId).ToHashSet();

            var newEntries = new List<AthleteStat>();
            foreach (var statEntry in dto.Stats)
            {
                var statDef = leagueStats.FirstOrDefault(s => s.Id == statEntry.StatId)
                    ?? throw new ArgumentException($"Stat {statEntry.StatId} not found in league {athlete.LeagueId}");

                var count = statDef.IsBinary ? (statEntry.Count > 0 ? 1 : 0) : statEntry.Count;

                newEntries.Add(new AthleteStat
                {
                    AthleteId = athleteId,
                    StatId = statEntry.StatId,
                    Count = count,
                    Week = week
                });
            }

            foreach (var stat in leagueStats.Where(s => !providedStatIds.Contains(s.Id)))
            {
                newEntries.Add(new AthleteStat
                {
                    AthleteId = athleteId,
                    StatId = stat.Id,
                    Count = 0,
                    Week = week
                });
            }

            await _context.AthleteStats.AddRangeAsync(newEntries);
            await _context.SaveChangesAsync();
        }

        public async Task<LeagueAthletesResponseDto> GetAthletesByLeagueAsync(int leagueId)
        {
            var athletes = await _context.Athletes.Where(a => a.LeagueId == leagueId)
                .Select(a => new AthleteResponseDto
                {
                    AthleteId = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    LeagueId = a.LeagueId,
                    PickedByUsers = a.Picks.Select(p => new UserResponseDto
                    {
                        UserId = p.User.Id,
                        UserName = p.User.Username
                    }).ToList()
                }).ToListAsync();

            return new LeagueAthletesResponseDto { LeagueId = leagueId, Athletes = athletes };
        }

        public async Task<List<AthleteWeeklyStatsDto>> GetAthleteWeeklyStatsAsync(int leagueId, int week)
        {
            var athletes = await _context.Athletes.Where(a => a.LeagueId == leagueId).ToListAsync();
            var stats = await _context.Stats.Where(s => s.LeagueId == leagueId).ToListAsync();
            var athleteStats = await _context.AthleteStats
                .Where(a => a.Week == week && a.Athlete.LeagueId == leagueId)
                .Include(a => a.Stat)
                .ToListAsync();

            return athletes.Select(a => new AthleteWeeklyStatsDto
            {
                AthleteId = a.Id,
                AthleteName = a.Name,
                Stats = stats.ToDictionary(
                    s => $"{s.Description}({s.Multiplier})",
                    s => athleteStats.Where(x => x.AthleteId == a.Id && x.StatId == s.Id)
                        .Select(x => x.Count).DefaultIfEmpty(0).First()
                )
            }).ToList();
        }
    }
}
