using System.Security.Claims;

namespace ClincApi.Authorization
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetAuthenticatedUserId(this ClaimsPrincipal user)
        {
            string? value =
                user.FindFirstValue(ClaimTypes.NameIdentifier) ??
                user.FindFirstValue("sub");

            return int.TryParse(value, out int id) ? id : 0;
        }

        public static bool IsAdmin(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.Admin);
        }

        public static bool IsDoctor(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.Doctor);
        }

        public static bool IsPatient(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.Patient);
        }
    }
}
