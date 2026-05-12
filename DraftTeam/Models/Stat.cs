using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class Stat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LeagueId { get; set; }

        [ForeignKey(nameof(LeagueId))]
        public League League { get; set; }

        [Required, MaxLength(200)]
        public string Description { get; set; }

        public int Multiplier { get; set; }

        public bool IsBinary { get; set; }

        public ICollection<AthleteStat> AthleteStats { get; set; } = new List<AthleteStat>();
    }
}
