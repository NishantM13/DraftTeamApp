using DraftTeam.Data;
using DraftTeam.DTOs;
using DraftTeam.Models;
using Microsoft.EntityFrameworkCore;

namespace DraftTeam.Services
{
    public class LeagueService : ILeagueService
    {
        private readonly AppDbContext _context;

        public LeagueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LeagueResponseDto> CreateLeagueAsync(CreateLeagueDto dto)
        {
            var organizer = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.OrganizerId)
                ?? throw new InvalidOperationException("Organizer not found.");

            var leagueCode = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();

            var league = new League
            {
                OrganizerId = dto.OrganizerId,
                LeagueCode = leagueCode,
                Name = dto.Name
            };

            _context.Leagues.Add(league);
            await _context.SaveChangesAsync();

            return new LeagueResponseDto
            {
                LeagueId = league.Id,
                LeagueCode = league.LeagueCode,
                OrganizerId = league.OrganizerId,
                OrganizerName = organizer.Username,
                Name = league.Name
            };
        }

        public async Task<LeagueResponseDto> GetLeagueDetailsAsync(int leagueId)
        {
            var league = await _context.Leagues.FirstOrDefaultAsync(l => l.Id == leagueId)
                ?? throw new InvalidOperationException("League not found.");

            var organizer = await _context.Users.FirstOrDefaultAsync(u => u.Id == league.OrganizerId)
                ?? throw new InvalidOperationException("Organizer not found.");

            return new LeagueResponseDto
            {
                LeagueId = league.Id,
                LeagueCode = league.LeagueCode,
                OrganizerId = league.OrganizerId,
                OrganizerName = organizer.Username,
                Name = league.Name,
                Week = league.Week
            };
        }

        public async Task<List<LeagueResponseDto>> DiscoverLeaguesAsync(int userId, string? code)
        {
            if (!string.IsNullOrEmpty(code))
            {
                var league = await _context.Leagues
                    .Where(l => l.LeagueCode == code)
                    .Select(l => new LeagueResponseDto
                    {
                        LeagueId = l.Id,
                        LeagueCode = l.LeagueCode,
                        Name = l.Name,
                        OrganizerId = l.OrganizerId,
                        OrganizerName = _context.Users.Where(u => u.Id == l.OrganizerId)
                            .Select(u => u.Username).FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                return league != null ? new List<LeagueResponseDto> { league } : new List<LeagueResponseDto>();
            }

            var joinedLeagueIds = await _context.UserLeagues
                .Where(ul => ul.UserId == userId)
                .Select(ul => ul.LeagueId)
                .ToListAsync();

            return await _context.Leagues
                .Where(l => l.OrganizerId != userId && !joinedLeagueIds.Contains(l.Id))
                .OrderBy(r => Guid.NewGuid())
                .Take(5)
                .Select(l => new LeagueResponseDto
                {
                    LeagueId = l.Id,
                    LeagueCode = l.LeagueCode,
                    Name = l.Name,
                    OrganizerId = l.OrganizerId,
                    OrganizerName = _context.Users.Where(u => u.Id == l.OrganizerId)
                        .Select(u => u.Username).FirstOrDefault()
                })
                .ToListAsync();
        }
    }
}
