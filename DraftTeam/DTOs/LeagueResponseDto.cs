namespace DraftTeam.DTOs
{
    public class LeagueResponseDto
    {
        public int LeagueId { get; set; }
        public string LeagueCode { get; set; } = string.Empty;
        public int OrganizerId { get; set; }
        public string? OrganizerName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Week { get; set; } = 1;
    }
    public class UserLeaguesResponseDto
    {
        public int UserId { get; set; }
        public List<LeagueResponseDto> Leagues { get; set; } = new();
    }
}
