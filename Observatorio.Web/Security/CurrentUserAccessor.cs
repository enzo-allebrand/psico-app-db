using System.Security.Claims;

namespace Observatorio.Web.Security;

public class CurrentUserAccessor : ICurrentUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public int UserId => int.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public string Nome => User?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    public string Email => User?.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public string Perfil => User?.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public string Municipio => User?.FindFirstValue("municipio") ?? string.Empty;

    public bool IsCurador => string.Equals(Perfil, "curador", StringComparison.OrdinalIgnoreCase);

    public bool IsGestor => string.Equals(Perfil, "gestor", StringComparison.OrdinalIgnoreCase);
}
