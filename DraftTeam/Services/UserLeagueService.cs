using DraftTeam.Data;
using DraftTeam.DTOs;
using DraftTeam.Models;
using Microsoft.EntityFrameworkCore;

namespace DraftTeam.Services
{
    public class UserLeagueService : IUserLeagueService
    {
        private readonly AppDbContext _context;

        public UserLeagueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddUserToLeagueAsync(int userId, int leagueId)
        {
            var user = await _context.Users.FindAsync(userId)
                ?? throw new ArgumentException("User not found");

            var league = await _context.Leagues.FindAsync(leagueId)
                ?? throw new ArgumentException("League not found");

            var existing = await _context.UserLeagues
                .FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LeagueId == leagueId);

            if (existing != null)
                throw new InvalidOperationException("User already in league");

            _context.UserLeagues.Add(new UserLeague { UserId = userId, LeagueId = leagueId });
            await _context.SaveChangesAsync();
        }

        public async Task AddUserLeaguePicksAsync(int userId, int leagueId, AthleteIdsDto picks)
        {
            var userLeague = await _context.UserLeagues
                .FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LeagueId == leagueId)
                ?? throw new InvalidOperationException("User is not part of the league");

            foreach (var athleteId in picks.AthleteIds)
            {
                var athlete = await _context.Athletes
                    .FirstOrDefaultAsync(a => a.Id == athleteId && a.LeagueId == leagueId)
                    ?? throw new ArgumentException($"Athlete {athleteId} does not belong to league {leagueId}");

                var existing = await _context.UserLeaguePicks
                    .FirstOrDefaultAsync(p => p.UserId == userId && p.LeagueId == leagueId && p.AthleteId == athleteId);

                if (existing == null)
                {
                    _context.UserLeaguePicks.Add(new UserLeaguePick
                    {
                        UserId = userId,
                        LeagueId = leagueId,
                        AthleteId = athleteId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<UserLeaguesResponseDto> GetLeaguesByOrganizerAsync(int userId)
        {
            var leagues = await _context.Leagues.Where(l => l.OrganizerId == userId)
                .Select(l => new LeagueResponseDto
                {
                    LeagueId = l.Id,
                    LeagueCode = l.LeagueCode,
                    Name = l.Name,
                    OrganizerId = l.OrganizerId,
                    OrganizerName = _context.Users.Where(u => u.Id == l.OrganizerId)
                        .Select(u => u.Username).FirstOrDefault()
                }).ToListAsync();

            return new UserLeaguesResponseDto { UserId = userId, Leagues = leagues };
        }

        public async Task<UserLeaguesResponseDto> GetLeaguesByParticipantAsync(int userId)
        {
            var leagues = await _context.UserLeagues.Where(ul => ul.UserId == userId)
                .Select(ul => new LeagueResponseDto
                {
                    LeagueId = ul.League.Id,
                    LeagueCode = ul.League.LeagueCode,
                    Name = ul.League.Name,
                    OrganizerId = ul.League.OrganizerId,
                    OrganizerName = _context.Users.Where(u => u.Id == ul.League.OrganizerId)
                        .Select(u => u.Username).FirstOrDefault()
                }).ToListAsync();

            return new UserLeaguesResponseDto { UserId = userId, Leagues = leagues };
        }
    }
}
