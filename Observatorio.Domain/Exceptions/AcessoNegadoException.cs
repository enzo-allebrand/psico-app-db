namespace Observatorio.Domain.Exceptions;

// Usuário autenticado sem o perfil exigido pela funcionalidade. A API responde HTTP 403 com status
// "acesso_negado" e o front leva para /AcessoNegado. Não vai para o log de erros.
public class AcessoNegadoException : Exception
{
    public AcessoNegadoException(string message) : base(message)
    {
    }
}
