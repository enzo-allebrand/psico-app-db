using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface ICuradoriaRepository
{
    Task<IReadOnlyList<ClassificacaoDetalheDto>> ListarClassificacoesAsync(string? filtroOrigem = null);
    Task<IReadOnlyList<EixoResumoDto>> ListarEixosResumoAsync();
    Task<int> CriarEixoAsync(string nome);
    Task CriarClassificacaoAsync(int publicacaoId, int eixoId, string origem, int? curadorId);
    Task HomologarClassificacaoAsync(int classificacaoId, int curadorId);
    Task ExcluirClassificacaoAsync(int classificacaoId);
}
