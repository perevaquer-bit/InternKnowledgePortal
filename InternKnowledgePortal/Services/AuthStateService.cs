using System.Security.Claims;

namespace InternKnowledgePortal.Services
{
    /// <summary>
    /// Scoped service that holds the authentication state for the current Blazor circuit/session.
    /// </summary>
    public class AuthStateService
    {
        public bool IsAuthenticated { get; private set; }
        public Guid UserId { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string Alias { get; private set; } = string.Empty;
        public string Role { get; private set; } = string.Empty;
        public string Token { get; private set; } = string.Empty;

        public bool IsAdmin => Role == "Admin";
        public bool IsContributor => Role == "Contributor";
        public bool CanWrite => IsAdmin || IsContributor;

        public void Login(string token, Guid userId, string email, string alias, string role)
        {
            Token = token;
            UserId = userId;
            Email = email;
            Alias = alias;
            Role = role;
            IsAuthenticated = true;
        }

        public void Logout()
        {
            Token = string.Empty;
            UserId = Guid.Empty;
            Email = string.Empty;
            Alias = string.Empty;
            Role = string.Empty;
            IsAuthenticated = false;
        }

        public void RestoreFromClaims(ClaimsPrincipal principal, string token, string alias)
        {
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var emailClaim = principal.FindFirst(ClaimTypes.Email)?.Value;
            var roleClaim = principal.FindFirst(ClaimTypes.Role)?.Value;

            if (userIdClaim != null && Guid.TryParse(userIdClaim, out var userId))
            {
                Login(token, userId, emailClaim ?? "", alias, roleClaim ?? "");
            }
        }
    }
}
