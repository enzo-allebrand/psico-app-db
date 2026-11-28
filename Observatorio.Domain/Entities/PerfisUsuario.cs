namespace Observatorio.Domain.Entities;

public static class PerfisUsuario
{
    public const string Profissional = "profissional";
    public const string Curador = "curador";
    public const string Gestor = "gestor";
    public const string Estudante = "estudante";

    public static readonly string[] Todos = [Profissional, Curador, Gestor, Estudante];
}
