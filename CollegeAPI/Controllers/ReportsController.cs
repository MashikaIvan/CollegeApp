using CollegeAPI.Data;
using CollegeAPI.DTOs;
using CollegeAPI.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ReportsController(AppDbContext db) => _db = db;

        [HttpGet("group/{groupId:int}/{semester:int}")] 
        public async Task<IActionResult> GetGroupReport(int groupId, int semester)
        {
            var group = await _db.Groups.AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null) return NotFound(new { error = "Группа не найдена" });

            byte sem = (byte)semester;

            var students = await _db.Students.AsNoTracking()
                .Where(s => s.GroupId == groupId)
                .OrderBy(s => s.FullName)
                .Select(s => new { s.Id, s.FullName })
                .ToListAsync();

            var qGrades = _db.Grades.AsNoTracking()
                .Where(g => g.Student.GroupId == groupId && g.Semester == sem);

            if (User.IsTeacher() && User.GetTeacherId() is int tid)
                qGrades = qGrades.Where(g => g.Discipline.TeacherId == tid);

            var grades = await qGrades.Select(g => new { g.StudentId, g.GradeValue })
                                      .ToListAsync();

            var rows = new List<GroupReportRowDto>();
            foreach (var st in students)
            {
                var sg = grades.Where(g => g.StudentId == st.Id).ToList();
                int cnt = sg.Count;
                double avg = cnt > 0 ? Math.Round(sg.Average(x => (double)x.GradeValue), 2) : 0;
                int quality = cnt > 0
                    ? (int)Math.Round(sg.Count(x => x.GradeValue >= 4) * 100.0 / cnt) : 0;
                int success = cnt > 0
                    ? (int)Math.Round(sg.Count(x => x.GradeValue >= 3) * 100.0 / cnt) : 0;

                rows.Add(new GroupReportRowDto(st.FullName, cnt, avg, quality, success));
            }

            var withGrades = rows.Where(r => r.GradesCount > 0).ToList();
            double groupAvg = withGrades.Count > 0
                ? Math.Round(withGrades.Average(r => r.AverageGrade), 2) : 0;

            int totalGrades = grades.Count;
            int totalQuality = totalGrades > 0
                ? (int)Math.Round(grades.Count(g => g.GradeValue >= 4) * 100.0 / totalGrades) : 0;
            int totalSuccess = totalGrades > 0
                ? (int)Math.Round(grades.Count(g => g.GradeValue >= 3) * 100.0 / totalGrades) : 0;

            return Ok(new GroupReportDto(group.Name, sem, rows,
                                          withGrades.Count, groupAvg,
                                          totalQuality, totalSuccess));
        }
    }
}