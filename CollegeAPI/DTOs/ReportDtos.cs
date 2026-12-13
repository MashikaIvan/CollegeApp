namespace CollegeAPI.DTOs
{
    public record GradeDto(int Id, string StudentName, string GroupName,
                           string DisciplineName, DateTime Date, byte Grade, byte Semester);

    public record StatementDto(string GroupName, byte Semester, string DisciplineName,
                               List<GradeDto> Rows, int TotalCount, double AverageGrade,
                               int QualityPercent);

    public record GroupReportRowDto(string StudentName, int GradesCount,
                                    double AverageGrade, int QualityPercent, int SuccessPercent);

    public record GroupReportDto(string GroupName, byte Semester,
                                 List<GroupReportRowDto> Students,
                                 int TotalStudents, double GroupAverage,
                                 int GroupQuality, int GroupSuccess);
}