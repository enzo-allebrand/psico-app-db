namespace Observatorio.Domain.Exceptions;

// Situação esperada com mensagem escrita para o usuário (entrada inválida, registro não encontrado,
// estado que não permite a operação). Não é erro: a API responde HTTP 400, status "aviso", com a
// mensagem original e sem registrar no log de erros.
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string message) : base(message)
    {
    }

    public RegraNegocioException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
