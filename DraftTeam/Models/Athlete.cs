using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class Athlete
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LeagueId { get; set; }

        [ForeignKey(nameof(LeagueId))]
        public League League { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<AthleteStat> AthleteStats { get; set; } = new List<AthleteStat>();
        public ICollection<UserLeaguePick> Picks { get; set; } = new List<UserLeaguePick>();
    }
}
