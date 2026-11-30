using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Application;

public interface ICuradoriaService
{
    Task<CuradoriaPainelDto> ObterPainelAsync(string? filtroOrigem = null);
    Task HomologarClassificacaoAsync(int classificacaoId, AuthData auth);
    Task CriarClassificacaoAsync(int publicacaoId, int eixoId, string origem, AuthData auth);
    Task ExcluirClassificacaoAsync(int classificacaoId);
    Task<int> CriarEixoAsync(string nome);
}
