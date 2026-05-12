using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DraftTeam.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
