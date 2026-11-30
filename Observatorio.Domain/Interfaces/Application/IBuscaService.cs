using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Application;

public interface IBuscaService
{
    Task<BuscaRespostaDto> PesquisarAsync(AuthData auth, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes);
}
