namespace DraftTeam.DTOs
{
    public class CreateStatDto
    {
        public string Description { get; set; }
        public int Multiplier { get; set; }
        public bool IsBinary { get; set; }
    }

    public class CreateStatsDto
    {
        public List<CreateStatDto> Stats { get; set; }
    }
}
