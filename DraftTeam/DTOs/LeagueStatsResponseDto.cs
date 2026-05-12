namespace DraftTeam.DTOs
{
    public class StatResponseDto
    {
        public int StatId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Multiplier { get; set; }
        public bool IsBinary { get; set; }
        public int LeagueId { get; set; }
    }

    public class LeagueStatsResponseDto
    {
        public int LeagueId { get; set; }
        public List<StatResponseDto> Stats { get; set; } = new();
    }
}