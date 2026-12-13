using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("Grades")]
    public class Grade
    {
        [Key] public int Id { get; set; }
        public int StudentId { get; set; }
        public int DisciplineId { get; set; }
        public DateTime Date { get; set; }
        [Column("Grade")]
        public byte GradeValue { get; set; }
        public byte Semester { get; set; }

        [ForeignKey(nameof(StudentId))] public virtual Student Student { get; set; } = null!;
        [ForeignKey(nameof(DisciplineId))] public virtual Discipline Discipline { get; set; } = null!;
    }
}