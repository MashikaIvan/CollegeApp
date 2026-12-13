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
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public StudentsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetStudents([FromQuery] string? search,
                                                     [FromQuery] int? groupId)
        {
            var q = _db.Students.AsNoTracking().AsQueryable();

            if (User.IsTeacher() && User.GetTeacherId() is int tid)
            {
                var groupIds = await _db.DisciplineGroups
                    .Where(dg => dg.Discipline.TeacherId == tid)
                    .Select(dg => dg.GroupId).Distinct().ToListAsync();
                q = q.Where(s => groupIds.Contains(s.GroupId));
            }

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(s => s.FullName.Contains(search));

            if (groupId.HasValue)
                q = q.Where(s => s.GroupId == groupId);

            var list = await q.OrderBy(s => s.FullName)
                .Select(s => new StudentDto(s.Id, s.FullName,
                                            s.Group.Name, s.Group.Specialty.Name, s.BirthDate))
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id:int}/grades")]
        public async Task<IActionResult> GetStudentGrades(int id, [FromQuery] byte? semester)
        {
            var student = await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound(new { error = "Студент не найден" });

            if (User.IsTeacher() && User.GetTeacherId() is int tid)
            {
                var teaches = await _db.DisciplineGroups
                    .AnyAsync(dg => dg.Discipline.TeacherId == tid
                                 && dg.GroupId == student.GroupId);
                if (!teaches) return Forbid();
            }

            var q = _db.Grades.AsNoTracking().Where(g => g.StudentId == id);
            if (semester.HasValue) q = q.Where(g => g.Semester == semester);

            if (User.IsTeacher() && User.GetTeacherId() is int t2)
                q = q.Where(g => g.Discipline.TeacherId == t2);

            var list = await q.OrderBy(g => g.Date)
                .Select(g => new GradeDto(g.Id, g.Student.FullName, g.Student.Group.Name,
                                          g.Discipline.Name, g.Date, g.GradeValue, g.Semester))
                .ToListAsync();

            return Ok(list);
        }
    }
}