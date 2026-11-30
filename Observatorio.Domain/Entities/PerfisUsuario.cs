using Observatorio.Domain.Enums;

namespace Observatorio.Domain.Entities;

// Valores aceitos pela coluna usuario.perfil (DDL da Etapa 3) e conversão para o TipoUsuario do token.
public static class PerfisUsuario
{
    public const string Profissional = "profissional";
    public const string Curador = "curador";
    public const string Gestor = "gestor";
    public const string Estudante = "estudante";

    public static readonly string[] Todos = [Profissional, Curador, Gestor, Estudante];

    public static TipoUsuario ParaTipo(string? perfil)
        => perfil?.Trim().ToLowerInvariant() switch
        {
            Profissional => TipoUsuario.Profissional,
            Curador => TipoUsuario.Curador,
            Gestor => TipoUsuario.Gestor,
            Estudante => TipoUsuario.Estudante,
            _ => throw new ArgumentOutOfRangeException(nameof(perfil), perfil, "Perfil de usuário desconhecido.")
        };

    public static string ParaPerfil(TipoUsuario tipo)
        => tipo switch
        {
            TipoUsuario.Profissional => Profissional,
            TipoUsuario.Curador => Curador,
            TipoUsuario.Gestor => Gestor,
            TipoUsuario.Estudante => Estudante,
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Perfil de usuário desconhecido.")
        };
}
