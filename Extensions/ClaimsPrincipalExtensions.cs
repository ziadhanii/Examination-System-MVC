using System.Security.Claims;

namespace ExaminationSystem.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdClaim, out var userId) ? userId : 0;
    }

    public static string? GetUserEmail(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Email);

    public static string? GetUserName(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Name);

    public static bool IsAdmin(this ClaimsPrincipal user)
        => user.IsInRole(Roles.Admin);

    public static bool IsInstructor(this ClaimsPrincipal user)
        => user.IsInRole(Roles.Instructor);

    public static bool IsStudent(this ClaimsPrincipal user)
        => user.IsInRole(Roles.Student);

    public static bool HasAnyRole(this ClaimsPrincipal user, params string[] roles)
        => roles.Any(user.IsInRole);

    public static bool IsAuthenticated(this ClaimsPrincipal user)
        => user.Identity?.IsAuthenticated ?? false;
}