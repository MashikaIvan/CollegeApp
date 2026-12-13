using System.Security.Claims;

namespace CollegeAPI.Helpers
{
    public static class ClaimsExtensions
    {
        public static string? GetRole(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.Role);

        public static int? GetTeacherId(this ClaimsPrincipal user)
            => int.TryParse(user.FindFirst("TeacherId")?.Value, out var id) ? id : null;

        public static bool IsAdmin(this ClaimsPrincipal user)
            => user.GetRole() == "Admin";

        public static bool IsTeacher(this ClaimsPrincipal user)
            => user.GetRole() == "Teacher";
    }
}