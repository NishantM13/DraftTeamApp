using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class AthleteStat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AthleteId { get; set; }

        [ForeignKey(nameof(AthleteId))]
        public Athlete Athlete { get; set; }

        [Required]
        public int StatId { get; set; }

        [ForeignKey(nameof(StatId))]
        public Stat Stat { get; set; }

        [Required]
        public int Count { get; set; }

        public int Week { get; set; }
    }
}
