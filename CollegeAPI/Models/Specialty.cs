using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace CollegeAPI.Models
{
    [Table("Specialties")]
    public class Specialty
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = "";

        public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}