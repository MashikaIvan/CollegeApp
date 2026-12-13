using CollegeAPI.Data;
using CollegeAPI.DTOs;
using CollegeAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtService _jwt;
        public AuthController(AppDbContext db, JwtService jwt) { _db = db; _jwt = jwt; }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrEmpty(req.Password))
                return BadRequest(new { error = "Логин и пароль обязательны" });

            var user = await _db.RUsers.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Login == req.Login);

            if (user == null)
                return Unauthorized(new { error = "Неверный логин или пароль" });

            if (!PasswordHasher.Verify(req.Password, user.PasswordSalt, user.PasswordHash))
                return Unauthorized(new { error = "Неверный логин или пароль" });

            var token = _jwt.GenerateToken(user);
            return Ok(new LoginResponse(token, user.Role, user.FullName, user.TeacherId));
        }
    }
}