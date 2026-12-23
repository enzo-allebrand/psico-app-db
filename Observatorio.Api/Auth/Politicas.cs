using Observatorio.Domain.Enums;

namespace Observatorio.Api.Auth;

// Policies de autorização (Startup). Uma por TipoUsuario (claim "Permissao" = nome do enum) e as
// combinações usadas pelas telas. Mesmas regras do CatalogoTelas (front).
public static class Politicas
{
    public const string Curador = nameof(TipoUsuario.Curador);
    public const string Administrador = nameof(TipoUsuario.Administrador);
    public const string GestorOuCurador = "GestorOuCurador";
}
