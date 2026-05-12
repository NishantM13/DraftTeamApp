using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DraftTeam.Models
{
    public class League
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrganizerId { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10)]
        [RegularExpression("^[A-Za-z0-9]{10}$", ErrorMessage = "LeagueCode must be 10 alphanumeric characters.")]
        public string LeagueCode { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public int Week { get; set; } = 1;

        public ICollection<Stat> Stats { get; set; } = new List<Stat>();
        public ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();
        public ICollection<UserLeague> UserLeagues { get; set; } = new List<UserLeague>();
        public ICollection<UserLeaguePick> Picks { get; set; } = new List<UserLeaguePick>();
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
