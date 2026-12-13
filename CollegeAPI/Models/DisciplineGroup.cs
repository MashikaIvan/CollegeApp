using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("DisciplineGroups")]
    public class DisciplineGroup
    {
        [Key] public int Id { get; set; }
        public int DisciplineId { get; set; }
        public int GroupId { get; set; }

        [ForeignKey(nameof(DisciplineId))] public virtual Discipline Discipline { get; set; } = null!;
        [ForeignKey(nameof(GroupId))] public virtual Group Group { get; set; } = null!;
    }
}