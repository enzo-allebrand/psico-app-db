using Observatorio.Domain.DTO.Auth;

namespace Observatorio.Domain.Interfaces.Application;

// Entrada no portal: valida credenciais e devolve o AuthData; o token é emitido pela controller.
public interface ILoginService
{
    Task<LoginResultadoDTO> LogarAsync(string email, string senha);
}
