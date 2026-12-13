using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("rUsers")]
    public class RUser
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(50)] public string Login { get; set; } = "";
        [Required, MaxLength(128)] public string PasswordHash { get; set; } = "";
        [Required, MaxLength(50)] public string PasswordSalt { get; set; } = "";
        [Required, MaxLength(20)] public string Role { get; set; } = "";
        public int? TeacherId { get; set; }
        [Required, MaxLength(200)] public string FullName { get; set; } = "";

        [ForeignKey(nameof(TeacherId))] public virtual Teacher? Teacher { get; set; }
    }
}