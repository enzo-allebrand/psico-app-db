namespace Observatorio.Web.Security;

public interface ICurrentUserAccessor
{
    bool IsAuthenticated { get; }
    int UserId { get; }
    string Nome { get; }
    string Email { get; }
    string Perfil { get; }
    string Municipio { get; }
    bool IsCurador { get; }
    bool IsGestor { get; }
}
