namespace DraftTeam.DTOs
{
    public class AthleteWeeklyStatsDto
    {
        public int AthleteId { get; set; }
        public string AthleteName { get; set; }
        public Dictionary<string, int> Stats { get; set; }
    }

    public class AthleteWeeklyStatsResponseDto
    {
        public int LeagueId { get; set; }
        public int Week { get; set; }
        public List<AthleteWeeklyStatsDto> Athletes { get; set; }
    }
}