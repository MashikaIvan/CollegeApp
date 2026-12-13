using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeApp
{
    public class StudentRow
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string GroupName { get; set; }
        public string SpecialtyName { get; set; }
        public DateTime BirthDate { get; set; }
        public int GroupId { get; set; }
    }

    public class GradeRow
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string GroupName { get; set; }
        public string DisciplineName { get; set; }
        public DateTime GradeDate { get; set; }
        public byte Grade { get; set; }
        public byte Semester { get; set; }
    }
    public class StatementRow
    {
        public int Number { get; set; }
        public string StudentName { get; set; }
        public string DisciplineName { get; set; }
        public DateTime GradeDate { get; set; }
        public byte Grade { get; set; }
    }

    public class GroupReportRow
    {
        public int Number { get; set; }
        public string StudentName { get; set; }
        public int GradesCount { get; set; }
        public double AverageGrade { get; set; }
        public int QualityPercent { get; set; }    // % оценок 4 и 5
        public int SuccessPercent { get; set; }    // % оценок 3, 4, 5
    }
}
