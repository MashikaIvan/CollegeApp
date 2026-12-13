namespace CollegeAPI.DTOs
{
    public record LoginRequest(string Login, string Password);
    public record LoginResponse(string Token, string Role, string FullName, int? TeacherId);
}