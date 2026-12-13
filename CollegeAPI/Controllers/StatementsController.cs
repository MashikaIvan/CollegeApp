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
    public class StatementsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public StatementsController(AppDbContext db) => _db = db;

        [HttpGet("{groupId:int}/{semester:int}")]
        public async Task<IActionResult> GetStatement(int groupId, int semester, [FromQuery] int? disciplineId)
        {
            var group = await _db.Groups.AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null) return NotFound(new { error = "Группа не найдена" });

            byte sem = (byte)semester;

            var q = _db.Grades.AsNoTracking()
                .Where(g => g.Student.GroupId == groupId && g.Semester == sem); 

            if (disciplineId.HasValue)
                q = q.Where(g => g.DisciplineId == disciplineId);

            if (User.IsTeacher() && User.GetTeacherId() is int tid)
                q = q.Where(g => g.Discipline.TeacherId == tid);

            var rows = await q.OrderBy(g => g.Student.FullName)
                              .ThenBy(g => g.Discipline.Name)
                              .ThenBy(g => g.Date)
                              .Select(g => new GradeDto(g.Id, g.Student.FullName,
                                                        g.Student.Group.Name,
                                                        g.Discipline.Name, g.Date,
                                                        g.GradeValue, g.Semester))
                              .ToListAsync();

            string discName = "все дисциплины";
            if (disciplineId.HasValue)
            {
                var d = await _db.Disciplines.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == disciplineId);
                if (d != null) discName = d.Name;
            }

            double avg = rows.Count > 0 ? Math.Round(rows.Average(r => (double)r.Grade), 2) : 0;
            int quality = rows.Count > 0
                ? (int)Math.Round(rows.Count(r => r.Grade >= 4) * 100.0 / rows.Count)
                : 0;

            return Ok(new StatementDto(group.Name, sem, discName,
                                       rows, rows.Count, avg, quality));
        }
    }
}