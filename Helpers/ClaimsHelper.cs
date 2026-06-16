using System.Security.Claims;

namespace Condominio.Web.Helpers
{
    public static class ClaimsHelper
    {
        public static string GetUserName(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? string.Empty;
        }

        public static string GetFullName(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == "name")?.Value ?? string.Empty;
        }

        public static string GetEmail(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value ?? string.Empty;
        }

        public static string GetUserId(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        public static string GetRole(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? string.Empty;
        }

        public static string GetApartamentoId(ClaimsPrincipal user)
        {
            return user?.Claims.FirstOrDefault(c => c.Type == "ApartamentoId")?.Value ?? "0";
        }

        public static bool IsAdmin(ClaimsPrincipal user)
        {
            var isAdminClaim = user?.Claims.FirstOrDefault(c => c.Type == "IsAdmin")?.Value;
            return isAdminClaim?.ToLower() == "true";
        }

        public static Dictionary<string, string> GetAllClaims(ClaimsPrincipal user)
        {
            return user?.Claims.ToDictionary(c => c.Type, c => c.Value) ?? new Dictionary<string, string>();
        }
    }
}
