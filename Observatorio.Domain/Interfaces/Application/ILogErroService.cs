using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;

namespace Observatorio.Domain.Interfaces.Application;

// Registro de erros reais. Sem tabela própria (o schema da Etapa 3 não recebe tabelas novas): vai para o
// ILogger com um código, que é devolvido ao usuário e permite achar o erro no log da API. Nunca lança.
public interface ILogErroService
{
    string Registrar(Exception ex, ContextoErro contexto);
    void RegistrarInterno(Exception ex, AuthData? auth = null);
}
