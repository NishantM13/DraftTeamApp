using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class UserLeaguePick
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [Required]
        public int AthleteId { get; set; }

        [ForeignKey(nameof(AthleteId))]
        public Athlete Athlete { get; set; }

        [Required]
        public int LeagueId { get; set; }

        [ForeignKey(nameof(LeagueId))]
        public League League { get; set; }
    }
}
