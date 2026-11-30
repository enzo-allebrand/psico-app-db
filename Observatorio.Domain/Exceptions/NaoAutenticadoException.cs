namespace Observatorio.Domain.Exceptions;

// Credenciais inválidas ou sessão inválida/expirada. A API responde HTTP 401 (status "error") e o
// front volta para o login. Não vai para o log de erros.
public class NaoAutenticadoException : Exception
{
    public NaoAutenticadoException(string message) : base(message)
    {
    }

    public NaoAutenticadoException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
