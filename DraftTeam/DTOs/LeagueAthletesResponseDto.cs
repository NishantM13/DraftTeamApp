namespace DraftTeam.DTOs
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class AthleteResponseDto
    {
        public int AthleteId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LeagueId { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<UserResponseDto> PickedByUsers { get; set; } = new();
    }

    public class LeagueAthletesResponseDto
    {
        public int LeagueId { get; set; }
        public List<AthleteResponseDto> Athletes { get; set; } = new();
    }
}