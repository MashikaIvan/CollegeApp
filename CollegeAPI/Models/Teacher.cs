using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("Teachers")]
    public class Teacher
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string FullName { get; set; } = "";
        [Required, MaxLength(50)] public string Category { get; set; } = "";

        public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();
        public virtual ICollection<RUser> RUsers { get; set; } = new List<RUser>();
    }
}