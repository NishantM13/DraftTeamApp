public class WeeklyScoresDto
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public Dictionary<int, int> WeeklyScores { get; set; }
}

public class WeeklyScoresResponseDto
{
    public int LeagueId { get; set; }
    public List<WeeklyScoresDto> Players { get; set; }
}