using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("Disciplines")]
    public class Discipline
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string Name { get; set; } = "";
        public int TeacherId { get; set; }
        public int Hours { get; set; }

        [ForeignKey(nameof(TeacherId))] public virtual Teacher Teacher { get; set; } = null!;
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public virtual ICollection<DisciplineGroup> DisciplineGroups { get; set; } = new List<DisciplineGroup>();
    }
}