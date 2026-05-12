using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DraftTeam.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public int RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; }

        public ICollection<UserLeague> UserLeagues { get; set; } = new List<UserLeague>();
        public ICollection<UserLeaguePick> Picks { get; set; } = new List<UserLeaguePick>();
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
