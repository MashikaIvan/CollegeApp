using CollegeAPI.Data;
using CollegeAPI.DTOs;
using CollegeAPI.Helpers;
using CollegeAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Teacher")]
    public class GradesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public GradesController(AppDbContext db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> AddGrade([FromBody] CreateGradeRequest req)
        {
            if (req.Grade is < 2 or > 5)
                return BadRequest(new { error = "Оценка должна быть от 2 до 5" });
            if (req.Semester is < 1 or > 2)
                return BadRequest(new { error = "Семестр — 1 или 2" });

            var student = await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == req.StudentId);
            if (student == null) return NotFound(new { error = "Студент не найден" });

            var discipline = await _db.Disciplines.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == req.DisciplineId);
            if (discipline == null) return NotFound(new { error = "Дисциплина не найдена" });

            if (User.IsTeacher())
            {
                var tid = User.GetTeacherId();
                if (tid == null || discipline.TeacherId != tid)
                    return Forbid();

                var allowed = await _db.DisciplineGroups.AnyAsync(dg =>
                    dg.DisciplineId == req.DisciplineId && dg.GroupId == student.GroupId);
                if (!allowed)
                    return BadRequest(new { error = "Дисциплина не ведётся в этой группе" });
            }

            var grade = new Grade
            {
                StudentId = req.StudentId,
                DisciplineId = req.DisciplineId,
                Date = req.Date,
                GradeValue = req.Grade,
                Semester = req.Semester
            };
            _db.Grades.Add(grade);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGradeById), new { id = grade.Id }, new { id = grade.Id });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetGradeById(int id)
        {
            var g = await _db.Grades.AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new GradeDto(x.Id, x.Student.FullName, x.Student.Group.Name,
                                          x.Discipline.Name, x.Date, x.GradeValue, x.Semester))
                .FirstOrDefaultAsync();
            return g == null ? NotFound() : Ok(g);
        }
    }
}