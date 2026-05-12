using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class Result
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LeagueId { get; set; }

        [ForeignKey(nameof(LeagueId))]
        public League League { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [Required]
        public int Score { get; set; }

        public int Week { get; set; }
    }
}
