namespace DraftTeam.DTOs
{
    public class StatEntryDto
    {
        public int StatId { get; set; }
        public int Count { get; set; }
    }
    public class AthleteStatsDto
    {
        public List<StatEntryDto> Stats { get; set; } = new();
    }
}
