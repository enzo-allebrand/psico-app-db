using Observatorio.Domain.Dtos;

namespace Observatorio.Application.Interfaces;

public interface ICuradoriaService
{
    Task<CuradoriaPainelDto> ObterPainelAsync(string? filtroOrigem = null);
    Task HomologarClassificacaoAsync(int classificacaoId, int curadorId);
    Task CriarClassificacaoAsync(int publicacaoId, int eixoId, string origem, int usuarioCuradorId);
    Task ExcluirClassificacaoAsync(int classificacaoId);
    Task<int> CriarEixoAsync(string nome);
}
