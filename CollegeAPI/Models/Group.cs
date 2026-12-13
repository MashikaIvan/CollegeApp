using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("Groups")]
    public class Group
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(50)] public string Name { get; set; } = "";
        public int SpecialtyId { get; set; }

        [ForeignKey(nameof(SpecialtyId))] public virtual Specialty Specialty { get; set; } = null!;
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<DisciplineGroup> DisciplineGroups { get; set; } = new List<DisciplineGroup>();
    }
}