using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAPI.Models
{
    [Table("Students")]
    public class Student
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string FullName { get; set; } = "";
        public int GroupId { get; set; }
        public DateTime BirthDate { get; set; }

        [ForeignKey(nameof(GroupId))] public virtual Group Group { get; set; } = null!;
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}