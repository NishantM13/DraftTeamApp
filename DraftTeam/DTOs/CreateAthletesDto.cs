namespace DraftTeam.DTOs
{
    public class CreateAthleteDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CreateAthletesDto
    {
        public List<CreateAthleteDto> Athletes { get; set; }
    }

}
