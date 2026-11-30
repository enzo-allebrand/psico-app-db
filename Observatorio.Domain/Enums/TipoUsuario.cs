namespace Observatorio.Domain.Enums;

// Perfil do usuário no token (claim "Permissao" = nome do enum). No banco o perfil continua sendo o
// texto da coluna usuario.perfil (PerfisUsuario); a conversão fica em PerfisUsuario.
public enum TipoUsuario
{
    Profissional = 1,
    Curador = 2,
    Gestor = 3,
    Estudante = 4
}
