namespace CollegeAPI.DTOs
{
    public record StudentDto(int Id, string FullName, string GroupName,
                             string SpecialtyName, DateTime BirthDate);
    public record CreateGradeRequest(int StudentId, int DisciplineId,
                                     DateTime Date, byte Grade, byte Semester);
}